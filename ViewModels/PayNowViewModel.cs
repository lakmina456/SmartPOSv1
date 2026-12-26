using System.Windows.Input;
using SmartPOSv1.Infrastructure;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.ViewModels;

/// <summary>One tax line in Pay Now's "Tax Details" list, e.g. "CGST@2.5   3.25" (0034).</summary>
public sealed record TaxDetailLine(string Name, decimal Amount)
{
    public string Text => $"{Name,-20}{Amount,10:N2}";
}

/// <summary>What the cashier chose in Pay Now; the billing screen saves the invoice from it.</summary>
public sealed record PayNowResult(
    IReadOnlyList<InvoicePayment> Tenders, decimal Returnable, bool ReturnableAsAdvance, string Note, bool Delivered, bool Print,
    SalesCharges Charges);

/// <summary>
/// Pay Now (F8) from the billing screen: 05_Test_Sale_Workflow/0034 (open), 0035-0043 (tabs), 0044 (cash 500 entered).
/// Shows the invoice totals and tax split, takes the payment on the tabs and works out the returnable balance.
/// </summary>
public sealed class PayNowViewModel : ObservableObject
{
    private readonly BillingViewModel _billing;
    private readonly StoreData _store;
    private readonly DialogService _dialogs;
    private string _customerEmail;
    private string _customerMobile;
    private string _note = "";
    private bool _goodsDelivered = true;
    private bool _printDeliveryChallan;
    private bool _saveReturnableAsAdvance;
    private bool _sendEmail;
    private string _error = "";
    private string _freightText = "0.00";
    private string _packingText = "0.00";
    private TaxDefinition? _additionalTax;
    private bool _applyOnBasic;

    public PayNowViewModel(BillingViewModel billing, StoreData store, DialogService dialogs)
    {
        _billing = billing;
        _store = store;
        _dialogs = dialogs;
        _customerEmail = billing.CustomerInfo?.Email ?? "";
        _customerMobile = billing.CustomerInfo?.Mobile ?? "";
        Payment.Customer = billing.CustomerInfo;
        Payment.GiftCardLookup = number => _store.CheckGiftCard(number) is var c ? (c.Ok, c.Message, c.Balance) : default;
        Payment.AvailableCredit = AvailableCreditLimit;
        if (billing.Editing is { } original)
        {
            _note = original.Note;
            _goodsDelivered = original.IsDelivered;
            _freightText = original.Charges.Freight.ToString("0.00");
            _packingText = original.Charges.Packing.ToString("0.00");
            _additionalTax = TaxCatalog.All.FirstOrDefault(t => t.Name == original.Charges.AdditionalTaxName);
        }
        Payment.Payable = Total;
        Payment.TotalsChanged += (_, _) =>
        {
            Error = "";
            OnPropertyChanged(nameof(CanKeepAsAdvance));
        };

        PickCustomerCommand = new RelayCommand(PickCustomer);
        PickSalesExecutiveCommand = new RelayCommand(() =>
        {
            if (_dialogs.PickEmployee(_store) is { } employee) SalesExecutive = employee.Name;
            OnPropertyChanged(nameof(SalesExecutive));
        });
        SpotDiscountCommand = new RelayCommand(() => RunOnBill(_billing.AddSpotDiscountCommand), () => _billing.HasLines);
        CancelSpotCommand = new RelayCommand(() => RunOnBill(_billing.CancelSpotDiscountCommand), () => _billing.HasSpotDiscount);
        NotBuiltCommand = new RelayCommand(p => Error = $"{p as string ?? "This"} is not built yet.");
        PickMessageCommand = new RelayCommand(() =>
        {
            if (_dialogs.PickDocumentNote(_store, "Sales Invoice") is { } note) Note = note;
        });
        DenominationCalculatorCommand = new RelayCommand(() =>
        {
            if (_dialogs.CountDenominations() is { } counted)
                Payment.CashText = counted.ToString("0.00", System.Globalization.CultureInfo.CurrentCulture);
        });
        PickAdditionalTaxCommand = new RelayCommand(() =>
        {
            if (_dialogs.ShowTaxManager(_store, isPicker: true, _additionalTax?.Name) is { } tax) SetAdditionalTax(tax);
        });
        // An edited invoice keeps its own additional tax, or none.
        if (ShowAdditionalTax && billing.Editing is null) _additionalTax = TaxCatalog.Find(store.Settings.DefaultAdditionalTax);
        Payment.Payable = Total;
    }

    public PaymentDetailViewModel Payment { get; } = new();

    /// <summary>Invoice Settings > Default payment mode: the tab Pay Now opens with.</summary>
    public string DefaultPaymentMode => _store.Settings.DefaultPaymentMode;

    // ---- Header ----
    public string InvoiceNumber => _billing.InvoiceNumber;
    public DateTime InvoiceDate => _billing.InvoiceDate;

    // ---- Customer Info ----
    public string Customer => _billing.CustomerInfo?.Name ?? _billing.Customer;
    public string SalesExecutive { get => _billing.SalesExecutive; set => _billing.SalesExecutive = value; }
    public string CustomerEmail { get => _customerEmail; set => SetProperty(ref _customerEmail, value); }
    public string CustomerMobile { get => _customerMobile; set => SetProperty(ref _customerMobile, value); }
    public bool SendEmail { get => _sendEmail; set => SetProperty(ref _sendEmail, value); }

    /// <summary>Credit limit less what the customer already owes. 0 for a walk-in customer (0034 shows 0.00).</summary>
    public decimal AvailableCreditLimit => _billing.CustomerInfo is { } c
        ? Math.Max(0, _store.CreditLimitOf(c) - _store.PendingInvoicesOf(c).Sum(i => i.PendingAmount))
        : 0;

    // ---- Additional Charges and Additional Tax (Invoice Settings > Payment Settings; tutorials D090, D004) ----
    public bool ShowCharges => _store.Settings.ApplyAdditionalCharges;
    public bool ShowAdditionalTax => _store.Settings.ApplyAdditionalTax;
    public string FreightText { get => _freightText; set { if (SetProperty(ref _freightText, value)) RefreshTotals(); } }
    public string PackingText { get => _packingText; set { if (SetProperty(ref _packingText, value)) RefreshTotals(); } }
    public string AdditionalTaxName => _additionalTax?.Name ?? "";

    /// <summary>On: the tax is worked out on the total without the tax already in it.</summary>
    public bool ApplyOnBasic { get => _applyOnBasic; set { if (SetProperty(ref _applyOnBasic, value)) RefreshTotals(); } }

    public decimal AdditionalTaxAmount
    {
        get
        {
            if (_additionalTax is null) return 0;
            var amount = _billing.Total;
            if (ApplyOnBasic)
            {
                var linesTotal = _billing.Lines.Sum(l => l.LineTotal);
                amount -= linesTotal == 0 ? 0 : Math.Round(TaxIncluded * _billing.Total / linesTotal, 2);
            }
            return Money(amount * _additionalTax.Percent / 100m);
        }
    }

    public SalesCharges Charges => new(
        ShowCharges ? Amount(FreightText) : 0, ShowCharges ? Amount(PackingText) : 0,
        AdditionalTaxAmount == 0 ? "" : AdditionalTaxName, AdditionalTaxAmount);

    public void SetAdditionalTax(TaxDefinition? tax)
    {
        _additionalTax = tax;
        RefreshTotals();
    }

    private static decimal Money(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    private static decimal Amount(string text) =>
        decimal.TryParse(text, out var value) && value > 0 ? Money(value) : 0;

    // ---- Invoice Info ----
    public decimal TotalBeforeRoundOff => _billing.Total + Charges.Total;

    /// <summary>
    /// Settings > Invoice "Round Off" (inv.round_off): the total rounded to the nearest multiple, minus the total. The
    /// sample value 0.01 leaves totals as they are, which matches the reference's 0.00 on a 209.54 bill.
    /// </summary>
    public decimal RoundOffAmount => _store.RoundOffFor(TotalBeforeRoundOff);

    public decimal Total => TotalBeforeRoundOff + RoundOffAmount;
    public decimal QuantityTotal => _billing.QuantityTotal;
    public int NumberOfItems => _billing.Lines.Count;
    public decimal DiscountIncluded => _billing.DiscountTotal;
    public decimal TaxIncluded => _billing.Lines.Sum(l => l.TaxAmount);

    /// <summary>Tax split by component across the lines, as in the reference's list box.</summary>
    public IReadOnlyList<TaxDetailLine> TaxDetails => _billing.Lines
        .SelectMany(l => l.TaxBreakdown())
        .Where(t => t.TaxPercent > 0)
        .GroupBy(t => t.TaxName.Replace(' ', '@'))
        .OrderBy(g => g.Key, StringComparer.Ordinal)
        .Select(g => new TaxDetailLine(g.Key, g.Sum(t => t.TaxAmount)))
        .ToList();

    // ---- Payment extras ----
    public string Note { get => _note; set => SetProperty(ref _note, value); }
    public bool GoodsDelivered { get => _goodsDelivered; set => SetProperty(ref _goodsDelivered, value); }
    public bool PrintDeliveryChallan { get => _printDeliveryChallan; set => SetProperty(ref _printDeliveryChallan, value); }

    /// <summary>F4: keep the change as the customer's advance. Needs a registered customer.</summary>
    public bool SaveReturnableAsAdvance { get => _saveReturnableAsAdvance; set => SetProperty(ref _saveReturnableAsAdvance, value); }

    public bool CanKeepAsAdvance => _billing.CustomerInfo is not null;

    /// <summary>Message shown in red above the buttons when a save is refused.</summary>
    public string Error { get => _error; set => SetProperty(ref _error, value); }

    public PayNowResult? Result { get; private set; }

    /// <summary>Set when Save Estimate / Save &amp; Print Estimate succeeds (bill cleared by billing after close).</summary>
    public SavedEstimate? EstimateResult { get; private set; }

    public ICommand PickCustomerCommand { get; }
    public ICommand PickSalesExecutiveCommand { get; }
    public ICommand NotBuiltCommand { get; }
    public ICommand PickMessageCommand { get; }
    public ICommand DenominationCalculatorCommand { get; }
    public ICommand SpotDiscountCommand { get; }
    public ICommand PickAdditionalTaxCommand { get; }
    public ICommand CancelSpotCommand { get; }

    /// <summary>Save Estimate (F12) / Save &amp; Print Estimate (F11): quotation only, no payment.</summary>
    public bool TrySaveEstimate(bool print)
    {
        Error = "";
        if (!_billing.HasLines)
        {
            Error = "Invoice Quantity is zero.";
            return false;
        }
        if (_billing.Editing is { } edited)
        {
            Error = $"Invoice {edited.Number} is being edited. Save it as an invoice.";
            return false;
        }
        if (Charges != SalesCharges.None)
        {
            Error = "An estimate does not keep additional charges or additional tax. Clear them first.";
            return false;
        }
        try { EstimateResult = _billing.CommitEstimate(print); }
        catch (InvalidOperationException ex)
        {
            Error = ex.Message;
            return false;
        }
        return true;
    }

    /// <summary>Spot discount tiles work on the bill behind Pay Now, then the totals here are read again.</summary>
    private void RunOnBill(ICommand command)
    {
        if (command.CanExecute(null)) command.Execute(null);
        RefreshTotals();
    }

    private void RefreshTotals()
    {
        Payment.Payable = Total;
        foreach (var name in new[]
                 {
                     nameof(Customer), nameof(AvailableCreditLimit), nameof(TotalBeforeRoundOff), nameof(Total),
                     nameof(DiscountIncluded), nameof(TaxIncluded), nameof(TaxDetails), nameof(CanKeepAsAdvance),
                     nameof(RoundOffAmount), nameof(AdditionalTaxName), nameof(AdditionalTaxAmount),
                 })
            OnPropertyChanged(name);
    }

    /// <summary>Checks the payment and fills <see cref="Result"/>. Returns false (with <see cref="Error"/> set) when it cannot be saved.</summary>
    public bool TrySave(bool print)
    {
        if (Payment.Validate() is { } problem)
        {
            Error = problem;
            return false;
        }
        if (Payment.PendingAmount > 0)
        {
            Error = _billing.CustomerInfo is null
                ? $"Pending Amount is {Payment.PendingAmount:N2}. Receive the full amount, or pick a customer and use Approved Pending."
                : $"Pending Amount is {Payment.PendingAmount:N2}. Receive it, or put it on the Approved Pending tab.";
            return false;
        }
        if (SaveReturnableAsAdvance && _billing.CustomerInfo is null)
        {
            Error = "Pick a customer to save the returnable amount as an advance.";
            return false;
        }
        Result = new PayNowResult(Payment.BuildTenders(DateTime.Now), Payment.ReturnableBalance,
            SaveReturnableAsAdvance && Payment.ReturnableBalance > 0, Note, GoodsDelivered, print, Charges);
        return true;
    }

    /// <summary>Customer link / "..." / Alt+C: picks a customer; the billing screen applies their price list.</summary>
    private void PickCustomer()
    {
        var picked = _dialogs.PickCustomer(_store);
        if (picked is null) return;
        _billing.ApplyCustomer(picked);
        CustomerEmail = picked.Email;
        CustomerMobile = picked.Mobile;
        Payment.Customer = picked;
        Payment.AvailableCredit = AvailableCreditLimit;
        RefreshTotals();
    }
}
