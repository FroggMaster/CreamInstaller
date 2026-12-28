using System;
using System.Drawing;
using System.Windows.Forms;
using CreamInstaller.Components;
using CreamInstaller.Utility;

namespace CreamInstaller.Forms;

internal sealed partial class DebugForm : CustomForm
{
    private static DebugForm current;
    private static readonly object currentLock = new();

    internal static bool IsOpen { get; private set; }

    private DebugForm()
    {
        InitializeComponent();
        debugTextBox.BackColor = LogTextBox.Background;
    }

    internal static DebugForm Current
    {
        get
        {
            lock (currentLock)
            {
                if (current is null || current.Disposing || current.IsDisposed)
                {
                    current = new DebugForm();
                }
                return current;
            }
        }
    }

    internal void Open(Form owner = null)
    {
        if (!IsOpen)
        {
            IsOpen = true;
            ProgramData.OnLog += args =>
            {
                Log(args.Message, LogTextBox.ColorFor(args));
            };
        }
        if (owner is not null)
        {
            Owner = owner;
            StartPosition = FormStartPosition.Manual;
            if (owner.Visible)
            {
                Location = new(owner.Right, owner.Top);
                Show();
                Activate();
            }
            else
            {
                EventHandler onShown = null;
                onShown = (_, _) =>
                {
                    Location = new(owner.Right, owner.Top);
                    owner.Shown -= onShown;
                    Show();
                    Activate();
                };
                owner.Shown += onShown;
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
        if (!debugTextBox.Disposing && !debugTextBox.IsDisposed)
            Invoke(() =>
            {
                if (debugTextBox.Text.Length > 0)
                    debugTextBox.AppendText(Environment.NewLine, color, true);
                debugTextBox.AppendText(text, color, true);
            });
    }

    private void OnTestGame(object sender, EventArgs e)
    {
        using TestGameForm form = new(this);
        _ = form.ShowDialog(this);
    }
}
