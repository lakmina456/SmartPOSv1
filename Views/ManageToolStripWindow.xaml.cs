using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SmartPOSv1.Models;

namespace SmartPOSv1.Views;

/// <summary>
/// Manage Tool Strip Button: the top row previews the tool strip. Up adds the selected available button,
/// Down removes the selected strip button, Left/Right move it, Add Blank inserts a gap.
/// </summary>
public partial class ManageToolStripWindow : DialogBase
{
    private readonly ObservableCollection<ToolStripButton> _strip;
    private readonly IReadOnlyList<ToolStripButton> _all;
    private readonly IReadOnlyList<string> _defaults;

    public ManageToolStripWindow(IReadOnlyList<ToolStripButton> strip, IReadOnlyList<ToolStripButton> all, IReadOnlyList<string> defaults)
    {
        InitializeComponent();
        _strip = new ObservableCollection<ToolStripButton>(strip);
        _all = all;
        _defaults = defaults;
        StripList.ItemsSource = _strip;
        RefreshAvailable();
        Loaded += (_, _) => AvailableList.Focus();
    }

    /// <summary>The new layout as button ids ("blank" for gaps).</summary>
    public IReadOnlyList<string>? Layout { get; private set; }

    protected override void Accept()
    {
        Layout = _strip.Select(b => b.Id).ToList();
        DialogResult = true;
    }

    private void RefreshAvailable()
    {
        var used = _strip.Where(b => !b.IsBlank).Select(b => b.Id).ToHashSet();
        var selected = AvailableList.SelectedIndex;
        AvailableList.ItemsSource = _all.Where(b => !used.Contains(b.Id)).ToList();
        AvailableList.SelectedIndex = Math.Min(Math.Max(selected, 0), AvailableList.Items.Count - 1);
        ErrorText.Text = "";
    }

    private int InsertIndex => StripList.SelectedIndex < 0 ? _strip.Count : StripList.SelectedIndex + 1;

    private void AddButton_Click(object sender, RoutedEventArgs e) => AddSelected();

    private void AddSelected()
    {
        if (AvailableList.SelectedItem is not ToolStripButton button)
        {
            ErrorText.Text = "Select a button in the list first.";
            return;
        }
        var index = InsertIndex;
        _strip.Insert(index, button);
        StripList.SelectedIndex = index;
        RefreshAvailable();
    }

    private void RemoveButton_Click(object sender, RoutedEventArgs e)
    {
        if (StripList.SelectedItem is not ToolStripButton)
        {
            ErrorText.Text = "Click a tool strip button at the top first.";
            return;
        }
        var index = StripList.SelectedIndex;
        _strip.RemoveAt(index);
        StripList.SelectedIndex = Math.Min(index, _strip.Count - 1);
        RefreshAvailable();
    }

    private void MoveLeft_Click(object sender, RoutedEventArgs e) => Move(-1);
    private void MoveRight_Click(object sender, RoutedEventArgs e) => Move(+1);

    private void Move(int step)
    {
        var index = StripList.SelectedIndex;
        if (index < 0)
        {
            ErrorText.Text = "Click a tool strip button at the top first.";
            return;
        }
        var target = index + step;
        if (target < 0 || target >= _strip.Count) return;
        _strip.Move(index, target);
        StripList.SelectedIndex = target;
    }

    private void AddBlank_Click(object sender, RoutedEventArgs e)
    {
        var index = InsertIndex;
        _strip.Insert(index, ToolStripButton.Blank());
        StripList.SelectedIndex = index;
    }

    private void Reset_Click(object sender, RoutedEventArgs e)
    {
        var byId = _all.ToDictionary(b => b.Id);
        _strip.Clear();
        foreach (var id in _defaults)
            _strip.Add(id == ToolStripButton.BlankId ? ToolStripButton.Blank() : byId[id]);
        RefreshAvailable();
    }

    private void Copy_Click(object sender, RoutedEventArgs e) =>
        ErrorText.Text = LoginBox.Text.Trim().Length == 0
            ? "Enter the login to copy from."
            : "Copying another login's layout is not built yet (there is one login in this build).";

    private void StripList_SelectionChanged(object sender, SelectionChangedEventArgs e) => ErrorText.Text = "";

    private void AvailableList_MouseDoubleClick(object sender, MouseButtonEventArgs e) => AddSelected();

    private void AvailableList_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        e.Handled = true;
        AddSelected();
    }
}
