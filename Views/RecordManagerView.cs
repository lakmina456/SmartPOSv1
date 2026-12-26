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
public enum CellKind { Text, Number }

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
    private readonly List<(Button Tile, Func<object?, bool> Enabled)> _rowTiles = [];
    private List<object> _rows = [];
    private readonly AutoGrid _auto;
    private readonly List<AutoColumn> _columns = [];
    private bool _showImages = true;
    private TextBlock? _next;
    private int _pageSize, _pages = 1;
    private bool _more;
    private string _searchText = "";

    /// <param name="cellPoints">Cell font; the original uses a smaller one in its small list windows.</param>
    protected RecordManagerView(StoreData store, bool isPicker, float cellPoints = GridAutoSize.CellPoints)
    {
        Store = store;
        IsPicker = isPicker;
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
            CanUserResizeColumns = true,
            CanUserSortColumns = true,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Visible,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            BorderThickness = new Thickness(0),
        };
        Grid.SetResourceReference(StyleProperty, "HdListGrid");
        _auto = new AutoGrid(Grid, cellPoints);
        var frame = new ContentControl { Content = Grid, Margin = new Thickness(0, 4, 4, 0) };
        frame.SetResourceReference(StyleProperty, "GridFrame");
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
        Body.Children.Add(frame);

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
    protected Window Owner => Window.GetWindow(this)!;
    protected StackPanel ToolRow { get; }
    protected StackPanel ToolRow2 { get; }
    protected StackPanel FilterPanel { get; }
    protected Grid FilterArea { get; }
    protected DockPanel Body { get; }
    /// <summary>Lays the page out as Stock Transactions (0150): the filters over the full width, the left pane and the tiles under them.</summary>
    protected void PutFiltersOnTop()
    {
        var strip = (DockPanel)ToolRow.Parent;
        FilterArea.Children.Remove(FilterPanel);
        strip.Children.Remove(ToolRow);
        strip.Height = double.NaN;
        foreach (FrameworkElement help in strip.Children) help.VerticalAlignment = VerticalAlignment.Top;
        strip.Children.Add(FilterPanel);
        ToolRow.Margin = new Thickness(2, 4, 0, 0);
        DockPanel.SetDock(ToolRow, Dock.Top);
        ((DockPanel)FilterArea.Parent).Children.Insert(0, ToolRow);
        FilterArea.MinHeight = 32;
    }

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

    /// <summary>
    /// A 40 px tile. needsRow: disabled while nothing is selected (or while enabled says so). right: the functionality it needs;
    /// a login that may not use it does not see the tile.
    /// </summary>
    protected Button AddTile(string icon, string toolTip, RoutedEventHandler? click = null, bool needsRow = false,
        Func<object?, bool>? enabled = null, int strip = 1, string right = "")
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
        Access.SetRight(tile, right);
        if (right.Length > 0 && !Store.May(right)) tile.Visibility = Visibility.Collapsed;
        if (strip == 2) ToolRow2.Visibility = Visibility.Visible;
        (strip == 2 ? ToolRow2 : ToolRow).Children.Add(tile);
        if (needsRow || enabled is not null) _rowTiles.Add((tile, enabled ?? (row => row is not null)));
        return tile;
    }

    private string _addRight = "", _openRight = "", _deleteRight = "";

    /// <summary>The functionalities behind Insert, Enter / double-click and Delete (Add, Open and Delete).</summary>
    protected void UseRights(string add = "", string open = "", string delete = "") => (_addRight, _openRight, _deleteRight) = (add, open, delete);

    private bool Allowed(string right) => right.Length == 0 || Access.Allows(Owner, Store, right);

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

    /// <summary>Header height, or null to size it to the wrapped header text.</summary>
    protected int? HeaderHeight { get; init; }

    /// <summary>A list column, sized to its content like the original's auto-size grid; the last one takes the free width.</summary>
    protected void AddColumn(string header, string path, CellKind kind = CellKind.Text, string? format = null,
        System.ComponentModel.ListSortDirection? sorted = null)
    {
        if (_columns.Count > 0) _columns[^1] = _columns[^1] with { Fill = false };
        _columns.Add(new(header, path, format, kind == CellKind.Number, Fill: true, Sorted: sorted));
    }

    /// <summary>Columns with their own size rules, in place of <see cref="AddColumn"/>.</summary>
    protected void UseAutoColumns(params AutoColumn[] columns) => _columns.AddRange(columns);

    /// <summary>The Image column of Customers (0084), Suppliers (0087) and Employees (0094): square cells.</summary>
    protected void AddImageColumn(string path, int size, bool shown = true)
    {
        _columns.Add(new("Image", path, FixedWidth: size, Sortable: false) { IsImage = true });
        _showImages = shown;
    }

    /// <summary>Shows or hides the Image column (Show Images).</summary>
    protected void ShowImages(bool show)
    {
        _showImages = show;
        Reload(Selected);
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

    /// <summary>
    /// Shows the list in steps of <paramref name="size"/> rows. While there is more, a bold "Next Page" adds the next step, above
    /// "Showing "25" Records" (0141, 0149, 0150, 0166, 0217); without more it is a plain list (Stock Transactions, E-129).
    /// </summary>
    protected void UsePages(int size)
    {
        _pageSize = size;
        var link = new System.Windows.Documents.Hyperlink(new System.Windows.Documents.Run("Next Page")) { FontWeight = FontWeights.Bold };
        link.Click += (_, _) => { _pages++; Reload(Selected); };
        _next = new TextBlock(link) { HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 4, 0, 0) };
        DockPanel.SetDock(_next, Dock.Bottom);
        Body.Children.Insert(Body.Children.IndexOf(RecordsText) + 1, _next);
    }

    /// <summary>The rows to show out of all that match, for a list with pages.</summary>
    protected virtual IReadOnlyList<object> PageOf(IReadOnlyList<object> rows)
    {
        if (_next is null) return rows;
        _more = rows.Count > _pageSize * _pages;
        _next.Visibility = _more ? Visibility.Visible : Visibility.Collapsed;
        return rows.Take(_pageSize * _pages).ToList();
    }

    /// <summary>Records counted in "Total Records" (Manage Stock leaves out its "All" row, the others count all).</summary>
    protected virtual int CountOf(IReadOnlyList<object> rows) => rows.Count;

    /// <summary>Text under the list; the Report Manager shows "Showing \"27\" Records" for a page (14_Reports/0097).</summary>
    protected virtual string RecordsCaption(int count) => _more ? $"Showing \"{count}\" Records" : $"Total Records : {count}";

    public virtual void Refresh() => Reload(Selected);

    public void Reload(object? keep = null)
    {
        if (_columns.Count == 0) return; // a side pane selects its first row while the page is still being built
        var rows = LoadRows();
        if (_searchText.Length > 0) rows = rows.Where(r => SearchTextOf(r).Contains(_searchText, StringComparison.OrdinalIgnoreCase));
        _rows = [.. PageOf(rows.ToList())];
        _auto.Show(_columns.Where(c => _showImages || !c.IsImage).ToList(), _rows, HeaderHeight);
        Grid.SelectedItem = keep is not null && _rows.Contains(keep) ? keep : _rows.FirstOrDefault();
        RecordsText.Text = RecordsCaption(CountOf(_rows));
        UpdateTiles();
    }

    /// <summary>Selects a row by a test (pickers open on the current value).</summary>
    protected void SelectWhere(Func<object, bool> test)
    {
        if (_rows.FirstOrDefault(test) is { } row) Grid.SelectedItem = row;
    }

    protected virtual void FilterChanged()
    {
        _pages = 1;
        Reload(Selected);
    }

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
        else if (Allowed(_openRight)) Open(row);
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
            if (Allowed(_deleteRight)) Delete(row);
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
            if (Allowed(_addRight)) Add();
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
