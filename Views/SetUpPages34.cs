using System.IO;
using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Media;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

// Set-Up pages 3 and 4 (18_SetUp_Page3, 20_SetUp_Page4) pages worked out from the store's own data: Tax Management
// 0159, Daily Sales 0165, Profit & Loss 0166, Balance Sheet 0213/0214, Collections 0215, Price Lists 0217 and
// Graph 0221. All built in code (no XAML).

/// <summary>The left pane of a two-pane page: a bold header, an optional search row, a list and its record count.</summary>
public sealed class SidePane
{
    public DockPanel Root { get; } = new();
    public DataGrid Grid { get; } = new() { HeadersVisibility = DataGridHeadersVisibility.Column };
    public TextBlock Count { get; } = new() { HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 4, 0, 6) };
    public StackPanel Tiles { get; } = new() { Orientation = Orientation.Horizontal, Margin = new Thickness(2) };
    public TextBox? Search { get; }
    private readonly AutoGrid _auto;
    private readonly List<AutoColumn> _columns = [];
    private IList _all = Array.Empty<object>();
    private Func<object, string>? _searchText;

    public SidePane(string header, bool search, bool tiles = false, float cellPoints = GridAutoSize.CellPoints)
    {
        _auto = new AutoGrid(Grid, cellPoints);
        Grid.SetResourceReference(FrameworkElement.StyleProperty, "HdListGrid");
        var title = new TextBlock { Text = header, FontWeight = FontWeights.Bold, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 3, 0, 6) };
        DockPanel.SetDock(title, Dock.Top);
        Root.Children.Add(title);
        if (tiles)
        {
            DockPanel.SetDock(Tiles, Dock.Top);
            Root.Children.Add(Tiles);
        }
        if (search)
        {
            Search = new TextBox { Width = 90, Height = 18 };
            Search.SetResourceReference(FrameworkElement.StyleProperty, "FormBox");
            Search.KeyDown += (_, e) => { if (e.Key == System.Windows.Input.Key.Enter) Filter(); };
            var row = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(4, 0, 4, 4) };
            row.Children.Add(Search);
            foreach (var (text, width, clear) in new[] { ("Search", 44.0, false), ("!", 14.0, true) })
            {
                var b = new Button { Content = text, Width = width, Margin = new Thickness(3, 0, 0, 0) };
                b.SetResourceReference(FrameworkElement.StyleProperty, "WinButton");
                b.Click += (_, _) => { if (clear) Search.Text = ""; Filter(); };
                row.Children.Add(b);
            }
            DockPanel.SetDock(row, Dock.Top);
            Root.Children.Add(row);
        }
        DockPanel.SetDock(Count, Dock.Bottom);
        Root.Children.Add(Count);
        Root.Children.Add(Grid);
    }

    /// <summary>A list column, sized to its content (or <paramref name="fixedWidth"/>); the last one without a fixed width takes the free width.</summary>
    public void Column(string header, string path, int? fixedWidth = null)
    {
        if (_columns.Count > 0) _columns[^1] = _columns[^1] with { Fill = false };
        _columns.Add(new(header, path, FixedWidth: fixedWidth, Fill: fixedWidth is null));
    }

    public Button Tile(string icon, string tip, RoutedEventHandler click)
    {
        var tile = FormBits.Tile(icon, tip, click);
        Tiles.Children.Add(tile);
        return tile;
    }

    /// <summary>Shows the rows, keeps the selected one where it can, and sets "Total Records : n".</summary>
    public void Show(IList rows, Func<object, string>? searchText = null)
    {
        _all = rows;
        _searchText = searchText;
        Filter();
    }

    private void Filter()
    {
        var keep = Grid.SelectedItem;
        var term = Search?.Text.Trim() ?? "";
        var rows = _all.Cast<object>().Where(r => term.Length == 0 || _searchText is null || _searchText(r).Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
        _auto.Show(_columns, rows, null);
        Grid.SelectedItem = keep is not null && rows.Contains(keep) ? keep : rows.FirstOrDefault();
        Count.Text = $"Total Records : {rows.Count}";
    }
}

/// <summary>Shared bits of the report pages: the "Select Business Location [...]" box and a green total.</summary>
internal static class PageBits
{
    public static (TextBox Box, Button Dots) LocationPicker(StackPanel row, StoreData store, Window? owner, Action changed, bool company = false)
    {
        row.Children.Add(new TextBlock { Text = company ? "Select Company" : "Select Business Location", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 5, 0) });
        var box = new TextBox { Width = 190, Height = 18, IsReadOnly = true };
        box.SetResourceReference(FrameworkElement.StyleProperty, "FormBox");
        row.Children.Add(box);
        var dots = FormBits.Dots((_, _) =>
        {
            var names = company
                ? store.Locations.Select(l => l.CompanyName).Concat(store.Table("companies").Select(c => c.Text("CompanyName"))).Where(n => n.Length > 0).Distinct().ToList()
                : store.Locations.Select(l => l.ShopName).ToList();
            var rows = names.Select(n => new NameRow(n)).ToList();
            var picker = new PickerWindow(company ? "Select Company" : "Select Business Location", [new ReportColumn(company ? "Company Name" : "Business Location Name", "Name", 260)],
                rows, r => ((NameRow)r).Name, box.Text) { Owner = owner ?? Window.GetWindow(box) };
            if (picker.ShowDialog() == true) { box.Text = picker.SelectedName ?? ""; changed(); }
        });
        dots.Margin = new Thickness(2, 0, 8, 0);
        row.Children.Add(dots);
        return (box, dots);
    }

    public static Button ViewDetails(StackPanel row, Action click)
    {
        var button = new Button { Content = "View Details", Width = 82, Margin = new Thickness(8, 0, 0, 0) };
        button.SetResourceReference(FrameworkElement.StyleProperty, "WinButton");
        button.Click += (_, _) => click();
        row.Children.Add(button);
        return button;
    }
}

// NameRow (one name in a picker) is declared in ItemFormWindow.xaml.cs.

// ===================================================================== Tax Management (0159)

/// <summary>A tax of the Taxes list of Tax Management: its default rate and this location's override.</summary>
public sealed record TaxOverrideRow(TaxDefinition Tax, decimal? Override)
{
    public string DisplayName => Tax.Name;
    public string DefaultValue => Tax.Percent.ToString("0.##");
    public string OverrideValue => Override?.ToString("0.##") ?? "";
}

/// <summary>
/// Tax Management (0159): "Business Locations" on the left (Business Location Name, Document Prefix), "Taxes" on the
/// right (Display Name, Default Value, Override Value). An override value is the rate a location uses in place of the
/// tax's default. Add opens the tax master (the earlier Tax Manager window); edit / view / delete work on the override.
/// </summary>
public sealed class TaxManagementView : RecordManagerView
{
    private readonly SidePane _locations = new("Business Locations", search: false);

    public TaxManagementView(StoreData store) : base(store, false)
    {
        UseRights(add: "Tax - Add", delete: "Tax - Edit");
        AddTile("im_add", "Add Tax (Insert)", (_, _) => Add(), right: "Tax - Add");
        AddTile("sim_edit", "Edit Override Value", (_, _) => { if (Selected is { } r) Edit((TaxOverrideRow)r); }, needsRow: true, right: "Tax - Edit");
        AddTile("sim_view", "View Tax (Enter)", (_, _) => { if (Selected is { } r) Open(r); }, needsRow: true);
        AddTile("sim_delete", "Remove Override Value (Delete)", (_, _) => { if (Selected is { } r) Delete(r); }, needsRow: true, right: "Tax - Edit");
        AddGap();
        AddTile("tx_sync", "Copy These Override Values To All Business Locations", (_, _) => CopyToAll(), right: "Tax - Edit");
        AddTile("tx_percent", "Clear All Override Values Of This Business Location", (_, _) => ClearAll(), right: "Tax - Edit");
        _locations.Column("Business Location Name", "ShopName");
        _locations.Column("Document Prefix", "DocumentPrefix");
        _locations.Grid.SelectionChanged += (_, _) => Reload();
        LeftPane.Width = 250;
        LeftPane.Child = _locations.Root;
        LeftPane.Visibility = Visibility.Visible;
        FilterPanel.Children.Add(new TextBlock { Text = "Taxes", FontWeight = FontWeights.Bold, HorizontalAlignment = HorizontalAlignment.Center });
        AddColumn("Display Name", "DisplayName");
        AddColumn("Default Value", "DefaultValue");
        AddColumn("Override Value", "OverrideValue");
        _locations.Show(store.Locations);
        Reload();
    }

    protected override string Title => "Tax Management";
    private BusinessLocation? Location => _locations.Grid.SelectedItem as BusinessLocation;
    private string Key(BusinessLocation l, TaxDefinition t) => $"{l.ShopName}|{t.Name}";

    protected override IEnumerable<object> LoadRows() => Location is not { } loc ? []
        : TaxCatalog.All.Select(t => new TaxOverrideRow(t, Store.TaxOverrides.TryGetValue(Key(loc, t), out var v) ? v : null));

    protected override string SearchTextOf(object row) => ((TaxOverrideRow)row).DisplayName;

    protected override void Add()
    {
        new TaxManagerWindow(Store, false) { Owner = Owner }.ShowDialog();
        Reload(Selected);
    }

    private void Edit(TaxOverrideRow row)
    {
        if (Location is not { } loc) return;
        var form = new DetailFormWindow("Edit Override Value",
        [
            new DetailSection(null, 0, new DetailField("loc", "Business Location", loc.ShopName) { ReadOnly = true },
                new DetailField("tax", "Display Name", row.DisplayName) { ReadOnly = true },
                new DetailField("def", "Default Value", row.DefaultValue) { ReadOnly = true },
                new DetailField("value", "Override Value", row.OverrideValue, DetailKind.Number) { Suffix = "%" }),
        ], validate: f => f.Text("value").Length > 0 && (f["value"].Number < 0 || f["value"].Number > 100) ? "Override Value must be between 0 and 100." : null) { Owner = Owner };
        if (form.ShowDialog() != true) return;
        if (form.Text("value").Length == 0) Store.TaxOverrides.Remove(Key(loc, row.Tax));
        else Store.TaxOverrides[Key(loc, row.Tax)] = form["value"].Number;
        Store.LogEvent("TAX_OVERRIDE", "Edit Tax Override", $"{loc.ShopName}: {row.DisplayName} = {(form.Text("value").Length == 0 ? "default" : form.Text("value"))}.");
        Reload();
        SelectWhere(o => ((TaxOverrideRow)o).Tax == row.Tax);
    }

    protected override void Open(object row)
    {
        var r = (TaxOverrideRow)row;
        new DetailFormWindow("View Tax",
        [
            new DetailSection(null, 0, new DetailField("tax", "Display Name", r.DisplayName), new DetailField("def", "Default Value", r.DefaultValue),
                new DetailField("value", "Override Value", r.OverrideValue), new DetailField("parts", "Taxes In Structure", string.Join(", ", r.Tax.Parts))),
        ], readOnly: true) { Owner = Owner }.ShowDialog();
    }

    protected override void Delete(object row)
    {
        var r = (TaxOverrideRow)row;
        if (Location is not { } loc) return;
        if (r.Override is null) { MessageWindow.ShowInfo(Owner, "Information", "This tax has no override value at this business location."); return; }
        Store.TaxOverrides.Remove(Key(loc, r.Tax));
        Reload();
    }

    private void CopyToAll()
    {
        if (Location is not { } loc) return;
        foreach (var other in Store.Locations.Where(l => l != loc))
            foreach (var tax in TaxCatalog.All)
            {
                if (Store.TaxOverrides.TryGetValue(Key(loc, tax), out var v)) Store.TaxOverrides[Key(other, tax)] = v;
                else Store.TaxOverrides.Remove(Key(other, tax));
            }
        MessageWindow.ShowInfo(Owner, "Information", $"The override values of {loc.ShopName} now apply at every business location.");
    }

    private void ClearAll()
    {
        if (Location is not { } loc) return;
        foreach (var tax in TaxCatalog.All) Store.TaxOverrides.Remove(Key(loc, tax));
        Reload();
    }
}

// ===================================================================== Daily Sales (0165)

/// <summary>
/// Daily Sales (0165): item-wise sales of a business location: Select Business Location [...], Time Range, From, To,
/// View Details and the green "Total Amount". Without Time Range the page shows today; with it, From to To.
/// </summary>
public sealed class DailySalesView : RecordManagerView
{
    private readonly TextBox _location;
    private readonly CheckBox _range;
    private readonly DateTimeBox _from, _to;
    private readonly TextBlock _total;

    public DailySalesView(StoreData store) : base(store, false)
    {
        AddTile("rp_excel", "Export To Excel", (_, _) => Export());
        AddTile("sim_print", "Print", null);
        AddGap();
        AddTile("refresh", "Refresh", (_, _) => Reload(Selected));
        AddGap();
        AddTile("st_drill_down", "Daily Sales Drill Down", (_, _) => OpenDrillDown());
        var row = AddFilterRow();
        (_location, _) = PageBits.LocationPicker(row, store, null, () => Reload());
        row = AddFilterRow();
        _range = AddCheck(row, "Time Range", left: 14);
        AddLabel(row, "From :", bold: true);
        _from = AddDate(row, DateTime.Today, 150);
        AddLabel(row, "To :", bold: true, left: 14);
        _to = AddDate(row, DateTime.Today, 150);
        DateTimeBox.BindRange(_range, _from, _to);
        PageBits.ViewDetails(row, () => Reload());
        row = AddFilterRow();
        AddLabel(row, "Total Amount :", left: 22);
        _total = new TextBlock { Foreground = new SolidColorBrush(Color.FromRgb(0x1E, 0x8B, 0x22)), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(6, 0, 0, 0) };
        row.Children.Add(_total);
        UseAutoColumns(
            new AutoColumn("Barcode", "Barcode"),
            new AutoColumn("Item Name", "ItemName", HeaderOnly: true),
            new AutoColumn("Search Code", "SearchCode"),
            new AutoColumn("Category", "Category"),
            new AutoColumn("Sales Quantity", "SalesQuantity", "0.###"),
            new AutoColumn("Sales Amount", "SalesAmount", "N2", Number: true),
            new AutoColumn("Return Quantity", "ReturnQuantity", "0.###"),
            new AutoColumn("Return Amount", "ReturnAmount", "N2", Number: true),
            new AutoColumn("Total Amount", "TotalAmount", "N2", Number: true),
            new AutoColumn("Total Quantity", "TotalQuantity", "0.###"));
        Reload();
    }

    protected override string Title => "Daily Sales";

    /// <summary>Daily Sales Drill Down (D667), opened for this page's business location and dates.</summary>
    private void OpenDrillDown()
    {
        new DailySalesDrillDownWindow(Store, Register, _location.Text, _from.Value.Date, _to.Value.Date) { Owner = Window.GetWindow(this) }.ShowDialog();
    }

    private List<StoreData.ItemSalesRow> Data() =>
        Store.ItemSales(_from.Value, _to.End, _location.Text.Length > 0 ? _location.Text : null, withTime: true)
            .Where(r => r.SalesQuantity != 0 || r.ReturnQuantity != 0).ToList();

    protected override IEnumerable<object> LoadRows()
    {
        var rows = Data();
        _total.Text = $"{rows.Sum(r => r.TotalAmount):N2}";
        return rows;
    }

    protected override string SearchTextOf(object row) => row is StoreData.ItemSalesRow r ? $"{r.Barcode} {r.ItemName} {r.SearchCode} {r.Category}" : "";

    private void Export() => CsvExport.Save(Owner, Title, "DailySales.csv",
    [
        new ReportColumn("Barcode", "Barcode", 90), new ReportColumn("Item Name", "ItemName", 170), new ReportColumn("Search Code", "SearchCode", 80),
        new ReportColumn("Category", "Category", 100), new ReportColumn("Sales Quantity", "SalesQuantity", 70, true), new ReportColumn("Sales Amount", "SalesAmount", 80, true, "N2"),
        new ReportColumn("Return Quantity", "ReturnQuantity", 70, true), new ReportColumn("Return Amount", "ReturnAmount", 80, true, "N2"),
        new ReportColumn("Total Amount", "TotalAmount", 80, true, "N2"), new ReportColumn("Total Quantity", "TotalQuantity", 70, true),
    ], Rows);
}

// ===================================================================== Profit & Loss item-wise (0166)

/// <summary>
/// Profit &amp; Loss (0166): every item with its sales, returns and purchases between From and To at a business
/// location, and the Sale Purchase Difference; items with no activity show zeros. Paged 25 ("Showing "25"
/// Records", Next Page).
/// </summary>
public sealed class ItemProfitLossView : RecordManagerView
{
    private readonly TextBox _location;
    private readonly DatePicker _from, _to;

    public ItemProfitLossView(StoreData store) : base(store, false)
    {
        ToolRow.Visibility = Visibility.Collapsed;
        var row = AddFilterRow();
        (_location, _) = PageBits.LocationPicker(row, store, null, () => FilterChanged());
        AddLabel(row, "From");
        _from = AddDate(row, new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1));
        AddLabel(row, "To", left: 6);
        _to = AddDate(row, DateTime.Today);
        PageBits.ViewDetails(row, () => FilterChanged());
        UsePages(25);
        UseAutoColumns(
            new AutoColumn("Name", "Name", FixedWidth: 115),
            new AutoColumn("Barcode", "Barcode"),
            new AutoColumn("Uf Brand", "Brand"),
            new AutoColumn("Uf Type", "ItemType"),
            new AutoColumn("Sale Purchase Difference", "SalePurchaseDifference", "N2", Number: true),
            new AutoColumn("Total Sales Quantity", "SalesQuantity", "N2", Number: true),
            new AutoColumn("Total Sales", "SalesAmount", "N2", Number: true),
            new AutoColumn("Total Sales Return Quantity", "ReturnQuantity", "N2", Number: true),
            new AutoColumn("Total Sales Return", "ReturnAmount", "N2", Number: true),
            new AutoColumn("Total Received Quantity", "ReceivedQuantity", "N2", Number: true),
            new AutoColumn("Total Purchase", "PurchaseAmount", "N2", Number: true));
        Reload();
    }

    protected override string Title => "Profit & Loss";

    protected override IEnumerable<object> LoadRows()
    {
        var active = Store.ItemSales(_from.SelectedDate ?? DateTime.Today, _to.SelectedDate ?? DateTime.Today, _location.Text.Length > 0 ? _location.Text : null)
            .ToDictionary(r => r.Item.Code);
        return Store.Catalog.All().OrderBy(p => p.Name)
            .Select(p => active.TryGetValue(p.Code, out var r) ? r : new StoreData.ItemSalesRow(p, 0, 0, 0, 0, 0, 0, Store.Catalog.DefaultWarehouse));
    }

    protected override string SearchTextOf(object row) => row is StoreData.ItemSalesRow r ? $"{r.Name} {r.Barcode} {r.Brand} {r.ItemType}" : "";
}

// ===================================================================== Balance Sheet (0213, 0214)

/// <summary>
/// Balance Sheet (0213, 0214): Profit And Loss / Balance Sheet / Trial Balance, Select Company [...], Use FIFO To Get
/// Stock Value, Time Range, From, To and View Details. The page opens empty; View Details or another statement fills it,
/// a tick or a date alone does not. Two lists (Name, Amount) side by side, each with "Total Records", and under them the
/// balancing line and the Total of each side. Double-click on a group opens its accounts (live original, E-129).
/// </summary>
public sealed class StatementView : RecordManagerView
{
    private readonly RadioButton _pl, _bs, _tb;
    private readonly CheckBox _range, _fifo, _stock;
    private readonly TextBox _company;
    private readonly DateTimeBox _from, _to;
    private static readonly AutoColumn[] StatementColumns = [new("Name", "Name", Fill: true), new("Amount", "AmountText", Number: true, Fill: true)];
    private readonly AutoGrid _rightAuto;
    private readonly DataGrid _right = new() { HeadersVisibility = DataGridHeadersVisibility.Column };
    private readonly TextBlock _rightCount = new() { HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 4, 0, 6) };
    private readonly TextBlock _leftName = new(), _leftNet = new(), _leftTotal = new(), _rightName = new(), _rightNet = new(), _rightTotal = new();
    private Statement _statement = new([], []);
    private string _shownCompany = "";

    public StatementView(StoreData store) : base(store, false)
    {
        // The original has no tiles and no search box here.
        ((FrameworkElement)ToolRow.Parent).Visibility = Visibility.Collapsed;
        ((FrameworkElement)SearchBox.Parent).Visibility = Visibility.Collapsed;
        FilterArea.Margin = new Thickness(0, 12, 0, 20);
        var row1 = AddFilterRow();
        _pl = AddRadio(row1, "kind", "Profit And Loss", true, left: 72);
        _bs = AddRadio(row1, "kind", "Balance Sheet", left: 12);
        _tb = AddRadio(row1, "kind", "Trial Balance", left: 12);
        var row2 = AddFilterRow();
        row2.Margin = new Thickness(68, 15, 0, 11);
        (_company, _) = PageBits.LocationPicker(row2, store, null, () => { }, company: true);
        _company.Width = 257;
        _company.ToolTip = "Empty: every company. Delete empties the box.";
        _company.PreviewKeyDown += (_, e) => { if (e.Key == System.Windows.Input.Key.Delete) _company.Text = ""; };
        var caption = row2.Children.OfType<TextBlock>().First();
        (caption.Text, caption.FontWeight) = ("Select Company :", FontWeights.Bold);
        _fifo = AddCheck(row2, "Use FIFO To Get Stock Value", left: 4);
        var row3 = AddFilterRow();
        _range = AddCheck(row3, "Time Range", left: 34);
        AddLabel(row3, "From :", bold: true);
        _from = AddDate(row3, DateTime.Today, 150);
        AddLabel(row3, "To :", bold: true, left: 20);
        _to = AddDate(row3, DateTime.Today, 150);
        DateTimeBox.BindRange(_range, _from, _to);
        PageBits.ViewDetails(row3, Calculate);
        _stock = AddCheck(row3, "Show Closing Stock", left: 14);
        _stock.Visibility = Visibility.Hidden;

        UseAutoColumns(StatementColumns);
        _right.SetResourceReference(StyleProperty, "HdListGrid");
        _right.BorderThickness = new Thickness(0);
        _rightAuto = new AutoGrid(_right);
        _right.MouseDoubleClick += (_, e) =>
        {
            if (e.OriginalSource is DependencyObject d && FindParent<DataGridRow>(d) is not null && _right.SelectedItem is { } row) Open(row);
        };
        _right.PreviewKeyDown += (_, e) =>
        {
            if (e.Key != System.Windows.Input.Key.Enter || _right.SelectedItem is not { } row) return;
            e.Handled = true;
            Open(row);
        };
        var rightFrame = new ContentControl { Content = _right, Margin = new Thickness(0, 4, 4, 0) };
        rightFrame.SetResourceReference(StyleProperty, "GridFrame");

        var right = new DockPanel { Margin = new Thickness(6, 0, 0, 0) };
        var rightTotals = Totals(_rightName, _rightNet, _rightTotal);
        DockPanel.SetDock(rightTotals, Dock.Bottom);
        DockPanel.SetDock(_rightCount, Dock.Bottom);
        right.Children.Add(rightTotals);
        right.Children.Add(_rightCount);
        right.Children.Add(rightFrame);
        DockPanel.SetDock(right, Dock.Right);
        Body.Children.Insert(0, right);
        Body.SizeChanged += (_, _) => right.Width = Math.Max(100, Body.ActualWidth / 2 - 3);
        var leftTotals = Totals(_leftName, _leftNet, _leftTotal);
        DockPanel.SetDock(leftTotals, Dock.Bottom);
        Body.Children.Insert(Body.Children.IndexOf(RecordsText), leftTotals);
        foreach (var radio in new[] { _pl, _bs, _tb }) radio.Checked += (_, _) =>
        {
            _stock.Visibility = _bs.IsChecked == true ? Visibility.Visible : Visibility.Hidden;
            Calculate();
        };
        Reload();
    }

    /// <summary>The framed box under a list: the balancing line and the total, captions right-aligned, amounts at the right edge.</summary>
    private static Border Totals(TextBlock name, TextBlock net, TextBlock total)
    {
        var grid = new Grid { Margin = new Thickness(4, 6, 10, 4) };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(92) });
        grid.ColumnDefinitions.Add(new ColumnDefinition());
        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(28) });
        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(18) });
        Put(name, 0, 0);
        Put(net, 0, 1);
        Put(new TextBlock { Text = "Total :" }, 1, 0);
        Put(total, 1, 1);
        var box = new Border { BorderThickness = new Thickness(1), Margin = new Thickness(0, 0, 4, 2), Child = grid };
        box.SetResourceReference(Border.BorderBrushProperty, "PanelBorderBrush");
        return box;

        void Put(TextBlock text, int row, int column)
        {
            text.FontWeight = FontWeights.Bold;
            text.FontSize = column == 0 ? 11 : 12;
            text.TextWrapping = TextWrapping.Wrap;
            text.TextAlignment = TextAlignment.Right;
            text.VerticalAlignment = VerticalAlignment.Center;
            System.Windows.Controls.Grid.SetRow(text, row);
            System.Windows.Controls.Grid.SetColumn(text, column);
            grid.Children.Add(text);
        }
    }

    protected override string Title => _bs.IsChecked == true ? "Balance Sheet" : _tb.IsChecked == true ? "Trial Balance" : "Profit And Loss";

    /// <summary>Ticks and dates count from the next View Details on.</summary>
    protected override void FilterChanged() { }

    private void Calculate()
    {
        // The dates always count; Time Range only adds the times (0214, tutorial D197).
        var (from, to, fifo) = (_from.Value, _to.End, _fifo.IsChecked == true);
        if (from > to)
        {
            MessageWindow.ShowInfo(Owner, "Information", string.Create(System.Globalization.CultureInfo.InvariantCulture,
                $"From date (\"{from:yyyy/MM/dd HH:mm:ss}\") cannot be greater than the To date (\"{to:yyyy/MM/dd HH:mm:ss}\")."));
            return;
        }
        _shownCompany = _company.Text;
        _statement = _pl.IsChecked == true ? Store.ProfitAndLoss(from, to, fifo, _shownCompany)
            : _bs.IsChecked == true ? Store.BalanceSheet(from, to, fifo, _stock.IsChecked == true, _shownCompany)
            : Store.TrialBalance(from, to, _shownCompany);
        Reload();
    }

    protected override IEnumerable<object> LoadRows()
    {
        (_leftName.Text, _rightName.Text) = _pl.IsChecked == true ? ("Net Profit :", "Net Loss :") : ("Diff. in Opening Balances :", "Diff. in Opening Balances :");
        _leftNet.Text = $"{_statement.LeftDifference:N2}";
        _rightNet.Text = $"{_statement.RightDifference:N2}";
        _leftTotal.Text = _rightTotal.Text = $"{_statement.Total:N2}";
        _rightAuto.Show(StatementColumns, _statement.Right.ToList(), null);
        _right.SelectedIndex = 0;
        _rightCount.Text = $"Total Records : {_statement.Right.Count}";
        return _statement.Left;
    }

    /// <summary>The accounts of a group with their balances at the To date; a stock line opens nothing.</summary>
    protected override void Open(object row)
    {
        var line = ((StatementLine)row).Name;
        if (Store.AccountsOfLine(line, _to.End, _shownCompany) is null) return;
        new TablePageWindow(new TablePageView(Store, SetUpListSpecs.AccountsOfStatementLine(Store, line, _to.End, _shownCompany), isPicker: true), 995, 661, isPicker: true)
            { Owner = Owner, Title = "Manage Financial Account" }.ShowDialog();
    }

    protected override string SearchTextOf(object row) => ((StatementLine)row).Name;
}

// ===================================================================== Collections (0215)

/// <summary>
/// Collections (0215): "Object Type" on the left (Item, Customer); "Collection List" on the right (Collection Name,
/// Display Index, Show On Website, Description, Is Quick Collection). A collection holds items or customers, picked
/// with the first tile after the gap.
/// </summary>
public sealed class CollectionsView : RecordManagerView
{
    private const string Table = "collections";
    private readonly SidePane _types = new("Object Type", search: true);

    public CollectionsView(StoreData store) : base(store, false)
    {
        AddTile("im_add", "Add Collection (Insert)", (_, _) => Add());
        AddTile("sim_edit", "Edit Collection", (_, _) => { if (Selected is SetUpRecord r) Edit(r, false); }, needsRow: true);
        AddTile("sim_view", "View Collection (Enter)", (_, _) => { if (Selected is { } r) Open(r); }, needsRow: true);
        AddTile("sim_delete", "Delete Collection (Delete)", (_, _) => { if (Selected is { } r) Delete(r); }, needsRow: true);
        AddTile("cm_copy", "Copy Collection", (_, _) => { if (Selected is SetUpRecord r) Copy(r); }, needsRow: true);
        AddGap();
        AddTile("im_item_group", "Add Objects To Collection", (_, _) => { if (Selected is SetUpRecord r) AddMember(r); }, needsRow: true);
        AddTile("cm_list", "Objects In Collection", (_, _) => { if (Selected is SetUpRecord r) ShowMembers(r); }, needsRow: true);
        AddTile("im_sort_def", "Renumber Display Index", (_, _) => Renumber());
        _types.Column("Object Name", "Name");
        _types.Grid.SelectionChanged += (_, _) => Reload();
        _types.Show(new[] { new NameRow("Item"), new NameRow("Customer") }, r => ((NameRow)r).Name);
        LeftPane.Width = 200;
        LeftPane.Child = _types.Root;
        LeftPane.Visibility = Visibility.Visible;
        FilterPanel.Children.Add(new TextBlock { Text = "Collection List", FontWeight = FontWeights.Bold, HorizontalAlignment = HorizontalAlignment.Center });
        AddColumn("Collection Name", "[CollectionName]");
        AddColumn("Display Index", "[DisplayIndex]", CellKind.Number);
        AddColumn("Show On Website", "[ShowOnWebsite]");
        AddColumn("Description", "[Description]");
        AddColumn("Is Quick Collection", "[IsQuickCollection]");
        Reload();
    }

    protected override string Title => "Collections";
    private string Type => (_types.Grid.SelectedItem as NameRow)?.Name ?? "Item";

    protected override IEnumerable<object> LoadRows() =>
        Store.Table(Table).Where(r => r.Text("ObjectType") == Type).OrderBy(r => r.Number("DisplayIndex"));

    protected override string SearchTextOf(object row) => row is SetUpRecord r ? $"{r.Text("CollectionName")} {r.Text("Description")}" : "";

    protected override void Add()
    {
        var record = new SetUpRecord(Table);
        record["ObjectType"] = Type;
        record["DisplayIndex"] = Store.Table(Table).Where(r => r.Text("ObjectType") == Type).Select(r => r.Number("DisplayIndex")).DefaultIfEmpty(0).Max() + 1;
        record["ShowOnWebsite"] = false;
        record["IsQuickCollection"] = false;
        record["Description"] = "";
        Edit(record, true);
    }

    private void Edit(SetUpRecord record, bool isNew, bool readOnly = false)
    {
        var form = new DetailFormWindow(readOnly ? "View Collection" : isNew ? "Add Collection" : "Edit Collection",
        [
            new DetailSection(null, 0,
                new DetailField("type", "Object Type", record.Text("ObjectType")) { ReadOnly = true },
                new DetailField("name", "Collection Name", record.Text("CollectionName")) { Required = true },
                new DetailField("index", "Display Index", record.Number("DisplayIndex").ToString("0"), DetailKind.Number),
                new DetailField("web", "Show On Website", record.Flag("ShowOnWebsite").ToString(), DetailKind.Check),
                new DetailField("quick", "Is Quick Collection", record.Flag("IsQuickCollection").ToString(), DetailKind.Check),
                new DetailField("desc", "Description", record.Text("Description"), DetailKind.Multiline)),
        ], readOnly, f => Store.Table(Table).Any(r => r != record && r.Text("ObjectType") == record.Text("ObjectType")
            && string.Equals(r.Text("CollectionName"), f.Text("name"), StringComparison.OrdinalIgnoreCase)) ? "A collection with this name already exists." : null) { Owner = Owner };
        if (form.ShowDialog() != true || readOnly) return;
        record["CollectionName"] = form.Text("name");
        record["DisplayIndex"] = Math.Max(0, form["index"].Number);
        record["ShowOnWebsite"] = form.Checked("web");
        record["IsQuickCollection"] = form.Checked("quick");
        record["Description"] = form.Text("desc");
        if (isNew) Store.Table(Table).Add(record);
        Store.PersistTables(Table);
        Reload();
        SelectWhere(o => o == record);
    }

    protected override void Open(object row) => Edit((SetUpRecord)row, false, readOnly: true);

    protected override void Delete(object row)
    {
        var r = (SetUpRecord)row;
        if (!MessageWindow.Confirm(Owner, "Delete Collection", $"Delete the collection \"{r.Text("CollectionName")}\"?")) return;
        Store.Table(Table).Remove(r);
        Store.PersistTables(Table);
        Reload();
    }

    private void Copy(SetUpRecord source)
    {
        var copy = source.Clone();
        var name = $"{source.Text("CollectionName")} - Copy";
        for (var n = 2; Store.Table(Table).Any(r => r.Text("ObjectType") == source.Text("ObjectType") && r.Text("CollectionName") == name); n++)
            name = $"{source.Text("CollectionName")} - Copy {n}";
        copy["CollectionName"] = name;
        copy["Members"] = new List<string>(Members(source));
        Store.Table(Table).Add(copy);
        Store.PersistTables(Table);
        Reload();
        SelectWhere(o => o == copy);
    }

    private static List<string> Members(SetUpRecord r)
    {
        if (r.Raw("Members") is not List<string> list) { list = []; r["Members"] = list; }
        return list;
    }

    private void AddMember(SetUpRecord r)
    {
        var members = Members(r);
        IList rows;
        IReadOnlyList<ReportColumn> columns;
        Func<object, string> nameOf;
        if (r.Text("ObjectType") == "Customer")
        {
            rows = Store.Customers.Where(c => !members.Contains(c.Name)).ToList();
            columns = [new ReportColumn("Customer Name", "Name", 200), new ReportColumn("Mobile", "Mobile", 110)];
            nameOf = o => ((Customer)o).Name;
        }
        else
        {
            rows = Store.Catalog.All().Where(p => !members.Contains(p.Code)).ToList();
            columns = [new ReportColumn("Barcode", "Barcode", 100), new ReportColumn("Item Name", "Name", 220)];
            nameOf = o => ((Product)o).Code;
        }
        var picker = new PickerWindow($"Add To {r.Text("CollectionName")}", columns, rows, nameOf, null) { Owner = Owner };
        if (picker.ShowDialog() != true || picker.SelectedName is not { Length: > 0 } picked) return;
        members.Add(picked);
        Store.PersistTables(Table);
        MessageWindow.ShowInfo(Owner, "Information", $"Added. The collection now holds {members.Count} object(s).");
    }

    private void ShowMembers(SetUpRecord r)
    {
        var members = Members(r);
        if (r.Text("ObjectType") == "Customer")
            ShowList("Objects In Collection", r.Text("CollectionName"), [new ReportColumn("Customer Name", "Name", 220), new ReportColumn("Mobile", "Mobile", 110)],
                Store.Customers.Where(c => members.Contains(c.Name)).ToList());
        else
            ShowList("Objects In Collection", r.Text("CollectionName"), [new ReportColumn("Barcode", "Barcode", 100), new ReportColumn("Item Name", "Name", 220), new ReportColumn("Category", "Category", 120)],
                Store.Catalog.All().Where(p => members.Contains(p.Code)).ToList());
    }

    private void Renumber()
    {
        var index = 1;
        foreach (var r in Store.Table(Table).Where(r => r.Text("ObjectType") == Type).OrderBy(r => r.Number("DisplayIndex")).ToList())
            r["DisplayIndex"] = (decimal)index++;
        Reload(Selected);
    }
}

// ===================================================================== Price Lists (0217)

/// <summary>An item of a price list with the list's prices beside the item's own.</summary>
public sealed record PriceListItemRow(Product Item, decimal Basic, decimal WithTax, decimal ListMrp)
{
    public string BasicSalesPrice => Basic.ToString("N2");
    public string SalesPriceWithTax => WithTax.ToString("N2");
    public string Mrp => ListMrp.ToString("N2");
    public string DefaultBasicSalesPrice => Item.PriceBeforeTax.ToString("N2");
    public string DefaultSalesPriceWithTax => DefaultWithTax(Item).ToString("N2");
    public string DefaultMrp => Item.Mrp.ToString("N2");
    public string Name => Item.Name;
    public string Barcode => Item.Barcode;
    public string CategoryName => Item.Category;
    public string SearchCode => Item.SearchCode;

    public static decimal DefaultWithTax(Product p) => p.PriceIncludesTax ? p.Price : Math.Round(p.Price * (1 + p.TaxRate / 100m), 2);
}

/// <summary>
/// Price Lists (0217): "PriceLists" on the left (Name, Is Fixed Margin Percentage) with its own add / edit / view /
/// delete tiles; "Items" on the right with the list's and the item's own prices, paged 25. A fixed-margin list covers
/// every item at its price less the margin; another list holds chosen items at prices typed in. A list tied to a
/// customer group gives that group's customers its prices (a fixed margin becomes the group's discount). A list of typed
/// prices for all groups is offered in Item Additional Price Manager when its item is billed.
/// </summary>
public sealed class PriceListsView : RecordManagerView
{
    private const string Table = "price_lists";
    private readonly SidePane _lists = new("PriceLists", search: false, tiles: true);

    public PriceListsView(StoreData store) : base(store, false)
    {
        _lists.Tile("im_add", "Add Price List", (_, _) => EditList(null));
        _lists.Tile("sim_edit", "Edit Price List", (_, _) => { if (List is { } l) EditList(l); });
        _lists.Tile("sim_view", "View Price List", (_, _) => { if (List is { } l) EditList(l, readOnly: true); });
        _lists.Tile("sim_delete", "Delete Price List", (_, _) => DeleteList());
        _lists.Column("Name", "[Name]");
        _lists.Column("Is Fixed Margin Percentage", "[IsFixedMarginPercentage]");
        _lists.Grid.SelectionChanged += (_, _) => FilterChanged();
        LeftPane.Width = 260;
        LeftPane.Child = _lists.Root;
        LeftPane.Visibility = Visibility.Visible;
        FilterPanel.Children.Add(new TextBlock { Text = "Items", FontWeight = FontWeights.Bold, HorizontalAlignment = HorizontalAlignment.Center });
        AddTile("im_add", "Add Item To Price List (Insert)", (_, _) => Add());
        AddTile("sim_delete", "Remove Item From Price List (Delete)", (_, _) => { if (Selected is { } r) Delete(r); }, needsRow: true);
        AddGap();
        AddTile("im_export", "Export Item Price List", (_, _) => Export());
        AddTile("im_upload", "Upload Item Price List", (_, _) => Upload());
        AddTile("refresh", "Refresh", (_, _) => Reload(Selected));
        UsePages(25);
        AddColumn("Basic Sales Price", "BasicSalesPrice", CellKind.Number);
        AddColumn("Sales Price With Tax", "SalesPriceWithTax", CellKind.Number);
        AddColumn("MRP", "Mrp", CellKind.Number);
        AddColumn("Default Basic Sales Price", "DefaultBasicSalesPrice", CellKind.Number);
        AddColumn("Default Sales Price With Tax", "DefaultSalesPriceWithTax", CellKind.Number);
        AddColumn("Default MRP", "DefaultMrp", CellKind.Number);
        AddColumn("Name", "Name");
        AddColumn("Barcode", "Barcode");
        AddColumn("Category Name", "CategoryName");
        AddColumn("Search Code", "SearchCode");
        ShowLists();
    }

    protected override string Title => "Price Lists";
    private SetUpRecord? List => _lists.Grid.SelectedItem as SetUpRecord;

    private void ShowLists()
    {
        _lists.Show(Store.Table(Table).ToList());
        Reload();
    }

    private static Dictionary<string, decimal> Prices(SetUpRecord list)
    {
        if (list.Raw("Items") is not Dictionary<string, decimal> d) { d = []; list["Items"] = d; }
        return d;
    }

    protected override IEnumerable<object> LoadRows()
    {
        if (List is not { } list) return [];
        IEnumerable<PriceListItemRow> rows;
        if (list.Flag("IsFixedMarginPercentage"))
        {
            var keep = (100m - list.Number("MarginPercent")) / 100m;
            rows = Store.Catalog.All().OrderBy(p => p.Name).Select(p => new PriceListItemRow(p, Math.Round(p.PriceBeforeTax * keep, 2),
                Math.Round(PriceListItemRow.DefaultWithTax(p) * keep, 2), p.Mrp));
        }
        else
        {
            var prices = Prices(list);
            rows = Store.Catalog.All().Where(p => prices.ContainsKey(p.Code)).OrderBy(p => p.Name).Select(p =>
            {
                var withTax = prices[p.Code];
                var basic = p.PriceIncludesTax || p.TaxRate == 0 ? Math.Round(withTax / (1 + p.TaxRate / 100m), 2) : withTax;
                return new PriceListItemRow(p, basic, withTax, StoreData.ListMrp(list, p));
            });
        }
        return rows;
    }

    protected override string SearchTextOf(object row) => row is PriceListItemRow r ? $"{r.Name} {r.Barcode} {r.SearchCode} {r.CategoryName}" : "";

    private void EditList(SetUpRecord? list, bool readOnly = false)
    {
        var isNew = list is null;
        list ??= new SetUpRecord(Table);
        var groups = new List<string> { "" };
        groups.AddRange(Store.CustomerGroups.Select(g => g.Name));
        var form = new DetailFormWindow(readOnly ? "View Price List" : isNew ? "Add Price List" : "Edit Price List",
        [
            new DetailSection(null, 0,
                new DetailField("name", "Name", list.Text("Name")) { Required = true },
                new DetailField("fixed", "Is Fixed Margin Percentage", (isNew || list.Flag("IsFixedMarginPercentage")).ToString(), DetailKind.Check),
                new DetailField("margin", "Margin Percentage", list.Number("MarginPercent").ToString("0.##"), DetailKind.Number) { Suffix = "%", EnabledBy = "fixed" },
                new DetailField("group", "Customer Group", list.Text("CustomerGroup"), DetailKind.Combo) { Options = groups }),
        ], readOnly, f =>
            Store.Table(Table).Any(r => r != list && string.Equals(r.Text("Name"), f.Text("name"), StringComparison.OrdinalIgnoreCase)) ? "A price list with this name already exists."
            : f["margin"].Number is < 0 or > 100 ? "Margin Percentage must be between 0 and 100."
            : f.Text("group").Length > 0 && Store.Table(Table).Any(r => r != list && r.Text("CustomerGroup") == f.Text("group")) ? "Another price list is already tied to this customer group."
            : null) { Owner = Owner };
        if (form.ShowDialog() != true || readOnly) return;
        list["Name"] = form.Text("name");
        list["IsFixedMarginPercentage"] = form.Checked("fixed");
        list["MarginPercent"] = form["margin"].Number;
        list["CustomerGroup"] = form.Text("group");
        if (isNew) Store.Table(Table).Add(list);
        Store.PersistTables(Table);
        // The bill prices a customer of the group with the group's discount (BillingViewModel), so the list's margin
        // becomes that discount.
        var index = Store.CustomerGroups.FindIndex(g => g.Name == form.Text("group"));
        if (index >= 0 && form.Checked("fixed"))
        {
            Store.CustomerGroups[index] = Store.CustomerGroups[index] with { PriceDiscountPercent = form["margin"].Number };
            Store.PersistCustomerGroups();
        }
        ShowLists();
        _lists.Grid.SelectedItem = list;
    }

    private void DeleteList()
    {
        if (List is not { } list) return;
        if (!MessageWindow.Confirm(Owner, "Delete Price List", $"Delete the price list \"{list.Text("Name")}\"?")) return;
        Store.Table(Table).Remove(list);
        Store.PersistTables(Table);
        ShowLists();
    }

    protected override void Add()
    {
        if (List is not { } list) return;
        if (list.Flag("IsFixedMarginPercentage"))
        {
            MessageWindow.ShowInfo(Owner, "Information", "A fixed-margin price list covers every item. Untick Is Fixed Margin Percentage to choose items and their prices.");
            return;
        }
        var prices = Prices(list);
        var picker = new PickerWindow("Select Item", [new ReportColumn("Barcode", "Barcode", 100), new ReportColumn("Item Name", "Name", 220), new ReportColumn("Price", "Price", 80, true, "N2")],
            Store.Catalog.All().Where(p => !prices.ContainsKey(p.Code)).ToList(), o => ((Product)o).Code, null) { Owner = Owner };
        if (picker.ShowDialog() != true || Store.Catalog.FindByCode(picker.SelectedName ?? "") is not { } item) return;
        var form = new DetailFormWindow("Price List Price",
        [
            new DetailSection(null, 0, new DetailField("item", "Item Name", item.Name) { ReadOnly = true },
                new DetailField("price", "Sales Price With Tax", PriceListItemRow.DefaultWithTax(item).ToString("0.00"), DetailKind.Number) { Required = true },
                new DetailField("mrp", "MRP", item.Mrp.ToString("0.00"), DetailKind.Number)),
        ], validate: f => f["price"].Number <= 0 ? "Sales Price With Tax must be more than 0."
            : f["mrp"].Number > 0 && f["price"].Number > f["mrp"].Number ? "Sales Price cannot be more than MRP." : null) { Owner = Owner };
        if (form.ShowDialog() != true) return;
        prices[item.Code] = form["price"].Number;
        if (list.Raw("Mrps") is not Dictionary<string, decimal> mrps) list["Mrps"] = mrps = [];
        mrps[item.Code] = form["mrp"].Number;
        Store.PersistTables(Table);
        Reload();
        SelectWhere(o => ((PriceListItemRow)o).Item == item);
    }

    protected override void Delete(object row)
    {
        if (List is not { } list) return;
        if (list.Flag("IsFixedMarginPercentage"))
        {
            MessageWindow.ShowInfo(Owner, "Information", "A fixed-margin price list covers every item, so an item cannot be removed from it.");
            return;
        }
        Prices(list).Remove(((PriceListItemRow)row).Item.Code);
        (list.Raw("Mrps") as Dictionary<string, decimal>)?.Remove(((PriceListItemRow)row).Item.Code);
        Store.PersistTables(Table);
        Reload();
    }

    /// <summary>Every item with the price the list gives it now, ready to be edited and uploaded (guide D364).</summary>
    private void Export()
    {
        if (!ManualList(out var list)) return;
        var save = new Microsoft.Win32.SaveFileDialog { Title = "Save As", FileName = "PriceList.xlsx", Filter = "Excel Workbook (*.xlsx)|*.xlsx" };
        if (save.ShowDialog(Owner) != true) return;
        var prices = Prices(list);
        try
        {
            ItemImport.WritePriceList(save.FileName, Store.Catalog.All().OrderBy(p => p.Name).Select(p =>
                (p, prices.TryGetValue(p.Code, out var own) ? own : PriceListItemRow.DefaultWithTax(p), StoreData.ListMrp(list, p))));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageWindow.ShowWarning(Owner, Title, ex.Message);
            return;
        }
        MessageWindow.ShowInfo(Owner, "Information", "Price list exported.");
    }

    private void Upload()
    {
        if (!ManualList(out var list)) return;
        var open = new Microsoft.Win32.OpenFileDialog { Title = "Import Data for Price List", Filter = "Excel or text files (*.xlsx;*.xlsm;*.csv;*.txt)|*.xlsx;*.xlsm;*.csv;*.txt" };
        if (open.ShowDialog(Owner) != true) return;
        var errors = new List<string>();
        try
        {
            var rows = ItemImport.ReadPriceList(Store.Catalog, open.FileName, errors);
            var changed = Store.UploadPriceList(list, rows);
            var report = $"{changed} item price(s) saved to {list.Text("Name")}.";
            if (errors.Count > 0) report += $"\n{errors.Count} row(s) skipped:\n" + string.Join("\n", errors.Take(10));
            MessageWindow.ShowInfo(Owner, "Information", report);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException or InvalidOperationException)
        {
            MessageWindow.ShowWarning(Owner, Title, ex.Message);
        }
        Reload();
    }

    private bool ManualList(out SetUpRecord list)
    {
        list = List!;
        if (List is null) return false;
        if (!list.Flag("IsFixedMarginPercentage")) return true;
        MessageWindow.ShowInfo(Owner, "Information", "A fixed-margin price list works its prices out itself. Untick Is Fixed Margin Percentage to set prices.");
        return false;
    }
}

// ===================================================================== Graph (0221)

/// <summary>
/// Graph (0221): the graph definitions with the "Graph Def Group" tree on the left (All and the groups). Run asks the
/// parameters (0224) and opens the graph (0226) drawn from the store's own figures. Inactive graphs show only with
/// Show Inactive Graphs Also; a group shows its own graphs, or with Show All Graphs Under Graph Group, all of them.
/// </summary>
public sealed class GraphManagerView : RecordManagerView
{
    private static readonly (string Source, string Caption)[] Sources =
    [
        ("BrandSales", "Brand Wise Sales"), ("BrandStock", "Brand Wise Stock"), ("RegisterAmounts", "Cash Register Amounts"),
        ("CategoryStock", "Category Wise Stock"), ("DateProfit", "Date Wise Profit Analysis"),
    ];
    private static readonly string[] Kinds = ["Bar", "Column", "StackedColumn", "Area", "Pie", "Funnel"];
    private readonly TreeView _tree = new() { BorderThickness = new Thickness(0) };
    private readonly CheckBox _inactive, _allUnder;

    public GraphManagerView(StoreData store) : base(store, false)
    {
        AddTile("im_add", "Add Graph (Insert)", (_, _) => Add());
        AddTile("sim_edit", "Edit Graph", (_, _) => { if (Selected is GraphDefinition g) Edit(g); }, needsRow: true);
        AddTile("sim_delete", "Delete Graph (Delete)", (_, _) => { if (Selected is { } g) Delete(g); }, needsRow: true);
        AddTile("cm_copy", "Copy Graph", (_, _) => { if (Selected is GraphDefinition g) Copy(g); }, needsRow: true);
        AddGap();
        AddTile("rp_run", "Run Graph (F5)", (_, _) => { if (Selected is GraphDefinition g) Run(g); }, needsRow: true);
        AddGap();
        AddTile("rp_group_new", "Add Graph Group", (_, _) => EditGroup(null));
        AddTile("rp_group_edit", "Rename Graph Group", (_, _) => EditGroup(Group), enabled: _ => Group != "All");
        AddTile("rp_group_remove", "Delete Graph Group", (_, _) => DeleteGroup(), enabled: _ => Group != "All");
        AddTile("rp_remove_from_group", "Remove Graph From Group", (_, _) => { if (Selected is GraphDefinition g) { g.Group = "All"; Reload(); } },
            enabled: r => r is GraphDefinition { Group: not "All" });
        AddGap();
        AddTile("rp_activate", "Activate Graph", (_, _) => SetActive(true), enabled: r => r is GraphDefinition { IsActive: false });
        AddTile("rp_deactivate", "Deactivate Graph", (_, _) => SetActive(false), enabled: r => r is GraphDefinition { IsActive: true });

        var pane = new DockPanel();
        var header = new TextBlock { Text = "Graph Def Group", Margin = new Thickness(4, 3, 0, 3) };
        DockPanel.SetDock(header, Dock.Top);
        pane.Children.Add(header);
        _tree.SetResourceReference(StyleProperty, "WinTree");
        pane.Children.Add(_tree);
        _tree.SelectedItemChanged += (_, _) => { Reload(); UpdateTiles(); };
        LeftPane.Width = 180;
        LeftPane.Child = pane;
        LeftPane.Visibility = Visibility.Visible;

        var row = AddFilterRow();
        _inactive = AddCheck(row, "Show Inactive Graphs Also", left: 4);
        _allUnder = AddCheck(row, "Show All Graphs Under Graph Group", left: 10);
        AddColumn("Search Code", "SearchCode");
        AddColumn("Hot Key", "HotKey");
        AddColumn("Name", "Name");
        AddColumn("Last Run Date", "LastRunDate", format: "dd/MM/yyyy");
        AddColumn("Run Count", "RunCount");
        AddColumn("Last Update Date", "LastUpdateDate", format: "dd/MM/yyyy");
        AddColumn("Creation Date", "CreationDate", format: "dd/MM/yyyy");
        AddColumn("Is Active", "IsActiveText");
        AddColumn("Creator Name", "CreatorName");
        AddColumn("Description", "Description");
        Grid.KeyDown += (_, e) => { if (e.Key == System.Windows.Input.Key.F5 && Selected is GraphDefinition g) { e.Handled = true; Run(g); } };
        LoadTree();
    }

    protected override string Title => "Graph";
    private List<SetUpRecord> GroupRows => Store.Table("graph_groups");
    private string Group => (_tree.SelectedItem as TreeViewItem)?.Header as string ?? "All";

    private void LoadTree(string? select = null)
    {
        _tree.Items.Clear();
        var root = new TreeViewItem { Header = "All", IsExpanded = true };
        foreach (var name in GroupRows.Select(r => r.Text("Name")).Concat(Store.Graphs.Select(g => g.Group)).Where(n => n != "All").Distinct().OrderBy(n => n))
            root.Items.Add(new TreeViewItem { Header = name });
        _tree.Items.Add(root);
        var target = root.Items.OfType<TreeViewItem>().FirstOrDefault(i => (string)i.Header == select) ?? root;
        target.IsSelected = true;
        Reload();
    }

    protected override IEnumerable<object> LoadRows() => Store.Graphs
        .Where(g => _inactive.IsChecked == true || g.IsActive)
        .Where(g => Group == "All" || _allUnder.IsChecked == true || g.Group == Group)
        .OrderBy(g => g.Name);

    protected override string SearchTextOf(object row) => row is GraphDefinition g ? $"{g.Name} {g.SearchCode} {g.HotKey} {g.Description}" : "";

    protected override void Add() => Edit(null);

    private void Edit(GraphDefinition? graph)
    {
        var groups = new List<string> { "All" };
        groups.AddRange(GroupRows.Select(r => r.Text("Name")).Concat(Store.Graphs.Select(g => g.Group)).Where(n => n != "All").Distinct().OrderBy(n => n));
        var form = new DetailFormWindow(graph is null ? "Add Graph" : "Edit Graph",
        [
            new DetailSection(null, 0,
                new DetailField("name", "Name", graph?.Name ?? "") { Required = true, BoxWidth = 240 },
                new DetailField("code", "Search Code", graph?.SearchCode ?? ""),
                new DetailField("hot", "Hot Key", graph?.HotKey ?? ""),
                new DetailField("source", "Data", Sources.FirstOrDefault(s => s.Source == graph?.Source).Caption ?? Sources[0].Caption, DetailKind.Combo) { Options = Sources.Select(s => s.Caption).ToList(), BoxWidth = 240 },
                new DetailField("kind", "Chart Type", graph?.ChartType ?? "Bar", DetailKind.Combo) { Options = Kinds },
                new DetailField("group", "Graph Group", graph?.Group ?? Group, DetailKind.Combo) { Options = groups },
                new DetailField("desc", "Description", graph?.Description ?? "", DetailKind.Multiline) { BoxWidth = 240 }),
        ], validate: f =>
            Store.Graphs.Any(g => g != graph && string.Equals(g.Name, f.Text("name"), StringComparison.OrdinalIgnoreCase)) ? "A graph with this name already exists."
            : f.Text("hot").Length > 0 && Store.Graphs.Any(g => g != graph && string.Equals(g.HotKey, f.Text("hot"), StringComparison.OrdinalIgnoreCase)) ? "Another graph already uses this hot key."
            : null) { Owner = Owner };
        if (form.ShowDialog() != true) return;
        var source = Sources.First(s => s.Caption == form.Text("source")).Source;
        if (graph is null)
        {
            graph = new GraphDefinition { Name = form.Text("name"), Source = source, ChartType = form.Text("kind") };
            Store.Graphs.Add(graph);
        }
        graph.Name = form.Text("name");
        graph.SearchCode = form.Text("code");
        graph.HotKey = form.Text("hot");
        graph.Source = source;
        graph.ChartType = form.Text("kind");
        graph.Group = form.Text("group");
        graph.Description = form.Text("desc");
        graph.LastUpdateDate = DateTime.Today;
        Store.PersistSetupMisc();
        Reload();
        SelectWhere(o => o == graph);
    }

    protected override void Delete(object row)
    {
        var g = (GraphDefinition)row;
        if (!MessageWindow.Confirm(Owner, "Delete Graph", $"Delete the graph \"{g.Name}\"?")) return;
        Store.Graphs.Remove(g);
        Store.PersistSetupMisc();
        Reload();
    }

    private void Copy(GraphDefinition g)
    {
        var name = $"{g.Name} - Copy";
        for (var n = 2; Store.Graphs.Any(x => x.Name == name); n++) name = $"{g.Name} - Copy {n}";
        var copy = new GraphDefinition { Name = name, Source = g.Source, ChartType = g.ChartType, Group = g.Group, Description = g.Description, SearchCode = g.SearchCode };
        Store.Graphs.Add(copy);
        Store.PersistSetupMisc();
        Reload();
        SelectWhere(o => o == copy);
    }

    private void Run(GraphDefinition g)
    {
        if (!g.IsActive) { MessageWindow.ShowInfo(Owner, "Information", "This graph is inactive. Activate it to run it."); return; }
        if (GraphParameterWindow.Ask(Owner, Store, g) is not { } p) return;
        g.LastRunDate = DateTime.Today;
        Store.PersistSetupMisc();
        g.RunCount++;
        Reload(g);
        new GraphViewWindow(GraphEngine.Build(Store, g, p), g.ChartType) { Owner = Owner }.ShowDialog();
    }

    private void SetActive(bool active)
    {
        if (Selected is not GraphDefinition g) return;
        g.IsActive = active;
        g.LastUpdateDate = DateTime.Today;
        Store.PersistSetupMisc();
        Reload(active || _inactive.IsChecked == true ? g : null);
    }

    private void EditGroup(string? current)
    {
        var form = new DetailFormWindow(current is null ? "Add Graph Group" : "Rename Graph Group",
            [new DetailSection(null, 0, new DetailField("name", "Group Name", current ?? "") { Required = true })],
            validate: f => string.Equals(f.Text("name"), "All", StringComparison.OrdinalIgnoreCase)
                || (f.Text("name") != current && (GroupRows.Any(r => string.Equals(r.Text("Name"), f.Text("name"), StringComparison.OrdinalIgnoreCase))
                    || Store.Graphs.Any(g => string.Equals(g.Group, f.Text("name"), StringComparison.OrdinalIgnoreCase))))
                ? "A graph group with this name already exists." : null) { Owner = Owner };
        if (form.ShowDialog() != true) return;
        var name = form.Text("name");
        if (current is null) Store.AddRow("graph_groups", ("Name", name));
        else
        {
            foreach (var r in GroupRows.Where(r => r.Text("Name") == current)) r["Name"] = name;
            if (GroupRows.All(r => r.Text("Name") != name)) Store.AddRow("graph_groups", ("Name", name));
            foreach (var g in Store.Graphs.Where(g => g.Group == current)) g.Group = name;
        }
        Store.PersistSetupMisc();
        LoadTree(name);
    }

    private void DeleteGroup()
    {
        var group = Group;
        if (group == "All") return;
        if (Store.Graphs.Any(g => g.Group == group))
        {
            MessageWindow.ShowInfo(Owner, "Information", "This group still holds graphs. Move them out of it first.");
            return;
        }
        GroupRows.RemoveAll(r => r.Text("Name") == group);
        Store.PersistTables("graph_groups");
        LoadTree();
    }
}
