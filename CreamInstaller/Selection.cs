using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using CreamInstaller.Forms;
using CreamInstaller.Platforms.Epic;
using CreamInstaller.Platforms.Steam;
using CreamInstaller.Platforms.Ubisoft;
using CreamInstaller.Resources;
using CreamInstaller.Utility;
using static CreamInstaller.Resources.Resources;
using ProxyKindType = CreamInstaller.Utility.ProxyKind;
namespace CreamInstaller;

public enum Platform
{
    None = 0,
    Paradox,
    Steam,
    Epic,
    Ubisoft
}

/// <summary>A selectable proxy DLL together with the mechanism that injects the unlocker.</summary>
internal readonly record struct ProxyOption(string Name, ProxyKind Kind)
{
    internal string FileName => Name + ".dll";

    internal string DisplayName => $"{FileName} ({(Kind == ProxyKind.Native ? "Native" : "Koaloader")})";
}

internal sealed class Selection : IEquatable<Selection>
{
    internal const string DefaultProxy = "winmm";

    private static readonly HashSet<string> ProxyModuleNames = BuildProxyModuleNames();

    internal static readonly ConcurrentDictionary<Selection, byte> All = new();

    internal readonly ConcurrentDictionary<string, SelectionDLC> DLCById = new();
    internal readonly HashSet<string> DllDirectories;
    internal readonly List<(string directory, BinaryType binaryType)> ExecutableDirectories;
    internal readonly HashSet<Selection> ExtraSelections = [];
    internal readonly string Id;
    internal readonly string Name;
    internal readonly Platform Platform;
    internal readonly string RootDirectory;
    internal readonly TreeNode TreeNode;
    internal string Icon;
    internal bool UseExtraProtection;
    internal bool UseProxy;
    internal string Proxy;
    internal ProxyKindType ProxyKind;
    internal bool ProxyExplicitlySet;
    internal string Product;
    internal string Publisher;
    internal string SubIcon;
    internal string Website;
    internal InstalledUnlocker InstalledUnlocker;
    internal string ConfigDefaultAppStatus; // "unlocked", "locked", or "original" from existing SmokeAPI config (null if no config)
    internal bool SteamApiDllMissing;

    private ProxyOption? defaultProxyOption;
    private string primaryExecutablePath;
    private bool primaryExecutableResolved;
    private BinaryType primaryExecutableBinaryType = BinaryType.Unknown;
    private bool primaryExecutableBinaryTypeResolved;
    private IReadOnlyList<(string directory, BinaryType binaryType)> cachedProxyDirectories;

    /// <summary>Native proxies only exist where a Steamworks unlocker is actually deployed.</summary>
    private bool NativeProxiesAvailable => Platform is Platform.Steam ||
                                          Platform is Platform.Paradox &&
                                          ExtraSelections.Any(s => s.Platform is Platform.Steam);

    /// <summary>
    /// Koaloader cannot inject CreamAPI, so Steam/Paradox selections only offer Koaloader proxies when
    /// SmokeAPI is the active Steam unlocker. Epic and Ubisoft always require Koaloader.
    /// </summary>
    internal bool KoaloaderProxiesAvailable => Platform switch
    {
        Platform.Epic or Platform.Ubisoft => true,
        Platform.Steam => Program.UseSmokeAPI,
        Platform.Paradox => !NativeProxiesAvailable || Program.UseSmokeAPI,
        _ => false
    };

    /// <summary>All proxy choices for this selection, native options first.</summary>
    internal IEnumerable<ProxyOption> GetAvailableProxies()
    {
        List<ProxyOption> options = [];
        if (NativeProxiesAvailable)
        {
            IEnumerable<string> nativeProxies = Program.UseSmokeAPI ? SmokeAPI.ProxyDLLs : CreamAPI.ProxyDLLs;
            options.AddRange(nativeProxies.Select(name => new ProxyOption(name, ProxyKindType.Native)));
        }

        if (KoaloaderProxiesAvailable)
        {
            (bool has32, bool has64) = GetProxyTargetBinaryTypes();
            options.AddRange(Koaloader.GetProxyNames()
                .Where(name => IsProxyBitnessCompatible(name, has32, has64))
                .Select(name => new ProxyOption(name, ProxyKindType.Koaloader)));
        }

        return options;
    }

    /// <summary>
    /// Resolves the proxy to install. Malformed, currently unavailable, or architecture-restricted saved
    /// names that cannot serve every intended executable directory fall back to the default proxy, which
    /// exists for both architectures, so the install always proceeds with a writable proxy.
    /// </summary>
    internal ProxyOption ResolveInstallProxyOption(out string error)
    {
        error = null;
        if (Proxy is not null && !IsKnownProxyName(Proxy))
        {
            ProgramData.Log.Warn($"[Selection] Ignoring unknown saved proxy '{Proxy}' | Game: {Name} ({Id})");
            Proxy = null;
            defaultProxyOption = null;
        }

        ProxyOption option = GetSelectedProxyOption(true);
        if (!IsProxyOptionAvailable(option))
        {
            ProgramData.Log.Warn(
                $"[Selection] Saved proxy '{option.Name}' ({option.Kind}) is unavailable; using the default | Game: {Name} ({Id})");
            Proxy = null;
            defaultProxyOption = null;
            option = GetSelectedProxyOption(true);
        }

        if (option.Kind == ProxyKindType.Koaloader)
        {
            BinaryType proxyBinaryType = Koaloader.GetProxyBinaryType(option.Name);
            (bool has32, bool has64) = GetProxyTargetBinaryTypes();
            bool incompatible = proxyBinaryType is BinaryType.BIT32 && has64 ||
                                proxyBinaryType is BinaryType.BIT64 && has32;
            if (incompatible)
            {
                // One proxy DLL per directory cannot serve every target architecture, so an
                // architecture-restricted proxy is replaced by the default instead of blocking the install.
                ProgramData.Log.Warn(
                    $"[Selection] Proxy '{option.Name}.dll' is available only for " +
                    $"{(proxyBinaryType == BinaryType.BIT32 ? "32-bit" : "64-bit")} executables and cannot serve " +
                    $"every executable directory of {Name}; using the default proxy | Game: {Name} ({Id})");
                Proxy = null;
                defaultProxyOption = new ProxyOption(DefaultProxy,
                    NativeProxiesAvailable ? ProxyKindType.Native : ProxyKindType.Koaloader);
                option = GetSelectedProxyOption(true);
            }
        }

        return option;
    }

    private static bool IsKnownProxyName(string name)
        => !string.IsNullOrWhiteSpace(name) &&
           (CreamAPI.ProxyDLLs.Contains(name, StringComparer.OrdinalIgnoreCase) ||
            SmokeAPI.ProxyDLLs.Contains(name, StringComparer.OrdinalIgnoreCase) ||
            Koaloader.GetProxyNames().Contains(name, StringComparer.OrdinalIgnoreCase));

    private bool IsProxyOptionAvailable(ProxyOption option)
    {
        if (option.Kind is not (ProxyKindType.Native or ProxyKindType.Koaloader))
            return false;
        if (option.Kind == ProxyKindType.Native)
        {
            if (!NativeProxiesAvailable)
                return false;
            IEnumerable<string> nativeProxies = Program.UseSmokeAPI ? SmokeAPI.ProxyDLLs : CreamAPI.ProxyDLLs;
            return nativeProxies.Contains(option.Name, StringComparer.OrdinalIgnoreCase);
        }

        return KoaloaderProxiesAvailable &&
               Koaloader.GetProxyNames().Contains(option.Name, StringComparer.OrdinalIgnoreCase);
    }

    private static bool IsProxyBitnessCompatible(string proxyName, bool has32, bool has64)
    {
        BinaryType binaryType = Koaloader.GetProxyBinaryType(proxyName);
        return binaryType switch
        {
            BinaryType.BIT32 => has32 && !has64,
            BinaryType.BIT64 => has64 && !has32,
            _ => true
        };
    }

    private static HashSet<string> BuildProxyModuleNames()
    {
        HashSet<string> names = new(StringComparer.OrdinalIgnoreCase);
        foreach (string proxy in CreamAPI.ProxyDLLs.Concat(SmokeAPI.ProxyDLLs).Concat(Koaloader.GetProxyNames()))
        {
            if (string.IsNullOrWhiteSpace(proxy))
                continue;
            _ = names.Add(proxy.EndsWith(".dll", StringComparison.OrdinalIgnoreCase) ? proxy : proxy + ".dll");
        }

        return names;
    }

    /// <summary>
    /// The directories that should receive the proxy DLL. A directory can hold only one proxy DLL per
    /// file name, so a directory is only clearly identifiable as the proxy host when its executable
    /// loads a proxy-capable module (directly or through a DLL in the same folder). When that cannot
    /// identify a single directory, every directory containing a game executable is targeted instead.
    /// </summary>
    internal IReadOnlyList<(string directory, BinaryType binaryType)> GetProxyDirectories()
    {
        if (cachedProxyDirectories is not null)
            return cachedProxyDirectories;
        List<(string directory, BinaryType binaryType)> candidates = [];
        HashSet<string> candidateDirectories = new(StringComparer.OrdinalIgnoreCase);
        foreach ((string directory, BinaryType binaryType) in ExecutableDirectories ?? [])
            AddProxyCandidate(directory, binaryType);
        string primary = PrimaryExecutablePath;
        string primaryDirectory = Path.GetDirectoryName(primary);
        AddProxyCandidate(primaryDirectory, PrimaryExecutableBinaryType);

        List<(string directory, BinaryType binaryType)> directories = [];
        List<(string directory, BinaryType binaryType)> proxyHosts = [];
        foreach ((string directory, BinaryType discoveredBinaryType) in candidates)
        {
            if (Program.Canceled)
                break;
            List<(string path, BinaryType binaryType, long size)> executables =
                GetDirectoryGameExecutables(directory, RootDirectory);
            if (executables.Count == 0)
                continue;
            BinaryType binaryType = ResolveDirectoryBinaryType(directory, discoveredBinaryType, executables);
            (string directory, BinaryType binaryType) target = (directory, binaryType);
            directories.Add(target);
            if (DirectoryImportsProxyModule(directory, executables))
                proxyHosts.Add(target);
        }

        // Deploy only to the folder that clearly loads a proxy when there is exactly one. Otherwise the
        // right folder cannot be chosen reliably, so proxy every directory that contains a game executable.
        IReadOnlyList<(string directory, BinaryType binaryType)> result = proxyHosts.Count == 1 ? proxyHosts : directories;
        if (!Program.Canceled)
            cachedProxyDirectories = result;
        return result;

        void AddProxyCandidate(string directory, BinaryType binaryType)
        {
            if (string.IsNullOrWhiteSpace(directory) || !directory.DirectoryExists() ||
                !candidateDirectories.Add(directory))
                return;
            candidates.Add((directory, binaryType));
        }
    }

    /// <summary>
    /// Whether a game executable in a directory loads any known proxy DLL directly, or loads a DLL from
    /// the same directory that does. A proxy DLL placed elsewhere is not loaded by the executable.
    /// </summary>
    private static bool DirectoryImportsProxyModule(
        string directory, IEnumerable<(string path, BinaryType binaryType, long size)> executables)
    {
        foreach ((string path, BinaryType _, long _) in executables)
        {
            if (!PeImports.TryGetImportedModules(path, out HashSet<string> imports) || imports.Count == 0)
                continue;
            if (imports.Overlaps(ProxyModuleNames))
                return true;
            foreach (string module in imports)
            {
                if (!module.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))
                    continue;
                string localModule = Path.Combine(directory, module);
                if (!localModule.FileExists() ||
                    string.Equals(localModule, path, StringComparison.OrdinalIgnoreCase) ||
                    !PeImports.TryGetImportedModules(localModule, out HashSet<string> moduleImports))
                    continue;
                if (moduleImports.Overlaps(ProxyModuleNames))
                    return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Resolves the single architecture a proxy DLL targets in a directory. The primary game executable
    /// anchors the choice so mixed directories are proxied for the executable the game actually launches.
    /// </summary>
    private BinaryType ResolveDirectoryBinaryType(string directory, BinaryType discoveredBinaryType,
        List<(string path, BinaryType binaryType, long size)> executables = null)
    {
        executables ??= GetDirectoryGameExecutables(directory, RootDirectory);
        if (executables.Count == 0)
            return discoveredBinaryType;
        BinaryType anchor = BinaryType.Unknown;
        string primary = PrimaryExecutablePath;
        if (primary is not null &&
            string.Equals(Path.GetDirectoryName(primary), directory, StringComparison.OrdinalIgnoreCase))
            anchor = PrimaryExecutableBinaryType;
        return ResolveTargetBinaryType(executables, anchor);
    }

    /// <summary>
    /// Picks the single architecture a proxy DLL must target in a directory. A directory can hold only
    /// one proxy DLL per file name, so a mixed directory is anchored to the primary game executable
    /// when that executable lives in the directory, and otherwise to the largest executable in it.
    /// </summary>
    internal static BinaryType ResolveTargetBinaryType(
        IReadOnlyList<(string path, BinaryType binaryType, long size)> executables, BinaryType anchorBinaryType)
    {
        if (executables is null || executables.Count == 0)
            return BinaryType.Unknown;
        bool has32 = executables.Any(e => e.binaryType is BinaryType.BIT32);
        bool has64 = executables.Any(e => e.binaryType is BinaryType.BIT64);
        if (has32 && !has64)
            return BinaryType.BIT32;
        if (has64 && !has32)
            return BinaryType.BIT64;
        if (!has32 && !has64)
            return BinaryType.Unknown;
        if (anchorBinaryType is BinaryType.BIT32 or BinaryType.BIT64)
            return anchorBinaryType;
        return executables.OrderByDescending(e => e.size).First().binaryType;
    }

    /// <summary>
    /// Actual game executables directly inside a directory, with their architecture and size. Installers,
    /// uninstallers, and executables recognized as common incorrect helpers are ignored so they cannot
    /// make a game directory look mixed or steer the proxy to the wrong bitness.
    /// </summary>
    private static List<(string path, BinaryType binaryType, long size)> GetDirectoryGameExecutables(
        string directory, string rootDirectory)
    {
        List<(string path, BinaryType binaryType, long size)> executables = [];
        foreach (string executable in directory.EnumerateDirectory("*.exe"))
        {
            if (Program.Canceled)
                break;
            if (IsIgnoredProxyExecutable(executable, rootDirectory))
                continue;
            if (!executable.TryGetFileBinaryType(out BinaryType binaryType))
                continue;
            long size;
            try
            {
                size = new FileInfo(executable).Length;
            }
            catch
            {
                size = 0L;
            }

            executables.Add((executable, binaryType, size));
        }

        return executables;
    }

    /// <summary>Whether a directory contains 32-bit and/or 64-bit game executables, ignoring helpers.</summary>
    internal static (bool has32, bool has64) GetDirectoryGameBinaryTypes(string directory, string rootDirectory)
    {
        List<(string path, BinaryType binaryType, long size)> executables =
            GetDirectoryGameExecutables(directory, rootDirectory);
        bool has32 = executables.Any(e => e.binaryType is BinaryType.BIT32);
        bool has64 = executables.Any(e => e.binaryType is BinaryType.BIT64);
        return (has32, has64);
    }

    private static bool IsIgnoredProxyExecutable(string executable, string rootDirectory)
    {
        string fileName = Path.GetFileNameWithoutExtension(executable);
        if (fileName.StartsWith("unins", StringComparison.OrdinalIgnoreCase) ||
            fileName.Contains("uninstall", StringComparison.OrdinalIgnoreCase) ||
            fileName.Contains("installer", StringComparison.OrdinalIgnoreCase))
            return true;
        return !string.IsNullOrWhiteSpace(rootDirectory) &&
               executable.StartsWith(rootDirectory, StringComparison.OrdinalIgnoreCase) &&
               rootDirectory.IsCommonIncorrectExecutable(executable);
    }

    /// <summary>Every architecture present in the intended executable directories, used to filter proxies.</summary>
    internal (bool has32, bool has64) GetProxyTargetBinaryTypes()
    {
        bool has32 = false, has64 = false;
        foreach ((string _, BinaryType binaryType) in GetProxyDirectories())
        {
            // Unknown here means the architecture is undeterminable, so treat both as present and only
            // offer proxies that exist for both.
            has32 |= binaryType is BinaryType.BIT32 or BinaryType.Unknown;
            has64 |= binaryType is BinaryType.BIT64 or BinaryType.Unknown;
        }

        if (!has32 && !has64)
        {
            BinaryType primaryBinaryType = PrimaryExecutableBinaryType;
            has32 = primaryBinaryType is BinaryType.BIT32;
            has64 = primaryBinaryType is BinaryType.BIT64;
        }

        return (has32, has64);
    }

    /// <summary>The proxy that would be used, preferring one the primary executable actually imports.</summary>
    internal ProxyOption GetSelectedProxyOption(bool materialize = false)
    {
        ProxyOption option = Proxy is not null ? new ProxyOption(Proxy, ProxyKind) : GetDefaultProxyOption();
        // Without a Steamworks unlocker there are no native forwarded exports; Koaloader is required.
        if (!NativeProxiesAvailable)
            option = option with { Kind = ProxyKindType.Koaloader };
        else if (!KoaloaderProxiesAvailable)
        {
            // CreamAPI has no Koaloader support; fall back to one of its native proxy DLLs.
            IEnumerable<string> nativeProxies = Program.UseSmokeAPI ? SmokeAPI.ProxyDLLs : CreamAPI.ProxyDLLs;
            string name = nativeProxies.Contains(option.Name, StringComparer.OrdinalIgnoreCase)
                ? option.Name
                : DefaultProxy;
            option = new ProxyOption(name, ProxyKindType.Native);
        }

        if (materialize)
        {
            Proxy = option.Name == DefaultProxy && option.Kind == ProxyKindType.Native ? null : option.Name;
            ProxyKind = option.Kind;
            ProxyExplicitlySet = true;
        }

        return option;
    }

    private ProxyOption GetDefaultProxyOption()
    {
        if (defaultProxyOption is { } cached)
            return cached;

        bool supportsNative = NativeProxiesAvailable;
        defaultProxyOption = new ProxyOption(DefaultProxy,
            supportsNative ? ProxyKindType.Native : ProxyKindType.Koaloader);
        if (!supportsNative)
            return defaultProxyOption.Value;

        string executable = PrimaryExecutablePath;
        if (executable is null || !PeImports.TryGetImportedModules(executable, out HashSet<string> imports) ||
            imports.Count == 0)
            return defaultProxyOption.Value;

        foreach (string native in CreamAPI.ProxyDLLs)
            if (imports.Contains(native + ".dll"))
            {
                defaultProxyOption = new ProxyOption(native, ProxyKindType.Native);
                return defaultProxyOption.Value;
            }

        (bool has32, bool has64) = GetProxyTargetBinaryTypes();
        foreach (string koaloader in Koaloader.GetProxyNames(PrimaryExecutableBinaryType))
            if (KoaloaderProxiesAvailable && IsProxyBitnessCompatible(koaloader, has32, has64) &&
                imports.Contains(koaloader + ".dll"))
            {
                defaultProxyOption = new ProxyOption(koaloader, ProxyKindType.Koaloader);
                return defaultProxyOption.Value;
            }

        return defaultProxyOption.Value;
    }

    /// <summary>The executable that should host the proxy DLL, resolved lazily.</summary>
    internal string PrimaryExecutablePath
    {
        get
        {
            if (primaryExecutableResolved)
                return primaryExecutablePath;
            string executable = ResolvePrimaryExecutable();
            // A canceled resolution is not a property of the game, so do not cache its null result.
            if (executable is null && Program.Canceled)
                return null;
            primaryExecutablePath = executable;
            primaryExecutableResolved = true;
            return primaryExecutablePath;
        }
    }

    /// <summary>Clears the cached import-based default so a Steam unlocker toggle is reflected immediately.</summary>
    internal void ResetProxyDefaultCache() => defaultProxyOption = null;

    /// <summary>The bitness of the primary executable; Unknown when it cannot be determined.</summary>
    internal BinaryType PrimaryExecutableBinaryType
    {
        get
        {
            if (primaryExecutableBinaryTypeResolved)
                return primaryExecutableBinaryType;
            string executable = PrimaryExecutablePath;
            if (executable is null && Program.Canceled)
                return BinaryType.Unknown;
            primaryExecutableBinaryTypeResolved = true;
            if (executable is not null && executable.TryGetFileBinaryType(out BinaryType binaryType))
                primaryExecutableBinaryType = binaryType;
            return primaryExecutableBinaryType;
        }
    }

    private string ResolvePrimaryExecutable()
    {
        if (string.IsNullOrWhiteSpace(RootDirectory) || !RootDirectory.DirectoryExists())
            return null;

        try
        {
            List<(string path, long size)> executables = [];
            foreach (string path in RootDirectory.EnumerateDirectory("*.exe", true))
            {
                if (Program.Canceled)
                    return null;
                if (IsIgnoredProxyExecutable(path, RootDirectory) || !path.TryGetFileBinaryType(out _))
                    continue;
                long size;
                try
                {
                    size = new FileInfo(path).Length;
                }
                catch
                {
                    size = 0L;
                }

                executables.Add((path, size));
            }

            if (executables.Count == 0)
                return null;

            // The primary executable anchors the proxy choice, so prefer the largest executable directly
            // in the root directory: installers, launchers, and helpers are excluded above.
            (string path, long size) rootExecutable = executables
                .Where(e => string.Equals(Path.GetDirectoryName(e.path), RootDirectory,
                    StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(e => e.size)
                .FirstOrDefault();
            if (rootExecutable.path is not null)
                return rootExecutable.path;

            return executables
                .OrderBy(e => e.path.Count(c => c is '\\' or '/'))
                .ThenByDescending(e => e.size)
                .First()
                .path;
        }
        catch (Exception e)
        {
            ProgramData.Log.Error($"[Selection] Failed to resolve the primary executable | Game: {Name} ({Id})", e);
            return null;
        }
    }

    private Selection(Platform platform, string id, string name, string rootDirectory, HashSet<string> dllDirectories,
        List<(string directory, BinaryType binaryType)> executableDirectories)
    {
        Platform = platform;
        Id = id;
        Name = name;
        RootDirectory = rootDirectory;
        DllDirectories = dllDirectories;
        ExecutableDirectories = executableDirectories;
        _ = All.TryAdd(this, default);
        TreeNode = new() { Tag = Platform, Name = Id, Text = Name };
        // New selections follow the configured default; saved per-game choices are applied later by
        // MainForm.LoadSelections and MainForm.LoadSavedInstalledGames.
        UseProxy = Program.EnableProxyByDefault;
        MainForm selectForm = MainForm.Current;
        if (selectForm is null)
            return;
        // New root game selections default to selected. Primary/root games that are already installed or cached are
        // deselected afterwards (see MainForm.DeselectInstalledSelections) so they are not treated as new selections.
        // This deliberately does not read selectForm.allCheckBox: that reflects whether every node is currently
        // checked, which becomes false once installed games are deselected and must not make future additions unchecked.
        Enabled = true;
    }

    /// <summary>
    /// Applies the global proxying default unless this game already has an installed/unlocker configuration,
    /// an explicit proxy choice, or requires proxying because its Steam API DLL is missing.
    /// </summary>
    internal void ApplyProxyDefault()
    {
        if (ProxyExplicitlySet || SteamApiDllMissing || InstalledUnlocker != InstalledUnlocker.None)
            return;
        UseProxy = Program.EnableProxyByDefault;
        if (!UseProxy)
        {
            Proxy = null;
            ProxyKind = ProxyKindType.Native;
        }
    }

    internal static IEnumerable<Selection> AllEnabled => All.Keys.Where(s => s.Enabled);

    internal bool Enabled
    {
        get => TreeNode.Checked;
        set => TreeNode.Checked = value;
    }

    internal IEnumerable<SelectionDLC> DLC => DLCById.Values;

    internal InstalledGameRecord ToInstalledGameRecord(InstalledGameRecord existing = null) => new()
    {
        Platform = Platform,
        Id = Id,
        Name = Name,
        RootDirectory = RootDirectory,
        Unlocker = InstalledUnlocker,
        UseProxy = existing?.UseProxy ?? UseProxy,
        ProxyDllName = (existing?.UseProxy ?? UseProxy) ? (existing?.ProxyDllName ?? Proxy ?? DefaultProxy) : null,
        ProxyKind = (existing?.UseProxy ?? UseProxy)
            ? (ProxyExplicitlySet ? ProxyKind : existing?.ProxyKind ?? ProxyKind)
            : ProxyKindType.Native,
        UseExtraProtection = existing?.UseExtraProtection ?? UseExtraProtection,
        Dlc = DLC.Select(dlc => new InstalledDlcRecord
        {
            DlcType = dlc.Type.ToString(),
            Id = dlc.Id,
            Name = dlc.Name,
            Enabled = dlc.Enabled
        }).ToList()
    };

    public bool Equals(Selection other) => other is not null &&
                                           (ReferenceEquals(this, other) ||
                                            Id == other.Id && Platform == other.Platform);

    internal static Selection GetOrCreate(Platform platform, string id, string name, string rootDirectory,
        HashSet<string> dllDirectories,
        List<(string directory, BinaryType binaryType)> executableDirectories)
        => FromId(platform, id) ??
           new Selection(platform, id, name, rootDirectory, dllDirectories, executableDirectories);

    internal void Remove()
    {
        _ = All.TryRemove(this, out _);
        TreeNode.Remove();
        foreach (SelectionDLC dlc in DLCById.Values.ToList())
            dlc.Selection = null;
    }

    private void Validate(List<(Platform platform, string id, string name)> programsToScan)
    {
        if (programsToScan is null || !programsToScan.Any(p => p.platform == Platform && p.id == Id))
        {
            Remove();
            return;
        }

        if (Program.IsGameBlocked(Name, RootDirectory))
        {
            Remove();
            return;
        }

        if (!RootDirectory.DirectoryExists())
        {
            Remove();
            return;
        }

        if (!SteamApiDllMissing)
        {
            _ = DllDirectories.RemoveWhere(directory => !directory.DirectoryExists());
            if (DllDirectories.Count < 1)
                Remove();
        }
    }

    internal static void ValidateAll(List<(Platform platform, string id, string name)> programsToScan)
    {
        foreach (Selection selection in All.Keys.ToHashSet())
            selection.Validate(programsToScan);
    }

    internal static Selection FromId(Platform platform, string gameId) =>
        All.Keys.FirstOrDefault(s => s.Platform == platform && s.Id == gameId);

    internal InstalledUnlocker DetectInstalledUnlocker()
    {
        foreach (string directory in DllDirectories)
        {
            if (Platform is Platform.Steam or Platform.Paradox)
            {
                // Use uniquely-named config files to distinguish CreamAPI from SmokeAPI.
                // Both share steam_api_o.dll so the _o files alone are ambiguous.
                directory.GetSmokeApiComponents(out _, out _, out _, out _, out string smokeOldConfig,
                    out string smokeConfig, out _, out _, out _);
                if (smokeConfig.FileExists() || smokeOldConfig.FileExists())
                {
                    ProgramData.Log.Info($"[Unlocker] SmokeAPI detected | Game: {Name} ({Id})", LogDestination.Unlocker);
                    return InstalledUnlocker.SmokeAPI;
                }

                directory.GetCreamApiComponents(out _, out _, out _, out _, out string creamConfig);
                if (creamConfig.FileExists())
                {
                    ProgramData.Log.Info($"[Unlocker] CreamAPI detected | Game: {Name} ({Id})", LogDestination.Unlocker);
                    ReadCreamApiConfig(creamConfig);
                    return InstalledUnlocker.CreamAPI;
                }

                // Fallback: config was deleted but _o files remain identify by replacement DLL content
                directory.GetSmokeApiComponents(out string smokeApi32, out string api32_o,
                    out string smokeApi64, out string api64_o, out _, out _, out _, out _, out _);
                if (api32_o.FileExists() || api64_o.FileExists())
                {
                    if ((smokeApi32.FileExists() && smokeApi32.IsResourceFile(ResourceIdentifier.Steamworks32))
                        || (smokeApi64.FileExists() && smokeApi64.IsResourceFile(ResourceIdentifier.Steamworks64)))
                    {
                        ProgramData.Log.Info($"[Unlocker] SmokeAPI detected (via _o files) | Game: {Name} ({Id})", LogDestination.Unlocker);
                        return InstalledUnlocker.SmokeAPI;
                    }
                    ProgramData.Log.Info($"[Unlocker] CreamAPI detected (via _o files) | Game: {Name} ({Id})", LogDestination.Unlocker);
                    return InstalledUnlocker.CreamAPI;
                }
            }

            if (Platform is Platform.Epic or Platform.Paradox)
            {
                directory.GetScreamApiComponents(out _, out string api32_o, out _, out string api64_o,
                    out _, out string config, out _, out _);
                if (config.FileExists() || api32_o.FileExists() || api64_o.FileExists())
                {
                    ProgramData.Log.Info($"[Unlocker] ScreamAPI detected | Game: {Name} ({Id})", LogDestination.Unlocker);
                    return InstalledUnlocker.ScreamAPI;
                }
            }

            if (Platform is Platform.Ubisoft)
            {
                directory.GetUplayR1Components(out _, out string api32_o, out _, out string api64_o,
                    out string config, out _);
                if (config.FileExists() || api32_o.FileExists() || api64_o.FileExists())
                {
                    ProgramData.Log.Info($"[Unlocker] UplayR1 detected | Game: {Name} ({Id})", LogDestination.Unlocker);
                    return InstalledUnlocker.UplayR1;
                }
                directory.GetUplayR2Components(out _, out _, out _, out api32_o, out _, out api64_o,
                    out config, out _);
                if (config.FileExists() || api32_o.FileExists() || api64_o.FileExists())
                {
                    ProgramData.Log.Info($"[Unlocker] UplayR2 detected | Game: {Name} ({Id})", LogDestination.Unlocker);
                    return InstalledUnlocker.UplayR2;
                }
            }
        }

        foreach ((string directory, _) in ExecutableDirectories)
        {
            directory.GetKoaloaderComponents(out _, out string config, out _);
            if (directory.GetKoaloaderProxies().Any(proxy =>
                    proxy.FileExists() && proxy.IsResourceFile(ResourceIdentifier.Koaloader))
                || config.FileExists())
            {
                ProgramData.Log.Info($"[Unlocker] Koaloader detected | Game: {Name} ({Id})", LogDestination.Unlocker);
                return InstalledUnlocker.Koaloader;
            }

            if (Platform is Platform.Steam or Platform.Paradox)
            {
                directory.GetSmokeApiComponents(out _, out _, out _, out _, out _, out string smokeConfig, out _, out _, out _);
                if (smokeConfig.FileExists())
                {
                    ProgramData.Log.Info($"[Unlocker] SmokeAPI detected (proxy) | Game: {Name} ({Id})", LogDestination.Unlocker);
                    return InstalledUnlocker.SmokeAPI;
                }
                directory.GetCreamApiComponents(out _, out _, out _, out _, out string creamConfig);
                if (creamConfig.FileExists())
                {
                    ProgramData.Log.Info($"[Unlocker] CreamAPI detected (proxy) | Game: {Name} ({Id})", LogDestination.Unlocker);
                    return InstalledUnlocker.CreamAPI;
                }
                if (directory.GetSmokeApiProxies().Any(proxy =>
                        proxy.FileExists() && (proxy.IsResourceFile(ResourceIdentifier.Steamworks32) ||
                                               proxy.IsResourceFile(ResourceIdentifier.Steamworks64))))
                {
                    ProgramData.Log.Info($"[Unlocker] SmokeAPI proxy DLL detected | Game: {Name} ({Id})", LogDestination.Unlocker);
                    return InstalledUnlocker.SmokeAPI;
                }
                if (directory.GetCreamApiProxies().Any(proxy =>
                        proxy.FileExists() && (proxy.IsResourceFile(ResourceIdentifier.Steamworks32) ||
                                               proxy.IsResourceFile(ResourceIdentifier.Steamworks64))))
                {
                    ProgramData.Log.Info($"[Unlocker] CreamAPI proxy DLL detected | Game: {Name} ({Id})", LogDestination.Unlocker);
                    return InstalledUnlocker.CreamAPI;
                }
            }
        }

        ProgramData.Log.Info($"[Unlocker] No installed unlocker found | Game: {Name} ({Id})", LogDestination.Unlocker);
        return InstalledUnlocker.None;
    }

    internal (string name, ProxyKindType kind)? DetectInstalledProxy()
    {
        foreach (string directory in EnumerateProxyDirectories())
            foreach (string proxy in Koaloader.GetProxyNames())
            {
                string proxyPath = directory + @"\" + proxy + ".dll";
                if (!proxyPath.FileExists())
                    continue;
                if (proxyPath.IsResourceFile(ResourceIdentifier.Koaloader))
                    return (proxy, ProxyKindType.Koaloader);
                if (proxyPath.IsResourceFile(ResourceIdentifier.Steamworks32) ||
                    proxyPath.IsResourceFile(ResourceIdentifier.Steamworks64))
                    return (proxy, ProxyKindType.Native);
            }

        return null;
    }

    private IEnumerable<string> EnumerateProxyDirectories()
    {
        HashSet<string> seen = new(StringComparer.OrdinalIgnoreCase);
        foreach ((string directory, _) in ExecutableDirectories)
            if (!string.IsNullOrWhiteSpace(directory) && seen.Add(directory))
                yield return directory;
        foreach (string directory in DllDirectories)
            if (!string.IsNullOrWhiteSpace(directory) && seen.Add(directory))
                yield return directory;
    }

    private void ReadCreamApiConfig(string configPath)
    {
        try
        {
            if (!configPath.FileExists())
            {
                ProgramData.Log.Info($"[CreamAPI] Config not found: {configPath} | Game: {Name} ({Id})", LogDestination.Unlocker);
                return;
            }

            ProgramData.Log.Info($"[CreamAPI] Reading config: {configPath} | Game: {Name} ({Id})", LogDestination.Unlocker);
            string[] lines = File.ReadAllLines(configPath);
            foreach (string line in lines)
            {
                string trimmed = line.Trim();
                if (trimmed.StartsWith("extraprotection", StringComparison.OrdinalIgnoreCase))
                {
                    string[] parts = trimmed.Split('=');
                    if (parts.Length == 2)
                    {
                        string value = parts[1].Trim();
                        UseExtraProtection = value.Equals("true", StringComparison.OrdinalIgnoreCase);
                        ProgramData.Log.Info($"[CreamAPI] ExtraProtection = {UseExtraProtection} | Game: {Name} ({Id})", LogDestination.Unlocker);
                    }
                    break;
                }
            }
        }
        catch (Exception e)
        {
            ProgramData.Log.Error($"[Unlocker] Error reading config: {configPath} | Game: {Name} ({Id})", e);
        }
    }

    public override bool Equals(object obj) => ReferenceEquals(this, obj) || obj is Selection other && Equals(other);

    public override int GetHashCode() => HashCode.Combine(Id, (int)Platform);
}