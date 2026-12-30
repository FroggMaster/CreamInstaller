using System;

namespace CreamInstaller.Utility;

/// <summary>Request passed from the platform-agnostic core to the Avalonia view layer.</summary>
internal sealed record DialogRequest(string FilePath, string Message, Exception Exception,
    string Caption = null, string AcceptButtonText = "Retry", string CancelButtonText = "Cancel")
{
    public DialogRequest(string filePath, string message, Exception ex)
        : this(filePath, message, ex, null, "Retry", "Cancel") { }
}

/// <summary>
/// The view layer assigns this delegate at startup. Returns true when the user
/// accepts (Retry / OK) and false on Cancel.
/// </summary>
internal delegate bool DialogService(DialogRequest request);

/// <summary>Convenience wrappers used by ported platform code (replaces WinForms DialogForm.Show).</summary>
internal static class Dialogs
{
    internal static bool ShowWarning(object owner, string text, string accept = "OK", string cancel = null, string caption = null)
        => Program.Dialog?.Invoke(new DialogRequest(null, text, null, caption, accept, cancel)) ?? false;

    internal static bool ShowInfo(object owner, string text, string accept = "OK", string cancel = null, string caption = null)
        => Program.Dialog?.Invoke(new DialogRequest(null, text, null, caption, accept, cancel)) ?? false;

    internal static bool ShowError(object owner, string text, string accept = "OK", string cancel = null, string caption = null)
        => Program.Dialog?.Invoke(new DialogRequest(null, text, null, caption, accept, cancel)) ?? false;

    internal static bool ShowInfoIcon(object owner, string text, string accept = "OK", string cancel = null, string caption = null)
        => Program.Dialog?.Invoke(new DialogRequest(null, text, null, caption, accept, cancel)) ?? false;
}
