using System.Windows;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>One row of the Cash Register Transaction list (the store's transaction plus the company column).</summary>
public sealed record CashRegisterTransactionRow(DateTime Date, string Type, string CurrencyType, string CurrencySubType,
    decimal Credit, decimal Debit, string CompanyName, string Narration, string DocumentNumber);

/// <summary>
/// Cash Register Transaction (10_Cash_Registers/0082), opened by "View Cash Register Transaction" on Manage Cash
/// Register. Lists every money movement of the register between From and To (today by default): sales and payments
/// received (credit), cancels, cash refunds, cash paid to suppliers and cash transfers (debit), as recorded by
/// StoreData.RegisterTransactions. Currency Type / SubType narrow the list. Credit / Debit / Net Total add up the
/// rows shown; Closing Balance is the register's balance at the end of To (its current amount less what moved after
/// To) and Opening Balance the balance before From. With no currency type chosen the balances count every currency
/// the register holds; the reference only shows cash there because its registers hold nothing else.
/// </summary>
public partial class CashRegisterTransactionWindow : DialogBase
{
    private static readonly string[] CurrencyTypes = ["Cash", "Card", "Cheque", "Food Coupon"];
    private readonly StoreData _store;
    private readonly CashRegisterInfo _register;

    public CashRegisterTransactionWindow(StoreData store, CashRegisterInfo register)
    {
        InitializeComponent();
        ((System.Windows.Data.Binding)DateColumn.Binding).StringFormat = Services.DateFormatting.Localise("dd/MM/yyyy hh:mm tt");
        _store = store;
        _register = register;
        LocationBox.Text = register.LocationName;
        RegisterBox.Text = register.RegisterName;
        FromDate.SelectedDate = ToDate.SelectedDate = DateTime.Today;
        // The lookup boxes only take a picked value; Delete or Backspace clears one again.
        foreach (var box in new[] { CurrencyBox, SubTypeBox })
            box.PreviewKeyDown += (_, e) =>
            {
                if (e.Key is not (System.Windows.Input.Key.Delete or System.Windows.Input.Key.Back) || box.Text.Length == 0) return;
                box.Text = "";
                if (box == CurrencyBox) SubTypeBox.Text = "";
                Reload();
                e.Handled = true;
            };
        Reload();
        Loaded += (_, _) => FocusGrid(TransactionGrid);
    }

    /// <summary>Close (and F8 / Esc) just closes: the window only reads.</summary>
    protected override void Accept() => DialogResult = true;

    private void Reload()
    {
        var from = (FromDate.SelectedDate ?? DateTime.Today).Date;
        var to = (ToDate.SelectedDate ?? DateTime.Today).Date.AddDays(1);
        var currency = CurrencyBox.Text.Trim();
        var subType = SubTypeBox.Text.Trim();
        var all = _store.RegisterTransactions(_register)
            .Where(t => currency.Length == 0 || t.CurrencyType.Equals(currency, StringComparison.OrdinalIgnoreCase))
            .Where(t => subType.Length == 0 || t.CurrencySubType.Equals(subType, StringComparison.OrdinalIgnoreCase))
            .ToList();
        var shown = all.Where(t => t.Date >= from && t.Date < to).ToList();
        var company = _register.Location.CompanyName.Length > 0 ? _register.Location.CompanyName : _register.LocationName;
        TransactionGrid.ItemsSource = shown
            .Select(t => new CashRegisterTransactionRow(t.Date, t.Type, t.CurrencyType, t.CurrencySubType, t.Credit, t.Debit,
                company, t.Narration, t.DocumentNumber))
            .ToList();
        if (TransactionGrid.Items.Count > 0) TransactionGrid.SelectedIndex = 0;

        var credit = shown.Sum(t => t.Credit);
        var debit = shown.Sum(t => t.Debit);
        var net = credit - debit;
        CreditText.Text = Format(credit);
        DebitText.Text = Format(debit);
        NetText.Text = Format(Math.Abs(net));
        NetSideText.Text = net >= 0 ? "Cr." : "Db.";

        var after = all.Where(t => t.Date >= to).Sum(t => t.Credit - t.Debit);
        var closing = BalanceNow(currency) - after;
        ClosingText.Text = Format(closing);
        OpeningText.Text = Format(closing - net);
        RecordsText.Text = $"Total Records : {shown.Count}";
    }

    /// <summary>What the register holds now in the chosen currency (all currencies when none is chosen).</summary>
    private decimal BalanceNow(string currency) => currency.ToUpperInvariant() switch
    {
        "CASH" => _register.Cash,
        "CARD" => _register.CardAmount,
        "CHEQUE" => _register.ChequeAmount,
        "FOOD COUPON" => _register.FoodCouponAmount,
        _ => _register.Total,
    };

    private void ViewDetails_Click(object sender, RoutedEventArgs e)
    {
        if (FromDate.SelectedDate > ToDate.SelectedDate)
        {
            MessageWindow.ShowWarning(this, Title, "From date cannot be after To date.");
            return;
        }
        Reload();
        FocusGrid(TransactionGrid);
    }

    private void Currency_Click(object sender, RoutedEventArgs e)
    {
        if (Pick("Select Currency Type", CurrencyTypes, CurrencyBox.Text) is not { } picked) return;
        if (!picked.Equals(CurrencyBox.Text, StringComparison.OrdinalIgnoreCase)) SubTypeBox.Text = "";
        CurrencyBox.Text = picked;
        Reload();
    }

    /// <summary>Sub types of the chosen currency that occur in this register (a card's approval, a cheque's bank).</summary>
    private void SubType_Click(object sender, RoutedEventArgs e)
    {
        var currency = CurrencyBox.Text.Trim();
        var names = _store.RegisterTransactions(_register)
            .Where(t => t.CurrencySubType.Length > 0 && (currency.Length == 0 || t.CurrencyType.Equals(currency, StringComparison.OrdinalIgnoreCase)))
            .Select(t => t.CurrencySubType).Distinct().OrderBy(n => n).ToList();
        if (names.Count == 0)
        {
            MessageWindow.ShowInfo(this, Title, currency.Length == 0 ? "This cash register has no currency sub types."
                : $"This cash register has no {currency} sub types.");
            return;
        }
        if (Pick("Select Currency SubType", names, SubTypeBox.Text) is not { } picked) return;
        SubTypeBox.Text = picked;
        Reload();
    }

    private string? Pick(string title, IEnumerable<string> names, string current)
    {
        var picker = new PickerWindow(title, [new ReportColumn("Name", "Name", 260)], names.Select(n => new NameRow(n)).ToList(),
            o => ((NameRow)o).Name, current) { Owner = this };
        return picker.ShowDialog() == true ? picker.SelectedName : null;
    }
}
