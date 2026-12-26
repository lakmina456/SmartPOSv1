using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SmartPOSv1.ViewModels;

namespace SmartPOSv1.Views;

/// <summary>
/// Payment Detail tab strip shared by Pay Now and Receive Payment. <see cref="TabOrder"/> lists the tab keys
/// (Cash, Card, Cheque, StoreCredit, Advance, ApprovedPending, GiftCard, BankTransfer, FoodCoupon, Discount,
/// SalesReturn, Exchange, Finance) in the order the window shows them; tabs not listed are left out.
/// Sales Return / Exchange / Financial Account layouts verified live on original 2026-12-13.
/// </summary>
public partial class PaymentTabs : UserControl
{
    private static readonly (string Branch, string[] Accounts)[] BankBranches =
    [
        ("HDFC - Koramangala Branch", ["Current Account ****1234", "Savings Account ****5678"]),
        ("ICICI - Bellandur Branch", ["Current Account ****2345", "OD Account ****6789"]),
        ("SBI - Sarjapur Road Branch", ["Current Account ****3456", "Savings Account ****7890"]),
    ];

    private static readonly string[] SampleFinancialAccounts =
    [
        "Cash In Hand",
        "Petty Cash",
        "Bank OD Account",
        "Suspense Account",
    ];

    private readonly Dictionary<string, (TabItem Tab, TextBox? AmountBox)> _all;

    public PaymentTabs()
    {
        InitializeComponent();
        _all = new Dictionary<string, (TabItem, TextBox?)>
        {
            ["Cash"] = (CashTab, CashBox),
            ["Card"] = (CardTab, CardBox),
            ["Cheque"] = (ChequeTab, ChequeBox),
            ["StoreCredit"] = (StoreCreditTab, StoreCreditBox),
            ["Advance"] = (AdvanceTab, AdvanceBox),
            ["ApprovedPending"] = (ApprovedPendingTab, ApprovedPendingBox),
            ["GiftCard"] = (GiftCardTab, null),
            ["BankTransfer"] = (BankTransferTab, BankTransferBox),
            ["FoodCoupon"] = (FoodCouponTab, FoodCouponBox),
            ["Discount"] = (DiscountTab, DiscountBox),
            ["SalesReturn"] = (SalesReturnTab, null),
            ["Exchange"] = (ExchangeTab, null),
            ["Finance"] = (FinanceTab, FinanceBox),
        };
    }

    public static readonly DependencyProperty TabOrderProperty = DependencyProperty.Register(
        nameof(TabOrder), typeof(string), typeof(PaymentTabs), new PropertyMetadata("", (d, _) => ((PaymentTabs)d).ApplyOrder()));

    /// <summary>Comma-separated tab keys, e.g. "Cash,Card,Cheque".</summary>
    public string TabOrder
    {
        get => (string)GetValue(TabOrderProperty);
        set => SetValue(TabOrderProperty, value);
    }

    /// <summary>Key of the tab on show (used for Ctrl+P).</summary>
    public string CurrentKey => (Tabs.SelectedItem as TabItem)?.Tag as string ?? "Cash";

    private PaymentDetailViewModel? Payment => DataContext as PaymentDetailViewModel;

    private void ApplyOrder()
    {
        var keys = TabOrder.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        Tabs.Items.Clear();
        foreach (var key in keys)
            if (_all.TryGetValue(key, out var entry)) Tabs.Items.Add(entry.Tab);
        Tabs.SelectedIndex = 0;
    }

    /// <summary>Alt+A: puts the cursor in the amount box of the tab on show.</summary>
    public void FocusAmount()
    {
        if (_all.TryGetValue(CurrentKey, out var entry) && entry.AmountBox is { IsEnabled: true } box)
        {
            box.Focus();
            box.SelectAll();
        }
    }

    /// <summary>Ctrl+P: fills the tab on show with the pending amount and puts the cursor there.</summary>
    public void FillCurrent()
    {
        if (Payment?.FillCommand is { } fill && fill.CanExecute(CurrentKey))
        {
            fill.Execute(CurrentKey);
            FocusAmount();
        }
    }

    /// <summary>Shows the tab of a payment mode as Invoice Settings names it ("Store Credit"), else the first tab, with the cursor in its box.</summary>
    public void ShowFirstTab(string mode = "")
    {
        var key = mode == "Advance Amount" ? "Advance" : mode.Replace(" ", "");
        Tabs.SelectedItem = _all.TryGetValue(key, out var entry) && Tabs.Items.Contains(entry.Tab) ? entry.Tab : Tabs.Items[0];
        Dispatcher.BeginInvoke(new Action(FocusAmount), System.Windows.Threading.DispatcherPriority.Input);
    }

    private void Tabs_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.Source != Tabs) return;
        Dispatcher.BeginInvoke(new Action(FocusAmount), System.Windows.Threading.DispatcherPriority.Input);
    }

    private Window OwnerWindow => Window.GetWindow(this)!;

    private void PickBank_Click(object sender, RoutedEventArgs e)
    {
        if (Payment is null || !Payment.IsActive) return;
        var rows = BankBranches.Select(b => new NameRow(b.Branch)).ToList();
        var pick = new PickerWindow(
            "Select Bank Branch",
            [new ReportColumn("Bank Branch", "Name", 300)],
            rows,
            o => ((NameRow)o).Name,
            Payment.BankTransferBankName.Trim().Length > 0 ? Payment.BankTransferBankName.Trim() : null)
        { Owner = OwnerWindow };
        if (pick.ShowDialog() != true || pick.SelectedName is not { } branch) return;
        Payment.BankTransferBankName = branch;
        Payment.BankAccount = "";
    }

    private void PickBankAccount_Click(object sender, RoutedEventArgs e)
    {
        if (Payment is null || !Payment.IsActive) return;
        var branch = BankBranches.FirstOrDefault(b =>
            string.Equals(b.Branch, Payment.BankTransferBankName.Trim(), StringComparison.OrdinalIgnoreCase));
        if (branch.Branch is null)
        {
            MessageWindow.ShowInfo(OwnerWindow, "Information", "Please select a bank branch first.");
            return;
        }
        var rows = branch.Accounts.Select(a => new NameRow(a)).ToList();
        var pick = new PickerWindow(
            "Select Bank Account",
            [new ReportColumn("Bank Account", "Name", 280)],
            rows,
            o => ((NameRow)o).Name,
            Payment.BankAccount.Trim().Length > 0 ? Payment.BankAccount.Trim() : null)
        { Owner = OwnerWindow };
        if (pick.ShowDialog() == true && pick.SelectedName is { } account)
            Payment.BankAccount = account;
    }

    private void SelectExchanges_Click(object sender, RoutedEventArgs e)
    {
        // Live original with no exchange docs: Information "There is no Exchange."
        // Sample store has none yet — same message. Picker comes when Exchange Items module is built.
        MessageWindow.ShowInfo(OwnerWindow, "Information", "There is no Exchange.");
    }

    private void PickFinancialAccount_Click(object sender, RoutedEventArgs e)
    {
        if (Payment is null || !Payment.IsActive) return;
        var rows = SampleFinancialAccounts.Select(a => new NameRow(a)).ToList();
        var pick = new PickerWindow(
            "Select Financial Account",
            [new ReportColumn("Financial Account", "Name", 280)],
            rows,
            o => ((NameRow)o).Name,
            Payment.FinancialAccountName.Trim().Length > 0 ? Payment.FinancialAccountName.Trim() : null)
        { Owner = OwnerWindow };
        if (pick.ShowDialog() == true && pick.SelectedName is { } name)
            Payment.FinancialAccountName = name;
    }
}
