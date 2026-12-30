using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using CreamInstaller.Components;
using CreamInstaller.Platforms.Epic;
using CreamInstaller.Platforms.Epic.Heroic;
using CreamInstaller.Platforms.Paradox;
using CreamInstaller.Platforms.Steam;
using CreamInstaller.Platforms.Ubisoft;
using CreamInstaller.Resources;
using CreamInstaller.Utility;
using static CreamInstaller.Resources.Resources;

namespace CreamInstaller.Views;

internal sealed class MainWindow : Window
{
    private static MainWindow current;
    private static readonly object currentLock = new();

    private readonly ConcurrentDictionary<string, string> remainingDLCs = new();
    private readonly ConcurrentDictionary<string, string> remainingGames = new();

    private bool initialLoad = true;
    private List<(Platform platform, string id, string name)> programsToScan;

    private const int SteamCmdTimeoutMs = 16000;
    private const string DlcRefreshLogPrefix = "[DLCRefresh] ";

    private GameTree newGamesTree;
    private GameTree installedGamesTree;
    private TextBlock newGamesHeader;
    private TextBlock installedGamesHeader;
    private Grid stackedLayout;
    private Grid tabsHost;
    private StackPanel tabsStrip;
    private Button newGamesTabHeader;
    private Button installedGamesTabHeader;
    private Panel tabsContentPanel;
    private int selectedGamesTab;

    private CreamInstaller.Components.ToggleSwitch useSmokeApiToggle;
    private TextBlock useSmokeApiLabel;
    private Button useSmokeApiHelpButton;
    private CheckBox allCheckBox;
    private Button scanButton;
    private Button installButton;
    private Button uninstallButton;
    private Button settingsButton;
    private ProgressBar progressBar;
    private TextBlock progressLabel;
    private TextBlock progressLabelGames;
    private TextBlock progressLabelDLCs;
    private TextBlock noneFoundLabel;

    internal MainWindow()
    {
        Title = Program.ApplicationName;
        Width = 880;
        Height = 560;
        MinWidth = 640;
        MinHeight = 420;
        BuildLayout();
        ApplyGamesLayout(Program.GamesLayout);
    }

    internal static MainWindow Current
    {
        get
        {
            lock (currentLock)
            {
                current ??= new MainWindow();
                return current;
            }
        }
    }

    private void BuildLayout()
    {
        bool dark = Program.DarkModeEnabled;

        Grid root = new() { Margin = new Thickness(12) };
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // top options
        root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) }); // games
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // progress labels
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // bottom buttons

        // Top options row: [toggle][label][?] ... [Select All] [Rescan] [Settings]
        StackPanel topRow = new() { Orientation = Orientation.Horizontal, Spacing = 6 };
        useSmokeApiToggle = new CreamInstaller.Components.ToggleSwitch { Checked = Program.UseSmokeAPI };
        useSmokeApiToggle.CheckedChanged += OnUseSmokeApiToggleChanged;
        topRow.Children.Add(useSmokeApiToggle);
        useSmokeApiLabel = new TextBlock { Text = Program.UseSmokeAPI ? "Selected Unlocker: SmokeAPI" : "Selected Unlocker: CreamAPI", VerticalAlignment = VerticalAlignment.Center };
        topRow.Children.Add(useSmokeApiLabel);
        useSmokeApiHelpButton = new Button { Content = "?", Width = 24, Height = 24 };
        useSmokeApiHelpButton.Click += OnUseSmokeAPIHelpButtonClicked;
        topRow.Children.Add(useSmokeApiHelpButton);
        topRow.Children.Add(new Border { Width = 24 });
        allCheckBox = new CheckBox { Content = "Select All", IsChecked = false, VerticalAlignment = VerticalAlignment.Center };
        allCheckBox.IsCheckedChanged += OnAllCheckBoxChanged;
        topRow.Children.Add(allCheckBox);
        Grid.SetRow(topRow, 0);
        root.Children.Add(topRow);

        // Games host (stacked or tabs)
        Border gamesBorder = new()
        {
            BorderBrush = new SolidColorBrush(dark ? Color.Parse("#3F3F46") : Color.Parse("#ABADB3")),
            BorderThickness = new Thickness(1),
            Padding = new Thickness(4),
        };
        Grid.SetRow(gamesBorder, 1);

        newGamesTree = CreateGamesTree();
        installedGamesTree = CreateGamesTree();

        Grid newPanel = CreateGamesPanel("New Games", newGamesTree, out newGamesHeader);
        Grid installedPanel = CreateGamesPanel("Installed Games", installedGamesTree, out installedGamesHeader);
        newGamesPanelGrid = newPanel;
        installedGamesPanelGrid = installedPanel;

        stackedLayout = new Grid();
        stackedLayout.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        stackedLayout.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        stackedLayout.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        Border splitter = new() { Height = 6, Background = Brushes.Transparent };
        Grid.SetRow(newPanel, 0);
        Grid.SetRow(splitter, 1);
        Grid.SetRow(installedPanel, 2);
        stackedLayout.Children.Add(newPanel);
        stackedLayout.Children.Add(splitter);
        stackedLayout.Children.Add(installedPanel);

        tabsHost = new Grid();
        tabsHost.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        tabsHost.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        tabsStrip = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 0 };
        newGamesTabHeader = new Button { Content = "New Games" };
        installedGamesTabHeader = new Button { Content = "Installed Games" };
        newGamesTabHeader.Click += (_, _) => SelectGamesTab(0);
        installedGamesTabHeader.Click += (_, _) => SelectGamesTab(1);
        tabsStrip.Children.Add(newGamesTabHeader);
        tabsStrip.Children.Add(installedGamesTabHeader);
        tabsContentPanel = new Panel();
        Grid.SetRow(tabsStrip, 0);
        Grid.SetRow(tabsContentPanel, 1);
        tabsHost.Children.Add(tabsStrip);
        tabsHost.Children.Add(tabsContentPanel);

        gamesBorder.Child = stackedLayout;
        root.Children.Add(gamesBorder);
        gamesBorderTag = gamesBorder;

        // Progress area
        StackPanel progressStack = new() { Spacing = 2, Margin = new Thickness(0, 6, 0, 0) };
        progressLabel = new TextBlock { Text = "Gathering and caching programs . . ." };
        progressLabelGames = new TextBlock();
        progressLabelDLCs = new TextBlock();
        progressBar = new ProgressBar { Minimum = 0, Maximum = 100, Value = 0, Height = 14 };
        progressStack.Children.Add(progressLabel);
        progressStack.Children.Add(progressLabelGames);
        progressStack.Children.Add(progressLabelDLCs);
        progressStack.Children.Add(progressBar);
        Grid.SetRow(progressStack, 2);
        root.Children.Add(progressStack);
        progressStackRef = progressStack;

        noneFoundLabel = new TextBlock
        {
            Text = "No applicable programs and/or games found.",
            HorizontalAlignment = HorizontalAlignment.Center,
            IsVisible = false,
            Margin = new Thickness(0, 4, 0, 0),
        };
        Grid.SetRow(noneFoundLabel, 2);
        root.Children.Add(noneFoundLabel);

        // Bottom buttons
        Grid bottomRow = new();
        bottomRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        bottomRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        bottomRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        bottomRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        scanButton = new Button { Content = "Rescan", MinWidth = 90 };
        scanButton.Click += OnScan;
        settingsButton = new Button { Content = "Settings", MinWidth = 90 };
        settingsButton.Click += OnSettingsButtonClick;
        uninstallButton = new Button { Content = "Uninstall Selected", MinWidth = 140, IsEnabled = false };
        uninstallButton.Click += OnUninstall;
        installButton = new Button { Content = "Generate and Install", MinWidth = 150, IsEnabled = false };
        installButton.Click += OnInstall;
        Grid.SetColumn(scanButton, 0);
        scanButton.HorizontalAlignment = HorizontalAlignment.Left;
        Grid.SetColumn(settingsButton, 1);
        Grid.SetColumn(uninstallButton, 2);
        Grid.SetColumn(installButton, 3);
        bottomRow.Children.Add(scanButton);
        bottomRow.Children.Add(settingsButton);
        bottomRow.Children.Add(uninstallButton);
        bottomRow.Children.Add(installButton);
        Grid.SetRow(bottomRow, 3);
        root.Children.Add(bottomRow);

        Content = root;

        newGamesTree.RowCheckedChanged += _ => SyncAllCheckBox();
        installedGamesTree.RowCheckedChanged += _ => SyncAllCheckBox();
        newGamesTree.ProxyChanged += _ => { };
        installedGamesTree.ProxyChanged += _ => { };
        newGamesTree.ExtraProtectionChanged += _ => { };
        installedGamesTree.ExtraProtectionChanged += _ => { };
        newGamesTree.RowRightClicked += OnNodeRightClick;
        installedGamesTree.RowRightClicked += OnNodeRightClick;
    }

    private Grid newGamesPanelGrid;
    private Grid installedGamesPanelGrid;
    private Border gamesBorderTag;
    private StackPanel progressStackRef;

    private GameTree CreateGamesTree()
    {
        GameTree tree = new() { SortByName = Program.SortByName };
        ScrollViewer scroll = new() { Content = tree, HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto };
        // Tree itself is the visual; scrolling handled by wrapping in ScrollViewer at panel level instead.
        return tree;
    }

    private static Grid CreateGamesPanel(string headerText, GameTree tree, out TextBlock header)
    {
        header = new TextBlock { Text = headerText, FontWeight = FontWeight.Bold, Margin = new Thickness(4, 2, 0, 2) };
        Grid panel = new();
        panel.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        panel.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        Grid.SetRow(header, 0);
        ScrollViewer scroll = new() { Content = tree, HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto, VerticalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto };
        Grid.SetRow(scroll, 1);
        panel.Children.Add(header);
        panel.Children.Add(scroll);
        return panel;
    }

    private void SelectGamesTab(int index)
    {
        selectedGamesTab = index;
        newGamesTabHeader.Classes.Clear();
        installedGamesTabHeader.Classes.Clear();
        tabsContentPanel.Children.Clear();
        Grid panel = index == 0 ? newGamesPanelGrid : installedGamesPanelGrid;
        // Avalonia controls may have only one visual parent: detach first.
        if (panel.Parent is Panel oldParent) oldParent.Children.Remove(panel);
        else if (panel.Parent is Avalonia.Controls.ContentControl cc && cc.Content == panel) cc.Content = null;
        tabsContentPanel.Children.Add(panel);
    }

    internal void ApplyGamesLayout(GamesLayout layout)
    {
        bool stacked = layout == GamesLayout.Stacked;
        newGamesHeader.IsVisible = stacked;
        installedGamesHeader.IsVisible = stacked;
        if (stacked)
        {
            // Move panels back into the stacked grid (detach from tabs first).
            DetachFromParent(newGamesPanelGrid);
            DetachFromParent(installedGamesPanelGrid);
            if (!stackedLayout.Children.Contains(newGamesPanelGrid))
                stackedLayout.Children.Insert(0, newGamesPanelGrid);
            if (!stackedLayout.Children.Contains(installedGamesPanelGrid))
                stackedLayout.Children.Add(installedGamesPanelGrid);
            gamesBorderTag.Child = stackedLayout;
        }
        else
        {
            gamesBorderTag.Child = tabsHost;
            SelectGamesTab(selectedGamesTab);
        }
        UpdateGamesLayoutTexts();
    }

    private static void DetachFromParent(Control control)
    {
        if (control.Parent is Panel parent) parent.Children.Remove(control);
        else if (control.Parent is ContentControl cc && cc.Content == control) cc.Content = null;
    }

    internal void UpdateSortOrder(bool sortByName)
    {
        newGamesTree.SortByName = sortByName;
        installedGamesTree.SortByName = sortByName;
        RebuildTrees();
    }

    private void UpdateGamesLayoutTexts()
    {
        int newCount = Selection.All.Keys.Count(s => s.InstalledUnlocker == InstalledUnlocker.None);
        int installedCount = Selection.All.Count - newCount;
        newGamesHeader.Text = $"New Games ({newCount})";
        installedGamesHeader.Text = $"Installed Games ({installedCount})";
        newGamesTabHeader.Content = $"New Games ({newCount})";
        installedGamesTabHeader.Content = $"Installed Games ({installedCount})";
    }

    internal void RebuildTrees()
    {
        List<Selection> newGames = Selection.All.Keys.Where(s => s.InstalledUnlocker == InstalledUnlocker.None).ToList();
        List<Selection> installed = Selection.All.Keys.Where(s => s.InstalledUnlocker != InstalledUnlocker.None).ToList();
        newGamesTree.Rebuild(newGames);
        installedGamesTree.Rebuild(installed);
        UpdateGamesLayoutTexts();
        SyncAllCheckBox();
        RefreshButtons();
    }

    internal void InvalidateGameList() => Dispatcher.UIThread.Post(RebuildTrees);

    private void SyncAllCheckBox()
    {
        bool allChecked = Selection.All.Keys.All(s => s.Enabled && s.DLC.All(d => d.Name == "Unknown" || d.Enabled));
        bool any = Selection.All.Count > 0;
        allCheckBox.IsCheckedChanged -= OnAllCheckBoxChanged;
        allCheckBox.IsChecked = any && allChecked;
        allCheckBox.IsCheckedChanged += OnAllCheckBoxChanged;
        RefreshButtons();
    }

    private void RefreshButtons()
    {
        bool anyEnabled = Selection.AllEnabled.Any();
        installButton.IsEnabled = anyEnabled;
        uninstallButton.IsEnabled = anyEnabled;
    }

    private static void UpdateRemaining(TextBlock label, ConcurrentDictionary<string, string> list, string descriptor)
        => label.Text = list.IsEmpty ? "" : $"Remaining {descriptor} ({list.Count}): " + string.Join(", ", list.Values);

    private void UpdateRemainingGames() => Dispatcher.UIThread.Post(() => UpdateRemaining(progressLabelGames, remainingGames, "games"));
    private void AddToRemainingGames(string gameName)
    {
        if (Program.Canceled) return;
        remainingGames[gameName] = gameName;
        UpdateRemainingGames();
    }
    private void RemoveFromRemainingGames(string gameName)
    {
        if (Program.Canceled) return;
        _ = remainingGames.Remove(gameName, out _);
        UpdateRemainingGames();
    }
    private void UpdateRemainingDLCs() => Dispatcher.UIThread.Post(() => UpdateRemaining(progressLabelDLCs, remainingDLCs, "DLCs"));
    private void AddToRemainingDLCs(string dlcId)
    {
        if (Program.Canceled) return;
        remainingDLCs[dlcId] = dlcId;
        UpdateRemainingDLCs();
    }
    private void RemoveFromRemainingDLCs(string dlcId)
    {
        if (Program.Canceled) return;
        _ = remainingDLCs.Remove(dlcId, out _);
        UpdateRemainingDLCs();
    }

    private static async Task<T> WithTimeout<T>(Task<T> task, int millisecondsTimeout)
    {
        if (await Task.WhenAny(task, Task.Delay(millisecondsTimeout)) == task)
            return await task;
        return default;
    }

    private static async Task<string> ResolveSteamDlcName(string dlcId, string parentGameName = null, string parentGameId = null)
    {
        StoreAppData dlcStore = await SteamStore.QueryStoreAPI(dlcId, isDlc: true, attempts: 0, parentGameName, parentGameId);
        if (dlcStore?.Name is not null)
            return dlcStore.Name;
        CmdAppData dlcCmd = await SteamCMD.GetAppInfo(dlcId);
        return dlcCmd?.Common?.Name ?? "Unknown";
    }

    // ── Scan flow (adapted from WinForms MainForm.OnLoad / GetApplicablePrograms) ──

    private async Task GetApplicablePrograms(IProgress<int> progress, bool uninstallAll = false)
    {
        if (!uninstallAll && (programsToScan is null || programsToScan.Count < 1))
            return;
        int totalGameCount = 0;
        int completeGameCount = 0;

        void AddRemaining(string gameName)
        {
            AddToRemainingGames(gameName);
            progress.Report(-Interlocked.Increment(ref totalGameCount));
            progress.Report(completeGameCount);
        }
        void RemoveRemaining(string gameName)
        {
            RemoveFromRemainingGames(gameName);
            progress.Report(Interlocked.Increment(ref completeGameCount));
        }

        if (Program.Canceled)
            return;
        remainingGames.Clear();
        remainingDLCs.Clear();
        System.Diagnostics.Stopwatch scanTimer = System.Diagnostics.Stopwatch.StartNew();
        double totalLibraryScanSeconds = 0;
        int totalGamesDetected = 0;
        int steamCount = 0, epicCount = 0, ubisoftCount = 0;
        double steamSeconds = 0, epicSeconds = 0, ubiSeconds = 0;

        if (!uninstallAll && programsToScan is { Count: > 0 })
        {
            string platforms = string.Join(", ", programsToScan.Select(p => p.platform.ToString()).Distinct());
            ProgramData.Log.Info($"[Scan] User selected {programsToScan.Count} game(s) for scanning on {platforms}", LogDestination.Scan);
        }
        List<Task> appTasks = new();
        if (uninstallAll || programsToScan.Any(c => c.platform is Platform.Paradox))
        {
            AddRemaining("Paradox Launcher");
            HashSet<string> dllDirectories =
                await ParadoxLauncher.InstallPath.GetDllDirectoriesFromGameDirectory(Platform.Paradox);
            if (dllDirectories is not null)
            {
                Selection selection = Selection.GetOrCreate(Platform.Paradox, "PL", "Paradox Launcher",
                    ParadoxLauncher.InstallPath, dllDirectories,
                    await ParadoxLauncher.InstallPath.GetExecutableDirectories(validFunc: path =>
                        !Path.GetFileName(path).Contains("bootstrapper")));
                if (uninstallAll)
                    selection.Enabled = true;
                RemoveRemaining("Paradox Launcher");
            }
        }

        int steamGamesToCheck = 0;
        TaskCompletionSource gameQueriesDone = new();
        if (uninstallAll || programsToScan.Any(c => c.platform is Platform.Steam))
        {
            System.Diagnostics.Stopwatch steamLibTimer = System.Diagnostics.Stopwatch.StartNew();
            List<(string appId, string name, string branch, int buildId, string gameDirectory)> steamGames =
                await SteamLibrary.GetGames();
            steamLibTimer.Stop();
            steamCount = steamGames.Count;
            steamSeconds = steamLibTimer.Elapsed.TotalSeconds;
            totalLibraryScanSeconds += steamSeconds;
            ProgramData.Log.Info($"[Steam] Scanned library: {steamCount} games in {steamSeconds:F3}s", LogDestination.Scan);
            totalGamesDetected += steamCount;
            int steamToProcess = 0, steamBlocked = 0, steamNotSelected = 0;
            steamGamesToCheck = steamGames.Count;
            foreach ((string appId, string name, string branch, int buildId, string gameDirectory) in steamGames)
            {
                if (Program.Canceled)
                    return;
                if (!uninstallAll)
                {
                    var blockReason = Program.GetGameBlockedReason(name, gameDirectory);
                    if (blockReason is not null)
                    {
                        steamBlocked++;
                        ProgramData.Log.Info($"[Steam] Skipping blocked game: {name} ({appId}) — {blockReason}", LogDestination.Scan);
                        _ = Interlocked.Decrement(ref steamGamesToCheck);
                        continue;
                    }
                    if (!programsToScan.Any(c => c.platform is Platform.Steam && c.id == appId))
                    {
                        steamNotSelected++;
                        _ = Interlocked.Decrement(ref steamGamesToCheck);
                        continue;
                    }
                }
                steamToProcess++;
                AddRemaining(name);
                Task task = Task.Run(async () =>
                {
                    if (Program.Canceled)
                        return;
                    HashSet<string> dllDirectories =
                        await gameDirectory.GetDllDirectoriesFromGameDirectory(Platform.Steam);
                    bool nativeSteamLib = CreamInstaller.Resources.MacSteamProxy.FindNativeLibraries(gameDirectory).Count > 0;
                    bool steamApiDllMissing = dllDirectories is null && !nativeSteamLib;
                    if (nativeSteamLib && dllDirectories is null)
                    {
                        dllDirectories = [];
                        foreach (var lib in CreamInstaller.Resources.MacSteamProxy.FindNativeLibraries(gameDirectory))
                            _ = dllDirectories.Add(Path.GetDirectoryName(lib.LibraryPath) ?? gameDirectory);
                        ProgramData.Log.Info($"[Steam] {name} ({appId}): native libsteam_api.dylib found — Mach-O proxy installation available", LogDestination.Scan);
                    }
                    if (steamApiDllMissing)
                    {
                        dllDirectories = [];
                        ProgramData.Log.Info($"[Steam] {name} ({appId}): no steam_api.dll or steam_api64.dll found — forced proxying will be used", LogDestination.Scan);
                        if (uninstallAll)
                        {
                            _ = Interlocked.Decrement(ref steamGamesToCheck);
                            RemoveRemaining(name);
                            return;
                        }
                    }

                    if (uninstallAll)
                    {
                        Selection bareSelection = Selection.GetOrCreate(Platform.Steam, appId, name, gameDirectory,
                            dllDirectories,
                            await gameDirectory.GetExecutableDirectories(true));
                        bareSelection.Enabled = true;
                        RemoveRemaining(name);
                        return;
                    }

                    if (Program.Canceled)
                        return;
                    StoreAppData storeAppData = await SteamStore.QueryStoreAPI(appId);
                    _ = Interlocked.Decrement(ref steamGamesToCheck);
                    if (Volatile.Read(ref steamGamesToCheck) == 0)
                        gameQueriesDone.TrySetResult();
                    CmdAppData cmdAppData = await WithTimeout(SteamCMD.GetAppInfo(appId, branch, buildId), SteamCmdTimeoutMs);
                    if (storeAppData is null && cmdAppData is null)
                    {
                        ProgramData.Log.Info($"[Steam] Skipping {name} ({appId}): no store data from Steam Store or SteamCMD — unable to determine DLCs", LogDestination.Scan);
                        RemoveRemaining(name);
                        return;
                    }

                    if (Program.Canceled)
                        return;
                    ConcurrentDictionary<SelectionDLC, byte> dlc = new();
                    List<Task> dlcTasks = [];
                    HashSet<string> dlcIds = [];
                    if (storeAppData is not null)
                        foreach (string dlcId in await SteamStore.ParseDlcAppIds(storeAppData))
                            _ = dlcIds.Add(dlcId);
                    if (cmdAppData is not null)
                        foreach (string dlcId in await SteamCMD.ParseDlcAppIds(cmdAppData))
                            _ = dlcIds.Add(dlcId);
                    if (dlcIds.Count > 0)
                        foreach (string dlcAppId in dlcIds)
                        {
                            if (Program.Canceled)
                                return;
                            AddToRemainingDLCs(dlcAppId);
                            Task inner = Task.Run(async () =>
                            {
                                if (Program.Canceled)
                                    return;
                                while (!Program.Canceled)
                                {
                                    Task completed = await Task.WhenAny(gameQueriesDone.Task, Task.Delay(250));
                                    if (completed == gameQueriesDone.Task)
                                        break;
                                }
                                if (Program.Canceled)
                                    return;
                                string fullGameAppId = null;
                                string dlcName = null;
                                string dlcIcon = null;
                                bool onSteamStore = false;
                                StoreAppData dlcStoreAppData = await SteamStore.QueryStoreAPI(dlcAppId, true, 0, name, appId);
                                if (dlcStoreAppData is not null)
                                {
                                    dlcName = dlcStoreAppData.Name;
                                    dlcIcon = dlcStoreAppData.HeaderImage;
                                    onSteamStore = true;
                                    fullGameAppId = dlcStoreAppData.FullGame?.AppId;
                                }
                                else
                                {
                                    CmdAppData dlcCmdAppData = await SteamCMD.GetAppInfo(dlcAppId);
                                    if (dlcCmdAppData is not null)
                                    {
                                        dlcName = dlcCmdAppData.Common?.Name;
                                        string dlcIconStaticId = dlcCmdAppData.Common?.Icon;
                                        dlcIconStaticId ??= dlcCmdAppData.Common?.LogoSmall;
                                        dlcIconStaticId ??= dlcCmdAppData.Common?.Logo;
                                        if (dlcIconStaticId is not null)
                                            dlcIcon = IconGrabber.SteamAppImagesPath + @$"/{dlcAppId}/{dlcIconStaticId}.jpg";
                                        fullGameAppId = dlcCmdAppData.Common?.Parent;
                                    }
                                }

                                if (fullGameAppId != null && fullGameAppId != appId)
                                {
                                    string fullGameName = null;
                                    string fullGameIcon = null;
                                    bool fullGameOnSteamStore = false;
                                    StoreAppData fullGameStoreAppData =
                                        await SteamStore.QueryStoreAPI(fullGameAppId, true, 0, null, null);
                                    if (fullGameStoreAppData is not null)
                                    {
                                        fullGameName = fullGameStoreAppData.Name;
                                        fullGameIcon = fullGameStoreAppData.HeaderImage;
                                        fullGameOnSteamStore = true;
                                    }
                                    else
                                    {
                                        CmdAppData fullGameAppInfo = await SteamCMD.GetAppInfo(fullGameAppId);
                                        if (fullGameAppInfo is not null)
                                        {
                                            fullGameName = fullGameAppInfo.Common?.Name;
                                            string fullGameIconStaticId = fullGameAppInfo.Common?.Icon;
                                            fullGameIconStaticId ??= fullGameAppInfo.Common?.LogoSmall;
                                            fullGameIconStaticId ??= fullGameAppInfo.Common?.Logo;
                                            if (fullGameIconStaticId is not null)
                                                fullGameIcon = IconGrabber.SteamAppImagesPath + @$"/{fullGameAppId}/{fullGameIconStaticId}.jpg";
                                        }
                                    }

                                    if (Program.Canceled)
                                        return;
                                    if (!string.IsNullOrWhiteSpace(fullGameName) && fullGameAppId != dlcAppId && !Selection.FromId(Platform.Steam, appId)?.DLCById.ContainsKey(fullGameAppId) == true)
                                    {
                                        SelectionDLC fullGameDlc = SelectionDLC.GetOrCreate(
                                            fullGameOnSteamStore ? DLCType.Steam : DLCType.SteamHidden, appId,
                                            fullGameAppId, fullGameName);
                                        fullGameDlc.Icon = fullGameIcon;
                                        _ = dlc.TryAdd(fullGameDlc, default);
                                    }
                                }

                                if (Program.Canceled)
                                    return;
                                if (string.IsNullOrWhiteSpace(dlcName))
                                    dlcName = "Unknown";
                                SelectionDLC _dlc = SelectionDLC.GetOrCreate(
                                    onSteamStore ? DLCType.Steam : DLCType.SteamHidden, appId, dlcAppId, dlcName);
                                _dlc.Icon = dlcIcon;
                                _ = dlc.TryAdd(_dlc, default);
                                RemoveFromRemainingDLCs(dlcAppId);
                            });
                            dlcTasks.Add(inner);
                        }
                    else
                    {
                        ProgramData.Log.Info($"[Steam] Skipping {name} ({appId}): no DLC entries found in store data", LogDestination.Scan);
                        RemoveRemaining(name);
                        return;
                    }

                    if (Program.Canceled)
                        return;
                    foreach (Task t in dlcTasks)
                    {
                        if (Program.Canceled)
                            return;
                        await t;
                    }

                    gameQueriesDone.TrySetResult();
                    if (dlc.IsEmpty)
                    {
                        ProgramData.Log.Info($"[Steam] Skipping {name} ({appId}): no DLCs remained after processing", LogDestination.Scan);
                        RemoveRemaining(name);
                        return;
                    }

                    Selection selection = Selection.GetOrCreate(Platform.Steam, appId, storeAppData?.Name ?? name,
                        gameDirectory, dllDirectories,
                        await gameDirectory.GetExecutableDirectories(true));
                    selection.SteamApiDllMissing = steamApiDllMissing;
                    if (steamApiDllMissing)
                    {
                        selection.UseProxy = true;
                        bool has64 = selection.ExecutableDirectories.Any(d => d.binaryType == BinaryType.BIT64);
                        bool has32 = selection.ExecutableDirectories.Any(d => d.binaryType == BinaryType.BIT32);
                        string dllName = (has64, has32) switch
                        {
                            (true, true) => "steam_api.dll / steam_api64.dll",
                            (true, false) => "steam_api64.dll",
                            _ => "steam_api.dll"
                        };
                        selection.ToolTipText = dllName + " was not detected in the game directory. Only proxy installation is available.";
                    }
                    selection.Product = "https://store.steampowered.com/app/" + appId;
                    selection.Icon = IconGrabber.SteamAppImagesPath + @$"/{appId}/{cmdAppData?.Common?.Icon}.jpg";
                    selection.SubIcon = storeAppData?.HeaderImage ?? IconGrabber.SteamAppImagesPath
                        + @$"/{appId}/{cmdAppData?.Common?.ClientIcon}.ico";
                    selection.Publisher = storeAppData?.Publishers?.FirstOrDefault() ?? cmdAppData?.Extended?.Publisher;
                    selection.Website = storeAppData?.Website;
                    if (Program.Canceled)
                        return;
                    await Dispatcher.UIThread.InvokeAsync(() =>
                    {
                        if (Program.Canceled)
                            return;
                        foreach ((SelectionDLC d, _) in dlc)
                        {
                            if (Program.Canceled)
                                return;
                            d.Selection = selection;
                        }
                        RebuildTrees();
                    });
                    if (Program.Canceled)
                        return;
                    RemoveRemaining(name);
                });
                appTasks.Add(task);
            }
            if (!uninstallAll)
                ProgramData.Log.Info($"[Steam] Will process {steamToProcess} selected game(s) for DLC scan ({steamBlocked} blocked, {steamNotSelected} not in current selection)", LogDestination.Scan);
        }

        if (uninstallAll || programsToScan.Any(c => c.platform is Platform.Epic))
        {
            System.Diagnostics.Stopwatch epicLibTimer = System.Diagnostics.Stopwatch.StartNew();
            List<Manifest> epicGames = await EpicLibrary.GetGames();
            epicLibTimer.Stop();
            epicCount = epicGames.Count;
            epicSeconds = epicLibTimer.Elapsed.TotalSeconds;
            totalLibraryScanSeconds += epicSeconds;
            ProgramData.Log.Info($"[Epic] Scanned library: {epicCount} games in {epicSeconds:F3}s", LogDestination.Scan);
            totalGamesDetected += epicCount;
            int epicToProcess = 0, epicBlocked = 0, epicNotSelected = 0;
            foreach (Manifest manifest in epicGames)
            {
                string @namespace = manifest.CatalogNamespace;
                string name = manifest.DisplayName;
                string directory = manifest.InstallLocation;
                if (Program.Canceled)
                    return;
                if (!uninstallAll)
                {
                    var blockReason = Program.GetGameBlockedReason(name, directory);
                    if (blockReason is not null)
                    {
                        epicBlocked++;
                        ProgramData.Log.Info($"[Epic] Skipping blocked game: {name} ({@namespace}) — {blockReason}", LogDestination.Scan);
                        continue;
                    }
                    if (!programsToScan.Any(c => c.platform is Platform.Epic && c.id == @namespace))
                    {
                        epicNotSelected++;
                        continue;
                    }
                }
                epicToProcess++;
                AddRemaining(name);
                Task task = Task.Run(async () =>
                {
                    if (Program.Canceled)
                        return;
                    HashSet<string> dllDirectories = await directory.GetDllDirectoriesFromGameDirectory(Platform.Epic);
                    if (dllDirectories is null)
                    {
                        ProgramData.Log.Info($"[Epic] Skipping {name} ({@namespace}): no EOSSDK-Win32-Shipping.dll or EOSSDK-Win64-Shipping.dll found. Game directory may be incomplete", LogDestination.Scan);
                        RemoveRemaining(name);
                        return;
                    }

                    if (uninstallAll)
                    {
                        Selection bareSelection = Selection.GetOrCreate(Platform.Epic, @namespace, name, directory,
                            dllDirectories,
                            await directory.GetExecutableDirectories(true));
                        bareSelection.Enabled = true;
                        RemoveRemaining(name);
                        return;
                    }

                    if (Program.Canceled)
                        return;
                    List<Task> dlcTasks = new();
                    ConcurrentDictionary<SelectionDLC, byte> catalogItems = new();
                    List<(string id, string name, string product, string icon, string developer)> catalogIds =
                        await EpicStore.QueryCatalog(@namespace);
                    if (catalogIds.Count > 0)
                        foreach ((string id, string name, string product, string icon, string developer) in catalogIds)
                        {
                            if (Program.Canceled)
                                return;
                            AddToRemainingDLCs(id);
                            Task inner = Task.Run(() =>
                            {
                                if (Program.Canceled)
                                    return;
                                SelectionDLC catalogItem = SelectionDLC.GetOrCreate(DLCType.Epic, @namespace, id, name);
                                catalogItem.Icon = icon;
                                catalogItem.Product = product;
                                catalogItem.Publisher = developer;
                                _ = catalogItems.TryAdd(catalogItem, default);
                                RemoveFromRemainingDLCs(id);
                            });
                            dlcTasks.Add(inner);
                        }

                    if (Program.Canceled)
                        return;
                    foreach (Task t in dlcTasks)
                    {
                        if (Program.Canceled)
                            return;
                        await t;
                    }

                    if (catalogItems.IsEmpty)
                    {
                        ProgramData.Log.Info($"[Epic] Skipping {name} ({@namespace}): no catalog/DLC entries found", LogDestination.Scan);
                        RemoveRemaining(name);
                        return;
                    }

                    Selection selection = Selection.GetOrCreate(Platform.Epic, @namespace, name, directory,
                        dllDirectories,
                        await directory.GetExecutableDirectories(true));
                    foreach ((SelectionDLC dlc, _) in catalogItems.Where(dlc => dlc.Key.Name == selection.Name))
                    {
                        if (Program.Canceled)
                            return;
                        selection.Product = "https://www.epicgames.com/store/product/" + dlc.Product;
                        selection.Icon = dlc.Icon;
                        selection.Publisher = dlc.Publisher;
                    }

                    if (Program.Canceled)
                        return;
                    await Dispatcher.UIThread.InvokeAsync(() =>
                    {
                        if (Program.Canceled)
                            return;
                        if (catalogItems.IsEmpty)
                            return;
                        foreach ((SelectionDLC dlc, _) in catalogItems)
                        {
                            if (Program.Canceled)
                                return;
                            dlc.Selection = selection;
                        }
                        RebuildTrees();
                    });
                    if (Program.Canceled)
                        return;
                    RemoveRemaining(name);
                });
                appTasks.Add(task);
            }
            if (!uninstallAll)
                ProgramData.Log.Info($"[Epic] Will process {epicToProcess} selected game(s) for DLC scan ({epicBlocked} blocked, {epicNotSelected} not in current selection)", LogDestination.Scan);
        }

        if (uninstallAll || programsToScan.Any(c => c.platform is Platform.Ubisoft))
        {
            System.Diagnostics.Stopwatch ubiLibTimer = System.Diagnostics.Stopwatch.StartNew();
            List<(string gameId, string name, string gameDirectory)> ubisoftGames = await UbisoftLibrary.GetGames();
            ubiLibTimer.Stop();
            ubisoftCount = ubisoftGames.Count;
            ubiSeconds = ubiLibTimer.Elapsed.TotalSeconds;
            totalLibraryScanSeconds += ubiSeconds;
            ProgramData.Log.Info($"[Ubisoft] Scanned library: {ubisoftCount} games in {ubiSeconds:F3}s", LogDestination.Scan);
            totalGamesDetected += ubisoftCount;
            int ubiToProcess = 0, ubiBlocked = 0, ubiNotSelected = 0;
            foreach ((string gameId, string name, string gameDirectory) in ubisoftGames)
            {
                if (Program.Canceled)
                    return;
                if (!uninstallAll)
                {
                    var blockReason = Program.GetGameBlockedReason(name, gameDirectory);
                    if (blockReason is not null)
                    {
                        ubiBlocked++;
                        ProgramData.Log.Info($"[Ubisoft] Skipping blocked game: {name} ({gameId}) — {blockReason}", LogDestination.Scan);
                        continue;
                    }
                    if (!programsToScan.Any(c => c.platform is Platform.Ubisoft && c.id == gameId))
                    {
                        ubiNotSelected++;
                        continue;
                    }
                }
                ubiToProcess++;
                AddRemaining(name);
                Task task = Task.Run(async () =>
                {
                    if (Program.Canceled)
                        return;
                    HashSet<string> dllDirectories =
                        await gameDirectory.GetDllDirectoriesFromGameDirectory(Platform.Ubisoft);
                    if (dllDirectories is null)
                    {
                        ProgramData.Log.Info($"[Ubisoft] Skipping {name} ({gameId}): no uplay_r1_loader.dll or uplay_r1_loader64.dll found", LogDestination.Scan);
                        RemoveRemaining(name);
                        return;
                    }

                    if (uninstallAll)
                    {
                        Selection bareSelection = Selection.GetOrCreate(Platform.Ubisoft, gameId, name, gameDirectory,
                            dllDirectories,
                            await gameDirectory.GetExecutableDirectories(true));
                        bareSelection.Enabled = true;
                        RemoveRemaining(name);
                        return;
                    }

                    if (Program.Canceled)
                        return;
                    Selection selection = Selection.GetOrCreate(Platform.Ubisoft, gameId, name, gameDirectory,
                        dllDirectories,
                        await gameDirectory.GetExecutableDirectories(true));
                    selection.Icon = IconGrabber.GetDomainFaviconUrl("store.ubi.com");
                    await Dispatcher.UIThread.InvokeAsync(() =>
                    {
                        if (Program.Canceled)
                            return;
                        RebuildTrees();
                    });
                    if (Program.Canceled)
                        return;
                    RemoveRemaining(name);
                });
                appTasks.Add(task);
            }
            if (!uninstallAll)
                ProgramData.Log.Info($"[Ubisoft] Will process {ubiToProcess} selected game(s) ({ubiBlocked} blocked, {ubiNotSelected} not in current selection)", LogDestination.Scan);
        }

        System.Diagnostics.Stopwatch gameDlcTimer = System.Diagnostics.Stopwatch.StartNew();
        await Task.WhenAll(appTasks);
        gameDlcTimer.Stop();

        gameQueriesDone.TrySetResult();

        scanTimer.Stop();
        if (!uninstallAll)
        {
            if (steamCount > 0)
                ProgramData.Log.Info($"[Steam] Total games detected: {steamCount} in {(steamSeconds >= 60 ? $"{steamSeconds / 60:F1} minutes" : $"{steamSeconds:F3}s")}", LogDestination.Scan);
            if (epicCount > 0)
                ProgramData.Log.Info($"[Epic] Total games detected: {epicCount} in {(epicSeconds >= 60 ? $"{epicSeconds / 60:F1} minutes" : $"{epicSeconds:F3}s")}", LogDestination.Scan);
            if (ubisoftCount > 0)
                ProgramData.Log.Info($"[Ubisoft] Total games detected: {ubisoftCount} in {(ubiSeconds >= 60 ? $"{ubiSeconds / 60:F1} minutes" : $"{ubiSeconds:F3}s")}", LogDestination.Scan);
        }
        ProgramData.Log.Info($"[Scan] Game and DLC data gathering: {gameDlcTimer.Elapsed.TotalSeconds:F3}s", LogDestination.Scan);
        ProgramData.Log.Info($"[Scan] Scan completed in {scanTimer.Elapsed.TotalSeconds:F3}s", LogDestination.Scan);
    }

    private void ShowProgress(bool show)
    {
        progressStackRef.IsVisible = show;
    }

    internal async void StartLoad(bool forceScan = false, bool forceProvideChoices = false)
    {
        try
        {
            Program.Canceled = false;
            useSmokeApiToggle.IsEnabled = false;
            scanButton.IsEnabled = false;
            allCheckBox.IsEnabled = false;
            installButton.IsEnabled = false;
            uninstallButton.IsEnabled = false;
            newGamesTree.IsEnabled = false;
            installedGamesTree.IsEnabled = false;
            noneFoundLabel.IsVisible = false;
            progressLabel.Text = "Waiting for user to select which programs/games to scan . . .";
            ShowProgress(true);
            progressBar.Value = 0;
            await ProgramData.Setup();
            ProgramData.ClearLog();
            ProgramData.Log.Info($"[Scan] CreamInstaller {Program.Version} — scan started at {DateTime.Now:yyyy-MM-dd HH:mm:ss}", LogDestination.Scan);

            bool scan = forceScan;
            bool skipScanDialog = initialLoad && programsToScan is null && ProgramData.ReadInstalledGames() is { Count: > 0 };
            initialLoad = false;
            if (skipScanDialog)
            {
                ProgramData.Log.Info("[Scan] Found previously installed DLC unlockers; skipping scan window on initial launch", LogDestination.Scan);
                progressLabel.Text = "Loading previously installed DLC unlockers from last session...";
            }
            if (!scan && (programsToScan is null || programsToScan.Count < 1 || forceProvideChoices) && !skipScanDialog)
            {
                System.Diagnostics.Stopwatch selectionTimer = System.Diagnostics.Stopwatch.StartNew();
                List<(Platform platform, string id, string name, bool alreadySelected)> gameChoices = new();
                if (ParadoxLauncher.InstallPath.DirectoryExists())
                    gameChoices.Add((Platform.Paradox, "PL", "Paradox Launcher",
                        programsToScan is not null &&
                        programsToScan.Any(p => p.platform is Platform.Paradox && p.id == "PL")));
                if (SteamLibrary.InstallPath.DirectoryExists())
                    foreach ((string appId, string name, string _, int _, string _) in
                             (await SteamLibrary.GetGames()).Where(g
                                 => !Program.IsGameBlocked(g.name, g.gameDirectory)))
                        gameChoices.Add((Platform.Steam, appId, name,
                            programsToScan is not null &&
                            programsToScan.Any(p => p.platform is Platform.Steam && p.id == appId)));
                if (EpicLibrary.EpicManifestsPath.DirectoryExists() || HeroicLibrary.HeroicLibraryPath.FileExists())
                    gameChoices.AddRange((await EpicLibrary.GetGames())
                        .Where(m => !Program.IsGameBlocked(m.DisplayName, m.InstallLocation)).Select(manifest
                            => (Platform.Epic, manifest.CatalogNamespace, manifest.DisplayName,
                                programsToScan is not null && programsToScan.Any(p =>
                                    p.platform is Platform.Epic && p.id == manifest.CatalogNamespace))));
                foreach ((string gameId, string name, string _) in (await UbisoftLibrary.GetGames()).Where(g =>
                         !Program.IsGameBlocked(g.name, g.gameDirectory)))
                    gameChoices.Add((Platform.Ubisoft, gameId, name,
                        programsToScan is not null &&
                        programsToScan.Any(p => p.platform is Platform.Ubisoft && p.id == gameId)));
                selectionTimer.Stop();
                ProgramData.Log.Info($"[Total] Total time spent detecting games and libraries: {(selectionTimer.Elapsed.TotalSeconds >= 60 ? $"{selectionTimer.Elapsed.TotalSeconds / 60:F1} minutes" : $"{selectionTimer.Elapsed.TotalSeconds:F3}s")}", LogDestination.Scan);
                if (gameChoices.Count > 0)
                {
                    ScanDialog dialog = new(this);
                    (bool selectResult, List<(Platform platform, string id, string name)> choices) =
                        await dialog.QueryUserAsync("Choose which programs and/or games to scan:", gameChoices);
                    scan = selectResult && choices is not null && choices.Count > 0;

                    const string retry = "\n\nPress the \"Rescan\" button to re-choose.";
                    if (scan)
                    {
                        programsToScan = choices;
                        noneFoundLabel.Text = "None of the chosen programs nor games were applicable!" + retry;
                    }
                    else
                        noneFoundLabel.Text = "You didn't choose any programs nor games!" + retry;
                }
                else
                    noneFoundLabel.Text = "No applicable programs nor games were found on your computer!";
            }

            if (scan)
            {
                bool setup = true;
                int maxProgress = 0;
                int curProgress = 0;
                Progress<int> progress = new();
                IProgress<int> iProgress = progress;
                progress.ProgressChanged += (_, _progress) =>
                {
                    if (Program.Canceled)
                        return;
                    if (_progress < 0 || _progress > maxProgress)
                        maxProgress = -_progress;
                    else
                        curProgress = _progress;
                    int p = maxProgress > 0 ? Math.Max(Math.Min((int)((float)curProgress / maxProgress * 100), 100), 0) : 0;
                    progressLabel.Text =
                        setup
                            ? $"Setting up SteamCMD . . . {p}%"
                            : $"Gathering and caching your applicable games and their DLCs . . . {p}%";
                    progressBar.Value = p;
                };
                if (SteamLibrary.InstallPath.DirectoryExists() && programsToScan is not null &&
                    programsToScan.Any(c => c.platform is Platform.Steam))
                {
                    progressLabel.Text = "Setting up SteamCMD . . . ";
                    if (!await SteamCMD.Setup(iProgress))
                    {
                        ShowProgress(false);
                        StartLoad(forceScan, true);
                        return;
                    }
                }

                setup = false;
                progressLabel.Text = "Gathering and caching your applicable games and their DLCs . . . ";
                Selection.ValidateAll(programsToScan);
                await GetApplicablePrograms(iProgress);
                await SteamCMD.Cleanup();
            }

            if (!scan)
            {
                int loadSteps = 0;
                int loadStep = 0;
                Progress<int> loadProgress = new();
                loadProgress.ProgressChanged += (_, p) =>
                {
                    if (p < 0) loadSteps = -p;
                    else loadStep = p;
                    int pc = loadSteps > 0 ? (int)((float)loadStep / loadSteps * 100) : 0;
                    progressBar.Value = Math.Max(0, Math.Min(pc, 100));
                    progressLabel.Text = $"Loading games and DLCs from cached data... {pc}%";
                };
                IProgress<int> loadReporter = loadProgress;
                loadReporter.Report(-4);

                LoadSelections();
                loadReporter.Report(1);

                await LoadSavedInstalledGames();
                loadReporter.Report(2);

                SyncInstallerConfigs();
                loadReporter.Report(3);
            }
            else
            {
                LoadSelections();
                await LoadSavedInstalledGames();
                SyncInstallerConfigs();
            }
            if (!scan && Selection.All.Keys.Any(s => s.InstalledUnlocker != InstalledUnlocker.None))
                RefreshNewDLCsForInstalledGames();

            DeselectInstalledSelections();

            ShowProgress(false);
            bool hasGames = !Selection.All.IsEmpty;
            newGamesTree.IsEnabled = hasGames;
            installedGamesTree.IsEnabled = hasGames;
            allCheckBox.IsEnabled = hasGames;
            noneFoundLabel.IsVisible = !hasGames;
            RefreshButtons();
            scanButton.IsEnabled = true;
            useSmokeApiToggle.IsEnabled = true;
        }
        catch (Exception ex)
        {
            ProgramData.Log.Error("MainWindow StartLoad failed", ex);
            ex.HandleException(this);
            ShowProgress(false);
            scanButton.IsEnabled = true;
            useSmokeApiToggle.IsEnabled = true;
        }
    }

    private void DeselectInstalledSelections()
    {
        bool anyChanged = false;
        foreach (Selection selection in Selection.All.Keys)
        {
            if (selection.InstalledUnlocker == InstalledUnlocker.None || !selection.Enabled)
                continue;
            selection.Enabled = false;
            anyChanged = true;
        }
        RebuildTrees();
        if (anyChanged)
            SyncAllCheckBox();
    }

    protected override void OnOpened(EventArgs e)
    {
        base.OnOpened(e);
        useSmokeApiToggle.Checked = Program.UseSmokeAPI;
        useSmokeApiLabel.Text = Program.UseSmokeAPI ? "Selected Unlocker: SmokeAPI" : "Selected Unlocker: CreamAPI";
        StartLoad();
    }

    protected override void OnClosing(WindowClosingEventArgs e)
    {
        Program.Cleanup();
        base.OnClosing(e);
    }

    private void OnNodeRightClick(GameTree.Row row, Point location)
    {
        Dispatcher.UIThread.Post(async () =>
        {
            ContextMenu menu = await BuildContextMenu(row);
            if (menu is not null)
                menu.Open(newGamesTree);
        });
    }

    private async Task<ContextMenu> BuildContextMenu(GameTree.Row row)
    {
        Selection selection = row.Selection;
        SelectionDLC dlc = row.Dlc;
        Selection dlcParentSelection = dlc?.Selection;
        if (selection is null && dlcParentSelection is null)
            return null;

        string id = selection?.Id ?? dlc.Id;
        ContextMenu menu = new();
        bool isGameNode = selection is not null;

        void AddItem(string text, Action onClick)
        {
            MenuItem item = new() { Header = text };
            item.Click += (_, _) => onClick?.Invoke();
            menu.Items.Add(item);
        }
        void AddSeparator() => menu.Items.Add(new Separator());

        if (isGameNode)
        {
            menu.Items.Add(new MenuItem { Header = selection.Name, IsEnabled = false });
        }
        else
        {
            menu.Items.Add(new MenuItem { Header = dlc.Name, IsEnabled = false });
        }

        string appInfoVDF = Path.Combine(SteamCMD.AppInfoPath, id + ".vdf");
        string appInfoCmdJSON = Path.Combine(SteamCMD.AppInfoPath, id + ".cmd.json");
        string appInfoJSON = Path.Combine(SteamCMD.AppInfoPath, id + ".json");
        string cooldown = Path.Combine(ProgramData.CooldownPath, id + ".txt");
        if (appInfoVDF.FileExists() || appInfoCmdJSON.FileExists() || appInfoJSON.FileExists())
        {
            AddSeparator();
            if (appInfoJSON.FileExists())
            {
                string platformString = selection is null || selection.Platform is Platform.Steam
                    ? "Steam Store "
                    : selection.Platform is Platform.Epic ? "Epic GraphQL " : "";
                AddItem($"Open {platformString}Query", () => Diagnostics.OpenFileInNotepad(appInfoJSON));
            }
            if (appInfoCmdJSON.FileExists())
                AddItem("Open SteamCMD.net Query", () => Diagnostics.OpenFileInNotepad(appInfoCmdJSON));
            if (appInfoVDF.FileExists())
                AddItem("Open SteamCMD Query", () => Diagnostics.OpenFileInNotepad(appInfoVDF));

            AddItem(isGameNode ? "Refresh Game Data" : "Refresh DLC Data", async () =>
            {
                ProgramData.Log.Info($"[Refresh] Refreshing {(isGameNode ? $"game \"{selection.Name}\"" : $"DLC \"{dlc.Name}\"")} data ...");
                appInfoVDF.DeleteFile();
                appInfoCmdJSON.DeleteFile();
                appInfoJSON.DeleteFile();
                cooldown.DeleteFile();
                if (isGameNode)
                {
                    await RefreshSingleGameData(selection);
                    foreach (SelectionDLC d in selection.DLC)
                        await RefreshSingleDlcData(d);
                }
                else
                {
                    await RefreshSingleDlcData(dlc);
                }
                RebuildTrees();
            });
        }

        if (selection is not null)
        {
            if (id == "PL")
            {
                AddSeparator();
                AddItem("Repair", async () =>
                {
                    _ = await ParadoxLauncher.Repair(null, selection);
                    Program.Canceled = false;
                    RebuildTrees();
                });
            }

            AddSeparator();
            AddItem("Open Root Directory", () => Diagnostics.OpenDirectoryInFileExplorer(selection.RootDirectory));
            int executables = 0;
            foreach ((string directory, BinaryType binaryType) in selection.ExecutableDirectories)
                AddItem($"Open Executable Directory #{++executables} ({(binaryType == BinaryType.BIT32 ? "32" : "64")}-bit)",
                    () =>
                    {
                        string d = directory;
                        Diagnostics.OpenDirectoryInFileExplorer(d);
                    });
            HashSet<string> directories = selection.DllDirectories;
            int steam = 0, epic = 0, r1 = 0, r2 = 0;
            if (selection.Platform is Platform.Steam or Platform.Paradox)
                foreach (string directory in directories)
                {
                    directory.GetSmokeApiComponents(out string api32, out string api32_o, out string api64,
                        out string api64_o, out string old_config,
                        out string config, out string old_log, out string log, out string cache);
                    if (api32.FileExists() || api32_o.FileExists() || api64.FileExists() || api64_o.FileExists() ||
                        old_config.FileExists()
                        || config.FileExists() || old_log.FileExists() || log.FileExists() || cache.FileExists())
                        AddItem($"Open Steamworks Directory #{++steam}", () => Diagnostics.OpenDirectoryInFileExplorer(directory));
                }

            if (selection.Platform is Platform.Epic or Platform.Paradox)
                foreach (string directory in directories)
                {
                    directory.GetScreamApiComponents(out string api32, out string api32_o, out string api64,
                        out string api64_o, out string old_config, out string config,
                        out string old_log, out string log);
                    if (api32.FileExists() || api32_o.FileExists() || api64.FileExists() || api64_o.FileExists() ||
                        config.FileExists() || log.FileExists())
                        AddItem($"Open EOS Directory #{++epic}", () => Diagnostics.OpenDirectoryInFileExplorer(directory));
                }

            if (selection.Platform is Platform.Ubisoft)
                foreach (string directory in directories)
                {
                    directory.GetUplayR1Components(out string api32, out string api32_o, out string api64,
                        out string api64_o, out string config,
                        out string log);
                    if (api32.FileExists() || api32_o.FileExists() || api64.FileExists() || api64_o.FileExists() ||
                        config.FileExists() || log.FileExists())
                        AddItem($"Open Uplay R1 Directory #{++r1}", () => Diagnostics.OpenDirectoryInFileExplorer(directory));
                    directory.GetUplayR2Components(out string old_api32, out string old_api64, out api32,
                        out api32_o, out api64, out api64_o, out config,
                        out log);
                    if (old_api32.FileExists() || old_api64.FileExists() || api32.FileExists() ||
                        api32_o.FileExists() || api64.FileExists()
                        || api64_o.FileExists() || config.FileExists() || log.FileExists())
                        AddItem($"Open Uplay R2 Directory #{++r2}", () => Diagnostics.OpenDirectoryInFileExplorer(directory));
                }
        }

        if (id != "PL")
        {
            if (selection?.Platform is Platform.Steam || dlcParentSelection?.Platform is Platform.Steam)
            {
                AddSeparator();
                AddItem("Open SteamDB", () => Diagnostics.OpenUrlInInternetBrowser("https://steamdb.info/app/" + id));
            }

            if (selection is not null)
                switch (selection.Platform)
                {
                    case Platform.Steam:
                        AddItem("Open Steam Store", () => Diagnostics.OpenUrlInInternetBrowser(selection.Product));
                        AddItem("Open Steam Community", () => Diagnostics.OpenUrlInInternetBrowser("https://steamcommunity.com/app/" + id));
                        break;
                    case Platform.Epic:
                        AddSeparator();
                        AddItem("Open ScreamDB", () => Diagnostics.OpenUrlInInternetBrowser("https://scream-db.web.app/offers/" + id));
                        AddItem("Open Epic Games Store", () => Diagnostics.OpenUrlInInternetBrowser(selection.Product));
                        break;
                    case Platform.Ubisoft:
                        AddSeparator();
                        AddItem("Open Ubisoft Store", () => Diagnostics.OpenUrlInInternetBrowser(
                            "https://store.ubi.com/us/" +
                            selection.Name.Replace(" ", "-").ToLowerInvariant()));
                        break;
                }
        }

        if (selection?.Website is not null)
            AddItem("Open Official Website", () => Diagnostics.OpenUrlInInternetBrowser(selection.Website));

        return menu;
    }

    private async Task LoadSavedInstalledGames()
    {
        List<InstalledGameRecord> saved = ProgramData.ReadInstalledGames();
        if (saved.Count == 0)
            return;

        List<InstalledGameRecord> toRemove = [];
        foreach (InstalledGameRecord record in saved)
        {
            Selection existing = Selection.FromId(record.Platform, record.Id);
            if (existing is not null)
            {
                if (existing.InstalledUnlocker == InstalledUnlocker.None)
                    existing.InstalledUnlocker = record.Unlocker;
                if (record.UseProxy)
                {
                    existing.UseProxy = true;
                    existing.Proxy = record.ProxyDllName;
                }
                if (record.UseExtraProtection)
                    existing.UseExtraProtection = true;
                continue;
            }

            if (!record.RootDirectory.DirectoryExists())
            {
                toRemove.Add(record);
                continue;
            }

            HashSet<string> dllDirectories =
                await record.RootDirectory.GetDllDirectoriesFromGameDirectory(record.Platform);
            if (dllDirectories is null || dllDirectories.Count == 0)
            {
                toRemove.Add(record);
                continue;
            }

            List<(string directory, BinaryType binaryType)> executableDirectories =
                await record.RootDirectory.GetExecutableDirectories(true);

            Selection selection = Selection.FromId(record.Platform, record.Id) ?? Selection.GetOrCreate(record.Platform, record.Id, record.Name,
                record.RootDirectory, dllDirectories, executableDirectories);
            selection.InstalledUnlocker = selection.DetectInstalledUnlocker();
            if (selection.InstalledUnlocker == InstalledUnlocker.None)
                selection.InstalledUnlocker = record.Unlocker;
            if (selection.InstalledUnlocker != InstalledUnlocker.None)
            {
                string detectedProxy = selection.DetectInstalledProxy();
                if (detectedProxy is not null)
                {
                    selection.UseProxy = true;
                    selection.Proxy = detectedProxy;
                }
                else
                {
                    selection.UseProxy = record.UseProxy;
                    selection.Proxy = record.ProxyDllName;
                }
            }
            selection.UseExtraProtection = record.UseExtraProtection;

            if (record.Dlc != null && record.Dlc.Count > 0)
            {
                foreach (InstalledDlcRecord dlcRecord in record.Dlc)
                {
                    if (!Enum.TryParse(dlcRecord.DlcType, out DLCType dlcType))
                        continue;
                    SelectionDLC dlc = SelectionDLC.GetOrCreate(dlcType, record.Id, dlcRecord.Id, dlcRecord.Name);
                    dlc.Selection = selection;
                    dlc.Enabled = dlcRecord.Enabled;
                }
            }
            await Dispatcher.UIThread.InvokeAsync(() => RebuildTrees());
        }

        if (toRemove.Count > 0)
        {
            List<InstalledGameRecord> updated = saved.Except(toRemove).ToList();
            ProgramData.WriteInstalledGames(updated);
        }
    }

    private static void FireConfigDlcApiQuery(MainWindow form, Selection selection, string dlcId)
    {
        _ = Task.Run(async () =>
        {
            try
            {
                string apiName = await ResolveSteamDlcName(dlcId, selection.Name, selection.Id);
                if (apiName == "Unknown")
                    apiName = null;
                if (!string.IsNullOrEmpty(apiName))
                {
                    await Dispatcher.UIThread.InvokeAsync(() =>
                    {
                        if (Program.Canceled)
                            return;
                        SelectionDLC dlc = SelectionDLC.GetOrCreate(DLCType.SteamHidden, selection.Id, dlcId, apiName);
                        dlc.Selection = selection;
                        dlc.Enabled = true;
                    });
                }
            }
            catch { }
        });
    }

    private void RefreshNewDLCsForInstalledGames()
    {
        _ = Task.Run(async () =>
        {
            List<Task> refreshTasks = [];
            foreach (Selection selection in Selection.All.Keys)
            {
                if (Program.Canceled)
                    return;
                if (selection.InstalledUnlocker == InstalledUnlocker.None)
                    continue;

                HashSet<string> savedDlcIds = selection.DLC.Select(d => d.Id).ToHashSet();
                Task task = Task.Run(async () =>
                {
                    System.Diagnostics.Stopwatch timer = System.Diagnostics.Stopwatch.StartNew();
                    try
                    {
                        ProgramData.Log.Info($"{DlcRefreshLogPrefix}Checking for new DLCs on {selection.Platform} game \"{selection.Name}\" ({selection.Id}) ...", LogDestination.Scan);
                        foreach (SelectionDLC dlc in selection.DLC)
                            dlc.IsNew = false;
                        HashSet<string> currentDlcIds = [];
                        List<(string id, string name)> newDlcList = [];
                        List<string> discoveredMessages = [];

                        if (selection.Platform == Platform.Steam)
                        {
                            StoreAppData storeAppData = await SteamStore.QueryStoreAPI(selection.Id);
                            if (storeAppData is not null)
                                foreach (string dlcId in await SteamStore.ParseDlcAppIds(storeAppData))
                                    _ = currentDlcIds.Add(dlcId);

                            CmdAppData cmdAppData = await WithTimeout(SteamCMD.GetAppInfo(selection.Id), SteamCmdTimeoutMs);
                            if (cmdAppData is not null)
                                foreach (string dlcId in await SteamCMD.ParseDlcAppIds(cmdAppData))
                                    _ = currentDlcIds.Add(dlcId);

                            foreach (string dlcId in currentDlcIds)
                            {
                                if (savedDlcIds.Contains(dlcId))
                                    continue;
                                string dlcName = await ResolveSteamDlcName(dlcId, selection.Name, selection.Id);
                                newDlcList.Add((dlcId, dlcName));
                                discoveredMessages.Add($"{DlcRefreshLogPrefix}New DLC discovered for \"{selection.Name}\" ({selection.Id}): \"{dlcName}\" ({dlcId})");
                            }
                        }
                        else if (selection.Platform == Platform.Epic)
                        {
                            List<(string id, string name, string product, string icon, string developer)> catalog =
                                await EpicStore.QueryCatalog(selection.Id);
                            foreach (var (id, name, _, _, _) in catalog)
                            {
                                _ = currentDlcIds.Add(id);
                                if (!savedDlcIds.Contains(id))
                                {
                                    newDlcList.Add((id, name ?? "Unknown"));
                                    discoveredMessages.Add($"{DlcRefreshLogPrefix}New DLC discovered for \"{selection.Name}\" ({selection.Id}): \"{name ?? "Unknown"}\" ({id})");
                                }
                            }
                        }

                        if (newDlcList.Count > 0)
                        {
                            await Dispatcher.UIThread.InvokeAsync(() =>
                            {
                                if (Program.Canceled)
                                    return;
                                foreach (string msg in discoveredMessages)
                                    ProgramData.Log.Info(msg, LogDestination.Scan);
                                bool defaultIsUnlocked = selection.ConfigDefaultAppStatus is not null
                                    ? selection.ConfigDefaultAppStatus == "unlocked"
                                    : Program.DefaultAppStatus == DefaultAppStatus.Unlocked;
                                bool newDlcsEnabled = selection.InstalledUnlocker == InstalledUnlocker.SmokeAPI && defaultIsUnlocked;
                                foreach ((string id, string name) in newDlcList)
                                {
                                    DLCType dlcType = selection.Platform switch
                                    {
                                        Platform.Steam => DLCType.Steam,
                                        Platform.Epic => DLCType.Epic,
                                        _ => DLCType.None
                                    };
                                    SelectionDLC dlc = SelectionDLC.GetOrCreate(dlcType, selection.Id, id, name);
                                    dlc.Selection = selection;
                                    dlc.Enabled = newDlcsEnabled;
                                    dlc.IsNew = true;
                                }
                                RebuildTrees();
                            });
                        }
                    }
                    catch (Exception e)
                    {
                        ProgramData.Log.Info($"{DlcRefreshLogPrefix}Failed to refresh DLCs for \"{selection.Name}\" ({selection.Id}) after {timer.Elapsed.TotalSeconds:F3}s: {e.Message}", LogDestination.Scan);
                    }
                });
                refreshTasks.Add(task);
            }
            await Task.WhenAll(refreshTasks);
            PersistInstalledGames();
        });
    }

    private static void PersistInstalledGames()
    {
        List<InstalledGameRecord> installedRecords = ProgramData.ReadInstalledGames();
        foreach (Selection selection in Selection.All.Keys)
        {
            if (selection.InstalledUnlocker != InstalledUnlocker.None)
            {
                InstalledGameRecord existing = installedRecords.FirstOrDefault(r =>
                    r.Platform == selection.Platform && r.Id == selection.Id);
                ProgramData.UpsertInstalledGame(selection.ToInstalledGameRecord(existing));
            }
        }
    }

    private static async Task RefreshSingleGameData(Selection selection)
    {
        if (selection.Platform == Platform.Steam)
        {
            StoreAppData storeAppData = await SteamStore.QueryStoreAPI(selection.Id);
            CmdAppData cmdAppData = await SteamCMD.GetAppInfo(selection.Id);
            HashSet<string> currentDlcIds = [];
            if (storeAppData is not null)
                foreach (string dlcId in await SteamStore.ParseDlcAppIds(storeAppData))
                    _ = currentDlcIds.Add(dlcId);
            if (cmdAppData is not null)
                foreach (string dlcId in await SteamCMD.ParseDlcAppIds(cmdAppData))
                    _ = currentDlcIds.Add(dlcId);
            HashSet<string> existingIds = selection.DLC.Select(d => d.Id).ToHashSet();
            foreach (string dlcId in currentDlcIds)
            {
                if (existingIds.Contains(dlcId))
                    continue;
                string jsonCache = Path.Combine(ProgramData.AppInfoPath, dlcId + ".json");
                string cmdJsonCache = Path.Combine(ProgramData.AppInfoPath, dlcId + ".cmd.json");
                jsonCache.DeleteFile();
                cmdJsonCache.DeleteFile();
                string dlcName = await ResolveSteamDlcName(dlcId, selection.Name, selection.Id);
                ProgramData.Log.Info($"[Refresh] Discovered new DLC \"{dlcName}\" ({dlcId}) for \"{selection.Name}\"");
                SelectionDLC dlc = SelectionDLC.GetOrCreate(DLCType.Steam, selection.Id, dlcId, dlcName);
                dlc.Selection = selection;
            }
        }
        else if (selection.Platform == Platform.Epic)
        {
            List<(string id, string name, string product, string icon, string developer)> catalog =
                await EpicStore.QueryCatalog(selection.Id);
            HashSet<string> existingIds = selection.DLC.Select(d => d.Id).ToHashSet();
            foreach ((string id, string name, string product, string icon, string developer) in catalog)
            {
                if (existingIds.Contains(id))
                    continue;
                SelectionDLC dlc = SelectionDLC.GetOrCreate(DLCType.Epic, selection.Id, id, name);
                dlc.Product = product;
                dlc.Icon = icon;
                dlc.Publisher = developer;
                dlc.Selection = selection;
            }
        }
    }

    private static async Task RefreshSingleDlcData(SelectionDLC dlc)
    {
        if (dlc.Type is DLCType.Steam or DLCType.SteamHidden)
        {
            string jsonCache = Path.Combine(ProgramData.AppInfoPath, dlc.Id + ".json");
            string cmdJsonCache = Path.Combine(ProgramData.AppInfoPath, dlc.Id + ".cmd.json");
            jsonCache.DeleteFile();
            cmdJsonCache.DeleteFile();
            string name = await ResolveSteamDlcName(dlc.Id, dlc.Selection?.Name, dlc.Selection?.Id);
            string gameName = dlc.Selection?.Name ?? "Unknown";
            if (name != "Unknown")
            {
                dlc.Name = name;
                ProgramData.Log.Info($"[Refresh] Resolved DLC \"{name}\" ({dlc.Id}) for \"{gameName}\"");
            }
        }
    }

    private void OnAccept(bool uninstall = false)
    {
        if (Selection.All.IsEmpty || !uninstall && ParadoxLauncher.DlcDialog(this))
            return;
        Hide();
        InstallWindow form = new(uninstall);
        form.Position = Position;
        form.Closed += (_, _) =>
        {
            if (form.Reselecting)
            {
                Show();
                StartLoad();
            }
            else
                Close();
        };
        form.Show();
    }

    private void OnInstall(object sender, RoutedEventArgs e) => OnAccept();
    private void OnUninstall(object sender, RoutedEventArgs e) => OnAccept(true);
    private void OnScan(object sender, RoutedEventArgs e) => StartLoad(forceProvideChoices: true);

    private void OnAllCheckBoxChanged(object sender, RoutedEventArgs e)
    {
        bool shouldEnable = Selection.All.Keys.Any(s => !s.Enabled);
        foreach (Selection selection in Selection.All.Keys.Where(s => s.Enabled != shouldEnable))
            selection.Enabled = shouldEnable;
        RebuildTrees();
    }

    private void LoadSelections()
    {
        List<(Platform platform, string id, string proxy, bool enabled)> proxyChoices =
            ProgramData.ReadProxyChoices().ToList();
        foreach (Selection selection in Selection.All.Keys)
            if (proxyChoices.Any(c => c.platform == selection.Platform && c.id == selection.Id))
            {
                (Platform platform, string id, string proxy, bool enabled)
                    choice = proxyChoices.First(c => c.platform == selection.Platform && c.id == selection.Id);
                (Platform platform, string id, string proxy, bool enabled) = choice;
                string currentProxy = proxy;
                if (proxy is not null && proxy.Contains('.'))
                    proxy.GetProxyInfoFromIdentifier(out currentProxy, out _);
                if (proxy != currentProxy && proxyChoices.Remove(choice))
                    proxyChoices.Add((platform, id, currentProxy, enabled));
                if (currentProxy is null or Selection.DefaultProxy && !enabled)
                    _ = proxyChoices.RemoveAll(c => c.platform == platform && c.id == id);
                else
                {
                    selection.UseProxy = enabled;
                    selection.Proxy = currentProxy == Selection.DefaultProxy ? currentProxy : proxy;
                }
            }
            else if (!selection.SteamApiDllMissing)
            {
                selection.UseProxy = false;
                selection.Proxy = null;
            }

        ProgramData.WriteProxyChoices(proxyChoices);

        List<(Platform platform, string id)> extraProtectionChoices =
            ProgramData.ReadExtraProtectionChoices().ToList();
        foreach (Selection selection in Selection.All.Keys)
            selection.UseExtraProtection = extraProtectionChoices.Any(c =>
                c.platform == selection.Platform && c.id == selection.Id);

        ProgramData.WriteExtraProtectionChoices(extraProtectionChoices);

        PersistInstalledGames();
    }

    private void SyncInstallerConfigs()
    {
        foreach (Selection selection in Selection.All.Keys)
        {
            selection.InstalledUnlocker = selection.DetectInstalledUnlocker();
            if (selection.InstalledUnlocker != InstalledUnlocker.None)
            {
                string detectedProxy = selection.DetectInstalledProxy();
                if (detectedProxy is not null)
                {
                    selection.UseProxy = true;
                    selection.Proxy = detectedProxy;
                }
                if (selection.InstalledUnlocker == InstalledUnlocker.SmokeAPI)
                {
                    foreach (string directory in selection.DllDirectories)
                    {
                        HashSet<string> allDlcIds = selection.DLC.Select(d => d.Id).ToHashSet();
                        var (enabledIds, disabledIds, configDefaultAppStatus) = SmokeAPI.ReadConfigDlcIds(directory, allDlcIds);
                        if (enabledIds is not null)
                        {
                            selection.ConfigDefaultAppStatus = configDefaultAppStatus;
                            bool defaultIsUnlocked = configDefaultAppStatus == "unlocked";
                            foreach (SelectionDLC dlc in selection.DLC)
                            {
                                if (enabledIds.Contains(dlc.Id))
                                    dlc.Enabled = true;
                                else if (disabledIds.Contains(dlc.Id))
                                    dlc.Enabled = false;
                                else
                                    dlc.Enabled = defaultIsUnlocked;
                            }
                            break;
                        }
                    }
                }
                else if (selection.InstalledUnlocker == InstalledUnlocker.CreamAPI)
                {
                    foreach (string directory in selection.DllDirectories)
                    {
                        List<(string id, string name)> configDlcs = CreamAPI.ReadConfigDlcs(directory);
                        if (configDlcs is not null)
                        {
                            HashSet<string> configDlcIds = configDlcs.Select(e => e.id).ToHashSet();
                            foreach (SelectionDLC dlc in selection.DLC)
                                dlc.Enabled = configDlcIds.Contains(dlc.Id);
                            foreach ((string id, string name) in configDlcs)
                            {
                                if (!selection.DLC.Any(d => d.Id == id) && selection.Platform is Platform.Steam)
                                    FireConfigDlcApiQuery(this, selection, id);
                            }
                            break;
                        }
                    }
                }
            }
        }

        List<InstalledGameRecord> installedRecords = ProgramData.ReadInstalledGames();
        foreach (InstalledGameRecord record in installedRecords)
        {
            Selection selection = Selection.FromId(record.Platform, record.Id);
            if (selection is null)
                continue;
            if (selection.InstalledUnlocker == InstalledUnlocker.None && record.Unlocker != InstalledUnlocker.None)
                selection.InstalledUnlocker = record.Unlocker;
        }
    }

    private void OnUseSmokeApiToggleChanged(object sender, EventArgs e)
    {
        Program.UseSmokeAPI = useSmokeApiToggle.Checked;
        useSmokeApiLabel.Text = useSmokeApiToggle.Checked ? "Selected Unlocker: SmokeAPI" : "Selected Unlocker: CreamAPI";
        ProgramData.SaveSettings(Program.AppSettings);
        RebuildTrees();
    }

    private void OnUseSmokeAPIHelpButtonClicked(object sender, RoutedEventArgs e)
    {
        _ = Dialogs.ShowInfo(this,
            "Changing this toggle will change which DLC unlocker is actively deployed for Steam games.\n\n" +
            "CreamAPI\n- Uses a cream_api.ini config file that lists each DLC to unlock by its app ID.\n" +
            "- Has an Extra Protection setting that can be used if the game has SteamAPI DLL verification\n\n" +
            "SmokeAPI\n- Designed to work without a config file and automatically unlocks all DLCs for a game.\n" +
            "- Has an optional SmokeAPI.config.json to override which DLCs are locked or unlocked.\n" +
            "- Can spoof Steam inventory items\n\n" +
            "If some games don't launch with SmokeAPI enabled, try toggling this setting to CreamAPI then Generate and Install again.",
            caption: "Use SmokeAPI");
    }

    private async void OnSettingsButtonClick(object sender, RoutedEventArgs e)
    {
        await SettingsWindow.ShowAsync(this);
        if (ProgramData.CacheCleared)
        {
            ProgramData.CacheCleared = false;
            Selection.All.Clear();
            programsToScan = null;
            newGamesTree.Rebuild([]);
            installedGamesTree.Rebuild([]);
            StartLoad(forceProvideChoices: true);
        }
    }

    internal void ApplyTheme()
    {
        // Avalonia Fluent handles system chrome; window background follows theme variant.
        RequestedThemeVariant = Program.DarkModeEnabled ? Avalonia.Styling.ThemeVariant.Dark : Avalonia.Styling.ThemeVariant.Light;
    }
}
