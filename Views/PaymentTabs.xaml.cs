using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SmartPOSv1.ViewModels;

namespace SmartPOSv1.Views;

/// <summary>
/// Payment Detail tab strip shared by Pay Now and Receive Payment. <see cref="TabOrder"/> lists the tab keys
/// (Cash, Card, Cheque, StoreCredit, Advance, ApprovedPending, GiftCard, BankTransfer, FoodCoupon, Discount,
/// SalesReturn, Exchange, Finance) in the order the window shows them; tabs not listed are left out.
/// </summary>
public partial class PaymentTabs : UserControl
{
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
            ["Finance"] = (FinanceTab, null),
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

    /// <summary>Shows the first tab (Cash) with the cursor in its box.</summary>
    public void ShowFirstTab()
    {
        Tabs.SelectedIndex = 0;
        Dispatcher.BeginInvoke(new Action(FocusAmount), System.Windows.Threading.DispatcherPriority.Input);
    }

    private void Tabs_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.Source != Tabs) return;
        Dispatcher.BeginInvoke(new Action(FocusAmount), System.Windows.Threading.DispatcherPriority.Input);
    }
}
