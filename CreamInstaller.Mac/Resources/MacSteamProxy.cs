using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using CreamInstaller.Utility;

namespace CreamInstaller.Resources;

/// <summary>
/// Native macOS Steamworks proxy support.
///
/// The Mac equivalent of the Windows "steam_api.dll replacement / winmm.dll
/// proxy" is `libsteam_api.dylib` inside the game's `steam_api.bundle`.
/// This helper:
///   * finds every `libsteam_api.dylib` and `libsteam_api_o.dylib` under a
///     game directory,
///   * installs the embedded universal proxy dylib in place of the original
///     (original renamed to `libsteam_api_o.dylib`),
///   * restores the original on uninstall,
///   * re-signs the owning .app ad-hoc afterwards (modifying a sealed app
///     bundle breaks its signature; the local library copy is ad-hoc signed,
///     so an ad-hoc re-sign restores a consistent, launchable state).
///
/// CRITICAL seal rule: NOTHING may be added to the .app bundle after signing
/// (macOS then refuses to launch: "a sealed resource is missing or invalid").
/// Marker/config/log therefore live OUTSIDE the bundle in
///   ~/Library/Application Support/CreamInstaller/ProxyConfig/<AppName>/
/// and the bundle is re-signed exactly once, after every file placement.
/// </summary>
internal static class MacSteamProxy
{
    internal const string ProxyResourceName = "libsteam_api_proxy_universal.dylib";
    internal const string OriginalFileName = "libsteam_api.dylib";
    internal const string BackupFileName = "libsteam_api_o.dylib";
    internal const string MarkerFileName = "CreamInstallerMacProxy.marker";

    // Set of proxy payload hashes is dynamic (rebuilt on each build); detection
    // uses the marker file + install-id instead of MD5 lists. The marker is
    // written next to the installed proxy so uninstall/detect are exact.

    internal sealed record NativeSteamLibrary(string LibraryPath, string BackupPath, string MarkerPath, string AppBundlePath, string ConfigDirectory);

    /// <summary>External (unsealed) directory holding marker/config/log for a game.</summary>
    internal static string GetConfigDirectory(string appBundlePath, string rootDirectory)
    {
        string name = appBundlePath is not null
            ? Path.GetFileName(appBundlePath)
            : Path.GetFileName(rootDirectory.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
        if (string.IsNullOrEmpty(name)) name = "game";
        return Path.Combine(ProgramData.DirectoryPath, "ProxyConfig", name);
    }

    internal static bool IsProxyInstalled(string libraryPath)
    {
        // Marker now lives in the external config dir; fall back to legacy
        // bundle-adjacent marker (removed/cleaned by uninstall paths below).
        string dir = Path.GetDirectoryName(libraryPath) ?? "";
        string legacyMarker = Path.Combine(dir, MarkerFileName);
        if (libraryPath.FileExists() && legacyMarker.FileExists())
            return true;
        string appBundle = FindAppBundle(dir);
        string rootHint = appBundle ?? dir;
        string marker = Path.Combine(GetConfigDirectory(appBundle, rootHint), MarkerFileName);
        return libraryPath.FileExists() && marker.FileExists();
    }

    /// <summary>
    /// Directory the proxy reads config from. For native games this is the
    /// external ProxyConfig dir; for Wine/PE games callers keep using the
    /// game directory (config inside the game folder is fine there).
    /// </summary>
    internal static string GetConfigDirectoryForSelection(Selection selection)
        => GetConfigDirectory(FindAppBundle(selection.RootDirectory), selection.RootDirectory);

    /// <summary>True when <paramref name="directory"/> is inside a native game's .app bundle
    /// (config must never be written there — it breaks the bundle seal).</summary>
    internal static bool IsInsideAppBundle(string directory)
        => FindAppBundle(directory) is not null && HasNativeLibrariesAt(directory);

    internal static bool HasNativeLibrariesAt(string directory)
    {
        // Walk up looking for a steam_api bundle library at this level or below the .app.
        string? app = FindAppBundle(directory);
        string root = app ?? directory;
        return FindNativeLibraries(root).Count > 0;
    }

    internal static bool HasNativeLibraries(Selection selection)
        => FindNativeLibraries(selection.RootDirectory).Count > 0;

    internal static bool IsProxyFile(string path)
        => IsProxyInstalled(path);

    internal static List<NativeSteamLibrary> FindNativeLibraries(string rootDirectory)
    {
        List<NativeSteamLibrary> results = [];
        if (string.IsNullOrEmpty(rootDirectory) || !rootDirectory.DirectoryExists())
            return results;
        foreach (string dir in rootDirectory.EnumerateSubdirectories("*", true))
        {
            string candidate = Path.Combine(dir, OriginalFileName);
            string backup = Path.Combine(dir, BackupFileName);
            if (!candidate.FileExists() && !backup.FileExists())
                continue;
            string appBundle1 = FindAppBundle(dir);
            results.Add(new NativeSteamLibrary(
                candidate,
                backup,
                Path.Combine(GetConfigDirectory(appBundle1, rootDirectory), MarkerFileName),
                appBundle1,
                GetConfigDirectory(appBundle1, rootDirectory)));
        }
        // Also check the root itself (flat layouts).
        string rootCandidate = Path.Combine(rootDirectory, OriginalFileName);
        if (rootCandidate.FileExists())
        {
            string appBundle2 = FindAppBundle(rootDirectory);
            results.Add(new NativeSteamLibrary(rootCandidate,
                Path.Combine(rootDirectory, BackupFileName),
                Path.Combine(GetConfigDirectory(appBundle2, rootDirectory), MarkerFileName),
                appBundle2,
                GetConfigDirectory(appBundle2, rootDirectory)));
        }
        return results;
    }

    internal static string FindAppBundle(string directory)
    {
        string current = directory;
        for (int i = 0; i < 8 && current is not null; i++)
        {
            if (current.EndsWith(".app", StringComparison.OrdinalIgnoreCase))
                return current;
            current = Path.GetDirectoryName(current);
        }
        return null;
    }

    internal static async Task<bool> InstallAsync(string rootDirectory, InstallerLog log = null)
        => await Task.Run(() =>
        {
            bool any = false;
            foreach (NativeSteamLibrary lib in FindNativeLibraries(rootDirectory))
            {
                if (InstallLibrary(lib, log))
                    any = true;
            }
            if (any)
                _ = ResignAppBundles(rootDirectory, log);
            return any;
        });

    internal static bool InstallLibrary(NativeSteamLibrary lib, InstallerLog log = null)
    {
        try
        {
            if (IsProxyInstalled(lib.LibraryPath))
            {
                log?.UpdateUser($"Native Steamworks proxy already installed: {Path.GetFileName(lib.LibraryPath)}", LogTextBox.Action, false);
                return true;
            }

            if (!lib.LibraryPath.FileExists())
            {
                log?.UpdateUser($"Native Steamworks library missing (backup only?): {lib.LibraryPath}", LogTextBox.Warning, false);
                return false;
            }

            if (!lib.BackupPath.FileExists())
            {
                lib.LibraryPath.MoveFile(lib.BackupPath, true, null);
                log?.UpdateUser($"Backed up Steamworks: {Path.GetFileName(lib.LibraryPath)} -> {Path.GetFileName(lib.BackupPath)}", LogTextBox.Action, false);
                ProgramData.Log.Info($"[MacProxy] Backed up {lib.LibraryPath} -> {lib.BackupPath}", LogDestination.Unlocker);
            }

            ProxyResourceName.WriteManifestResource(lib.LibraryPath);
            // Marker lives OUTSIDE the sealed bundle (see class docs).
            Path.GetDirectoryName(lib.MarkerPath)?.CreateDirectory();
            lib.MarkerPath.WriteFile("CreamInstallerMacProxy 1\noriginal=" + Path.GetFileName(lib.BackupPath) + "\n");
            try { File.SetUnixFileMode(lib.LibraryPath, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute | UnixFileMode.GroupRead | UnixFileMode.GroupExecute | UnixFileMode.OtherRead | UnixFileMode.OtherExecute); } catch { }
            // NOTE: no per-file codesign here. The owning .app is re-signed
            // exactly once in InstallAsync/UninstallAsync after ALL placements.
            log?.UpdateUser($"Wrote native Steamworks proxy: {Path.GetFileName(lib.LibraryPath)}", LogTextBox.Action, false);
            ProgramData.Log.Info($"[MacProxy] Installed proxy: {lib.LibraryPath}", LogDestination.Unlocker);
            return true;
        }
        catch (Exception e)
        {
            ProgramData.Log.Error($"[MacProxy] Failed to install proxy into {lib.LibraryPath}", e);
            return false;
        }
    }

    internal static async Task<bool> UninstallAsync(string rootDirectory, InstallerLog log = null)
        => await Task.Run(() =>
        {
            bool any = false;
            foreach (NativeSteamLibrary lib in FindNativeLibraries(rootDirectory))
            {
                if (!IsProxyInstalled(lib.LibraryPath) && !lib.BackupPath.FileExists())
                    continue;
                try
                {
                    if (lib.LibraryPath.FileExists() && IsProxyInstalled(lib.LibraryPath))
                    {
                        lib.LibraryPath.DeleteFile(true);
                        log?.UpdateUser($"Deleted native Steamworks proxy: {Path.GetFileName(lib.LibraryPath)}", LogTextBox.Action, false);
                    }
                    if (lib.BackupPath.FileExists())
                    {
                        lib.BackupPath.MoveFile(lib.LibraryPath, true, null);
                        log?.UpdateUser($"Restored Steamworks: {Path.GetFileName(lib.BackupPath)} -> {Path.GetFileName(lib.LibraryPath)}", LogTextBox.Action, false);
                        ProgramData.Log.Info($"[MacProxy] Restored original: {lib.BackupPath} -> {lib.LibraryPath}", LogDestination.Unlocker);
                    }
                    lib.MarkerPath.DeleteFile();
                    any = true;
                }
                catch (Exception e)
                {
                    ProgramData.Log.Error($"[MacProxy] Failed to restore {lib.LibraryPath}", e);
                }
            }
            if (any)
                _ = ResignAppBundles(rootDirectory, log);
            return any;
        });

    internal static string ProxyHash(string path)
    {
        try
        {
            return path.FileExists()
                ? Convert.ToHexString(SHA256.HashData(path.ReadFileBytes() ?? []))
                : null;
        }
        catch { return null; }
    }

    internal static bool ResignAppBundles(string rootDirectory, InstallerLog log = null)
    {
        HashSet<string> bundles = [];
        foreach (NativeSteamLibrary lib in FindNativeLibraries(rootDirectory))
            if (lib.AppBundlePath is not null)
                _ = bundles.Add(lib.AppBundlePath);
        // Also cover uninstall path libs (backup-only dirs are still enumerated above).
        foreach (string bundle in bundles)
        {
            int exit = RunTool("/usr/bin/codesign", $"--force --deep --sign - \"{bundle}\"", 120000);
            if (exit == 0)
            {
                log?.UpdateUser($"Re-signed app bundle: {Path.GetFileName(bundle)}", LogTextBox.Action, false);
                ProgramData.Log.Info($"[MacProxy] Re-signed app bundle: {bundle}", LogDestination.Unlocker);
            }
            else
            {
                ProgramData.Log.Warn($"[MacProxy] codesign failed (exit {exit}) for {bundle}; game may need manual re-sign");
            }
            // Clear quarantine so the modified bundle launches without Gatekeeper friction.
            _ = RunTool("/usr/bin/xattr", $"-dr com.apple.quarantine \"{bundle}\"", 30000);
        }
        return bundles.Count > 0;
    }

    internal static int RunTool(string fileName, string arguments, int timeoutMs)
    {
        try
        {
            using Process p = Process.Start(new ProcessStartInfo(fileName, arguments)
            {
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true,
            });
            if (p is null) return -1;
            _ = p.StandardOutput.ReadToEndAsync();
            _ = p.StandardError.ReadToEndAsync();
            return p.WaitForExit(timeoutMs) && p.HasExited ? p.ExitCode : -2;
        }
        catch { return -1; }
    }
}
