using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CreamInstaller.Utility;

namespace CreamInstaller.Platforms.Ubisoft;

internal static class UbisoftLibrary
{
    internal static readonly List<(string gameId, string name, string gameDirectory)> TestGames = [];

    /// <summary>
    /// Ubisoft Connect has no native Mac client. Games only exist here as
    /// Wine/CrossOver installs. We scan the standard Ubisoft install root
    /// (~/Games/Ubisoft or a Wine prefix) for game folders containing
    /// uplay_r1/upc_r2 loader DLLs — the DLL-directory scan gates display anyway.
    /// </summary>
    internal static async Task<List<(string gameId, string name, string gameDirectory)>> GetGames()
        => await Task.Run(() =>
        {
            Stopwatch timer = Stopwatch.StartNew();
            List<(string gameId, string name, string gameDirectory)> games = new();
            string home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            string[] roots =
            [
                Path.Combine(home, "Games", "Ubisoft Game Launcher", "games"),
                Path.Combine(home, "Games", "Ubisoft"),
                Path.Combine(home, "Library", "Application Support", "Ubisoft"),
            ];
            foreach (string root in roots)
            {
                if (!root.DirectoryExists())
                    continue;
                foreach (string dir in root.EnumerateSubdirectories("*"))
                {
                    if (Program.Canceled)
                        break;
                    string resolved = dir.ResolvePath();
                    if (resolved is null)
                        continue;
                    string gameId = new DirectoryInfo(resolved).Name;
                    if (games.All(g => g.gameId != gameId))
                    {
                        games.Add((gameId, new DirectoryInfo(resolved).Name, resolved));
                        ProgramData.Log.Info($"[Ubisoft] Detected game: {new DirectoryInfo(resolved).Name} ({gameId}) | Dir: {resolved}", LogDestination.Scan);
                    }
                }
            }

            foreach ((string gameId, string name, string gameDirectory) testGame in
                     TestGames.Where(t => games.All(g => g.gameId != t.gameId)))
                games.Add(testGame);
            if (TestGames.Count > 0)
                ProgramData.Log.Info($"[Ubisoft] Injected {TestGames.Count} test game(s).", LogDestination.Scan);
            timer.Stop();
            ProgramData.Log.Info($"[Ubisoft] Total games detected: {games.Count} in {(timer.Elapsed.TotalSeconds >= 60 ? $"{timer.Elapsed.TotalSeconds / 60:F1} minutes" : $"{timer.Elapsed.TotalSeconds:F1}s")}", LogDestination.Scan);
            return games;
        });
}
