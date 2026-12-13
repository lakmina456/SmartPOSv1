using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;

namespace SmartPOSv1.Views;

/// <summary>
/// Plain list picker for the item form's "..." buttons that no screenshot opens (measuring units, brands, types).
/// It copies the picker look of 07_Items/0055: a search row at the right, the list, "Total Records : n", OK / Cancel.
/// Double-click or F8 picks the selected row. Built in code, so it has no XAML file.
/// </summary>
public sealed class PickerWindow : DialogBase
{
    private readonly IList _rows;
    private readonly Func<object, string> _nameOf;
    private readonly Func<object, string> _searchOf;
    private readonly DataGrid _grid;
    private readonly TextBox _search;
    private readonly TextBlock _records;
    private readonly string? _emptySelectionMessage;

    /// <param name="searchOf">Text the Search box matches against; defaults to the picked name.</param>
    /// <param name="emptySelectionMessage">When set, OK with no row shows Information with this body (Manage Document Note).</param>
    public PickerWindow(string title, IReadOnlyList<ReportColumn> columns, IList rows, Func<object, string> nameOf, string? current,
        Func<object, string>? searchOf = null, string? emptySelectionMessage = null)
    {
        _searchOf = searchOf ?? nameOf;
        _emptySelectionMessage = emptySelectionMessage;
        Title = title;
        SizeToContent = SizeToContent.Manual;
        Width = Math.Max(360, columns.Sum(c => c.Width) + 40);
        Height = 420;
        _rows = rows;
        _nameOf = nameOf;

        _search = new TextBox { Width = 121, Height = 20, VerticalContentAlignment = VerticalAlignment.Center };
        _search.KeyDown += (_, e) => { if (e.Key == Key.Enter) { e.Handled = true; Filter(); } };
        var searchButton = new Button { Content = "Search", Width = 63, Height = 20, Margin = new Thickness(4, 0, 0, 0) };
        searchButton.SetResourceReference(StyleProperty, "PlainButton");
        searchButton.Click += (_, _) => Filter();
        var searchRow = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 0, 0, 4) };
        searchRow.Children.Add(_search);
        searchRow.Children.Add(searchButton);

        _grid = new DataGrid { FontSize = 13, RowHeight = 24, ColumnHeaderHeight = 30 };
        _grid.SetResourceReference(StyleProperty, "HdListGrid");
        foreach (var c in columns)
            _grid.Columns.Add(new DataGridTextColumn
            {
                Header = c.Header,
                Width = c.Width,
                Binding = new Binding(c.Path) { StringFormat = c.Format },
                ElementStyle = (Style)FindResource(c.IsNumber ? "NumberCell" : "TextCell"),
            });
        _grid.MouseDoubleClick += (_, _) => Accept();

        _records = new TextBlock { HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
        var ok = new Button { Content = "OK", MinWidth = 64 };
        ok.SetResourceReference(StyleProperty, "DialogButton");
        ok.Click += Accept_Click;
        var cancel = new Button { Content = "Cancel", MinWidth = 64, IsCancel = true };
        cancel.SetResourceReference(StyleProperty, "DialogButton");
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        buttons.Children.Add(ok);
        buttons.Children.Add(cancel);
        var footer = new Grid { Margin = new Thickness(0, 6, 0, 0) };
        footer.Children.Add(_records);
        footer.Children.Add(buttons);

        var root = new DockPanel { Margin = new Thickness(6) };
        DockPanel.SetDock(searchRow, Dock.Top);
        DockPanel.SetDock(footer, Dock.Bottom);
        root.Children.Add(searchRow);
        root.Children.Add(footer);
        root.Children.Add(_grid);
        Content = root;

        Show(rows.Cast<object>().ToList());
        if (current is { Length: > 0 })
            _grid.SelectedItem = rows.Cast<object>().FirstOrDefault(r => nameOf(r).Equals(current.Trim(), StringComparison.OrdinalIgnoreCase)) ?? _grid.SelectedItem;
        Loaded += (_, _) => FocusGrid(_grid);
    }

    /// <summary>Name of the picked row after OK.</summary>
    public string? SelectedName { get; private set; }

    private void Show(IReadOnlyList<object> rows)
    {
        _grid.ItemsSource = rows;
        _grid.SelectedIndex = rows.Count > 0 ? 0 : -1;
        _records.Text = $"Total Records : {rows.Count}";
    }

    private void Filter()
    {
        var q = _search.Text.Trim();
        Show(_rows.Cast<object>().Where(r => q.Length == 0 || _searchOf(r).Contains(q, StringComparison.OrdinalIgnoreCase)).ToList());
    }

    protected override void Accept()
    {
        if (_grid.SelectedItem is not { } row)
        {
            if (_emptySelectionMessage is { Length: > 0 })
                MessageWindow.ShowInfo(this, "Information", _emptySelectionMessage);
            return;
        }
        SelectedName = _nameOf(row);
        DialogResult = true;
    }
}
