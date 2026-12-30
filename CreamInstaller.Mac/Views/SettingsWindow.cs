using System;
using System.IO;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using CreamInstaller.Platforms.Steam;
using CreamInstaller.Utility;

namespace CreamInstaller.Views;

/// <summary>Avalonia port of SettingsForm.</summary>
internal sealed class SettingsWindow : Window
{
    private bool wasDarkModeEnabled;
    private bool wasSortByName;
    private GamesLayout wasGamesLayout;

    private CheckBox darkModeCheckBox;
    private CheckBox blockedGamesCheckBox;
    private CheckBox sortByNameCheckBox;
    private CheckBox preReleaseCheckBox;
    private ComboBox defaultAppStatusComboBox;
    private ComboBox gamesLayoutComboBox;
    private Button reconfigureSteamCMDButton;

    private SettingsWindow()
    {
        Title = "Settings";
        Width = 460;
        Height = 520;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        BuildLayout();
    }

    private void BuildLayout()
    {
        StackPanel root = new() { Margin = new Avalonia.Thickness(14), Spacing = 8 };

        root.Children.Add(new TextBlock { Text = "Appearance", FontWeight = FontWeight.Bold });
        darkModeCheckBox = new CheckBox { Content = "Enable dark theme" };
        root.Children.Add(darkModeCheckBox);

        root.Children.Add(new TextBlock { Text = "Game Management", FontWeight = FontWeight.Bold, Margin = new Avalonia.Thickness(0, 8, 0, 0) });
        blockedGamesCheckBox = new CheckBox { Content = "Block protected games (PAYDAY 2, EasyAntiCheat/BattlEye)" };
        sortByNameCheckBox = new CheckBox { Content = "Sort games by name" };
        preReleaseCheckBox = new CheckBox { Content = "Check for pre-release updates" };
        root.Children.Add(blockedGamesCheckBox);
        root.Children.Add(sortByNameCheckBox);
        root.Children.Add(preReleaseCheckBox);

        root.Children.Add(new TextBlock { Text = "Default app status (SmokeAPI)", FontWeight = FontWeight.Bold, Margin = new Avalonia.Thickness(0, 8, 0, 0) });
        defaultAppStatusComboBox = new ComboBox { Width = 220 };
        defaultAppStatusComboBox.Items.Add("Unlocked");
        defaultAppStatusComboBox.Items.Add("Locked");
        defaultAppStatusComboBox.Items.Add("Original");
        root.Children.Add(defaultAppStatusComboBox);

        root.Children.Add(new TextBlock { Text = "Games layout", FontWeight = FontWeight.Bold, Margin = new Avalonia.Thickness(0, 8, 0, 0) });
        gamesLayoutComboBox = new ComboBox { Width = 220 };
        gamesLayoutComboBox.Items.Add("Stacked");
        gamesLayoutComboBox.Items.Add("Tabs");
        root.Children.Add(gamesLayoutComboBox);

        root.Children.Add(new TextBlock { Text = "Maintenance", FontWeight = FontWeight.Bold, Margin = new Avalonia.Thickness(0, 8, 0, 0) });
        StackPanel maintenance = new() { Orientation = Orientation.Horizontal, Spacing = 8 };
        Button clearCacheButton = new() { Content = "Clear Cached Data", MinWidth = 150 };
        clearCacheButton.Click += OnClearCacheClick;
        reconfigureSteamCMDButton = new Button { Content = "Reconfigure SteamCMD", MinWidth = 170 };
        reconfigureSteamCMDButton.Click += OnReconfigureSteamCMDClick;
        Button openLogDirButton = new() { Content = "Open Log Directory", MinWidth = 150 };
        openLogDirButton.Click += (_, _) => Diagnostics.OpenDirectoryInFileExplorer(ProgramData.LogsPath);
        Button checkUpdatesButton = new() { Content = "Check for Updates", MinWidth = 150 };
        checkUpdatesButton.Click += async (_, _) => await UpdateWindow.ShowUpdateCheckAsync(this);
        maintenance.Children.Add(clearCacheButton);
        maintenance.Children.Add(reconfigureSteamCMDButton);
        maintenance.Children.Add(openLogDirButton);
        maintenance.Children.Add(checkUpdatesButton);
        root.Children.Add(maintenance);

        StackPanel buttons = new() { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Spacing = 8, Margin = new Avalonia.Thickness(0, 12, 0, 0) };
        Button saveButton = new() { Content = "Save", MinWidth = 100 };
        saveButton.Click += OnSaveClick;
        Button cancelButton = new() { Content = "Cancel", MinWidth = 100 };
        cancelButton.Click += OnCancelClick;
        buttons.Children.Add(cancelButton);
        buttons.Children.Add(saveButton);
        root.Children.Add(buttons);

        Content = root;
    }

    internal static async Task ShowAsync(Window owner)
    {
        SettingsWindow form = new() { OwnerWindow = owner };
        form.LoadSettings();
        if (owner is not null)
            await form.ShowDialog(owner);
        else
            form.Show();
    }

    private Window OwnerWindow;

    private void LoadSettings()
    {
        darkModeCheckBox.IsChecked = Program.DarkModeEnabled;
        blockedGamesCheckBox.IsChecked = Program.BlockProtectedGames;
        sortByNameCheckBox.IsChecked = Program.SortByName;
        preReleaseCheckBox.IsChecked = Program.CheckPreReleases;
        defaultAppStatusComboBox.SelectedIndex = (int)Program.DefaultAppStatus;
        gamesLayoutComboBox.SelectedIndex = (int)Program.GamesLayout;
        wasDarkModeEnabled = Program.DarkModeEnabled;
        wasSortByName = Program.SortByName;
        wasGamesLayout = Program.GamesLayout;
    }

    private void OnSaveClick(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Program.DarkModeEnabled = darkModeCheckBox.IsChecked == true;
        Program.BlockProtectedGames = blockedGamesCheckBox.IsChecked == true;
        Program.SortByName = sortByNameCheckBox.IsChecked == true;
        Program.CheckPreReleases = preReleaseCheckBox.IsChecked == true;
        Program.DefaultAppStatus = (DefaultAppStatus)Math.Max(0, defaultAppStatusComboBox.SelectedIndex);
        Program.GamesLayout = (GamesLayout)Math.Max(0, gamesLayoutComboBox.SelectedIndex);

        ProgramData.SaveSettings(Program.AppSettings);

        if (wasDarkModeEnabled != Program.DarkModeEnabled)
        {
            Application.Current.RequestedThemeVariant = Program.DarkModeEnabled
                ? Avalonia.Styling.ThemeVariant.Dark : Avalonia.Styling.ThemeVariant.Light;
            MainWindow.Current?.ApplyTheme();
            if (DebugWindow.IsOpen)
                DebugWindow.Current.ApplyTheme();
        }

        if (wasSortByName != Program.SortByName)
            MainWindow.Current?.UpdateSortOrder(Program.SortByName);

        if (wasGamesLayout != Program.GamesLayout)
            MainWindow.Current?.ApplyGamesLayout(Program.GamesLayout);

        Close(true);
    }

    private void OnCancelClick(object sender, Avalonia.Interactivity.RoutedEventArgs e) => Close(false);

    private void OnClearCacheClick(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (!Dialogs.ShowWarning(this,
                "This will delete all cached game data, installed game records, and proxy configurations.\n\nYour settings will be preserved. A fresh scan will be required on the next launch.",
                accept: "Clear Cache", cancel: "Cancel", caption: "Clear Cached Data"))
            return;

        string cachePath = Path.Combine(ProgramData.DirectoryPath, "Cache");
        if (Directory.Exists(cachePath))
        {
            foreach (string file in Directory.GetFiles(cachePath))
            {
                if (Path.GetFileName(file).Equals("settings.json", StringComparison.OrdinalIgnoreCase))
                    continue;
                try { File.Delete(file); } catch { /* skip locked files */ }
            }
            foreach (string dir in Directory.GetDirectories(cachePath))
            {
                try { Directory.Delete(dir, true); } catch { /* skip locked dirs */ }
            }
        }

        ProgramData.CacheCleared = true;
        ProgramData.SaveSettings(Program.AppSettings);
        Close(true);
    }

    private async void OnReconfigureSteamCMDClick(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (!Dialogs.ShowWarning(this,
                "This will delete and re-download the SteamCMD installation.\n\nCached app data will be preserved.",
                accept: "Reconfigure", cancel: "Cancel", caption: "Reconfigure SteamCMD"))
            return;

        reconfigureSteamCMDButton.IsEnabled = false;
        reconfigureSteamCMDButton.Content = "Reconfiguring...";

        string steamCmdPath = Path.Combine(ProgramData.DirectoryPath, "SteamCMD");
        await Task.Run(() =>
        {
            try { Directory.Delete(steamCmdPath, true); } catch { /* directory may not exist */ }
        });

        Progress<int> progress = new();
        await SteamCMD.Setup(progress);

        Color originalColor = Colors.Black;
        reconfigureSteamCMDButton.Content = "Complete";
        reconfigureSteamCMDButton.Foreground = new SolidColorBrush(Color.Parse("#008000"));
        await Task.Delay(2000);
        reconfigureSteamCMDButton.Content = "Reconfigure SteamCMD";
        reconfigureSteamCMDButton.Foreground = new SolidColorBrush(originalColor);
        reconfigureSteamCMDButton.IsEnabled = true;
    }
}
