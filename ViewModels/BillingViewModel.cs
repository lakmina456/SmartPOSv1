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
    private readonly StoreData _store;
    private readonly List<HeldInvoice> _heldInvoices = [];
    private readonly Dictionary<string, ToolStripButton> _toolButtons;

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
    private string _salesExecutive = "";
    private bool _showTaxDetails;
    private string _statusMessage = "";
    private bool _statusIsError;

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
        ShowOfferDetailsCommand = new RelayCommand(ShowOfferDetails);
        ShowQuantityTotalCommand = new RelayCommand(ShowQuantityTotal);
        ShowCashRegisterAmountCommand = new RelayCommand(ShowCashRegisterAmount);

        HoldInvoiceCommand = new RelayCommand(HoldInvoice);
        PickHeldInvoiceCommand = new RelayCommand(PickHeldInvoice);
        CancelInvoiceCommand = new RelayCommand(CancelInvoice);
        ExpressPayCommand = new RelayCommand(ExpressPay);
        ToggleTaxDetailsCommand = new RelayCommand(() => ShowTaxDetails = !ShowTaxDetails);

        CompositeSalesReturnCommand = new RelayCommand(OpenCompositeSalesReturn);
        CashTransferCommand = new RelayCommand(OpenCashTransfer);
        ChangeCashRegisterCommand = new RelayCommand(() => ChangeRegister(locationMode: false));
        ChangeBusinessLocationCommand = new RelayCommand(() => ChangeRegister(locationMode: true));
        SalesInvoiceManagerCommand = new RelayCommand(OpenSalesInvoiceManager);
        PictorialBillingCommand = new RelayCommand(() => _dialogs.ShowPictorialBilling(this));
        ManageToolStripCommand = new RelayCommand(ManageToolStrip);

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
    public string LoginName => "Admin";
    public string CashRegister => _register.Name;
    public string InvoiceNumber => $"{Location.DocumentPrefix}-I{_store.NextInvoiceNumber:00000}";
    public DateTime InvoiceDate => DateTime.Today;
    public IReadOnlyList<Product> Products => _catalog.All();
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

    public string TaxDetailsCaption => ShowTaxDetails ? "Hide Tax\nDetails" : "Show Tax\nDetails";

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
    public ICommand CashTransferCommand { get; }
    public ICommand ChangeCashRegisterCommand { get; }
    public ICommand ChangeBusinessLocationCommand { get; }
    public ICommand SalesInvoiceManagerCommand { get; }
    public ICommand PictorialBillingCommand { get; }
    public ICommand ManageToolStripCommand { get; }
    public ICommand BlockedWhileBillingCommand { get; }
    public ICommand NotBuiltCommand { get; }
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
            command = NotBuiltCommand;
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
                Key.F8 => (NotBuiltCommand, "Pay Now (F8) payment window"),
                Key.F10 => (CancelInvoiceCommand, null),
                Key.F11 => (NotBuiltCommand, "Estimate (F11)"),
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

    /// <summary>Adds an item picked in Pictorial Billing.</summary>
    public void AddPicturedProduct(Product product) => AddProduct(product);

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
        if (_dialogs.ShowCashRegisterAmount(_register)) ReportNotBuilt("Printing the cash register amount");
        RequestEntryFocus();
    }

    // ================= Cash registers and locations =================

    private void OpenCashTransfer()
    {
        var number = _store.PeekTransferNumber(Location);
        var transfer = _dialogs.CashTransfer(number, _register, _store.Locations);
        if (transfer is not null)
        {
            var from = _register;
            from.Cash -= transfer.Cash;
            transfer.To.Cash += transfer.Cash;
            foreach (var slip in transfer.Slips)
            {
                from.CardSlips.Remove(slip);
                slip.IsSelected = false;
                transfer.To.CardSlips.Add(slip);
            }
            var documentNo = _store.TakeTransferNumber(Location);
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
        var register = _dialogs.ChangeRegister(locationMode, _register, _store.Locations);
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
        _dialogs.ShowSalesInvoiceManager(_store.Invoices, _heldInvoices);
        RequestEntryFocus();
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
        yield return new("sales_return", "Sales Return", t + "06_sales_return.png", NotBuiltCommand, "Sales Return Manager");
        yield return new("receive_payment", "Receive Payments", t + "07_receive_payment.png", NotBuiltCommand, "Receive Payments");
        yield return new("change_price", "Change Item Price (F3)", t + "08_change_price.png", When(ChangePriceCommand, () => HasLines));
        yield return new("business_location", "Change Business Location", t + "09_business_location.png", ChangeBusinessLocationCommand);
        yield return new("purchase_price", "Show Purchase Price", t + "10_purchase_price.png", When(ShowPurchasePriceCommand, () => HasLines));
        yield return new("spot_discount", "Add Spot Discount", t + "11_spot_discount.png", When(AddSpotDiscountCommand, () => HasLines));
        yield return new("cancel_spot", "Cancel Spot Discount", t + "12_cancel_spot.png", When(CancelSpotDiscountCommand, () => HasSpotDiscount));
        yield return new("pictorial", "Pictorial Billing", t + "13_pictorial_billing.png", PictorialBillingCommand);
        yield return new("switch_user", "Switch User", t + "14_switch_user.png", BlockedWhileBillingCommand, "Switch User");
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
        // TODO: print the receipt once printing exists. Invoices are kept in memory for this session.
        var invoice = _store.SaveInvoice(InvoiceNumber, Lines, InvoiceDiscountAmount, Customer, _register, "Cash", DateTime.Now);
        OnPropertyChanged(nameof(InvoiceNumber));
        ClearInvoice();
        SetStatus($"Invoice {invoice.Number} saved: {invoice.Total:N2} cash.");
        InvoiceSaved?.Invoke(this, EventArgs.Empty);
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
