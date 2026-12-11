using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Media;
using System.Windows.Input;
using SmartPOSv1.Infrastructure;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.ViewModels;

public enum RefundMode { StoreCredit, Cash }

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

    public SalesReturnViewModel(ProductCatalog catalog, DialogService dialogs, StoreData store, CashRegisterInfo register)
    {
        _catalog = catalog;
        _dialogs = dialogs;
        _store = store;
        _register = register;
        ReturnNumber = store.PeekReturnNumber(register.Location);
        Lines.CollectionChanged += Lines_CollectionChanged;

        FindInvoiceCommand = new RelayCommand(FindInvoice);
        PickInvoiceCommand = new RelayCommand(PickInvoice);
        AddAllItemsCommand = new RelayCommand(AddAllItems, () => _invoice is not null);
        AddByBarcodeCommand = new RelayCommand(AddByBarcode);
        AddByNameCommand = new RelayCommand(AddByName);
        AddByCodeCommand = new RelayCommand(AddByCode);
        ChangeQuantityCommand = new RelayCommand(ChangeQuantity);
        ChangePriceCommand = new RelayCommand(ChangePrice);
        RemoveItemCommand = new RelayCommand(RemoveItem);
        ViewSalesInvoiceCommand = new RelayCommand(ViewSalesInvoice);
        ToggleTaxesCommand = new RelayCommand(() => ShowTaxes = !ShowTaxes);
        NotBuiltCommand = new RelayCommand(p => Error($"{p as string ?? "This action"} is not built yet."));
    }

    /// <summary>Raised when the return was accepted and the window should close.</summary>
    public event EventHandler? Accepted;

    /// <summary>Status text for the billing screen after a successful return.</summary>
    public string? SavedMessage { get; private set; }

    public string LocationName => _register.Location.ShopName;
    public string Warehouse => _register.Location.ShopName;
    public string ReturnNumber { get; }
    public DateTime ReturnDate => DateTime.Today;
    public decimal OutstandingBalance => 0;

    public bool AllowWithoutInvoice
    {
        get => _allowWithoutInvoice;
        set
        {
            if (!SetProperty(ref _allowWithoutInvoice, value)) return;
            if (Lines.Count > 0)
            {
                // Lines from one source cannot mix with the other.
                Lines.Clear();
                Info("Items cleared: a return is either against one invoice or without invoice.");
            }
            OnPropertyChanged(nameof(CanEnterItems));
        }
    }

    public string InvoiceNumberText { get => _invoiceNumberText; set => SetProperty(ref _invoiceNumberText, value); }
    public string ReferenceNumber { get => _referenceNumber; set => SetProperty(ref _referenceNumber, value); }
    public SavedInvoice? Invoice => _invoice;
    public bool CanEnterItems => _invoice is not null || AllowWithoutInvoice;

    public string Customer { get => _customer; set => SetProperty(ref _customer, value); }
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

    public string BarcodeText { get => _barcodeText; set => SetProperty(ref _barcodeText, value); }
    public string ItemNameText { get => _itemNameText; set => SetProperty(ref _itemNameText, value); }
    public string SearchCodeText { get => _searchCodeText; set => SetProperty(ref _searchCodeText, value); }

    public ObservableCollection<ReturnLine> Lines { get; } = [];
    public ReturnLine? SelectedLine { get => _selectedLine; set => SetProperty(ref _selectedLine, value); }

    public bool ShowTaxes { get => _showTaxes; set => SetProperty(ref _showTaxes, value); }

    public decimal AdditionalTaxAmount => 0;
    public decimal FreightCharge => 0;
    public decimal PackingCharge => 0;
    public string SalesExecutive { get => _salesExecutive; set => SetProperty(ref _salesExecutive, value); }
    public string Notes { get => _notes; set => SetProperty(ref _notes, value); }

    public decimal TotalAmount => Lines.Sum(l => l.Amount);
    public decimal GrandTotal => Math.Round(TotalAmount, 0, MidpointRounding.AwayFromZero);
    public decimal RoundOffAmount => GrandTotal - TotalAmount;
    public decimal SubsidyAmount => 0;
    public decimal CustomerPendingAmount => 0;

    public string Message { get => _message; private set => SetProperty(ref _message, value); }
    public bool MessageIsError { get => _messageIsError; private set => SetProperty(ref _messageIsError, value); }

    public ICommand FindInvoiceCommand { get; }
    public ICommand PickInvoiceCommand { get; }
    public ICommand AddAllItemsCommand { get; }
    public ICommand AddByBarcodeCommand { get; }
    public ICommand AddByNameCommand { get; }
    public ICommand AddByCodeCommand { get; }
    public ICommand ChangeQuantityCommand { get; }
    public ICommand ChangePriceCommand { get; }
    public ICommand RemoveItemCommand { get; }
    public ICommand ViewSalesInvoiceCommand { get; }
    public ICommand ToggleTaxesCommand { get; }
    public ICommand NotBuiltCommand { get; }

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
        if (_dialogs.PickSalesInvoice(_store.Invoices) is { } invoice) SelectInvoice(invoice);
    }

    private void SelectInvoice(SavedInvoice invoice)
    {
        if (_invoice == invoice) return;
        Lines.Clear();
        _invoice = invoice;
        AllowWithoutInvoice = false;
        InvoiceNumberText = invoice.Number;
        Customer = invoice.Customer;
        OnPropertyChanged(nameof(Invoice));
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
    }

    private ReturnLine FromInvoice(int index, decimal quantity)
    {
        var sold = _invoice!.Lines[index];
        var price = _invoice.NetUnitPrice(index);
        var line = new InvoiceLine(sold.Product, quantity) { UnitPrice = price, Mrp = sold.Mrp };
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

    private ReturnLine? RequireSelection(string action)
    {
        if (SelectedLine is { } line) return line;
        Error(Lines.Count == 0 ? $"{action}: add an item first." : $"{action}: select an item first.");
        return null;
    }

    private void ChangeQuantity()
    {
        if (RequireSelection("Change Quantity") is not { } line) return;
        if (_dialogs.EnterQuantity(line.Line) is not { } qty) return;
        if (qty > line.MaxQuantity)
        {
            Error($"{line.ItemName}: only {line.MaxQuantity:0.###} can be returned from {_invoice?.Number}.");
            return;
        }
        line.Line.Quantity = qty;
        Info($"{line.ItemName}: returning {qty:0.###}.");
    }

    private void ChangePrice()
    {
        if (RequireSelection("Change Price") is not { } line) return;
        if (_dialogs.ChangePrice(line.Line) is not { } change) return;
        if (change.Price > line.SoldPrice)
        {
            Error($"{line.ItemName}: the refund price cannot be more than the selling price {line.SoldPrice:N2}.");
            return;
        }
        line.Line.UnitPrice = change.Price;
        Info($"{line.ItemName}: refund price set to {change.Price:N2}.");
    }

    private void RemoveItem()
    {
        if (RequireSelection("Remove Item") is not { } line) return;
        var index = Lines.IndexOf(line);
        Lines.Remove(line);
        SelectedLine = Lines.Count == 0 ? null : Lines[Math.Min(index, Lines.Count - 1)];
        Info($"Removed {line.ItemName}.");
    }

    private void ViewSalesInvoice()
    {
        if (_invoice is null)
        {
            Error("No sales invoice is selected.");
            return;
        }
        _dialogs.ShowInvoiceDetails(_invoice);
    }

    // ================= Accept =================

    /// <summary>Saves the return. Returns false (and shows why) when it cannot be saved.</summary>
    public bool Accept(bool print)
    {
        if (Lines.Count == 0)
        {
            Error("Add the items being returned first.");
            return false;
        }
        if (_refundMode == RefundMode.Cash && GrandTotal > _register.Cash)
        {
            Error($"Return Cash: the cash register holds only {_register.Cash:N2}.");
            return false;
        }

        if (_invoice is not null)
            foreach (var line in Lines) _invoice.RecordReturn(line.SourceIndex, line.Quantity);
        if (_refundMode == RefundMode.Cash) _register.Cash -= GrandTotal;

        var number = _store.TakeReturnNumber(_register.Location);
        var refund = _refundMode == RefundMode.Cash ? "paid in cash" : "issued as store credit";
        SavedMessage = $"Sales return {number} saved: {GrandTotal:N2} {refund}." + (print ? " Printing is not built yet." : "");
        Accepted?.Invoke(this, EventArgs.Empty);
        return true;
    }

    // ================= Helpers =================

    private void SetRefundMode(RefundMode mode)
    {
        _refundMode = mode;
        OnPropertyChanged(nameof(IsStoreCredit));
        OnPropertyChanged(nameof(IsReturnCash));
    }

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
        OnPropertyChanged(nameof(GrandTotal));
        OnPropertyChanged(nameof(RoundOffAmount));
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
}
