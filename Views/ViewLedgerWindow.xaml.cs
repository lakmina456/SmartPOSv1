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
    private readonly IReadOnlyList<LedgerEntry> _entries;

    public ViewLedgerWindow(Customer customer, StoreData store, DateTime date)
    {
        InitializeComponent();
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
        var from = (FromDate.SelectedDate ?? DateTime.Today).Date;
        var to = (ToDate.SelectedDate ?? DateTime.Today).Date;
        if (to < from)
        {
            MessageWindow.ShowWarning(this, Title, "The To date is before the From date.");
            return;
        }
        var rows = _entries.Where(x => x.Date >= from && x.Date < to.AddDays(1)).ToList();
        var opening = _entries.Where(x => x.Date < from).Sum(x => x.Debit - x.Credit);
        var credit = rows.Sum(x => x.Credit);
        var debit = rows.Sum(x => x.Debit);

        LedgerGrid.ItemsSource = rows;
        LedgerGrid.SelectedIndex = rows.Count > 0 ? 0 : -1;
        OpeningText.Text = Format(opening);
        CreditText.Text = Format(credit);
        DebitText.Text = Format(debit);
        NetText.Text = Format(debit - credit);
        ClosingText.Text = Format(opening + debit - credit);
        RecordsText.Text = $"Total Records : {rows.Count.ToString(CultureInfo.CurrentCulture)}";
    }

    private void TimeRange_Click(object sender, RoutedEventArgs e)
    {
        TimeRangeCheck.IsChecked = false;
        MessageWindow.ShowInfo(this, Title, "Apply Time Range is not built yet. The ledger uses whole days.");
    }

    private void Print_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(this, Title, "Print is not built yet.");

    private void NotBuilt_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(this, Title, $"{(sender as FrameworkElement)?.ToolTip} is not built yet.");
}
