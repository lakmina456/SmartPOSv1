using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Win32;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

public enum ManagerRowKind { Saved, InProgress, Held }

/// <summary>
/// One Sales Invoice Manager row: a saved invoice, the bill still being entered on the billing screen
/// ("In Progress", first row in the reference), or a held bill.
/// </summary>
public sealed class ManagerRow
{
    public ManagerRowKind Kind { get; init; }
    public SavedInvoice? Invoice { get; init; }
    public HeldInvoice? HeldBill { get; init; }
    public string HoldNote { get; init; } = "";
    public string Number { get; init; } = "";
    public DateTime Date { get; init; }
    public decimal Total { get; init; }
    public decimal TaxTotal { get; init; }
    public decimal QuantityTotal { get; init; }
    public string PaymentStatus { get; init; } = "";
    public string InvoiceStatus { get; init; } = "";
    public decimal PendingAmount { get; init; }
    public string CashRegister { get; init; } = "";
    public string CustomerName { get; init; } = "";
    public string Mobile { get; init; } = "";
    public string PaymentMode { get; init; } = "";
    public string SalesExecutive { get; init; } = "";
    public string BusinessLocation { get; init; } = "";

    public static ManagerRow From(SavedInvoice i) => new()
    {
        Kind = ManagerRowKind.Saved,
        Invoice = i,
        HoldNote = i.HoldNote,
        Number = i.Number,
        Date = i.SavedAt,
        Total = i.Total,
        TaxTotal = i.TaxTotal,
        QuantityTotal = i.QuantityTotal,
        PaymentStatus = i.PaymentStatus,
        InvoiceStatus = i.InvoiceStatus,
        PendingAmount = i.PendingAmount,
        CashRegister = i.CashRegister,
        CustomerName = i.Customer,
        Mobile = i.CustomerMobile,
        PaymentMode = i.PaymentMode,
        SalesExecutive = i.SalesExecutive,
        BusinessLocation = i.BusinessLocation,
    };

    /// <summary>A bill that has no invoice number yet: the one in progress, or a held one.</summary>
    public static ManagerRow From(HeldInvoice bill, ManagerRowKind kind, DateTime date, Customer? customer, string location)
    {
        var linesTotal = bill.Lines.Sum(l => l.LineTotal);
        var ratio = linesTotal == 0 ? 0 : bill.Total / linesTotal;
        return new ManagerRow
        {
            Kind = kind,
            HeldBill = bill,
            Date = date,
            HoldNote = bill.HoldNote,
            Total = bill.Total,
            TaxTotal = Math.Round(bill.Lines.Sum(l => l.TaxAmount) * ratio, 2),
            QuantityTotal = bill.QuantityTotal,
            InvoiceStatus = kind == ManagerRowKind.InProgress ? "In Progress" : "Held",
            CashRegister = bill.CashRegister,
            CustomerName = customer?.Name ?? bill.Customer,
            Mobile = customer?.Mobile ?? "",
            SalesExecutive = bill.SalesExecutive,
            BusinessLocation = location,
        };
    }

    /// <summary>Text the Search box looks in.</summary>
    public bool Contains(string text) =>
        Number.Contains(text, StringComparison.OrdinalIgnoreCase) ||
        CustomerName.Contains(text, StringComparison.OrdinalIgnoreCase) ||
        Mobile.Contains(text, StringComparison.OrdinalIgnoreCase) ||
        CashRegister.Contains(text, StringComparison.OrdinalIgnoreCase) ||
        PaymentStatus.Contains(text, StringComparison.OrdinalIgnoreCase) ||
        InvoiceStatus.Contains(text, StringComparison.OrdinalIgnoreCase) ||
        PaymentMode.Contains(text, StringComparison.OrdinalIgnoreCase) ||
        SalesExecutive.Contains(text, StringComparison.OrdinalIgnoreCase) ||
        HoldNote.Contains(text, StringComparison.OrdinalIgnoreCase) ||
        Total.ToString("N2", CultureInfo.CurrentCulture).Contains(text, StringComparison.OrdinalIgnoreCase) ||
        Total.ToString("0.00", CultureInfo.InvariantCulture).Contains(text, StringComparison.OrdinalIgnoreCase);
}

/// <summary>
/// Sales Invoice Manager (02_Sales_Invoice_Manager/0007). Opened from the billing tool bar it is a maximized
/// window that lists the bill in progress, held bills and saved invoices, newest first. Opened from Composite
/// Sales Return it is a picker: a normal-size window with OK (F8) / Cancel that lists saved invoices only.
/// </summary>
public partial class SalesInvoiceManagerWindow : DialogBase
{
    private readonly SalesInvoiceManagerContext _context;
    private readonly bool _isPicker;
    private readonly List<ManagerRow> _rows = [];
    private readonly AutoGrid _auto;

    /// <summary>Sized to their content (0007), newest first. The columns after Mobile Number are past the picture's edge: assumed.</summary>
    private static readonly AutoColumn[] Columns =
    [
        new("Hold Invoice Note", "HoldNote"), new("Inv Number", "Number"),
        new("Invoice Date", "Date", "dd/MM/yyyy hh:mm", Sorted: ListSortDirection.Descending), new("Grand Total", "Total", "N2", Number: true),
        new("Tax Grand Total", "TaxTotal", "N2", Number: true), new("Total Item Qty", "QuantityTotal", "N2", Number: true),
        new("Payment Status", "PaymentStatus"), new("Invoice Status", "InvoiceStatus"), new("Invoice Pending Amount", "PendingAmount", "N2", Number: true),
        new("Cash Register", "CashRegister"), new("Customer Name", "CustomerName"), new("Mobile Number", "Mobile"), new("Payment Mode", "PaymentMode"),
        new("Sales Executive", "SalesExecutive"), new("Business Location", "BusinessLocation"),
    ];

    private string _searchText = "";
    private bool _ready;

    public SalesInvoiceManagerWindow(SalesInvoiceManagerContext context, bool isPicker)
    {
        InitializeComponent();
        Access.HideDenied(this, context.Store);
        _context = context;
        _isPicker = isPicker;
        _auto = new AutoGrid(InvoiceGrid);
        if (isPicker)
        {
            Title = "Select Sales Invoice";
            WindowState = WindowState.Normal;
            PickerButtons.Visibility = Visibility.Visible;
        }
        else if (context.IsHistory)
        {
            if (context.CashRegisterName is not null) Title = $"Sales Invoices of {context.CashRegisterName}";
            if (context.Customer is not null) Title = $"Sales Invoices of {context.Customer.Name}";
            // Item Sales History (07_Items/0060): the same manager, restored to about 800 x 552 over the Item Manager.
            WindowState = WindowState.Normal;
            Width = 800;
            Height = 552;
        }

        FromDate.SelectedDate = ToDate.SelectedDate = DateTime.Today;
        FromDate.SelectedDateChanged += (_, _) => { if (ApplyDateCheck.IsChecked == true) ApplyFilter(); };
        ToDate.SelectedDateChanged += (_, _) => { if (ApplyDateCheck.IsChecked == true) ApplyFilter(); };
        PreviewKeyDown += Window_PreviewKeyDown;

        _ready = true;
        Reload();
        Loaded += (_, _) => FocusGrid(InvoiceGrid);
    }

    public SavedInvoice? SelectedInvoice => SelectedRow?.Invoice;

    private ManagerRow? SelectedRow => InvoiceGrid.SelectedItem as ManagerRow;

    private StoreData Store => _context.Store;

    protected override void Accept()
    {
        if (!_isPicker)
        {
            View();
            return;
        }
        if (SelectedInvoice is not null) DialogResult = true;
    }

    // ================= List =================

    /// <summary>Rebuilds the rows from the store (after a cancel, delete, payment...) and keeps the selection.</summary>
    private void Reload()
    {
        var keep = SelectedRow;
        _rows.Clear();
        if (!_isPicker && !_context.IsHistory)
        {
            if (_context.InProgress?.Invoke() is { } bill)
                _rows.Add(ManagerRow.From(bill, ManagerRowKind.InProgress, DateTime.Now, Store.FindCustomer(bill.Customer),
                    _context.Register.Location.ShopName));
            foreach (var held in _context.Held)
                _rows.Add(ManagerRow.From(held, ManagerRowKind.Held, held.HeldAt, Store.FindCustomer(held.Customer),
                    _context.Register.Location.ShopName));
        }
        foreach (var invoice in Store.Invoices)
            if ((_context.ItemCode is null || invoice.Lines.Any(l => l.Product.Code == _context.ItemCode)) &&
                (_context.CashRegisterName is null || invoice.CashRegister == _context.CashRegisterName) &&
                (_context.Customer is null || invoice.CustomerInfo == _context.Customer || invoice.Customer == _context.Customer.Name))
                _rows.Add(ManagerRow.From(invoice));

        var again = keep is null ? null : _rows.FirstOrDefault(r =>
            (r.Invoice is not null && r.Invoice == keep.Invoice) ||
            (r.HeldBill is not null && r.HeldBill == keep.HeldBill) ||
            (r.Kind == ManagerRowKind.InProgress && keep.Kind == ManagerRowKind.InProgress));
        SelectAfterChange(again);
    }

    private void ApplyFilter()
    {
        if (!_ready) return;
        SelectAfterChange(SelectedRow);
    }

    private void SelectAfterChange(ManagerRow? preferred)
    {
        var shown = _rows.Where(Matches).OrderByDescending(r => r.Date).ToList();
        _auto.Show(Columns, shown, null);
        InvoiceGrid.SelectedItem = preferred is not null && shown.Contains(preferred) ? preferred : shown.FirstOrDefault();
        if (InvoiceGrid.SelectedItem is not null) InvoiceGrid.ScrollIntoView(InvoiceGrid.SelectedItem);
        RecordsText.Text = $"Total Records : {InvoiceGrid.Items.Count}";
        UpdateToolBar();
    }

    private bool Matches(ManagerRow row)
    {
        if (ApplyDateCheck.IsChecked == true)
        {
            var from = FromDate.SelectedDate ?? DateTime.MinValue;
            var to = (ToDate.SelectedDate ?? DateTime.MaxValue.Date.AddDays(-1)).AddDays(1);
            if (row.Date < from || row.Date >= to) return false;
        }

        // There are no web (online shop) orders in this build, so Web Order always shows an empty list.
        if (WebOrderCheck.IsChecked == true) return false;

        var cleared = ClearedCheck.IsChecked == true;
        var pending = PendingCheck.IsChecked == true;
        var delivered = DeliveredCheck.IsChecked == true;
        var notDelivered = NotDeliveredCheck.IsChecked == true;
        if (cleared || pending || delivered || notDelivered)
        {
            // Status filters list saved invoices only. Ticks in one group widen it (Cleared or Pending);
            // the two groups narrow each other (Pending and Not Delivered).
            if (row.Invoice is not { } invoice) return false;
            if ((cleared || pending) &&
                !((cleared && invoice.PaymentStatus == "Cleared") || (pending && invoice.PaymentStatus == "Pending")))
                return false;
            if ((delivered || notDelivered) &&
                (invoice.IsCanceled || !((delivered && invoice.IsDelivered) || (notDelivered && !invoice.IsDelivered))))
                return false;
        }

        return _searchText.Length == 0 || row.Contains(_searchText);
    }

    private void Filter_Changed(object sender, RoutedEventArgs e) => ApplyFilter();

    private void Search_Click(object sender, RoutedEventArgs e) => RunSearch();

    private void SearchBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        e.Handled = true;
        RunSearch();
    }

    /// <summary>Filters the list by the Search box and, when something matches, puts focus on the first match.</summary>
    private void RunSearch()
    {
        _searchText = SearchBox.Text.Trim();
        ApplyFilter();
        if (InvoiceGrid.Items.Count > 0) FocusGrid(InvoiceGrid);
    }

    /// <summary>"!" opens Advanced Search (behaviour_map 13). Clear Search inside that dialog resets filters.</summary>
    private void Reset_Click(object sender, RoutedEventArgs e)
    {
        var columns = new[]
        {
            "Invoice Number", "Customer Name", "Mobile", "Cash Register", "Payment Status",
            "Invoice Status", "Total", "Business Location", "Sales Executive",
        };
        var dialog = new AdvancedSearchWindow("Advanced Search", columns, SearchBox.Text) { Owner = this };
        if (dialog.ShowDialog() != true) return;
        if (dialog.Cleared)
        {
            _ready = false;
            SearchBox.Text = _searchText = "";
            ApplyDateCheck.IsChecked = ClearedCheck.IsChecked = PendingCheck.IsChecked = false;
            DeliveredCheck.IsChecked = NotDeliveredCheck.IsChecked = WebOrderCheck.IsChecked = false;
            FromDate.SelectedDate = ToDate.SelectedDate = DateTime.Today;
            _ready = true;
            ApplyFilter();
        }
        else
        {
            SearchBox.Text = _searchText = dialog.SearchText;
            ApplyFilter();
        }
        FocusGrid(InvoiceGrid);
    }

    /// <summary>"->" (F3): moves to the next invoice in the list, back to the top after the last one.</summary>
    private void Next_Click(object sender, RoutedEventArgs e) => SelectNext();

    private void SelectNext()
    {
        var count = InvoiceGrid.Items.Count;
        if (count == 0) return;
        InvoiceGrid.SelectedIndex = (InvoiceGrid.SelectedIndex + 1) % count;
        FocusGrid(InvoiceGrid);
    }

    private void InvoiceGrid_SelectionChanged(object sender, SelectionChangedEventArgs e) => UpdateToolBar();

    /// <summary>
    /// Original keeps most tiles enabled even with no row and shows Information/Error on click.
    /// State-dependent tiles (Delivered / Held) still grey when the selected row cannot use them.
    /// </summary>
    private void UpdateToolBar()
    {
        var row = SelectedRow;
        var invoice = row?.Invoice;
        var live = invoice is { IsCanceled: false };

        ViewTile.IsEnabled = true;
        CancelTile.IsEnabled = true;
        DeliveredTile.IsEnabled = row is null || (live && !invoice!.IsDelivered);
        NotDeliveredTile.IsEnabled = true;
        PrintTile.IsEnabled = PrintEstimateTile.IsEnabled = PrintChallanTile.IsEnabled = PdfTile.IsEnabled = true;
        CloneTile.IsEnabled = !_isPicker && _context.CloneToBilling is not null;
        DeleteTile.IsEnabled = true;
        EditTile.IsEnabled = true;
        ExportTile.IsEnabled = ExportFullTile.IsEnabled = true;
        ReceiveTile.IsEnabled = true;
        ChangeCustomerTile.IsEnabled = true;
        InvoiceKotsTile.IsEnabled = true;
        MarkHeldTile.IsEnabled = row?.Kind == ManagerRowKind.InProgress && _context.HoldInProgress is not null;
    }

    /// <summary>Shows the original empty-selection Information/Error box. Returns false when there is no row.</summary>
    private bool RequireRow(string message, string title = "Information")
    {
        if (SelectedRow is not null) return true;
        MessageWindow.ShowInfo(this, title, message);
        return false;
    }

    private bool RequireInvoice(string message, string title = "Information")
    {
        if (SelectedInvoice is not null) return true;
        MessageWindow.ShowInfo(this, title, message);
        return false;
    }

    // ================= Keys and mouse =================

    private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Handled) return;
        switch (e.Key)
        {
            case Key.Escape when !FromDate.IsDropDownOpen && !ToDate.IsDropDownOpen:
                Close();
                e.Handled = true;
                break;
            case Key.F3 when Keyboard.Modifiers == ModifierKeys.None:
                SelectNext();
                e.Handled = true;
                break;
            case Key.F when Keyboard.Modifiers == ModifierKeys.Control:
                SearchBox.Focus();
                SearchBox.SelectAll();
                e.Handled = true;
                break;
        }
    }

    private void InvoiceGrid_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (Keyboard.Modifiers != ModifierKeys.None) return;
        if (e.Key == Key.Enter)
        {
            Accept();
            e.Handled = true;
        }
        else if (e.Key == Key.Delete && !_isPicker && DeleteTile.IsEnabled)
        {
            DeleteSelected();
            e.Handled = true;
        }
    }

    private void InvoiceGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        // Only a double-click on a row opens it, not one on a column header or the scroll bar.
        if (ItemsControl.ContainerFromElement(InvoiceGrid, e.OriginalSource as DependencyObject) is DataGridRow) Accept();
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();

    private void Help_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(this, "Sales Invoice Manager",
            "Enter, F8 or double-click : view the selected invoice\n" +
            "Delete : delete the selected invoice\n" +
            "Ctrl+F : go to the Search box (Enter searches)\n" +
            "F3 or -> : next invoice\n" +
            "! : Advanced Search\n" +
            "Click a column heading to sort by it\n" +
            "Esc : close");

    // ================= Tool bar actions =================

    private void View_Click(object sender, RoutedEventArgs e) => View();

    /// <summary>Print Original Invoice: the Set Parameter Values window of the default invoice report with this invoice's number (14_Reports/0101).</summary>
    private void Print_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedInvoice is { } invoice) ReportRunner.PrintInvoice(this, Store, invoice, _context.Register);
    }

    /// <summary>Download Pdf: prints the invoice to "Microsoft Print to PDF", which asks where to save the file.</summary>
    private void Pdf_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedInvoice is { } invoice) ReportRunner.PdfInvoice(this, Store, invoice);
    }

    private void View()
    {
        if (!RequireRow("Please Select Record to View")) return;
        switch (SelectedRow)
        {
            case { Invoice: { } invoice }:
                if (!Access.Allows(this, Store, "Sales Invoice - View")) return;
                new InvoiceDetailsWindow(invoice, Store, _context.Register) { Owner = this }.ShowDialog();
                Reload();   // payments, delivery or a cancel may have changed on the details screen
                break;
            case { Kind: ManagerRowKind.InProgress }:
                MessageWindow.ShowInfo(this, Title,
                    "This invoice is still being billed. Close the Sales Invoice Manager to carry on with it.");
                break;
            case { Kind: ManagerRowKind.Held }:
                MessageWindow.ShowInfo(this, Title,
                    "This invoice is on hold. Pick it up with Pick Held Invoice (F7) on the billing screen.");
                break;
        }
    }

    private void CancelInvoice_Click(object sender, RoutedEventArgs e)
    {
        if (!RequireRow("Please Select Record to Cancel")) return;
        if (SelectedInvoice is not { IsCanceled: false } invoice) return;
        var money = invoice.PaidAmount > 0
            ? $"\nThe {Format(invoice.PaidAmount)} paid for it is taken back out of the cash register."
            : "";
        if (!MessageWindow.Confirm(this, "Cancel Invoice", $"Do you want to cancel invoice {invoice.Number}?{money}")) return;
        Try(() => Store.CancelInvoice(invoice));
        Reload();
    }

    private void MarkDelivered_Click(object sender, RoutedEventArgs e) => SetDelivered(true);

    private void MarkNotDelivered_Click(object sender, RoutedEventArgs e) => SetDelivered(false);

    private void SetDelivered(bool delivered)
    {
        if (!RequireRow(delivered
                ? "Please Select Record to Mark as Delivered."
                : "Please Select Record to Mark as Not Delivered."))
            return;
        if (SelectedInvoice is not { IsCanceled: false } invoice) return;
        if (delivered) DeliveryDetailsWindow.Deliver(this, Store, invoice);
        else Try(() => Store.SetInvoiceDelivered(invoice, false));
        Reload();
    }

    private void Clone_Click(object sender, RoutedEventArgs e)
    {
        if (!RequireInvoice("Please Select Invoice to Clone")) return;
        if (SelectedInvoice is not { } invoice || _context.CloneToBilling is null) return;
        // The billing screen asks to hold or cancel a bill in progress first; the items then go into a new bill.
        if (_context.CloneToBilling(invoice)) Close();
        else Reload();
    }

    private void Delete_Click(object sender, RoutedEventArgs e) => DeleteSelected();

    private void DeleteSelected()
    {
        if (!Access.Allows(this, Store, "Sales Invoice - Delete")) return;
        if (!RequireInvoice("Please Select Invoice to Delete")) return;
        if (SelectedInvoice is not { } invoice) return;
        var money = invoice is { IsCanceled: false, PaidAmount: > 0 }
            ? $"\nThe {Format(invoice.PaidAmount)} paid for it is taken back out of the cash register."
            : "";
        if (!MessageWindow.Confirm(this, "Delete Invoice",
                $"Do you want to delete invoice {invoice.Number}? This cannot be undone.{money}")) return;
        Try(() => Store.DeleteInvoice(invoice));
        Reload();
        FocusGrid(InvoiceGrid);
    }

    private void Missing_Click(object sender, RoutedEventArgs e)
    {
        var prefix = _context.Register.Location.DocumentPrefix;
        var missing = Store.MissingInvoiceNumbers(prefix);
        var series = Store.Invoices.Where(i => i.Number.StartsWith($"{prefix}-I", StringComparison.OrdinalIgnoreCase))
            .Select(i => i.Number).OrderBy(n => n, StringComparer.OrdinalIgnoreCase).ToList();
        var text = series.Count == 0
            ? $"No sales invoices have been saved with the prefix {prefix} yet."
            : missing.Count == 0
                ? $"There are no missing sales invoice numbers from {series[0]} to {series[^1]}."
                : $"These sales invoice numbers are missing (deleted):\n{string.Join(", ", missing.Take(40))}" +
                  (missing.Count > 40 ? $"\nand {missing.Count - 40} more." : "");
        MessageWindow.ShowInfo(this, "Missing Sales Invoice Numbers", text);
    }

    /// <summary>Receives, in cash, everything the selected invoice's customer still owes on their invoices.</summary>
    private void ReceiveForCustomer_Click(object sender, RoutedEventArgs e)
    {
        if (!RequireRow("Please Select Record to Receive Payment")) return;
        var row = SelectedRow;
        var customer = row?.Invoice?.CustomerInfo ?? (row is null ? null : Store.FindCustomer(row.CustomerName));
        if (customer is null)
        {
            MessageWindow.ShowWarning(this, "Receive Payment",
                "The selected invoice has no registered customer. Select an invoice with a customer.");
            return;
        }
        var due = Store.Invoices.Where(i => i.CustomerInfo == customer && i.PendingAmount > 0)
            .OrderBy(i => i.SavedAt).ToList();
        if (due.Count == 0)
        {
            MessageWindow.ShowInfo(this, "Receive Payment", $"{customer.Name} has no pending invoices.");
            return;
        }
        var total = due.Sum(i => i.PendingAmount);
        var register = _context.Register;
        if (!MessageWindow.Confirm(this, "Receive Payment",
                $"{customer.Name} owes {Format(total)} on {due.Count} invoice(s): {string.Join(", ", due.Select(i => i.Number))}.\n" +
                $"Receive {Format(total)} in cash into cash register {register.Name}?")) return;
        Try(() => Store.ReceivePendingPayments(due, register, DateTime.Now));
        Reload();
    }

    /// <summary>
    /// Deletes every saved invoice the current filters show (dates, status ticks, search). Asks with the count
    /// first, and needs at least one filter so a click can never empty the whole list.
    /// </summary>
    private void DeleteMatching_Click(object sender, RoutedEventArgs e)
    {
        var filtered = ApplyDateCheck.IsChecked == true || ClearedCheck.IsChecked == true || PendingCheck.IsChecked == true ||
                       DeliveredCheck.IsChecked == true || NotDeliveredCheck.IsChecked == true || _searchText.Length > 0;
        if (!filtered)
        {
            MessageWindow.ShowInfo(this, "Delete Sales Invoice With Matching Condition",
                "Set the condition first: tick Apply Date with a date range, tick a status, or search. " +
                "The invoices that match are then deleted.");
            return;
        }
        var matching = InvoiceGrid.Items.OfType<ManagerRow>().Select(r => r.Invoice).OfType<SavedInvoice>().ToList();
        var deletable = matching.Where(i => !i.HasReturns).ToList();
        if (deletable.Count == 0)
        {
            MessageWindow.ShowInfo(this, "Delete Sales Invoice With Matching Condition",
                matching.Count == 0 ? "No saved invoices match the condition." : "The matching invoices have sales returns, so they cannot be deleted.");
            return;
        }
        var skipped = matching.Count - deletable.Count;
        if (!MessageWindow.Confirm(this, "Delete Sales Invoice With Matching Condition",
                $"Do you want to delete the {deletable.Count} invoice(s) that match the condition? This cannot be undone." +
                (skipped > 0 ? $"\n{skipped} invoice(s) with sales returns are kept." : ""))) return;
        Try(() =>
        {
            foreach (var invoice in deletable) Store.DeleteInvoice(invoice);
        });
        Reload();
    }

    private void MarkHeld_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedRow?.Kind != ManagerRowKind.InProgress || _context.HoldInProgress is null) return;
        _context.HoldInProgress();
        Reload();
    }

    // ---- Print / Edit / Export / KOT / PDF / Change Customer (UI Wave A, E-030) ----

    private void PrintOriginal_Click(object sender, RoutedEventArgs e) => PrintSelected("Print Original Invoice");

    private void PrintEstimate_Click(object sender, RoutedEventArgs e) => PrintSelected("Print Invoice Estimate");

    private void PrintChallan_Click(object sender, RoutedEventArgs e) => PrintSelected("Print Delivery Challan");

    private void PrintSelected(string documentTitle)
    {
        if (!RequireInvoice("Please Select Invoice to Clone")) return;
        if (SelectedInvoice is not { } invoice) return;
        InvoicePrint.ShowDialog(this, documentTitle, invoice);
    }

    private void Edit_Click(object sender, RoutedEventArgs e)
    {
        if (!RequireInvoice("Please Select Invoice to Edit")) return;
        if (SelectedInvoice is not { } invoice) return;
        if (_context.EditInBilling is null)
        {
            MessageWindow.ShowInfo(this, Title, "Edit an invoice from the Sales Invoice Manager of the billing screen.");
            return;
        }
        // The billing screen says why it cannot, or asks to hold or cancel a bill in progress first.
        if (_context.EditInBilling(invoice)) Close();
        else Reload();
    }

    private void ExportGrn_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedInvoice is null)
        {
            MessageWindow.ShowInfo(this, "Error", "Please select invoice to export item.");
            return;
        }
        var invoice = SelectedInvoice;
        var rows = invoice.Lines.Select((l, i) => new
        {
            SNo = i + 1,
            l.Product.Code,
            l.Product.Name,
            l.Quantity,
            Unit = l.Product.Unit,
            l.UnitPrice,
            l.LineTotal,
        }).ToList();
        CsvExport.Save(this, "Export Sales Invoice Item For GRN",
            $"GRN_Export_{invoice.Number}.csv",
            [
                new ReportColumn("S No.", "SNo", 60, true),
                new ReportColumn("Barcode", "Code", 120),
                new ReportColumn("Item Name", "Name", 220),
                new ReportColumn("Qty", "Quantity", 80, true),
                new ReportColumn("Unit", "Unit", 80),
                new ReportColumn("Unit Price", "UnitPrice", 100, true),
                new ReportColumn("Total", "LineTotal", 100, true),
            ],
            rows);
    }

    private void ClearCart_Click(object sender, RoutedEventArgs e)
    {
        if (!RequireInvoice("Please Select Invoice to Clone")) return;
        if (!MessageWindow.Confirm(this, "Clear Old Shopping Cart",
                "Clear old shopping cart entries linked to the selected invoice?"))
            return;
        MessageWindow.ShowInfo(this, "Clear Old Shopping Cart", "There are no old shopping cart entries.");
    }

    private void ChangeCustomer_Click(object sender, RoutedEventArgs e)
    {
        if (!RequireInvoice("Please Select Invoice to Clone")) return;
        if (SelectedInvoice is not { IsCanceled: false } invoice) return;
        var picker = new CustomerManagerWindow(Store) { Owner = this };
        if (picker.ShowDialog() != true || picker.Picked is not { } customer) return;
        Try(() => Store.ChangeInvoiceCustomer(invoice, customer));
        Reload();
    }

    private void InvoiceKots_Click(object sender, RoutedEventArgs e)
    {
        if (!RequireInvoice("Please Select Invoice to Clone")) return;
        new KotListWindow("Show Invoice KOTs", SelectedInvoice!.Number) { Owner = this }.ShowDialog();
    }

    private void AllKots_Click(object sender, RoutedEventArgs e)
    {
        // Original empty-selection also used the Clone wording for this tile (button_audit).
        if (SelectedRow is null)
        {
            MessageWindow.ShowInfo(this, "Information", "Please Select Invoice to Clone");
            return;
        }
        new KotListWindow("Show All KOTs", null) { Owner = this }.ShowDialog();
    }

    private void DownloadPdf_Click(object sender, RoutedEventArgs e)
    {
        if (!RequireInvoice("Please Select Invoice to Clone")) return;
        if (SelectedInvoice is not { } invoice) return;
        var dialog = new SaveFileDialog
        {
            Title = "Download Pdf",
            FileName = $"{invoice.Number}.pdf",
            Filter = "PDF file (*.pdf)|*.pdf",
        };
        if (dialog.ShowDialog(this) != true) return;
        try
        {
            // UI shell: write a plain-text stand-in until a real PDF template exists.
            var body = InvoicePrint.BuildPlainText(invoice);
            File.WriteAllText(dialog.FileName, body);
            MessageWindow.ShowInfo(this, "Download Pdf", $"Saved to {dialog.FileName}.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageWindow.ShowWarning(this, "Download Pdf", $"The file could not be written: {ex.Message}");
        }
    }

    /// <summary>Runs a store action and shows its refusal (returns on the invoice, already canceled...) as a warning.</summary>
    private void Try(Action action)
    {
        try
        {
            action();
        }
        catch (InvalidOperationException ex)
        {
            MessageWindow.ShowWarning(this, Title, ex.Message);
        }
    }
}
