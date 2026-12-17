using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Windows.Forms;
using CreamInstaller.Utility;

namespace CreamInstaller.Resources;

internal static class Resources
{
    private static HashSet<string> embeddedResources;

    private static readonly Dictionary<ResourceIdentifier, HashSet<string>> ResourceMD5s = new()
    {
        [ResourceIdentifier.Koaloader] = Koaloader.ResourceMD5s[ResourceIdentifier.Koaloader],
        [ResourceIdentifier.EpicOnlineServices32] = ScreamAPI.ResourceMD5s[ResourceIdentifier.EpicOnlineServices32],
        [ResourceIdentifier.EpicOnlineServices64] = ScreamAPI.ResourceMD5s[ResourceIdentifier.EpicOnlineServices64],
        [ResourceIdentifier.Steamworks32] = CreamAPI.ResourceMD5s[ResourceIdentifier.Steamworks32]
            .Union(SmokeAPI.ResourceMD5s[ResourceIdentifier.Steamworks32]).ToHashSet(),
        [ResourceIdentifier.Steamworks64] = CreamAPI.ResourceMD5s[ResourceIdentifier.Steamworks64]
            .Union(SmokeAPI.ResourceMD5s[ResourceIdentifier.Steamworks64]).ToHashSet(),
        [ResourceIdentifier.Uplay32] = UplayR1.ResourceMD5s[ResourceIdentifier.Uplay32],
        [ResourceIdentifier.Uplay64] = UplayR1.ResourceMD5s[ResourceIdentifier.Uplay64],
        [ResourceIdentifier.Upc32] = UplayR2.ResourceMD5s[ResourceIdentifier.Upc32],
        [ResourceIdentifier.Upc64] = UplayR2.ResourceMD5s[ResourceIdentifier.Upc64]
    };

    internal static HashSet<string> EmbeddedResources
    {
        get
        {
            if (embeddedResources is not null)
                return embeddedResources;
            string[] names = Assembly.GetExecutingAssembly().GetManifestResourceNames();
            embeddedResources = [];
            foreach (string resourceName in names.Where(n =>
                         n.StartsWith("CreamInstaller.Resources.", StringComparison.Ordinal)))
                _ = embeddedResources.Add(resourceName[25..]);
            return embeddedResources;
        }
    }

    internal static void WriteManifestResource(this string resourceIdentifier, string filePath)
    {
        ProgramData.Log.Info($"[Resources] Writing manifest resource: {resourceIdentifier} -> {filePath}", LogDestination.Scan);
        while (!Program.Canceled)
            try
            {
                using Stream resource = Assembly.GetExecutingAssembly()
                    .GetManifestResourceStream("CreamInstaller.Resources." + resourceIdentifier);
                Path.GetDirectoryName(filePath)?.CreateDirectory();
                using FileStream file = new(filePath, FileMode.Create, FileAccess.Write);
                resource?.CopyTo(file);
                filePath.InvalidateMd5Cache();
                break;
            }
            catch (Exception e)
            {
                ProgramData.Log.Error($"[Resources] Failed to write manifest resource: {resourceIdentifier} -> {filePath}", e);
                if (filePath.IOWarn("Failed to write a crucial manifest resource (" + resourceIdentifier + ")", e) is
                    not DialogResult.OK)
                    break;
            }
    }

    internal static bool WriteResource(this byte[] resource, string filePath)
    {
        ProgramData.Log.Info($"[Resources] Writing resource ({resource.Length} bytes) -> {filePath}", LogDestination.Scan);
        while (!Program.Canceled)
            try
            {
                Path.GetDirectoryName(filePath)?.CreateDirectory();
                using FileStream fileStream = new(filePath, FileMode.Create, FileAccess.Write);
                fileStream.Write(resource);
                filePath.InvalidateMd5Cache();
                return true;
            }
            catch (Exception e)
            {
                ProgramData.Log.Error($"[Resources] Failed to write resource -> {filePath}", e);
                if (filePath.IOWarn("Failed to write a crucial resource", e) is not DialogResult.OK)
                    break;
            }

        return false;
    }

    internal static bool TryGetFileBinaryType(this string path, out BinaryType binaryType) =>
        NativeImports.GetBinaryType(path, out binaryType);

    internal static async Task<List<(string directory, BinaryType binaryType)>> GetExecutableDirectories(
        this string rootDirectory, bool filterCommon = false,
        Func<string, bool> validFunc = null)
        => await Task.Run(async ()
            => (await rootDirectory.GetExecutables(filterCommon, validFunc)
                ?? (filterCommon || validFunc is not null ? await rootDirectory.GetExecutables() : null))?.Select(e =>
            {
                e.path = Path.GetDirectoryName(e.path);
                return e;
            }).DistinctBy(e => e.path).ToList() ?? []);

    internal static async Task<List<(string path, BinaryType binaryType)>> GetExecutables(this string rootDirectory,
        bool filterCommon = false,
        Func<string, bool> validFunc = null)
        => await Task.Run(() =>
        {
            List<(string path, BinaryType binaryType)> executables = [];
            if (Program.Canceled || !rootDirectory.DirectoryExists())
                return null;
            foreach (string path in rootDirectory.EnumerateDirectory("*.exe", true))
            {
                if (Program.Canceled)
                    return null;
                if (executables.All(e => e.path != path) && (!filterCommon ||
                                                             !rootDirectory.IsCommonIncorrectExecutable(path))
                                                         && (validFunc is null || validFunc(path)) &&
                                                         path.TryGetFileBinaryType(out BinaryType binaryType) &&
                                                         binaryType is BinaryType.BIT64 or BinaryType.BIT32)
                    executables.Add((path, binaryType));
            }

            return executables.Count > 0 ? executables : null;
        });

    internal static bool IsCommonIncorrectExecutable(this string rootDirectory, string path)
    {
        string subPath = path[rootDirectory.Length..].ToUpperInvariant();
        return subPath.Contains("SETUP") || subPath.Contains("REDIST") || subPath.Contains("SUPPORT")
               || subPath.Contains("CRASH") && (subPath.Contains("PAD") || subPath.Contains("REPORT")) ||
               subPath.Contains("HELPER") || subPath.Contains("CEFPROCESS")
               || subPath.Contains("ZFGAMEBROWSER") || subPath.Contains("MONO") || subPath.Contains("PLUGINS") ||
               subPath.Contains("MODDING")
               || subPath.Contains("MOD") && subPath.Contains("MANAGER") || subPath.Contains("BATTLEYE") ||
               subPath.Contains("ANTICHEAT");
    }

    internal static async Task<HashSet<string>> GetDllDirectoriesFromGameDirectory(this string gameDirectory,
        Platform platform)
        => await Task.Run(() =>
        {
            HashSet<string> dllDirectories = [];
            if (Program.Canceled || !gameDirectory.DirectoryExists())
                return null;
            foreach (string directory in gameDirectory.EnumerateSubdirectories("*", true).Append(gameDirectory))
            {
                if (Program.Canceled)
                    return null;
                string subDirectory = directory.ResolvePath();
                if (subDirectory is null || dllDirectories.Contains(subDirectory))
                    continue;
                bool koaloaderInstalled = Koaloader.AutoLoadDLLs
                    .Select(pair => directory + @"\" + pair.dll)
                    .Concat(Koaloader.PayloadDLLs.Select(dll => directory + @"\" + dll))
                    .Any(path => path.FileExists() && path.IsResourceFile());
                if (platform is Platform.Steam or Platform.Paradox)
                {
                    subDirectory.GetSmokeApiComponents(out string api, out string api_o, out string api64,
                        out string api64_o, out string old_config,
                        out string config, out string old_log, out string log, out string cache);
                    if (api.FileExists() || api_o.FileExists() || api64.FileExists() || api64_o.FileExists()
                        || (old_config.FileExists() || config.FileExists() || old_log.FileExists() ||
                            log.FileExists() || cache.FileExists())
                        && !koaloaderInstalled)
                        _ = dllDirectories.Add(subDirectory);
                }

                if (platform is Platform.Epic or Platform.Paradox)
                {
                    subDirectory.GetScreamApiComponents(out string api32, out string api32_o, out string api64,
                        out string api64_o, out string old_config, out string config,
                        out string old_log, out string log);
                    if (api32.FileExists() || api32_o.FileExists() || api64.FileExists() || api64_o.FileExists()
                        || (config.FileExists() || log.FileExists()) && !koaloaderInstalled)
                        _ = dllDirectories.Add(subDirectory);
                }

                if (platform is Platform.Ubisoft)
                {
                    subDirectory.GetUplayR1Components(out string api32, out string api32_o, out string api64,
                        out string api64_o, out string config,
                        out string log);
                    if (api32.FileExists() || api32_o.FileExists() || api64.FileExists() || api64_o.FileExists()
                        || (config.FileExists() || log.FileExists()) && !koaloaderInstalled)
                        _ = dllDirectories.Add(subDirectory);
                    subDirectory.GetUplayR2Components(out string old_api32, out string old_api64, out api32,
                        out api32_o, out api64, out api64_o, out config,
                        out log);
                    if (old_api32.FileExists() || old_api64.FileExists() || api32.FileExists() ||
                        api32_o.FileExists() || api64.FileExists()
                        || api64_o.FileExists() || (config.FileExists() || log.FileExists()) && !koaloaderInstalled)
                        _ = dllDirectories.Add(subDirectory);
                }
            }

            return dllDirectories.Count > 0 ? dllDirectories : null;
        });

    private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, string> Md5HashCache = new();

    /// <summary>Drops the cached hash of a file, so a replaced or deleted file is hashed again.</summary>
    internal static void InvalidateMd5Cache(this string filePath) => _ = Md5HashCache.TryRemove(filePath, out _);

#pragma warning disable CA5351
    internal static string ComputeMD5(this string filePath)
    {
        if (Md5HashCache.TryGetValue(filePath, out string cached))
            return cached;
        string hash = filePath.FileExists() && filePath.ReadFileBytes(true) is { } bytes
            ? BitConverter.ToString(MD5.HashData(bytes)).Replace("-", "").ToUpperInvariant()
            : null;
        Md5HashCache[filePath] = hash;
        return hash;
    }
#pragma warning restore CA5351

    /// <summary>The hash of an embedded resource, used to keep a file that already matches it.</summary>
    internal static string GetManifestResourceMD5(this string resourceIdentifier)
    {
        using Stream resource = Assembly.GetExecutingAssembly()
            .GetManifestResourceStream("CreamInstaller.Resources." + resourceIdentifier);
        if (resource is null)
            return null;
        using MemoryStream buffer = new();
        resource.CopyTo(buffer);
#pragma warning disable CA5351
        return BitConverter.ToString(MD5.HashData(buffer.ToArray())).Replace("-", "").ToUpperInvariant();
#pragma warning restore CA5351
    }

    /// <summary>Whether the file already is the given embedded resource, so it does not have to be written.</summary>
    internal static bool MatchesManifestResource(this string filePath, string resourceIdentifier)
        => !string.IsNullOrWhiteSpace(resourceIdentifier) && filePath.FileExists() &&
           filePath.ComputeMD5() == resourceIdentifier.GetManifestResourceMD5();

    internal static bool IsResourceFile(this string filePath, ResourceIdentifier identifier)
        => filePath.ComputeMD5() is { } hash && ResourceMD5s[identifier].Contains(hash);

    internal static bool IsResourceFile(this string filePath) => filePath.ComputeMD5() is { } hash &&
                                                                 ResourceMD5s.Values.Any(
                                                                     hashes => hashes.Contains(hash));

    internal enum BinaryType
    {
        Unknown = -1,
        BIT32 = 0,
        BIT64 = 6
    }

    internal enum ResourceIdentifier
    {
        Koaloader,
        Steamworks32,
        Steamworks64,
        EpicOnlineServices32,
        EpicOnlineServices64,
        Uplay32,
        Uplay64,
        Upc32,
        Upc64
    }
}