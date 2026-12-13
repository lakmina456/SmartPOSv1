using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>One seeded report row for Set-Up &gt; Reports (UI shell until report engine exists).</summary>
public sealed record ReportDefRow(string Name, string Description, string Group, bool Active = true);

/// <summary>
/// Set-Up &gt; Reports (p1_14_Reports): group tree + Name/Description list + toolbar shells.
/// Sample defs only — Run opens a ListReportWindow stand-in.
/// </summary>
public partial class ReportsManagerView : UserControl, ISetUpPage
{
    private static readonly string[] Groups =
    [
        "All", "Analytical", "Appointment", "Batch", "Category", "Coupon", "Drill Down",
        "FinancialTransaction", "Graph", "GST", "ItemUserField", "KOT", "LoadingDocument",
        "Make And Break", "Package", "Purchase", "Sales", "SalesInvoice", "SalesReturn",
        "Scheduler", "SMS", "Stickers", "Stock", "SupplierCheque", "Tax", "Text",
        "TimeInTimeOut", "TimeToken",
    ];

    private static readonly ReportDefRow[] Seed =
    [
        new("Sales Stock Value", "Stock value of items sold", "Sales"),
        new("Brand Wise Sales Report", "Sales grouped by brand", "Sales"),
        new("Date Wise Profit Analysis Report-Graph", "Profit by date (graph)", "Graph"),
        new("Brand Wise Stock In Date Range", "Stock by brand in a date range", "Stock"),
        new("Cash Register Amount Details", "Cash / card / coupon in a register", "Sales"),
        new("GST Sales Summary", "GST summary of sales invoices", "GST"),
        new("Purchase Order Pending", "Open purchase orders", "Purchase"),
        new("Sales Return Register", "Sales returns by date", "SalesReturn"),
        new("Inactive Sample Report", "Hidden unless Show Inactive is ticked", "Sales", Active: false),
    ];

    private readonly SetUpContext _context;
    private List<ReportDefRow> _matches = [];
    private string _searchText = "";
    private string _group = "All";
    private int _page;

    public ReportsManagerView(SetUpContext context)
    {
        InitializeComponent();
        _context = context;
        foreach (var g in Groups)
            GroupTree.Items.Add(new TreeViewItem { Header = g, IsExpanded = g == "All", IsSelected = g == "All" });
        PreviewKeyDown += View_PreviewKeyDown;
        Loaded += (_, _) => Reload();
    }

    private Window Owner => Window.GetWindow(this)!;
    private ReportDefRow? Selected => ReportGrid.SelectedItem as ReportDefRow;

    public void Refresh() => Reload(Selected);

    private void Reload(ReportDefRow? keep = null)
    {
        IEnumerable<ReportDefRow> list = Seed;
        if (InactiveCheck.IsChecked != true) list = list.Where(r => r.Active);
        if (_group is not ("All" or "") && AllUnderGroupCheck.IsChecked == true)
            list = list.Where(r => r.Group.Equals(_group, StringComparison.OrdinalIgnoreCase));
        if (_searchText.Length > 0)
            list = list.Where(r => r.Name.Contains(_searchText, StringComparison.OrdinalIgnoreCase) ||
                                   r.Description.Contains(_searchText, StringComparison.OrdinalIgnoreCase));
        _matches = list.OrderBy(r => r.Name, StringComparer.OrdinalIgnoreCase).ToList();
        const int pageSize = 17;
        var pageCount = Math.Max(1, (_matches.Count + pageSize - 1) / pageSize);
        if (_page >= pageCount) _page = pageCount - 1;
        var pageRows = _matches.Skip(_page * pageSize).Take(pageSize).ToList();
        ReportGrid.ItemsSource = pageRows;
        ReportGrid.SelectedItem = keep is not null && pageRows.Contains(keep) ? keep : pageRows.FirstOrDefault();
        RecordsText.Text = $"Showing \"{_matches.Count}\" Records";
        NextPageLink.Visibility = _matches.Count > pageSize ? Visibility.Visible : Visibility.Collapsed;
        UpdateTiles();
    }

    private void UpdateTiles()
    {
        var on = Selected is not null;
        ModifyTile.IsEnabled = DeleteTile.IsEnabled = CloneTile.IsEnabled = RunTile.IsEnabled =
            ActivateTile.IsEnabled = DeactivateTile.IsEnabled = on;
    }

    private void GroupTree_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
    {
        if (GroupTree.SelectedItem is TreeViewItem item)
        {
            _group = item.Header?.ToString() ?? "All";
            _page = 0;
            Reload();
        }
    }

    private void Filter_Click(object sender, RoutedEventArgs e) { _page = 0; Reload(Selected); }

    private void Search_Click(object sender, RoutedEventArgs e)
    {
        _searchText = SearchBox.Text.Trim();
        _page = 0;
        Reload();
    }

    private void SearchBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        Search_Click(sender, e);
        e.Handled = true;
    }

    private void Reset_Click(object sender, RoutedEventArgs e)
    {
        SearchBox.Text = _searchText = "";
        _page = 0;
        Reload();
    }

    private void Next_Click(object sender, RoutedEventArgs e)
    {
        var text = SearchBox.Text.Trim();
        if (text.Length == 0 || _matches.Count == 0) return;
        var start = Selected is { } cur ? _matches.IndexOf(cur) : -1;
        for (var i = 1; i <= _matches.Count; i++)
        {
            var row = _matches[(start + i) % _matches.Count];
            if (!(row.Name + " " + row.Description).Contains(text, StringComparison.OrdinalIgnoreCase)) continue;
            const int pageSize = 17;
            _page = _matches.IndexOf(row) / pageSize;
            Reload(row);
            return;
        }
        MessageWindow.ShowInfo(Owner, "Reports", $"No report matches \"{text}\".");
    }

    private void NextPage_Click(object sender, RoutedEventArgs e)
    {
        const int pageSize = 17;
        if ((_page + 1) * pageSize >= _matches.Count) _page = 0;
        else _page++;
        Reload();
    }

    private void ReportGrid_SelectionChanged(object sender, SelectionChangedEventArgs e) => UpdateTiles();

    private void ReportGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e) => Run_Click(sender, e);

    private void Run_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is not { } report) return;
        var sample = new List<ReportDefRow>
        {
            new("Sample row 1", "Placeholder data", report.Group),
            new("Sample row 2", "Placeholder data", report.Group),
        };
        new ListReportWindow(report.Name, report.Description + " (sample stand-in until the report engine is built)",
        [
            new ReportColumn("Column", "Name", 200), new ReportColumn("Value", "Description", 260),
        ], sample) { Owner = Owner }.ShowDialog();
    }

    private void Reload_Click(object sender, RoutedEventArgs e)
    {
        _page = 0;
        Reload();
        MessageWindow.ShowInfo(Owner, "Reload System Reports", "System report list reloaded (in-memory sample set).");
    }

    private void Shell_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(Owner, "Reports",
            $"{(sender as Button)?.ToolTip} opens when the report designer is built.");

    private void View_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.F && Keyboard.Modifiers == ModifierKeys.Control)
        {
            SearchBox.Focus();
            SearchBox.SelectAll();
            e.Handled = true;
        }
        else if (e.Key == Key.F3)
        {
            Next_Click(sender, e);
            e.Handled = true;
        }
    }

    private void Help_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(Owner, "Shortcut keys",
            "Enter / double-click : Run report\nCtrl+F : Search\nF3 : Next match\n" +
            "Ctrl+PageUp / Ctrl+PageDown : Set-Up pages");
}
