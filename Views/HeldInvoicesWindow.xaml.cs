using System.Windows;
using System.Windows.Input;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>Pick Held Invoice (F7): list of held invoices with date and text filters.</summary>
public partial class HeldInvoicesWindow : DialogBase
{
    private sealed record Row(HeldInvoice Invoice, string Note, string Customer, string Mobile, string BillingMobile)
    {
        public string CashRegister => Invoice.CashRegister;
        public DateTime HeldAt => Invoice.HeldAt;
        public string SalesExecutive => Invoice.SalesExecutive;
        public decimal Quantity => Invoice.QuantityTotal;
        public decimal Total => Invoice.Total;
    }

    /// <summary>In the original's order (0024, D661); what follows its Grand Total is not known, so the last two are our own.</summary>
    private static readonly AutoColumn[] Columns =
    [
        new("Hold Note", "Note"), new("Customer Name", "Customer", FixedWidth: 120), new("Mobile Number", "Mobile"), new("Billing Mobile Number", "BillingMobile"),
        new("Cash Register", "CashRegister"), new("Total Item Qty", "Quantity", "N2", Number: true),
        new("Grand Total", "Total", "N2", Number: true), new("Held At", "HeldAt", "dd/MM/yyyy HH:mm"), new("Sales Executive", "SalesExecutive"),
    ];

    private readonly IReadOnlyList<Row> _all;
    private readonly AutoGrid _auto;
    private readonly string _olderText = "";
    private bool _ready;

    public HeldInvoicesWindow(StoreData store)
    {
        InitializeComponent();
        _auto = new AutoGrid(InvoiceGrid);
        _all = store.PickableHeldInvoices.Select(h =>
        {
            var customer = store.Customers.FirstOrDefault(c => c.Name == h.Customer);
            return new Row(h, h.HoldNote, h.Customer, customer?.Mobile ?? "", customer?.BillingMobile ?? "");
        }).ToList();
        if (store.HeldInvoices.Count - _all.Count is > 0 and var older)
            _olderText = $"        Held more than {store.Settings.HoldDays} day(s) ago, not listed : {older}";
        FromDate.SelectedDate = DateTime.Today;
        ToDate.SelectedDate = DateTime.Today;
        _ready = true;
        ApplyFilter();
        Loaded += (_, _) => FocusSelectedRow();
    }

    public HeldInvoice? SelectedInvoice => (InvoiceGrid.SelectedItem as Row)?.Invoice;

    protected override void Accept()
    {
        if (SelectedInvoice is not null) DialogResult = true;
    }

    private void Filter_Changed(object sender, RoutedEventArgs e) => ApplyFilter();

    private void ApplyFilter()
    {
        if (!_ready) return;
        IEnumerable<Row> rows = _all;
        if (ApplyDateCheck.IsChecked == true)
        {
            var from = FromDate.SelectedDate ?? DateTime.MinValue;
            var to = (ToDate.SelectedDate ?? DateTime.MaxValue.AddDays(-1)).AddDays(1);
            rows = rows.Where(h => h.HeldAt >= from && h.HeldAt < to);
        }
        var text = SearchBox.Text.Trim();
        if (text.Length > 0)
            rows = rows.Where(h => new[] { h.Note, h.Customer, h.Mobile, h.BillingMobile, h.CashRegister, h.SalesExecutive }
                .Any(v => v.Contains(text, StringComparison.OrdinalIgnoreCase)));
        var list = rows.ToList();
        _auto.Show(Columns, list, null);
        if (list.Count > 0) InvoiceGrid.SelectedIndex = list.Count - 1;
        RecordsText.Text = $"Total Records : {list.Count}{_olderText}";
    }

    private void FocusSelectedRow()
    {
        if (InvoiceGrid.SelectedItem is null) return;
        InvoiceGrid.Focus();
        InvoiceGrid.CurrentCell = new System.Windows.Controls.DataGridCellInfo(InvoiceGrid.SelectedItem, InvoiceGrid.Columns[0]);
    }

    private void Search_Click(object sender, RoutedEventArgs e)
    {
        ApplyFilter();
        FocusSelectedRow();
    }

    private void TableSearch_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        e.Handled = true;
        Search_Click(sender, e);
    }

    private void Clear_Click(object sender, RoutedEventArgs e)
    {
        SearchBox.Text = "";
        Search_Click(sender, e);
    }

    /// <summary>The list holds only matches, so the next match is the next row.</summary>
    private void Next_Click(object sender, RoutedEventArgs e)
    {
        if (InvoiceGrid.Items.Count == 0) return;
        InvoiceGrid.SelectedIndex = (InvoiceGrid.SelectedIndex + 1) % InvoiceGrid.Items.Count;
        FocusSelectedRow();
    }

    private void InvoiceGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e) => Accept();

    private void InvoiceGrid_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (PickOnSelectionCheck.IsChecked == true && Mouse.LeftButton == MouseButtonState.Pressed) Accept();
    }
}
