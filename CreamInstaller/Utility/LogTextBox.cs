using System;
using System.Drawing;
using System.Windows.Forms;
using LogEventArgs = CreamInstaller.Utility.ProgramData.LogEventArgs;

namespace CreamInstaller.Utility;

internal static class LogTextBox
{
    internal static readonly Color Background = Color.DarkSlateGray;
    internal static readonly Color Action = Color.LightBlue;
    internal static readonly Color Failure = Color.IndianRed;
    internal static readonly Color Warning = Color.Yellow;
    internal static readonly Color Error = Color.DarkOrange;

    /// <summary>
    /// The color a log message is shown in. Every window that displays the log uses this mapping,
    /// so the same message looks the same in the install window and in the debug window.
    /// </summary>
    internal static Color ColorFor(LogEventArgs args) => args.Level switch
    {
        LogLevel.Warning => Warning,
        LogLevel.Error => Error,
        _ => args.Message switch
        {
            string m when m.Contains("not found", StringComparison.OrdinalIgnoreCase) => Failure,
            string m when m.Contains("Skipping", StringComparison.Ordinal) ||
                         m.Contains("skipped", StringComparison.Ordinal) ||
                         m.Contains("not accessible", StringComparison.Ordinal) => Warning,
            string m when m.Contains("failed", StringComparison.OrdinalIgnoreCase) ||
                         m.Contains("timed out", StringComparison.OrdinalIgnoreCase) ||
                         m.Contains("cancelled", StringComparison.OrdinalIgnoreCase) ||
                         m.Contains("rate limited", StringComparison.OrdinalIgnoreCase) ||
                         m.Contains("unsuccessful", StringComparison.OrdinalIgnoreCase) ||
                         m.Contains("exceeded", StringComparison.OrdinalIgnoreCase) => Failure,
            _ => Action
        }
    };

    internal static void AppendText(this RichTextBox textBox, string text, Color color, bool scroll = false)
    {
        textBox.SelectionStart = textBox.TextLength;
        textBox.SelectionLength = 0;
        textBox.SelectionColor = color;
        if (scroll)
            textBox.ScrollToCaret();
        textBox.AppendText(text);
        if (scroll)
            textBox.ScrollToCaret();
        textBox.SelectionColor = textBox.ForeColor;
        textBox.Invalidate();
    }
}