using System;
using Avalonia.Media;

namespace CreamInstaller.Utility;

/// <summary>
/// Callback used by the unlocker installers to report progress to the install UI.
/// Wraps a delegate so call sites can use installForm?.UpdateUser(...) exactly like
/// the original WinForms InstallForm.
/// </summary>
internal delegate void InstallerLogDelegate(string text, Color color, bool info = true, bool log = true);

internal sealed class InstallerLog
{
    private readonly InstallerLogDelegate inner;

    internal InstallerLog(InstallerLogDelegate inner) => this.inner = inner;

    internal void UpdateUser(string text, Color color, bool info = true, bool log = true)
        => inner?.Invoke(text, color, info, log);

    public static implicit operator InstallerLog(InstallerLogDelegate d) => d is null ? null : new InstallerLog(d);
}
