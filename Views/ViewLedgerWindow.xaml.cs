using System.Globalization;
using System.Windows;
using System.Windows.Input;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>
/// View Ledger (02_Sales_Invoice_Manager/0010): a customer's account for a date range, opened with Customer
/// Ledger on Sales Invoice Details. The dates start on the invoice date, as in the reference.
/// Opening balance = debits less credits before From; closing balance = opening + debits − credits in the range.
/// </summary>
public partial class ViewLedgerWindow : DialogBase
{
    /// <summary>The original keeps the date column at 141 and sizes the others; GSTNumber takes the free room (0010, purchase-return/18).</summary>
    private static readonly AutoColumn[] Columns =
    [
        new("Transaction Date", "Date", "dd/MM/yyyy hh:mm tt", FixedWidth: 141),
        new("Credit Amount", "Credit", "N2", Number: true, Sortable: false), new("Debit Amount", "Debit", "N2", Number: true, Sortable: false),
        new("Narration Text", "Narration", Sortable: false), new("Document Type", "DocumentType"), new("GSTNumber", "GstNumber", Fill: true),
    ];

    private readonly IReadOnlyList<LedgerEntry> _entries;
    private readonly AutoGrid _auto;

    public ViewLedgerWindow(Customer customer, StoreData store, DateTime date)
    {
        InitializeComponent();
        _auto = new AutoGrid(LedgerGrid);
        _entries = store.CustomerLedger(customer);
        AccountBox.Text = customer.LedgerAccount;
        FromDate.SelectedDate = ToDate.SelectedDate = date.Date;
        PreviewKeyDown += (_, e) =>
        {
            if (e.Key != Key.F5 || Keyboard.Modifiers != ModifierKeys.None) return;
            Print_Click(this, new RoutedEventArgs());
            e.Handled = true;
        };
        ShowDetails();
    }

    /// <summary>F8 shows the details again (there is nothing to save here).</summary>
    protected override void Accept() => ShowDetails();

    private void ViewDetails_Click(object sender, RoutedEventArgs e) => ShowDetails();

    private void ShowDetails()
    {
        var from = FromDate.Value;
        var to = ToDate.Value;
        if (to < from)
        {
            MessageWindow.ShowWarning(this, Title, "The To date is before the From date.");
            return;
        }
        // With Apply Time Range up to the end of the To minute, otherwise the whole To day.
        var end = ToDate.End;
        var rows = _entries.Where(x => x.Date >= from && x.Date <= end).ToList();
        var opening = _entries.Where(x => x.Date < from).Sum(x => x.Debit - x.Credit);
        var credit = rows.Sum(x => x.Credit);
        var debit = rows.Sum(x => x.Debit);

        _auto.Show(Columns, rows, null);
        LedgerGrid.SelectedIndex = rows.Count > 0 ? 0 : -1;
        OpeningText.Text = Format(opening);
        CreditText.Text = Format(credit);
        DebitText.Text = Format(debit);
        NetText.Text = Format(debit - credit);
        ClosingText.Text = Format(opening + debit - credit);
        RecordsText.Text = $"Total Records : {rows.Count.ToString(CultureInfo.CurrentCulture)}";
    }

    private void Print_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(this, Title, "Print is not built yet.");

    private void NotBuilt_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(this, Title, $"{(sender as FrameworkElement)?.ToolTip} is not built yet.");
}
