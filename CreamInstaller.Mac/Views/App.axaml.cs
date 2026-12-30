using System;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using CreamInstaller.Utility;

namespace CreamInstaller;

/// <summary>Avalonia application class (referenced by Program.Main).</summary>
public class AvaloniaApplication : Application
{
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // Single-instance already enforced by Program.Main mutex.
            // Wire the core->view dialog service (replaces WinForms DialogForm).
            Program.Dialog = request =>
            {
                bool result = false;
                if (Dispatcher.UIThread.CheckAccess())
                    result = ShowDialogSync(request);
                else
                    Dispatcher.UIThread.Invoke(() => result = ShowDialogSync(request));
                return result;
            };

            desktop.MainWindow = new Views.UpdateWindow();
            desktop.ShutdownRequested += (_, _) => Program.Canceled = true;
        }

        base.OnFrameworkInitializationCompleted();
    }

    private static bool ShowDialogSync(DialogRequest request)
    {
        // Implemented in DialogWindow (modal, must be shown from UI thread).
        return Views.DialogWindow.ShowModal(request);
    }
}
