using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Media;
using System.Windows.Input;
using SmartPOSv1.Infrastructure;
using SmartPOSv1.Models;
using SmartPOSv1.Services;
using SmartPOSv1.Views;

namespace SmartPOSv1.ViewModels;

public enum RefundMode { StoreCredit, Cash, GiftCard, Cheque, BankTransfer, SaveAdvance }

/// <summary>
/// Which screen the return form is: Composite Sales Return (billing tool strip), New Sales Return and
/// View Sales Return (both from the Sales Return Manager, 03_Sales_Return/0013 and 0012).
/// </summary>
public enum SalesReturnMode { Composite, New, View }

/// <summary>One item being returned. Price and quantity limits come from the original invoice line.</summary>
public sealed class ReturnLine : ObservableObject
{
    private int _serialNo;

    public ReturnLine(InvoiceLine line, int sourceIndex, decimal maxQuantity)
    {
        Line = line;
        SourceIndex = sourceIndex;
        MaxQuantity = maxQuantity;
        line.PropertyChanged += (_, e) =>
        {
            OnPropertyChanged(e.PropertyName);
            OnPropertyChanged(nameof(Amount));
            OnPropertyChanged(nameof(BasicTax));
            OnPropertyChanged(nameof(BasicUnitPrice));
        };
    }

    public InvoiceLine Line { get; }

    /// <summary>Index of the line on the original invoice, or -1 for a return without invoice.</summary>
    public int SourceIndex { get; }

    /// <summary>Most that may be returned (quantity still on the invoice line), or null without invoice.</summary>
    public decimal MaxQuantity { get; }

    /// <summary>Price the item was sold at; a return may not refund more per unit.</summary>
    public decimal SoldPrice { get; init; }

    public int SerialNo { get => _serialNo; set => SetProperty(ref _serialNo, value); }
    public string Barcode => Line.Product.Code;
    public string ItemName => Line.Product.Name;
    public decimal BasicUnitPrice => Line.BasePrice;
    public decimal BasicTax => Line.UnitPrice - Line.BasePrice;
    public string TaxType => Line.Product.TaxRate == 0 ? "Exempt" : "GST";
    public decimal TaxPercent => Line.Product.TaxRate;
    public decimal UnitPrice => Line.UnitPrice;
    public decimal Quantity => Line.Quantity;
    public string Unit => Line.Product.Unit;
    public decimal Amount => Line.LineTotal;

    /// <summary>Item search code (blank in this catalog, as in the reference rows).</summary>
    public string SearchCode => "";
}

/// <summary>State and rules of the Composite Sales Return screen.</summary>
public sealed class SalesReturnViewModel : ObservableObject
{
    private readonly ProductCatalog _catalog;
    private readonly DialogService _dialogs;
    private readonly StoreData _store;
    private readonly CashRegisterInfo _register;

    private bool _allowWithoutInvoice;
    private string _invoiceNumberText = "";
    private string _referenceNumber = "";
    private SavedInvoice? _invoice;
    private string _customer = "";
    private string _customerEmail = "";
    private string _customerMobile = "";
    private bool _sendEmail;
    private bool _sendSms;
    private RefundMode _refundMode = RefundMode.StoreCredit;
    private string _barcodeText = "";
    private string _itemNameText = "";
    private string _searchCodeText = "";
    private ReturnLine? _selectedLine;
    private string _salesExecutive = "";
    private string _notes = "";
    private bool _showTaxes = true;
    private string _message = "";
    private bool _messageIsError;
    private string _returnNumber = "";
    private DateTime _returnDate;
    private string _warehouse = "";
    private string _freightChargeText = "0.00";
    private string _packingChargeText = "0.00";
    private string _additionalTaxText = "0.00";

    private static readonly string[] DocumentNotes =
    [
        "Goods returned in good condition.",
        "Customer not satisfied with the product.",
        "Damaged / defective item.",
        "Wrong item delivered.",
        "Exchange against a new sale.",
    ];

    public SalesReturnViewModel(ProductCatalog catalog, DialogService dialogs, StoreData store, CashRegisterInfo register,
        SalesReturnMode mode = SalesReturnMode.Composite)
    {
        _catalog = catalog;
        _dialogs = dialogs;
        _store = store;
        _register = register;
        Mode = mode;
        _returnNumber = store.PeekReturnNumber(register.Location);
        _returnDate = DateTime.Today;
        LocationName = register.Location.ShopName;
        _warehouse = register.Location.ShopName;
        // New Sales Return opens on Return Cash (0013); Composite Sales Return on Issue StoreCredit (0002).
        if (mode == SalesReturnMode.New) _refundMode = RefundMode.Cash;
        Lines.CollectionChanged += Lines_CollectionChanged;

        FindInvoiceCommand = new RelayCommand(FindInvoice, () => IsEditable);
        PickInvoiceCommand = new RelayCommand(PickInvoice, () => IsEditable);
        AddAllItemsCommand = new RelayCommand(AddAllItems, () => IsEditable && !AllowWithoutInvoice && _invoice is not null);
        AddByBarcodeCommand = new RelayCommand(AddByBarcode);
        AddByNameCommand = new RelayCommand(AddByName);
        AddByCodeCommand = new RelayCommand(AddByCode);
        PickItemCommand = new RelayCommand(PickItem, () => CanEnterItems || _invoice is null);
        PickInvoiceByItemCommand = new RelayCommand(PickInvoiceByItem, () => IsEditable);
        ChangeQuantityCommand = new RelayCommand(ChangeQuantity, () => IsEditable);
        ChangePriceCommand = new RelayCommand(ChangePrice, () => IsEditable);
        RemoveItemCommand = new RelayCommand(RemoveItem, () => IsEditable && !IsOneLine);
        ViewSalesInvoiceCommand = new RelayCommand(ViewSalesInvoice);
        ToggleTaxesCommand = new RelayCommand(() => ShowTaxes = !ShowTaxes);
        NotBuiltCommand = new RelayCommand(p => _dialogs.Info("Information", $"{p as string ?? "This action"} is not built yet."));
        PickCustomerCommand = new RelayCommand(PickCustomer, () => IsEditable);
        SalesTaxDetailCommand = new RelayCommand(ShowSalesTaxDetail, () => Lines.Count > 0);
        PrintCommand = new RelayCommand(PrintCurrent);
        EditDocumentCommand = new RelayCommand(EditDocument, () => IsEditable);
        EditSalesReturnTaxCommand = new RelayCommand(EditSalesReturnTax, () => IsEditable);
        ChangeSalesReturnTaxCommand = new RelayCommand(ChangeSalesReturnTax, () => IsEditable);
        PickWarehouseCommand = new RelayCommand(PickWarehouse, () => IsEditable);
        PickSalesExecutiveCommand = new RelayCommand(PickSalesExecutive, () => IsEditable);
        PickMessageCommand = new RelayCommand(PickMessage, () => IsEditable);
    }

    /// <summary>View Sales Return: the saved return, read-only (03_Sales_Return/0012).</summary>
    public SalesReturnViewModel(ProductCatalog catalog, DialogService dialogs, StoreData store, CashRegisterInfo register,
        SalesReturnRecord record) : this(catalog, dialogs, store, register, SalesReturnMode.View)
    {
        Record = record;
        _returnNumber = record.Number;
        _returnDate = record.Date;
        LocationName = record.BusinessLocation;
        _warehouse = record.Warehouse;
        _invoice = record.Invoice;
        _invoiceNumberText = record.InvoiceNumber;
        _referenceNumber = record.ReferenceNumber;
        _customer = record.Customer;
        _customerEmail = record.CustomerEmail;
        _customerMobile = record.CustomerMobile;
        _salesExecutive = record.SalesExecutive;
        _notes = record.Notes;
        _allowWithoutInvoice = record.Invoice is null;
        _refundMode = ParseRefundMode(record.RefundMode);
        _freightChargeText = record.FreightCharge.ToString("0.00", CultureInfo.CurrentCulture);
        _packingChargeText = record.PackingCharge.ToString("0.00", CultureInfo.CurrentCulture);
        _additionalTaxText = record.AdditionalTax.ToString("0.00", CultureInfo.CurrentCulture);
        _showTaxes = false; // the reference opens with the tax columns hidden
        foreach (var item in record.Items)
            Lines.Add(new ReturnLine(item.Line.Clone(), item.SourceIndex, item.Line.Quantity) { SoldPrice = item.Line.UnitPrice });
        SelectedLine = Lines.FirstOrDefault();
        Info($"Sales return {record.Number} of {record.Date:dd/MM/yyyy HH:mm}: {record.ReturnAmount:N2} ({record.RefundMode}).");
    }

    public SalesReturnMode Mode { get; }

    /// <summary>The saved return shown by View Sales Return, or null on the new and composite forms.</summary>
    public SalesReturnRecord? Record { get; }

    public string Title => Mode switch
    {
        SalesReturnMode.New => "New Sales Return",
        SalesReturnMode.View => "View Sales Return",
        _ => "Composite Sales Return",
    };

    public bool IsViewMode => Mode == SalesReturnMode.View;

    /// <summary>False in View Sales Return: every field and line action is read-only.</summary>
    public bool IsEditable => !IsViewMode;

    /// <summary>Customer Pending Amount row: on the new and composite forms only (not in 0012).</summary>
    public bool ShowCustomerPending => !IsViewMode;

    /// <summary>Returnable Amount row: New Sales Return only (0013).</summary>
    public bool ShowReturnableAmount => Mode == SalesReturnMode.New;

    /// <summary>Money given back to the customer after any pending amount is set off.</summary>
    public decimal ReturnableAmount => Math.Max(0, GrandTotal - CustomerPendingAmount);

    public ICommand PickCustomerCommand { get; }
    public ICommand SalesTaxDetailCommand { get; }
    public ICommand PrintCommand { get; }

    /// <summary>Raised when the return was accepted and the window should close.</summary>
    public event EventHandler? Accepted;

    /// <summary>Status text for the billing screen after a successful return.</summary>
    public string? SavedMessage { get; private set; }

    /// <summary>The return saved by <see cref="Accept"/>, so the Sales Return Manager can select it.</summary>
    public SalesReturnRecord? SavedRecord { get; private set; }

    public string LocationName { get; }

    public string Warehouse
    {
        get => _warehouse;
        private set => SetProperty(ref _warehouse, value);
    }

    public string ReturnNumber
    {
        get => _returnNumber;
        private set => SetProperty(ref _returnNumber, value);
    }

    public DateTime ReturnDate
    {
        get => _returnDate;
        private set => SetProperty(ref _returnDate, value);
    }

    public decimal OutstandingBalance => _store.CustomerPending(RefundCustomer);

    /// <summary>True when the grid has return lines (Sales Tax Detail enablement).</summary>
    public bool HasLines => Lines.Count > 0;

    /// <summary>True when Cancel / Esc must ask Confirm Exit (HDPOS: dirty = lines present).</summary>
    public bool IsDirty => Lines.Count > 0;

    public bool AllowWithoutInvoice
    {
        get => _allowWithoutInvoice;
        set
        {
            if (!SetProperty(ref _allowWithoutInvoice, value)) return;
            if (value && _invoice is not null)
            {
                // Live 13/12/2026: ticking Allow drops the invoice and its customer; email, mobile and executive stay.
                _invoice = null;
                InvoiceNumberText = "";
                ReferenceNumber = "";
                Customer = "";
                OnPropertyChanged(nameof(Invoice));
                OnPropertyChanged(nameof(CanEditSalesExecutive));
            }
            if (Lines.Count > 0)
            {
                // Lines from one source cannot mix with the other.
                Lines.Clear();
                Info("Items cleared: a return is either against one invoice or without invoice.");
            }
            OnPropertyChanged(nameof(CanEnterItems));
            CommandManager.InvalidateRequerySuggested();
        }
    }

    public string InvoiceNumberText { get => _invoiceNumberText; set => SetProperty(ref _invoiceNumberText, value); }
    public string ReferenceNumber { get => _referenceNumber; set => SetProperty(ref _referenceNumber, value); }
    public SavedInvoice? Invoice => _invoice;
    public bool CanEnterItems => IsEditable && !IsOneLine && (_invoice is not null || AllowWithoutInvoice);

    /// <summary>Opened from Return Selected Item: the invoice and its one line are fixed, as in the original.</summary>
    public bool IsOneLine { get; private set; }

    public string Customer
    {
        get => _customer;
        set { if (SetProperty(ref _customer, value)) RaisePending(); }
    }
    public string CustomerEmail { get => _customerEmail; set => SetProperty(ref _customerEmail, value); }
    public string CustomerMobile { get => _customerMobile; set => SetProperty(ref _customerMobile, value); }
    public bool SendEmail { get => _sendEmail; set => SetProperty(ref _sendEmail, value); }
    public bool SendSms { get => _sendSms; set => SetProperty(ref _sendSms, value); }

    public bool IsStoreCredit
    {
        get => _refundMode == RefundMode.StoreCredit;
        set { if (value) SetRefundMode(RefundMode.StoreCredit); }
    }

    public bool IsReturnCash
    {
        get => _refundMode == RefundMode.Cash;
        set { if (value) SetRefundMode(RefundMode.Cash); }
    }

    public bool IsGiftCard
    {
        get => _refundMode == RefundMode.GiftCard;
        set { if (value) SetRefundMode(RefundMode.GiftCard); }
    }

    public bool IsCheque
    {
        get => _refundMode == RefundMode.Cheque;
        set { if (value) SetRefundMode(RefundMode.Cheque); }
    }

    public bool IsBankTransfer
    {
        get => _refundMode == RefundMode.BankTransfer;
        set { if (value) SetRefundMode(RefundMode.BankTransfer); }
    }

    public bool IsSaveAdvance
    {
        get => _refundMode == RefundMode.SaveAdvance;
        set { if (value) SetRefundMode(RefundMode.SaveAdvance); }
    }

    public string BarcodeText { get => _barcodeText; set => SetProperty(ref _barcodeText, value); }
    public string ItemNameText { get => _itemNameText; set => SetProperty(ref _itemNameText, value); }
    public string SearchCodeText { get => _searchCodeText; set => SetProperty(ref _searchCodeText, value); }

    public ObservableCollection<ReturnLine> Lines { get; } = [];
    public ReturnLine? SelectedLine { get => _selectedLine; set => SetProperty(ref _selectedLine, value); }

    public bool ShowTaxes { get => _showTaxes; set => SetProperty(ref _showTaxes, value); }

    public string AdditionalTaxText
    {
        get => _additionalTaxText;
        set { if (SetProperty(ref _additionalTaxText, value)) RaiseTotals(); }
    }

    public string FreightChargeText
    {
        get => _freightChargeText;
        set { if (SetProperty(ref _freightChargeText, value)) RaiseTotals(); }
    }

    public string PackingChargeText
    {
        get => _packingChargeText;
        set { if (SetProperty(ref _packingChargeText, value)) RaiseTotals(); }
    }

    public decimal AdditionalTaxAmount => ParseMoney(_additionalTaxText);
    public decimal FreightCharge => ParseMoney(_freightChargeText);
    public decimal PackingCharge => ParseMoney(_packingChargeText);
    public string SalesExecutive { get => _salesExecutive; set => SetProperty(ref _salesExecutive, value); }
    /// <summary>With an invoice the executive comes from it and the box and "..." are greyed (live 13/12/2026).</summary>
    public bool CanEditSalesExecutive => IsEditable && !_executiveLocked;
    private bool _executiveLocked;
    public string Notes { get => _notes; set => SetProperty(ref _notes, value); }

    public decimal TotalAmount => Lines.Sum(l => l.Amount);
    /// <summary>Lines + freight + packing + additional tax, rounded like the original Grand Total.</summary>
    public decimal ChargesTotal => FreightCharge + PackingCharge + AdditionalTaxAmount;
    public decimal GrandTotal => Math.Round(TotalAmount + ChargesTotal, 0, MidpointRounding.AwayFromZero);
    public decimal RoundOffAmount => GrandTotal - (TotalAmount + ChargesTotal);
    public decimal SubsidyAmount => 0;
    /// <summary>What a cash return pays off before any cash is given (guide D124).</summary>
    public decimal CustomerPendingAmount => Record?.PendingAdjusted ?? (_refundMode == RefundMode.Cash ? OutstandingBalance : 0);
    private Customer? RefundCustomer => _invoice?.CustomerInfo ?? _store.FindCustomer(Customer);

    public string Message { get => _message; private set => SetProperty(ref _message, value); }
    public bool MessageIsError { get => _messageIsError; private set => SetProperty(ref _messageIsError, value); }

    public ICommand FindInvoiceCommand { get; }
    public ICommand PickInvoiceCommand { get; }
    public ICommand AddAllItemsCommand { get; }
    public ICommand AddByBarcodeCommand { get; }
    public ICommand AddByNameCommand { get; }
    public ICommand AddByCodeCommand { get; }
    public ICommand PickItemCommand { get; }
    public ICommand PickInvoiceByItemCommand { get; }
    public ICommand ChangeQuantityCommand { get; }
    public ICommand ChangePriceCommand { get; }
    public ICommand RemoveItemCommand { get; }
    public ICommand ViewSalesInvoiceCommand { get; }
    public ICommand ToggleTaxesCommand { get; }
    public ICommand NotBuiltCommand { get; }
    public ICommand EditDocumentCommand { get; }
    public ICommand EditSalesReturnTaxCommand { get; }
    public ICommand ChangeSalesReturnTaxCommand { get; }
    public ICommand PickWarehouseCommand { get; }
    public ICommand PickSalesExecutiveCommand { get; }
    public ICommand PickMessageCommand { get; }

    // ================= Invoice =================

    private void FindInvoice()
    {
        var text = InvoiceNumberText.Trim();
        if (text.Length == 0) return;
        var invoice = _store.FindInvoice(text);
        if (invoice is null)
        {
            Error($"No sales invoice numbered \"{text}\".");
            return;
        }
        SelectInvoice(invoice);
    }

    private void PickInvoice()
    {
        if (_dialogs.PickSalesInvoice(_store, _register) is { } invoice) SelectInvoice(invoice);
    }

    /// <summary>HDPOS By Item Name: Select Item By Name lists the invoices an item was sold on; the pick becomes the source invoice.</summary>
    private void PickInvoiceByItem()
    {
        if (_dialogs.PickInvoiceByItem(_store, _catalog) is not { } pick) return;
        SelectInvoice(pick.Invoice);
        // Live 13/12/2026: OK also puts one unit of the chosen item on the grid.
        if (_invoice == pick.Invoice) AddMatching(p => p.Code == pick.Item.Code, $"item \"{pick.Item.Name}\"");
    }

    /// <summary>Return Selected Item on Sales Invoice Details: the invoice is picked and what is left of one line is put on the grid.</summary>
    public void StartReturn(SavedInvoice invoice, int lineIndex)
    {
        SelectInvoice(invoice);
        if (_invoice != invoice) return; // refused: the reason is in the message line
        var left = invoice.ReturnableQuantity(lineIndex);
        if (left <= 0)
        {
            Error($"This item of {invoice.Number} has already been returned.");
            return;
        }
        Lines.Add(FromInvoice(lineIndex, left));
        SelectedLine = Lines[0];
        IsOneLine = true;
        OnPropertyChanged(nameof(CanEnterItems));
        CommandManager.InvalidateRequerySuggested();
        WarnExpired(Lines);
    }

    private void SelectInvoice(SavedInvoice invoice)
    {
        if (_invoice == invoice) return;
        if (invoice.IsCanceled)
        {
            Error($"Invoice {invoice.Number} is canceled, so nothing can be returned against it.");
            return;
        }
        if (_store.Settings.ReturnDays is > 0 and var days && invoice.SavedAt.Date < DateTime.Today.AddDays(-days))
        {
            Error($"Invoice {invoice.Number} of {invoice.SavedAt:dd/MM/yyyy} is older than {days} day(s), so nothing can be returned against it.");
            return;
        }
        Lines.Clear();
        _invoice = invoice;
        AllowWithoutInvoice = false;
        InvoiceNumberText = invoice.Number;
        Customer = invoice.Customer;
        CustomerEmail = invoice.CustomerEmail;
        CustomerMobile = invoice.CustomerMobile;
        // Live 13/12/2026: the Reference Number box stays blank after an invoice is picked (it is for an outside reference).
        ReferenceNumber = "";
        _executiveLocked = true;
        SalesExecutive = invoice.SalesExecutive;
        OnPropertyChanged(nameof(Invoice));
        OnPropertyChanged(nameof(CanEditSalesExecutive));
        OnPropertyChanged(nameof(CanEnterItems));
        CommandManager.InvalidateRequerySuggested();
        Info($"Invoice {invoice.Number} of {invoice.SavedAt:dd/MM/yyyy HH:mm}, {invoice.Total:N2}. Scan the items being returned or press Add All Items.");
    }

    private void AddAllItems()
    {
        if (_invoice is null) return;
        Lines.Clear();
        for (var i = 0; i < _invoice.Lines.Count; i++)
        {
            var left = _invoice.ReturnableQuantity(i);
            if (left > 0) Lines.Add(FromInvoice(i, left));
        }
        SelectedLine = Lines.FirstOrDefault();
        if (Lines.Count == 0) Error($"Every item on {_invoice.Number} has already been returned.");
        else Info($"Added {Lines.Count} item(s) from {_invoice.Number}.");
        WarnExpired(Lines);
    }

    /// <summary>
    /// Expiry Warning (behaviour_map/09 README, messages): one Warning box per added item whose batch expiry date is
    /// before today. The wording and punctuation are copied from the reference, including the doubled quotes.
    /// </summary>
    private void WarnExpired(IEnumerable<ReturnLine> lines)
    {
        foreach (var line in lines.ToList())
        {
            if (line.Line.ExpiryDate is not { } expiry || expiry.Date >= DateTime.Today) continue;
            var days = (DateTime.Today - expiry.Date).Days;
            _dialogs.Ask("Warning",
                $"Item \"{line.Line.Product.Name}\" with Barcode \"{line.Line.Product.Barcode}\" has an expiry date of " +
                $"\"{expiry.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)}\" this is \"{days}\"\"days\" earlier than today.",
                MessageKind.Warning, 0, "OK");
        }
    }

    private ReturnLine FromInvoice(int index, decimal quantity)
    {
        var sold = _invoice!.Lines[index];
        var price = _invoice.NetUnitPrice(index);
        var line = new InvoiceLine(sold.Product, quantity) { UnitPrice = price, Mrp = sold.Mrp, BatchNo = sold.BatchNo, ExpiryDate = sold.ExpiryDate };
        return new ReturnLine(line, index, _invoice.ReturnableQuantity(index)) { SoldPrice = price };
    }

    // ================= Items =================

    private void AddByBarcode()
    {
        var text = BarcodeText.Trim();
        if (text.Length == 0) return;
        BarcodeText = "";
        AddMatching(p => p.Barcode.Equals(text, StringComparison.OrdinalIgnoreCase) ||
                         p.Code.Equals(text, StringComparison.OrdinalIgnoreCase), $"barcode \"{text}\"");
    }

    private void AddByName()
    {
        var text = ItemNameText.Trim();
        if (text.Length == 0) return;
        ItemNameText = "";
        AddMatching(p => p.Name.Contains(text, StringComparison.OrdinalIgnoreCase), $"name \"{text}\"");
    }

    private void AddByCode()
    {
        var text = SearchCodeText.Trim();
        if (text.Length == 0) return;
        SearchCodeText = "";
        AddMatching(p => p.Code.Equals(text, StringComparison.OrdinalIgnoreCase), $"code \"{text}\"");
    }

    /// <summary>HDPOS Select Item (Item Name / Search Code "..."): pick from the invoice's items, or the catalog without invoice.</summary>
    private void PickItem()
    {
        var items = _invoice is null
            ? _catalog.All()
            : _invoice.Lines.Select(l => l.Product).DistinctBy(p => p.Code).ToList();
        if (_dialogs.PickItem(items) is { } product) AddMatching(p => p.Code == product.Code, $"item \"{product.Name}\"");
    }

    /// <summary>Adds one unit of the first matching item: from the invoice, or from the catalog without invoice.</summary>
    private void AddMatching(Func<Product, bool> match, string what)
    {
        if (!CanEnterItems)
        {
            Error("Select the sales invoice first, or tick Allow to Return Without Invoice.");
            return;
        }

        if (_invoice is null)
        {
            var product = _catalog.All().FirstOrDefault(match);
            if (product is null)
            {
                Error($"No item found with {what}.");
                return;
            }
            var existing = Lines.FirstOrDefault(l => l.Line.Product.Code == product.Code);
            if (existing is not null) existing.Line.Quantity += 1;
            else Lines.Add(new ReturnLine(new InvoiceLine(product), -1, decimal.MaxValue) { SoldPrice = product.Price });
            SelectedLine = existing ?? Lines[^1];
            Info($"Added {product.Name} at {product.Price:N2}.");
            return;
        }

        for (var i = 0; i < _invoice.Lines.Count; i++)
        {
            if (!match(_invoice.Lines[i].Product)) continue;
            var line = Lines.FirstOrDefault(l => l.SourceIndex == i);
            if (line is null)
            {
                if (_invoice.ReturnableQuantity(i) < 1) continue;
                Lines.Add(FromInvoice(i, 1));
                SelectedLine = Lines[^1];
                Info($"Added {_invoice.Lines[i].Product.Name}.");
                return;
            }
            if (line.Quantity + 1 <= line.MaxQuantity)
            {
                line.Line.Quantity += 1;
                SelectedLine = line;
                Info($"{line.ItemName}: returning {line.Quantity:0.###}.");
                return;
            }
        }
        Error($"No item with {what} is left to return on {_invoice.Number}.");
    }

    /// <summary>HDPOS F2/F3/F4 with empty grid: silent no-op (no Information box).</summary>
    private ReturnLine? RequireSelectionOrSilent() => SelectedLine;

    private void ChangeQuantity()
    {
        if (RequireSelectionOrSilent() is not { } line) return;
        // HDPOS: items with batches use Enter Batch Quantity, the rest Change Item Quantity (which refuses too much itself).
        var batched = line.Line.Product.Flags.HasFlag(ItemFlags.HasManualBatch) || line.Line.Product.Flags.HasFlag(ItemFlags.HasAutoBatch);
        if ((batched ? _dialogs.EnterQuantity(line.Line) : _dialogs.ChangeItemQuantity(line.Line, line.MaxQuantity)) is not { } qty) return;
        if (qty > line.MaxQuantity)
        {
            _dialogs.Info("Information", $"Cannot Return more than \"{line.MaxQuantity:0.###}\" quantity.");
            return;
        }
        line.Line.Quantity = qty;
        Info($"{line.ItemName}: returning {qty:0.###}.");
    }

    private void ChangePrice()
    {
        if (RequireSelectionOrSilent() is not { } line) return;
        // Without invoice the sold price is the catalog price, so the same cap applies (dialog shows the HDPOS Information box).
        if (_dialogs.ChangePrice(line.Line, line.SoldPrice) is not { } change) return;
        line.Line.UnitPrice = change.Price;
        Info($"{line.ItemName}: refund price set to {change.Price:N2}.");
    }

    private void RemoveItem()
    {
        if (RequireSelectionOrSilent() is not { } line) return;
        // HDPOS Confirm Delete: Are you sure, you want to remove "<name>" from list?
        if (_dialogs.Ask("Confirm Delete",
                $"Are you sure, you want to remove \"{line.ItemName}\" from list?",
                MessageKind.Question, 0, "Yes", "No") != 0)
            return;
        var index = Lines.IndexOf(line);
        Lines.Remove(line);
        SelectedLine = Lines.Count == 0 ? null : Lines[Math.Min(index, Lines.Count - 1)];
        Info($"Removed {line.ItemName}.");
    }

    private void ViewSalesInvoice()
    {
        // HDPOS: button may stay enabled; empty / no invoice context = silent no-op.
        if (_invoice is null) return;
        _dialogs.ShowInvoiceDetails(_invoice, _store, _register);
    }

    private void EditDocument()
    {
        var (prefix, number) = SplitDocumentNumber(ReturnNumber);
        if (!_dialogs.EditDocumentNumberAndDate(_store, prefix, number, ReturnDate, out var result)) return;
        ReturnNumber = result.FullNumber;
        ReturnDate = result.Date;
        Info($"Document set to {ReturnNumber} dated {ReturnDate:dd/MM/yyyy}.");
    }

    /// <summary>HDPOS tile Edit Sales Return Tax → tax detail for selected line, else Information.</summary>
    private void EditSalesReturnTax()
    {
        if (SelectedLine is not { } line)
        {
            _dialogs.Info("Information", "Please select the Item to show the tax details.");
            return;
        }
        _dialogs.ShowTaxDefinition(line.Line);
    }

    /// <summary>HDPOS tile Change Sales Return Tax → Tax Manager (works with or without a line).</summary>
    private void ChangeSalesReturnTax()
    {
        if (SelectedLine is null)
        {
            _dialogs.ShowTaxManager(_store, isPicker: false);
            return;
        }
        var tax = _dialogs.ShowTaxManager(_store, isPicker: true, SelectedLine.Line.TaxNameOverride ?? SelectedLine.Line.Product.SalesTaxName);
        if (tax is null) return;
        // Apply chosen tax by keeping base price and rebuilding the tax-inclusive unit price.
        var line = SelectedLine.Line;
        var newPrice = line.PriceWithRate(tax.Percent);
        if (newPrice > SelectedLine.SoldPrice)
        {
            _dialogs.Info("Information",
                $"{SelectedLine.ItemName}: refund with tax {tax.Name} would exceed the sold price {SelectedLine.SoldPrice:N2}.");
            return;
        }
        line.SetTax(tax.Percent, tax.Name);
        Info($"{SelectedLine.ItemName}: sales return tax set to {tax.Name} ({tax.Percent:0.##}%).");
        RaiseTotals();
    }

    private void PickWarehouse()
    {
        var names = _store.StockWarehouses
            .Where(w => w.Location == _register.Location)
            .Select(w => w.Name)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(n => n)
            .ToList();
        if (names.Count == 0) names.Add(_register.Location.ShopName);
        if (_dialogs.PickName("Select Warehouse", "Warehouse", names, Warehouse) is not { } name) return;
        Warehouse = name;
        Info($"Warehouse {name} selected.");
    }

    /// <summary>Sales Executive "...": the same Employee Manager picker as the billing screen.</summary>
    private void PickSalesExecutive()
    {
        if (_dialogs.PickEmployee(_store) is not { } employee) return;
        SalesExecutive = employee.Name;
        Info($"Sales executive {employee.Name} selected.");
    }

    private void PickMessage()
    {
        if (_dialogs.PickName("Pick Message", "Message", DocumentNotes, null) is not { } note) return;
        Notes = string.IsNullOrWhiteSpace(Notes) ? note : Notes.TrimEnd() + Environment.NewLine + note;
    }

    /// <summary>Cancel / Esc: empty closes immediately; with lines → Confirm Exit (HDPOS deep 09).</summary>
    public bool RequestClose()
    {
        if (IsViewMode || !IsDirty) return true;
        var body = Mode == SalesReturnMode.New
            ? "Are you sure, you want to cancel sales return?"
            : "Are you sure, you want to cancel composite sales return?";
        return _dialogs.Ask("Confirm Exit", body, MessageKind.Question, 0, "Yes", "No") == 0;
    }

    private void PickCustomer()
    {
        if (_dialogs.PickCustomer(_store) is not { } customer) return;
        Customer = customer.Name;
        CustomerEmail = customer.Email;
        CustomerMobile = customer.Mobile;
        Info($"Customer {customer.Name} selected.");
    }

    /// <summary>Sales Tax Detail: how the tax of the selected line is made up.</summary>
    private void ShowSalesTaxDetail()
    {
        if (SelectedLine is not { } line)
        {
            _dialogs.Info("Information", "Please select the Item to show the tax details.");
            return;
        }
        _dialogs.ShowTaxDefinition(line.Line);
    }

    // ================= Accept =================

    /// <summary>Saves the return. Returns false (and shows why) when it cannot be saved.</summary>
    public bool Accept(bool print)
    {
        if (IsViewMode)
        {
            if (print) PrintCurrent();
            return false;
        }
        if (Lines.Count == 0)
        {
            // HDPOS exact Information body (behaviour_map 09 deep).
            _dialogs.Info("Information", "Please Select at least one item");
            return false;
        }
        if (_refundMode == RefundMode.Cash && ReturnableAmount > _register.Cash)
        {
            _dialogs.Info("Information", $"Return Cash: the cash register holds only {_register.Cash:N2}.");
            return false;
        }
        if ((_refundMode is RefundMode.StoreCredit or RefundMode.SaveAdvance) &&
            string.IsNullOrWhiteSpace(Customer) && _invoice?.CustomerInfo is null)
        {
            _dialogs.Info("Information", "Select a customer to issue store credit or save advance amount.");
            return false;
        }

        // Captions of 05_Test_Sale_Workflow / guide D124.
        if (_refundMode == RefundMode.Cash)
        {
            if (_dialogs.Ask("Confirm", "Are you sure, you want to return invoice amount by cash?", MessageKind.Question, 0, "Yes", "No") != 0)
                return false;
            if (ReturnableAmount == 0) _dialogs.Info("Information", "Customer Refundable Amount is Zero.");
        }

        (string Account, string ChequeNumber, DateTime? ChequeDate) bank = ("", "", null);
        if (_refundMode is RefundMode.Cheque or RefundMode.BankTransfer)
        {
            if (RefundCustomer is null)
            {
                _dialogs.Info("Information", "Select a customer to refund by cheque or bank transfer.");
                return false;
            }
            if (_dialogs.RefundBank(_store, _refundMode == RefundMode.Cheque) is not { } picked) return false;
            bank = picked;
        }

        var refundCaption = RefundModeCaption(_refundMode);
        var draft = new SalesReturnRecord
        {
            Number = ReturnNumber,
            Date = ReturnDate.Date == DateTime.Today ? DateTime.Now : ReturnDate,
            Invoice = _invoice,
            Items = Lines.Select(l => new ReturnedItem(l.Line.Clone(), l.SourceIndex)).ToList(),
            RefundMode = refundCaption,
            CashRegister = _register.Name,
            BusinessLocation = LocationName,
            Warehouse = Warehouse,
            Customer = Customer.Trim(),
            CustomerInfo = RefundCustomer,
            BankAccountNumber = bank.Account,
            ChequeNumber = bank.ChequeNumber,
            ChequeDate = bank.ChequeDate,
            CustomerEmail = CustomerEmail.Trim(),
            CustomerMobile = CustomerMobile.Trim(),
            ReferenceNumber = ReferenceNumber.Trim(),
            SalesExecutive = SalesExecutive.Trim(),
            Notes = Notes.Trim(),
            FreightCharge = FreightCharge,
            PackingCharge = PackingCharge,
            AdditionalTax = AdditionalTaxAmount,
        };
        SalesReturnRecord record;
        try { record = _store.SaveReturn(draft, _register); }
        catch (InvalidOperationException ex)
        {
            _dialogs.Ask("Error", ex.Message, MessageKind.Error, 0, "OK");
            return false;
        }
        SavedRecord = record;
        var printed = print && PrintReturn(record);
        if (DocumentFiles.SaveReturn(_store, record, _register.Location, SlipOf(record)) is { } fileError)
            _dialogs.Ask("Error", $"Sales return {record.Number} was saved, but its file was not written.\n{fileError}", MessageKind.Error, 0, "OK");
        SavedMessage = $"Sales return {record.Number} saved: {GrandTotal:N2} ({refundCaption})." +
                       (record.GiftCardNumber.Length > 0 ? $" Gift card {record.GiftCardNumber} issued." : "") +
                       (printed ? " Printed." : "");
        Accepted?.Invoke(this, EventArgs.Empty);
        return true;
    }

    // ================= Printing =================

    /// <summary>Print / Accept &amp; Print: the saved return (view mode) as a slip on the default printer.</summary>
    private void PrintCurrent()
    {
        var record = Record ?? SavedRecord;
        if (record is null)
        {
            _dialogs.Info("Information", "Save the sales return before printing it.");
            return;
        }
        PrintReturn(record);
    }

    /// <summary>The sales return slip: number, invoice, customer, items, charges, refund (Views/DocumentPrint).</summary>
    private bool PrintReturn(SalesReturnRecord record)
    {
        var slip = SlipOf(record);
        return _dialogs.PrintSlip("SALES RETURN", record.Number, record.Date, slip.Fields, slip.Table, slip.Totals, slip.Footer);
    }

    private static ReturnSlip SlipOf(SalesReturnRecord record)
    {
        var rows = record.Items.Select(i => (IReadOnlyList<string>)[i.Line.Product.Name, Views.DocumentPrint.Qty(i.Line.Quantity),
            Views.DocumentPrint.Money(i.Line.LineTotal)]).ToList();
        var totals = new List<(string, string)> { ("Total Amount", Views.DocumentPrint.Money(record.TotalAmount)) };
        if (record.ChargesTotal != 0) totals.Add(("Charges", Views.DocumentPrint.Money(record.ChargesTotal)));
        if (record.RoundOff != 0) totals.Add(("Round Off", Views.DocumentPrint.Money(record.RoundOff)));
        totals.Add(("Return Amount", Views.DocumentPrint.Money(record.ReturnAmount)));
        totals.Add(("Refund", record.RefundMode));
        if (record.GiftCardNumber.Length > 0) totals.Add(("Gift Card", record.GiftCardNumber));
        if (record.BankAccountNumber.Length > 0) totals.Add(("Bank Account", record.BankAccountNumber));
        if (record.ChequeNumber.Length > 0) totals.Add(("Cheque", $"{record.ChequeNumber} {record.ChequeDate:dd/MM/yyyy}"));
        if (record.PendingAdjusted > 0) totals.Add(("Paid off pending", Views.DocumentPrint.Money(record.PendingAdjusted)));
        return new ReturnSlip(
            [("Invoice", record.InvoiceNumber), ("Customer", record.Customer), ("Cash Register", record.CashRegister),
             ("Reference", record.ReferenceNumber)],
            new Views.DocumentPrint.SlipTable(["Item", ">Qty", ">Amount"], rows), totals,
            record.Notes.Length > 0 ? record.Notes : null);
    }

    // ================= Helpers =================

    private void SetRefundMode(RefundMode mode)
    {
        _refundMode = mode;
        OnPropertyChanged(nameof(IsStoreCredit));
        OnPropertyChanged(nameof(IsReturnCash));
        OnPropertyChanged(nameof(IsGiftCard));
        OnPropertyChanged(nameof(IsCheque));
        OnPropertyChanged(nameof(IsBankTransfer));
        OnPropertyChanged(nameof(IsSaveAdvance));
        RaisePending();
    }

    private void RaisePending()
    {
        OnPropertyChanged(nameof(OutstandingBalance));
        OnPropertyChanged(nameof(CustomerPendingAmount));
        OnPropertyChanged(nameof(ReturnableAmount));
    }

    private static string RefundModeCaption(RefundMode mode) => mode switch
    {
        RefundMode.Cash => "Return Cash",
        RefundMode.GiftCard => "Issue GiftCard",
        RefundMode.Cheque => "Issue Cheque",
        RefundMode.BankTransfer => "Bank Transfer",
        RefundMode.SaveAdvance => "Save Advance Amount",
        _ => "Issue StoreCredit",
    };

    private static RefundMode ParseRefundMode(string caption) => caption switch
    {
        "Return Cash" => RefundMode.Cash,
        "Issue GiftCard" => RefundMode.GiftCard,
        "Issue Cheque" => RefundMode.Cheque,
        "Bank Transfer" => RefundMode.BankTransfer,
        "Save Advance Amount" => RefundMode.SaveAdvance,
        _ => RefundMode.StoreCredit,
    };

    private static decimal ParseMoney(string text) =>
        decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out var v) && v > 0 ? v : 0;

    private void Lines_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.NewItems is not null)
            foreach (ReturnLine line in e.NewItems) line.PropertyChanged += Line_PropertyChanged;
        for (var i = 0; i < Lines.Count; i++) Lines[i].SerialNo = i + 1;
        RaiseTotals();
    }

    private void Line_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(ReturnLine.Amount)) RaiseTotals();
    }

    private void RaiseTotals()
    {
        OnPropertyChanged(nameof(TotalAmount));
        OnPropertyChanged(nameof(ChargesTotal));
        OnPropertyChanged(nameof(AdditionalTaxAmount));
        OnPropertyChanged(nameof(FreightCharge));
        OnPropertyChanged(nameof(PackingCharge));
        OnPropertyChanged(nameof(GrandTotal));
        OnPropertyChanged(nameof(RoundOffAmount));
        OnPropertyChanged(nameof(ReturnableAmount));
        OnPropertyChanged(nameof(HasLines));
        OnPropertyChanged(nameof(IsDirty));
        CommandManager.InvalidateRequerySuggested();
    }

    private void Info(string message)
    {
        Message = message;
        MessageIsError = false;
    }

    private void Error(string message)
    {
        Message = message;
        MessageIsError = true;
        SystemSounds.Beep.Play();
    }

    /// <summary>Split <c>Hyp-SR00005</c> into prefix <c>Hyp-SR</c> and trailing digits.</summary>
    internal static (string Prefix, string Number) SplitDocumentNumber(string full)
    {
        if (string.IsNullOrWhiteSpace(full)) return ("", "");
        var i = full.Length - 1;
        while (i >= 0 && char.IsDigit(full[i])) i--;
        if (i < 0) return ("", full);
        return (full[..(i + 1)], full[(i + 1)..]);
    }
}
