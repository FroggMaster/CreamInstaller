using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CreamInstaller.Platforms.Epic.Heroic;
using CreamInstaller.Utility;
using Microsoft.Win32;
using Newtonsoft.Json;

namespace CreamInstaller.Platforms.Epic;

internal static class EpicLibrary
{
    private static string epicManifestsPath;

    /// <summary>
    /// The folder the old Epic Games Launcher keeps the manifest of every installed game in.
    /// The new launcher has no such folder, so this can be empty on a machine that only has the new one.
    /// </summary>
    internal static string EpicManifestsPath
    {
        get
        {
            epicManifestsPath ??= FindManifestsDirectory();
            return epicManifestsPath.ResolvePath();
        }
    }

    /// <summary>Whether any Epic Games Launcher is installed on this machine.</summary>
    internal static bool IsInstalled => EpicManifestsPath.DirectoryExists() || EpicNewLauncher.IsInstalled;

    /// <summary>
    /// The folder the old launcher keeps its manifests in. The old launcher published it in the registry,
    /// but a machine that moved to the new launcher keeps a stale value pointing to a folder that is gone,
    /// so every known location is tried and the first one that exists is used.
    /// </summary>
    private static string FindManifestsDirectory()
    {
        List<string> candidates = [];
        string modSdkMetadataDir = Registry.GetValue(@"HKEY_CURRENT_USER\Software\Epic Games\EOS",
            "ModSdkMetadataDir", null) as string;
        if (!string.IsNullOrWhiteSpace(modSdkMetadataDir))
            candidates.Add(modSdkMetadataDir);
        foreach (string key in new[]
        {
            @"HKEY_LOCAL_MACHINE\SOFTWARE\WOW6432Node\Epic Games\EpicGamesLauncher",
            @"HKEY_LOCAL_MACHINE\SOFTWARE\Epic Games\EpicGamesLauncher",
            @"HKEY_CURRENT_USER\Software\Epic Games\EpicGamesLauncher"
        })
        {
            string appDataPath = Registry.GetValue(key, "AppDataPath", null) as string;
            if (!string.IsNullOrWhiteSpace(appDataPath))
                candidates.Add(appDataPath);
        }
        candidates.Add(Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Epic", "EpicGamesLauncher",
            "Data"));

        foreach (string candidate in candidates)
        {
            string directory = NormalizeManifestsPath(candidate);
            // The new launcher publishes a data folder of its own under the same value name, and that
            // folder holds no manifests, so only a folder of the old launcher's shape is taken.
            if (directory.EndsWith(@"\Manifests", StringComparison.Ordinal) && directory.DirectoryExists())
                return directory;
        }
        // Nothing exists, so the first known location is kept for the log to say where it was looked for.
        return NormalizeManifestsPath(candidates[0]);
    }

    private static string NormalizeManifestsPath(string path)
        => path.EndsWith(@"\Data", StringComparison.Ordinal) ? path + @"\Manifests" : path;

    internal static readonly List<Manifest> TestManifests = [];

    internal static async Task<List<Manifest>> GetGames()
        => await Task.Run(async () =>
        {
            Stopwatch timer = Stopwatch.StartNew();
            List<Manifest> games = new();

            foreach (Manifest test in TestManifests)
                if (games.All(g => g.CatalogNamespace != test.CatalogNamespace))
                    games.Add(test);

            string manifests = EpicManifestsPath;
            ProgramData.Log.Info($"[Epic] Manifests directory: {manifests ?? "(not found)"}", LogDestination.Scan);
            if (manifests.DirectoryExists())
            {
                ProgramData.Log.Info($"[Epic] Scanning manifests: {manifests}", LogDestination.Scan);
                foreach (string item in manifests.EnumerateDirectory("*.item"))
                {
                    if (Program.Canceled)
                        return games;
                    string json = item.ReadFile();
                    try
                    {
                        Manifest manifest = JsonConvert.DeserializeObject<Manifest>(json);
                        if (manifest is not null && (manifest.InstallLocation = manifest.InstallLocation.ResolvePath())
                                                 is not null
                                                 && games.All(g => g.CatalogNamespace != manifest.CatalogNamespace))
                        {
                            games.Add(manifest);
                            ProgramData.Log.Info($"[Epic] Detected game: {manifest.DisplayName} ({manifest.CatalogNamespace}) | Dir: {manifest.InstallLocation}", LogDestination.Scan);
                        }
                    }
                    catch
                    {
                        // ignored
                    }
                }
            }

            if (Program.Canceled)
                return games;
            ProgramData.Log.Info($"[Epic] New launcher data directory: {EpicNewLauncher.DataDirectory}",
                LogDestination.Scan);
            int beforeNewLauncher = games.Count;
            EpicNewLauncher.GetGames(games);
            int newLauncherCount = games.Count - beforeNewLauncher;
            if (newLauncherCount > 0)
                ProgramData.Log.Info($"[Epic] Found {newLauncherCount} game(s) from the new Epic Games Launcher",
                    LogDestination.Scan);
            int beforeHeroic = games.Count;
            await HeroicLibrary.GetGames(games);
            int heroicCount = games.Count - beforeHeroic;
            if (heroicCount > 0)
                ProgramData.Log.Info($"[Epic] Found {heroicCount} game(s) from Heroic Games Launcher", LogDestination.Scan);
            if (TestManifests.Count > 0)
                ProgramData.Log.Info($"[Epic] Injected {TestManifests.Count} test game(s).", LogDestination.Scan);
            timer.Stop();
            ProgramData.Log.Info($"[Epic] Total games detected: {games.Count} in {(timer.Elapsed.TotalSeconds >= 60 ? $"{timer.Elapsed.TotalSeconds / 60:F1} minutes" : $"{timer.Elapsed.TotalSeconds:F1}s")}", LogDestination.Scan);
            return games;
        });
}