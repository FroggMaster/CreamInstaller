using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using CreamInstaller.Utility;

namespace CreamInstaller.Components;

/// <summary>Avalonia toggle switch replacing the WinForms ToggleSwitch control.</summary>
internal sealed class ToggleSwitch : Control
{
    public static readonly StyledProperty<bool> CheckedProperty =
        AvaloniaProperty.Register<ToggleSwitch, bool>(nameof(Checked));

    private static readonly Color DarkOffTrack = Color.Parse("#3A3A3D");
    private static readonly Color DarkOnTrack = Color.Parse("#0E639C");
    private static readonly Color LightOffTrack = Color.Parse("#CCCCCC");
    private static readonly Color LightOnTrack = Color.Parse("#0078D4");
    private const int TrackPadding = 1;
    private const int ThumbDiameter = 18;

    public ToggleSwitch()
    {
        Width = 44;
        Height = 22;
        Focusable = true;
        Cursor = new Cursor(StandardCursorType.Hand);
    }

    public bool Checked
    {
        get => GetValue(CheckedProperty);
        set => SetValue(CheckedProperty, value);
    }

    public event EventHandler CheckedChanged;

    static ToggleSwitch()
    {
        CheckedProperty.Changed.AddClassHandler<ToggleSwitch>((t, e) =>
        {
            t.InvalidateVisual();
            t.CheckedChanged?.Invoke(t, EventArgs.Empty);
        });
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        Checked = !Checked;
        e.Handled = true;
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.Key is Key.Space or Key.Enter)
        {
            Checked = !Checked;
            e.Handled = true;
            return;
        }
        base.OnKeyDown(e);
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        bool isDarkMode = Program.DarkModeEnabled;
        int trackHeight = (int)Height - TrackPadding * 2;
        int trackWidth = (int)Width - TrackPadding * 2;
        Color trackColor = Checked
            ? (isDarkMode ? DarkOnTrack : LightOnTrack)
            : (isDarkMode ? DarkOffTrack : LightOffTrack);

        Rect trackRect = new(TrackPadding, TrackPadding, trackWidth, trackHeight);
        var trackPath = new StreamGeometry();
        using (var ctx = trackPath.Open())
        {
            ctx.BeginFigure(trackRect.TopLeft + new Vector(trackHeight / 2.0, 0), false);
            ctx.ArcTo(new Point(trackRect.TopLeft.X + trackHeight / 2.0, trackRect.Bottom), new Size(trackHeight / 2.0, trackHeight / 2.0), 0, false, SweepDirection.Clockwise);
            ctx.ArcTo(trackRect.TopLeft + new Vector(trackHeight / 2.0, 0), new Size(trackHeight / 2.0, trackHeight / 2.0), 0, false, SweepDirection.Clockwise);
            ctx.EndFigure(true);
        }
        context.DrawGeometry(new SolidColorBrush(trackColor),
            new Pen(new SolidColorBrush(isDarkMode ? Color.Parse("#555555") : Color.Parse("#A0A0A0"))), trackPath);

        int thumbX = Checked ? (int)Width - TrackPadding - ThumbDiameter : TrackPadding;
        int thumbY = ((int)Height - ThumbDiameter) / 2;
        Rect thumbRect = new(thumbX, thumbY, ThumbDiameter, ThumbDiameter);
        context.FillRectangle(new SolidColorBrush(Colors.White), thumbRect, (float)(ThumbDiameter / 2.0));
        context.DrawRectangle(new Pen(new SolidColorBrush(Color.FromArgb(60, 0, 0, 0))), thumbRect, (float)(ThumbDiameter / 2.0));
    }
}
