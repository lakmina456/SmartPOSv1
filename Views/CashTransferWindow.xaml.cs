using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SmartPOSv1.Models;

namespace SmartPOSv1.Views;

/// <summary>What the user chose to move out of the current register.</summary>
public sealed record CashTransfer(CashRegisterInfo To, decimal Cash, IReadOnlyList<CardSlip> Slips, string Note, bool Print);

/// <summary>
/// Add New Cash Transfer: moves cash and card slips from the current register to another register.
/// Transfers to a bank are shown as in the reference but not built yet.
/// </summary>
public partial class CashTransferWindow : DialogBase
{
    private readonly CashRegisterInfo _from;
    private bool _print;

    public CashTransferWindow(string number, CashRegisterInfo from, IReadOnlyList<BusinessLocation> locations)
    {
        InitializeComponent();
        _from = from;
        foreach (var slip in from.CardSlips) slip.IsSelected = false;

        NumberText.Text = number;
        DateText.Text = DateTime.Today.ToString("dd/MM/yyyy", CultureInfo.CurrentCulture);
        LocationBox.Text = from.Location.ShopName;
        FromBox.Text = from.Name;
        ExpectedCashText.Text = Format(from.Cash);
        CashBox.Text = Format(from.Cash);
        CardAmountText.Text = Format(from.CardAmount);
        SlipCountText.Text = from.CardSlips.Count.ToString("0.00", CultureInfo.CurrentCulture);
        CouponAmountText.Text = Format(from.FoodCouponAmount);
        ExpectedTotalText.Text = Format(from.Total);
        SlipGrid.ItemsSource = from.CardSlips;
        ToRegisterCombo.ItemsSource = locations.SelectMany(l => l.Registers).Where(r => r != from).ToList();

        UpdateMode();
        UpdateSubmitted();
        PreviewKeyDown += (_, e) =>
        {
            if (e.Key != Key.F5 || Keyboard.Modifiers != ModifierKeys.None) return;
            SavePrint_Click(this, e);
            e.Handled = true;
        };
        Loaded += (_, _) => { CashBox.Focus(); CashBox.SelectAll(); };
        Closed += (_, _) => { if (DialogResult != true) foreach (var slip in from.CardSlips) slip.IsSelected = false; };
    }

    public CashTransfer? Result { get; private set; }

    protected override void Accept()
    {
        ErrorText.Text = "";
        if (ToRegisterCheck.IsChecked != true)
        {
            ErrorText.Text = "Transfer to a bank is not built yet. Tick Transfer To Cash Register.";
            return;
        }
        if (ToRegisterCombo.SelectedItem is not CashRegisterInfo to)
        {
            ErrorText.Text = "Select the cash register to transfer to.";
            ToRegisterCombo.Focus();
            return;
        }
        if (!TryParseAmount(CashBox.Text, out var cash) || cash < 0)
        {
            ErrorText.Text = "Enter a valid cash amount.";
            CashBox.Focus();
            return;
        }
        if (cash > _from.Cash)
        {
            ErrorText.Text = $"The cash amount cannot be more than the cash in the register ({Format(_from.Cash)}).";
            CashBox.Focus();
            CashBox.SelectAll();
            return;
        }
        var slips = _from.CardSlips.Where(s => s.IsSelected).ToList();
        if (cash == 0 && slips.Count == 0)
        {
            ErrorText.Text = "Enter a cash amount or select card slips to transfer.";
            return;
        }
        Result = new CashTransfer(to, cash, slips, NoteBox.Text.Trim(), _print);
        DialogResult = true;
    }

    private void SavePrint_Click(object sender, RoutedEventArgs e)
    {
        _print = true;
        Accept();
        _print = false;
    }

    private void ToRegister_Click(object sender, RoutedEventArgs e) => UpdateMode();

    private void UpdateMode()
    {
        var toRegister = ToRegisterCheck.IsChecked == true;
        ToRegisterCombo.IsEnabled = toRegister;
        BankBox.IsEnabled = BankLookup.IsEnabled = BankAccountBox.IsEnabled = BankAccountLookup.IsEnabled = !toRegister;
    }

    private void EmptyRegister_Click(object sender, RoutedEventArgs e)
    {
        var empty = EmptyRegisterCheck.IsChecked == true;
        if (empty)
        {
            CashBox.Text = Format(_from.Cash);
            SetAllSlips(true);
        }
        CashBox.IsReadOnly = empty;
        SlipGrid.IsEnabled = !empty;
    }

    private void CashBox_TextChanged(object sender, TextChangedEventArgs e) => UpdateSubmitted();
    private void SlipCheck_Click(object sender, RoutedEventArgs e) => UpdateSubmitted();
    private void SelectAll_Click(object sender, RoutedEventArgs e) => SetAllSlips(true);
    private void SelectNone_Click(object sender, RoutedEventArgs e) => SetAllSlips(false);

    private void SelectInvert_Click(object sender, RoutedEventArgs e)
    {
        foreach (var slip in _from.CardSlips) slip.IsSelected = !slip.IsSelected;
        UpdateSubmitted();
    }

    private void SetAllSlips(bool selected)
    {
        foreach (var slip in _from.CardSlips) slip.IsSelected = selected;
        UpdateSubmitted();
    }

    private void UpdateSubmitted()
    {
        if (SubmittedTotalText is null) return; // TextChanged fires during InitializeComponent
        var slips = _from.CardSlips.Where(s => s.IsSelected).ToList();
        var card = slips.Sum(s => s.Amount);
        SubmittedCardText.Text = Format(card);
        SubmittedSlipText.Text = slips.Count.ToString(CultureInfo.CurrentCulture);
        var cash = TryParseAmount(CashBox.Text, out var c) ? c : 0;
        SubmittedTotalText.Text = Format(cash + card);
    }

    private void PickMessage_Click(object sender, RoutedEventArgs e) => NotBuilt("Pick Message");

    private void NotBuilt_Click(object sender, RoutedEventArgs e) =>
        NotBuilt((sender as FrameworkContentElement)?.Tag as string ?? (sender as FrameworkElement)?.Tag as string ?? "This");

    private void NotBuilt(string what) => MessageWindow.ShowInfo(this, Title, $"{what} is not built yet.");
}
