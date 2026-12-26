using System.Collections.ObjectModel;
using System.Windows.Input;
using SmartPOSv1.Infrastructure;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.ViewModels;

/// <summary>One pending invoice in Receive Payment's "Invoice Info" grid (04_Receive_Payment/0014).</summary>
public sealed class ReceivableInvoiceRow : ObservableObject
{
    private bool _isSelected;
    private decimal _adjustedAmount;

    public ReceivableInvoiceRow(SavedInvoice invoice) => Invoice = invoice;

    public SavedInvoice Invoice { get; }
    public string InvoiceNumber => Invoice.Number;
    public DateTime InvoiceDate => Invoice.SavedAt;
    public int DaysDue => Math.Max(0, (DateTime.Today - Invoice.SavedAt.Date).Days);
    public decimal PendingAmount => Invoice.PendingAmount;

    /// <summary>No penalty rules are set up in the sample data, so the penalty columns stay 0.00.</summary>
    public decimal PenaltyAmount => 0;
    public decimal ActualPenaltyAmount => 0;
    public decimal AdjustedPenaltyAmount => 0;

    public bool IsSelected
    {
        get => _isSelected;
        set
        {
            if (SetProperty(ref _isSelected, value)) SelectionChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <summary>Part of the money received that goes to this invoice (shared oldest first).</summary>
    public decimal AdjustedAmount
    {
        get => _adjustedAmount;
        set
        {
            if (SetProperty(ref _adjustedAmount, value)) OnPropertyChanged(nameof(AdjustBalance));
        }
    }

    public decimal AdjustBalance => PendingAmount - AdjustedAmount;

    public event EventHandler? SelectionChanged;
}

/// <summary>
/// Receive Payment (billing tool strip "Receive Payments", 04_Receive_Payment/0014): money a customer pays against
/// invoices still pending. The amount received is shared over the ticked invoices, oldest first.
/// </summary>
public sealed class ReceivePaymentViewModel : ObservableObject
{
    private readonly StoreData _store;
    private readonly DialogService _dialogs;
    private readonly CashRegisterInfo _register;
    private Customer? _customer;
    private string _customerEmail = "";
    private string _customerMobile = "";
    private ReceivableInvoiceRow? _selectedRow;
    private string _note = "";
    private bool _saveReturnableAsAdvance;
    private bool _sendEmail;
    private string _error = "";

    public ReceivePaymentViewModel(StoreData store, DialogService dialogs, CashRegisterInfo register)
    {
        _store = store;
        _dialogs = dialogs;
        _register = register;
        ReceiptNumber = store.PeekReceiptNumber(register.Location);
        Payment.GiftCardLookup = number => _store.CheckGiftCard(number) is var c ? (c.Ok, c.Message, c.Balance) : default;
        Payment.TotalsChanged += (_, _) =>
        {
            Error = "";
            Allocate();
        };

        PickCustomerCommand = new RelayCommand(PickCustomer);
        SelectOverdueCommand = new RelayCommand(SelectOverdue);
        ViewInvoiceCommand = new RelayCommand(ViewInvoice);
        SelectAllCommand = new RelayCommand(SelectAll);
        UnselectAllCommand = new RelayCommand(UnselectAll);
        InvertSelectionCommand = new RelayCommand(InvertSelection);
        AdjustCommand = new RelayCommand(Allocate, () => Rows.Any(r => r.IsSelected));
        PickMessageCommand = new RelayCommand(PickMessage);
        NotBuiltCommand = new RelayCommand(p => Error = $"{p as string ?? "This"} is not built yet.");
        // Live original Receive Payment Exchange tab labels "Exchange Amount :" (Pay Now uses "Amount Received :").
        Payment.ExchangeAmountLabel = "Exchange Amount :";
    }

    public PaymentDetailViewModel Payment { get; } = new();

    // ---- Receive Payment Number ----
    public string ReceiptNumber { get; }
    public DateTime Date => DateTime.Today;
    public string BusinessLocation => _register.Location.ShopName;
    public string CashRegister => _register.Name;

    // ---- Customer Info ----
    /// <summary>Opens Receive Payment for a customer chosen beforehand (Customers > Receive Payment, 11_Customers/0084).</summary>
    public void StartWith(Customer customer) => Customer = customer;

    public Customer? Customer
    {
        get => _customer;
        private set
        {
            if (!SetProperty(ref _customer, value)) return;
            OnPropertyChanged(nameof(CustomerName));
            CustomerEmail = value?.Email ?? "";
            CustomerMobile = value?.Mobile ?? "";
            Payment.Customer = value;
            LoadInvoices();
        }
    }

    public string CustomerName => Customer?.Name ?? "";
    public string CustomerEmail { get => _customerEmail; set => SetProperty(ref _customerEmail, value); }
    public string CustomerMobile { get => _customerMobile; set => SetProperty(ref _customerMobile, value); }
    public bool SendEmail { get => _sendEmail; set => SetProperty(ref _sendEmail, value); }

    /// <summary>Opening balance not tied to an invoice. The sample data has none.</summary>
    public decimal OtherPendingAmount => 0;

    public decimal CurrentPayableAmount => Rows.Sum(r => r.PendingAmount) + OtherPendingAmount;

    // ---- Invoice Info ----
    public ObservableCollection<ReceivableInvoiceRow> Rows { get; } = [];
    public ReceivableInvoiceRow? SelectedRow { get => _selectedRow; set => SetProperty(ref _selectedRow, value); }

    // ---- Payment Detail ----
    public decimal TotalSelectedPayable => Rows.Where(r => r.IsSelected).Sum(r => r.PendingAmount);

    /// <summary>What the customer still owes on all their invoices once this payment is saved.</summary>
    public decimal RemainingAfterPayment =>
        CurrentPayableAmount - Math.Min(TotalSelectedPayable, Payment.TotalReceived + Payment.Discount);

    public string Note { get => _note; set => SetProperty(ref _note, value); }
    public bool SaveReturnableAsAdvance { get => _saveReturnableAsAdvance; set => SetProperty(ref _saveReturnableAsAdvance, value); }
    public string Error { get => _error; set => SetProperty(ref _error, value); }

    /// <summary>Status text for the billing screen after a save.</summary>
    public string? SavedMessage { get; private set; }

    public ICommand PickCustomerCommand { get; }
    public ICommand SelectOverdueCommand { get; }
    public ICommand ViewInvoiceCommand { get; }
    public ICommand SelectAllCommand { get; }
    public ICommand UnselectAllCommand { get; }
    public ICommand AdjustCommand { get; }
    public ICommand PickMessageCommand { get; }
    public ICommand InvertSelectionCommand { get; }
    public ICommand NotBuiltCommand { get; }

    /// <summary>Checks and saves the receipt. Returns false with <see cref="Error"/> set when it cannot be saved.</summary>
    public bool TrySave(bool print)
    {
        if (Customer is not { } customer)
        {
            // behaviour_map 15 / live HDPOS Save (F8) with no customer.
            Error = "Please Select 'Customer'.";
            return false;
        }
        if (TotalSelectedPayable <= 0)
        {
            Error = "Tick the invoices this payment is for.";
            return false;
        }
        if (Payment.Validate() is { } problem)
        {
            Error = problem;
            return false;
        }
        if (Payment.TotalReceived + Payment.Discount <= 0)
        {
            Error = "Enter the amount received.";
            return false;
        }
        Allocate();
        var allocations = Rows.Where(r => r.IsSelected && r.AdjustedAmount > 0).Select(r => (r.Invoice, r.AdjustedAmount)).ToList();
        var returnable = Payment.ReturnableBalance;
        var tenders = Payment.BuildTenders(DateTime.Now);
        string receipt;
        try
        {
            receipt = _store.ReceiveCustomerPayment(customer, allocations, tenders, _register, DateTime.Now,
                returnable, SaveReturnableAsAdvance && returnable > 0, Note.Trim());
        }
        catch (InvalidOperationException ex)
        {
            Error = ex.Message;
            return false;
        }
        var received = allocations.Sum(a => a.AdjustedAmount);
        var printed = false;
        for (var copy = 0; print && copy < _store.Settings.ReceiptsToPrint; copy++)
        {
            if (!PrintReceipt(receipt, customer.Name, allocations, tenders, returnable)) break;
            printed = true;
        }
        SavedMessage = $"Payment {receipt} saved: {received:N2} received from {customer.Name}" +
                       (returnable > 0 ? SaveReturnableAsAdvance ? $", {returnable:N2} kept as advance." : $", give back {returnable:N2}." : ".") +
                       (printed ? " Printed." : "");
        return true;
    }

    private void PickCustomer()
    {
        var picked = _dialogs.PickCustomer(_store);
        if (picked is null) return;
        Customer = picked;
        if (Rows.Count == 0) Error = $"{picked.Name} has no invoices pending.";
    }

    private void LoadInvoices()
    {
        Rows.Clear();
        Payment.Clear();
        if (Customer is { } customer)
            foreach (var invoice in _store.PendingInvoicesOf(customer))
            {
                var row = new ReceivableInvoiceRow(invoice);
                row.SelectionChanged += (_, _) => SelectionChanged();
                Rows.Add(row);
            }
        SelectedRow = Rows.FirstOrDefault();
        OnPropertyChanged(nameof(CurrentPayableAmount));
        SelectionChanged();
    }

    private void SelectionChanged()
    {
        Payment.Payable = TotalSelectedPayable;
        OnPropertyChanged(nameof(TotalSelectedPayable));
        Allocate();
        CommandManager.InvalidateRequerySuggested();
    }

    private void SetAll(bool selected)
    {
        foreach (var row in Rows) row.IsSelected = selected;
    }

    private void ViewInvoice()
    {
        if (Rows.Count == 0) { Info("There is no Invoice in the grid."); return; }
        if (SelectedRow is null) { Info("There is no Invoice in the grid."); return; }
        _dialogs.ShowInvoiceDetails(SelectedRow.Invoice, _store, _register);
    }

    private void SelectAll()
    {
        if (Rows.Count == 0) { Info("There is no Invoice in the grid."); return; }
        SetAll(true);
    }

    /// <summary>Invert Invoice Selection (behaviour_map/15 tile 5): ticked rows untick and the others tick.</summary>
    private void InvertSelection()
    {
        if (Rows.Count == 0) { Info("There is no Invoice in the grid."); return; }
        foreach (var row in Rows) row.IsSelected = !row.IsSelected;
    }

    private void UnselectAll()
    {
        // Original wording omits "the" for this tile (behaviour_map 15).
        if (Rows.Count == 0) { Info("There is no Invoice in grid."); return; }
        SetAll(false);
    }

    /// <summary>Save &amp; Print (F5): the receipt on the default printer, as a slip (number, customer, invoices, tenders).</summary>
    private bool PrintReceipt(string receipt, string customer, IReadOnlyList<(SavedInvoice Invoice, decimal AdjustedAmount)> allocations,
        IReadOnlyList<InvoicePayment> tenders, decimal returnable)
    {
        var rows = allocations.Select(a => (IReadOnlyList<string>)[a.Invoice.Number, Views.DocumentPrint.Money(a.AdjustedAmount)]).ToList();
        var totals = new List<(string, string)> { ("Total Received", Views.DocumentPrint.Money(tenders.Sum(t => t.Amount))) };
        totals.AddRange(tenders.Select(t => (t.Mode, Views.DocumentPrint.Money(t.Amount))));
        if (returnable > 0) totals.Add((SaveReturnableAsAdvance ? "Kept As Advance" : "Returnable", Views.DocumentPrint.Money(returnable)));
        return _dialogs.PrintSlip("RECEIPT", receipt, DateTime.Now,
            [("Customer", customer), ("Cash Register", _register.Name)],
            new Views.DocumentPrint.SlipTable(["Invoice Number", ">Amount"], rows), totals, Note.Trim().Length > 0 ? Note.Trim() : null);
    }

    // Pick Message opens Manage Document Note over Set-Up > Document Notes (behaviour_map/11 021_pick_message.png).
    private void PickMessage()
    {
        if (_dialogs.PickDocumentNote(_store, "Sales Invoice") is { } note) Note = note;
    }

    private void Info(string message)
    {
        var owner = System.Windows.Application.Current?.Windows.OfType<System.Windows.Window>()
            .FirstOrDefault(w => w.IsActive) ?? System.Windows.Application.Current?.MainWindow;
        if (owner is not null)
            Views.MessageWindow.ShowInfo(owner, "Information", message);
        else
            Error = message;
    }

    /// <summary>Warning tile: ticks only the invoices pending for more than 30 days (assumed meaning; the reference has no tooltip).</summary>
    private void SelectOverdue()
    {
        if (Rows.Count == 0) { Info("There is no Invoice in the grid."); return; }
        foreach (var row in Rows) row.IsSelected = row.DaysDue > 30;
        if (!Rows.Any(r => r.IsSelected)) Error = "No invoice has been pending for more than 30 days.";
    }

    /// <summary>Shares the money received (and any discount) over the ticked invoices, oldest first.</summary>
    private void Allocate()
    {
        var left = Payment.TotalReceived + Payment.Discount;
        foreach (var row in Rows.OrderBy(r => r.InvoiceDate))
        {
            var amount = row.IsSelected ? Math.Min(left, row.PendingAmount) : 0;
            row.AdjustedAmount = amount;
            left -= amount;
        }
        OnPropertyChanged(nameof(RemainingAfterPayment));
    }
}
