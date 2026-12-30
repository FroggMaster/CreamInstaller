using System;
using System.Collections.Generic;
using Avalonia.Media;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CreamInstaller.Resources;
using CreamInstaller.Utility;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using static CreamInstaller.Platforms.Paradox.ParadoxLauncher;
using static CreamInstaller.Resources.Resources;
namespace CreamInstaller.Views;

internal sealed class InstallWindow : Window
{
    private readonly HashSet<Selection> activeSelections = new();
    // Avalonia controls (declared here; Designer fields replaced)
    private ProgressBar userProgressBar;
    private TextBlock userInfoLabel;
    private TextBox logTextBox;
    private Button acceptButton;
    private Button retryButton;
    private Button cancelButton;
    private Button reselectButton;
    private readonly bool uninstalling;
    private int completeOperationsCount;
    private int operationsCount;
    internal bool Reselecting;
    private int selectionCount;

    internal InstallWindow(bool uninstall = false)
    {
        Title = Program.ApplicationName;
        Width = 760;
        Height = 480;
        MinWidth = 560;
        MinHeight = 360;
        uninstalling = uninstall;
        BuildLayout();
    }

    private void BuildLayout()
    {
        Grid root = new() { Margin = new Avalonia.Thickness(12) };
        root.RowDefinitions.Add(new Avalonia.Controls.RowDefinition { Height = Avalonia.Controls.GridLength.Auto });
        root.RowDefinitions.Add(new Avalonia.Controls.RowDefinition { Height = Avalonia.Controls.GridLength.Auto });
        root.RowDefinitions.Add(new Avalonia.Controls.RowDefinition { Height = new Avalonia.Controls.GridLength(1, Avalonia.Controls.GridUnitType.Star) });
        root.RowDefinitions.Add(new Avalonia.Controls.RowDefinition { Height = Avalonia.Controls.GridLength.Auto });

        userInfoLabel = new TextBlock { Text = "Loading . . . ", Margin = new Avalonia.Thickness(0, 0, 0, 6) };
        Avalonia.Controls.Grid.SetRow(userInfoLabel, 0);
        root.Children.Add(userInfoLabel);

        userProgressBar = new ProgressBar { Minimum = 0, Maximum = 100, Value = 0, Height = 16, Margin = new Avalonia.Thickness(0, 0, 0, 6) };
        Avalonia.Controls.Grid.SetRow(userProgressBar, 1);
        root.Children.Add(userProgressBar);

        logTextBox = new TextBox
        {
            AcceptsReturn = true,
            IsReadOnly = true,
            FontFamily = new FontFamily("Consolas, Menlo, monospace"),
            Background = new SolidColorBrush(LogTextBox.Background),
            Foreground = new SolidColorBrush(LogTextBox.Operation),
            TextWrapping = Avalonia.Media.TextWrapping.NoWrap,
        };
        Avalonia.Controls.Grid.SetRow(logTextBox, 2);
        root.Children.Add(logTextBox);

        StackPanel buttons = new() { Orientation = Avalonia.Layout.Orientation.Horizontal, HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Right, Spacing = 8, Margin = new Avalonia.Thickness(0, 8, 0, 0) };
        retryButton = new Button { Content = "Retry", MinWidth = 90, IsEnabled = false };
        retryButton.Click += OnRetry;
        cancelButton = new Button { Content = "Cancel", MinWidth = 90 };
        cancelButton.Click += OnCancel;
        reselectButton = new Button { Content = "Reselect", MinWidth = 90, IsEnabled = false };
        reselectButton.Click += OnReselect;
        acceptButton = new Button { Content = "OK", MinWidth = 90, IsEnabled = false };
        acceptButton.Click += OnAccept;
        buttons.Children.Add(retryButton);
        buttons.Children.Add(cancelButton);
        buttons.Children.Add(reselectButton);
        buttons.Children.Add(acceptButton);
        Avalonia.Controls.Grid.SetRow(buttons, 3);
        root.Children.Add(buttons);

        Content = root;
        Opened += OnLoad;
    }

    private void UpdateProgress(int progress)
    {
        if (true)
            Avalonia.Threading.Dispatcher.UIThread.Invoke(() =>
            {
                int value = (int)((float)completeOperationsCount / operationsCount * 100) + progress / operationsCount;
                if (value < userProgressBar.Value)
                    return;
                userProgressBar.Value = Math.Clamp(value, 0, 100);
            });
    }

    public static implicit operator InstallerLog(InstallWindow w) => w is null ? null : new InstallerLog(w.UpdateUser);

    internal void UpdateUser(string text, Color color, bool info = true, bool log = true)
    {
        if (info)
            _ = Avalonia.Threading.Dispatcher.UIThread.Invoke(() => userInfoLabel.Text = text);
        if (log && true)
            Avalonia.Threading.Dispatcher.UIThread.Invoke(() =>
            {
                if (logTextBox.Text.Length > 0)
                    logTextBox.Text += Environment.NewLine;
                logTextBox.Text += text;
                logTextBox.CaretIndex = logTextBox.Text.Length;
            });
    }


    // Remove stale Windows PE proxies (winmm.dll etc.) that older builds dropped
    // into native .app bundles; native games load libsteam_api.dylib instead.
    private void CleanupLegacyNativeProxies(Selection selection)
    {
        if (CreamInstaller.Resources.MacSteamProxy.FindNativeLibraries(selection.RootDirectory).Count == 0)
            return;
        foreach (string proxyName in new[] { "winmm.dll", "winhttp.dll", "version.dll" })
        {
            foreach (string dir in selection.DllDirectories.Concat(selection.ExecutableDirectories.Select(e => e.directory)))
            {
                string path = Path.Combine(dir, proxyName);
                if (path.FileExists() && path.TryGetFileBinaryType(out var bt) && bt != BinaryType.Unknown)
                {
                    // Only PE files are legacy junk here; a Mach-O file with .dll name is left alone.
                    try { path.DeleteFile(true); UpdateUser($"Removed legacy Windows proxy: {path}", LogTextBox.Action, false); } catch { }
                }
            }
        }
    }

    private async Task OperateFor(Selection selection)
    {
        UpdateProgress(0);
        CleanupLegacyNativeProxies(selection);
        if (selection.Id == "PL")
        {
            UpdateUser("Repairing Paradox Launcher . . . ", LogTextBox.Operation);
            _ = await Repair(this, selection);
        }

        bool useKoaloader = selection.UseProxy && (Program.UseSmokeAPI || selection.Platform is not Platform.Steam);
        bool useCreamApiProxy = selection.UseProxy && !Program.UseSmokeAPI &&
                                (selection.Platform is Platform.Steam || selection.Platform is Platform.Paradox &&
                                    selection.ExtraSelections.Any(s => s.Platform is Platform.Steam));
        bool useSmokeApiProxy = selection.UseProxy && Program.UseSmokeAPI &&
                                (selection.Platform is Platform.Steam || selection.Platform is Platform.Paradox &&
                                    selection.ExtraSelections.Any(s => s.Platform is Platform.Steam));

        UpdateUser(
            $"{(uninstalling ? "Uninstalling" : "Installing")}" + $" {(uninstalling ? "from" : "for")} " +
            selection.Name + $" with root directory \"{selection.RootDirectory}\" . . . ", LogTextBox.Operation);
        IEnumerable<string> invalidDirectories = (await selection.RootDirectory.GetExecutables())
            ?.Where(d => selection.ExecutableDirectories.All(s => s.directory != Path.GetDirectoryName(d.path)))
            .Select(d => Path.GetDirectoryName(d.path));
        if (selection.ExecutableDirectories.All(s => s.directory != selection.RootDirectory))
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
                    await Koaloader.Uninstall(directory, selection.RootDirectory, this);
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
                        await Koaloader.Uninstall(directory, selection.RootDirectory, this);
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
                    bool nativeLibHere = Path.Combine(directory, CreamInstaller.Resources.MacSteamProxy.OriginalFileName).FileExists()
                        || Path.Combine(directory, CreamInstaller.Resources.MacSteamProxy.BackupFileName).FileExists();
                    if (uninstallingForProxy
                            ? nativeLibHere || api32_o.FileExists() || api64_o.FileExists() || old_config.FileExists() ||
                              config.FileExists() || old_log.FileExists() || log.FileExists()
                              || cache.FileExists()
                            : nativeLibHere || api32.FileExists() || api64.FileExists())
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
                    bool nativeLibHere = Path.Combine(directory, CreamInstaller.Resources.MacSteamProxy.OriginalFileName).FileExists()
                        || Path.Combine(directory, CreamInstaller.Resources.MacSteamProxy.BackupFileName).FileExists();
                    if (uninstallingForProxy
                            ? nativeLibHere || api32_o.FileExists() || api64_o.FileExists() || config.FileExists()
                            : nativeLibHere || api32.FileExists() || api64.FileExists())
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
            foreach ((string directory, BinaryType binaryType) in selection.ExecutableDirectories)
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
                    UpdateUser("Installing Koaloader for " + selection.Name + $" in directory \"{directory}\" . . . ",
                        LogTextBox.Operation);
                    await Koaloader.Install(directory, binaryType, selection, selection.RootDirectory, this);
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
                }
                else
                    ProgramData.Log.Info($"[InstallForm] No unlocker detected after install | Game: {selection.Name} ({selection.Id})", LogDestination.Unlocker);
            }
        }
        MainWindow.Current?.InvalidateGameList();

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
        acceptButton.IsEnabled = false;
        retryButton.IsEnabled = false;
        cancelButton.IsEnabled = true;
        reselectButton.IsEnabled = false;
        userProgressBar.Value = userProgressBar.Minimum;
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
            retryButton.IsEnabled = true;
        }

        userProgressBar.Value = userProgressBar.Maximum;
        acceptButton.IsEnabled = true;
        cancelButton.IsEnabled = false;
        reselectButton.IsEnabled = true;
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