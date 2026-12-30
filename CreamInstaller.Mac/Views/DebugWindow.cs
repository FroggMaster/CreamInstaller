using System;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using CreamInstaller.Utility;

namespace CreamInstaller.Views;

/// <summary>Avalonia port of DebugForm (DEBUG builds only in the original; kept available in all builds here).</summary>
internal sealed class DebugWindow : Window
{
    private static DebugWindow current;
    private static readonly object currentLock = new();

    internal static bool IsOpen { get; private set; }

    private TextBox debugTextBox;

    private DebugWindow()
    {
        Title = "Debug Log";
        Width = 640;
        Height = 480;
        debugTextBox = new TextBox
        {
            AcceptsReturn = true,
            IsReadOnly = true,
            FontFamily = new FontFamily("Consolas, Menlo, monospace"),
            Background = new SolidColorBrush(LogTextBox.Background),
            Foreground = new SolidColorBrush(LogTextBox.Operation),
            TextWrapping = TextWrapping.NoWrap,
        };
        Content = debugTextBox;
        Closed += (_, _) => IsOpen = false;
    }

    internal static DebugWindow Current
    {
        get
        {
            lock (currentLock)
            {
                current ??= new DebugWindow();
                return current;
            }
        }
    }

    internal void ApplyTheme()
    {
        RequestedThemeVariant = Program.DarkModeEnabled
            ? Avalonia.Styling.ThemeVariant.Dark : Avalonia.Styling.ThemeVariant.Light;
    }

    internal void Open(Window owner = null)
    {
        if (!IsOpen)
        {
            IsOpen = true;
            ProgramData.OnLog += args =>
            {
                Color color = args.Level switch
                {
                    LogLevel.Warning => LogTextBox.Warning,
                    LogLevel.Error => LogTextBox.Error,
                    _ => args.Message switch
                    {
                        string m when m.Contains("not found", StringComparison.OrdinalIgnoreCase) => LogTextBox.Failure,
                        string m when m.Contains("Skipping", StringComparison.Ordinal) || m.Contains("skipped", StringComparison.Ordinal) || m.Contains("not accessible", StringComparison.Ordinal) => LogTextBox.Warning,
                        string m when m.Contains("failed", StringComparison.OrdinalIgnoreCase) || m.Contains("timed out", StringComparison.OrdinalIgnoreCase) || m.Contains("cancelled", StringComparison.OrdinalIgnoreCase) || m.Contains("rate limited", StringComparison.OrdinalIgnoreCase) || m.Contains("unsuccessful", StringComparison.OrdinalIgnoreCase) || m.Contains("exceeded", StringComparison.OrdinalIgnoreCase) => LogTextBox.Failure,
                        _ => LogTextBox.Action
                    }
                };
                Log(args.Message, color);
            };
        }
        if (owner is not null)
        {
            Owner = owner;
            if (owner.IsVisible)
            {
                Position = new Avalonia.PixelPoint((int)(owner.Position.X + owner.Width + 10), owner.Position.Y);
                Show();
                Activate();
            }
            else
            {
                EventHandler onShown = null;
                onShown = (_, _) =>
                {
                    Position = new Avalonia.PixelPoint((int)(owner.Position.X + owner.Width + 10), owner.Position.Y);
                    owner.Opened -= onShown;
                    Show();
                    Activate();
                };
                owner.Opened += onShown;
            }
        }
        else
        {
            Show();
            Activate();
        }
    }

    internal void Log(string text) => Log(text, LogTextBox.Error);

    internal void Log(string text, Color color)
    {
        Dispatcher.UIThread.Post(() =>
        {
            if (debugTextBox.Text.Length > 0)
                debugTextBox.Text += Environment.NewLine;
            debugTextBox.Text += text;
            debugTextBox.CaretIndex = debugTextBox.Text.Length;
        });
    }
}
