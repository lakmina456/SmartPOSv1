using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using SmartPOSv1.Infrastructure;
using SmartPOSv1.Models;

namespace SmartPOSv1.ViewModels;

/// <summary>One gift card row on the Gift Card tab (05_Test_Sale_Workflow/0040).</summary>
public sealed class GiftCardRow : ObservableObject
{
    private string _number = "";
    private decimal _amount;
    private decimal _usedAmount;

    public string Number { get => _number; set => SetProperty(ref _number, value); }
    public decimal Amount { get => _amount; set => SetProperty(ref _amount, value); }
    public decimal UsedAmount { get => _usedAmount; set => SetProperty(ref _usedAmount, value); }
}

/// <summary>One card of a bill paid with several ("Add Card For Payment", tutorial D481).</summary>
public sealed record CardEntry(decimal Amount, decimal Commission, string Holder, string Bank, string Approval, string Terminal);

/// <summary>One coupon of a bill paid with several kinds ("Add Food Coupon For Payment", tutorial D483).</summary>
public sealed record CouponEntry(string Name, decimal Amount, decimal Commission);

/// <summary>One tender shown on the right of the payment panel, e.g. "Cash :  500.00" (0044).</summary>
public sealed record TenderLine(string Mode, decimal Amount)
{
    public string Caption => $"{Mode} :";
}

/// <summary>
/// The "Payment Detail" tabs shared by Pay Now (05_Test_Sale_Workflow/0034-0044) and Receive Payment (04_Receive_Payment/0014):
/// one amount per way of paying, the pending amount, total received, returnable balance (change) and commission.
/// Only cash may go above the amount due; the extra is the returnable balance.
/// </summary>
public sealed class PaymentDetailViewModel : ObservableObject
{
    private decimal _payable;
    private Customer? _customer;
    private decimal? _availableCredit;
    private string _cashText = "";
    private string _cardAmountText = "";
    private string _cardHolderName = "";
    private string _cardBankName = "";
    private string _cardApprovalNumber = "";
    private string _cardCommissionText = "0.00";
    private string _chequeAmountText = "";
    private string _chequeNumber = "";
    private string _chequeBankName = "";
    private DateTime? _chequeDate = DateTime.Today;
    private string _storeCreditText = "";
    private string _advanceText = "";
    private string _approvedPendingText = "";
    private bool _useFinanceAgency;
    private bool _allowCustomerPending;
    private string _agencyName = "";
    private string _agencyAmountText = "";
    private GiftCardRow? _selectedGiftCard;
    private string _bankTransferAmountText = "";
    private string _bankTransferBankName = "";
    private string _bankAccount = "";
    private DateTime? _transferDate = DateTime.Today;
    private string _bankTransferApproval = "";
    private string _foodCouponText = "";
    private string _foodCouponCommissionText = "0.00";
    private string _discountText = "";
    private decimal _salesReturnAmount;
    private decimal _exchangeAmount;
    private string _exchangeAmountLabel = "Amount Received :";
    private string _financialAccountAmountText = "";
    private string _financialAccountName = "";

    public PaymentDetailViewModel()
    {
        FillCommand = new RelayCommand(p => Fill(p as string ?? "Cash"), _ => IsActive);
        AddGiftCardCommand = new RelayCommand(AddGiftCard, () => IsActive);
        AddCardCommand = new RelayCommand(() => { if (NewCard?.Invoke() is { } card) Cards.Add(card); }, () => IsActive);
        RemoveCardCommand = new RelayCommand(() => { if (SelectedCard is { } card) Cards.Remove(card); });
        AddCouponCommand = new RelayCommand(() => { if (NewCoupon?.Invoke() is { } coupon) Coupons.Add(coupon); }, () => IsActive);
        RemoveCouponCommand = new RelayCommand(() => { if (SelectedCoupon is { } coupon) Coupons.Remove(coupon); });
        PickTerminalCommand = new RelayCommand(() => { if (PickTerminal?.Invoke() is { } name) Terminal = name; });
        Cards.CollectionChanged += (_, _) => Recalculate();
        Coupons.CollectionChanged += (_, _) => Recalculate();
        PickAgencyCommand = new RelayCommand(() => { if (PickAgency?.Invoke(AgencyName) is { } name) AgencyName = name; });
        RemoveGiftCardCommand = new RelayCommand(RemoveGiftCard, () => SelectedGiftCard is not null);
        GiftCards.CollectionChanged += (_, e) =>
        {
            if (e.NewItems is not null)
                foreach (GiftCardRow row in e.NewItems)
                    row.PropertyChanged += (_, args) =>
                    {
                        if (args.PropertyName == nameof(GiftCardRow.Number)) LookUpGiftCard(row);
                        Recalculate();
                    };
            Recalculate();
        };
    }

    /// <summary>
    /// Set by Pay Now and Receive Payment: checks a gift card number against Set-Up > Gift Cards and gives
    /// (ok, message, balance). When set, a typed number fills the row's Amount with the card's balance and
    /// <see cref="Validate"/> refuses a card that is not found, locked, inactive, expired or short of money.
    /// </summary>
    public Func<string, (bool Ok, string Message, decimal Balance)>? GiftCardLookup { get; set; }

    private void LookUpGiftCard(GiftCardRow row)
    {
        if (GiftCardLookup is null || row.Number.Trim().Length == 0) return;
        var check = GiftCardLookup(row.Number.Trim());
        row.Amount = check.Ok ? check.Balance : 0;
    }

    // ---- Set by the owning window ----

    /// <summary>Amount the tenders have to cover (invoice total, or the selected invoices' pending total).</summary>
    public decimal Payable
    {
        get => _payable;
        set
        {
            if (SetProperty(ref _payable, value)) Recalculate();
        }
    }

    /// <summary>Customer whose store credit, advance and credit limit the tabs use. Null for a walk-in sale.</summary>
    public Customer? Customer
    {
        get => _customer;
        set
        {
            if (!SetProperty(ref _customer, value)) return;
            OnPropertyChanged(nameof(StoreCreditAvailable));
            OnPropertyChanged(nameof(AdvanceAvailable));
            OnPropertyChanged(nameof(HasCustomer));
            Recalculate();
        }
    }

    public bool HasCustomer => Customer is not null;

    /// <summary>How much more the customer may owe (Approved Pending). Null means no limit is checked.</summary>
    public decimal? AvailableCredit { get => _availableCredit; set => SetProperty(ref _availableCredit, value); }

    /// <summary>False until there is something to pay (Receive Payment greys the tabs until invoices are selected).</summary>
    public bool IsActive => Payable > 0;

    // ---- Cash ----
    public string CashText { get => _cashText; set => SetText(ref _cashText, value); }

    // ---- Card ----
    public string CardAmountText { get => _cardAmountText; set => SetText(ref _cardAmountText, value); }
    public string CardHolderName { get => _cardHolderName; set => SetProperty(ref _cardHolderName, value); }
    public string CardBankName { get => _cardBankName; set => SetProperty(ref _cardBankName, value); }
    public string CardApprovalNumber { get => _cardApprovalNumber; set => SetProperty(ref _cardApprovalNumber, value); }
    public string CardCommissionText { get => _cardCommissionText; set => SetText(ref _cardCommissionText, value); }
    public decimal CardGross => MultipleCards ? Cards.Sum(c => c.Amount) : Amount(_cardAmountText);
    public decimal CardCommission => MultipleCards ? Cards.Sum(c => c.Commission) : Commission(Amount(_cardAmountText), _cardCommissionText);

    // ---- Several cards and coupons, card terminals (General Settings; tutorials D479, D481, D483) ----
    /// <summary>Set by Pay Now from General Settings.</summary>
    public bool MultipleCards { get; set; }
    public bool MultipleCoupons { get; set; }
    public bool UseTerminals { get; set; }
    public bool SingleCard => !MultipleCards;
    public bool SingleCoupon => !MultipleCoupons;
    /// <summary>Set by Pay Now: shows the Add window and gives the entry, or null when cancelled.</summary>
    public Func<CardEntry?>? NewCard { get; set; }
    public Func<CouponEntry?>? NewCoupon { get; set; }
    /// <summary>Set by Pay Now: picks a card terminal for the single card; gets the current one.</summary>
    public Func<string?>? PickTerminal { get; set; }
    public ObservableCollection<CardEntry> Cards { get; } = [];
    public ObservableCollection<CouponEntry> Coupons { get; } = [];
    public CardEntry? SelectedCard { get; set; }
    public CouponEntry? SelectedCoupon { get; set; }
    private string _terminal = "";
    public string Terminal { get => _terminal; set => SetProperty(ref _terminal, value); }

    /// <summary>
    /// Invoice Settings > "Collect Credit Card and Food Coupon Commission Expense From Customer": the customer pays the
    /// commission on top, so only the amount less commission counts towards the bill (live original, Q24). Set by Pay Now.
    /// </summary>
    public bool CollectCommission { get; set; }
    public decimal CardNet => CardGross - (CollectCommission ? CardCommission : 0);
    public decimal FoodCouponNet => FoodCouponGross - (CollectCommission ? FoodCouponCommission : 0);

    // ---- Cheque ----
    public string ChequeAmountText { get => _chequeAmountText; set => SetText(ref _chequeAmountText, value); }
    public string ChequeNumber { get => _chequeNumber; set => SetProperty(ref _chequeNumber, value); }
    public string ChequeBankName { get => _chequeBankName; set => SetProperty(ref _chequeBankName, value); }
    public DateTime? ChequeDate { get => _chequeDate; set => SetProperty(ref _chequeDate, value); }

    // ---- Store Credit / Advance Amount ----
    public decimal StoreCreditAvailable => Customer?.StoreCredit ?? 0;
    public string StoreCreditText { get => _storeCreditText; set => SetText(ref _storeCreditText, value); }
    public decimal AdvanceAvailable => Customer?.AdvanceAmount ?? 0;
    public string AdvanceText { get => _advanceText; set => SetText(ref _advanceText, value); }

    // ---- Approved Pending ----
    public string ApprovedPendingText { get => _approvedPendingText; set => SetText(ref _approvedPendingText, value); }

    // ---- Finance agency (live original, Q24): the agency owes its share; the customer owes the rest only with "Allow
    // Customer Pending Also". The agency's share counts as received. ----
    /// <summary>Set by Pay Now: Invoice Settings > "Is Use Finance Agency".</summary>
    public bool FinanceAllowed { get; set; }
    /// <summary>Set by Pay Now: the agency picker behind "..."; gets the current name, null when cancelled.</summary>
    public Func<string, string?>? PickAgency { get; set; }
    /// <summary>Set by Pay Now: why this agency cannot take this amount, or null.</summary>
    public Func<string, decimal, string?>? AgencyCheck { get; set; }
    public bool UseFinanceAgency
    {
        get => _useFinanceAgency;
        set
        {
            if (!SetProperty(ref _useFinanceAgency, value)) return;
            if (value && !AllowCustomerPendingAlso) _approvedPendingText = "";
            if (!value) { _agencyName = _agencyAmountText = ""; _allowCustomerPending = false; }
            foreach (var name in new[] { nameof(AgencyName), nameof(AgencyAmountText), nameof(AllowCustomerPendingAlso), nameof(ApprovedPendingText), nameof(CustomerPendingAllowed) })
                OnPropertyChanged(name);
            Recalculate();
        }
    }
    public bool AllowCustomerPendingAlso
    {
        get => _allowCustomerPending;
        set
        {
            if (!SetProperty(ref _allowCustomerPending, value)) return;
            if (!value && UseFinanceAgency) _approvedPendingText = "";
            OnPropertyChanged(nameof(ApprovedPendingText));
            OnPropertyChanged(nameof(CustomerPendingAllowed));
            Recalculate();
        }
    }
    public bool CustomerPendingAllowed => !UseFinanceAgency || AllowCustomerPendingAlso;
    public string AgencyName { get => _agencyName; set => SetProperty(ref _agencyName, value); }
    public string AgencyAmountText { get => _agencyAmountText; set => SetText(ref _agencyAmountText, value); }
    public decimal AgencyAmount => UseFinanceAgency ? Amount(_agencyAmountText) : 0;

    // ---- Gift Card ----
    public ObservableCollection<GiftCardRow> GiftCards { get; } = [];
    public GiftCardRow? SelectedGiftCard { get => _selectedGiftCard; set => SetProperty(ref _selectedGiftCard, value); }
    public decimal GiftCardTotal => GiftCards.Sum(g => g.UsedAmount);

    // ---- Bank Transfer ----
    public string BankTransferAmountText { get => _bankTransferAmountText; set => SetText(ref _bankTransferAmountText, value); }
    public string BankTransferBankName { get => _bankTransferBankName; set => SetProperty(ref _bankTransferBankName, value); }
    public string BankAccount { get => _bankAccount; set => SetProperty(ref _bankAccount, value); }
    public DateTime? TransferDate { get => _transferDate; set => SetProperty(ref _transferDate, value); }
    public string BankTransferApproval { get => _bankTransferApproval; set => SetProperty(ref _bankTransferApproval, value); }

    // ---- Food Coupon ----
    public string FoodCouponText { get => _foodCouponText; set => SetText(ref _foodCouponText, value); }
    public string FoodCouponCommissionText { get => _foodCouponCommissionText; set => SetText(ref _foodCouponCommissionText, value); }
    public decimal FoodCouponGross => MultipleCoupons ? Coupons.Sum(c => c.Amount) : Amount(_foodCouponText);
    public decimal FoodCouponCommission => MultipleCoupons ? Coupons.Sum(c => c.Commission) : Commission(Amount(_foodCouponText), _foodCouponCommissionText);

    // ---- Discount (Receive Payment only) ----
    public string DiscountText { get => _discountText; set => SetText(ref _discountText, value); }

    // ---- Sales Return (Pay Now; amount applied from returns — display only until picker built) ----
    public decimal SalesReturnAmount
    {
        get => _salesReturnAmount;
        set
        {
            if (SetProperty(ref _salesReturnAmount, value)) Recalculate();
        }
    }

    // ---- Exchange (Pay Now label "Amount Received :"; Receive Payment "Exchange Amount :") ----
    public string ExchangeAmountLabel
    {
        get => _exchangeAmountLabel;
        set => SetProperty(ref _exchangeAmountLabel, value);
    }

    public decimal ExchangeAmount
    {
        get => _exchangeAmount;
        set
        {
            if (SetProperty(ref _exchangeAmount, value)) Recalculate();
        }
    }

    // ---- Financial Account (Receive Payment) ----
    public string FinancialAccountAmountText
    {
        get => _financialAccountAmountText;
        set => SetText(ref _financialAccountAmountText, value);
    }

    public string FinancialAccountName
    {
        get => _financialAccountName;
        set => SetProperty(ref _financialAccountName, value);
    }

    // ---- Totals (right-hand side of the panel) ----

    /// <summary>Money taken in: every tender except Discount and Approved Pending.</summary>
    public decimal TotalReceived =>
        Amount(_cashText) + CardNet + Amount(_chequeAmountText) + Amount(_storeCreditText) + Amount(_advanceText) +
        GiftCardTotal + Amount(_bankTransferAmountText) + FoodCouponNet +
        _salesReturnAmount + _exchangeAmount + Amount(_financialAccountAmountText) + AgencyAmount;

    public decimal Discount => Amount(_discountText);
    public decimal ApprovedPending => Amount(_approvedPendingText);
    private decimal Covered => TotalReceived + Discount + ApprovedPending;
    public decimal PendingAmount => Math.Max(0, Payable - Covered);
    public decimal ReturnableBalance => Math.Max(0, Covered - Payable);
    public decimal TotalCommission => CardCommission + FoodCouponCommission;

    /// <summary>Each tender with an amount, listed under Pending Amount ("Cash :  500.00").</summary>
    public IReadOnlyList<TenderLine> TenderLines => BuildLines().ToList();

    public ICommand FillCommand { get; }
    public ICommand AddGiftCardCommand { get; }
    public ICommand PickAgencyCommand { get; }
    public ICommand AddCardCommand { get; }
    public ICommand RemoveCardCommand { get; }
    public ICommand AddCouponCommand { get; }
    public ICommand RemoveCouponCommand { get; }
    public ICommand PickTerminalCommand { get; }
    public ICommand RemoveGiftCardCommand { get; }

    /// <summary>Checks the amounts. Returns the problem to show, or null when they can be saved.</summary>
    public string? Validate()
    {
        foreach (var (name, text) in AmountFields())
        {
            if (text.Trim().Length == 0) continue;
            if (!TryParse(text, out var value)) return $"Enter a valid amount for {name}.";
            if (value < 0) return $"{name} cannot be less than 0.";
        }
        if (!TryParse(_cardCommissionText, out var cardPct) || !TryParse(_foodCouponCommissionText, out var couponPct)
            || cardPct is < 0 or >= 100 || couponPct is < 0 or >= 100)
            return "Enter a valid commission percent.";
        if (GiftCards.Any(g => g.UsedAmount < 0)) return "Gift card used amount cannot be less than 0.";
        if (GiftCards.Any(g => g.UsedAmount > 0 && g.Number.Trim().Length == 0)) return "Enter the gift card number.";
        if (GiftCardLookup is not null)
        {
            foreach (var group in GiftCards.Where(g => g.UsedAmount > 0).GroupBy(g => g.Number.Trim(), StringComparer.OrdinalIgnoreCase))
            {
                var check = GiftCardLookup(group.Key);
                if (!check.Ok) return check.Message;
                var used = group.Sum(g => g.UsedAmount);
                if (used > check.Balance) return $"Gift card {group.Key} has only {check.Balance:N2} left.";
            }
        }

        if (Customer is null && (Amount(_storeCreditText) > 0 || Amount(_advanceText) > 0 || ApprovedPending > 0))
            return "Select a customer to use store credit, advance amount or approved pending.";
        if (Amount(_storeCreditText) > StoreCreditAvailable)
            return $"Store Credit used cannot be more than the available {StoreCreditAvailable:N2}.";
        if (Amount(_advanceText) > AdvanceAvailable)
            return $"Advance Amount used cannot be more than the available {AdvanceAvailable:N2}.";
        if (UseFinanceAgency)
        {
            if (!TryParse(_agencyAmountText, out _) || AgencyAmount <= 0) return "Enter the Finance Agency Pending Amount.";
            if (Customer is null) return "Please select a 'Customer'.";
            if (AgencyCheck?.Invoke(AgencyName, AgencyAmount) is { } agencyProblem) return agencyProblem;
        }
        if (ApprovedPending > 0 && AvailableCredit is { } credit && ApprovedPending > credit)
            return $"Approved Pending cannot be more than the available credit limit {credit:N2}.";
        if (Amount(_chequeAmountText) > 0 && _chequeNumber.Trim().Length == 0) return "Enter the cheque number.";

        // Only cash can be more than what is due: the extra is given back as change.
        var overpaid = Covered - Payable;
        if (overpaid > Amount(_cashText))
            return "Only cash can be more than the amount due. Lower the card, cheque, credit or other amounts.";
        return null;
    }

    /// <summary>The tenders to record, one per way of paying (and one per gift card). Approved Pending is not a payment.</summary>
    public IReadOnlyList<InvoicePayment> BuildTenders(DateTime at)
    {
        var list = new List<InvoicePayment>();
        void Add(decimal amount, InvoicePayment payment)
        {
            if (amount > 0) list.Add(payment);
        }

        Add(Amount(_cashText), new InvoicePayment(at, Amount(_cashText), "Cash"));
        foreach (var card in MultipleCards ? Cards.ToList()
                     : [new CardEntry(CardGross, CardCommission, _cardHolderName.Trim(), _cardBankName.Trim(), _cardApprovalNumber.Trim(), Terminal.Trim())])
            Add(card.Amount - (CollectCommission ? card.Commission : 0), new InvoicePayment(at, card.Amount - (CollectCommission ? card.Commission : 0), "Card")
            {
                CardHolderName = card.Holder,
                BankName = card.Bank,
                ApprovalNumber = card.Approval,
                Terminal = card.Terminal,
                CommissionAmount = card.Commission,
                CommissionCollected = CollectCommission,
            });
        Add(Amount(_chequeAmountText), new InvoicePayment(at, Amount(_chequeAmountText), "Cheque")
        {
            ChequeNumber = _chequeNumber.Trim(),
            BankName = _chequeBankName.Trim(),
            Narration = _chequeDate is { } d ? $"Cheque dated {d:dd/MM/yyyy}" : "",
        });
        Add(Amount(_storeCreditText), new InvoicePayment(at, Amount(_storeCreditText), "Store Credit"));
        Add(Amount(_advanceText), new InvoicePayment(at, Amount(_advanceText), "Advance Amount"));
        foreach (var card in GiftCards.Where(g => g.UsedAmount > 0))
            list.Add(new InvoicePayment(at, card.UsedAmount, "Gift Card") { GiftCardNumber = card.Number.Trim() });
        Add(Amount(_bankTransferAmountText), new InvoicePayment(at, Amount(_bankTransferAmountText), "Bank Transfer")
        {
            BankName = _bankTransferBankName.Trim(),
            ApprovalNumber = _bankTransferApproval.Trim(),
            Narration = _bankAccount.Trim().Length > 0 ? $"To account {_bankAccount.Trim()}" : "",
        });
        foreach (var coupon in MultipleCoupons ? Coupons.ToList() : [new CouponEntry("", FoodCouponGross, FoodCouponCommission)])
            Add(coupon.Amount - (CollectCommission ? coupon.Commission : 0), new InvoicePayment(at, coupon.Amount - (CollectCommission ? coupon.Commission : 0), "Food Coupon")
            {
                CouponName = coupon.Name,
                CommissionAmount = coupon.Commission,
                CommissionCollected = CollectCommission,
            });
        Add(_salesReturnAmount, new InvoicePayment(at, _salesReturnAmount, "Sales Return"));
        Add(_exchangeAmount, new InvoicePayment(at, _exchangeAmount, "Exchange"));
        Add(Amount(_financialAccountAmountText), new InvoicePayment(at, Amount(_financialAccountAmountText), "Financial Account")
        {
            Narration = _financialAccountName.Trim(),
        });
        Add(AgencyAmount, new InvoicePayment(at, AgencyAmount, Services.StoreData.FinanceAgencyMode) { FinanceAgency = AgencyName.Trim() });
        Add(Discount, new InvoicePayment(at, Discount, "Discount"));
        return list;
    }

    /// <summary>Clears every amount (Receive Payment after a new customer is picked).</summary>
    public void Clear()
    {
        _cashText = _cardAmountText = _chequeAmountText = _storeCreditText = _advanceText = "";
        _approvedPendingText = _bankTransferAmountText = _foodCouponText = _discountText = "";
        _financialAccountAmountText = _financialAccountName = _agencyName = _agencyAmountText = "";
        _useFinanceAgency = _allowCustomerPending = false;
        _terminal = "";
        Cards.Clear();
        Coupons.Clear();
        _salesReturnAmount = _exchangeAmount = 0;
        GiftCards.Clear();
        OnPropertyChanged(string.Empty);
        Recalculate();
    }

    // ---- Helpers ----

    /// <summary>Ctrl+P / the purple arrow: puts what is still pending into this tab's amount.</summary>
    private void Fill(string tab)
    {
        var current = tab switch
        {
            "Card" => _cardAmountText,
            "Cheque" => _chequeAmountText,
            "StoreCredit" => _storeCreditText,
            "Advance" => _advanceText,
            "ApprovedPending" => _approvedPendingText,
            "Agency" => _agencyAmountText,
            "BankTransfer" => _bankTransferAmountText,
            "FoodCoupon" => _foodCouponText,
            "Discount" => _discountText,
            "Finance" => _financialAccountAmountText,
            _ => _cashText,
        };
        var due = Math.Max(0, Payable - (Covered - Amount(current)));
        if (tab == "StoreCredit") due = Math.Min(due, StoreCreditAvailable);
        if (tab == "Advance") due = Math.Min(due, AdvanceAvailable);
        if (tab == "ApprovedPending" && AvailableCredit is { } credit) due = Math.Min(due, credit);
        var text = due.ToString("0.00", CultureInfo.CurrentCulture);
        switch (tab)
        {
            case "Card": CardAmountText = text; break;
            case "Cheque": ChequeAmountText = text; break;
            case "StoreCredit": StoreCreditText = text; break;
            case "Advance": AdvanceText = text; break;
            case "ApprovedPending": ApprovedPendingText = text; break;
            case "Agency": AgencyAmountText = text; break;
            case "BankTransfer": BankTransferAmountText = text; break;
            case "FoodCoupon": FoodCouponText = text; break;
            case "Discount": DiscountText = text; break;
            case "Finance": FinancialAccountAmountText = text; break;
            default: CashText = text; break;
        }
    }

    private void AddGiftCard()
    {
        var row = new GiftCardRow();
        GiftCards.Add(row);
        SelectedGiftCard = row;
    }

    private void RemoveGiftCard()
    {
        if (SelectedGiftCard is { } row) GiftCards.Remove(row);
        SelectedGiftCard = GiftCards.LastOrDefault();
    }

    private IEnumerable<TenderLine> BuildLines()
    {
        (string Mode, decimal Amount)[] all =
        [
            ("Cash", Amount(_cashText)), ("Card", CardNet), ("Cheque", Amount(_chequeAmountText)),
            ("Store Credit", Amount(_storeCreditText)), ("Advance", Amount(_advanceText)), ("Approved Pending", ApprovedPending + AgencyAmount),
            ("Gift Card", GiftCardTotal), ("Bank Transfer", Amount(_bankTransferAmountText)), ("Food Coupon", FoodCouponNet),
            ("Sales Return", _salesReturnAmount), ("Exchange", _exchangeAmount),
            ("Financial Account", Amount(_financialAccountAmountText)),
            ("Discount", Discount),
        ];
        return all.Where(t => t.Amount > 0).Select(t => new TenderLine(t.Mode, t.Amount));
    }

    private IEnumerable<(string Name, string Text)> AmountFields()
    {
        yield return ("Cash", _cashText);
        yield return ("Card", _cardAmountText);
        yield return ("Cheque", _chequeAmountText);
        yield return ("Store Credit", _storeCreditText);
        yield return ("Advance Amount", _advanceText);
        yield return ("Approved Pending", _approvedPendingText);
        yield return ("Bank Transfer", _bankTransferAmountText);
        yield return ("Food Coupon", _foodCouponText);
        yield return ("Discount", _discountText);
        yield return ("Financial Account", _financialAccountAmountText);
    }

    private void SetText(ref string field, string value, [CallerMemberName] string? name = null)
    {
        if (SetProperty(ref field, value, name)) Recalculate();
    }

    private void Recalculate()
    {
        foreach (var name in new[]
                 {
                     nameof(TotalReceived), nameof(PendingAmount), nameof(ReturnableBalance), nameof(TotalCommission),
                     nameof(TenderLines), nameof(CardNet), nameof(FoodCouponNet), nameof(CardGross), nameof(FoodCouponGross), nameof(CardCommission), nameof(FoodCouponCommission), nameof(GiftCardTotal),
                     nameof(IsActive), nameof(Discount), nameof(ApprovedPending), nameof(AgencyAmount),
                 })
            OnPropertyChanged(name);
        CommandManager.InvalidateRequerySuggested();
        TotalsChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Raised whenever an amount changes, so the owner can refresh its own boxes.</summary>
    public event EventHandler? TotalsChanged;

    private static decimal Commission(decimal amount, string percentText) =>
        TryParse(percentText, out var pct) ? Math.Round(amount * pct / 100m, 2, MidpointRounding.AwayFromZero) : 0;

    private static decimal Amount(string text) => TryParse(text, out var v) && v > 0 ? v : 0;

    private static bool TryParse(string text, out decimal value)
    {
        if (text.Trim().Length == 0)
        {
            value = 0;
            return true;
        }
        return decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out value);
    }
}
