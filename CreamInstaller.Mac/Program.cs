#nullable enable
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using CreamInstaller.Platforms.Steam;
using Avalonia;
using Avalonia.Logging;
using CreamInstaller.Utility;

namespace CreamInstaller;

internal static class Program
{
    // Assembly metadata (matches Windows build's Application.CompanyName/ProductName)
    internal static readonly string Name = "CreamInstaller";
    private static readonly string Description = "Automatic DLC Unlocker Installer & Configuration Generator";

    private static readonly string RawVersion = typeof(Program).Assembly
        .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion
        ?? typeof(Program).Assembly.GetName().Version?.ToString() ?? "5.2.0.0";

    internal static readonly string Version = RawVersion[
        ..(RawVersion.IndexOf('+') is var index && index != -1 ? index : RawVersion.Length)];

    internal static readonly string VersionBase = Version[
        ..(Version.IndexOf('-') is var index && index != -1 ? index : Version.Length)];

    internal static readonly string? CommitHash = ParseCommitHash(RawVersion);

    internal static readonly string? ShortCommitHash =
        CommitHash is { Length: >= 7 } ? CommitHash[..7] : CommitHash;

    internal const string RepositoryOwner = "FroggMaster";
    internal static readonly string RepositoryName = Name;
    internal static readonly string RepositoryPackage = Name + ".zip";
    internal static readonly string RepositoryExecutable = Name + ".exe";
    internal static readonly string RepositoryPrereleasePrefix = Name + "-CI";

#if DEBUG
    internal static readonly string ApplicationName = Name + " v" + Version + "-debug: " + Description;
    internal static readonly string ApplicationNameShort = Name + " v" + Version + "-debug";
#else
    internal static readonly string ApplicationName = Name + " v" + Version + ": " + Description;
    internal static readonly string ApplicationNameShort = Name + " v" + Version;
#endif

    private static string? ParseCommitHash(string productVersion)
    {
        int ciIndex = productVersion.IndexOf("-CI", StringComparison.Ordinal);
        if (ciIndex != -1)
        {
            int separator = productVersion.LastIndexOf('-');
            if (separator > ciIndex && separator + 1 < productVersion.Length)
                return productVersion[(separator + 1)..];
        }

        int hashIndex = productVersion.IndexOf('+');
        if (hashIndex != -1 && hashIndex + 1 < productVersion.Length)
            return productVersion[(hashIndex + 1)..];

        return null;
    }

    private static readonly Process CurrentProcess = Process.GetCurrentProcess();
    internal static readonly string CurrentProcessFilePath = CurrentProcess.MainModule?.FileName ?? "";
    internal static readonly int CurrentProcessId = CurrentProcess.Id;

    internal static SettingsModel AppSettings { get; private set; } = new();

    /// <summary>View-layer dialog service. Assigned by App.axaml.cs at startup.</summary>
    internal static DialogService? Dialog;

    /// <summary>Set by fatal-exception handling; checked by the view layer.</summary>
    internal static bool ShutdownRequested;

    internal static bool UseSmokeAPI
    {
        get => AppSettings.UseSmokeAPI;
        set => AppSettings.UseSmokeAPI = value;
    }

    internal static bool BlockProtectedGames
    {
        get => AppSettings.BlockProtectedGames;
        set => AppSettings.BlockProtectedGames = value;
    }

    internal static bool DarkModeEnabled
    {
        get => AppSettings.DarkModeEnabled;
        set => AppSettings.DarkModeEnabled = value;
    }

    internal static bool SortByName
    {
        get => AppSettings.SortByName;
        set => AppSettings.SortByName = value;
    }

    internal static GamesLayout GamesLayout
    {
        get => AppSettings.GamesLayout;
        set => AppSettings.GamesLayout = value;
    }

    internal static bool CheckPreReleases
    {
        get => AppSettings.CheckPreReleases;
        set => AppSettings.CheckPreReleases = value;
    }

    internal static DefaultAppStatus DefaultAppStatus
    {
        get => AppSettings.DefaultAppStatus;
        set => AppSettings.DefaultAppStatus = value;
    }

    internal static readonly string[] ProtectedGames = ["PAYDAY 2"];
    internal static readonly string[] ProtectedGameDirectories = [@"EasyAntiCheat", @"BattlEye"];
    internal static readonly string[] ProtectedGameDirectoryExceptions = [];

    internal static bool IsGameBlocked(string name, string? directory = null)
        => GetGameBlockedReason(name, directory) is not null;

    internal static string? GetGameBlockedReason(string name, string? directory = null)
    {
        if (!BlockProtectedGames) return null;
        if (ProtectedGames.Contains(name)) return "on protected games list";
        if (directory is null) return null;
        if (ProtectedGameDirectoryExceptions.Contains(name)) return null;
        string? foundAntiCheat = ProtectedGameDirectories.FirstOrDefault(path =>
            System.IO.Path.Combine(directory, path).DirectoryExists());
        return foundAntiCheat is not null ? foundAntiCheat + " directory found" : null;
    }

    [STAThread]
    private static void Main(string[] args)
    {
        using Mutex mutex = new(true, Name, out bool createdNew);
        if (!createdNew)
        {
            mutex.Close();
            return;
        }

        AppDomain.CurrentDomain.UnhandledException +=
            (_, e) => (e.ExceptionObject as Exception)?.HandleFatalException();

        try
        {
            HttpClientManager.Setup();
            AppSettings = ProgramData.LoadSettings();
            // Create data directories + logs up front so the update check (which runs
            // before MainWindow) can log failures. MainWindow.StartLoad calls Setup again (idempotent).
            ProgramData.Setup().GetAwaiter().GetResult();

            // Hand off to Avalonia (entry point is in Views/App.axaml.cs via BuildAvaloniaApp)
            Avalonia.AppBuilder.Configure<AvaloniaApplication>()
                .UsePlatformDetect()
                .WithInterFont()
                .LogToTrace()
                .StartWithClassicDesktopLifetime(args);
        }
        catch (Exception e)
        {
            e.HandleException();
            if (ShutdownRequested)
                return;
        }
        finally
        {
            Canceled = true;
            try
            {
                Task cleanupTask = SteamCMD.Cleanup();
                _ = cleanupTask.Wait(TimeSpan.FromSeconds(5));
            }
            catch (Exception ex)
            {
                ProgramData.Log.Warn($"Cleanup exception during exit: {ex.Message}");
            }
            finally
            {
                ProgramData.SaveSettings(AppSettings);
                HttpClientManager.Dispose();
            }
            mutex.Close();
        }
    }

    internal static bool Canceled;

    internal static async Task CleanupAsync(bool cancel = true)
    {
        if (cancel)
            Canceled = true;
        await SteamCMD.Cleanup();
    }

    internal static void Cleanup(bool cancel = true)
    {
        if (cancel)
            Canceled = true;

        _ = Task.Run(async () =>
        {
            try
            {
                await SteamCMD.Cleanup();
            }
            catch (Exception ex)
            {
                ProgramData.Log.Warn($"Cleanup failed: {ex.Message}");
            }
        });
    }
}
