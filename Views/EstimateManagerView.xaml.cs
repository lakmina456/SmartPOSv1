using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>
/// Set-Up &gt; Estimates (18_SetUp_Page3/0205, behaviour_map p3_08_Estimates): list of saved quotations.
/// Billing F11 / Pay Now Save Estimate add rows here. No stock or cash movement.
/// </summary>
public partial class EstimateManagerView : UserControl, ISetUpPage
{
    private readonly SetUpContext _context;
    private readonly AutoGrid _auto;
    private List<SavedEstimate> _matches = [];
    private string _searchText = "";

    public EstimateManagerView(SetUpContext context)
    {
        InitializeComponent();
        _auto = new AutoGrid(EstimateGrid);
        _context = context;
        Access.HideDenied(this, context.Store);
        FromDate.SelectedDate = DateTime.Today;
        ToDate.SelectedDate = DateTime.Today;
        PreviewKeyDown += View_PreviewKeyDown;
        Loaded += (_, _) => FocusList();
    }

    private static readonly AutoColumn[] Columns =
    [
        new("Business Location", "BusinessLocation"), new("Estimate Number", "EstimateNumber"),
        new("Estimate Date", "EstimateDate", "dd/MM/yyyy hh:mm tt", Sorted: System.ComponentModel.ListSortDirection.Descending),
        new("Grand Total", "GrandTotal", "N2", Number: true), new("Tax Grand Total", "TaxGrandTotal", "N2", Number: true),
        new("Total Item Qty", "TotalItemQty", "N2", Number: true), new("Customer Name", "CustomerName"),
        new("Mobile Number", "MobileNumber"), new("Billing Mobile Number", "BillingMobileNumber"),
        new("Invoice Note", "InvoiceNote"), new("Hold Note", "HoldNote"), new("Invoice Status", "InvoiceStatus", Fill: true),
    ];

    private StoreData Store => _context.Store;
    private SavedEstimate? Selected => EstimateGrid.SelectedItem as SavedEstimate;
    private Window Owner => Window.GetWindow(this)!;

    public void Refresh() => Reload(Selected);

    private void Reload(SavedEstimate? keep = null)
    {
        IEnumerable<SavedEstimate> list = Store.Estimates;
        if (DateRangeCheck.IsChecked == true)
        {
            var from = (FromDate.SelectedDate ?? DateTime.MinValue).Date;
            var to = (ToDate.SelectedDate ?? DateTime.MaxValue.AddDays(-1)).Date.AddDays(1);
            list = list.Where(e => e.SavedAt >= from && e.SavedAt < to);
        }
        if (_searchText.Length > 0)
            list = list.Where(e => Contains(e.Number) || Contains(e.Customer) || Contains(e.BusinessLocation) ||
                                   Contains(e.Note) || Contains(e.Total.ToString("N2", CultureInfo.CurrentCulture)));
        _matches = list.OrderByDescending(e => e.SavedAt).ToList();
        _auto.Show(Columns, _matches, null);
        EstimateGrid.SelectedItem = keep is not null && _matches.Contains(keep) ? keep : _matches.FirstOrDefault();
        RecordsText.Text = $"Total Records : {_matches.Count}";
        UpdateTiles();
    }

    private bool Contains(string text) => text.Contains(_searchText, StringComparison.OrdinalIgnoreCase);

    private void UpdateTiles()
    {
        var on = Selected is not null;
        ViewTile.IsEnabled = DeleteTile.IsEnabled = CloneTile.IsEnabled = ConvertTile.IsEnabled =
            PrintTile.IsEnabled = KotTile.IsEnabled = on;
    }

    private void FocusList()
    {
        EstimateGrid.Focus();
        if (EstimateGrid.SelectedItem is null) return;
        EstimateGrid.ScrollIntoView(EstimateGrid.SelectedItem);
        EstimateGrid.CurrentCell = new DataGridCellInfo(EstimateGrid.SelectedItem, EstimateGrid.Columns[0]);
    }

    private void EstimateGrid_SelectionChanged(object sender, SelectionChangedEventArgs e) => UpdateTiles();

    private void Filter_Changed(object sender, RoutedEventArgs e) => Reload(Selected);
    private void Filter_Changed(object? sender, SelectionChangedEventArgs e)
    {
        if (IsLoaded && DateRangeCheck.IsChecked == true) Reload(Selected);
    }

    private void Search_Click(object sender, RoutedEventArgs e)
    {
        _searchText = SearchBox.Text.Trim();
        Reload();
        FocusList();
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
        DateRangeCheck.IsChecked = false;
        Reload();
        FocusList();
    }

    private void Next_Click(object sender, RoutedEventArgs e)
    {
        var text = SearchBox.Text.Trim();
        if (text.Length == 0 || _matches.Count == 0) return;
        var start = Selected is { } current ? _matches.IndexOf(current) : -1;
        for (var i = 1; i <= _matches.Count; i++)
        {
            var row = _matches[(start + i) % _matches.Count];
            if (!(row.Number + " " + row.Customer + " " + row.Note).Contains(text, StringComparison.OrdinalIgnoreCase))
                continue;
            EstimateGrid.SelectedItem = row;
            FocusList();
            return;
        }
        MessageWindow.ShowInfo(Owner, "Estimates", $"No estimate matches \"{text}\".");
    }

    private void View_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is not { } estimate || !Access.Allows(Owner, Store, "Estimate - View")) return;
        ShowReport(estimate);
    }

    private void ShowReport(SavedEstimate estimate)
    {
        var rows = estimate.Lines.Select((l, i) => new
        {
            SNo = i + 1,
            l.Product.Code,
            Name = l.Product.Name,
            l.Quantity,
            Price = l.UnitPrice,
            Total = l.LineTotal,
        }).ToList();
        new ListReportWindow($"Estimate {estimate.Number}",
            $"{estimate.Customer} · {estimate.SavedAt:dd/MM/yyyy HH:mm} · Total {estimate.Total:N2}",
            [
                new ReportColumn("S No.", "SNo", 60, true), new ReportColumn("Barcode", "Code", 100),
                new ReportColumn("Item Name", "Name", 220), new ReportColumn("Qty", "Quantity", 70, true, "0.###"),
                new ReportColumn("Unit Price", "Price", 100, true, "N2"), new ReportColumn("Total", "Total", 100, true, "N2"),
            ], rows) { Owner = Owner }.ShowDialog();
        FocusList();
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is not { } estimate || !Access.Allows(Owner, Store, "Estimate - Delete")) return;
        if (!MessageWindow.Confirm(Owner, "Delete Estimate", $"Delete estimate {estimate.Number}?")) return;
        var index = _matches.IndexOf(estimate);
        if (!Try(() => Store.DeleteEstimate(estimate), "Delete Estimate")) return;
        _context.Messages.Add($"Estimate {estimate.Number} deleted.");
        Reload();
        if (_matches.Count > 0) EstimateGrid.SelectedItem = _matches[Math.Min(index, _matches.Count - 1)];
        FocusList();
    }

    private void Clone_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is not { } estimate) return;
        var number = Store.PeekEstimateNumber(_context.Register.Location);
        SavedEstimate? clone = null;
        if (!Try(() => clone = Store.SaveEstimate(number, estimate.Lines, estimate.InvoiceDiscount, estimate.Customer,
                _context.Register, DateTime.Now, estimate.SalesExecutive, estimate.Note), "Clone Estimate") || clone is null) return;
        _context.Messages.Add($"Estimate {clone.Number} cloned from {estimate.Number}.");
        Reload(clone);
        FocusList();
    }

    /// <summary>Runs a save or delete. A failure changed nothing; its reason is shown.</summary>
    private bool Try(Action action, string title)
    {
        try
        {
            action();
            return true;
        }
        catch (InvalidOperationException ex)
        {
            MessageWindow.ShowWarning(Owner, title, ex.Message);
            FocusList();
            return false;
        }
    }

    /// <summary>UI shell: save as a Credit invoice from the estimate lines, then remove the estimate.</summary>
    private void Convert_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is not { } estimate) return;
        if (!MessageWindow.Confirm(Owner, "Convert Estimate To Invoice",
                $"Convert estimate {estimate.Number} to a sales invoice?\nPayment stays Credit until Pay Now / Receive Payment."))
        {
            FocusList();
            return;
        }
        SavedInvoice? invoice = null;
        if (!Try(() => invoice = Store.ConvertEstimate(estimate, _context.Register, DateTime.Now), "Convert Estimate To Invoice") ||
            invoice is null) return;
        _context.Messages.Add($"Estimate converted to invoice {invoice.Number}.");
        MessageWindow.ShowInfo(Owner, "Convert Estimate To Invoice",
            $"Invoice {invoice.Number} created (Credit / pending). Open Sales Invoices to view it.");
        Reload();
        FocusList();
    }

    private void Print_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is not { } estimate) return;
        InvoicePrint.ShowEstimateDialog(Owner, "Print Estimate", estimate);
        FocusList();
    }

    private void EstimateKots_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is not { } estimate) return;
        new KotListWindow("Show Estimate KOTs", estimate.Number) { Owner = Owner }.ShowDialog();
        FocusList();
    }

    private void AllKots_Click(object sender, RoutedEventArgs e)
    {
        new KotListWindow("Show All Estimate KOTs", null) { Owner = Owner }.ShowDialog();
        FocusList();
    }

    private void EstimateGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (e.OriginalSource is DependencyObject source && FindRow(source) is null) return;
        View_Click(sender, e);
    }

    private static DataGridRow? FindRow(DependencyObject? node)
    {
        while (node is not null and not DataGridRow) node = System.Windows.Media.VisualTreeHelper.GetParent(node);
        return node as DataGridRow;
    }

    private void EstimateGrid_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        switch (e.Key)
        {
            case Key.Enter: View_Click(sender, e); e.Handled = true; break;
            case Key.Delete: Delete_Click(sender, e); e.Handled = true; break;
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
        else if (e.Key == Key.F3)
        {
            Next_Click(sender, e);
            e.Handled = true;
        }
    }

    private void Help_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(Owner, "Shortcut keys",
            "Enter : View Estimate\nDelete : Delete Estimate\nCtrl+F : Search\nF3 : Next matching estimate\n" +
            "Ctrl+PageUp / Ctrl+PageDown : Set-Up pages");
}
