using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using CreamInstaller.Utility;

namespace CreamInstaller.Views;

/// <summary>Port of WinForms ScanDialog: filterable checklist of games to scan.</summary>
internal sealed class ScanDialog : Window
{
    private readonly List<(Platform platform, string id, string name)> selected = new();
    private readonly List<(Platform platform, string id, string name, bool alreadySelected)> allChoices = new();
    private StackPanel listPanel;
    private TextBox filterTextBox;
    private CheckBox allCheckBox;
    private CheckBox sortCheckBox;
    private Button acceptButton;
    private Button saveButton;
    private Button loadButton;
    private Button cancelButton;
    private bool accepted;

    internal ScanDialog(Window owner)
    {
        Title = Program.ApplicationName;
        Width = 640;
        Height = 480;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;

        Grid root = new() { Margin = new Avalonia.Thickness(12) };
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

        TextBlock groupBox = new() { Text = "Choose which programs and/or games to scan:", FontWeight = FontWeight.Bold };
        Grid.SetRow(groupBox, 0);
        root.Children.Add(groupBox);

        StackPanel filterRow = new() { Orientation = Orientation.Horizontal, Spacing = 8, Margin = new Avalonia.Thickness(0, 6, 0, 0) };
        filterTextBox = new TextBox { Watermark = "Filter", Width = 260 };
        filterTextBox.TextChanged += (_, _) => ApplyFilter();
        sortCheckBox = new CheckBox { Content = "Sort by name", IsChecked = true, VerticalAlignment = VerticalAlignment.Center };
        sortCheckBox.IsCheckedChanged += (_, _) => ApplyFilter();
        allCheckBox = new CheckBox { Content = "Select All", VerticalAlignment = VerticalAlignment.Center };
        allCheckBox.IsCheckedChanged += OnAllCheckBoxChanged;
        filterRow.Children.Add(filterTextBox);
        filterRow.Children.Add(sortCheckBox);
        filterRow.Children.Add(allCheckBox);
        Grid.SetRow(filterRow, 1);
        root.Children.Add(filterRow);

        ScrollViewer scroll = new() { Margin = new Avalonia.Thickness(0, 6, 0, 6) };
        listPanel = new StackPanel();
        scroll.Content = listPanel;
        Grid.SetRow(scroll, 2);
        root.Children.Add(scroll);

        StackPanel buttons = new() { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Spacing = 8 };
        saveButton = new Button { Content = "Save Choices", MinWidth = 110 };
        saveButton.Click += OnSave;
        loadButton = new Button { Content = "Load Choices", MinWidth = 110 };
        loadButton.Click += OnLoadSaved;
        acceptButton = new Button { Content = "Scan", MinWidth = 90, IsEnabled = false };
        acceptButton.Click += (_, _) => { accepted = true; Close(); };
        cancelButton = new Button { Content = "Cancel", MinWidth = 90 };
        cancelButton.Click += (_, _) => Close();
        buttons.Children.Add(saveButton);
        buttons.Children.Add(loadButton);
        buttons.Children.Add(acceptButton);
        buttons.Children.Add(cancelButton);
        Grid.SetRow(buttons, 3);
        root.Children.Add(buttons);

        Content = root;
        OwnerWindow = owner;
    }

    private Window OwnerWindow;

    internal async Task<(bool accepted, List<(Platform platform, string id, string name)> choices)> QueryUserAsync(string groupBoxText,
        List<(Platform platform, string id, string name, bool alreadySelected)> potentialChoices)
    {
        if (potentialChoices.Count < 1)
            return (false, null);
        allChoices.Clear();
        allChoices.AddRange(potentialChoices);
        foreach (var c in potentialChoices)
            if (c.alreadySelected)
                selected.Add((c.platform, c.id, c.name));
        ApplyFilter();
        SyncAllCheckBox();
        acceptButton.IsEnabled = selected.Count > 0;
        saveButton.IsEnabled = acceptButton.IsEnabled;
        loadButton.IsEnabled = ProgramData.ReadProgramChoices().Any();

        if (OwnerWindow is not null)
            await ShowDialog(OwnerWindow);
        else
            Show();

        return (accepted, accepted ? selected : null);
    }

    private void SyncAllCheckBox()
    {
        bool all = listPanel.Children.OfType<CheckBox>().All(c => c.IsChecked == true);
        allCheckBox.IsCheckedChanged -= OnAllCheckBoxChanged;
        allCheckBox.IsChecked = listPanel.Children.OfType<CheckBox>().Any() && all;
        allCheckBox.IsCheckedChanged += OnAllCheckBoxChanged;
    }

    private void ApplyFilter()
    {
        string filter = (filterTextBox.Text ?? "").Trim();
        bool sortByName = sortCheckBox.IsChecked == true;
        listPanel.Children.Clear();
        IEnumerable<(Platform, string, string, bool)> items = allChoices;
        if (sortByName)
            items = items.OrderBy(i => i.Item1).ThenBy(i => i.Item3, StringComparer.OrdinalIgnoreCase);
        else
            items = items.OrderBy(i => i.Item1).ThenBy(i => i.Item2, new CreamInstaller.Components.StringComparer());

        bool hasSelections = selected.Count > 0;
        foreach (var (platform, id, name, alreadySelected) in items)
        {
            if (filter.Length > 0 && name.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0
                && id.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0)
                continue;
            bool checkedState = hasSelections
                ? selected.Any(s => s.platform == platform && s.id == id)
                : alreadySelected;
            CheckBox cb = new()
            {
                Content = $"{platform}  {name}  ({id})",
                IsChecked = checkedState,
                Tag = (platform, id, name),
            };
            cb.IsCheckedChanged += OnChoiceChecked;
            listPanel.Children.Add(cb);
        }
        SyncAllCheckBox();
        acceptButton.IsEnabled = selected.Count > 0;
        saveButton.IsEnabled = acceptButton.IsEnabled;
    }

    private void OnChoiceChecked(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (sender is not CheckBox cb || cb.Tag is not (Platform platform, string id, string name))
            return;
        if (cb.IsChecked == true)
        {
            if (!selected.Any(s => s.platform == platform && s.id == id))
                selected.Add((platform, id, name));
        }
        else
            _ = selected.RemoveAll(s => s.platform == platform && s.id == id);
        SyncAllCheckBox();
        acceptButton.IsEnabled = selected.Count > 0;
        saveButton.IsEnabled = acceptButton.IsEnabled;
    }

    private void OnAllCheckBoxChanged(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        bool shouldCheck = listPanel.Children.OfType<CheckBox>().Any(c => c.IsChecked != true);
        foreach (CheckBox cb in listPanel.Children.OfType<CheckBox>())
            cb.IsChecked = shouldCheck;
        allCheckBox.IsCheckedChanged -= OnAllCheckBoxChanged;
        allCheckBox.IsChecked = shouldCheck;
        allCheckBox.IsCheckedChanged += OnAllCheckBoxChanged;
    }

    private void OnLoadSaved(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        List<(Platform platform, string id)> choices = ProgramData.ReadProgramChoices().ToList();
        if (choices.Count < 1)
            return;
        foreach (CheckBox cb in listPanel.Children.OfType<CheckBox>())
        {
            if (cb.Tag is (Platform platform, string id, string _))
                cb.IsChecked = choices.Any(n => n.platform == platform && n.id == id);
        }
    }

    private void OnSave(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        ProgramData.WriteProgramChoices(listPanel.Children.OfType<CheckBox>().Where(c => c.IsChecked == true)
            .Select(cb => ((Platform, string))(cb.Tag is (Platform p, string i, string _) ? (p, i) : (Platform.None, ""))));
        loadButton.IsEnabled = ProgramData.ReadProgramChoices().Any();
    }
}
