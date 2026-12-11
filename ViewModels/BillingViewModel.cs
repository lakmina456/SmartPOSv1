using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Media;
using System.Windows.Input;
using SmartPOSv1.Infrastructure;
using SmartPOSv1.Models;
using SmartPOSv1.Services;
using SmartPOSv1.Views;

namespace SmartPOSv1.ViewModels;

/// <summary>State and actions of the main billing (sales invoice) screen.</summary>
public sealed class BillingViewModel : ObservableObject
{
    private const string InvoiceInProgressMessage = "There is an Invoice in progress. Please cancel or hold current invoice.";

    private readonly ProductCatalog _catalog;
    private readonly DialogService _dialogs;
    private readonly List<HeldInvoice> _heldInvoices = [];

    private int _nextInvoiceNo = 1;
    private int _savedInvoiceCount;
    private decimal _cashSalesTotal;
    private InvoiceLine? _selectedLine;
    private SpotDiscount? _invoiceDiscount;
    private string _barcodeText = "";
    private string _itemNameQuery = "";
    private string _stockSearchQuery = "";
    private string _searchCodeText = "";
    private Product? _selectedSuggestion;
    private bool _isSuggestionOpen;
    private bool _suggestionsFromStockSearch;
    private string _customer = "";
    private string _salesExecutive = "";
    private bool _showTaxDetails;
    private string _statusMessage = "";
    private bool _statusIsError;

    public BillingViewModel(ProductCatalog catalog, DialogService dialogs)
    {
        _catalog = catalog;
        _dialogs = dialogs;
        Lines.CollectionChanged += Lines_CollectionChanged;

        AddByBarcodeCommand = new RelayCommand(AddByBarcode);
        AddByCodeCommand = new RelayCommand(AddByCode);
        AddSuggestionCommand = new RelayCommand(p => AddSuggestion(p as Product));
        BrowseItemsCommand = new RelayCommand(BrowseItems);

        ChangeQuantityCommand = new RelayCommand(ChangeQuantity);
        ChangePriceCommand = new RelayCommand(ChangePrice);
        RemoveItemCommand = new RelayCommand(RemoveItem);
        ShowStockCommand = new RelayCommand(ShowStock);
        ShowPurchasePriceCommand = new RelayCommand(ShowPurchasePrice);
        AddSpotDiscountCommand = new RelayCommand(AddSpotDiscount);
        CancelSpotDiscountCommand = new RelayCommand(CancelSpotDiscount);
        ShowOfferDetailsCommand = new RelayCommand(ShowOfferDetails);
        ShowQuantityTotalCommand = new RelayCommand(ShowQuantityTotal);
        ShowCashRegisterAmountCommand = new RelayCommand(ShowCashRegisterAmount);

        HoldInvoiceCommand = new RelayCommand(HoldInvoice);
        PickHeldInvoiceCommand = new RelayCommand(PickHeldInvoice);
        CancelInvoiceCommand = new RelayCommand(CancelInvoice);
        ExpressPayCommand = new RelayCommand(ExpressPay);
        ToggleTaxDetailsCommand = new RelayCommand(() => ShowTaxDetails = !ShowTaxDetails);

        BlockedWhileBillingCommand = new RelayCommand(p => OpenBlockedWhileBilling(p as string ?? "This screen"));
        NotBuiltCommand = new RelayCommand(p => ReportNotBuilt(p as string ?? "This screen"));
        ShowShortcutsCommand = new RelayCommand(ShowShortcuts);
    }

    /// <summary>Raised when keyboard focus should go back to the barcode box.</summary>
    public event EventHandler? EntryFocusRequested;

    // ---- Header ----
    public string StoreName => "SmartPOS Demo Store";
    public string StoreAddress => "No. 12, Market Street, City Centre, Colombo 03";
    public string StorePhone => "+94 11 234 5678";
    public string LoginName => "Admin";
    public string CashRegister => "01 - Manager's Drawer";
    public string InvoiceNumber => $"SP-I{_nextInvoiceNo:00000}";
    public DateTime InvoiceDate => DateTime.Today;

    // ---- Invoice ----
    public ObservableCollection<InvoiceLine> Lines { get; } = [];
    public bool HasLines => Lines.Count > 0;
    public bool HasSelection => SelectedLine is not null;
    public bool HasSpotDiscount => _invoiceDiscount is not null || Lines.Any(l => l.Discount > 0);

    public InvoiceLine? SelectedLine
    {
        get => _selectedLine;
        set
        {
            if (SetProperty(ref _selectedLine, value)) OnPropertyChanged(nameof(HasSelection));
        }
    }

    /// <summary>Sum of lines after item discounts, before the invoice discount.</summary>
    public decimal LinesTotal => Lines.Sum(l => l.LineTotal);
    public decimal InvoiceDiscountAmount => _invoiceDiscount?.AmountFor(LinesTotal) ?? 0;
    public decimal Total => LinesTotal - InvoiceDiscountAmount;
    public decimal DiscountTotal => Lines.Sum(l => l.Discount) + InvoiceDiscountAmount;
    public decimal QuantityTotal => Lines.Sum(l => l.Quantity);

    public string Customer { get => _customer; set => SetProperty(ref _customer, value); }
    public string SalesExecutive { get => _salesExecutive; set => SetProperty(ref _salesExecutive, value); }

    public bool ShowTaxDetails
    {
        get => _showTaxDetails;
        set
        {
            if (SetProperty(ref _showTaxDetails, value)) OnPropertyChanged(nameof(TaxDetailsCaption));
        }
    }

    public string TaxDetailsCaption => ShowTaxDetails ? "Hide Tax Details" : "Show Tax Details";

    // ---- Item entry ----
    public string BarcodeText { get => _barcodeText; set => SetProperty(ref _barcodeText, value); }
    public string SearchCodeText { get => _searchCodeText; set => SetProperty(ref _searchCodeText, value); }

    public string ItemNameQuery
    {
        get => _itemNameQuery;
        set
        {
            if (SetProperty(ref _itemNameQuery, value)) UpdateSuggestions(value, inStockOnly: false);
        }
    }

    /// <summary>"Search with Stock": same item search, limited to items that are in stock.</summary>
    public string StockSearchQuery
    {
        get => _stockSearchQuery;
        set
        {
            if (SetProperty(ref _stockSearchQuery, value)) UpdateSuggestions(value, inStockOnly: true);
        }
    }

    public ObservableCollection<Product> Suggestions { get; } = [];
    public Product? SelectedSuggestion { get => _selectedSuggestion; set => SetProperty(ref _selectedSuggestion, value); }
    public bool IsSuggestionOpen { get => _isSuggestionOpen; set => SetProperty(ref _isSuggestionOpen, value); }

    /// <summary>True when the open suggestion list belongs to the Search with Stock box.</summary>
    public bool SuggestionsFromStockSearch
    {
        get => _suggestionsFromStockSearch;
        private set => SetProperty(ref _suggestionsFromStockSearch, value);
    }

    // ---- Status line ----
    public string StatusMessage { get => _statusMessage; private set => SetProperty(ref _statusMessage, value); }
    public bool StatusIsError { get => _statusIsError; private set => SetProperty(ref _statusIsError, value); }
    public int HeldInvoiceCount => _heldInvoices.Count;

    // ---- Commands ----
    public ICommand AddByBarcodeCommand { get; }
    public ICommand AddByCodeCommand { get; }
    public ICommand AddSuggestionCommand { get; }
    public ICommand BrowseItemsCommand { get; }
    public ICommand ChangeQuantityCommand { get; }
    public ICommand ChangePriceCommand { get; }
    public ICommand RemoveItemCommand { get; }
    public ICommand ShowStockCommand { get; }
    public ICommand ShowPurchasePriceCommand { get; }
    public ICommand AddSpotDiscountCommand { get; }
    public ICommand CancelSpotDiscountCommand { get; }
    public ICommand ShowOfferDetailsCommand { get; }
    public ICommand ShowQuantityTotalCommand { get; }
    public ICommand ShowCashRegisterAmountCommand { get; }
    public ICommand HoldInvoiceCommand { get; }
    public ICommand PickHeldInvoiceCommand { get; }
    public ICommand CancelInvoiceCommand { get; }
    public ICommand ExpressPayCommand { get; }
    public ICommand ToggleTaxDetailsCommand { get; }
    public ICommand BlockedWhileBillingCommand { get; }
    public ICommand NotBuiltCommand { get; }
    public ICommand ShowShortcutsCommand { get; }

    // ================= Item entry =================

    private void AddByBarcode()
    {
        var text = BarcodeText.Trim();
        if (text.Length == 0) return;
        BarcodeText = "";
        var product = _catalog.FindByBarcode(text);
        if (product is null)
        {
            SetError($"No item found for barcode \"{text}\".");
            return;
        }
        AddProduct(product);
    }

    private void AddByCode()
    {
        var text = SearchCodeText.Trim();
        if (text.Length == 0) return;
        var product = _catalog.FindByCode(text);
        if (product is null)
        {
            SetError($"No item found with code \"{text}\".");
            return;
        }
        SearchCodeText = "";
        AddProduct(product);
    }

    private void AddSuggestion(Product? product)
    {
        product ??= SelectedSuggestion ?? Suggestions.FirstOrDefault();
        if (product is null) return;
        AddProduct(product);
        _itemNameQuery = "";
        _stockSearchQuery = "";
        OnPropertyChanged(nameof(ItemNameQuery));
        OnPropertyChanged(nameof(StockSearchQuery));
        CloseSuggestions();
    }

    /// <summary>The "..." button next to Item Name lists every item.</summary>
    private void BrowseItems() => ShowSuggestions(_catalog.All(), fromStockSearch: false);

    private void UpdateSuggestions(string query, bool inStockOnly) =>
        ShowSuggestions(_catalog.Search(query, inStockOnly), inStockOnly);

    private void ShowSuggestions(IReadOnlyList<Product> products, bool fromStockSearch)
    {
        Suggestions.Clear();
        foreach (var p in products) Suggestions.Add(p);
        SelectedSuggestion = Suggestions.FirstOrDefault();
        SuggestionsFromStockSearch = fromStockSearch;
        IsSuggestionOpen = Suggestions.Count > 0;
    }

    public void CloseSuggestions()
    {
        IsSuggestionOpen = false;
        Suggestions.Clear();
    }

    private void AddProduct(Product product)
    {
        // Same item at the catalog price with no spot discount: add to the existing line.
        var line = Lines.FirstOrDefault(l => l.Product.Code == product.Code && l.UnitPrice == product.Price && l.Discount == 0);
        if (line is null)
        {
            line = new InvoiceLine(product);
            Lines.Add(line);
        }
        else
        {
            line.Quantity += 1;
        }
        SelectedLine = line;

        if (product.Stock < line.Quantity)
            SetError($"{product.Name}: only {product.Stock:0.##} {product.Unit} in stock.");
        else
            SetStatus($"Added {product.Name} at {line.UnitPrice:N2}.");
        RequestEntryFocus();
    }

    /// <summary>Returns the selected line, or reports that one is needed.</summary>
    private InvoiceLine? RequireSelection(string action)
    {
        if (SelectedLine is { } line) return line;
        SetError(HasLines ? $"{action}: select an item first." : $"{action}: add an item first.");
        return null;
    }

    // ================= Line actions =================

    private void ChangeQuantity()
    {
        if (RequireSelection("Change Quantity") is not { } line) return;
        var qty = _dialogs.EnterQuantity(line);
        if (qty is { } value)
        {
            line.Quantity = value;
            if (line.Discount > line.GrossAmount) line.Discount = line.GrossAmount;
            SetStatus($"Quantity of {line.Product.Name} set to {value:0.###}.");
        }
        RequestEntryFocus();
    }

    private void ChangePrice()
    {
        if (RequireSelection("Change Price") is not { } line) return;
        var change = _dialogs.ChangePrice(line);
        if (change is not null)
        {
            line.UnitPrice = change.Price;
            line.Mrp = change.Mrp;
            if (line.Discount > line.GrossAmount) line.Discount = line.GrossAmount;
            if (change.Permanent)
            {
                _catalog.UpdatePrice(line.Product, change.Price, change.Mrp);
                SetStatus($"Price of {line.Product.Name} changed to {change.Price:N2} and saved to the item.");
            }
            else
            {
                SetStatus($"Price of {line.Product.Name} changed to {change.Price:N2} on this invoice only.");
            }
        }
        RequestEntryFocus();
    }

    private void RemoveItem()
    {
        if (RequireSelection("Remove Item") is not { } line) return;
        var index = Lines.IndexOf(line);
        Lines.Remove(line);
        SelectedLine = Lines.Count == 0 ? null : Lines[Math.Min(index, Lines.Count - 1)];
        SetStatus($"Removed {line.Product.Name}.");
        RequestEntryFocus();
    }

    private void ShowStock()
    {
        if (RequireSelection("Show Stock") is not { } line) return;
        _dialogs.ShowStock(line.Product, StoreName, LookupProduct);
        RequestEntryFocus();
    }

    private Product? LookupProduct(string barcode, string name) =>
        barcode.Length > 0 ? _catalog.FindByBarcode(barcode)
        : name.Length > 0 ? _catalog.Search(name).FirstOrDefault()
        : null;

    private void ShowPurchasePrice()
    {
        if (RequireSelection("Show Purchase Price") is not { } line) return;
        _dialogs.ShowItemPrice(line, Lines, Total);
        RequestEntryFocus();
    }

    private void AddSpotDiscount()
    {
        if (!HasLines)
        {
            SetError("Add Spot Discount: add an item first.");
            return;
        }
        var linesBeforeTax = Lines.Sum(l => l.BaseTotal);
        var result = _dialogs.SpotDiscount(LinesTotal, linesBeforeTax, SelectedLine, _invoiceDiscount);
        if (result is not null)
        {
            if (result.ForInvoice)
            {
                _invoiceDiscount = result.Discount;
                SetStatus($"Invoice discount of {InvoiceDiscountAmount:N2} applied.");
            }
            else if (SelectedLine is { } line)
            {
                line.Discount = result.Discount.Amount;
                SetStatus($"Discount of {line.Discount:N2} applied to {line.Product.Name}.");
            }
            RaiseTotalsChanged();
        }
        RequestEntryFocus();
    }

    private void CancelSpotDiscount()
    {
        if (!HasSpotDiscount)
        {
            SetError("There is no spot discount on this invoice.");
            return;
        }
        if (_dialogs.Confirm("Cancel Spot Discount", "Remove all spot discounts from this invoice?"))
        {
            _invoiceDiscount = null;
            foreach (var line in Lines) line.Discount = 0;
            RaiseTotalsChanged();
            SetStatus("Spot discounts removed.");
        }
        RequestEntryFocus();
    }

    private void ShowOfferDetails()
    {
        var message = SelectedLine is { } line
            ? $"No offers apply to {line.Product.Name}."
            : "No offers apply to this invoice.";
        _dialogs.Info("Offer Details", message);
        RequestEntryFocus();
    }

    private void ShowQuantityTotal()
    {
        if (!HasLines)
        {
            SetError("Quantity Total: the invoice is empty.");
            return;
        }
        var byUnit = Lines.GroupBy(l => l.Product.Unit)
            .Select(g => $"{g.Key} : {g.Sum(l => l.Quantity):0.###}  ({g.Count()} line{(g.Count() == 1 ? "" : "s")})");
        _dialogs.Info("Quantity Total", string.Join("\n", byUnit));
        RequestEntryFocus();
    }

    private void ShowCashRegisterAmount()
    {
        _dialogs.Info("Cash Register Amount Details",
            $"Cash Register : {CashRegister}\n" +
            $"Invoices saved this session : {_savedInvoiceCount}\n" +
            $"Cash sales : {_cashSalesTotal:N2}\n" +
            $"Expected cash in drawer : {_cashSalesTotal:N2}");
        RequestEntryFocus();
    }

    // ================= Invoice actions =================

    private void HoldInvoice()
    {
        if (!HasLines)
        {
            SetError("Hold Invoice: the invoice is empty.");
            return;
        }
        _heldInvoices.Add(new HeldInvoice(Lines, Customer, SalesExecutive, CashRegister, _invoiceDiscount));
        ClearInvoice();
        OnPropertyChanged(nameof(HeldInvoiceCount));
        SetStatus("Invoice held. Press F7 to pick it up again.");
        RequestEntryFocus();
    }

    private void PickHeldInvoice()
    {
        if (_heldInvoices.Count == 0)
        {
            SetError("There are no held invoices.");
            return;
        }
        if (!EnsureNoInvoiceInProgress("Pick Held Invoice")) return;

        var held = _dialogs.PickHeldInvoice(_heldInvoices);
        if (held is not null)
        {
            _heldInvoices.Remove(held);
            foreach (var line in held.Lines) Lines.Add(line.Clone());
            _invoiceDiscount = held.InvoiceDiscount;
            Customer = held.Customer;
            SalesExecutive = held.SalesExecutive;
            SelectedLine = Lines.LastOrDefault();
            RaiseTotalsChanged();
            OnPropertyChanged(nameof(HeldInvoiceCount));
            SetStatus($"Held invoice from {held.HeldAt:HH:mm} restored.");
        }
        RequestEntryFocus();
    }

    private void CancelInvoice()
    {
        if (!HasLines)
        {
            SetError("Cancel Invoice: the invoice is empty.");
            return;
        }
        if (_dialogs.Confirm("Cancel Invoice", "Do you want to cancel the current invoice?"))
        {
            ClearInvoice();
            SetStatus("Invoice cancelled.");
        }
        RequestEntryFocus();
    }

    /// <summary>Express Pay (F5): saves the invoice as an exact cash payment in one step.</summary>
    private void ExpressPay()
    {
        if (!HasLines)
        {
            SetError("Express Pay: add an item first.");
            return;
        }
        var invoiceNo = InvoiceNumber;
        var total = Total;
        // TODO: persist the invoice and print the receipt once the data layer and printing exist.
        _savedInvoiceCount++;
        _cashSalesTotal += total;
        _nextInvoiceNo++;
        OnPropertyChanged(nameof(InvoiceNumber));
        ClearInvoice();
        SetStatus($"Invoice {invoiceNo} saved: {total:N2} cash.");
        RequestEntryFocus();
    }

    private void ClearInvoice()
    {
        Lines.Clear();
        _invoiceDiscount = null;
        SelectedLine = null;
        Customer = "";
        SalesExecutive = "";
        RaiseTotalsChanged();
    }

    /// <summary>
    /// Screens that switch register, location or user cannot open over an unfinished bill.
    /// Offers to hold or cancel it first. Returns true when the invoice is now empty.
    /// </summary>
    private bool EnsureNoInvoiceInProgress(string screen)
    {
        if (!HasLines) return true;
        var choice = _dialogs.Ask($"{screen} Warning Message", InvoiceInProgressMessage, MessageKind.Warning, 2,
            "Hold Invoice", "Cancel Invoice", "Do Nothing");
        switch (choice)
        {
            case 0:
                HoldInvoice();
                return true;
            case 1:
                ClearInvoice();
                SetStatus("Invoice cancelled.");
                return true;
            default:
                RequestEntryFocus();
                return false;
        }
    }

    private void OpenBlockedWhileBilling(string screen)
    {
        if (EnsureNoInvoiceInProgress(screen)) ReportNotBuilt(screen);
    }

    private void ReportNotBuilt(string screen)
    {
        SetStatus($"{screen} is not built yet.");
        RequestEntryFocus();
    }

    private void ShowShortcuts()
    {
        _dialogs.Info("Keyboard Shortcuts",
            "Alt+B  Barcode        Alt+I  Item Name        Alt+T  Search Code\n\n" +
            "F2   Change Quantity          F3   Change Price\n" +
            "F4   Remove Item               F5   Express Pay\n" +
            "F6   Hold Invoice                F7   Pick Held Invoice\n" +
            "F8   Pay Now                       F10  Cancel Invoice\n" +
            "F11  Estimate                      F12  Show Offer Details\n\n" +
            "Up / Down  move between invoice lines.\nIn every window F8 is OK and Esc is Cancel.");
        RequestEntryFocus();
    }

    // ================= Change tracking =================

    private void Lines_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.OldItems is not null)
            foreach (InvoiceLine line in e.OldItems) line.PropertyChanged -= Line_PropertyChanged;
        if (e.NewItems is not null)
            foreach (InvoiceLine line in e.NewItems) line.PropertyChanged += Line_PropertyChanged;
        if (e.Action == NotifyCollectionChangedAction.Reset)
            foreach (var line in Lines) line.PropertyChanged += Line_PropertyChanged;

        for (var i = 0; i < Lines.Count; i++) Lines[i].SerialNo = i + 1;
        OnPropertyChanged(nameof(HasLines));
        RaiseTotalsChanged();
    }

    private void Line_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(InvoiceLine.LineTotal) or nameof(InvoiceLine.Quantity) or nameof(InvoiceLine.Discount))
            RaiseTotalsChanged();
    }

    private void RaiseTotalsChanged()
    {
        OnPropertyChanged(nameof(LinesTotal));
        OnPropertyChanged(nameof(InvoiceDiscountAmount));
        OnPropertyChanged(nameof(Total));
        OnPropertyChanged(nameof(DiscountTotal));
        OnPropertyChanged(nameof(QuantityTotal));
        OnPropertyChanged(nameof(HasSpotDiscount));
    }

    private void SetStatus(string message)
    {
        StatusMessage = message;
        StatusIsError = false;
    }

    private void SetError(string message)
    {
        StatusMessage = message;
        StatusIsError = true;
        SystemSounds.Beep.Play();
        RequestEntryFocus();
    }

    private void RequestEntryFocus() => EntryFocusRequested?.Invoke(this, EventArgs.Empty);
}
