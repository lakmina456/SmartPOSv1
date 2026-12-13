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
    private const string InvoiceInProgressMessage = "There is an Invoice in progress.Please cancel or hold current invoice.";

    private readonly ProductCatalog _catalog;
    private readonly DialogService _dialogs;
    private readonly StoreData _store;
    private readonly List<HeldInvoice> _heldInvoices = [];
    private readonly Dictionary<string, ToolStripButton> _toolButtons;
    private readonly SetUpLayout _setUpLayout = new();

    private CashRegisterInfo _register;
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
    private Customer? _customerInfo;
    private bool _settingCustomer;
    private string _salesExecutive = "";
    private bool _showTaxDetails;
    private bool _showOfferDetails;
    private string _statusMessage = "";
    private bool _statusIsError;
    private string _loginName = "Admin";

    public BillingViewModel(ProductCatalog catalog, DialogService dialogs, StoreData store)
    {
        _catalog = catalog;
        _dialogs = dialogs;
        _store = store;
        _register = store.Locations[0].Registers[0];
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
        ShowOfferDetailsCommand = new RelayCommand(ToggleOfferDetails);
        ShowQuantityTotalCommand = new RelayCommand(ShowQuantityTotal);
        ShowCashRegisterAmountCommand = new RelayCommand(ShowCashRegisterAmount);

        HoldInvoiceCommand = new RelayCommand(HoldInvoice);
        PickHeldInvoiceCommand = new RelayCommand(PickHeldInvoice);
        CancelInvoiceCommand = new RelayCommand(CancelInvoice);
        ExpressPayCommand = new RelayCommand(ExpressPay);
        ToggleTaxDetailsCommand = new RelayCommand(() => ShowTaxDetails = !ShowTaxDetails);

        CompositeSalesReturnCommand = new RelayCommand(OpenCompositeSalesReturn);
        SalesReturnManagerCommand = new RelayCommand(OpenSalesReturnManager);
        ReceivePaymentCommand = new RelayCommand(OpenReceivePayment);
        PickCustomerCommand = new RelayCommand(PickCustomer);
        PayNowCommand = new RelayCommand(PayNow);
        CashTransferCommand = new RelayCommand(OpenCashTransfer);
        ChangeCashRegisterCommand = new RelayCommand(() => ChangeRegister(locationMode: false));
        ChangeBusinessLocationCommand = new RelayCommand(() => ChangeRegister(locationMode: true));
        SalesInvoiceManagerCommand = new RelayCommand(OpenSalesInvoiceManager);
        PictorialBillingCommand = new RelayCommand(() => _dialogs.ShowPictorialBilling(this));
        ManageToolStripCommand = new RelayCommand(ManageToolStrip);
        SetUpCommand = new RelayCommand(OpenSetUp);

        EstimateCommand = new RelayCommand(p => Estimate(p as string ?? "Estimate"));
        SwitchUserCommand = new RelayCommand(SwitchUser);
        BlockedWhileBillingCommand = new RelayCommand(p => OpenBlockedWhileBilling(p as string ?? "This screen"));
        NotBuiltCommand = new RelayCommand(p => ReportNotBuilt(p as string ?? "This screen"));
        ShowShortcutsCommand = new RelayCommand(ShowShortcuts);

        _toolButtons = CreateToolButtons().ToDictionary(b => b.Id);
        ApplyToolStrip(DefaultToolStrip);
    }

    /// <summary>Raised when keyboard focus should go back to the barcode box.</summary>
    public event EventHandler? EntryFocusRequested;

    /// <summary>Raised after an invoice is saved, so Pictorial Billing can close unless told to stay open.</summary>
    public event EventHandler? InvoiceSaved;

    // ---- Header ----
    public BusinessLocation Location => _register.Location;
    public CashRegisterInfo Register => _register;
    public string StoreName => Location.ShopName;
    public string StoreAddress => string.Join(", ", new[] { Location.Address1, Location.Address2, Location.City }.Where(a => a.Length > 0));
    public string StorePhone => Location.Phone;
    public string LoginName { get => _loginName; private set => SetProperty(ref _loginName, value); }
    public string CashRegister => _register.Name;
    public string InvoiceNumber => $"{Location.DocumentPrefix}-I{_store.NextInvoiceNumber:00000}";
    public DateTime InvoiceDate => DateTime.Today;
    public IReadOnlyList<Product> Products => _catalog.ForSale();
    public IReadOnlyList<string> ProductCategories => _catalog.Categories();

    // ---- Tool strip ----
    /// <summary>Factory layout, as in the reference. "blank" is the gap between groups.</summary>
    public static readonly IReadOnlyList<string> DefaultToolStrip =
    [
        "refresh", "blank", "register_amount", "register_transfer", "change_register", "blank",
        "sales_invoice", "sales_return", "receive_payment", "blank", "change_price", "business_location", "blank",
        "purchase_price", "spot_discount", "cancel_spot", "blank", "pictorial", "blank", "switch_user",
    ];

    public ObservableCollection<ToolStripButton> ToolStrip { get; } = [];

    /// <summary>Every button the tool strip can hold (default buttons first, then the optional catalogue).</summary>
    public IReadOnlyList<ToolStripButton> AllToolButtons => _toolButtons.Values.ToList();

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
            if (SetProperty(ref _selectedLine, value))
            {
                OnPropertyChanged(nameof(HasSelection));
                OnPropertyChanged(nameof(OfferMessage));
            }
        }
    }

    /// <summary>Sum of lines after item discounts, before the invoice discount.</summary>
    public decimal LinesTotal => Lines.Sum(l => l.LineTotal);
    public decimal InvoiceDiscountAmount => _invoiceDiscount?.AmountFor(LinesTotal) ?? 0;
    public decimal Total => LinesTotal - InvoiceDiscountAmount;
    public decimal DiscountTotal => Lines.Sum(l => l.Discount) + InvoiceDiscountAmount;
    public decimal QuantityTotal => Lines.Sum(l => l.Quantity);

    /// <summary>
    /// Customer box text. Typing a registered customer's name, code or mobile number picks that customer
    /// (and their group's price list), as picking them in Customer Manager does.
    /// </summary>
    public string Customer
    {
        get => _customer;
        set
        {
            if (!SetProperty(ref _customer, value) || _settingCustomer) return;
            var match = _store.FindCustomer(value);
            if (match != _customerInfo) ApplyCustomer(match, keepText: true);
        }
    }

    /// <summary>The registered customer on the bill, or null for a walk-in sale.</summary>
    public Customer? CustomerInfo => _customerInfo;
    public string SalesExecutive { get => _salesExecutive; set => SetProperty(ref _salesExecutive, value); }

    public bool ShowTaxDetails
    {
        get => _showTaxDetails;
        set
        {
            if (SetProperty(ref _showTaxDetails, value)) OnPropertyChanged(nameof(TaxDetailsCaption));
        }
    }

    public string TaxDetailsCaption => ShowTaxDetails ? "Hide Tax\nDetails" : "Show Tax\nDetails";

    /// <summary>F12 toggles the offer panel under the invoice grid (as in the reference), not a dialog.</summary>
    public bool ShowOfferDetails
    {
        get => _showOfferDetails;
        set
        {
            if (SetProperty(ref _showOfferDetails, value)) OnPropertyChanged(nameof(OfferDetailsCaption));
        }
    }

    public string OfferDetailsCaption => ShowOfferDetails ? "Hide Offer\nDetails" : "Show Offer\nDetails";

    /// <summary>Line shown at the top of the offer panel for the selected invoice line.</summary>
    public string OfferMessage => SelectedLine is null
        ? "There are no offers applied to this invoice."
        : "There are no offers applied to the selected item.";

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
    public ICommand CompositeSalesReturnCommand { get; }
    public ICommand SalesReturnManagerCommand { get; }
    public ICommand ReceivePaymentCommand { get; }
    public ICommand PickCustomerCommand { get; }
    public ICommand PayNowCommand { get; }
    public ICommand CashTransferCommand { get; }
    public ICommand ChangeCashRegisterCommand { get; }
    public ICommand ChangeBusinessLocationCommand { get; }
    public ICommand SalesInvoiceManagerCommand { get; }
    public ICommand PictorialBillingCommand { get; }
    public ICommand ManageToolStripCommand { get; }
    public ICommand BlockedWhileBillingCommand { get; }

    /// <summary>Set-Up button (06_SetUp_Hub). Opens with a bill in progress too (live audit of the original, AGENT_LOG E-004).</summary>
    public ICommand SetUpCommand { get; }
    public ICommand NotBuiltCommand { get; }
    public ICommand EstimateCommand { get; }
    public ICommand SwitchUserCommand { get; }
    public ICommand ShowShortcutsCommand { get; }

    /// <summary>
    /// Runs the billing F-key for both the main screen and Pictorial Billing. Returns true when the key is a
    /// billing shortcut; it is then swallowed even if the action cannot run, so F10 never opens the window menu.
    /// </summary>
    public bool RunShortcut(Key key, ModifierKeys modifiers)
    {
        ICommand? command;
        object? parameter = null;
        if (modifiers == ModifierKeys.Alt && key == Key.F11)
        {
            command = EstimateCommand;
            parameter = "Save & Print Estimate";
        }
        else if (modifiers != ModifierKeys.None)
        {
            return false;
        }
        else
        {
            (command, parameter) = key switch
            {
                Key.F1 => (ShowShortcutsCommand, null),
                Key.F2 => (ChangeQuantityCommand, null),
                Key.F3 => (ChangePriceCommand, null),
                Key.F4 => (RemoveItemCommand, null),
                Key.F5 => (ExpressPayCommand, null),
                Key.F6 => (HoldInvoiceCommand, null),
                Key.F7 => (PickHeldInvoiceCommand, null),
                Key.F8 => (PayNowCommand, null),
                Key.F10 => (CancelInvoiceCommand, null),
                Key.F11 => (EstimateCommand, "Estimate (F11)"),
                Key.F12 => (ShowOfferDetailsCommand, null),
                _ => ((ICommand?)null, (object?)null),
            };
            if (command is null) return false;
        }
        CloseSuggestions();
        if (command.CanExecute(parameter)) command.Execute(parameter);
        return true;
    }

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
    private void BrowseItems() => ShowSuggestions(_catalog.ForSale(), fromStockSearch: false);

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

    /// <summary>Adds an item picked in Pictorial Billing.</summary>
    public void AddPicturedProduct(Product product) => AddProduct(product);

    public void CloseSuggestions()
    {
        IsSuggestionOpen = false;
        Suggestions.Clear();
    }

    private void AddProduct(Product product)
    {
        // Set-Up > Items: an inactive item, or one marked Not For Sale, cannot be billed (07_Items/0054 Item Attributes).
        if (!product.IsSellable)
        {
            SetError(product.IsActive ? $"{product.Name} is marked Not For Sale." : $"{product.Name} is inactive.");
            RequestEntryFocus();
            return;
        }
        // Batch-tracked items ask which batch first (Select Item With Batch, 05_Test_Sale_Workflow/0026).
        ProductBatch? batch = null;
        if (_catalog.IsBatchItem(product))
        {
            batch = _dialogs.PickBatch(product, _catalog.BatchesOf(product));
            if (batch is null)
            {
                SetStatus($"{product.Name} not added: no batch picked.");
                RequestEntryFocus();
                return;
            }
        }
        var catalogPrice = batch?.SalesPrice ?? product.Price;
        // Invoice Settings > Use Customer Group Price (19_Settings/0169): off, every customer pays the catalog price.
        var price = PriceFor(_customerInfo, catalogPrice);
        var batchNo = batch?.BatchNo ?? product.BatchNo;

        // Same item, same batch, same price and no spot discount: add to the existing line.
        var line = Lines.FirstOrDefault(l => l.Product.Code == product.Code && l.BatchNo == batchNo && l.UnitPrice == price && l.Discount == 0);
        if (line is null)
        {
            line = new InvoiceLine(product)
            {
                BatchNo = batchNo,
                ExpiryDate = batch?.ExpiryDate ?? product.ExpiryDate,
                CatalogPrice = catalogPrice,
                UnitPrice = price,
                Mrp = batch?.Mrp ?? product.Mrp,
            };
            Lines.Add(line);
        }
        else
        {
            line.Quantity += 1;
        }
        SelectedLine = line;

        // The three warnings of Invoice Settings > Warnings (19_Settings/0169).
        var settings = _store.Settings;
        var stock = batch?.Stock ?? product.Stock;
        if (settings.WarnNegativeStock && stock < Lines.Where(l => l.Product.Code == product.Code && l.BatchNo == batchNo).Sum(l => l.Quantity))
            SetError($"{product.Name}: only {stock:0.##} {product.Unit} in stock{(batch is null ? "" : $" in batch {batch.BatchNo}")}.");
        else if (settings.WarnPriceBelowPurchase && product.Cost > 0 && line.UnitPrice < product.Cost)
            SetError($"{product.Name}: sales price {line.UnitPrice:N2} is less than the purchase price {product.Cost:N2}.");
        else if (settings.WarnExpired && line.ExpiryDate is { } expiry && expiry.Date < DateTime.Today)
            SetError($"{product.Name}: expired on {expiry:dd/MM/yyyy}.");
        else
            SetStatus($"Added {product.Name} at {line.UnitPrice:N2}.");
        RequestEntryFocus();
    }

    // ================= Customer =================

    /// <summary>Customer link / "..." (05_Test_Sale_Workflow/0032): pick a customer in Customer Manager.</summary>
    private void PickCustomer()
    {
        if (_dialogs.PickCustomer(_store) is { } customer) ApplyCustomer(customer);
        RequestEntryFocus();
    }

    /// <summary>
    /// Puts a customer on the bill and re-prices the lines with their group's price list (0033: Wholesale is 8.5% below
    /// the catalog). Lines whose price was changed by hand keep that price.
    /// </summary>
    public void ApplyCustomer(Customer? customer, bool keepText = false)
    {
        var oldGroup = _store.GroupOf(_customerInfo);
        var newGroup = _store.GroupOf(customer);
        if (!_store.Settings.UseCustomerGroupPrice) oldGroup = newGroup;   // group prices are off: nothing to re-price
        _customerInfo = customer;
        if (!keepText)
        {
            _settingCustomer = true;
            Customer = customer?.Name ?? "";
            _settingCustomer = false;
        }
        if (oldGroup != newGroup)
            foreach (var line in Lines.Where(l => l.UnitPrice == oldGroup.PriceFor(l.CatalogPrice)))
            {
                line.UnitPrice = newGroup.PriceFor(line.CatalogPrice);
                if (line.Discount > line.GrossAmount) line.Discount = line.GrossAmount;
            }
        OnPropertyChanged(nameof(CustomerInfo));
        RaiseTotalsChanged();
        if (customer is not null)
            SetStatus(oldGroup != newGroup && HasLines
                ? $"Customer {customer.Name} selected: {newGroup.Name} prices applied."
                : $"Customer {customer.Name} selected ({newGroup.Name}).");
    }

    /// <summary>The price a customer pays for a catalog price: the group's price when Use Customer Group Price is on.</summary>
    private decimal PriceFor(Customer? customer, decimal catalogPrice) =>
        _store.Settings.UseCustomerGroupPrice ? _store.GroupOf(customer).PriceFor(catalogPrice) : catalogPrice;

    /// <summary>Invoice Settings > Is Customer Mandatory (0169): a bill cannot be saved without a customer.</summary>
    private bool CustomerMissing()
    {
        if (!_store.Settings.IsCustomerMandatory || _customerInfo is not null || Customer.Trim().Length > 0) return false;
        Notify("Please select a customer. Customer is mandatory for an invoice.", "Error");
        RequestEntryFocus();
        return true;
    }

    /// <summary>Returns the selected line, or reports that one is needed.</summary>
    private InvoiceLine? RequireSelection(string action, string noItemMessage)
    {
        if (SelectedLine is { } line) return line;
        if (HasLines) SetError($"{action}: select an item first.");
        else Notify(noItemMessage);
        return null;
    }

    /// <summary>HDPOS reports a refused action in a modal box, not in the status text. Titles: "Information" or "Error".</summary>
    private void Notify(string message, string title = "Information")
    {
        _dialogs.Ask(title, message, MessageKind.Info, 0, "OK");
        RequestEntryFocus();
    }

    // ================= Line actions =================

    private void ChangeQuantity()
    {
        if (RequireSelection("Change Quantity", "There is no item to Change the Quantity.") is not { } line) return;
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
        if (RequireSelection("Change Price", "There is no item to Change the Price.") is not { } line) return;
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
        if (RequireSelection("Remove Item", "There is no item to remove.") is not { } line) return;
        if (!_dialogs.Confirm("Confirm", $"Are you sure, you want to remove \"{line.Product.Name}\" from invoice ?")) { RequestEntryFocus(); return; }
        var index = Lines.IndexOf(line);
        Lines.Remove(line);
        SelectedLine = Lines.Count == 0 ? null : Lines[Math.Min(index, Lines.Count - 1)];
        SetStatus($"Removed {line.Product.Name}.");
        RequestEntryFocus();
    }

    private void ShowStock()
    {
        if (RequireSelection("Show Stock", "There is no item to show the stock.") is not { } line) return;
        _dialogs.ShowStock(line.Product, StoreName, LookupProduct);
        RequestEntryFocus();
    }

    private Product? LookupProduct(string barcode, string name) =>
        barcode.Length > 0 ? _catalog.FindByBarcode(barcode)
        : name.Length > 0 ? _catalog.Search(name).FirstOrDefault()
        : null;

    private void ShowPurchasePrice()
    {
        if (RequireSelection("Show Purchase Price", "There is no item to show the purchase price.") is not { } line) return;
        _dialogs.ShowItemPrice(line, Lines, Total);
        RequestEntryFocus();
    }

    private void AddSpotDiscount()
    {
        if (!HasLines)
        {
            // HDPOS greys the tile on empty invoice; if invoked, refuse with Information (E-004).
            Notify("There is no item to Add Spot Discount.");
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
            Notify("There is no spot discount on this invoice.");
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

    private void ToggleOfferDetails()
    {
        ShowOfferDetails = !ShowOfferDetails;
        RequestEntryFocus();
    }

    private void ShowQuantityTotal()
    {
        if (!HasLines)
        {
            Notify("There is no item in invoice.");
            return;
        }
        var byUnit = Lines.GroupBy(l => l.Product.Unit)
            .Select(g => $"{g.Key} : {g.Sum(l => l.Quantity):0.###}  ({g.Count()} line{(g.Count() == 1 ? "" : "s")})");
        _dialogs.Info("Quantity Total", string.Join("\n", byUnit));
        RequestEntryFocus();
    }

    private void ShowCashRegisterAmount()
    {
        _dialogs.ShowCashRegisterAmount(_register);
        RequestEntryFocus();
    }

    // ================= Cash registers and locations =================

    private void OpenCashTransfer()
    {
        var number = _store.PeekTransferNumber(Location);
        var transfer = _dialogs.CashTransfer(number, _register, _store.Locations);
        if (transfer is not null)
        {
            string documentNo;
            try { documentNo = _store.SaveCashTransfer(_register, transfer.To, transfer.Cash, transfer.Slips); }
            catch (InvalidOperationException ex)
            {
                _dialogs.Ask("Cash Transfer", ex.Message, MessageKind.Warning, 0, "OK");
                RequestEntryFocus();
                return;
            }
            var message = $"Cash transfer {documentNo} saved: {transfer.Cash:N2} cash and {transfer.Slips.Count} card slip(s) to {transfer.To.Name}.";
            if (transfer.Print) message += " Printing is not built yet.";
            SetStatus(message);
        }
        RequestEntryFocus();
    }

    /// <summary>Change Cash Register / Change Business Location. Both need an empty invoice.</summary>
    private void ChangeRegister(bool locationMode)
    {
        var screen = locationMode ? "Change Business Location" : "Change Cash Register";
        if (!EnsureNoInvoiceInProgress(screen)) return;
        var register = _dialogs.ChangeRegister(locationMode, _register, _store);
        if (register is not null && register != _register)
        {
            _register = register;
            OnPropertyChanged(nameof(Location));
            OnPropertyChanged(nameof(Register));
            OnPropertyChanged(nameof(StoreName));
            OnPropertyChanged(nameof(StoreAddress));
            OnPropertyChanged(nameof(StorePhone));
            OnPropertyChanged(nameof(CashRegister));
            OnPropertyChanged(nameof(InvoiceNumber));
            SetStatus($"Now billing at {StoreName}, cash register {CashRegister}.");
        }
        RequestEntryFocus();
    }

    private void OpenSalesInvoiceManager()
    {
        var context = new SalesInvoiceManagerContext(_store, _heldInvoices, _register)
        {
            InProgress = () => HasLines ? new HeldInvoice(Lines, Customer, SalesExecutive, CashRegister, _invoiceDiscount) : null,
            HoldInProgress = () =>
            {
                HoldInvoice();
                return !HasLines;
            },
            CloneToBilling = CloneInvoice,
        };
        _dialogs.ShowSalesInvoiceManager(context);
        RequestEntryFocus();
    }

    /// <summary>Clone Invoice (Sales Invoice Manager): copies a saved invoice's items into a new bill.</summary>
    private bool CloneInvoice(SavedInvoice invoice)
    {
        if (!EnsureNoInvoiceInProgress("Clone Invoice")) return false;
        foreach (var line in invoice.Lines) Lines.Add(line.Clone());
        Customer = invoice.Customer;
        SalesExecutive = invoice.SalesExecutive;
        SelectedLine = Lines.LastOrDefault();
        RaiseTotalsChanged();
        SetStatus($"Items of invoice {invoice.Number} copied into a new invoice.");
        return true;
    }

    private void OpenCompositeSalesReturn()
    {
        var returnVm = new SalesReturnViewModel(_catalog, _dialogs, _store, _register);
        if (_dialogs.ShowCompositeSalesReturn(returnVm) && returnVm.SavedMessage is { } message) SetStatus(message);
        RequestEntryFocus();
    }

    // ================= Tool strip =================

    private IEnumerable<ToolStripButton> CreateToolButtons()
    {
        const string t = "/Assets/Toolbar/";
        ICommand When(ICommand command, Func<bool> canRun) => new RelayCommand(() => command.Execute(null), canRun);

        yield return new("refresh", "Composite Sales Return", t + "01_composite_return.png", CompositeSalesReturnCommand);
        yield return new("register_amount", "Current Cash Register Amount", t + "02_register_amount.png", ShowCashRegisterAmountCommand);
        yield return new("register_transfer", "Cash Register Transfer Document", t + "03_register_transfer.png", CashTransferCommand);
        yield return new("change_register", "Change Cash Register", t + "04_change_register.png", ChangeCashRegisterCommand);
        yield return new("sales_invoice", "Sales Invoice", t + "05_sales_invoice.png", SalesInvoiceManagerCommand);
        yield return new("sales_return", "Sales Return", t + "06_sales_return.png", SalesReturnManagerCommand);
        yield return new("receive_payment", "Receive Payments", t + "07_receive_payment.png", ReceivePaymentCommand);
        yield return new("change_price", "Change Item Price (F3)", t + "08_change_price.png", ChangePriceCommand);
        yield return new("business_location", "Change Business Location", t + "09_business_location.png", ChangeBusinessLocationCommand);
        yield return new("purchase_price", "Show Purchase Price", t + "10_purchase_price.png", When(ShowPurchasePriceCommand, () => HasLines));
        yield return new("spot_discount", "Add Spot Discount", t + "11_spot_discount.png", When(AddSpotDiscountCommand, () => HasLines));
        yield return new("cancel_spot", "Cancel Spot Discount", t + "12_cancel_spot.png", When(CancelSpotDiscountCommand, () => HasSpotDiscount));
        yield return new("pictorial", "Pictorial Billing", t + "13_pictorial_billing.png", PictorialBillingCommand);
        yield return new("switch_user", "Switch User", t + "14_switch_user.png", SwitchUserCommand);
        foreach (var (id, caption) in ToolStripCatalogue.Buttons)
            yield return new(id, caption, $"{t}ts_{id}.png", NotBuiltCommand, caption);
    }

    /// <summary>Rebuilds the tool strip from button ids. Unknown ids are skipped.</summary>
    private void ApplyToolStrip(IEnumerable<string> ids)
    {
        ToolStrip.Clear();
        foreach (var id in ids)
        {
            if (id == ToolStripButton.BlankId) ToolStrip.Add(ToolStripButton.Blank());
            else if (_toolButtons.TryGetValue(id, out var button)) ToolStrip.Add(button);
        }
    }

    private void ManageToolStrip()
    {
        var layout = _dialogs.ManageToolStrip(ToolStrip.ToList(), AllToolButtons, DefaultToolStrip);
        if (layout is not null)
        {
            ApplyToolStrip(layout);
            SetStatus("Tool strip buttons updated.");
        }
        RequestEntryFocus();
    }

    // ================= Invoice actions =================

    private void HoldInvoice()
    {
        if (!HasLines)
        {
            Notify("There is no invoice in progress.");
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
            Notify("There are no held invoices.", "Error");
            return;
        }
        if (HasLines)
        {
            Notify("There is already an invoice in progress. Please cancel or hold the current invoice before picking another held invoice.", "Error");
            return;
        }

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
        if (!HasLines) return;   // HDPOS stays silent on an empty invoice
        if (_dialogs.Confirm("Confirm", "Are you sure, you want to cancel the current invoice ?"))
        {
            ClearInvoice();
            SetStatus("Invoice cancelled.");
        }
        RequestEntryFocus();
    }

    /// <summary>
    /// Express Pay (F5): Returnable Amount first (cash received), then saves with no Confirm
    /// (behaviour_map/24). Printing is still a stub once printing exists.
    /// </summary>
    private void ExpressPay()
    {
        if (!HasLines)
        {
            Notify("Invoice amount is zero.");
            return;
        }
        if (CustomerMissing()) return;
        // Invoice Settings > Invoice Express Pay Settings (19_Settings/0169).
        var settings = _store.Settings;
        if (settings.ShowExpressPayWarning && !_dialogs.Confirm("Express Pay", $"Save this invoice of {Total:N2} as paid in full by {settings.ExpressPayMode}?"))
        {
            RequestEntryFocus();
            return;
        }
        var mode = settings.ExpressPayMode;
        if (settings.AskExpressPayMode)
        {
            var choice = _dialogs.Ask("Express Pay", "Payment mode for this invoice :", MessageKind.Question, 0, "Cash", "Card", "Cancel");
            if (choice == 2) { RequestEntryFocus(); return; }
            mode = choice == 1 ? "Card" : "Cash";
        }
        // Returnable Amount (behaviour_map/24): cash received before the save; Cancel / Esc keeps the invoice open.
        decimal received = 0, returnable = 0;
        var asked = mode == "Cash" && settings.ExpressReturnablePopup;
        if (asked && !_dialogs.ExpressReturnable(InvoiceNumber, Total, out received, out returnable))
        {
            RequestEntryFocus();
            return;
        }
        var invoice = _store.SaveInvoice(InvoiceNumber, Lines, InvoiceDiscountAmount, Customer, _register, mode, DateTime.Now, SalesExecutive);
        OnPropertyChanged(nameof(InvoiceNumber));
        ClearInvoice();
        var printed = settings.PrintInExpressPay && PrintCopies(invoice);
        var change = !asked ? "" : returnable > 0 ? $" Received {received:N2}, change {returnable:N2}." : $" Received {received:N2}.";
        SetStatus($"Invoice {invoice.Number} saved: {invoice.Total:N2} {mode.ToLowerInvariant()}.{change}{(printed ? " Sent to the printer." : "")}");
        InvoiceSaved?.Invoke(this, EventArgs.Empty);
        RequestEntryFocus();
    }

    /// <summary>Pay Now (F8, 05_Test_Sale_Workflow/0034): takes the payment on the tabs, saves, shows the change due.</summary>
    private void PayNow()
    {
        if (!HasLines)
        {
            Notify("Invoice Quantity is zero.");
            return;
        }
        if (CustomerMissing()) return;
        var vm = new PayNowViewModel(this, _store, _dialogs);
        if (_dialogs.PayNow(vm))
        {
            if (vm.EstimateResult is { } estimate)
            {
                SetStatus($"Estimate {estimate.Number} saved: {estimate.Total:N2}.");
                InvoiceSaved?.Invoke(this, EventArgs.Empty);
            }
            else if (vm.Result is { } result)
            {
                var invoice = _store.SavePaidInvoice(InvoiceNumber, Lines, InvoiceDiscountAmount, _customerInfo?.Name ?? Customer, _register,
                    DateTime.Now, SalesExecutive, result.Tenders, result.Returnable, result.ReturnableAsAdvance, result.Note, result.Delivered);
                OnPropertyChanged(nameof(InvoiceNumber));
                ClearInvoice();
                var received = result.Tenders.Where(t => t.Mode != "Discount").Sum(t => t.Amount);
                if (result.Returnable > 0 && !result.ReturnableAsAdvance && _store.Settings.ShowReturnablePopup)
                    _dialogs.ShowReturnableAmount(invoice.Number, invoice.Total, received, result.Returnable);
                var change = result.Returnable <= 0 ? ""
                    : result.ReturnableAsAdvance ? $" {result.Returnable:N2} kept as advance." : $" Change {result.Returnable:N2}.";
                var printed = result.Print && PrintCopies(invoice);
                SetStatus($"Invoice {invoice.Number} saved: {invoice.Total:N2} ({invoice.PaymentMode}).{change}" +
                          (printed ? " Sent to the printer." : result.Print ? " It was not printed." : ""));
                InvoiceSaved?.Invoke(this, EventArgs.Empty);
            }
        }
        RequestEntryFocus();
    }

    /// <summary>Prints the invoice as many times as Invoice Settings > Number of invoices to print (0169) says.</summary>
    private bool PrintCopies(SavedInvoice invoice)
    {
        var printed = false;
        for (var copy = 0; copy < _store.Settings.InvoicesToPrint; copy++)
        {
            if (!_dialogs.PrintInvoice(_store, invoice)) break;
            printed = true;
        }
        return printed;
    }

    /// <summary>Tool strip "Sales Return" (03_Sales_Return/0011).</summary>
    private void OpenSalesReturnManager()
    {
        if (_dialogs.ShowSalesReturnManager(_catalog, _store, _register) is { } message) SetStatus(message);
        RequestEntryFocus();
    }

    /// <summary>Tool strip "Receive Payments" (04_Receive_Payment/0014).</summary>
    private void OpenReceivePayment()
    {
        var vm = new ReceivePaymentViewModel(_store, _dialogs, _register);
        if (_dialogs.ReceivePayment(vm) && vm.SavedMessage is { } message) SetStatus(message);
        RequestEntryFocus();
    }

    /// <summary>
    /// Opens Set-Up (also over a bill in progress). Items added or edited there are sellable at once (billing reads the catalog);
    /// screens built earlier (Sales Invoices, Sales Returns, Receive Payments, cash registers) open from its tool bar.
    /// </summary>
    private void OpenSetUp()
    {
        // The original opens Set-Up while a bill is open (AGENT_LOG E-004), so there is no in-progress check here.
        var context = new SetUpContext(_catalog, _store, _dialogs, _register, _setUpLayout);
        context.OpenExisting["sales_invoices"] = OpenSalesInvoiceManager;
        context.OpenExisting["sales_returns"] = OpenSalesReturnManager;
        context.OpenExisting["receive_payments"] = OpenReceivePayment;
        _dialogs.ShowSetUp(context);
        OnPropertyChanged(nameof(Products));
        OnPropertyChanged(nameof(ProductCategories));
        OnPropertyChanged(nameof(InvoiceNumber));
        if (context.Messages.Count > 0) SetStatus(context.Messages[^1]);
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
        var choice = _dialogs.Ask("Change Business Location Warning Message", InvoiceInProgressMessage, MessageKind.Warning, 2,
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

    /// <summary>Estimate (F11) and Save &amp; Print Estimate (Alt+F11): refuses empty bill, saves quotation, optional print.</summary>
    private void Estimate(string caption)
    {
        if (!HasLines) { Notify("There is no invoice in progress."); return; }
        var print = caption.Contains("Print", StringComparison.OrdinalIgnoreCase);
        var estimate = CommitEstimate(print);
        SetStatus($"Estimate {estimate.Number} saved: {estimate.Total:N2}." + (print ? " Printed." : ""));
        InvoiceSaved?.Invoke(this, EventArgs.Empty);
        RequestEntryFocus();
    }

    /// <summary>Saves the open bill as an estimate (no stock/cash), clears the bill, optionally prints.</summary>
    public SavedEstimate CommitEstimate(bool print)
    {
        var number = _store.PeekEstimateNumber(Location);
        var estimate = _store.SaveEstimate(number, Lines, InvoiceDiscountAmount, Customer, _register, DateTime.Now, SalesExecutive);
        if (print) _dialogs.PrintEstimate(estimate);
        ClearInvoice();
        return estimate;
    }

    /// <summary>Switch User tile: HDPOS asks "Confirm?" first, then shows the login screen.</summary>
    private void SwitchUser()
    {
        if (!_dialogs.Confirm("Confirm?", "Are you sure, you want to switch the user ?"))
        {
            RequestEntryFocus();
            return;
        }
        if (_dialogs.SwitchUserLogin(_store, LoginName) is not { } login)
        {
            RequestEntryFocus();
            return;
        }
        LoginName = login;
        SetStatus($"Switched user to {login}.");
        RequestEntryFocus();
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
        CommandManager.InvalidateRequerySuggested();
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
