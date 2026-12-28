using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CreamInstaller.Utility;
using Microsoft.Win32;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace CreamInstaller.Platforms.Epic;

/// <summary>
/// Reads the installed games of the new Epic Games Launcher ("Launcher V2"), the Tauri based launcher
/// that replaced the old one in October 2026.
/// The old launcher kept one manifest file per installed game in
/// %ProgramData%\Epic\EpicGamesLauncher\Data\Manifests. The new one has no such folder, so the old way
/// of finding games finds nothing.
/// Where the games are known is layered, so that no single file has to be there:
/// Windows' installed apps has one entry per installed game, under
/// HKCU\Software\Microsoft\Windows\CurrentVersion\Uninstall\EpicGames-&lt;app name&gt;, with the game's name,
/// its install folder and its catalog namespace. The launcher writes that entry when it installs a game
/// and removes it when the game is uninstalled, and it lives in the registry, so it survives everything
/// the launcher does with its own data folder.
/// The launcher's own list of its library, in %LOCALAPPDATA%\com.epicgames.eglv2\installations.jsonl, is
/// an append-only log: a header line, then one JSON object per line, where the newest line of an
/// "installationId" is that install's state now and "deleted": true removes it. It knows what the
/// launcher is still downloading or updating, and it is what says that a game is an add-on of another game
/// or Fab content rather than a game of its own.
/// The log has no game names in it. They come from the old manifest the launcher kept when it took a game
/// over from the old launcher (import-scan\v1-items), from Windows' installed apps, from the launcher's
/// own caches, and last from the game's folder name.
/// </summary>
internal static class EpicNewLauncher
{
    private const string InstallLogFileName = "installations.jsonl";

    private const string PreviousInstallLogFileName = "installations.jsonl.prev";

    private const string InstalledAppsKey = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Uninstall";

    private const string InstalledAppPrefix = "EpicGames-";

    private static string dataDirectory;

    /// <summary>The folder the new launcher keeps its data in.</summary>
    internal static string DataDirectory
    {
        get
        {
            dataDirectory ??= FindDataDirectory();
            return dataDirectory;
        }
    }

    /// <summary>The log the new launcher keeps its installed games in.</summary>
    internal static string InstallLogPath => Path.Combine(DataDirectory, InstallLogFileName);

    /// <summary>Whether the new launcher is installed on this machine.</summary>
    internal static bool IsInstalled => InstallLogPath.FileExists() ||
        Path.Combine(DataDirectory, PreviousInstallLogFileName).FileExists() || ReadInstalledApps().Count > 0;

    /// <summary>Adds the games the new launcher has installed to the given list of manifests.</summary>
    internal static void GetGames(List<Manifest> games)
    {
        Dictionary<string, Installation> installations = ReadInstallations();
        Dictionary<string, InstalledApp> installedApps = ReadInstalledApps();
        if (installations.Count == 0 && installedApps.Count == 0)
            return;

        ProgramData.Log.Info(
            $"[Epic] New launcher: {installedApps.Count} installed game(s) in Windows' installed apps, {installations.Count} in the launcher's own list",
            LogDestination.Scan);

        Dictionary<string, CatalogItem> catalog = ReadCatalog();
        // A game the launcher is updating is written as an unfinished install, but the game is still there.
        HashSet<string> knownGames = ProgramData.ReadInstalledGames()
            .Where(record => record.Platform is Platform.Epic)
            .Select(record => record.Id)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        // The games the launcher's own list knows about.
        foreach (Installation installation in installations.Values)
        {
            if (Program.Canceled)
                return;
            if (installation.AddOn)
            {
                ProgramData.Log.Info(
                    $"[Epic] Skipping {installation.Namespace}: it is an add-on of another game",
                    LogDestination.Scan);
                continue;
            }
            if (installation.Fab)
            {
                ProgramData.Log.Info($"[Epic] Skipping {installation.Namespace}: it is Fab content",
                    LogDestination.Scan);
                continue;
            }
            if (string.IsNullOrWhiteSpace(installation.Namespace))
                continue;

            installedApps.TryGetValue(installation.Namespace, out InstalledApp installedApp);
            // The launcher kept the old manifest of every game it took over from the old launcher.
            JObject keptManifest = ReadKeptManifest(installation.Id);
            if (keptManifest is not null && !IsGame(keptManifest))
            {
                ProgramData.Log.Info(
                    $"[Epic] Skipping {installation.Namespace}: the manifest says it is not a game of its own",
                    LogDestination.Scan);
                continue;
            }
            if (catalog.TryGetValue(installation.ItemId, out CatalogItem catalogItem) &&
                (catalogItem.AddOn || catalogItem.NotAGame))
            {
                ProgramData.Log.Info(
                    $"[Epic] Skipping {installation.Namespace}: the catalog says it is not a game of its own",
                    LogDestination.Scan);
                continue;
            }

            string directory = ResolveDirectory(installation.Directory, installedApp?.InstallLocation,
                keptManifest is not null ? Text(keptManifest, "InstallLocation") : null);
            if (directory is null)
            {
                ProgramData.Log.Info(
                    $"[Epic] Skipping {installation.Namespace}: install directory not found: {installation.Directory}",
                    LogDestination.Scan);
                continue;
            }
            if (!installation.Complete && !knownGames.Contains(installation.Namespace))
            {
                ProgramData.Log.Info(
                    $"[Epic] Skipping {installation.Namespace}: the new launcher is still installing or updating it",
                    LogDestination.Scan);
                continue;
            }

            string name = ResolveName(keptManifest, installedApp, installation.ItemId, catalog, directory);
            if (name is null)
                continue;
            Add(games, name, installation.Namespace, directory);
        }

        // The games Windows' installed apps knows about but the launcher's own list does not, which is
        // what a machine whose list was deleted or reset looks like.
        HashSet<string> known = [.. installations.Values.Select(installation => installation.Namespace)];
        foreach (InstalledApp installedApp in installedApps.Values)
        {
            if (Program.Canceled)
                return;
            if (known.Contains(installedApp.Namespace))
                continue;
            string directory = ResolveDirectory(installedApp.InstallLocation, null, null);
            if (directory is null)
            {
                ProgramData.Log.Info(
                    $"[Epic] Skipping {installedApp.Namespace}: install directory not found: {installedApp.InstallLocation}",
                    LogDestination.Scan);
                continue;
            }
            string name = ResolveName(null, installedApp, installedApp.ItemId, catalog, directory);
            if (name is null)
                continue;
            Add(games, name, installedApp.Namespace, directory);
        }
    }

    /// <summary>One install of the new launcher, as its newest log line describes it.</summary>
    private sealed class Installation
    {
        internal string Id { get; init; }
        internal string Directory { get; init; }
        internal string Namespace { get; init; }
        internal string ItemId { get; init; }
        internal string AppName { get; init; }
        internal bool Complete { get; init; }
        internal bool AddOn { get; init; }
        internal bool Fab { get; init; }
    }

    /// <summary>What Windows' installed apps says about a game of the new launcher.</summary>
    private sealed class InstalledApp
    {
        internal string DisplayName { get; init; }
        internal string InstallLocation { get; init; }
        internal string Namespace { get; init; }
        internal string ItemId { get; init; }
        internal string AppName { get; init; }
    }

    /// <summary>What the launcher's caches say about a catalog item.</summary>
    private sealed class CatalogItem
    {
        internal string Title { get; init; }
        internal bool AddOn { get; init; }
        internal bool NotAGame { get; init; }
    }

    private static string FindDataDirectory()
    {
        List<string> candidates = [];
        // The new launcher publishes the folder it keeps its data in, the old one published its own.
        string registryPath = Registry.GetValue(@"HKEY_CURRENT_USER\Software\Epic Games\EpicGamesLauncher",
            "AppDataPath", null) as string;
        if (!string.IsNullOrWhiteSpace(registryPath))
            candidates.Add(registryPath);
        candidates.Add(Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "com.epicgames.eglv2"));
        foreach (string candidate in candidates)
            if (candidate.DirectoryExists())
                return candidate;
        return candidates[0];
    }

    /// <summary>
    /// The log's lines turned into the installs that are there now. The newest line of an installation is
    /// its state now, a deleted one is gone and a half written one is skipped.
    /// </summary>
    private static Dictionary<string, Installation> ReadInstallations()
    {
        Dictionary<string, Installation> installations = new(StringComparer.OrdinalIgnoreCase);
        string installLog = InstallLogPath;
        if (!installLog.FileExists())
            installLog = Path.Combine(DataDirectory, PreviousInstallLogFileName);
        if (!installLog.FileExists())
            return installations;

        foreach (string line in ReadLines(installLog))
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;
            JObject record;
            try
            {
                record = JObject.Parse(line);
            }
            catch (JsonException)
            {
                // The launcher writes the log while it runs, so its last line can be half written.
                continue;
            }
            string id = Text(record, "installationId");
            if (string.IsNullOrWhiteSpace(id))
                continue; // the header line
            if (IsTrue(record["deleted"]))
            {
                _ = installations.Remove(id);
                continue;
            }
            installations[id] = new Installation
            {
                Id = id,
                Directory = Text(record, "dir"),
                Namespace = Text(record, "namespace"),
                ItemId = Text(record, "itemId"),
                AppName = Text(record, "artifactId"),
                Complete = IsTrue(record["complete"]),
                AddOn = !string.IsNullOrWhiteSpace(Text(record, "parentInstallationId")),
                Fab = IsTrue(record["isFab"])
            };
        }
        return installations;
    }

    /// <summary>The launcher appends to the log while it runs, so it is read without locking it.</summary>
    private static IEnumerable<string> ReadLines(string path)
    {
        using FileStream stream = new(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        using StreamReader reader = new(stream);
        while (reader.ReadLine() is { } line)
            yield return line;
    }

    /// <summary>
    /// The games Windows' installed apps has. The launcher writes one entry per installed game, with the
    /// game's name, its install folder and its catalog namespace, and removes it when the game is gone.
    /// </summary>
    private static Dictionary<string, InstalledApp> ReadInstalledApps()
    {
        Dictionary<string, InstalledApp> apps = new(StringComparer.OrdinalIgnoreCase);
        string[] keyNames;
        try
        {
            using RegistryKey key = Registry.CurrentUser.OpenSubKey(
                @"Software\Microsoft\Windows\CurrentVersion\Uninstall");
            if (key is null)
                return apps;
            keyNames = key.GetSubKeyNames();
        }
        catch
        {
            return apps;
        }
        foreach (string keyName in keyNames)
        {
            if (!keyName.StartsWith(InstalledAppPrefix, StringComparison.OrdinalIgnoreCase))
                continue;
            string keyPath = InstalledAppsKey + "\\" + keyName;
            // The app id holds the catalog namespace, the catalog item and the app name.
            string[] appId = (Registry.GetValue(keyPath, "EpicAppId", null) as string)?.Split(':');
            if (appId is null || appId.Length != 3 || string.IsNullOrWhiteSpace(appId[0]))
                continue;
            apps[appId[0]] = new InstalledApp
            {
                Namespace = appId[0],
                ItemId = appId[1],
                AppName = appId[2],
                DisplayName = Registry.GetValue(keyPath, "DisplayName", null) as string,
                InstallLocation = Registry.GetValue(keyPath, "InstallLocation", null) as string
            };
        }
        return apps;
    }

    /// <summary>
    /// The old manifest the launcher kept for a game it took over from the old launcher. It holds the
    /// game's real name and what kind of app it is.
    /// </summary>
    private static JObject ReadKeptManifest(string installationId)
    {
        if (string.IsNullOrWhiteSpace(installationId))
            return null;
        string path = Path.Combine(DataDirectory, "import-scan", "v1-items", installationId + ".item");
        string content = path.ReadFile();
        if (string.IsNullOrWhiteSpace(content))
            return null;
        try
        {
            return JObject.Parse(content);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// <summary>What the launcher's caches say about each catalog item.</summary>
    private static Dictionary<string, CatalogItem> ReadCatalog()
    {
        Dictionary<string, CatalogItem> items = new(StringComparer.OrdinalIgnoreCase);
        // The caches are kept per environment, the live one being "prod".
        string cacheDirectory = Path.Combine(DataDirectory, "cache");
        if (!cacheDirectory.DirectoryExists())
            return items;
        foreach (string environment in cacheDirectory.EnumerateSubdirectories("*"))
        {
            ReadCatalogCache(Path.Combine(environment, "catalog-cache.json"), items);
            // The account library caches hold the title of what the signed in account owns.
            string accountDirectory = Path.Combine(environment, "account");
            if (!accountDirectory.DirectoryExists())
                continue;
            foreach (string libraryCache in accountDirectory.EnumerateDirectory("library-cache.json", true))
                ReadLibraryCache(libraryCache, items);
        }
        return items;
    }

    /// <summary>Reads the cache that holds what every catalog item is.</summary>
    private static void ReadCatalogCache(string path, Dictionary<string, CatalogItem> items)
    {
        string content = path.ReadFile();
        if (string.IsNullOrWhiteSpace(content))
            return;
        try
        {
            if (JObject.Parse(content)["items"] is not JObject entries)
                return;
            foreach (JProperty entry in entries.Properties())
            {
                if (entry.Value["item"] is not JObject item)
                    continue;
                bool addOn = item["mainGameItem"] is JObject;
                bool notAGame = false;
                if (item["categories"] is JArray categories && categories.Count > 0)
                {
                    List<string> paths = [.. categories.Select(category => Text(category, "path"))];
                    notAGame = !paths.Contains("games");
                    addOn |= paths.Contains("addons");
                }
                items[entry.Name] = new CatalogItem
                {
                    Title = Text(item, "title"), AddOn = addOn, NotAGame = notAGame
                };
            }
        }
        catch (JsonException)
        {
            // ignored
        }
    }

    /// <summary>Reads the cache that holds the title of what the signed in account owns.</summary>
    private static void ReadLibraryCache(string path, Dictionary<string, CatalogItem> items)
    {
        string content = path.ReadFile();
        if (string.IsNullOrWhiteSpace(content))
            return;
        try
        {
            if (JObject.Parse(content)["items"] is not JArray entries)
                return;
            foreach (JToken entry in entries)
            {
                string title = Text(entry, "title");
                if (string.IsNullOrWhiteSpace(title) || entry["appId"] is not JObject appId)
                    continue;
                string itemId = Text(appId, "itemId");
                if (string.IsNullOrWhiteSpace(itemId))
                    continue;
                if (items.TryGetValue(itemId, out CatalogItem known))
                {
                    if (string.IsNullOrWhiteSpace(known.Title))
                        items[itemId] = new CatalogItem
                        {
                            Title = title, AddOn = known.AddOn, NotAGame = known.NotAGame
                        };
                }
                else
                    items[itemId] = new CatalogItem { Title = title };
            }
        }
        catch (JsonException)
        {
            // ignored
        }
    }

    /// <summary>Whether the given old manifest describes a game and not an add-on or an engine.</summary>
    private static bool IsGame(JObject manifest)
    {
        string mainGameAppName = Text(manifest, "MainGameAppName");
        string appName = Text(manifest, "AppName");
        if (!string.IsNullOrWhiteSpace(mainGameAppName) &&
            !mainGameAppName.Equals(appName, StringComparison.OrdinalIgnoreCase))
            return false; // an add-on of another game
        if (manifest["AppCategories"] is JArray categories && categories.Count > 0)
        {
            List<string> paths = [.. categories.Select(StringValue)];
            return paths.Contains("games");
        }
        return true;
    }

    /// <summary>
    /// The folder the game is installed in, with every junction and symbolic link in it expanded. The
    /// first of the given folders that is there is the one the game is in.
    /// </summary>
    private static string ResolveDirectory(params string[] candidates)
    {
        foreach (string candidate in candidates)
        {
            if (string.IsNullOrWhiteSpace(candidate))
                continue;
            string directory = candidate.ResolvePath();
            if (directory is not null)
                return directory;
        }
        return null;
    }

    /// <summary>The name to show for a game, taken from the first source that has one.</summary>
    private static string ResolveName(JObject keptManifest, InstalledApp installedApp, string itemId,
        Dictionary<string, CatalogItem> catalog, string directory)
    {
        string name = keptManifest is not null ? Text(keptManifest, "DisplayName") : null;
        if (string.IsNullOrWhiteSpace(name) && installedApp is not null)
            name = installedApp.DisplayName;
        if (string.IsNullOrWhiteSpace(name) && catalog.TryGetValue(itemId, out CatalogItem catalogItem))
            name = catalogItem.Title;
        if (string.IsNullOrWhiteSpace(name))
            name = Path.GetFileName(directory.TrimEnd('\\', '/'));
        return string.IsNullOrWhiteSpace(name) ? null : name;
    }

    private static void Add(List<Manifest> games, string name, string @namespace, string directory)
    {
        Manifest manifest = new()
        {
            DisplayName = name, CatalogNamespace = @namespace, InstallLocation = directory
        };
        if (games.All(game => game.CatalogNamespace != manifest.CatalogNamespace))
        {
            games.Add(manifest);
            ProgramData.Log.Info(
                $"[Epic] Detected game: {manifest.DisplayName} ({manifest.CatalogNamespace}) | Dir: {manifest.InstallLocation}",
                LogDestination.Scan);
        }
    }

    private static string Text(JToken token, string property)
        => token is JObject object_ && object_[property] is JToken value ? StringValue(value) : null;

    private static string StringValue(JToken token)
        => token is not null && token.Type is JTokenType.String ? token.Value<string>() : null;

    private static bool IsTrue(JToken token)
        => token is not null && token.Type is JTokenType.Boolean && token.Value<bool>();
}
