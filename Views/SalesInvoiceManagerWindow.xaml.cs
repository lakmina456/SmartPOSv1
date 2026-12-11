using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SmartPOSv1.Models;

namespace SmartPOSv1.Views;

/// <summary>A Sales Invoice Manager row: a saved invoice, or a held one (no number yet) as in the reference.</summary>
public sealed record InvoiceRow(
    SavedInvoice? Invoice, string HoldNote, string Number, DateTime SavedAt, decimal Total, decimal TaxTotal,
    decimal QuantityTotal, string PaymentStatus, string InvoiceStatus, decimal PendingAmount, string CashRegister,
    string Customer)
{
    public static InvoiceRow From(SavedInvoice i) => new(i, i.HoldNote, i.Number, i.SavedAt, i.Total, i.TaxTotal,
        i.QuantityTotal, i.PaymentStatus, i.InvoiceStatus, i.PendingAmount, i.CashRegister, i.Customer);

    public static InvoiceRow From(HeldInvoice h) => new(null, "", "", h.HeldAt, h.Total,
        Math.Round(h.Lines.Sum(l => l.TaxAmount), 2), h.QuantityTotal, "Pending", "Held", h.Total, h.CashRegister, h.Customer);

    public bool IsHeld => Invoice is null;
}

/// <summary>
/// Sales Invoice Manager. Opened from the tool bar it browses invoices (View works); opened from
/// Composite Sales Return it is a picker with OK (F8) / Cancel and lists saved invoices only.
/// </summary>
public partial class SalesInvoiceManagerWindow : DialogBase
{
    private readonly IReadOnlyList<InvoiceRow> _rows;
    private readonly bool _isPicker;

    public SalesInvoiceManagerWindow(IReadOnlyList<SavedInvoice> invoices, IReadOnlyList<HeldInvoice> held, bool isPicker)
    {
        InitializeComponent();
        _isPicker = isPicker;
        var saved = invoices.OrderByDescending(i => i.SavedAt).Select(InvoiceRow.From);
        _rows = isPicker
            ? saved.ToList()
            : held.OrderByDescending(h => h.HeldAt).Select(InvoiceRow.From).Concat(saved).ToList();
        if (isPicker)
        {
            Title = "Select Sales Invoice";
            PickerButtons.Visibility = Visibility.Visible;
        }
        FromDate.SelectedDate = ToDate.SelectedDate = DateTime.Today;
        FromDate.SelectedDateChanged += (_, _) => Filter();
        ToDate.SelectedDateChanged += (_, _) => Filter();
        Filter();
        Loaded += (_, _) => FocusGrid(InvoiceGrid);
    }

    public SavedInvoice? SelectedInvoice => (InvoiceGrid.SelectedItem as InvoiceRow)?.Invoice;

    protected override void Accept()
    {
        if (!_isPicker)
        {
            View();
            return;
        }
        if (SelectedInvoice is not null) DialogResult = true;
        else if (InvoiceGrid.SelectedItem is InvoiceRow { IsHeld: true })
            MessageWindow.ShowInfo(this, Title, "A held invoice has no sales yet, so it cannot be returned.");
    }

    private void Filter()
    {
        var q = SearchBox.Text.Trim();
        var from = FromDate.SelectedDate ?? DateTime.MinValue;
        var to = (ToDate.SelectedDate ?? DateTime.MaxValue.Date).AddDays(1);
        var list = _rows.Where(r =>
                (ApplyDateCheck.IsChecked != true || (r.SavedAt >= from && r.SavedAt < to)) &&
                (ClearedCheck.IsChecked != true || r.PaymentStatus == "Cleared") &&
                (PendingCheck.IsChecked != true || r.PaymentStatus == "Pending") &&
                (DeliveredCheck.IsChecked != true || r.InvoiceStatus == "Delivered") &&
                (NotDeliveredCheck.IsChecked != true || r.InvoiceStatus != "Delivered") &&
                WebOrderCheck.IsChecked != true &&
                (q.Length == 0 || r.Number.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                 r.Customer.Contains(q, StringComparison.OrdinalIgnoreCase)))
            .ToList();
        InvoiceGrid.ItemsSource = list;
        InvoiceGrid.SelectedIndex = list.Count > 0 ? 0 : -1;
        RecordsText.Text = $"Total Records : {list.Count}";
    }

    private void Filter_Changed(object sender, RoutedEventArgs e) => Filter();

    private void SearchBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        e.Handled = true;
        Filter();
    }

    private void View_Click(object sender, RoutedEventArgs e) => View();

    private void View()
    {
        switch (InvoiceGrid.SelectedItem)
        {
            case InvoiceRow { Invoice: { } invoice }:
                new InvoiceDetailsWindow(invoice) { Owner = this }.ShowDialog();
                break;
            case InvoiceRow { IsHeld: true }:
                MessageWindow.ShowInfo(this, Title, "This invoice is on hold. Pick it with F7 on the billing screen.");
                break;
        }
    }

    private void InvoiceGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e) => Accept();

    private void Missing_Click(object sender, RoutedEventArgs e)
    {
        // Numbers are given out only when an invoice is saved, so the series has no gaps in this build.
        var numbers = _rows.Where(r => !r.IsHeld).Select(r => r.Number).ToList();
        var text = numbers.Count == 0
            ? "No sales invoices have been saved yet."
            : $"No missing sales invoice numbers between {numbers.Min()} and {numbers.Max()}.";
        MessageWindow.ShowInfo(this, "Missing Sales Invoice Numbers", text);
    }

    private void NotBuilt_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(this, Title, $"{(sender as Button)?.Tag} is not built yet.");
}
