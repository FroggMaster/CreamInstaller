#nullable enable

using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Principal;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using CreamInstaller.Forms;
using CreamInstaller.Platforms.Steam;
using CreamInstaller.Utility;

namespace CreamInstaller;

internal static class Program
{
    internal static readonly string Name = Application.CompanyName!;
    private static readonly string Description = Application.ProductName!;

    // Full product version, e.g. "5.0.2.3" for a release build or "5.0.2.3-CI412-bcd29f4" for a
    // CI build. Anything after a "+" is the SDK's SourceRevisionId and not part of the version.
    internal static readonly string Version = Application.ProductVersion[
        ..(Application.ProductVersion.IndexOf('+') is var index && index != -1
            ? index
            : Application.ProductVersion.Length)];

    // Numeric part of the version, used for update comparisons. System.Version cannot parse the
    // "-CI<runNumber>-<shortSha>" suffix that CI builds append, so everything up to the first "-"
    // is used instead (e.g. "5.0.2.3-CI412-bcd29f4" yields "5.0.2.3").
    internal static readonly string VersionBase = Version[
        ..(Version.IndexOf('-') is var index && index != -1 ? index : Version.Length)];

    // Commit hash of this build. CI builds encode it in the version as
    // "<Version>-CI<runNumber>-<shortSha>"; other builds rely on the SourceRevisionId that the
    // .NET SDK appends to the informational version
    // (e.g. "5.0.2.3+5c9f5143939727f406359840c74e0f182f547e31").
    // Null when neither is present, which happens when the project was built outside a git repo.
    internal static readonly string? CommitHash = ParseCommitHash(Application.ProductVersion);

    // Abbreviated (7-character) commit hash, matching the short SHA used in pre-release asset names.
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

    // Extracts the commit hash from a product version. CI builds encode it as the last segment of
    // a "-CI<runNumber>-<shortSha>" suffix; any other build falls back to the "+<sourceRevisionId>"
    // that the SDK appends.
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

    // Settings loaded from ProgramData on startup — persisted across sessions
    internal static SettingsModel AppSettings { get; private set; } = new();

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

    internal static bool EnableProxyByDefault
    {
        get => AppSettings.EnableProxyByDefault;
        set => AppSettings.EnableProxyByDefault = value;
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
    internal static readonly string[] ProtectedGameDirectories = [@"\EasyAntiCheat", @"\BattlEye"];
    internal static readonly string[] ProtectedGameDirectoryExceptions = [];

    internal static bool IsGameBlocked(string name, string? directory = null)
        => GetGameBlockedReason(name, directory) is not null;

    internal static string? GetGameBlockedReason(string name, string? directory = null)
    {
        if (!BlockProtectedGames) return null;
        if (ProtectedGames.Contains(name)) return "on protected games list";
        if (directory is null) return null;
        if (ProtectedGameDirectoryExceptions.Contains(name)) return null;
        string? foundAntiCheat = ProtectedGameDirectories.FirstOrDefault(path => (directory + path).DirectoryExists());
        return foundAntiCheat is not null
            ? $"{foundAntiCheat[1..]} directory found"
            : null;
    }

    [STAThread]
    private static void Main()
    {
        // The game folders and the protection software exclusions need administrator rights, so the
        // application is relaunched with them when it was started without.
        if (!IsElevated())
        {
            if (!RelaunchAsAdministrator())
                return;
            return;
        }

        using Mutex mutex = new(true, Name, out bool createdNew);
        if (createdNew)
        {
            _ = Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            // Opt into Windows dark mode for common controls BEFORE any window is created,
            // otherwise "DarkMode_Explorer" themes (combo boxes, scrollbars) render light.
            Utility.NativeMethods.EnableProcessDarkMode();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.ApplicationExit += OnApplicationExit;
            Application.ThreadException += (_, e) => e.Exception.HandleFatalException();
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            AppDomain.CurrentDomain.UnhandledException +=
                (_, e) => (e.ExceptionObject as Exception)?.HandleFatalException();
            bool retry = true;
            while (retry)
            {
                try
                {
                HttpClientManager.Setup();
                AppSettings = ProgramData.LoadSettings(); // load persisted settings
                using UpdateForm form = new();
#if DEBUG
                DebugForm.Current.Open(form);
#endif
                // Apply initial theme (dark by default)
                Utility.ThemeManager.Apply(form);
                    Application.Run(form);
                    retry = false;
                }
                catch (Exception e)
                {
                    retry = e.HandleException();
                    if (!retry)
                    {
                        Application.Exit();
                        return;
                    }
                }
            }
        }

        mutex.Close();
    }

    internal static bool Canceled;

    /// <summary>Whether the application runs with administrator rights.</summary>
    private static bool IsElevated()
    {
        try
        {
            using WindowsIdentity identity = WindowsIdentity.GetCurrent();
            return new WindowsPrincipal(identity).IsInRole(WindowsBuiltInRole.Administrator);
        }
        catch
        {
            return false;
        }
    }

    /// <summary>Starts the application again with administrator rights, if the user agrees to it.</summary>
    private static bool RelaunchAsAdministrator()
    {
        using DialogForm form = new(null);
        if (form.Show(SystemIcons.Information,
                "Cream Installer needs administrator privileges to write into the game folders and to manage " +
                "the protection software exclusions.\n\nLaunch it as administrator?",
                "Run as Administrator", "Cancel", "Administrator privileges required") is not DialogResult.OK)
            return false;

        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = Application.ExecutablePath,
                UseShellExecute = true,
                Verb = "runas"
            });
        }
        catch (Exception e)
        {
            Utility.ProgramData.Log.Error("[Program] Failed to relaunch with administrator rights", e);
            return false;
        }

        return true;
    }

    /// <summary>
    /// Initiates application cleanup asynchronously. Use this when you can await the result.
    /// </summary>
    /// <param name="cancel">Whether to set the Canceled flag</param>
    /// <returns>Task that completes when cleanup is finished</returns>
    internal static async Task CleanupAsync(bool cancel = true)
    {
        if (cancel)
            Canceled = true;
        await SteamCMD.Cleanup();
    }

    /// <summary>
    /// Synchronous cleanup wrapper for event handlers and other synchronous contexts.
    /// Initiates cleanup without blocking but does not wait for completion.
    /// </summary>
    /// <param name="cancel">Whether to set the Canceled flag</param>
    internal static void Cleanup(bool cancel = true)
    {
        if (cancel)
            Canceled = true;

        // Fire and forget - don't block synchronous callers
        // Any exceptions will be logged but won't crash the app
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

    private static void OnApplicationExit(object? s, EventArgs e)
    {
        Canceled = true;

        // For application exit, we should try to wait briefly for cleanup
        try
        {
            Task cleanupTask = SteamCMD.Cleanup();
            // Wait up to 5 seconds for graceful cleanup
            if (!cleanupTask.Wait(TimeSpan.FromSeconds(5)))
            {
                ProgramData.Log.Warn("Cleanup timed out during application exit");
            }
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
    }
}
