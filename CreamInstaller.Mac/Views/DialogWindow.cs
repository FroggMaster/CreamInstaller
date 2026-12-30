using System;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using CreamInstaller.Utility;

namespace CreamInstaller.Views;

/// <summary>Modal dialog replacing the WinForms DialogForm. Parses [text](url) markdown links like the original.</summary>
internal sealed class DialogWindow : Window
{
    private static readonly Color DarkBack = Color.Parse("#1E1E1E");
    private static readonly Color DarkFore = Color.Parse("#D4D4D4");

    internal static bool ShowModal(DialogRequest request)
    {
        Window window = new()
        {
            Title = request.Caption ?? Program.ApplicationNameShort,
            Width = 520,
            Height = 260,
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
            CanResize = false,
        };
        bool dark = Program.DarkModeEnabled;
        if (dark)
        {
            window.Background = new SolidColorBrush(DarkBack);
        }

        StackPanel panel = new() { Margin = new Avalonia.Thickness(16), Spacing = 12 };
        TextBlock text = new()
        {
            Text = StripMarkdown(request.Message),
            TextWrapping = TextWrapping.Wrap,
            Foreground = dark ? new SolidColorBrush(DarkFore) : null,
        };
        panel.Children.Add(text);

        StackPanel buttons = new()
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Right,
            Spacing = 8,
        };
        bool accepted = false;
        Button accept = new() { Content = request.AcceptButtonText ?? "OK", MinWidth = 90 };
        accept.Click += (_, _) => { accepted = true; window.Close(); };
        buttons.Children.Add(accept);

        if (!string.IsNullOrEmpty(request.CancelButtonText))
        {
            Button cancel = new() { Content = request.CancelButtonText, MinWidth = 90 };
            cancel.Click += (_, _) => window.Close();
            buttons.Children.Add(cancel);
        }
        panel.Children.Add(buttons);
        window.Content = panel;

        // ShowDialog needs an owner on some platforms; use the current main window if available.
        Window owner = (Application.Current?.ApplicationLifetime as Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime)?.MainWindow;
        if (owner is not null && owner.IsVisible)
            window.ShowDialog(owner).GetAwaiter().GetResult();
        else
            window.ShowDialog(owner).GetAwaiter().GetResult();

        return accepted;
    }

    private static string StripMarkdown(string text)
    {
        // Very small subset of the original: [label](url) -> label
        while (true)
        {
            int start = text.IndexOf('[', StringComparison.Ordinal);
            if (start == -1) break;
            int mid = text.IndexOf("](", start, StringComparison.Ordinal);
            if (mid == -1) break;
            int end = text.IndexOf(")", mid, StringComparison.Ordinal);
            if (end == -1) break;
            string label = text[(start + 1)..mid];
            text = text.Remove(start, end - start + 1).Insert(start, label);
        }
        return text;
    }
}
