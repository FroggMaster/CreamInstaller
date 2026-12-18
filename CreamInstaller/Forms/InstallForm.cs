using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CreamInstaller.Components;
using CreamInstaller.Resources;
using CreamInstaller.Utility;
using static CreamInstaller.Platforms.Paradox.ParadoxLauncher;
using static CreamInstaller.Resources.Resources;
namespace CreamInstaller.Forms;

internal sealed partial class InstallForm : CustomForm
{
    private readonly HashSet<Selection> activeSelections = new();
    private readonly bool uninstalling;
    private int completeOperationsCount;
    private int operationsCount;
    internal bool Reselecting;
    private int selectionCount;

    internal InstallForm(bool uninstall = false)
    {
        InitializeComponent();
        Text = Program.ApplicationName;
        logTextBox.BackColor = LogTextBox.Background;
        uninstalling = uninstall;
    }

    private void UpdateProgress(int progress)
    {
        if (!userProgressBar.Disposing && !userProgressBar.IsDisposed)
            Invoke(() =>
            {
                int value = (int)((float)completeOperationsCount / operationsCount * 100) + progress / operationsCount;
                if (value < userProgressBar.Value)
                    return;
                userProgressBar.Value = value;
            });
    }

    internal void UpdateUser(string text, Color color, bool info = true, bool log = true)
    {
        if (info)
            _ = Invoke(() => userInfoLabel.Text = text);
        if (log && !logTextBox.Disposing && !logTextBox.IsDisposed)
            Invoke(() =>
            {
                if (logTextBox.Text.Length > 0)
                    logTextBox.AppendText(Environment.NewLine, color);
                logTextBox.AppendText(text, color);
                logTextBox.Invalidate();
            });
    }

    private async Task OperateFor(Selection selection)
    {
        UpdateProgress(0);
        if (selection.Id == "PL")
        {
            UpdateUser("Repairing Paradox Launcher . . . ", LogTextBox.Operation);
            _ = await Repair(this, selection);
        }

        ProxyOption proxyOption;
        if (selection.UseProxy && !uninstalling)
        {
            proxyOption = selection.ResolveInstallProxyOption(out string proxyError);
            if (proxyError is not null)
                throw new CustomMessageException(proxyError);
        }
        else
            proxyOption = selection.UseProxy
                ? selection.GetSelectedProxyOption(false)
                : new ProxyOption(Selection.DefaultProxy, ProxyKind.Native);
        bool useKoaloader = selection.UseProxy && proxyOption.Kind == ProxyKind.Koaloader &&
                            selection.KoaloaderProxiesAvailable;
        bool useCreamApiProxy = selection.UseProxy && proxyOption.Kind == ProxyKind.Native && !Program.UseSmokeAPI &&
                                (selection.Platform is Platform.Steam || selection.Platform is Platform.Paradox &&
                                    selection.ExtraSelections.Any(s => s.Platform is Platform.Steam));
        bool useSmokeApiProxy = selection.UseProxy && proxyOption.Kind == ProxyKind.Native && Program.UseSmokeAPI &&
                                (selection.Platform is Platform.Steam || selection.Platform is Platform.Paradox &&
                                    selection.ExtraSelections.Any(s => s.Platform is Platform.Steam));

        // Validate every proxy target before any uninstall or write so an incompatible choice cannot
        // remove or overwrite existing files and then fail.
        List<(string directory, BinaryType binaryType)> proxyDirectories = [];
        if (!uninstalling && (useKoaloader || useCreamApiProxy || useSmokeApiProxy))
        {
            proxyDirectories = selection.GetProxyDirectories().ToList();
            if (proxyDirectories.Count == 0)
                throw new CustomMessageException(
                    $"No executable directory is available to host the proxy DLL for {selection.Name}.");
            foreach ((string directory, BinaryType binaryType) in proxyDirectories)
            {
                (bool has32, bool has64) =
                    Selection.GetDirectoryGameBinaryTypes(directory, selection.RootDirectory);
                if (has32 && has64 && binaryType is (BinaryType.BIT32 or BinaryType.BIT64))
                {
                    // Only one proxy DLL per file name fits in a directory, so a mixed directory is proxied
                    // for the main game executable and the other architecture is left unproxied.
                    string targetBits = binaryType is BinaryType.BIT32 ? "32-bit" : "64-bit";
                    UpdateUser(
                        $"The {targetBits} proxy {proxyOption.FileName} will be deployed for the main executable in " +
                        $"\"{directory}\"; executables with the " +
                        $"{(binaryType is BinaryType.BIT32 ? "64-bit" : "32-bit")} architecture in that folder are not proxied.",
                        LogTextBox.Warning, info: false);
                    ProgramData.Log.Warn(
                        $"[Install] Mixed executable architectures in \"{directory}\"; deploying the {targetBits} " +
                        $"proxy '{proxyOption.FileName}' | Game: {selection.Name} ({selection.Id})");
                }
                else if (binaryType is not (BinaryType.BIT32 or BinaryType.BIT64))
                    throw new CustomMessageException(
                        $"Cannot install {proxyOption.FileName} for {selection.Name}: unable to determine the " +
                        $"game executable architecture in \"{directory}\".");

                if (useKoaloader &&
                    !Koaloader.ValidateProxyResource(proxyOption.Name, binaryType, out string resourceError))
                    throw new CustomMessageException(resourceError);
            }
        }

        UpdateUser(
            $"{(uninstalling ? "Uninstalling" : "Installing")}" + $" {(uninstalling ? "from" : "for")} " +
            selection.Name + $" with root directory \"{selection.RootDirectory}\" . . . ", LogTextBox.Operation);
        IReadOnlyList<(string directory, BinaryType binaryType)> proxyTargets = selection.GetProxyDirectories();
        if (!uninstalling && (useCreamApiProxy || useSmokeApiProxy || useKoaloader) && proxyTargets.Count > 1)
        {
            UpdateUser(
                $"Unable to identify a single game executable directory to host the proxy for {selection.Name}; " +
                $"deploying the proxy to all {proxyTargets.Count} directories containing game executables.",
                LogTextBox.Warning, info: false);
            ProgramData.Log.Warn(
                $"[Install] Multiple proxy target directories for {selection.Name} ({selection.Id}); " +
                $"deploying to {proxyTargets.Count} directories: " +
                string.Join(", ", proxyTargets.Select(target => target.directory)));
        }
        // Proxies in folders that are not proxy targets are leftovers and are removed.
        IEnumerable<string> invalidDirectories = (await selection.RootDirectory.GetExecutables())
            ?.Where(d => proxyTargets.All(s => s.directory != Path.GetDirectoryName(d.path)))
            .Select(d => Path.GetDirectoryName(d.path));
        if (proxyTargets.All(s => s.directory != selection.RootDirectory))
            invalidDirectories = invalidDirectories?.Append(selection.RootDirectory);
        invalidDirectories = invalidDirectories?.Distinct();
        if (invalidDirectories is not null)
            foreach (string directory in invalidDirectories)
            {
                if (Program.Canceled)
                    return;

                directory.GetKoaloaderComponents(out string old_config, out string config, out _);
                if (directory.GetKoaloaderProxies().Any(proxy =>
                        proxy.FileExists() && proxy.IsResourceFile(ResourceIdentifier.Koaloader))
                    || directory != selection.RootDirectory &&
                    Koaloader.AutoLoadDLLs.Any(pair => (directory + @"\" + pair.dll).FileExists())
                    || old_config.FileExists() || config.FileExists())
                {
                    UpdateUser(
                        "Uninstalling Koaloader from " + selection.Name +
                        $" in incorrect directory \"{directory}\" . . . ", LogTextBox.Operation);
                    await Koaloader.Uninstall(directory, this);
                }

                if (!Program.UseSmokeAPI)
                {
                    directory.GetCreamApiComponents(out _, out _, out _, out _, out config);
                    if (directory.GetCreamApiProxies().Any(proxy =>
                            proxy.FileExists() && (proxy.IsResourceFile(ResourceIdentifier.Steamworks32) ||
                                                   proxy.IsResourceFile(ResourceIdentifier.Steamworks64))))
                    {
                        UpdateUser(
                            "Uninstalling CreamAPI in proxy mode from " + selection.Name +
                            $" in incorrect directory \"{directory}\" . . . ", LogTextBox.Operation);
                        await CreamAPI.ProxyUninstall(directory, this);
                    }
                }
                else
                {
                    directory.GetSmokeApiComponents(out _, out _, out _, out _, out old_config, out config, out _,
                out _, out _);
                    if (directory.GetSmokeApiProxies().Any(proxy =>
                            proxy.FileExists() && (proxy.IsResourceFile(ResourceIdentifier.Steamworks32) ||
                                                   proxy.IsResourceFile(ResourceIdentifier.Steamworks64))))
                    {
                        UpdateUser(
                            "Uninstalling SmokeAPI in proxy mode from " + selection.Name +
                            $" in incorrect directory \"{directory}\" . . . ", LogTextBox.Operation);
                        await SmokeAPI.ProxyUninstall(directory, this);
                    }
                }
            }

        if (uninstalling || !useKoaloader || !useCreamApiProxy || !useSmokeApiProxy)
            foreach ((string directory, _) in selection.ExecutableDirectories)
            {
                if (Program.Canceled)
                    return;

                if (uninstalling || !useKoaloader)
                {
                    directory.GetKoaloaderComponents(out string old_config, out string config, out _);
                    if (directory.GetKoaloaderProxies().Any(proxy =>
                            proxy.FileExists() && proxy.IsResourceFile(ResourceIdentifier.Koaloader))
                        || Koaloader.AutoLoadDLLs.Any(pair => (directory + @"\" + pair.dll).FileExists()) ||
                        old_config.FileExists() || config.FileExists())
                    {
                        UpdateUser(
                            "Uninstalling Koaloader from " + selection.Name + $" in directory \"{directory}\" . . . ",
                            LogTextBox.Operation);
                        await Koaloader.Uninstall(directory, this);
                    }
                }

                if (!Program.UseSmokeAPI)
                {
                    if (uninstalling || !useCreamApiProxy)
                    {
                        directory.GetCreamApiComponents(out _, out _, out _, out _, out string config);
                        if (directory.GetCreamApiProxies().Any(proxy =>
                                proxy.FileExists() && (proxy.IsResourceFile(ResourceIdentifier.Steamworks32) ||
                                                       proxy.IsResourceFile(ResourceIdentifier.Steamworks64))) ||
                            config.FileExists())
                        {
                            UpdateUser(
                                "Uninstalling CreamAPI in proxy mode from " + selection.Name +
                                $" in directory \"{directory}\" . . . ", LogTextBox.Operation);
                            await CreamAPI.ProxyUninstall(directory, this);
                        }
                    }
                }
                else
                {
                    if (uninstalling || !useSmokeApiProxy)
                    {
                        directory.GetSmokeApiComponents(out _, out _, out _, out _, out string old_config, out string config, out _,
                out _, out _);
                        if (directory.GetSmokeApiProxies().Any(proxy =>
                                proxy.FileExists() && (proxy.IsResourceFile(ResourceIdentifier.Steamworks32) ||
                                                       proxy.IsResourceFile(ResourceIdentifier.Steamworks64))) ||
                            config.FileExists())
                        {
                            UpdateUser(
                                "Uninstalling SmokeAPI in proxy mode from " + selection.Name +
                                $" in directory \"{directory}\" . . . ", LogTextBox.Operation);
                            await SmokeAPI.ProxyUninstall(directory, this);
                        }
                    }
                }
            }

        bool uninstallingForProxy = uninstalling || useKoaloader || useCreamApiProxy || useSmokeApiProxy;
        int count = selection.DllDirectories.Count, cur = 0;
        foreach (string directory in selection.DllDirectories)
        {
            if (Program.Canceled)
                return;

            if (selection.Platform is Platform.Steam or Platform.Paradox)
            {
                if (Program.UseSmokeAPI)
                {
                    directory.GetSmokeApiComponents(out string api32, out string api32_o, out string api64,
                        out string api64_o, out string old_config,
                        out string config, out string old_log, out string log, out string cache);
                    if (uninstallingForProxy
                            ? api32_o.FileExists() || api64_o.FileExists() || old_config.FileExists() ||
                              config.FileExists() || old_log.FileExists() || log.FileExists()
                              || cache.FileExists()
                            : api32.FileExists() || api64.FileExists())
                    {
                        UpdateUser(
                            $"{(uninstallingForProxy ? "Uninstalling" : "Installing")} SmokeAPI" +
                            $" {(uninstallingForProxy ? "from" : "for")} " + selection.Name
                            + $" in directory \"{directory}\" . . . ", LogTextBox.Operation);
                        if (uninstallingForProxy)
                            await SmokeAPI.Uninstall(directory, this);
                        else
                            await SmokeAPI.Install(directory, selection, this);
                    }
                }
                else
                {
                    directory.GetCreamApiComponents(out string api32, out string api32_o, out string api64,
                        out string api64_o, out string config);
                    if (uninstallingForProxy
                            ? api32_o.FileExists() || api64_o.FileExists() || config.FileExists()
                            : api32.FileExists() || api64.FileExists())
                    {
                        UpdateUser(
                            $"{(uninstallingForProxy ? "Uninstalling" : "Installing")} CreamAPI" +
                            $" {(uninstallingForProxy ? "from" : "for")} " + selection.Name
                            + $" in directory \"{directory}\" . . . ", LogTextBox.Operation);
                        if (uninstallingForProxy)
                            await CreamAPI.Uninstall(directory, this);
                        else
                            await CreamAPI.Install(directory, selection, this);
                    }
                }
            }

            if (selection.Platform is Platform.Epic or Platform.Paradox)
            {
                directory.GetScreamApiComponents(out string api32, out string api32_o, out string api64,
                    out string api64_o, out string old_config, out string config, out string old_log, out string log);
                if (uninstallingForProxy
                        ? api32_o.FileExists() || api64_o.FileExists() || config.FileExists() || log.FileExists()
                        : api32.FileExists() || api64.FileExists())
                {
                    UpdateUser(
                        $"{(uninstallingForProxy ? "Uninstalling" : "Installing")} ScreamAPI" +
                        $" {(uninstallingForProxy ? "from" : "for")} " + selection.Name
                        + $" in directory \"{directory}\" . . . ", LogTextBox.Operation);
                    if (uninstallingForProxy)
                        await ScreamAPI.Uninstall(directory, this);
                    else
                        await ScreamAPI.Install(directory, selection, this);
                }
            }

            if (selection.Platform is Platform.Ubisoft)
            {
                directory.GetUplayR1Components(out string api32, out string api32_o, out string api64,
                    out string api64_o, out string config, out string log);
                if (uninstallingForProxy
                        ? api32_o.FileExists() || api64_o.FileExists() || config.FileExists() || log.FileExists()
                        : api32.FileExists() || api64.FileExists())
                {
                    UpdateUser(
                        $"{(uninstallingForProxy ? "Uninstalling" : "Installing")} Uplay R1 Unlocker" +
                        $" {(uninstallingForProxy ? "from" : "for")} " + selection.Name
                        + $" in directory \"{directory}\" . . . ", LogTextBox.Operation);
                    if (uninstallingForProxy)
                        await UplayR1.Uninstall(directory, this);
                    else
                        await UplayR1.Install(directory, selection, this);
                }

                directory.GetUplayR2Components(out string old_api32, out string old_api64, out api32, out api32_o,
                    out api64, out api64_o, out config, out log);
                if (uninstallingForProxy
                        ? api32_o.FileExists() || api64_o.FileExists() || config.FileExists() || log.FileExists()
                        : old_api32.FileExists() || old_api64.FileExists() || api32.FileExists() || api64.FileExists())
                {
                    UpdateUser(
                        $"{(uninstallingForProxy ? "Uninstalling" : "Installing")} Uplay R2 Unlocker" +
                        $" {(uninstallingForProxy ? "from" : "for")} " + selection.Name
                        + $" in directory \"{directory}\" . . . ", LogTextBox.Operation);
                    if (uninstallingForProxy)
                        await UplayR2.Uninstall(directory, this);
                    else
                        await UplayR2.Install(directory, selection, this);
                }
            }

            UpdateProgress(++cur / count * 100);
        }

        if ((useCreamApiProxy || useSmokeApiProxy || useKoaloader) && !uninstalling)
            foreach ((string directory, BinaryType binaryType) in proxyDirectories)
            {
                if (Program.Canceled)
                    return;

                if (useCreamApiProxy && !Program.UseSmokeAPI)
                {
                    UpdateUser(
                        "Installing CreamAPI in proxy mode for " + selection.Name +
                        $" in directory \"{directory}\" . . . ",
                        LogTextBox.Operation);
                    await CreamAPI.ProxyInstall(directory, binaryType, selection, this);
                }
                else if (useSmokeApiProxy && Program.UseSmokeAPI)
                {
                    UpdateUser(
                        "Installing SmokeAPI in proxy mode for " + selection.Name +
                        $" in directory \"{directory}\" . . . ",
                        LogTextBox.Operation);
                    await SmokeAPI.ProxyInstall(directory, binaryType, selection, this);
                }
                else if (useKoaloader)
                {
                    UpdateUser(
                        "Installing Koaloader for " + selection.Name + $" in directory \"{directory}\" . . . ",
                        LogTextBox.Operation);
                    await Koaloader.Install(directory, binaryType, selection, this);
                }
            }

        UpdateProgress(100);
    }

    private async Task Operate()
    {
        operationsCount = activeSelections.Count;
        completeOperationsCount = 0;
        ProgramData.Log.Info($"[InstallForm] Starting {(uninstalling ? "uninstall" : "install")} for {operationsCount} program(s)", LogDestination.Unlocker);
        foreach (Selection selection in activeSelections)
        {
            if (Program.Canceled)
                throw new CustomMessageException("The operation was canceled.");
            try
            {
                ProgramData.Log.Info($"[InstallForm] {(uninstalling ? "Uninstalling" : "Installing")} | Game: {selection.Name} ({selection.Id}) | Platform: {selection.Platform}", LogDestination.Unlocker);
                await OperateFor(selection);
                if (Program.Canceled)
                    throw new CustomMessageException("The operation was canceled.");
                UpdateUser($"Operation succeeded for {selection.Name}.", LogTextBox.Success);
                ProgramData.Log.Info($"[InstallForm] Operation succeeded | Game: {selection.Name} ({selection.Id})", LogDestination.Unlocker);
                _ = activeSelections.Remove(selection);
            }
            catch (Exception exception)
            {
                UpdateUser($"Operation failed for {selection.Name}: " + exception, LogTextBox.Error);
                ProgramData.Log.Info($"[InstallForm] Operation failed: {exception.Message} | Game: {selection.Name} ({selection.Id})", LogDestination.Unlocker);
            }

            ++completeOperationsCount;
        }

        // Persist install/uninstall results
        ProgramData.Log.Info($"[InstallForm] Persisting install/uninstall results to installed.json", LogDestination.Unlocker);
        foreach (Selection selection in Selection.AllEnabled)
        {
            if (uninstalling)
            {
                selection.InstalledUnlocker = InstalledUnlocker.None;
                ProgramData.RemoveInstalledGame(selection.Platform, selection.Id);
                ProgramData.Log.Info($"[InstallForm] Removed from installed.json | Game: {selection.Name} ({selection.Id})", LogDestination.Unlocker);
            }
            else
            {
                InstalledUnlocker unlocker = selection.DetectInstalledUnlocker();
                selection.InstalledUnlocker = unlocker;
                if (unlocker != InstalledUnlocker.None)
                {
                    int dlcCount = selection.DLC.Count();
                    ProgramData.UpsertInstalledGame(selection.ToInstalledGameRecord());
                    ProgramData.Log.Info($"[InstallForm] Saved to installed.json: {unlocker} with {dlcCount} DLCs | Game: {selection.Name} ({selection.Id})", LogDestination.Unlocker);
                    if (selection.UseProxy && selection.DetectInstalledProxy() is null)
                    {
                        ProgramData.Log.Warn($"[InstallForm] Proxy DLL is missing after install | Game: {selection.Name} ({selection.Id}) | Directory: {selection.PrimaryExecutablePath}");
                        UpdateUser(
                            $"Warning: the proxy DLL for {selection.Name} is missing after install. Your anti-virus " +
                            "software may have removed it; add an exclusion for the game folder and install again.",
                            LogTextBox.Error, false);
                    }
                }
                else
                    ProgramData.Log.Info($"[InstallForm] No unlocker detected after install | Game: {selection.Name} ({selection.Id})", LogDestination.Unlocker);
            }
        }
        MainForm.Current?.Invoke(() => MainForm.Current?.InvalidateGameList());

        Program.Cleanup();
        int activeCount = activeSelections.Count;
        if (activeCount > 0)
        {
            ProgramData.Log.Info($"[InstallForm] Operation completed with {activeCount} failure(s)", LogDestination.Unlocker);
            if (activeCount == 1)
                throw new CustomMessageException($"Operation failed for {activeSelections.First().Name}.");
            else
                throw new CustomMessageException($"Operation failed for {activeCount} programs.");
        }
        ProgramData.Log.Info($"[InstallForm] All operations completed successfully", LogDestination.Unlocker);
    }

    private async void Start()
    {
        Program.Canceled = false;
        acceptButton.Enabled = false;
        retryButton.Enabled = false;
        cancelButton.Enabled = true;
        reselectButton.Enabled = false;
        userProgressBar.Value = userProgressBar.Minimum;
        Antivirus.StatusReporter = (text, color) => UpdateUser(text, color, info: false);
        try
        {
            await Operate();
            UpdateUser(
                $"DLC unlocker(s) successfully {(uninstalling ? "uninstalled" : "installed and generated")} for " +
                selectionCount + " program(s).",
                LogTextBox.Success);
            ProgramData.Log.Info($"[InstallForm] Successfully {(uninstalling ? "uninstalled" : "installed and generated")} for {selectionCount} program(s)", LogDestination.Unlocker);
        }
        catch (Exception exception)
        {
            UpdateUser(
                $"DLC unlocker {(uninstalling ? "uninstallation" : "installation and/or generation")} failed: " +
                exception, LogTextBox.Error);
            ProgramData.Log.Info($"[InstallForm] Operation failed: {exception.Message}", LogDestination.Unlocker);
            retryButton.Enabled = true;
        }
        finally
        {
            Antivirus.StatusReporter = null;
        }

        userProgressBar.Value = userProgressBar.Maximum;
        acceptButton.Enabled = true;
        cancelButton.Enabled = false;
        reselectButton.Enabled = true;
    }

    private void OnLoad(object sender, EventArgs a)
    {
        bool retry = true;
        while (retry)
        {
            try
            {
                userInfoLabel.Text = "Loading . . . ";
                logTextBox.Text = string.Empty;
                selectionCount = 0;
                foreach (Selection selection in Selection.AllEnabled)
                {
                    selectionCount++;
                    _ = activeSelections.Add(selection);
                }

                Start();
                retry = false;
            }
            catch (Exception e)
            {
                retry = e.HandleException(this);
                if (!retry)
                    Close();
            }
        }
    }

    private void OnAccept(object sender, EventArgs e)
    {
        Program.Cleanup();
        Close();
    }

    private void OnRetry(object sender, EventArgs e)
    {
        Program.Cleanup();
        Start();
    }

    private void OnCancel(object sender, EventArgs e) => Program.Cleanup();

    private void OnReselect(object sender, EventArgs e)
    {
        Program.Cleanup();
        Reselecting = true;
        Close();
    }
}