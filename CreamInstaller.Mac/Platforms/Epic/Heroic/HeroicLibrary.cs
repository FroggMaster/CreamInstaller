using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CreamInstaller.Utility;
using Newtonsoft.Json.Linq;

namespace CreamInstaller.Platforms.Epic.Heroic;

internal static class HeroicLibrary
{
    /// <summary>
    /// Heroic on macOS stores config under ~/Library/Application Support/heroic
    /// (Legendary library cache at store_cache/legendary_library.json).
    /// Also checks the Linux-style ~/.config/heroic for completeness.
    /// </summary>
    internal static readonly string HeroicLibraryPath = ResolveHeroicLibraryPath();

    private static string ResolveHeroicLibraryPath()
    {
        string home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        string[] candidates =
        [
            Path.Combine(home, "Library", "Application Support", "heroic", "store_cache", "legendary_library.json"),
            Path.Combine(home, ".config", "heroic", "store_cache", "legendary_library.json"),
        ];
        foreach (string candidate in candidates)
            if (candidate.FileExists())
                return candidate;
        return candidates[0];
    }

    internal static async Task GetGames(List<Manifest> games)
        => await Task.Run(() =>
        {
            string libraryPath = HeroicLibraryPath;
            if (!libraryPath.FileExists())
                return;
            string libraryJson = libraryPath.ReadFile();
            try
            {
                JObject library = JObject.Parse(libraryJson);
                if (!library.TryGetValue("library", out JToken libraryToken) || libraryToken is not JArray libraryArray)
                    return;
                foreach (JToken token in libraryArray)
                    try
                    {
                        HeroicAppData appData = token.ToObject<HeroicAppData>();
                        if (appData is null || string.IsNullOrWhiteSpace(appData.Install.InstallPath =
                                appData.Install.InstallPath.ResolvePath()))
                            continue;
                        Manifest manifest = new()
                        {
                            DisplayName = appData.Title, CatalogNamespace = appData.Namespace,
                            InstallLocation = appData.Install.InstallPath
                        };
                        if (games.All(g => g.CatalogNamespace != manifest.CatalogNamespace))
                            games.Add(manifest);
                    }
                    catch
                    {
                        // ignored
                    }
            }
            catch
            {
                // ignored
            }
        });
}
