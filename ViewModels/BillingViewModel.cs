using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.IO;
using System.Media;
using System.Text.Json;
using System.Windows.Input;
using System.Windows.Threading;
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
    private readonly LoginService _login;
    private readonly Dictionary<string, ToolStripButton> _toolButtons;
    private readonly SetUpLayout _setUpLayout = new();

    private CashRegisterInfo _register;
    private InvoiceLine? _selectedLine;
    private SpotDiscount? _invoiceDiscount;
    /// <summary>Coupon number applied with Apply Coupon To Invoice, recorded on the coupon when the bill is saved.</summary>
    private string? _coupon;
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
    private int _removedItems;
    private string _statusMessage = "";
    private bool _statusIsError;
    private string _loginName = "Admin";

    public BillingViewModel(ProductCatalog catalog, DialogService dialogs, StoreData store, LoginService login, string loginName)
    {
        _catalog = catalog;
        _dialogs = dialogs;
        _store = store;
        _login = login;
        _register = LoginService.AssociatedRegister(store, loginName) ?? store.Locations[0].Registers[0];
        _loginName = store.CurrentLogin = loginName;
        _showOfferDetails = store.Settings.ShowOfferDetails;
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
        PickHoldNoteCommand = new RelayCommand(PickHoldNote);
        ChooseBottomPanelCommand = new RelayCommand(() => SetStatus("Choose: the other bottom panels are not built yet."));
        CancelInvoiceCommand = new RelayCommand(CancelInvoice);
        ExpressPayCommand = new RelayCommand(ExpressPay, () => ShowExpressPay);
        ToggleTaxDetailsCommand = new RelayCommand(() => ShowTaxDetails = !ShowTaxDetails);

        CompositeSalesReturnCommand = new RelayCommand(OpenCompositeSalesReturn);
        SalesReturnManagerCommand = new RelayCommand(OpenSalesReturnManager);
        ReceivePaymentCommand = new RelayCommand(OpenReceivePayment);
        PickCustomerCommand = new RelayCommand(PickCustomer);
        PickSalesExecutiveCommand = new RelayCommand(PickSalesExecutive);
        InvoiceEstimateManagerCommand = new RelayCommand(OpenInvoiceEstimates);
        PrintInvoiceAsTokenCommand = new RelayCommand(PrintInvoiceAsToken);
        PayNowCommand = new RelayCommand(PayNow);
        CashTransferCommand = new RelayCommand(OpenCashTransfer);
        ChangeCashRegisterCommand = new RelayCommand(() => ChangeRegister(locationMode: false), () => !LoginTiedToRegister);
        ChangeBusinessLocationCommand = new RelayCommand(() => ChangeRegister(locationMode: true), () => !LoginTiedToRegister);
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
        ApplyToolStrip(SavedToolStrip());
        RestoreOpenBill();
    }

    /// <summary>Raised when keyboard focus should go back to the barcode box.</summary>
    public event EventHandler? EntryFocusRequested;

    /// <summary>Set-Up was closed: the billing screen reads its column settings again.</summary>
    public event EventHandler? ScreenSettingsChanged;

    public AppSettings Settings => _store.Settings;
    public bool ShowExpressPay => _store.Settings.ShowExpressPay;

    /// <summary>Raised after an invoice is saved, so Pictorial Billing can close unless told to stay open.</summary>
    public event EventHandler? InvoiceSaved;

    // ---- Header ----
    public BusinessLocation Location => _register.Location;
    public CashRegisterInfo Register => _register;
    public string StoreName => Location.ShopName;
    public string StoreAddress => string.Join(", ", new[] { Location.Address1, Location.Address2, Location.City }.Where(a => a.Length > 0));
    public string StorePhone => Location.Phone;
    public string LoginName { get => _loginName; private set { SetProperty(ref _loginName, value); _store.CurrentLogin = value; } }
    public int IdleLogoutMinutes => (int)_store.Settings.Number("gen.idle_minutes");
    private bool LoginTiedToRegister => LoginService.LoginTiedToRegister(_store, LoginName);
    public string CashRegister => _register.Name;
    public string InvoiceNumber => _editing?.Number ?? _numberChosen ?? _store.PeekInvoiceNumber(Location);
    public DateTime InvoiceDate => _dateChosen ?? _editing?.SavedAt.Date ?? DateTime.Today;
    /// <summary>When the bill is saved: now, or the chosen day at this time.</summary>
    public DateTime SaleTime => _editing is { } original && InvoiceDate == original.SavedAt.Date
        ? original.SavedAt : InvoiceDate + DateTime.Now.TimeOfDay;
    private string? _numberChosen;
    private DateTime? _dateChosen;

    /// <summary>
    /// Edit Document Number And Date, by double-click on the invoice number or date (tutorial D492). The choice is for
    /// this bill only.
    /// </summary>
    public void EditNumberAndDate()
    {
        var series = _store.PeekInvoiceNumber(Location);
        var number = InvoiceNumber;
        var digits = number.Reverse().TakeWhile(char.IsAsciiDigit).Count();
        if (!_dialogs.EditDocumentNumberAndDate(_store, number[..^digits], number[^digits..], InvoiceDate, out var chosen))
        {
            RequestEntryFocus();
            return;
        }
        if (_editing is not null && chosen.FullNumber != number)
            _dialogs.Info("Error", "The number of an invoice being edited cannot be changed.");
        else if (chosen.FullNumber != number && _store.FindInvoice(chosen.FullNumber) is not null)
            _dialogs.Info("Error", $"Invoice number {chosen.FullNumber} already exists.");
        else
        {
            _numberChosen = _editing is not null || chosen.FullNumber == series ? null : chosen.FullNumber;
            _dateChosen = chosen.Date == (_editing?.SavedAt.Date ?? DateTime.Today) ? null : chosen.Date;
            KeepOpenBillSoon();
            RaiseNumberAndDateChanged();
        }
        RequestEntryFocus();
    }

    private void RaiseNumberAndDateChanged()
    {
        OnPropertyChanged(nameof(InvoiceNumber));
        OnPropertyChanged(nameof(InvoiceDate));
    }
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
    public bool HasSpotDiscount => _invoiceDiscount is not null || Lines.Any(l => l.ManualDiscount > 0);

    public InvoiceLine? SelectedLine
    {
        get => _selectedLine;
        set
        {
            if (SetProperty(ref _selectedLine, value))
            {
                OnPropertyChanged(nameof(ShowItemExecutivePanel));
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
    /// <summary>A line measured at the time of sale counts as 1, whatever its weight (live original, live_parity/S1/27, 29).</summary>
    public decimal QuantityTotal => Lines.Sum(l => l.Product.Flags.HasFlag(ItemFlags.MeasuredAtSale) ? 1 : l.Quantity);

    /// <summary>
    /// Customer box text. Typing a registered customer's name, code or mobile number picks that customer
    /// (and their group's price list), as picking them in Customer Manager does.
    /// </summary>
    public string Customer
    {
        get => _customer;
        set
        {
            if (!SetProperty(ref _customer, value)) return;
            KeepOpenBillSoon();
            if (_settingCustomer) return;
            var match = _store.FindCustomer(value);
            if (match != _customerInfo) ApplyCustomer(match, keepText: true);
        }
    }

    /// <summary>The registered customer on the bill, or null for a walk-in sale.</summary>
    public Customer? CustomerInfo => _customerInfo;
    public string SalesExecutive
    {
        get => _salesExecutive;
        set { if (SetProperty(ref _salesExecutive, value)) KeepOpenBillSoon(); }
    }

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
    public string OfferMessage => SelectedLine switch
    {
        null when _freeDue.Length == 0 => "There are no offers applied to this invoice.",
        { OfferDiscount: > 0 } line => $"{line.OfferName}: {line.OfferDiscount:N2}",
        _ when _freeDue.Length > 0 => _freeDue,
        _ => "There are no offers applied to the selected item.",
    };

    private bool _applyingOffers;
    private string _freeDue = "";

    /// <summary>Works the offers out again. Tutorial D005: with Use Only Manual Discount no offer is used.</summary>
    private void ApplyOffers()
    {
        if (_applyingOffers) return;
        _applyingOffers = true;
        try
        {
            var due = OfferEngine.Apply(Lines, _store.Settings.ManualDiscount ? [] : _store.Table("offers"), SaleTime,
                _register.Location.ShopName, _customerInfo?.Group);
            var text = string.Join(", ", due.Select(d => $"{d.Quantity:0.###} x {_store.Catalog.FindByCode(d.Code)?.Name ?? d.Code}"));
            text = text.Length > 0 ? $"Free item due, scan it: {text}" : "";
            if (text != _freeDue && text.Length > 0) SetStatus(text);
            _freeDue = text;
        }
        finally { _applyingOffers = false; }
        OnPropertyChanged(nameof(OfferMessage));
    }

    // ---- Hold note (D661) ----
    private string _holdNote = "";

    /// <summary>The note the bill is held with, such as a table number; it stays with the bill until it is saved.</summary>
    public string HoldNote
    {
        get => _holdNote;
        set { if (SetProperty(ref _holdNote, value)) KeepOpenBillSoon(); }
    }

    /// <summary>Invoice Settings > "Show Hold Note Panel" (off by default): the strip under the grid, once the bill has an item.</summary>
    public bool ShowHoldNotePanel => HasLines && _store.Settings.ShowHoldNotePanel;

    /// <summary>Invoice Settings > "Show Invoice Item Level Sales Executive Panel" (off by default; guide D128).</summary>
    public bool ShowItemExecutivePanel => HasSelection && _store.Settings.ShowItemExecutivePanel;
    public RelayCommand ChooseItemExecutiveCommand => new(() =>
    {
        if (SelectedLine is { } line && _dialogs.PickEmployee(_store) is { } employee) { line.SalesExecutive = employee.Name; KeepOpenBillSoon(); }
        RequestEntryFocus();
    });
    public RelayCommand ClearItemExecutiveCommand => new(() =>
    {
        if (SelectedLine is { } line) { line.SalesExecutive = ""; KeepOpenBillSoon(); }
        RequestEntryFocus();
    });

    private void PickHoldNote()
    {
        if (_dialogs.PickDocumentNote(_store, Views.DocumentNoteManagerWindow.HoldNote) is { } note) HoldNote = note;
    }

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
    public int HeldInvoiceCount => _store.HeldInvoices.Count;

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
    public ICommand PickHoldNoteCommand { get; }
    public ICommand ChooseBottomPanelCommand { get; }
    public ICommand CancelInvoiceCommand { get; }
    public ICommand ExpressPayCommand { get; }
    public ICommand ToggleTaxDetailsCommand { get; }
    public ICommand CompositeSalesReturnCommand { get; }
    public ICommand SalesReturnManagerCommand { get; }
    public ICommand ReceivePaymentCommand { get; }
    public ICommand PickCustomerCommand { get; }
    public ICommand PickSalesExecutiveCommand { get; }
    public ICommand InvoiceEstimateManagerCommand { get; }
    public ICommand PrintInvoiceAsTokenCommand { get; }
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
        if (key == Key.L && modifiers is ModifierKeys.Control or ModifierKeys.Alt)
        {
            AddLabels();
            return true;
        }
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
        if (_catalog.ScaleLabel(text, _store.Settings) is { } label)
        {
            BarcodeText = "";
            AddProduct(label.Item, null, label.Weight);
            return;
        }
        var (product, batch, sharedBy) = _catalog.Scan(text, _store.Settings.ScanOrder);
        if (sharedBy > 0)
        {
            Notify($"Batch number {text} belongs to {sharedBy} items. Scan the barcode of the item.", "Error");
            return;
        }
        if (product is null)
        {
            // Invoice Settings > "Warn when item not found on POS Main" (inv.warn_not_found, on by default): the original asks
            // Yes / No whether to add the item (live 21 Dec 2026); Yes opens Add New Item with this barcode. Either way the
            // scanned text stays in the Barcode box, selected, for the next scan.
            BarcodeNotFound(text);
            return;
        }
        BarcodeText = "";
        AddProduct(product, batch);
    }

    private void AddByCode()
    {
        var text = SearchCodeText.Trim();
        if (text.Length == 0) return;
        var product = _catalog.FindByCode(text);
        if (product is null)
        {
            ItemNotFound($"Item with search code \"{text}\" not found.");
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

    /// <summary>
    /// The "..." next to Item Name and Search Code (button_audit 01/031, 01/032): Item Manager opens as a picker,
    /// searching for what is typed in the box; the picked item is added.
    /// </summary>
    private void BrowseItems(object? parameter)
    {
        CloseSuggestions();
        var search = parameter as string == "code" ? SearchCodeText.Trim() : ItemNameQuery.Trim();
        if (_dialogs.PickItem(_store, _catalog, search) is { } product)
        {
            if (parameter as string == "code") SearchCodeText = "";
            else { _itemNameQuery = ""; OnPropertyChanged(nameof(ItemNameQuery)); }
            AddProduct(product);
        }
        RequestEntryFocus();
    }

    /// <summary>Pictorial Billing's Select Category Tree "...": Category Tree Manager as a picker. Null when cancelled.</summary>
    public (string Tree, IReadOnlyList<string> Order)? PickCategoryTree()
    {
        var picker = new CategoryTreeWindow(_store, isPicker: true);
        return _dialogs.ShowDialog(picker) == true && picker.PickedTree is { } tree ? (tree, picker.PickedOrder) : null;
    }

    /// <summary>The field order of a category tree (Default: Category, Brand, Type).</summary>
    public IReadOnlyList<string> CategoryTreeOrder(string tree) => _store.CategoryTreeOrder(tree);

    /// <summary>Pictorial Billing's Item "...": the same picker; returns the item instead of adding it.</summary>
    public Product? PickItem(string search) => _dialogs.PickItem(_store, _catalog, search);

    private void UpdateSuggestions(string query, bool inStockOnly) =>
        ShowSuggestions(inStockOnly ? _catalog.SearchWithStock(query, _store.Settings)
            // The Item Name box suggests names that start with what is typed (live original, live_parity/S1/11, 14: "Bri" lists
            // the Britannia items, "Bread" lists none although two names hold it).
            : _catalog.Search(query, byBarcode: _store.Settings.SearchNameByBarcode, bySearchCode: _store.Settings.SearchNameByCode,
                nameStartsWith: true), inStockOnly);

    private void ShowSuggestions(IReadOnlyList<Product> products, bool fromStockSearch)
    {
        // A customer with a warehouse of their own is billed only what is in it (tutorial D139).
        if (_store.CustomerWarehouse(Customer, _register.Location) is { } own)
            products = products.Where(p => _catalog.StockIn(p.Code, own.Name) > 0).ToList();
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

    /// <param name="batch">The batch that was scanned; null asks for one when the item needs it.</param>
    /// <param name="quantity">The quantity read from a file; null adds one and asks what the settings ask.</param>
    private void AddProduct(Product product, ProductBatch? batch = null, decimal? quantity = null)
    {
        // Set-Up > Items: an inactive item, or one marked Not For Sale, cannot be billed (07_Items/0054 Item Attributes).
        if (!product.IsSellable)
        {
            var refusal = product.IsActive ? $"{product.Name} is marked Not For Sale." : $"{product.Name} is inactive.";
            SetError(refusal);
            Notify(refusal);
            return;
        }
        if (!product.IsServiceItem && _store.CustomerWarehouse(Customer, _register.Location) is { } own && _catalog.StockIn(product.Code, own.Name) <= 0)
        {
            var refusal = $"{product.Name} has no stock in {own.Name}, the customer's warehouse.";
            SetError(refusal);
            Notify(refusal);
            return;
        }
        // Batch-tracked items ask which batch first (Select Item With Batch, 05_Test_Sale_Workflow/0026).
        if (batch is null && _catalog.IsBatchItem(product))
        {
            batch = AutoBatch(product) ?? _dialogs.PickBatch(product, _catalog.BatchesOf(product));
            if (batch is null)
            {
                SetStatus($"{product.Name} not added: no batch picked.");
                RequestEntryFocus();
                return;
            }
        }
        var catalogPrice = batch?.SalesPrice ?? product.Price;
        var mrp = batch?.Mrp ?? product.Mrp;
        // An item priced in a price list for everybody asks which price (tutorial D131), unless the customer's group
        // already has its own price for it.
        var groupHasPrice = _store.Settings.UseCustomerGroupPrice && _store.PriceListPrice(_store.GroupOf(_customerInfo).Name, product.Code) is not null;
        if (!groupHasPrice && _store.ListPrices(product) is { Count: > 0 } offered)
        {
            var picked = _dialogs.PickPrice(product, [.. offered, new ItemPrice("Default Price", catalogPrice, mrp, product.TaxRate)]);
            if (picked is null)
            {
                SetStatus($"{product.Name} not added: no price picked.");
                RequestEntryFocus();
                return;
            }
            (catalogPrice, mrp) = (picked.SalesPrice, picked.Mrp);
        }
        // Invoice Settings > Use Customer Group Price (19_Settings/0169): off, every customer pays the catalog price.
        var price = PriceFor(_customerInfo, product, catalogPrice);
        var batchNo = batch?.BatchNo ?? product.BatchNo;

        // Same item, same batch, same price and no spot discount: add to the existing line.
        // An item with Use Measuring denomination asks for its pieces first; each time is a line of its own (tutorial D659).
        MeasuringDenomination? measure = null;
        if (product.UsesMeasuringDenomination)
        {
            measure = _dialogs.Measure(product.Name, new MeasuringDenomination(false, []));
            if (measure is null)
            {
                SetStatus($"{product.Name} not added: no measuring denomination entered.");
                RequestEntryFocus();
                return;
            }
        }

        // An item "Is Measured at the time of sale" asks Get Weight unless a scale label gave the weight (live original, S1/20-29).
        if (quantity is null && measure is null && product.Flags.HasFlag(ItemFlags.MeasuredAtSale))
        {
            var weight = _dialogs.GetWeight(product, price);
            if (weight is null)
            {
                SetStatus($"{product.Name} not added: no weight entered.");
                RequestEntryFocus();
                return;
            }
            quantity = weight;
        }

        var sold = SoldOnBill(product, batchNo) + (measure?.Total ?? quantity ?? 1);
        if (!StockAllows(product, batch, batch?.Stock ?? product.Stock, sold))
        {
            SetStatus($"{product.Name} not added.");
            RequestEntryFocus();
            return;
        }

        var line = _store.Settings.EveryItemOnNewLine || measure is not null ? null : Lines.FirstOrDefault(l => l.Product.Code == product.Code && l.BatchNo == batchNo && l.UnitPrice == price && l.ManualDiscount == 0);
        if (line is null)
        {
            line = new InvoiceLine(product, measure?.Total ?? quantity ?? 1)
            {
                BatchNo = batchNo,
                ExpiryDate = batch?.ExpiryDate ?? product.ExpiryDate,
                CatalogPrice = catalogPrice,
                UnitPrice = price,
                Mrp = mrp,
                Denominations = measure?.ToText() ?? "",
            };
            Lines.Add(line);
        }
        else
        {
            line.Quantity += quantity ?? 1;
        }
        SelectedLine = line;

        // Invoice Settings > Operations: ask for the quantity and the price of each added item; Cancel keeps the item as it was added.
        var settings = _store.Settings;
        if (quantity is null && settings.AskQuantity && !product.UsesMeasuringDenomination) ChangeQuantity();
        if (quantity is null && settings.AskPrice && _store.May("Sales Invoice - Change Price")) ChangePrice();

        // Warnings of Invoice Settings > Warnings (19_Settings/0169); the stock one was asked before the item went on.
        if (settings.WarnPriceBelowPurchase && product.Cost > 0 && line.UnitPrice < product.Cost)
            SetError($"{product.Name}: sales price {line.UnitPrice:N2} is less than the purchase price {product.Cost:N2}.");
        else if (settings.WarnExpired && line.ExpiryDate is { } expiry && expiry.Date < DateTime.Today)
            SetError($"{product.Name}: expired on {expiry:dd/MM/yyyy}.");
        else
            SetStatus($"Added {product.Name} at {line.UnitPrice:N2}.");
        RequestEntryFocus();
    }

    // ================= Customer =================

    /// <summary>Sales Executive "..." (behaviour_map/23): Employee Manager opens as a picker.</summary>
    private void PickSalesExecutive()
    {
        if (_dialogs.PickEmployee(_store) is { } employee) SalesExecutive = employee.Name;
        RequestEntryFocus();
    }

    /// <summary>
    /// A mobile number typed in Customer that no customer has: offers to add the customer (tutorial D063).
    /// False when nothing was asked, so the key does what it always does.
    /// </summary>
    public bool OfferNewCustomer()
    {
        var mobile = Customer.Trim();
        if (_customerInfo is not null || !mobile.Any(char.IsAsciiDigit) || !mobile.All(c => char.IsAsciiDigit(c) || c is '+' or ' ' or '-')
            || _store.FindCustomer(mobile) is not null || !_store.May("Customer - Add")) return false;
        if (_dialogs.Confirm("Create Customer",
                $"Customer is not existing with Mobile Number : \"{mobile}\"\n\nDo you want to Create Customer with this Mobile Number ?")
            && _dialogs.AddCustomer(_store, mobile) is { } customer)
            ApplyCustomer(customer);
        RequestEntryFocus();
        return true;
    }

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
            foreach (var line in Lines.Where(l => l.UnitPrice == GroupPrice(oldGroup, l.Product, l.CatalogPrice)))
            {
                line.UnitPrice = GroupPrice(newGroup, line.Product, line.CatalogPrice);
                if (line.ManualDiscount > line.GrossAmount) line.Discount = line.GrossAmount;
            }
        OnPropertyChanged(nameof(CustomerInfo));
        RaiseTotalsChanged();
        if (customer is not null)
            SetStatus(oldGroup != newGroup && HasLines
                ? $"Customer {customer.Name} selected: {newGroup.Name} prices applied."
                : $"Customer {customer.Name} selected ({newGroup.Name}).");
    }

    /// <summary>The price a customer pays for a catalog price: the group's price when Use Customer Group Price is on.</summary>
    private decimal PriceFor(Customer? customer, Product product, decimal catalogPrice) =>
        _store.Settings.UseCustomerGroupPrice ? GroupPrice(_store.GroupOf(customer), product, catalogPrice) : catalogPrice;

    /// <summary>
    /// A group's price for an item: the item's price in a Set-Up > Price Lists list of that group (not fixed margin), else
    /// the catalog price less the group's margin (a fixed-margin price list sets that margin).
    /// </summary>
    private decimal GroupPrice(CustomerGroup group, Product product, decimal catalogPrice) =>
        _store.PriceListPrice(group.Name, product.Code) ?? group.PriceFor(catalogPrice);

    /// <summary>Invoice Settings > Is Customer Mandatory (0169): a bill cannot be saved without a customer.</summary>
    private bool CustomerMissing()
    {
        if (!_store.Settings.IsCustomerMandatory || _customerInfo is not null || Customer.Trim().Length > 0) return false;
        Notify("Please select a customer. Customer is mandatory for an invoice.", "Error");
        RequestEntryFocus();
        return true;
    }

    /// <summary>Invoice Settings > Is Sales Executive Mandatory: a bill cannot be saved without one.</summary>
    private bool ExecutiveMissing()
    {
        if (!_store.Settings.IsExecutiveMandatory || SalesExecutive.Trim().Length > 0) return false;
        Notify("Please select a sales executive. Sales executive is mandatory for an invoice.", "Error");
        return true;
    }

    /// <summary>Invoice Settings > Allow Invoice with Zero Grand Total: off, a bill of 0.00 is refused like an empty one.</summary>
    private bool ZeroTotalRefused()
    {
        if (Total != 0 || _store.Settings.AllowZeroTotal) return false;
        Notify("Invoice amount is zero.");
        return true;
    }

    /// <summary>Returns the selected line, or reports that one is needed.</summary>
    private InvoiceLine? RequireSelection(string action, string noItemMessage)
    {
        if (SelectedLine is { } line) return line;
        if (HasLines) { SetError($"{action}: select an item first."); Notify("Please select an item first."); }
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
        decimal? qty;
        string? denominations = null;
        if (line.Product.UsesMeasuringDenomination)
        {
            var measure = _dialogs.Measure(line.Product.Name, MeasuringDenomination.Parse(line.Denominations));
            qty = measure?.Total;
            denominations = measure?.ToText();
        }
        else qty = _dialogs.EnterQuantity(line);
        if (qty is { } more && more > line.Quantity)
        {
            var item = _catalog.FindByCode(line.Product.Code) ?? line.Product;
            var batch = _catalog.IsBatchItem(item) ? _catalog.BatchesOf(item).FirstOrDefault(b => b.BatchNo == line.BatchNo) : null;
            if (!StockAllows(item, batch, batch?.Stock ?? item.Stock, SoldOnBill(item, line.BatchNo) - line.Quantity + more)) qty = null;
        }
        if (qty is { } value)
        {
            if (denominations is not null) line.Denominations = denominations;
            line.Quantity = value;
            if (line.ManualDiscount > line.GrossAmount) line.Discount = line.GrossAmount;
            SetStatus($"Quantity of {line.Product.Name} set to {value:0.###}.");
        }
        RequestEntryFocus();
    }

    /// <summary>Whether the login may use a functionality; when not, a box says so.</summary>
    private bool Allowed(string functionality)
    {
        if (_store.May(functionality)) return true;
        _dialogs.Info("Error", StoreData.NoAccess(functionality));
        RequestEntryFocus();
        return false;
    }

    private void ChangePrice()
    {
        if (!Allowed("Sales Invoice - Change Price")) return;
        if (RequireSelection("Change Price", "There is no item to Change the Price.") is not { } line) return;
        var change = _dialogs.ChangePrice(line);
        if (change is not null)
        {
            line.UnitPrice = change.Price;
            line.Mrp = change.Mrp;
            if (line.ManualDiscount > line.GrossAmount) line.Discount = line.GrossAmount;
            if (change.Permanent && Allowed("Item - Edit"))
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
        var limit = _store.Settings.MaxItemsRemoved;
        if (limit > 0 && _removedItems >= limit)
        {
            Notify($"Only {limit} item(s) can be removed from an invoice.", "Error");
            return;
        }
        if (!_dialogs.Confirm("Confirm", $"Are you sure, you want to remove \"{line.Product.Name}\" from invoice ?")) { RequestEntryFocus(); return; }
        var index = Lines.IndexOf(line);
        Lines.Remove(line);
        SelectedLine = Lines.Count == 0 ? null : Lines[Math.Min(index, Lines.Count - 1)];
        // The last line takes the whole bill away, so the count starts again with the next bill.
        _removedItems = HasLines ? _removedItems + 1 : 0;
        SetStatus($"Removed {line.Product.Name}.");
        if (_store.Settings.PrintTokenForRemovedItem && !PrintToken("REMOVED ITEM", InvoiceNumber, [line], Customer))
            SetError($"Removed {line.Product.Name}. The token was not printed.");
        RequestEntryFocus();
    }

    private void ShowStock()
    {
        // behaviour_map/23: on an empty invoice HDPOS opens Item Stock Details empty, so another item can be looked up.
        if (!HasLines) { _dialogs.ShowStock(null, StoreName, _store); RequestEntryFocus(); return; }
        if (RequireSelection("Show Stock", "There is no item to show the stock.") is not { } line) return;
        _dialogs.ShowStock(line.Product, StoreName, _store);
        RequestEntryFocus();
    }

    private void ShowPurchasePrice()
    {
        if (RequireSelection("Show Purchase Price", "There is no item to show the purchase price.") is not { } line) return;
        _dialogs.ShowItemPrice(line, Lines, Total, _store.Settings.PurchasePriceAddPercent);
        RequestEntryFocus();
    }

    /// <summary>
    /// Add Manual Discount for the selected line (tutorial D005). It takes the place of the spot discount while
    /// Settings > Invoice > Use Only Manual Discount is on.
    /// </summary>
    private void AddManualDiscount()
    {
        if (SelectedLine is not { } line)
        {
            Notify("There is no item to Apply Manual Discount.");
            return;
        }
        if (_dialogs.ManualDiscount(line, LoginService.SpotDiscountLimit(_store, LoginName)) is { } result)
        {
            line.Discount = result.Amount;
            line.DiscountNote = result.Reason;
            RaiseTotalsChanged();
            SetStatus(result.Amount > 0 ? $"Manual discount {result.Amount:N2} on {line.Product.Name}." : "Manual discount cancelled.");
        }
        RequestEntryFocus();
    }

    /// <summary>The bill lines selected in the grid (Ctrl+click selects several). Set by the view.</summary>
    public Func<IReadOnlyList<InvoiceLine>>? SelectedLinesSource { get; set; }

    /// <summary>Edit Tax: another percent or amount of tax on the selected line, for this bill only (tutorial D406).</summary>
    /// <summary>
    /// Break Invoice Item (tutorial D152): breaks the selected line's quantity into its bill of material (all components
    /// go into stock) and bills the ticked components at their own prices in place of the line.
    /// </summary>
    private void BreakInvoiceItem()
    {
        if (SelectedLine is not { } line)
        {
            Notify("There is no item to Break.");
            return;
        }
        var components = _store.ActiveBom(line.Product.Code).Lines
            .Select(l => (Item: _catalog.FindByCode(l.ComponentCode)!, l.Quantity)).ToList();
        if (components.Count == 0)
        {
            Notify($"{line.Product.Name} has no bill of material (Edit Item > HasBOM > BOM).");
            return;
        }
        if (_dialogs.BreakItem(line.Product.Name, line.Quantity, components) is not { } kept)
        {
            RequestEntryFocus();
            return;
        }
        var warehouse = _store.DefaultWarehouseOf(_register.Location).Name;
        // Only packs that are in stock are broken; without one the components are simply billed.
        var inStock = Math.Min(line.Quantity, Math.Max(0, _catalog.StockIn(line.Product.Code, warehouse)));
        try
        {
            if (inStock > 0)
                _store.RecordMakeBreak("Break", line.Product, inStock, warehouse, _store.CurrentLogin,
                    $"Break Invoice Item on {InvoiceNumber}", DateTime.Now, InvoiceNumber);
        }
        catch (InvalidOperationException ex)
        {
            Notify(ex.Message);
            return;
        }
        var name = line.Product.Name;
        var at = Lines.IndexOf(line);
        Lines.RemoveAt(at);
        foreach (var (item, quantity) in kept)
        {
            var part = new InvoiceLine(item, quantity)
            {
                BatchNo = item.BatchNo,
                ExpiryDate = item.ExpiryDate,
                CatalogPrice = item.Price,
                UnitPrice = PriceFor(_customerInfo, item, item.Price),
                Mrp = item.Mrp,
            };
            Lines.Insert(at++, part);
            SelectedLine = part;
        }
        RaiseTotalsChanged();
        SetStatus($"{name} broken into {kept.Count} item(s).");
        RequestEntryFocus();
    }

    /// <summary>Create Invoice From Excel (tutorial D292): adds the file's items to the bill.</summary>
    private void AddItemsFromFile()
    {
        if (_dialogs.PickInvoiceFile() is not { } path) return;
        var errors = new List<string>();
        List<(Product Item, decimal Quantity)> rows;
        try
        {
            rows = ItemImport.ReadInvoiceRows(_catalog, path, errors);
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException or System.Xml.XmlException)
        {
            Notify(ex.Message);
            return;
        }
        foreach (var (item, quantity) in rows) AddProduct(item, quantity: quantity);
        if (errors.Count > 0) Notify($"{errors.Count} row(s) were not added.\n" + string.Join("\n", errors.Take(10)));
        else if (rows.Count == 0) Notify("The file has no rows.");
        RequestEntryFocus();
    }

    /// <summary>Add Labels (tutorial D144): label numbers for the selected line; also Ctrl+L and Alt+L.</summary>
    private void AddLabels()
    {
        if (SelectedLine is not { } line)
        {
            Notify("There is no item to add a label to.");
            return;
        }
        if (_dialogs.Labels(_store, line, Lines,
                (_store.CustomerWarehouse(Customer, _register.Location) ?? _store.DefaultWarehouseOf(_register.Location)).Name) is { } labels && labels != line.Labels)
        {
            line.Labels = labels;
            KeepOpenBillSoon();
        }
        RequestEntryFocus();
    }

    /// <summary>Add Invoice Item Note (tutorial D074): a note on the selected line, shown on its S No.</summary>
    private void AddItemNote()
    {
        if (SelectedLine is not { } line)
        {
            Notify("There is no item to add a note to.");
            return;
        }
        if (_dialogs.ItemNote(_store, line) is { } note) line.Note = note;
        RequestEntryFocus();
    }

    /// <summary>
    /// The negative stock warning for <paramref name="sold"/> of an item on the bill, or null. An auto-make item is made
    /// from its components when the invoice is saved, so it is short only when they are (tutorial D153).
    /// </summary>
    /// <summary>
    /// Has Auto Batch (tutorial D700): the batch that expires first, with stock left, is taken without asking. It asks only when
    /// the batches in stock have different sales prices. Null means the cashier picks (manual batch, or prices differ).
    /// </summary>
    private ProductBatch? AutoBatch(Product product)
    {
        if (!product.Flags.HasFlag(ItemFlags.HasAutoBatch) || product.Flags.HasFlag(ItemFlags.HasManualBatch)) return null;
        var inStock = _catalog.BatchesOf(product).Where(b => b.Stock - SoldOnBill(product, b.BatchNo) > 0).ToList();
        if (inStock.Count == 0 || inStock.Select(b => b.SalesPrice).Distinct().Count() > 1) return null;
        return inStock.OrderBy(b => b.ExpiryDate ?? DateTime.MaxValue).First();
    }

    private decimal SoldOnBill(Product product, string batchNo) =>
        Lines.Where(l => l.Product.Code == product.Code && l.BatchNo == batchNo).Sum(l => l.Quantity);

    /// <summary>
    /// "Negative Stock Warning Message" (tutorials D033, D574): a login without "Accept Negative Stock" is refused; with it,
    /// Invoice Settings > "Show warning for negative stock" asks first. True when the quantity may go on the bill.
    /// </summary>
    private bool StockAllows(Product product, ProductBatch? batch, decimal stock, decimal sold)
    {
        if (StockShortage(product, batch, stock, sold) is not { } shortage) return true;
        const string title = "Negative Stock Warning Message";
        if (!_store.May("POSMain - Accept Negative Stock"))
        {
            _dialogs.Info(title, shortage);
            return false;
        }
        return !_store.Settings.WarnNegativeStock || _dialogs.Confirm(title, shortage + " Do you want to add this item?");
    }

    private string? StockShortage(Product product, ProductBatch? batch, decimal stock, decimal sold)
    {
        if (product.IsServiceItem || stock >= sold) return null;
        static string Text(Product item, decimal wanted, decimal available) =>
            $"Entered Item \"{item.Name}\" Quantity/Weight({wanted:0.###} {item.Unit}) is more than the available Quantity/Weight({available:0.###} {item.Unit}).";
        var madeFrom = product.Flags.HasFlag(ItemFlags.IsAutoMake) ? _store.ActiveBom(product.Code).Lines : [];
        if (madeFrom.Count == 0)
            return Text(product, sold, stock);
        var making = sold - Math.Max(0, stock);
        foreach (var part in madeFrom)
            if (_catalog.FindByCode(part.ComponentCode) is { IsServiceItem: false } component && component.Stock < part.Quantity * making)
                return Text(component, part.Quantity * making, component.Stock);
        return null;
    }

    private void EditSalesTax()
    {
        if (!Allowed("Sales Invoice - Change Price")) return;
        if (SelectedLine is not { } line)
        {
            Notify("There is no item to Edit Tax.");
            return;
        }
        if (_dialogs.EditLineTax(line) is { } rate)
        {
            line.SetTax(rate);
            RaiseTotalsChanged();
            SetStatus($"{line.Product.Name}: tax set to {rate:0.##}% for this bill.");
        }
        RequestEntryFocus();
    }

    /// <summary>Change Sales Tax: another tax on the selected lines or the whole bill (tutorial D171).</summary>
    private void ChangeSalesTax()
    {
        if (!Allowed("Sales Invoice - Change Price")) return;
        if (!HasLines)
        {
            Notify("There is no item to Change Sales Tax.");
            return;
        }
        var selected = SelectedLinesSource?.Invoke() is { Count: > 0 } picked ? picked : SelectedLine is { } one ? [one] : [];
        if (_dialogs.PickInvoiceTax(_store) is not { } choice)
        {
            RequestEntryFocus();
            return;
        }
        var lines = choice.WholeInvoice ? Lines.ToList() : selected.ToList();
        // A dearer tax raises the price, which must stay within the MRP. Nothing is changed when one line cannot take it.
        if (lines.FirstOrDefault(l => l.Mrp > 0 && l.PriceWithRate(choice.Tax.Percent) > l.Mrp) is { } over)
        {
            Notify($"{over.Product.Name}: the price with {choice.Tax.Name} would be more than its MRP {over.Mrp:N2}.");
            return;
        }
        foreach (var line in lines) line.SetTax(choice.Tax.Percent, choice.Tax.Name);
        RaiseTotalsChanged();
        SetStatus($"Tax {choice.Tax.Name} applied to {lines.Count} item(s).");
        RequestEntryFocus();
    }

    private void AddSpotDiscount()
    {
        if (!Allowed("Sales Invoice - Spot Discount")) return;
        if (_store.Settings.ManualDiscount) { AddManualDiscount(); return; }
        if (!HasLines)
        {
            // HDPOS greys the tile on empty invoice; if invoked, refuse with Information (E-004).
            Notify("There is no item to Add Spot Discount.");
            return;
        }
        var linesBeforeTax = Lines.Sum(l => l.BaseTotal);
        var result = _dialogs.SpotDiscount(LinesTotal, linesBeforeTax, SelectedLine, _invoiceDiscount, LoginService.SpotDiscountLimit(_store, LoginName));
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
            _coupon = null;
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
        _dialogs.ShowQuantityDrillDown(_store, Lines.ToList());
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
        if (!Allowed("Cash Register - Cash Transfer")) return;
        var number = _store.PeekTransferNumber(Location);
        var transfer = _dialogs.CashTransfer(number, _register, _store.Locations, _store);
        if (transfer is not null)
        {
            string documentNo;
            try
            {
                documentNo = transfer.To is { } register
                    ? _store.SaveCashTransfer(_register, register, transfer.Cash, transfer.Slips, transfer.Note, transfer.Adjustment)
                    : _store.SaveCashTransferToBank(_register, transfer.BankAccount, transfer.Cash, transfer.Slips, transfer.Note, transfer.Adjustment);
            }
            catch (InvalidOperationException ex)
            {
                _dialogs.Ask("Cash Transfer", ex.Message, MessageKind.Warning, 0, "OK");
                RequestEntryFocus();
                return;
            }
            var message = $"Cash transfer {documentNo} saved: {transfer.Cash:N2} cash and {transfer.Slips.Count} card slip(s) to {transfer.Destination}.";
            if (transfer.Print && PrintCashTransfer(documentNo, transfer)) message += " Printed.";
            SetStatus(message);
        }
        RequestEntryFocus();
    }

    /// <summary>
    /// Start Cash Register tool-strip button (tutorial D684, refusals checked live 21 Dec 2026): refused while a bill is in
    /// progress; otherwise asks the opening balance and moves it from the location's main (master) cash register to this one,
    /// as a cash transfer.
    /// </summary>
    private void StartCashRegister()
    {
        if (HasLines)
        {
            Notify("Invoice is in progress, you cannot start cash register.");
            return;
        }
        var master = Location.Registers.FirstOrDefault(r => r.IsMaster);
        if (master is null)
        {
            Notify($"You will have to set master cash register for {Location.ShopName}");
            return;
        }
        if (ReferenceEquals(master, _register))
        {
            Notify($"{_register.Name} is the master cash register of {Location.ShopName}. Start Cash Register adds an opening balance to another cash register.");
            return;
        }
        if (_dialogs.StartCashRegister(_register.Name) is not { } amount)
        {
            RequestEntryFocus();
            return;
        }
        if (amount == 0)
        {
            SetStatus($"{_register.Name} started with no opening balance.");
            RequestEntryFocus();
            return;
        }
        try
        {
            var documentNo = _store.StartCashRegister(master, _register, amount);
            SetStatus($"{_register.Name} started with {amount:N2} from {master.Name} (cash transfer {documentNo}).");
        }
        catch (InvalidOperationException ex)
        {
            _dialogs.Info("Information", ex.Message);
        }
        RequestEntryFocus();
    }

    /// <summary>
    /// End Cash Register tool-strip button (tutorial D408): asks the cash counted in the drawer and a note, moves that cash to
    /// the location's master register and says "Cash Register Closed Sucessfully." (the original's spelling).
    /// </summary>
    private void EndCashRegister()
    {
        if (HasLines)
        {
            Notify("Invoice is in progress, you cannot end cash register.");
            return;
        }
        var master = Location.Registers.FirstOrDefault(r => r.IsMaster);
        if (master is null)
        {
            Notify($"You will have to set master cash register for {Location.ShopName}");
            return;
        }
        if (ReferenceEquals(master, _register))
        {
            Notify($"{_register.Name} is the master cash register of {Location.ShopName}. End Cash Register sends the cash of another cash register to it.");
            return;
        }
        while (_dialogs.EndCashRegister(_store) is { } ended)
        {
            try
            {
                var documentNo = _store.EndCashRegister(_register, master, ended.Cash, ended.Note);
                _dialogs.Info("Information", "Cash Register Closed Sucessfully.");
                SetStatus($"{_register.Name} ended: {ended.Cash:N2} sent to {master.Name} (cash transfer {documentNo}).");
                break;
            }
            catch (InvalidOperationException ex)
            {
                _dialogs.Info("Information", ex.Message);
            }
        }
        RequestEntryFocus();
    }

    /// <summary>Save &amp; Print of Add New Cash Transfer: the transfer slip on the default printer.</summary>
    private bool PrintCashTransfer(string documentNo, Views.CashTransfer transfer)
    {
        var rows = transfer.Slips.Select(s => (IReadOnlyList<string>)[s.ApprovalNumber, Views.DocumentPrint.Money(s.Amount)]).ToList();
        return _dialogs.PrintSlip("CASH TRANSFER", documentNo, DateTime.Now,
            [("From", $"{_register.Location.ShopName} / {_register.Name}"), ("To", transfer.To is { } to ? $"{to.Location.ShopName} / {to.Name}" : transfer.Destination)],
            rows.Count > 0 ? new Views.DocumentPrint.SlipTable(["Card Slip", ">Amount"], rows) : null,
            [("Cash", Views.DocumentPrint.Money(transfer.Cash)), ("Card Slips", Views.DocumentPrint.Money(transfer.Slips.Sum(s => s.Amount))),
             ("Total", Views.DocumentPrint.Money(transfer.Cash + transfer.Slips.Sum(s => s.Amount)))],
            transfer.Note.Length > 0 ? transfer.Note : null);
    }

    /// <summary>Change Cash Register / Change Business Location. Both need an empty invoice.</summary>
    private void ChangeRegister(bool locationMode)
    {
        var screen = locationMode ? "Change Business Location" : "Change Cash Register";
        if (LoginTiedToRegister)
        {
            _dialogs.Info("Information", "This login is associated with a cash register and cannot change the cash register or business location.");
            RequestEntryFocus();
            return;
        }
        if (!EnsureNoInvoiceInProgress(screen)) return;
        var register = _dialogs.ChangeRegister(locationMode, _register, _store);
        if (register is not null && register != _register)
        {
            _register = register;
            _numberChosen = null; // its prefix is the other location's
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
        var context = new SalesInvoiceManagerContext(_store, _store.HeldInvoices, _register)
        {
            InProgress = () => HasLines ? new HeldInvoice(Lines, Customer, SalesExecutive, CashRegister, _invoiceDiscount, note: HoldNote) : null,
            HoldInProgress = () =>
            {
                HoldInvoice();
                return !HasLines;
            },
            CloneToBilling = CloneInvoice,
            EditInBilling = EditInvoice,
        };
        _dialogs.ShowSalesInvoiceManager(context);
        RequestEntryFocus();
    }

    /// <summary>Clone Invoice (Sales Invoice Manager): copies a saved invoice's items into a new bill.</summary>
    // ================= Edit Sales Invoice (tutorial D496) =================

    private SavedInvoice? _editing;

    /// <summary>The invoice being edited, or null for a new bill.</summary>
    public SavedInvoice? Editing => _editing;

    /// <summary>Opens a saved invoice on the billing screen. Saving it with Pay Now replaces it under the same number.</summary>
    private bool EditInvoice(SavedInvoice invoice)
    {
        if (!Allowed("Sales Invoice - Delete") || !Allowed("Sales Invoice - Add")) return false;
        if (_store.EditRefusal(invoice, Location) is { } why)
        {
            _dialogs.Info("Error", why);
            return false;
        }
        if (!EnsureNoInvoiceInProgress("Edit Sales Invoice")) return false;
        _editing = invoice;
        // The customer first: with no lines on the screen yet, picking them re-prices nothing.
        if (invoice.CustomerInfo is { } customer) ApplyCustomer(customer);
        else Customer = invoice.Customer;
        foreach (var line in invoice.Lines) Lines.Add(line.Clone());
        _invoiceDiscount = invoice.InvoiceDiscount > 0 ? new SpotDiscount(null, invoice.InvoiceDiscount, "") : null;
        SalesExecutive = invoice.SalesExecutive;
        HoldNote = invoice.HoldNote;
        SelectedLine = Lines.LastOrDefault();
        RaiseTotalsChanged();
        RaiseNumberAndDateChanged();
        SetStatus($"Editing invoice {invoice.Number}. Save it with Pay Now (F8), or cancel to leave it unchanged.");
        return true;
    }

    // ================= Advance Booking (tutorials D265, D230, D397) =================

    private SetUpRecord? _booking;
    private bool _bookingEdit;

    /// <summary>The advance booking the bill on screen belongs to, or null.</summary>
    public SetUpRecord? Booking => _booking;

    /// <summary>True while the booking itself is changed; false while it is made into an invoice.</summary>
    public bool IsEditingBooking => _bookingEdit;

    /// <summary>Puts an open booking's items on the billing screen, to change it (<paramref name="edit"/>) or to invoice it.</summary>
    public bool LoadBooking(SetUpRecord booking, bool edit)
    {
        if (!Allowed(edit ? "Sales Invoice - Delete" : "Sales Invoice - Add")) return false;
        var number = booking.Text("Number");
        if (!_store.IsOpenBooking(booking))
        {
            _dialogs.Info("Error", $"Advance booking {number} is closed or canceled.");
            return false;
        }
        if (!EnsureNoInvoiceInProgress("Advance Booking")) return false;
        OpenBill bill;
        try { bill = _store.BookingBill(booking); }
        catch (JsonException) { _dialogs.Info("Error", $"Advance booking {number} could not be read."); return false; }
        (_booking, _bookingEdit) = (booking, edit);
        PutOnScreen(bill);
        SetStatus(edit
            ? $"Editing advance booking {number}. Save it with Pay Now (F8) > Save Booking."
            : $"Advance booking {number}: {booking.Number("Amount"):N2} paid in advance. Save the invoice with Pay Now (F8).");
        return true;
    }

    /// <summary>The bill's items and details, onto an empty screen.</summary>
    private void PutOnScreen(OpenBill bill)
    {
        // The customer first: with no lines on the screen yet, picking them re-prices nothing.
        if (_store.Customers.FirstOrDefault(c => c.Code == bill.CustomerCode) is { } customer) ApplyCustomer(customer);
        else Customer = bill.Customer;
        foreach (var line in bill.Lines) Lines.Add(line);
        _invoiceDiscount = bill.InvoiceDiscount;
        _coupon = bill.Coupon;
        _removedItems = bill.RemovedItems;
        SalesExecutive = bill.SalesExecutive;
        HoldNote = bill.HoldNote;
        SelectedLine = Lines.LastOrDefault();
        RaiseTotalsChanged();
    }

    private OpenBill ScreenBill() => new(Lines, Customer, _customerInfo?.Code ?? "", SalesExecutive, _invoiceDiscount, _coupon, HoldNote,
        _removedItems, _numberChosen, _dateChosen, _editing?.Number, _booking?.Text("Number"), _bookingEdit);

    /// <summary>Saves the bill as an advance booking with the money paid now and clears the screen.</summary>
    public SetUpRecord CommitBooking(IReadOnlyList<InvoicePayment> paid, BookingDelivery delivery, bool print)
    {
        var existing = _booking;
        var lines = Lines.ToList();
        var customer = Customer;
        var booking = _store.EndOpenBill(() => _store.SaveBooking(existing, ScreenBill(), Total + _store.RoundOffFor(Total), paid, delivery, _register, DateTime.Now));
        ClearInvoice();
        // The booking slip is the token print with the booking number.
        if (print && !PrintToken("ADVANCE BOOKING", booking.Text("Number"), lines, customer))
            SetError("Advance booking saved. It was not printed.");
        return booking;
    }

    /// <summary>A booking on screen is finished with Pay Now only: says so and returns true.</summary>
    private bool RefusedWhileEditing()
    {
        if (_booking is not null)
        {
            _dialogs.Info("Information",
                $"Advance booking {_booking.Text("Number")} is on the screen. Finish it with Pay Now, or cancel to leave it unchanged.");
            RequestEntryFocus();
            return true;
        }
        if (_editing is null) return false;
        _dialogs.Info("Information",
            $"Invoice {_editing.Number} is being edited. Save it with Pay Now, or cancel to leave it unchanged.");
        RequestEntryFocus();
        return true;
    }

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
        if (!Allowed("Sales Return - Add")) return;
        var returnVm = new SalesReturnViewModel(_catalog, _dialogs, _store, _register);
        if (_dialogs.ShowCompositeSalesReturn(returnVm) && returnVm.SavedMessage is { } message) SetStatus(message);
        RequestEntryFocus();
    }

    // ================= Tool strip =================

    private IEnumerable<ToolStripButton> CreateToolButtons()
    {
        const string t = "/Assets/Toolbar/";
        ICommand When(ICommand command, Func<bool> canRun) => new RelayCommand(() => command.Execute(null), canRun);

        yield return new("refresh", "Composite Sales Return", t + "01_composite_return.png", CompositeSalesReturnCommand, right: "Sales Return - Add");
        yield return new("register_amount", "Current Cash Register Amount", t + "02_register_amount.png", ShowCashRegisterAmountCommand);
        yield return new("register_transfer", "Cash Register Transfer Document", t + "03_register_transfer.png", CashTransferCommand, right: "Cash Register - Cash Transfer");
        yield return new("change_register", "Change Cash Register", t + "04_change_register.png", When(ChangeCashRegisterCommand, () => !LoginTiedToRegister));
        yield return new("sales_invoice", "Sales Invoice", t + "05_sales_invoice.png", SalesInvoiceManagerCommand);
        yield return new("sales_return", "Sales Return", t + "06_sales_return.png", SalesReturnManagerCommand);
        yield return new("receive_payment", "Receive Payments", t + "07_receive_payment.png", ReceivePaymentCommand, right: "Receive Payment - Add");
        yield return new("change_price", "Change Item Price (F3)", t + "08_change_price.png", ChangePriceCommand, right: "Sales Invoice - Change Price");
        yield return new("business_location", "Change Business Location", t + "09_business_location.png", When(ChangeBusinessLocationCommand, () => !LoginTiedToRegister));
        yield return new("purchase_price", "Show Purchase Price", t + "10_purchase_price.png", When(ShowPurchasePriceCommand, () => HasLines));
        yield return new("spot_discount", "Add Spot Discount", t + "11_spot_discount.png", When(AddSpotDiscountCommand, () => HasLines), right: "Sales Invoice - Spot Discount");
        yield return new("cancel_spot", "Cancel Spot Discount", t + "12_cancel_spot.png", When(CancelSpotDiscountCommand, () => HasSpotDiscount));
        yield return new("pictorial", "Pictorial Billing", t + "13_pictorial_billing.png", PictorialBillingCommand);
        yield return new("switch_user", "Switch User", t + "14_switch_user.png", SwitchUserCommand);
        foreach (var (id, caption) in ToolStripCatalogue.Buttons)
            yield return new(id, caption, $"{t}ts_{id}.png", CatalogueCommand(id, caption, When), caption);
    }

    /// <summary>
    /// What a Manage Tool Strip Button catalogue button does. Manager buttons open the matching Set-Up page in a window
    /// of its own; the rest reuse billing's own commands. Buttons whose screen is not built yet still say so.
    /// </summary>
    private ICommand CatalogueCommand(string id, string caption, Func<ICommand, Func<bool>, ICommand> when)
    {
        ICommand Page(string module) => new RelayCommand(() => OpenSetUpPage(module, caption));
        return id switch
        {
            "invoice_estimate" => InvoiceEstimateManagerCommand,
            "invoice_token" => PrintInvoiceAsTokenCommand,
            "simple_price" => ChangePriceCommand,
            "purchase_history" => when(ShowPurchasePriceCommand, () => HasLines),
            "tax_structure" => new RelayCommand(ShowTaxStructure),
            "break_item" => when(new RelayCommand(BreakInvoiceItem),
                () => SelectedLine is { } l && _store.ActiveBom(l.Product.Code).Lines.Count > 0),
            "add_item_note" => new RelayCommand(AddItemNote),
            "invoice_from_excel" => new RelayCommand(AddItemsFromFile),
            "licenses" => new RelayCommand(() => _dialogs.ShowAdditionalLicenses(_store)),
            "edit_sales_tax" => when(new RelayCommand(EditSalesTax), () => HasLines),
            "change_sales_tax" => when(new RelayCommand(ChangeSalesTax), () => HasLines),
            "apply_coupon" => new RelayCommand(ApplyCoupon),
            "calculator" => new RelayCommand(() => RunWindowsTool("calc.exe", caption)),
            "on_screen_keyboard" => new RelayCommand(() => RunWindowsTool("osk.exe", caption)),
            "dining_table" => Page("dining_tables"),
            "daily_sales" => Page("daily_sales"),
            "gift_card" => Page("gift_cards"),
            "purchase_return" => Page("purchase_returns"),
            "purchase_order" => Page("purchase_orders"),
            "grn" => Page("grn"),
            "receive_payment_mgr" => Page("receive_payments"),
            "customer_receipt" => Page("customer_receipts"),
            "customer_item" => Page("customer_items"),
            "fa_transaction" or "cheque_fa" => Page("financial_transactions"),
            "appointments" => Page("appointments"),
            "sell_package" or "package_history" => Page("packages"),
            "time_token" => Page("time_token"),
            "time_in_out" => Page("time_in_out"),
            "stock_transfer" => Page("transfer_stock"),
            "start_register" => new RelayCommand(StartCashRegister),
            "end_register" => new RelayCommand(EndCashRegister),
            "open_register" => new RelayCommand(OpenCashRegister),
            "add_notes" => Page("notes"),
            "add_label" => new RelayCommand(AddLabels),
            _ => NotBuiltCommand,
        };
    }

    /// <summary>Tool strip "Open Cash Register": pays an expense out of this register (tutorial D628).</summary>
    private void OpenCashRegister()
    {
        if (!Allowed("Cash Register - Cash Transfer")) return;
        if (_dialogs.ShowOpenCashRegister(_store, _register) is { } number) SetStatus($"Cash payment {number} saved.");
        RequestEntryFocus();
    }

    /// <summary>Opens one Set-Up page (by module id) in a window of its own, over the bill on screen.</summary>
    private void OpenSetUpPage(string moduleId, string title)
    {
        if (!LoginService.CanOpenSetUp(_store, LoginName))
        {
            _dialogs.Info("Error", "You do not have access to Set-Up.");
            RequestEntryFocus();
            return;
        }
        if (moduleId == "manage_stock" && !Allowed("Manage Stock - View")) return;
        var context = NewSetUpContext();
        context.OpenExisting["sales_invoices"] = OpenSalesInvoiceManager;
        context.OpenExisting["sales_returns"] = OpenSalesReturnManager;
        _dialogs.ShowPage(Views.SetUpWindow.BuildPage(SetUpModules.Get(moduleId), context), title);
        OnPropertyChanged(nameof(Products));
        OnPropertyChanged(nameof(ProductCategories));
        OnPropertyChanged(nameof(InvoiceNumber));
        OnPropertyChanged(nameof(ShowHoldNotePanel));
        OnPropertyChanged(nameof(ShowItemExecutivePanel));
        if (context.Messages.Count > 0) SetStatus(context.Messages[^1]);
        RequestEntryFocus();
    }

    /// <summary>Calculator and On Screen Keyboard: the Windows tools, as the original opens them.</summary>
    private void RunWindowsTool(string program, string caption)
    {
        try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(program) { UseShellExecute = true }); }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException)
        {
            Notify($"{caption} could not be opened: {ex.Message}");
        }
    }

    /// <summary>Show Tax Structure Detail: the tax definition of the selected line (the F-key Tax Definition window).</summary>
    private void ShowTaxStructure()
    {
        if (SelectedLine is not { } line)
        {
            Notify("There is no item to Show Tax Structure Detail.");
            return;
        }
        _dialogs.ShowTaxDefinition(line);
        RequestEntryFocus();
    }

    /// <summary>
    /// Apply Coupon To Invoice: checks the coupon (Set-Up > Coupons: status, uses left, the customer it is for), then
    /// takes the discount its offer gives on the Spot Discount window. Offers keep no discount rule in the reference
    /// screens, so the cashier enters the amount. The use is recorded on the coupon when the invoice is saved.
    /// </summary>
    private void ApplyCoupon()
    {
        if (!HasLines)
        {
            Notify("There is no item to Apply Coupon To Invoice.");
            return;
        }
        // Tutorial D005: with manual discounts no other discount or offer can be used.
        if (_store.Settings.ManualDiscount)
        {
            Notify("Use Only Manual Discount is on. Other discounts and offers cannot be used.");
            return;
        }
        var fields = new List<FormField> { new("Coupon Number", _coupon ?? "", required: true) };
        var form = new FieldFormWindow("Apply Coupon To Invoice", fields,
            validate: f => _store.CheckCoupon(f[0].Value, _customerInfo?.Name ?? Customer) is { Ok: false } c ? c.Message : null);
        if (_dialogs.ShowDialog(form) != true) { RequestEntryFocus(); return; }
        var check = _store.CheckCoupon(fields[0].Value, _customerInfo?.Name ?? Customer);
        var number = check.Coupon!.Text("CouponNumber");
        var result = _dialogs.SpotDiscount(LinesTotal, Lines.Sum(l => l.BaseTotal), SelectedLine, _invoiceDiscount);
        if (result is not null)
        {
            var reason = $"Coupon {number}" + (check.OfferName.Length > 0 ? $" ({check.OfferName})" : "");
            if (result.ForInvoice) _invoiceDiscount = result.Discount with { Reason = reason };
            else if (SelectedLine is { } line) line.Discount = result.Discount.Amount;
            _coupon = number;
            RaiseTotalsChanged();
            SetStatus($"Coupon {number} applied: discount {InvoiceDiscountAmount + Lines.Sum(l => l.ManualDiscount):N2}.");
        }
        RequestEntryFocus();
    }

    /// <summary>The coupon on the bill and the discount it gave, read before the save clears the bill.</summary>
    private CouponUse? AppliedCoupon() =>
        _coupon is { } number ? new(number, InvoiceDiscountAmount + Lines.Sum(l => l.ManualDiscount)) : null;

    /// <summary>
    /// Runs a save. When it fails nothing was saved: the reason is shown and the result is null, so the caller leaves the
    /// bill on the screen to try again.
    /// </summary>
    private T? TrySave<T>(Func<T> save) where T : class
    {
        try { return save(); }
        catch (InvalidOperationException ex)
        {
            _dialogs.Ask("Error", ex.Message, MessageKind.Error, 0, "OK");
            RequestEntryFocus();
            return null;
        }
    }

    /// <summary>Rebuilds the tool strip from button ids. Unknown ids are skipped.</summary>
    private void ApplyToolStrip(IEnumerable<string> ids)
    {
        _toolButtons["spot_discount"].Caption = _store.Settings.ManualDiscount ? "Apply Manual Discount" : "Add Spot Discount";
        ToolStrip.Clear();
        foreach (var id in ids)
        {
            if (id == ToolStripButton.BlankId) ToolStrip.Add(ToolStripButton.Blank());
            else if (_toolButtons.TryGetValue(id, out var button)) ToolStrip.Add(button);
        }
    }

    private string ToolStripKey => "ui.toolstrip." + LoginName;

    private IReadOnlyList<string> SavedToolStrip() =>
        _store.Settings.Get(ToolStripKey).Split(',', StringSplitOptions.RemoveEmptyEntries) is { Length: > 0 } saved ? saved : DefaultToolStrip;

    private void ManageToolStrip()
    {
        var layout = _dialogs.ManageToolStrip(ToolStrip.ToList(), AllToolButtons, DefaultToolStrip);
        if (layout is not null)
        {
            ApplyToolStrip(layout);
            // Kept per login, so it comes back after a restart. A layout is not a store setting: no right is asked.
            _store.Settings.Set(ToolStripKey, string.Join(',', layout));
            TrySave(() => { _store.PersistSettings(); return layout; });
            SetStatus("Tool strip buttons updated.");
        }
        RequestEntryFocus();
    }

    // ================= Invoice actions =================

    private void HoldInvoice()
    {
        if (!Allowed("Held Invoice - Add")) return;
        if (RefusedWhileEditing()) return;
        if (!HasLines)
        {
            Notify("There is no invoice in progress.");
            return;
        }
        if (HoldNote.Trim().Length == 0 && _store.Settings.AskForHoldNote)
        {
            if (_dialogs.AskHoldNote() is not { } note) return;
            HoldNote = note;
        }
        if (TrySave(() => _store.EndOpenBill(() => _store.HoldInvoice(Lines, Customer, SalesExecutive, CashRegister, _invoiceDiscount, HoldNote)))
            is not { } held) return;
        ClearInvoice();
        OnPropertyChanged(nameof(HeldInvoiceCount));
        SetStatus("Invoice held. Press F7 to pick it up again.");
        // A held bill has no number yet (the next bill takes the one on screen), so its token carries the hold note or the time.
        if (_store.Settings.PrintTokenOnHold &&
            !PrintToken("TOKEN", held.HoldNote.Length > 0 ? held.HoldNote : $"{held.HeldAt:HH:mm:ss}", held.Lines, held.Customer))
            SetError("Invoice held. The token was not printed.");
        RequestEntryFocus();
    }

    private void PickHeldInvoice()
    {
        if (!Allowed("Held Invoice - Pick")) return;
        // The invoice-in-progress check comes first, even with no held invoices (live original, live_parity/D2-363).
        if (HasLines)
        {
            Notify("There is already an invoice in progress. Please cancel or hold the current invoice before picking another held invoice.", "Error");
            return;
        }
        if (_store.PickableHeldInvoices.Count == 0)
        {
            var older = _store.HeldInvoices.Count;
            Notify("There are no held invoices." + (older == 0 ? "" :
                $"\n{older} held more than {_store.Settings.HoldDays} day(s) ago (Settings > Invoice > Number of days to hold invoice)."), "Error");
            return;
        }

        var held = _dialogs.PickHeldInvoice(_store);
        if (held is not null)
        {
            if (TrySave(() => { _store.RemoveHeldInvoice(held); return held; }) is null) return;
            foreach (var line in held.Lines) Lines.Add(line.Clone());
            _invoiceDiscount = held.InvoiceDiscount;
            Customer = held.Customer;
            SalesExecutive = held.SalesExecutive;
            HoldNote = held.HoldNote;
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
        if (RefusedWhileEditing()) return;
        if (!HasLines)
        {
            Notify("Invoice amount is zero.");
            return;
        }
        if (!Allowed("Sales Invoice - Add") || ZeroTotalRefused() || CustomerMissing() || ExecutiveMissing()) return;
        // Invoice Settings > Invoice Express Pay Settings (19_Settings/0169).
        var settings = _store.Settings;
        if (settings.ShowExpressPayWarning && !_dialogs.Confirm("Express Pay", $"Save this invoice of {Total + _store.RoundOffFor(Total):N2} as paid in full by {settings.ExpressPayMode}?"))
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
        if (asked && !_dialogs.ExpressReturnable(InvoiceNumber, Total, _store.RoundOffFor(Total), out received, out returnable))
        {
            RequestEntryFocus();
            return;
        }
        if (TrySave(() => _store.EndOpenBill(() => _store.SaveInvoice(InvoiceNumber, Lines, InvoiceDiscountAmount, Customer, _register, mode,
                SaleTime, SalesExecutive, coupon: AppliedCoupon(), holdNote: HoldNote))) is not { } invoice) return;
        OnPropertyChanged(nameof(InvoiceNumber));
        ClearInvoice();
        var printed = settings.PrintInExpressPay && PrintCopies(invoice);
        SaveAsFile(invoice);
        var change = !asked ? "" : returnable > 0 ? $" Received {received:N2}, change {returnable:N2}." : $" Received {received:N2}.";
        SetStatus($"Invoice {invoice.Number} saved: {invoice.Total:N2} {mode.ToLowerInvariant()}.{change}{(printed ? " Sent to the printer." : "")}");
        InvoiceSaved?.Invoke(this, EventArgs.Empty);
        EmailInvoice(invoice, invoice.CustomerEmail);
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
        if (!Allowed("Sales Invoice - Add") || ZeroTotalRefused() || CustomerMissing() || ExecutiveMissing()) return;
        var vm = new PayNowViewModel(this, _store, _dialogs);
        if (_dialogs.PayNow(vm))
        {
            if (vm.EstimateResult is { } estimate)
            {
                SetStatus($"Estimate {estimate.Number} saved: {estimate.Total:N2}.");
                InvoiceSaved?.Invoke(this, EventArgs.Empty);
            }
            else if (vm.BookingResult is { } booked)
            {
                if (booked.Change > 0 && _store.Settings.ShowReturnablePopup)
                    _dialogs.ShowReturnableAmount(booked.Booking.Text("Number"), booked.Total, booked.Received, booked.Change);
                var change = booked.Change > 0 ? $" Change {booked.Change:N2}." : "";
                SetStatus($"Advance booking {booked.Booking.Text("Number")} saved: {booked.Booking.Number("Amount"):N2} paid of {booked.Total:N2}.{change}");
                InvoiceSaved?.Invoke(this, EventArgs.Empty);
            }
            else if (vm.Result is { } result)
            {
                SavedInvoice Save() => _store.SavePaidInvoice(InvoiceNumber, Lines, InvoiceDiscountAmount,
                    _customerInfo?.Name ?? Customer, _register, SaleTime, SalesExecutive, result.Tenders, result.Returnable,
                    result.ReturnableAsAdvance, result.Note, result.Delivered, AppliedCoupon(), HoldNote, result.Charges);
                var booking = _booking?.Text("Number");
                if (TrySave(() => _store.EndOpenBill(() => _editing is { } original ? _store.ReplaceInvoice(original, Location, Save)
                        : booking is not null ? _store.InvoiceBooking(booking, Save)
                        : Save()))
                    is not { } invoice) return;
                OnPropertyChanged(nameof(InvoiceNumber));
                ClearInvoice();
                var received = result.Tenders.Where(t => t.Mode is not ("Discount" or StoreData.AdvanceBookingMode)).Sum(t => t.Amount);
                if (result.Returnable > 0 && !result.ReturnableAsAdvance && _store.Settings.ShowReturnablePopup)
                    _dialogs.ShowReturnableAmount(invoice.Number, invoice.Total, received, result.Returnable);
                var change = result.Returnable <= 0 ? ""
                    : result.ReturnableAsAdvance ? $" {result.Returnable:N2} kept as advance." : $" Change {result.Returnable:N2}.";
                var printed = result.Print && PrintCopies(invoice, askFormat: true);
                SaveAsFile(invoice);
                SetStatus($"Invoice {invoice.Number} saved: {invoice.Total:N2} ({invoice.PaymentMode}).{change}" +
                          (printed ? " Sent to the printer." : result.Print ? " It was not printed." : ""));
                InvoiceSaved?.Invoke(this, EventArgs.Empty);
                EmailInvoice(invoice, result.EmailTo);
            }
        }
        RequestEntryFocus();
    }

    /// <summary>Mails the saved invoice if Invoice Settings ask for it; the till goes on while it is sent.</summary>
    private async void EmailInvoice(SavedInvoice invoice, string customerEmail)
    {
        if (await EmailSender.SendInvoiceAsync(_store, invoice, customerEmail) is { } error)
            _dialogs.Info("Error", $"Invoice {invoice.Number} was saved, but its email was not sent. Check the email settings.\n{error}");
    }

    /// <summary>Prints the invoice as many times as Invoice Settings > Number of invoices to print (0169) says.</summary>
    private bool PrintCopies(SavedInvoice invoice, bool askFormat = false)
    {
        // Only Pay Now's Save & Print asks; Express Pay prints straight away even with the setting on (live original).
        (string, string)? chosen = null;
        if (askFormat && _store.Settings.AskPrintFormat)
        {
            chosen = _dialogs.AskFormatAndPrinter(_store, invoice.BusinessLocation);
            if (chosen is null) return false;
        }
        var printed = false;
        for (var copy = 0; copy < _store.Settings.InvoicesToPrint; copy++)
        {
            if (!_dialogs.PrintInvoice(_store, invoice, chosen)) break;
            printed = true;
        }
        if (printed) _dialogs.PrintSecondReceipt(_store, invoice);
        return printed;
    }

    /// <summary>Business Location > File Setting: the saved invoice as a file too.</summary>
    private void SaveAsFile(SavedInvoice invoice)
    {
        if (DocumentFiles.SaveInvoice(_store, invoice) is { } error)
            _dialogs.Info("Error", $"Invoice {invoice.Number} was saved, but its file was not written.\n{error}");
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
        if (!Allowed("Receive Payment - Add")) return;
        var vm = new ReceivePaymentViewModel(_store, _dialogs, _register);
        if (_dialogs.ReceivePayment(vm) && vm.SavedMessage is { } message) SetStatus(message);
        RequestEntryFocus();
    }

    /// <summary>
    /// Settings > General > Startup Windows (tutorial D227): opens the login's own window after sign-in, over the billing screen.
    /// A login without access to Set-Up stays on billing.
    /// </summary>
    public void OpenStartupWindow()
    {
        var window = _store.Settings.StartupWindow(LoginName);
        if (window is not ("Setup Window" or "Dashboard") || !LoginService.CanOpenSetUp(_store, LoginName)) return;
        if (window == "Dashboard") _dialogs.ShowDashboard(_store);
        else OpenSetUp();
    }

    /// <summary>
    /// Opens Set-Up (also over a bill in progress). Items added or edited there are sellable at once (billing reads the catalog);
    /// screens built earlier (Sales Invoices, Sales Returns, cash registers) open from its tool bar; Receive Payments is a
    /// Set-Up page of its own (ReceivePaymentManagerView).
    /// </summary>
    private void OpenSetUp()
    {
        if (!LoginService.CanOpenSetUp(_store, LoginName))
        {
            _dialogs.Info("Error", "You do not have access to Set-Up.");
            RequestEntryFocus();
            return;
        }
        // The original opens Set-Up while a bill is open (AGENT_LOG E-004), so there is no in-progress check here.
        var context = NewSetUpContext();
        context.OpenExisting["sales_invoices"] = OpenSalesInvoiceManager;
        context.OpenExisting["sales_returns"] = OpenSalesReturnManager;
        var offersBefore = _store.Settings.ShowOfferDetails;
        _dialogs.ShowSetUp(context);
        if (_store.Settings.ShowOfferDetails != offersBefore) ShowOfferDetails = !offersBefore;
        ApplyToolStrip(ToolStrip.Select(b => b.Id).ToList());   // the settings may rename a button
        OnPropertyChanged(nameof(ShowExpressPay));
        ScreenSettingsChanged?.Invoke(this, EventArgs.Empty);
        OnPropertyChanged(nameof(Products));
        OnPropertyChanged(nameof(ProductCategories));
        OnPropertyChanged(nameof(InvoiceNumber));
        OnPropertyChanged(nameof(ShowHoldNotePanel));
        OnPropertyChanged(nameof(ShowItemExecutivePanel));
        if (context.Messages.Count > 0) SetStatus(context.Messages[^1]);
        RequestEntryFocus();
    }

    private SetUpContext NewSetUpContext() =>
        new(_catalog, _store, _dialogs, _register, _setUpLayout) { BookingToBilling = LoadBooking };

    /// <summary>Pictorial Billing's Invoice Estimate tile (behaviour_map/21): Invoice Estimate Manager, the Set-Up Estimates list.</summary>
    private void OpenInvoiceEstimates()
    {
        var context = NewSetUpContext();
        _dialogs.ShowPage(new EstimateManagerView(context), "Invoice Estimate Manager");
        RequestEntryFocus();
    }

    /// <summary>
    /// Pictorial Billing's Print Invoice As Token: prints the invoice on screen as a token slip (big token number, items and
    /// quantities, no prices) for a kitchen or a queue; with an empty screen, the last invoice saved. The original's probe
    /// skipped this tile, so the slip's content is our own reading of the name.
    /// </summary>
    private void PrintInvoiceAsToken()
    {
        IReadOnlyList<InvoiceLine> lines;
        string number;
        string customer;
        if (HasLines) { lines = Lines.ToList(); number = InvoiceNumber; customer = Customer; }
        else if (_store.Invoices.LastOrDefault() is { } last) { lines = last.Lines; number = last.Number; customer = last.Customer; }
        else { Notify("There is no invoice to print as token."); return; }
        var token = number[number.TrimEnd("0123456789".ToCharArray()).Length..].TrimStart('0');
        if (PrintToken("TOKEN", token.Length == 0 ? number : token, lines, customer, number)) SetStatus($"Token printed for {number}.");
        RequestEntryFocus();
    }

    /// <summary>The token slip: a big title and number, the items and their quantities, no prices.</summary>
    private bool PrintToken(string title, string number, IReadOnlyList<InvoiceLine> lines, string customer, string? invoiceNumber = null)
    {
        var rows = lines.Select(l => (IReadOnlyList<string>)[l.Product.Name, DocumentPrint.Qty(l.Quantity)]).ToList();
        List<(string, string)> fields = [("Customer :", customer), ("Cash Register :", CashRegister)];
        if (invoiceNumber is not null) fields.Insert(0, ("Invoice No :", invoiceNumber));
        return _dialogs.PrintSlip(title, number, DateTime.Now, fields, new DocumentPrint.SlipTable(["Item Name", ">Qty"], rows),
            [("Quantity Total :", DocumentPrint.Qty(lines.Sum(l => l.Quantity)))], titleSize: 28);
    }

    private void ClearInvoice()
    {
        Lines.Clear();
        _removedItems = 0;
        _invoiceDiscount = null;
        _coupon = null;
        _editing = null;
        (_booking, _bookingEdit) = (null, false);
        (_numberChosen, _dateChosen) = (null, null);
        RaiseNumberAndDateChanged();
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
        var choice = _dialogs.Ask("Change Business Location Warning Message", InvoiceInProgressMessage, MessageKind.Plain, 2,
            "Hold Invoice", "Cancel Invoice", "Do Nothing");
        switch (choice)
        {
            case 0:
                HoldInvoice();
                return !HasLines; // still there when the hold note was cancelled or the save failed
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
        if (!Allowed("Estimate - Add")) return;
        if (RefusedWhileEditing()) return;
        if (!HasLines) { Notify("There is no invoice in progress."); return; }
        var print = caption.Contains("Print", StringComparison.OrdinalIgnoreCase);
        if (TrySave(() => CommitEstimate(print)) is not { } estimate) return;
        SetStatus($"Estimate {estimate.Number} saved: {estimate.Total:N2}." + (print ? " Printed." : ""));
        InvoiceSaved?.Invoke(this, EventArgs.Empty);
        RequestEntryFocus();
    }

    /// <summary>Saves the open bill as an estimate (no stock/cash), clears the bill, optionally prints.</summary>
    public SavedEstimate CommitEstimate(bool print)
    {
        var number = _store.PeekEstimateNumber(Location);
        var estimate = _store.EndOpenBill(() => _store.SaveEstimate(number, Lines, InvoiceDiscountAmount, Customer, _register, DateTime.Now,
            SalesExecutive, holdNote: HoldNote));
        ClearInvoice();
        if (print) _dialogs.PrintEstimate(estimate);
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
        if (_dialogs.SwitchUserLogin(_login, LoginName) is not { } login)
        {
            RequestEntryFocus();
            return;
        }
        ApplyLogin(login);
        _login.AfterSuccessfulLogin(null, login);
        SetStatus($"Switched user to {login}.");
        RequestEntryFocus();
    }

    private void ApplyLogin(string login)
    {
        LoginName = login;
        ApplyToolStrip(SavedToolStrip());   // each login keeps its own layout
        _setUpLayout.Load(_store.Settings.Get(SetUpLayout.SettingKey(login)));
        if (LoginService.AssociatedRegister(_store, login) is { } tied && tied != _register)
        {
            _register = tied;
            _numberChosen = null;
            OnPropertyChanged(nameof(Location));
            OnPropertyChanged(nameof(Register));
            OnPropertyChanged(nameof(StoreName));
            OnPropertyChanged(nameof(StoreAddress));
            OnPropertyChanged(nameof(StorePhone));
            OnPropertyChanged(nameof(CashRegister));
            OnPropertyChanged(nameof(InvoiceNumber));
        }
        CommandManager.InvalidateRequerySuggested();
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

    // ================= Unsaved bill =================

    private bool _keepPending;

    /// <summary>
    /// Stores the bill once the current action has finished changing it (a removed line and its counter, a price and its
    /// MRP), so one action is one write.
    /// </summary>
    private void KeepOpenBillSoon()
    {
        if (_keepPending) return;
        _keepPending = true;
        Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Background, KeepOpenBillNow);
    }

    public void KeepOpenBillNow()
    {
        _keepPending = false;
        try
        {
            _store.KeepOpenBill(HasLines
                ? ScreenBill()
                : null);
        }
        catch (InvalidOperationException ex) { SetError(ex.Message); }
    }

    /// <summary>Puts back the bill that was on the screen when SmartPOS was last closed or stopped.</summary>
    private void RestoreOpenBill()
    {
        OpenBill? bill;
        try { bill = _store.OpenBill; }
        catch (JsonException) { SetError("The unsaved bill could not be read, so it was not brought back."); return; }
        if (bill is null) return;
        // A booking canceled or invoiced in the meantime is no longer on the screen: its items stay as a new bill.
        _booking = bill.Booking is { } booked && _store.FindBooking(booked) is { } open && _store.IsOpenBooking(open) ? open : null;
        _bookingEdit = _booking is not null && bill.BookingEdit;
        PutOnScreen(bill);
        // An invoice deleted in the meantime is no longer edited: its items stay as a new bill.
        _editing = bill.Editing is { } edited ? _store.FindInvoice(edited) : null;
        // A number that was used in the meantime is dropped: the series gives the next one.
        _numberChosen = bill.Number is { } number && _store.FindInvoice(number) is null ? number : null;
        _dateChosen = bill.Date;
        RaiseNumberAndDateChanged();
    }

    // ================= Change tracking =================

    private void Lines_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.OldItems is not null)
            foreach (InvoiceLine line in e.OldItems) line.PropertyChanged -= Line_PropertyChanged;
        if (e.NewItems is not null)
            foreach (InvoiceLine line in e.NewItems)
            {
                line.PropertyChanged += Line_PropertyChanged;
                // Set-Up > Tax Management: this business location's own percent for the item's sales tax.
                line.TaxRateOverride ??= _store.LocationTaxRate(_register.Location.ShopName, line.Product.SalesTaxName);
            }
        if (e.Action == NotifyCollectionChangedAction.Reset)
            foreach (var line in Lines) line.PropertyChanged += Line_PropertyChanged;

        for (var i = 0; i < Lines.Count; i++) Lines[i].SerialNo = i + 1;
        OnPropertyChanged(nameof(HasLines));
        OnPropertyChanged(nameof(ShowHoldNotePanel));
        OnPropertyChanged(nameof(ShowItemExecutivePanel));
        if (!HasLines) HoldNote = ""; // the panel is gone, so the next bill must not get this note unseen
        RaiseTotalsChanged();
    }

    private void Line_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        KeepOpenBillSoon();
        if (e.PropertyName is nameof(InvoiceLine.LineTotal) or nameof(InvoiceLine.Quantity) or nameof(InvoiceLine.Discount))
            RaiseTotalsChanged();
    }

    private void RaiseTotalsChanged()
    {
        ApplyOffers();
        CommandManager.InvalidateRequerySuggested();
        OnPropertyChanged(nameof(LinesTotal));
        OnPropertyChanged(nameof(InvoiceDiscountAmount));
        OnPropertyChanged(nameof(Total));
        OnPropertyChanged(nameof(DiscountTotal));
        OnPropertyChanged(nameof(QuantityTotal));
        OnPropertyChanged(nameof(HasSpotDiscount));
        KeepOpenBillSoon();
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

    private void BarcodeNotFound(string barcode)
    {
        SetError($"Item with barcode \"{barcode}\" not found.");
        // Two lines, broken after the barcode, as in the live original (D2-363).
        if (_store.Settings.Flag("inv.warn_not_found")
            && _dialogs.Ask("Information", $"Item not found with barcode \"{barcode}\".\nDo you want to add this item ?",
                MessageKind.Question, 0, "Yes", "No") == 0)
        {
            if (!LoginService.CanOpenSetUp(_store, LoginName))
                _dialogs.Info("Error", "You do not have access to Set-Up.");
            else if (Allowed("Item - Add"))
            {
                var context = NewSetUpContext();
                if (_dialogs.AddItemForBarcode(context, barcode) is { } item)
                {
                    OnPropertyChanged(nameof(Products));
                    OnPropertyChanged(nameof(ProductCategories));
                    SetStatus($"Item {item.Name} ({item.Barcode}) created.");
                }
            }
        }
        SelectEntryTextRequested?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Unknown search code: status text always, plus the Information box when inv.warn_not_found is on.</summary>
    private void ItemNotFound(string message)
    {
        SetError(message);
        if (_store.Settings.Flag("inv.warn_not_found")) Notify(message);
        SelectEntryTextRequested?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Asks the window to select the text in the Barcode box, so the next scan replaces it.</summary>
    public event EventHandler? SelectEntryTextRequested;

    private void RequestEntryFocus() => EntryFocusRequested?.Invoke(this, EventArgs.Empty);
}
