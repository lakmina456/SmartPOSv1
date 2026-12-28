using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SmartPOSv1.Models;
using SmartPOSv1.Services;
using MouseEventArgs = System.Windows.Input.MouseButtonEventArgs;

namespace SmartPOSv1.Views;

/// <summary>What the user chose to move out of the current register.</summary>
/// <summary>What Add New Cash Transfer asks for: a register (<paramref name="To"/>) or else a bank account.</summary>
public sealed record CashTransfer(CashRegisterInfo? To, string BankAccount, decimal Cash, IReadOnlyList<CardSlip> Slips, string Note, bool Print,
    CashRegisterInfo? Adjustment = null)
{
    public string Destination => To?.Name ?? $"Bank {BankAccount}";
}

/// <summary>
/// Add New Cash Transfer (behaviour_map 11): move cash/card slips to another register.
/// Empty Save → Information; Number/Date → Edit Document; Select Denomination → Currency Denominations.
/// Esc/Cancel close without Confirm.
/// </summary>
public partial class CashTransferWindow : DialogBase
{
    private static readonly string[] DocumentNotes =
    [
        "Cash transferred between registers.",
        "End of day cash deposit.",
        "Adjustment cash transfer.",
        "Petty cash replenishment.",
    ];

    private readonly CashRegisterInfo _from;
    private string _number;
    private DateTime _date;
    private bool _print;
    private string? _selectedBranch;

    private readonly StoreData? _store;

    /// <summary>The master register the transfer must go to, or null when To Cash Register is free.</summary>
    private readonly CashRegisterInfo? _master;

    public CashTransferWindow(string number, CashRegisterInfo from, IReadOnlyList<BusinessLocation> locations, StoreData? store = null)
    {
        InitializeComponent();
        _store = store ?? SetUpContextHolder.Store;
        _from = from;
        _number = number;
        _date = DateTime.Today;
        foreach (var slip in from.CardSlips) slip.IsSelected = false;

        RefreshDocumentLinks();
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
        AdjustmentCombo.ItemsSource = locations.SelectMany(l => l.Registers).Where(r => r != from && r.IsAdjustment).ToList();
        // Allow Cash Transfer to Only Master Cash Register: filled in and locked. Without a master the choice stays free (live
        // original 26 Dec 2026, LIVE-G13). A transfer out of the master itself also stays free, which is our own choice.
        if (_store?.Settings.Flag("gen.master_register_only") == true)
            _master = from.Location.Registers.FirstOrDefault(r => r.IsMaster && r != from);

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
        var toRegister = ToRegisterCheck.IsChecked == true;
        var to = toRegister ? ToRegisterCombo.SelectedItem as CashRegisterInfo : null;
        var account = toRegister ? "" : BankAccountBox.Text.Trim();
        if (toRegister && to is null)
        {
            MessageWindow.ShowInfo(this, "Information", "Please specify 'Adjustment Cash Register'.");
            ToRegisterCombo.Focus();
            return;
        }
        var adjustment = EmptyRegisterCheck.IsChecked == true ? AdjustmentCombo.SelectedItem as CashRegisterInfo : null;
        if (EmptyRegisterCheck.IsChecked == true && adjustment is null)
        {
            MessageWindow.ShowInfo(this, "Information", "Please specify 'Adjustment Cash Register'.");
            AdjustmentCombo.Focus();
            return;
        }
        if (!toRegister && account.Length == 0)
        {
            MessageWindow.ShowInfo(this, "Information", "Please specify 'Bank Account'.");
            BankLookup.Focus();
            return;
        }
        if (!TryParseAmount(CashBox.Text, out var cash) || cash < 0)
        {
            MessageWindow.ShowInfo(this, "Information", "Enter a valid cash amount.");
            CashBox.Focus();
            return;
        }
        if (cash > _from.Cash)
        {
            MessageWindow.ShowInfo(this, "Information",
                $"The cash amount cannot be more than the cash in the register ({Format(_from.Cash)}).");
            CashBox.Focus();
            CashBox.SelectAll();
            return;
        }
        var slips = _from.CardSlips.Where(s => s.IsSelected).ToList();
        if (cash == 0 && slips.Count == 0 && (adjustment is null || (_from.Cash == 0 && _from.CardSlips.Count == 0)))
        {
            MessageWindow.ShowInfo(this, "Information", "Enter a cash amount or select card slips to transfer.");
            return;
        }
        Result = new CashTransfer(to, account, cash, slips, NoteBox.Text.Trim(), _print, adjustment);
        DialogResult = true;
    }

    private void SavePrint_Click(object sender, RoutedEventArgs e)
    {
        _print = true;
        Accept();
        _print = false;
    }

    private void ToRegister_Click(object sender, RoutedEventArgs e)
    {
        if (ToRegisterCheck.IsChecked == true) EmptyRegisterCheck.IsChecked = false;
        UpdateMode();
    }

    private void EmptyRegister_Click(object sender, RoutedEventArgs e)
    {
        // Live original 28 Dec 2026 (live_parity/STEP0/S3_02_empty_mode.png): the Adjustment Cash Register and the Missing
        // amounts appear; Cash Amount stays editable and Transfer To Cash Register stays ticked. Cash Amount keeps its value.
        var empty = EmptyRegisterCheck.IsChecked == true;
        var shown = empty ? Visibility.Visible : Visibility.Collapsed;
        AdjustmentLabel.Visibility = AdjustmentCombo.Visibility = shown;
        MissingCashPanel.Visibility = MissingCardPanel.Visibility = MissingTotalPanel.Visibility = shown;
        UpdateSubmitted();
    }

    private void UpdateMode()
    {
        var toRegister = ToRegisterCheck.IsChecked == true;
        ToRegisterCombo.IsEnabled = toRegister && _master is null;
        if (_master is not null) ToRegisterCombo.SelectedItem = toRegister ? _master : null;
        // Bank path enabled when not transferring to a register (Empty / bank mode).
        BankBox.IsEnabled = BankLookup.IsEnabled = !toRegister;
        if (toRegister)
        {
            _selectedBranch = null;
            BankBox.Text = "";
            BankAccountBox.Text = "";
        }
        // Account unlocks only after a bank branch is chosen (behaviour_map 11).
        var hasBranch = !toRegister && _selectedBranch is { Length: > 0 };
        BankAccountBox.IsEnabled = BankAccountLookup.IsEnabled = hasBranch;
        if (!hasBranch) BankAccountBox.Text = "";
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
        if (SubmittedTotalText is null) return;
        var slips = _from.CardSlips.Where(s => s.IsSelected).ToList();
        var card = slips.Sum(s => s.Amount);
        SubmittedCardText.Text = Format(card);
        SubmittedSlipText.Text = slips.Count.ToString(CultureInfo.CurrentCulture);
        var cash = TryParseAmount(CashBox.Text, out var c) ? c : 0;
        SubmittedTotalText.Text = Format(cash + card);
        var missingCash = Math.Max(0, _from.Cash - cash);
        var missingCard = _from.CardAmount - card;
        MissingCashText.Text = Format(missingCash);
        MissingCardText.Text = Format(missingCard);
        MissingSlipText.Text = (_from.CardSlips.Count - slips.Count).ToString("0.00", CultureInfo.CurrentCulture);
        MissingTotalText.Text = Format(missingCash + missingCard);
    }

    private void EditDocument_Click(object sender, MouseEventArgs e)
    {
        var (prefix, number) = SplitDocumentNumber(_number);
        var dialog = new EditDocumentNumberDateWindow(_store!, prefix, number, _date) { Owner = this };
        if (dialog.ShowDialog() != true) return;
        _number = dialog.FullNumber;
        _date = dialog.Date;
        RefreshDocumentLinks();
    }

    private static (string Prefix, string Number) SplitDocumentNumber(string full)
    {
        if (string.IsNullOrWhiteSpace(full)) return ("", "");
        var i = full.Length - 1;
        while (i >= 0 && char.IsDigit(full[i])) i--;
        if (i < 0) return ("", full);
        return (full[..(i + 1)], full[(i + 1)..]);
    }

    private void RefreshDocumentLinks()
    {
        NumberText.Text = _number;
        DateText.Text = _date.ToString("dd/MM/yyyy", CultureInfo.CurrentCulture);
    }

    private void SelectDenomination_Click(object sender, RoutedEventArgs e)
    {
        e.Handled = true;
        var dialog = new CurrencyDenominationsWindow { Owner = this };
        if (dialog.ShowDialog() != true) return;
        CashBox.Text = Format(dialog.Total);
        CashBox.Focus();
        CashBox.SelectAll();
    }

    private void PickMessage_Click(object sender, RoutedEventArgs e)
    {
        if (_store is not null)
        {
            if (DocumentNoteManagerWindow.Pick(this, _store, "Sales Invoice") is { } picked) NoteBox.Text = picked;
            return;
        }
        var rows = DocumentNotes.Select(n => new NameRow(n)).ToList();
        var dialog = new PickerWindow(
            "Manage Document Note",
            [new ReportColumn("Message", "Name", 320)],
            rows,
            o => ((NameRow)o).Name,
            NoteBox.Text.Trim().Length > 0 ? NoteBox.Text.Trim() : null,
            emptySelectionMessage: "Please select note.")
        { Owner = this };
        if (dialog.ShowDialog() == true && dialog.SelectedName is { } note)
            NoteBox.Text = note;
    }

    /// <summary>The shop's bank accounts (Set-Up > Bank Accounts).</summary>
    private IEnumerable<SetUpRecord> Accounts() =>
        _store?.Table("bank_accounts").Where(a => a.Text("BankAccountNumber").Length > 0) ?? [];

    private void BankLookup_Click(object sender, RoutedEventArgs e)
    {
        var rows = Accounts().Select(a => a.Text("BankName")).Distinct().Order().Select(b => new NameRow(b)).ToList();
        var dialog = new PickerWindow(
            "Select Bank Branch",
            [new ReportColumn("Bank Branch", "Name", 300)],
            rows,
            o => ((NameRow)o).Name,
            _selectedBranch)
        { Owner = this };
        if (dialog.ShowDialog() != true || dialog.SelectedName is not { } branch) return;
        _selectedBranch = branch;
        BankBox.Text = branch;
        BankAccountBox.Text = "";
        UpdateMode();
        BankAccountLookup.Focus();
    }

    private void BankAccountLookup_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedBranch is null) return;
        var accounts = Accounts().Where(a => a.Text("BankName") == _selectedBranch).Select(a => a.Text("BankAccountNumber")).ToList();
        if (accounts.Count == 0)
        {
            MessageWindow.ShowInfo(this, "Information", "No bank accounts are available for the selected branch.");
            return;
        }
        var rows = accounts.Select(a => new NameRow(a)).ToList();
        var dialog = new PickerWindow(
            "Select Bank Account",
            [new ReportColumn("Bank Account", "Name", 280)],
            rows,
            o => ((NameRow)o).Name,
            BankAccountBox.Text.Trim().Length > 0 ? BankAccountBox.Text.Trim() : null)
        { Owner = this };
        if (dialog.ShowDialog() == true && dialog.SelectedName is { } account)
            BankAccountBox.Text = account;
    }

    // "Show Additional Transaction Detail" (button_audit 11/019): the card terminal data of the slip. Slips entered by
    // hand carry none, so the window shows its captions with empty values, as the reference does.
    private void TransactionDetail_Click(object sender, RoutedEventArgs e) =>
        new CreditCardTransactionDetailWindow { Owner = this }.ShowDialog();

    private void NotBuilt_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(this, "Information",
            $"{(sender as FrameworkElement)?.Tag as string ?? "This"} is not built yet.");
}
