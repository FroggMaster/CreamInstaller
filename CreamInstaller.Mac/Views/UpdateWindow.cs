using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using CreamInstaller.Utility;
using Newtonsoft.Json;

namespace CreamInstaller.Views;

/// <summary>
/// Avalonia port of UpdateForm. On macOS the downloadable asset differs:
/// stable releases ship CreamInstaller.zip containing CreamInstaller.app;
/// pre-releases ship a single CreamInstaller-CI... binary. The updater waits
/// for this process to exit, replaces the app/binary, and relaunches it.
/// </summary>
internal sealed class UpdateWindow : Window
{
    private static readonly string PackagePath = Path.Combine(ProgramData.DirectoryPath, Program.RepositoryPackage);
    private static readonly string ExecutablePath = Path.Combine(ProgramData.DirectoryPath, Program.RepositoryExecutable);
    private static readonly string UpdaterPath = Path.Combine(ProgramData.DirectoryPath, "updater.sh");

    private readonly bool dialogMode;
    private CancellationTokenSource cancellation;
    private ProgramRelease latestRelease;
    private ProgressBar progressBar;
    private TextBlock progressLabel;
    private Button ignoreButton;
    private Button updateButton;
    private TreeView changelogTreeView;

    internal bool CheckCompleted { get; private set; }
    internal bool CheckFailed { get; private set; }
    internal bool FoundUpdate { get; private set; }

    internal UpdateWindow(bool dialogMode = false)
    {
        this.dialogMode = dialogMode;
        Title = Program.ApplicationNameShort;
        Width = 640;
        Height = 420;
        MinWidth = 480;
        MinHeight = 300;
        BuildLayout();
        Opened += (_, _) => OnLoad();
    }

    private void BuildLayout()
    {
        Grid root = new() { Margin = new Avalonia.Thickness(12) };
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

        StackPanel top = new() { Spacing = 6 };
        progressLabel = new TextBlock { Text = "Checking for updates . . ." };
        progressBar = new ProgressBar { Minimum = 0, Maximum = 100, Value = 0, Height = 14, IsVisible = false };
        top.Children.Add(progressLabel);
        top.Children.Add(progressBar);
        Grid.SetRow(top, 0);
        root.Children.Add(top);

        changelogTreeView = new TreeView();
        Grid.SetRow(changelogTreeView, 1);
        root.Children.Add(changelogTreeView);

        StackPanel buttons = new() { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Spacing = 8, Margin = new Avalonia.Thickness(0, 8, 0, 0) };
        ignoreButton = new Button { Content = "Ignore", MinWidth = 100 };
        ignoreButton.Click += (_, _) => ReturnToProgram();
        updateButton = new Button { Content = "Update", MinWidth = 100, IsEnabled = false };
        buttons.Children.Add(ignoreButton);
        buttons.Children.Add(updateButton);
        Grid.SetRow(buttons, 2);
        root.Children.Add(buttons);

        Content = root;
    }

    internal static async Task ShowUpdateCheckAsync(Window owner)
    {
        UpdateWindow form = new(true) { OwnerWindow = owner };
        await form.ShowDialog(owner);
        if (!form.CheckCompleted || form.FoundUpdate)
            return;
        if (form.CheckFailed)
            _ = Dialogs.ShowError(owner,
                "An error occurred while checking for updates.\n\nPlease verify your internet connection and try again.",
                caption: "Update Check Failed");
        else
            _ = Dialogs.ShowInfo(owner,
                $"You are already running the latest version of {Program.Name}.",
                caption: "No Updates Available");
    }

    private Window OwnerWindow;

    private void StartProgram()
    {
        MainWindow form = MainWindow.Current;
        form.ApplyTheme();
        form.Show();
        Hide();
        if (Program.DarkModeEnabled)
            form.RequestedThemeVariant = Avalonia.Styling.ThemeVariant.Dark;
    }

    private async void OnLoad()
    {
        try
        {
            progressBar.IsVisible = false;
            ignoreButton.IsVisible = true;
            updateButton.Content = "Update";
            updateButton.IsEnabled = false;
            progressLabel.Text = "Checking for updates . . .";
            changelogTreeView.IsVisible = false;
            UpdaterPath.DeleteFile();

#if !DEBUG
            Version currentVersion = new(Program.VersionBase);
#endif
            List<ProgramRelease> releases = null;
            Task<(string, bool)> fetch = HttpClientManager.EnsureGet(
                $"https://api.github.com/repos/{Program.RepositoryOwner}/{Program.RepositoryName}/releases");
            Task winner = await Task.WhenAny(fetch, Task.Delay(TimeSpan.FromSeconds(8)));
            (string response, _) = winner == fetch ? await fetch : (null, false);
            CheckFailed = response is null;
            if (response is not null)
                releases = JsonConvert.DeserializeObject<List<ProgramRelease>>(response)
                    ?.Where(release => !release.Draft && release.Asset is not null
                                       && (Program.CheckPreReleases || !release.Prerelease)).ToList();
            latestRelease = FindUpdate(releases);
            CheckCompleted = true;
            if (latestRelease is null)
                ReturnToProgram();
            else
            {
                FoundUpdate = true;
                progressLabel.Text = latestRelease.Prerelease
                    ? $"A pre-release update is available: {latestRelease.CommitHash}"
                    : $"An update is available: v{latestRelease.Version}";
                ignoreButton.IsEnabled = true;
                updateButton.IsEnabled = true;
                updateButton.Click += OnUpdate;
                changelogTreeView.IsVisible = true;
                changelogTreeView.Items.Clear();
                foreach (ProgramRelease release in releases)
                {
                    if (release.Prerelease && !ReferenceEquals(release, latestRelease))
                        continue;
#if !DEBUG
                    if (release.Version is { } releaseVersion && releaseVersion <= currentVersion)
                        continue;
#endif
                    TreeViewItem rootItem = new() { Header = release.Name };
                    foreach (string change in release.Changes)
                        rootItem.Items.Add(new TreeViewItem { Header = change });
                    changelogTreeView.Items.Add(rootItem);
                }
            }
        }
        catch (Exception ex)
        {
            ProgramData.Log.Error("UpdateWindow OnLoad failed", ex);
            CheckFailed = true;
            CheckCompleted = true;
#if DEBUG
            ex.HandleFatalException();
#else
            ReturnToProgram();
#endif
        }
    }

    private void ReturnToProgram()
    {
        if (dialogMode)
            Close();
        else
            StartProgram();
    }

    private static ProgramRelease FindUpdate(List<ProgramRelease> releases)
    {
        if (releases is null || releases.Count == 0)
            return null;
#if DEBUG
        return releases[0];
#else
        ProgramRelease latestStable = releases.FirstOrDefault(release => !release.Prerelease);
        if (latestStable?.Version is { } stableVersion && stableVersion > new Version(Program.VersionBase))
            return latestStable;
        if (Program.CheckPreReleases)
        {
            ProgramRelease prerelease = releases.FirstOrDefault(release => release.Prerelease);
            if (prerelease?.CommitHash is { } commitHash
                && (Program.ShortCommitHash is null
                    || !commitHash.Equals(Program.ShortCommitHash, StringComparison.OrdinalIgnoreCase)))
                return prerelease;
        }
        return null;
#endif
    }

    private async void OnUpdate(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        try
        {
            progressBar.Value = 0;
            progressBar.IsVisible = true;
            ignoreButton.IsVisible = false;
            updateButton.Content = "Cancel";
            updateButton.Click -= OnUpdate;
            updateButton.Click += OnUpdateCancel;
            progressLabel.Text = "Updating . . . ";
            cancellation = new();
            bool success = true;
            bool prerelease = latestRelease.Prerelease;
            bool isZip = prerelease ? false : latestRelease.Asset.Name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase);
            string downloadPath = prerelease ? ExecutablePath : PackagePath;
            downloadPath.DeleteFile(true);
            await using FileStream update = downloadPath.CreateFile(true);
            bool retry = true;
            try
            {
                if (cancellation is null || Program.Canceled)
                    throw new TaskCanceledException();
                using HttpResponseMessage response = await HttpClientManager.HttpClient.GetAsync(
                    latestRelease.Asset.BrowserDownloadUrl,
                    HttpCompletionOption.ResponseHeadersRead, cancellation.Token);
                _ = response.EnsureSuccessStatusCode();
                if (cancellation is null || Program.Canceled)
                    throw new TaskCanceledException();
                await using Stream download = await response.Content.ReadAsStreamAsync(cancellation.Token);
                double bytes = Math.Max(1, latestRelease.Asset.Size);
                byte[] buffer = new byte[16384];
                long bytesRead = 0;
                int newBytes;
                while (cancellation is not null && !Program.Canceled
                                                && (newBytes = await download.ReadAsync(buffer.AsMemory(0, buffer.Length),
                                                    cancellation.Token)) != 0)
                {
                    if (cancellation is null || Program.Canceled)
                        throw new TaskCanceledException();
                    await update.WriteAsync(buffer.AsMemory(0, newBytes), cancellation.Token);
                    bytesRead += newBytes;
                    int report = (int)(bytesRead / bytes * 100);
                    if (report <= progressBar.Value)
                        continue;
                    progressLabel.Text = $"Updating . . . {report}%";
                    progressBar.Value = report;
                }
                if (cancellation is null || Program.Canceled)
                    throw new TaskCanceledException();
            }
            catch (TaskCanceledException)
            {
                success = false;
            }
            catch (Exception ex)
            {
                retry = ex.HandleException(this, Program.Name + " encountered an exception while updating");
                success = false;
            }

            cancellation?.Dispose();
            cancellation = null;
            await update.DisposeAsync();
            bool canContinue = success && !Program.Canceled;
            if (canContinue)
                updateButton.IsEnabled = false;
            if (prerelease || !isZip)
            {
                if (!canContinue)
                    ExecutablePath.DeleteFile();
            }
            else
            {
                ExecutablePath.DeleteFile(canContinue);
                if (canContinue)
                {
                    // Extract the .app / binary from the zip into ProgramData, then the
                    // updater script swaps it into place after this process exits.
                    string extractDir = Path.Combine(ProgramData.DirectoryPath, "update-extract");
                    extractDir.DeleteDirectory();
                    extractDir.CreateDirectory();
                    await Task.Run(() => PackagePath.ExtractZip(extractDir, true, this));
                }
                PackagePath.DeleteFile(canContinue);
            }
            if (canContinue)
            {
                string path = Program.CurrentProcessFilePath;
                string directory = Path.GetDirectoryName(path) ?? "";
                string file = Path.GetFileName(path);
                string appBundle = FindAppBundle(path);
                StringBuilder commands = new();
                _ = commands.AppendLine("#!/bin/sh");
                _ = commands.AppendLine($"PID={Program.CurrentProcessId}");
                _ = commands.AppendLine("while kill -0 $PID 2>/dev/null; do sleep 0.2; done");
                if (prerelease || !isZip)
                {
                    _ = commands.AppendLine(CultureInfo.InvariantCulture, $"chmod +x \"{ExecutablePath}\"");
                    _ = commands.AppendLine($"mv -f \"{ExecutablePath}\" \"{path}\"");
                }
                else if (appBundle is not null)
                {
                    string stagedApp = Path.Combine(ProgramData.DirectoryPath, "update-extract", Path.GetFileName(appBundle));
                    _ = commands.AppendLine($"rm -rf \"{appBundle}\"");
                    _ = commands.AppendLine($"mv \"{stagedApp}\" \"{appBundle}\"");
                    _ = commands.AppendLine($"xattr -dr com.apple.quarantine \"{appBundle}\" 2>/dev/null || true");
                }
                else
                {
                    string stagedBin = Path.Combine(ProgramData.DirectoryPath, "update-extract", "CreamInstaller");
                    _ = commands.AppendLine($"chmod +x \"{stagedBin}\"");
                    _ = commands.AppendLine($"mv -f \"{stagedBin}\" \"{path}\"");
                }
                _ = commands.AppendLine($"open \"{appBundle ?? path}\"");
                UpdaterPath.WriteFile(commands.ToString(), true, this, Encoding.UTF8);
                try { using Process chmod = Process.Start(new ProcessStartInfo("chmod", $"+x \"{UpdaterPath}\"") { UseShellExecute = false }); chmod?.WaitForExit(3000); } catch { }
                Process process = new();
                ProcessStartInfo startInfo = new()
                {
                    WorkingDirectory = ProgramData.DirectoryPath, FileName = "/bin/sh",
                    Arguments = $"\"{UpdaterPath}\"",
                    UseShellExecute = false,
                };
                process.StartInfo = startInfo;
                _ = process.Start();
                // Exit now so the script can replace files.
                Environment.Exit(0);
                return;
            }

            if (!retry)
                ReturnToProgram();
            else
                OnLoad();
        }
        catch (Exception ex)
        {
            ProgramData.Log.Error("UpdateWindow OnUpdate failed", ex);
            ex.HandleException(this, Program.Name + " encountered an unexpected error during update");
            ReturnToProgram();
        }
    }

    private static string FindAppBundle(string exePath)
    {
        // exePath is .../CreamInstaller.app/Contents/MacOS/CreamInstaller in a bundle build
        string current = exePath;
        for (int i = 0; i < 5 && current is not null; i++)
        {
            current = Path.GetDirectoryName(current);
            if (current is not null && current.EndsWith(".app", StringComparison.OrdinalIgnoreCase))
                return current;
        }
        return null;
    }

    private void OnUpdateCancel(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        cancellation?.Cancel();
        cancellation?.Dispose();
        cancellation = null;
    }

    protected override void OnClosed(EventArgs e)
    {
        base.OnClosed(e);
        OnUpdateCancel(null, null);
    }
}
