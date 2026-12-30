using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CreamInstaller.Platforms.Epic.Heroic;
using CreamInstaller.Utility;
using Newtonsoft.Json;

namespace CreamInstaller.Platforms.Epic;

internal static class EpicLibrary
{
    private static string epicManifestsPath;

    /// <summary>
    /// macOS Epic Games Launcher manifests live under:
    ///   ~/Library/Application Support/Epic/EpicGamesLauncher/Data/Manifests
    /// (the native Mac launcher; mods-metadata dir equivalent).
    /// Wine/Heroic Epic installs are handled via HeroicLibrary instead.
    /// </summary>
    internal static string EpicManifestsPath
    {
        get
        {
            epicManifestsPath ??= ResolveManifestsPath();
            return epicManifestsPath?.ResolvePath();
        }
    }

    private static string ResolveManifestsPath()
    {
        string home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        string[] candidates =
        [
            Path.Combine(home, "Library", "Application Support", "Epic", "EpicGamesLauncher", "Data", "Manifests"),
            Path.Combine(home, "Library", "Application Support", "Epic Games", "EpicGamesLauncher", "Data", "Manifests"),
        ];
        foreach (string candidate in candidates)
            if (candidate.DirectoryExists())
                return candidate;
        return null;
    }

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
