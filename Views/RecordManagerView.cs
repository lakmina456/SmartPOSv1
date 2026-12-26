using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>Kind of a manager grid column.</summary>
public enum CellKind { Text, Number, Center }

/// <summary>
/// The shared frame of the Set-Up manager pages of folders 09 to 13 (Transfer Stock 0074, Warehouse Management 0076,
/// Manage Cash Register 0081, Customers 0084, Suppliers 0087, Make Payments 0089, Business Locations 0091, Employees
/// 0094). Every one of them has the same parts, measured on those screenshots:
/// - a strip of 40 px tiles (groups split by a 23 px gap) with the blue "?" tile at the right, and on some pages a
///   second strip under it;
/// - one or two rows of filter check boxes / radio buttons at the top left, and the search box with Search, "!" (show
///   all) and "->" (next match) at the right;
/// - the list in 22 px bold Verdana, white and steel-blue rows, the selected row dark blue with white text, long
///   values wrapping to the next line;
/// - "Total Records : n" centred under the list.
/// The same page shows in the Set-Up window and, inside a <see cref="ManagerHostWindow"/>, as a picker with OK and
/// Cancel. Keys: Insert add, Enter view (picker: OK), Delete delete, Ctrl+F search box, F3 next match.
/// Built in code, so it has no XAML file.
/// </summary>
public abstract class RecordManagerView : UserControl, ISetUpPage, IManagerView
{
    private readonly double _lineHeight;
    private readonly List<(Button Tile, Func<object?, bool> Enabled)> _rowTiles = [];
    private List<object> _rows = [];
    private AutoGrid? _auto;
    private int? _headerHeight;
    private IReadOnlyList<AutoColumn> _autoColumns = [];
    private string _searchText = "";

    /// <param name="lineHeight">Height of one text line in a row, as measured on the page's screenshot.</param>
    protected RecordManagerView(StoreData store, bool isPicker, int lines = 2, double lineHeight = 29)
    {
        _lineHeight = lineHeight;
        Store = store;
        IsPicker = isPicker;
        Lines = lines;
        FontFamily = (FontFamily)FindResource("UiFont");
        FontSize = 11;
        Background = Brushes.White;
        Focusable = true;

        // ----- tool strips -----
        var help = new Button { ToolTip = "Shortcut keys" };
        help.SetResourceReference(StyleProperty, "HelpTile");
        help.Click += (_, _) => MessageWindow.ShowInfo(Owner, Title, HelpText);
        var strip1 = new DockPanel { Height = 40, Margin = new Thickness(2, 6, 6, 0) };
        DockPanel.SetDock(help, Dock.Right);
        strip1.Children.Add(help);
        ToolRow = new StackPanel { Orientation = Orientation.Horizontal };
        strip1.Children.Add(ToolRow);
        ToolRow2 = new StackPanel { Orientation = Orientation.Horizontal, Height = 40, Margin = new Thickness(2, 4, 6, 0), Visibility = Visibility.Collapsed };

        // ----- filters and search -----
        FilterPanel = new StackPanel { Margin = new Thickness(4, 4, 0, 0) };
        SearchBox = new TextBox { Width = 120, ToolTip = "Search (Ctrl+F)" };
        SearchBox.SetResourceReference(StyleProperty, "FormBox");
        SearchBox.KeyDown += (_, e) =>
        {
            if (e.Key != Key.Enter) return;
            e.Handled = true;
            Search();
        };
        var search = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Bottom, Height = 20, Margin = new Thickness(0, 0, 6, 2) };
        search.Children.Add(SearchBox);
        search.Children.Add(WinButton("Search", 63, "Search", (_, _) => Search()));
        search.Children.Add(WinButton("!", 17, "Show all (clear the search)", (_, _) => ResetAll()));
        search.Children.Add(WinButton("->", 21, "Next match (F3)", (_, _) => NextMatch()));
        FilterArea = new Grid { MinHeight = 46 };
        FilterArea.Children.Add(FilterPanel);
        FilterArea.Children.Add(search);

        // ----- list -----
        Grid = new DataGrid
        {
            FontSize = 22,
            ColumnHeaderHeight = double.NaN, // as high as the wrapped captions need
            RowHeight = lines * _lineHeight + 3,
            CanUserResizeColumns = true,
            CanUserSortColumns = true,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Visible,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            Margin = new Thickness(0, 4, 4, 0),
        };
        Grid.SetResourceReference(StyleProperty, "HdListGrid");
        Grid.ColumnHeaderStyle = new Style(typeof(System.Windows.Controls.Primitives.DataGridColumnHeader), (Style)FindResource("HdGridHeader"))
        {
            Setters = { new Setter(MinHeightProperty, 30d) },
        };
        Grid.MouseDoubleClick += (_, e) =>
        {
            if (e.OriginalSource is DependencyObject d && FindParent<DataGridRow>(d) is null) return;
            OpenSelected();
        };
        Grid.PreviewKeyDown += Grid_PreviewKeyDown;
        Grid.SelectionChanged += (_, _) => { UpdateTiles(); SelectionChanged(); };

        RecordsText = new TextBlock { HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 4, 0, 6) };

        Body = new DockPanel();
        DockPanel.SetDock(RecordsText, Dock.Bottom);
        Body.Children.Add(RecordsText);
        Body.Children.Add(Grid);

        // The optional left pane (Customer Group, 11_Customers/0084) runs beside both the filters and the list.
        LeftPane = new Border { Visibility = Visibility.Collapsed, BorderThickness = new Thickness(1), Margin = new Thickness(2, 0, 4, 4) };
        LeftPane.SetResourceReference(Border.BorderBrushProperty, "PanelBorderBrush");
        var main = new DockPanel();
        DockPanel.SetDock(FilterArea, Dock.Top);
        main.Children.Add(FilterArea);
        main.Children.Add(Body);

        var root = new DockPanel();
        foreach (var top in new FrameworkElement[] { strip1, ToolRow2 })
        {
            DockPanel.SetDock(top, Dock.Top);
            root.Children.Add(top);
        }
        DockPanel.SetDock(LeftPane, Dock.Left);
        root.Children.Add(LeftPane);
        root.Children.Add(main);
        Content = root;

        PreviewKeyDown += View_PreviewKeyDown;
        Loaded += (_, _) => FocusList();
    }

    protected StoreData Store { get; }
    protected ProductCatalog Catalog => Store.Catalog;

    /// <summary>The billing screen's register: new records default to its business location.</summary>
    public CashRegisterInfo? Register { get; set; }
    protected BusinessLocation CurrentLocation => Register?.Location ?? Store.Locations[0];
    protected bool IsPicker { get; }
    protected int Lines { get; }
    protected Window Owner => Window.GetWindow(this)!;
    protected StackPanel ToolRow { get; }
    protected StackPanel ToolRow2 { get; }
    protected StackPanel FilterPanel { get; }
    protected Grid FilterArea { get; }
    protected DockPanel Body { get; }
    /// <summary>Left pane beside the filters and the list; collapsed until a page fills it.</summary>
    protected Border LeftPane { get; }
    protected DataGrid Grid { get; }
    protected TextBox SearchBox { get; }
    protected TextBlock RecordsText { get; }
    protected object? Selected => Grid.SelectedItem;
    protected IReadOnlyList<object> Rows => _rows;
    protected string SearchTerm => _searchText;

    /// <summary>The page's caption (Set-Up title bar, message box titles).</summary>
    protected abstract string Title { get; }

    /// <summary>Text of the "?" tile.</summary>
    protected virtual string HelpText =>
        IsPicker ? "Enter / F8 : OK\nEsc : Cancel\nInsert : Add\nDelete : Delete\nCtrl+F : Search\nF3 : Next match"
                 : "Insert : Add\nEnter : View\nDelete : Delete\nCtrl+F : Search\nF3 : Next match";

    public event EventHandler? PickRequested;

    // ================= Building =================

    /// <summary>A 40 px tile. needsRow: disabled while nothing is selected (or while enabled says so).</summary>
    protected Button AddTile(string icon, string toolTip, RoutedEventHandler? click = null, bool needsRow = false,
        Func<object?, bool>? enabled = null, int strip = 1)
    {
        var tile = new Button
        {
            Content = $"/Assets/Toolbar/{icon}.png",
            Tag = $"/Assets/Toolbar/{icon}_off.png",
            ToolTip = toolTip,
        };
        tile.SetResourceReference(StyleProperty, "WindowToolTile");
        System.Windows.Automation.AutomationProperties.SetName(tile, toolTip);
        tile.Click += click ?? NotBuilt_Click;
        if (strip == 2) ToolRow2.Visibility = Visibility.Visible;
        (strip == 2 ? ToolRow2 : ToolRow).Children.Add(tile);
        if (needsRow || enabled is not null) _rowTiles.Add((tile, enabled ?? (row => row is not null)));
        return tile;
    }

    protected void AddGap(int strip = 1) => (strip == 2 ? ToolRow2 : ToolRow).Children.Add(new Rectangle { Width = 23 });

    protected StackPanel AddFilterRow()
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal, Height = 20 };
        FilterPanel.Children.Add(row);
        return row;
    }

    protected CheckBox AddCheck(StackPanel row, string text, bool isChecked = false, double left = 0, double width = double.NaN)
    {
        var check = new CheckBox { Content = text, IsChecked = isChecked, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(left, 0, 8, 0), Width = width };
        check.Click += (_, _) => FilterChanged();
        row.Children.Add(check);
        return check;
    }

    protected RadioButton AddRadio(StackPanel row, string group, string text, bool isChecked = false, double left = 0, double width = double.NaN)
    {
        var radio = new RadioButton { Content = text, GroupName = $"{GetType().Name}.{group}", IsChecked = isChecked, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(left, 0, 8, 0), Width = width };
        radio.Click += (_, _) => FilterChanged();
        row.Children.Add(radio);
        return radio;
    }

    protected TextBox AddNumberBox(StackPanel row, string text, double width = 36, string suffix = "")
    {
        var box = new TextBox { Text = text, Width = width, Height = 18, HorizontalContentAlignment = HorizontalAlignment.Right };
        box.SetResourceReference(StyleProperty, "FormBox");
        box.KeyDown += (_, e) => { if (e.Key == Key.Enter) { e.Handled = true; FilterChanged(); } };
        box.LostFocus += (_, _) => FilterChanged();
        row.Children.Add(box);
        if (suffix.Length > 0) row.Children.Add(new TextBlock { Text = suffix, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(4, 0, 8, 0) });
        return box;
    }

    protected void AddLabel(StackPanel row, string text, bool bold = false, double left = 0) =>
        row.Children.Add(new TextBlock { Text = text, FontWeight = bold ? FontWeights.Bold : FontWeights.Normal, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(left, 0, 5, 0) });

    protected DateTimeBox AddDate(StackPanel row, DateTime? date, double width = 104)
    {
        var picker = new DateTimeBox { SelectedDate = date, Width = width, SelectedDateFormat = DatePickerFormat.Short };
        picker.SetResourceReference(StyleProperty, "HdDatePicker");
        picker.SelectedDateChanged += (_, _) => { if (IsLoaded) FilterChanged(); };
        row.Children.Add(picker);
        return picker;
    }

    /// <summary>A list column. Long values wrap over up to <see cref="Lines"/> lines, as in the reference.</summary>
    protected DataGridTextColumn AddColumn(string header, string path, double width, CellKind kind = CellKind.Text,
        string? format = null, bool sortAscending = false)
    {
        var binding = new Binding(path);
        if (format is not null) binding.StringFormat = format;
        var style = new Style(typeof(TextBlock), (Style)FindResource(kind == CellKind.Number ? "WrapNumberCell" : "WrapCell"));
        style.Setters.Add(new Setter(TextBlock.LineHeightProperty, _lineHeight));
        style.Setters.Add(new Setter(TextBlock.MaxHeightProperty, Lines * _lineHeight));
        style.Setters.Add(new Setter(VerticalAlignmentProperty, VerticalAlignment.Center));
        if (kind == CellKind.Center) style.Setters.Add(new Setter(TextBlock.TextAlignmentProperty, TextAlignment.Center));
        var column = new DataGridTextColumn
        {
            Header = header,
            Binding = binding,
            Width = width,
            SortMemberPath = path,
            ElementStyle = style,
        };
        // An amount cut at the front reads as another amount, so its column grows to the widest one.
        if (kind == CellKind.Number) (column.MinWidth, column.Width) = (width, DataGridLength.SizeToCells);
        if (sortAscending) column.SortDirection = System.ComponentModel.ListSortDirection.Ascending;
        Grid.Columns.Add(column);
        return column;
    }

    /// <summary>Columns sized to their content like the original's auto-size grid (<see cref="AutoGrid"/>), in its frame.
    /// Use it in place of <see cref="AddColumn"/>.</summary>
    protected void UseAutoColumns(params AutoColumn[] columns) => UseAutoColumns(GridAutoSize.CellPoints, null, columns);

    /// <param name="headerHeight">Header height, or null to size it to the wrapped header text.</param>
    protected void UseAutoColumns(float cellPoints, int? headerHeight, params AutoColumn[] columns)
    {
        _headerHeight = headerHeight;
        _autoColumns = columns;
        _auto = new AutoGrid(Grid, cellPoints);
        var frame = new ContentControl { Margin = Grid.Margin };
        frame.SetResourceReference(StyleProperty, "GridFrame");
        Body.Children.Remove(Grid);
        Grid.Margin = new Thickness(0);
        Grid.BorderThickness = new Thickness(0);
        frame.Content = Grid;
        Body.Children.Add(frame);
    }

    /// <summary>The Image column of Customers (0084), Suppliers (0087) and Employees (0094).</summary>
    protected DataGridTemplateColumn AddImageColumn(string path, double width = 66)
    {
        var image = new FrameworkElementFactory(typeof(Image));
        image.SetBinding(Image.SourceProperty, new Binding(path));
        image.SetValue(Image.StretchProperty, Stretch.Uniform);
        image.SetValue(HeightProperty, Lines * _lineHeight - 2);
        image.SetValue(RenderOptions.BitmapScalingModeProperty, BitmapScalingMode.HighQuality);
        var column = new DataGridTemplateColumn { Header = "Image", Width = width, CellTemplate = new DataTemplate { VisualTree = image } };
        Grid.Columns.Add(column);
        return column;
    }

    // ================= Data =================

    /// <summary>The rows the filters allow (before the search box).</summary>
    protected abstract IEnumerable<object> LoadRows();

    /// <summary>Text the search box looks in.</summary>
    protected abstract string SearchTextOf(object row);

    /// <summary>Enter / double-click outside picker mode (normally View).</summary>
    protected virtual void Open(object row) { }

    /// <summary>Why the row cannot be picked (inactive, disabled), or null.</summary>
    protected virtual string? CannotPick(object row) => null;

    protected virtual void Add() { }
    protected virtual void Delete(object row) { }
    protected virtual void SelectionChanged() { }

    /// <summary>"!" also puts the filters back to how the page opened.</summary>
    protected virtual void ResetFilters() { }

    /// <summary>The rows to show out of all that match, for a list with pages.</summary>
    protected virtual IReadOnlyList<object> PageOf(IReadOnlyList<object> rows) => rows;

    /// <summary>Records counted in "Total Records" (Manage Stock leaves out its "All" row, the others count all).</summary>
    protected virtual int CountOf(IReadOnlyList<object> rows) => rows.Count;

    /// <summary>Text under the list; the Report Manager shows "Showing \"27\" Records" for a page (14_Reports/0097).</summary>
    protected virtual string RecordsCaption(int count) => $"Total Records : {count}";

    public virtual void Refresh() => Reload(Selected);

    public void Reload(object? keep = null)
    {
        var rows = LoadRows();
        if (_searchText.Length > 0) rows = rows.Where(r => SearchTextOf(r).Contains(_searchText, StringComparison.OrdinalIgnoreCase));
        _rows = [.. PageOf(rows.ToList())];
        if (_auto is not null) _auto.Show(_autoColumns, _rows, _headerHeight);
        else Grid.ItemsSource = _rows;
        Grid.SelectedItem = keep is not null && _rows.Contains(keep) ? keep : _rows.FirstOrDefault();
        RecordsText.Text = RecordsCaption(CountOf(_rows));
        UpdateTiles();
    }

    /// <summary>Selects a row by a test (pickers open on the current value).</summary>
    protected void SelectWhere(Func<object, bool> test)
    {
        if (_rows.FirstOrDefault(test) is { } row) Grid.SelectedItem = row;
    }

    protected virtual void FilterChanged() => Reload(Selected);

    protected void UpdateTiles()
    {
        foreach (var (tile, enabled) in _rowTiles) tile.IsEnabled = enabled(Selected);
    }

    public void FocusList()
    {
        Grid.Focus();
        if (Grid.SelectedItem is null || Grid.Columns.Count == 0) return;
        Grid.ScrollIntoView(Grid.SelectedItem);
        Grid.CurrentCell = new DataGridCellInfo(Grid.SelectedItem, Grid.Columns.First(c => c.Visibility == Visibility.Visible));
    }

    public bool TryPick()
    {
        if (Selected is not { } row)
        {
            MessageWindow.ShowInfo(Owner, Title, "There is nothing to pick.");
            return false;
        }
        if (CannotPick(row) is { } reason)
        {
            MessageWindow.ShowWarning(Owner, Title, reason);
            return false;
        }
        return true;
    }

    private void OpenSelected()
    {
        if (Selected is not { } row) return;
        if (IsPicker) PickRequested?.Invoke(this, EventArgs.Empty);
        else Open(row);
    }

    // ================= Search =================

    private void Search()
    {
        _searchText = SearchBox.Text.Trim();
        Reload();
        FocusList();
    }

    private void ResetAll()
    {
        SearchBox.Text = _searchText = "";
        ResetFilters();
        Reload();
        FocusList();
    }

    private void NextMatch()
    {
        var text = SearchBox.Text.Trim();
        if (text.Length == 0 || _rows.Count == 0) return;
        var start = Selected is { } current ? _rows.IndexOf(current) : -1;
        for (var i = 1; i <= _rows.Count; i++)
        {
            var row = _rows[(start + i) % _rows.Count];
            if (!SearchTextOf(row).Contains(text, StringComparison.OrdinalIgnoreCase)) continue;
            Grid.SelectedItem = row;
            FocusList();
            return;
        }
        MessageWindow.ShowInfo(Owner, Title, $"Nothing matches \"{text}\".");
    }

    // ================= Keys =================

    private void Grid_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && Keyboard.Modifiers == ModifierKeys.None)
        {
            OpenSelected();
            e.Handled = true;
        }
        else if (e.Key == Key.Delete && Selected is { } row)
        {
            Delete(row);
            e.Handled = true;
        }
    }

    private void View_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.F && Keyboard.Modifiers == ModifierKeys.Control)
        {
            SearchBox.Focus();
            SearchBox.SelectAll();
            e.Handled = true;
        }
        else if (e.Key == Key.F3 && Keyboard.Modifiers == ModifierKeys.None)
        {
            NextMatch();
            e.Handled = true;
        }
        else if (e.Key == Key.Insert && Keyboard.Modifiers == ModifierKeys.None && e.OriginalSource is not TextBox)
        {
            Add();
            e.Handled = true;
        }
    }

    // ================= Helpers =================

    protected void NotBuilt_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(Owner, Title, $"{(sender as FrameworkElement)?.ToolTip} is not built yet.");

    protected void ShowList(string title, string heading, IReadOnlyList<ReportColumn> columns, IList rows) =>
        new ListReportWindow(title, heading, columns, rows) { Owner = Owner }.ShowDialog();

    private static Button WinButton(string text, double width, string toolTip, RoutedEventHandler click)
    {
        var button = new Button { Content = text, Width = width, Margin = new Thickness(4, 0, 0, 0), ToolTip = toolTip };
        button.SetResourceReference(StyleProperty, "WinButton");
        button.Click += click;
        return button;
    }

    protected static T? FindParent<T>(DependencyObject child) where T : DependencyObject
    {
        for (var d = child; d is not null; d = d is Visual or System.Windows.Media.Media3D.Visual3D ? VisualTreeHelper.GetParent(d) : LogicalTreeHelper.GetParent(d))
            if (d is T found) return found;
        return null;
    }
}
