using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using CreamInstaller.Utility;
using static CreamInstaller.Resources.Resources;

namespace CreamInstaller.Components;

/// <summary>
/// Owner-drawn hierarchical game/DLC list replacing the WinForms CustomTreeView.
/// Each row renders: expand toggle, checkbox, name, [Platform] [Id] badges,
/// optional unlocker badge, Extra Protection + Proxy toggles, and proxy combo.
/// Rows are measured/drawn via a custom Control + hit-testing on PointerPressed.
/// </summary>
internal sealed class GameTree : Control
{
    internal sealed class Row
    {
        internal Selection Selection;       // non-null for game rows
        internal SelectionDLC Dlc;          // non-null for DLC rows
        internal int Depth;
        internal bool Expanded = true;
        internal bool Visible = true;
        internal Rect Bounds;
        internal Rect CheckBoxBounds;
        internal Rect ExtraProtBounds;
        internal Rect ProxyBounds;
        internal Rect ComboBounds;
        internal string DisplayName => Selection?.Name ?? Dlc?.Name ?? "";

        internal bool IsChecked => Selection is not null ? Selection.Enabled : Dlc?.Enabled ?? false;
        internal void SetChecked(bool value)
        {
            if (Selection is not null) Selection.Enabled = value;
            else if (Dlc is not null) Dlc.Enabled = value;
        }

        internal bool HasChildren => Selection is not null && Selection.DLC.Any();
        internal IEnumerable<SelectionDLC> Children => Selection?.DLC ?? Enumerable.Empty<SelectionDLC>();
    }

    private readonly List<Row> rows = [];
    private Row selectedRow;

    internal event Action<Row> RowCheckedChanged;
    internal event Action<Row, Point> RowRightClicked;
    internal event Action<Selection> ProxyChanged;
    internal event Action<Selection> ExtraProtectionChanged;

    internal bool SortByName { get; set; } = true;

    public GameTree()
    {
        Focusable = true;
        ClipToBounds = true;
    }

    internal IReadOnlyList<Row> Rows => rows;
    internal Row SelectedRow => selectedRow;

    internal void Rebuild(IEnumerable<Selection> selections)
    {
        rows.Clear();
        IEnumerable<Selection> ordered = SortByName
            ? selections.OrderBy(s => s.Platform).ThenBy(s => s.Name, System.StringComparer.OrdinalIgnoreCase).ThenBy(s => s.Id, new CreamInstaller.Components.StringComparer())
            : selections.OrderBy(s => s.Platform).ThenBy(s => s.Id, new CreamInstaller.Components.StringComparer());

        foreach (Selection selection in ordered)
        {
            Row gameRow = new() { Selection = selection, Depth = 0 };
            rows.Add(gameRow);
            IEnumerable<SelectionDLC> dlcs = SortByName
                ? selection.DLC.OrderBy(d => d.Name, System.StringComparer.OrdinalIgnoreCase).ThenBy(d => d.Id, new CreamInstaller.Components.StringComparer())
                : selection.DLC.OrderBy(d => d.Id, new CreamInstaller.Components.StringComparer());
            foreach (SelectionDLC dlc in dlcs)
                rows.Add(new Row { Dlc = dlc, Depth = 1, Visible = gameRow.Expanded });
        }
        InvalidateMeasure();
        InvalidateVisual();
    }

    internal void RefreshRow(Row row)
    {
        InvalidateVisual();
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        double height = 0;
        foreach (Row row in rows)
            if (row.Visible)
                height += 26;
        double width = double.IsInfinity(availableSize.Width) ? 800 : Math.Max(availableSize.Width, 400);
        if (double.IsInfinity(height)) height = 600;
        return new Size(width, height);
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        bool dark = Program.DarkModeEnabled;
        Color backColor = dark ? Color.Parse("#252525") : Color.Parse("#F1F1F1");
        Color foreColor = dark ? Color.Parse("#D4D4D4") : Color.Parse("#1E1E1E");
        Color platformColor = dark ? Color.Parse("#FFFF99") : Color.Parse("#696900");
        Color idColor = dark ? Color.Parse("#99FFFF") : Color.Parse("#006969");
        Color proxyColor = dark ? Color.Parse("#99FF99") : Color.Parse("#006900");
        Color selBack = dark ? Color.Parse("#2A2D2E") : Color.Parse("#ADD6FF");

        context.FillRectangle(new SolidColorBrush(backColor), new Rect(Bounds.Size));

        double y = 0;
        foreach (Row row in rows)
        {
            if (!row.Visible) { row.Bounds = default; continue; }
            double indent = row.Depth * 18;
            Rect rowRect = new(0, y, Bounds.Width, 26);
            row.Bounds = rowRect;

            bool selected = ReferenceEquals(row, selectedRow);
            if (selected)
                context.FillRectangle(new SolidColorBrush(selBack), rowRect);

            // Expand toggle
            double x = 4 + indent;
            if (row.HasChildren)
            {
                string glyph = row.Expanded ? "▾" : "▸";
                context.DrawText(new FormattedText(glyph, System.Globalization.CultureInfo.CurrentCulture,
                    FlowDirection.LeftToRight, new Typeface("Inter"), 11, new SolidColorBrush(foreColor)),
                    new Point(x, y + 5));
            }
            x += 16;

            // Checkbox
            Pen boxPen = new(new SolidColorBrush(dark ? Color.Parse("#6B6B6B") : Color.Parse("#808080")), 1);
            Rect cb = new(x, y + 6, 14, 14);
            row.CheckBoxBounds = cb;
            context.FillRectangle(new SolidColorBrush(dark ? Color.Parse("#252525") : Colors.White), cb);
            context.DrawRectangle(boxPen, cb);
            if (row.IsChecked)
            {
                var tick = new FormattedText("✓", System.Globalization.CultureInfo.CurrentCulture,
                    FlowDirection.LeftToRight, new Typeface("Inter"), 11, new SolidColorBrush(dark ? Colors.White : Color.Parse("#1E1E1E")));
                context.DrawText(tick, new Point(x + 1, y + 5));
            }
            x += 20;

            var font = new Typeface("Inter");
            FormattedText nameText = new(row.DisplayName, System.Globalization.CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight, font, 12, new SolidColorBrush(foreColor));
            context.DrawText(nameText, new Point(x, y + 6));
            x += nameText.Width + 6;

            // Platform + Id
            string platformLabel;
            string idLabel = row.Selection?.Id ?? row.Dlc?.Id ?? "";
            if (row.Selection is not null)
            {
                platformLabel = row.Selection.Platform.ToString();
                if (row.Selection.Platform == Platform.Steam && row.Selection.SteamApiDllMissing)
                    platformLabel = "Proxy Only";
            }
            else if (row.Dlc is not null)
                platformLabel = row.Dlc.Selection?.Platform.ToString() ?? row.Dlc.Type.ToString();
            else
                platformLabel = "";

            if (!string.IsNullOrEmpty(platformLabel))
            {
                var ft = new FormattedText(platformLabel, System.Globalization.CultureInfo.CurrentCulture,
                    FlowDirection.LeftToRight, font, 11, new SolidColorBrush(platformColor));
                context.DrawText(ft, new Point(x, y + 7));
                x += ft.Width + 4;
            }
            if (!string.IsNullOrEmpty(idLabel) && (row.Selection?.Platform != Platform.Paradox))
            {
                var ft = new FormattedText(idLabel, System.Globalization.CultureInfo.CurrentCulture,
                    FlowDirection.LeftToRight, font, 11, new SolidColorBrush(idColor));
                context.DrawText(ft, new Point(x, y + 7));
                x += ft.Width + 4;
            }
            if (row.Dlc?.IsNew == true)
            {
                var ft = new FormattedText("NEW", System.Globalization.CultureInfo.CurrentCulture,
                    FlowDirection.LeftToRight, font, 11, new SolidColorBrush(Color.Parse("#FF8C00")));
                context.DrawText(ft, new Point(x, y + 7));
                x += ft.Width + 4;
            }

            // Game-row extras: badge, extra-protection, proxy toggle + combo
            if (row.Selection is { } sel)
            {
                if (sel.InstalledUnlocker != InstalledUnlocker.None)
                {
                    string badge = sel.InstalledUnlocker.ToString();
                    var ft = new FormattedText(badge, System.Globalization.CultureInfo.CurrentCulture,
                        FlowDirection.LeftToRight, font, 10, Brushes.White);
                    Rect badgeRect = new(x, y + 4, ft.Width + 8, 18);
                    Color badgeBack = sel.InstalledUnlocker switch
                    {
                        InstalledUnlocker.CreamAPI => Color.Parse("#C8A078"),
                        InstalledUnlocker.SmokeAPI => Color.Parse("#69696E"),
                        InstalledUnlocker.ScreamAPI => Color.Parse("#131313"),
                        InstalledUnlocker.Koaloader => Color.Parse("#8C8C8C"),
                        InstalledUnlocker.UplayR1 or InstalledUnlocker.UplayR2 => Color.Parse("#64B5F6"),
                        _ => Color.Parse("#008C46"),
                    };
                    context.FillRectangle(new SolidColorBrush(badgeBack), badgeRect, 3);
                    context.DrawText(ft, new Point(x + 4, y + 6));
                    x += badgeRect.Width + 6;
                }

                bool showExtra = sel.InstalledUnlocker == InstalledUnlocker.CreamAPI ||
                    (sel.InstalledUnlocker == InstalledUnlocker.None && !Program.UseSmokeAPI) ||
                    (sel.InstalledUnlocker == InstalledUnlocker.SmokeAPI && !Program.UseSmokeAPI);
                if (showExtra)
                {
                    Rect ecb = new(x, y + 6, 14, 14);
                    row.ExtraProtBounds = ecb;
                    context.FillRectangle(new SolidColorBrush(dark ? Color.Parse("#252525") : Colors.White), ecb);
                    context.DrawRectangle(boxPen, ecb);
                    if (sel.UseExtraProtection)
                    {
                        var tick = new FormattedText("✓", System.Globalization.CultureInfo.CurrentCulture,
                            FlowDirection.LeftToRight, font, 11, new SolidColorBrush(foreColor));
                        context.DrawText(tick, new Point(x + 1, y + 5));
                    }
                    x += 18;
                    var label = new FormattedText("Extra Protection", System.Globalization.CultureInfo.CurrentCulture,
                        FlowDirection.LeftToRight, font, 11, new SolidColorBrush(proxyColor));
                    context.DrawText(label, new Point(x, y + 7));
                    x += label.Width + 6;
                }
                else row.ExtraProtBounds = default;

                // Proxy toggle (disabled when SteamApiDllMissing forces proxy)
                Rect pcb = new(x, y + 6, 14, 14);
                row.ProxyBounds = pcb;
                context.FillRectangle(new SolidColorBrush(dark ? Color.Parse("#252525") : Colors.White), pcb);
                context.DrawRectangle(boxPen, pcb);
                if (sel.UseProxy)
                {
                    var tick = new FormattedText("✓", System.Globalization.CultureInfo.CurrentCulture,
                        FlowDirection.LeftToRight, font, 11, new SolidColorBrush(foreColor));
                    context.DrawText(tick, new Point(x + 1, y + 5));
                }
                x += 18;
                var proxyLabel = new FormattedText("Proxy", System.Globalization.CultureInfo.CurrentCulture,
                    FlowDirection.LeftToRight, font, 11, new SolidColorBrush(proxyColor));
                context.DrawText(proxyLabel, new Point(x, y + 7));
                x += proxyLabel.Width + 6;

                if (sel.UseProxy)
                {
                    string comboText = (sel.Proxy ?? Selection.DefaultProxy) + ".dll";
                    var ft = new FormattedText(comboText, System.Globalization.CultureInfo.CurrentCulture,
                        FlowDirection.LeftToRight, font, 11, new SolidColorBrush(foreColor));
                    Rect comboRect = new(x, y + 3, ft.Width + 22, 20);
                    row.ComboBounds = comboRect;
                    context.FillRectangle(new SolidColorBrush(dark ? Color.Parse("#252525") : Colors.White), comboRect, 2);
                    context.DrawRectangle(new Pen(new SolidColorBrush(dark ? Color.Parse("#3F3F46") : Color.Parse("#808080"))), comboRect, 2);
                    context.DrawText(ft, new Point(x + 4, y + 6));
                    var arrow = new FormattedText("▾", System.Globalization.CultureInfo.CurrentCulture,
                        FlowDirection.LeftToRight, font, 10, new SolidColorBrush(foreColor));
                    context.DrawText(arrow, new Point(x + comboRect.Width - 14, y + 6));
                }
                else row.ComboBounds = default;
            }
            else
            {
                row.ExtraProtBounds = default;
                row.ProxyBounds = default;
                row.ComboBounds = default;
            }

            y += 26;
        }
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        Point pt = e.GetPosition(this);
        Row hit = null;
        foreach (Row row in rows)
            if (row.Visible && row.Bounds.Contains(pt))
            {
                // need current layout bounds; Render may not have run yet after rebuild — force measure heights
                hit = row;
                break;
            }
        if (hit is null)
        {
            // Fallback: compute by index from Y
            int idx = (int)(pt.Y / 26);
            int visibleIdx = -1;
            foreach (Row row in rows)
            {
                if (!row.Visible) continue;
                visibleIdx++;
                if (visibleIdx == idx) { hit = row; break; }
            }
        }
        if (hit is null)
            return;

        selectedRow = hit;
        Focus();

        var props = e.GetCurrentPoint(this).Properties;
        if (props.IsRightButtonPressed)
        {
            RowRightClicked?.Invoke(hit, pt);
            return;
        }
        if (!props.IsLeftButtonPressed)
            return;

        // Expand toggle region (first 18px of indent area)
        double toggleX = 4 + hit.Depth * 18;
        if (hit.HasChildren && pt.X >= toggleX && pt.X <= toggleX + 16)
        {
            hit.Expanded = !hit.Expanded;
            foreach (Row child in rows.Where(r => r.Depth == hit.Depth + 1 && ReferenceEquals(r.Dlc?.Selection, hit.Selection)))
                child.Visible = hit.Expanded;
            InvalidateMeasure();
            InvalidateVisual();
            return;
        }

        if (hit.CheckBoxBounds.Contains(pt) || hit.Bounds.Contains(pt))
        {
            // Toggle the row itself (checkbox hit or row click on label area)
            bool wasProxyHit = hit.ProxyBounds.Contains(pt);
            bool wasExtraHit = hit.ExtraProtBounds.Contains(pt);
            bool wasComboHit = hit.ComboBounds.Contains(pt);

            if (wasComboHit && hit.Selection is not null)
            {
                ShowProxyMenu(hit.Selection, pt);
                return;
            }
            if (wasProxyHit && hit.Selection is not null && !hit.Selection.SteamApiDllMissing)
            {
                hit.Selection.UseProxy = !hit.Selection.UseProxy;
                ProxyChanged?.Invoke(hit.Selection);
                InvalidateVisual();
                return;
            }
            if (wasExtraHit && hit.Selection is not null)
            {
                hit.Selection.UseExtraProtection = !hit.Selection.UseExtraProtection;
                ExtraProtectionChanged?.Invoke(hit.Selection);
                InvalidateVisual();
                return;
            }
            if (hit.CheckBoxBounds.Contains(pt))
            {
                hit.SetChecked(!hit.IsChecked);
                // Cascade like the original: ancestors/descendants sync
                if (hit.Selection is not null)
                    foreach (SelectionDLC dlc in hit.Selection.DLC)
                        if (dlc != null && dlc.Name != "Unknown")
                            dlc.Enabled = hit.Selection.Enabled;
                RowCheckedChanged?.Invoke(hit);
                InvalidateVisual();
                return;
            }
            // Label click selects only (original WinForms TreeView behaviour)
            InvalidateVisual();
        }
    }

    private void ShowProxyMenu(Selection selection, Point at)
    {
        var menu = new ContextMenu();
        foreach (string proxy in selection.GetAvailableProxies())
        {
            string captured = proxy;
            bool canUse = true;
            foreach ((string directory, BinaryType _) in selection.ExecutableDirectories)
            {
                string path = System.IO.Path.Combine(directory, captured + ".dll");
                if (!path.FileExists() || path.IsResourceFile(ResourceIdentifier.Koaloader) ||
                    path.IsResourceFile(ResourceIdentifier.Steamworks32) ||
                    path.IsResourceFile(ResourceIdentifier.Steamworks64))
                    continue;
                canUse = false;
                break;
            }
            if (!canUse) continue;
            MenuItem item = new() { Header = captured + ".dll" };
            item.Click += (_, _) =>
            {
                selection.Proxy = captured == Selection.DefaultProxy ? null : captured;
                ProxyChanged?.Invoke(selection);
                InvalidateVisual();
            };
            menu.Items.Add(item);
        }
        menu.Open(this);
    }

    protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
    {
        base.OnPointerWheelChanged(e);
        e.Handled = true; // parent ScrollViewer handles scrolling
    }
}
