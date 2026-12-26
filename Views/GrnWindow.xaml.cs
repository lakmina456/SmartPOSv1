using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using Microsoft.Win32;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>How the GRN window opens.</summary>
public enum GrnWindowMode
{
    /// <summary>A new GRN (or a clone of one, when a GRN is passed).</summary>
    New,
    /// <summary>A held or draft GRN, carried on; it keeps its number.</summary>
    Continue,
    /// <summary>A saved GRN, changed: its old stock and cash payment are taken back, then it is saved again with the same number.</summary>
    Edit,
    /// <summary>Read only; Clone starts a new GRN from it.</summary>
    View,
}

/// <summary>
/// New GRN (08_GRN_Purchase/0062 empty, 0063 item added by barcode, 0065 ready to save). Items come in by barcode,
/// item name or search code; Qty, unit price, item discount, effective rate, sales price and MRP are typed in the grid.
/// The supplier comes from Supplier Management (0064). Save adds the stock, records the purchase price and the new
/// sales price / MRP on each item, and, with Pay In Cash ticked, pays the grand total from a cash register picked in
/// Manage Cash Register (0066). Hold and Save In Draft keep the entry without touching stock.
/// Keys: F8 save, F5 save and print, Ctrl+S save in draft, F2 create new item, Delete remove the selected item, Esc close.
/// </summary>
public partial class GrnWindow : DialogBase
{
    private static readonly string[] StandardMessages =
    [
        "All items received in good condition.",
        "Short supply: balance items to follow.",
        "Damaged items returned to the supplier.",
        "Received against the supplier's invoice; prices checked.",
    ];

    private readonly SetUpContext _context;
    private readonly ObservableCollection<GrnLine> _lines = [];
    private readonly DispatcherTimer _autoSave = new() { Interval = TimeSpan.FromMinutes(2) };
    private readonly DateTime _openedAt = DateTime.Now;

    private Grn? _original;
    private GrnWindowMode _mode;
    private string _number = "";
    private BusinessLocation _location = null!;
    private string _warehouse = "";
    private Supplier? _supplier;
    private DateTime _date;
    private bool _dateChanged;
    private decimal _invoiceDiscountAmount; // a discount on the total after tax (Discount On Total Before Tax not ticked)
    private decimal _charges;
    private decimal _paymentDiscount;
    private bool _chargesSeparate;
    private decimal _roundOff;
    private decimal _advanceUsed;
    private bool _dirty;
    private bool _saved;

    public GrnWindow(SetUpContext context, Grn? grn, GrnWindowMode mode)
    {
        InitializeComponent();
        _context = context;
        LineGrid.ItemsSource = _lines;
        _lines.CollectionChanged += Lines_CollectionChanged;
        _autoSave.Tick += AutoSave_Tick;
        PreviewKeyDown += Window_PreviewKeyDown;
        Load(grn, mode);
        Loaded += (_, _) => { if (_mode != GrnWindowMode.View) BarcodeBox.Focus(); else LineGrid.Focus(); };
    }

    /// <summary>The GRN as saved, held or drafted; null when the window was closed without saving.</summary>
    public Grn? SavedGrn { get; private set; }

    private StoreData Store => _context.Store;
    private ProductCatalog Catalog => _context.Catalog;
    private GrnLine? SelectedLine => LineGrid.SelectedItem as GrnLine;

    // ================= Loading =================

    private void Load(Grn? grn, GrnWindowMode mode)
    {
        _mode = mode;
        _original = mode is GrnWindowMode.Continue or GrnWindowMode.Edit or GrnWindowMode.View ? grn : null;
        _dateChanged = false;
        if (grn is null)
        {
            _location = _context.Register.Location;
            _warehouse = _location.ShopName;
            _supplier = null;
            _date = DateTime.Now;
            SetLines([]);
            InvoiceNumberBox.Text = "";
            InvoiceDatePicker.SelectedDate = null;
            ReceivedPicker.SelectedDate = DateTime.Today;
            TermsBox.Text = "";
            EmployeeBox.Text = "";
            NoteBox.Text = "";
            _invoiceDiscountAmount = _charges = _roundOff = _advanceUsed = _paymentDiscount = 0;
            CashCheck.IsChecked = false;
        }
        else
        {
            var clone = mode == GrnWindowMode.New;
            _location = Store.LocationNamed(grn.BusinessLocation);
            _warehouse = grn.Warehouse.Length > 0 ? grn.Warehouse : _location.ShopName;
            _supplier = grn.Supplier;
            _date = clone ? DateTime.Now : grn.Date;
            // Lines are copies: nothing on the listed GRN changes until it is saved again. A clone takes today's catalog item.
            SetLines(grn.Lines.Select(l =>
            {
                var copy = l.Copy();
                if (clone && Catalog.FindByCode(l.Product.Code) is { } current) copy.Product = current;
                return copy;
            }));
            InvoiceNumberBox.Text = clone ? "" : grn.SupplierInvoiceNumber;
            InvoiceDatePicker.SelectedDate = clone ? null : grn.SupplierInvoiceDate;
            ReceivedPicker.SelectedDate = clone ? DateTime.Today : grn.ReceivedOn.Date;
            TermsBox.Text = grn.PaymentTermsDays.ToString(CultureInfo.CurrentCulture);
            EmployeeBox.Text = grn.ReceivingEmployee;
            NoteBox.Text = clone ? "" : grn.Note;
            _invoiceDiscountAmount = grn.InvoiceDiscountAmount;
            _charges = grn.AdditionalCharges;
            _paymentDiscount = grn.PaymentDiscount;
            ChargesSupplierCheck.IsChecked = grn.ChargesToSupplier;
            _roundOff = clone ? 0 : grn.RoundOff;
            _advanceUsed = clone ? 0 : grn.SupplierAdvanceUsed;
            CashCheck.IsChecked = grn.IsPaymentByCash;
            ChargesCheck.IsChecked = grn.Lines.Any(l => l.ChargesSharePerUnit != 0);
            BeforeTaxCheck.IsChecked = grn.Lines.Any(l => l.InvoiceDiscountPercent > 0);
        }
        _number = _original?.Number ?? Store.PeekGrnNumber(_location);

        LocationBox.Text = _location.ShopName;
        WarehouseBox.Text = _warehouse;
        SupplierBox.Text = _supplier?.Name ?? "";
        ChargesBox.Text = _charges.ToString("0.00", CultureInfo.CurrentCulture);
        // A saved GRN keeps the way it was saved.
        _chargesSeparate = _original is not { Status: GrnStatus.Saved } || _original.ChargesSeparate;
        var canApply = _chargesSeparate && (Store.Settings.GrnChargesToSupplier || _original?.ChargesToSupplier == true);
        ChargesSupplierCheck.Visibility = CreditText.Visibility = canApply ? Visibility.Visible : Visibility.Collapsed;
        if (!canApply) ChargesSupplierCheck.IsChecked = false;
        // A GRN that already has the discount keeps showing it after the setting is turned off.
        PaymentDiscountLink.Visibility = PaymentDiscountBox.Visibility =
            Store.Settings.GrnDiscountNoEffect || _paymentDiscount != 0 ? Visibility.Visible : Visibility.Collapsed;
        ShowNumberAndDate();
        ApplyMode();
        UpdateTotals();
        _dirty = false;
    }

    private void ApplyMode()
    {
        var view = _mode == GrnWindowMode.View;
        Title = _mode switch
        {
            GrnWindowMode.View => "View GRN",
            GrnWindowMode.Edit => "Edit GRN",
            _ => "New GRN",
        };
        // The fields that are always greyed in the reference stay greyed.
        LocationBox.IsEnabled = BarcodeBox.IsEnabled = ItemNameBox.IsEnabled = SearchCodeBox.IsEnabled = !view;
        InvoiceNumberBox.IsEnabled = InvoiceDatePicker.IsEnabled = ReceivedPicker.IsEnabled = !view;
        SupplierBox.IsEnabled = TermsBox.IsEnabled = WarehouseBox.IsEnabled = !view;
        LocationLookup.IsEnabled = ItemNameLookup.IsEnabled = SearchCodeLookup.IsEnabled = !view;
        SupplierLookup.IsEnabled = WarehouseLookup.IsEnabled = PoCheck.IsEnabled = !view;
        // A held, draft or saved GRN keeps its location (and so its number).
        LocationLookup.IsEnabled &= _original is null;
        DateLink.IsEnabled = !view;
        AutoSaveCheck.IsEnabled = _mode is GrnWindowMode.New or GrnWindowMode.Continue;
        if (!AutoSaveCheck.IsEnabled) { AutoSaveCheck.IsChecked = false; _autoSave.Stop(); }
        KeepFocusCheck.IsEnabled = !view;

        LineGrid.IsReadOnly = view;
        RemoveTile.IsEnabled = CreateItemTile.IsEnabled = RenumberTile.IsEnabled = !view;
        MarkupTile.IsEnabled = DiscountAllTile.IsEnabled = SalesPriceAllTile.IsEnabled = ChangeTaxTile.IsEnabled = !view;
        PickHeldTile.IsEnabled = _mode == GrnWindowMode.New && Store.Grns.Any(g => g.Status is GrnStatus.Held or GrnStatus.Draft);

        EmployeeBox.IsEnabled = EmployeeLookup.IsEnabled = NoteBox.IsEnabled = PickMessageButton.IsEnabled = !view;
        foreach (var child in TotalsPanel.Children.OfType<Control>()) child.IsEnabled = !view;
        FlatBox.IsEnabled = !view && FlatRadio.IsChecked == true;
        PercentBox.IsEnabled = !view && PercentRadio.IsChecked == true;
        CloneButton.IsEnabled = view;
        HoldButton.IsEnabled = DraftButton.IsEnabled = _mode is GrnWindowMode.New or GrnWindowMode.Continue;
        SaveButton.IsEnabled = SavePrintButton.IsEnabled = !view;
        CancelButton.IsEnabled = true;
        CancelButton.Content = view ? "Close" : "Cancel";
    }

    private void ShowNumberAndDate()
    {
        NumberLink.Content = _number;
        DateLink.Content = _date.ToString("dd/MM/yyyy", CultureInfo.CurrentCulture);
    }

    private void SetLines(IEnumerable<GrnLine> lines)
    {
        foreach (var line in _lines) line.PropertyChanged -= Line_PropertyChanged;
        _lines.Clear();
        foreach (var line in lines) _lines.Add(line);
        Renumber();
    }

    private void Lines_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.OldItems is not null) foreach (GrnLine line in e.OldItems) line.PropertyChanged -= Line_PropertyChanged;
        if (e.NewItems is not null) foreach (GrnLine line in e.NewItems) line.PropertyChanged += Line_PropertyChanged;
        _dirty = true;
        UpdateTotals();
    }

    private void Line_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(GrnLine.SerialNo)) return;
        _dirty = true;
        UpdateTotals();
    }

    private void Renumber()
    {
        for (var i = 0; i < _lines.Count; i++) _lines[i].SerialNo = i + 1;
    }

    // ================= Totals =================

    private static decimal R(decimal value) => GrnLine.Round(value);

    /// <summary>Line amount after the item discount and before the invoice discount and tax.</summary>
    private static decimal Gross(GrnLine line) => line.UnitPriceBeforeTax * line.Quantity * (1 - line.ItemDiscountPercent / 100m);

    private decimal SubTotal => _lines.Sum(l => l.SubTotalAfterTax);
    private decimal TotalAmount => SubTotal - _invoiceDiscountAmount + (_chargesSeparate ? 0 : _charges) + _roundOff;
    private decimal GrandTotal => TotalAmount - _paymentDiscount - _advanceUsed;
    private decimal Payable => GrandTotal + (_chargesSeparate && ChargesSupplierCheck.IsChecked == true ? _charges : 0);

    /// <summary>Supplier advance that can be used: an edited GRN gets back the advance it used before.</summary>
    private decimal AvailableAdvance =>
        _supplier is null ? 0
        : _supplier.AdvanceAmount + (_mode == GrnWindowMode.Edit && _original?.Supplier == _supplier ? _original.SupplierAdvanceUsed : 0);

    private void UpdateTotals()
    {
        if (!IsInitialized || GrandTotalBox is null) return;
        var subBefore = _lines.Sum(l => l.SubTotalBeforeTax);
        var tax = _lines.Sum(l => l.TotalTax);
        var beforeTaxDiscount = R(_lines.Sum(l => Gross(l)) - subBefore);
        _advanceUsed = Math.Max(0, Math.Min(_advanceUsed, Math.Min(AvailableAdvance, Math.Max(0, TotalAmount - _paymentDiscount))));

        SubTotalBeforeTaxBox.Text = Format(subBefore);
        TotalTaxBox.Text = Format(tax);
        SubTotalBox.Text = Format(SubTotal);
        if (!RoundOffBox.IsKeyboardFocusWithin) RoundOffBox.Text = Format(_roundOff);
        TotalAmountBox.Text = Format(TotalAmount);
        if (!AdvanceUsedBox.IsKeyboardFocusWithin) AdvanceUsedBox.Text = _advanceUsed == 0 ? "" : Format(_advanceUsed);
        if (!PaymentDiscountBox.IsKeyboardFocusWithin) PaymentDiscountBox.Text = Format(_paymentDiscount);
        GrandTotalBox.Text = Format(GrandTotal);
        CreditText.Text = $"Total Credit Amount To Supplier : {Format(Payable)}";
        DiscountAmountText.Text = Format(beforeTaxDiscount + _invoiceDiscountAmount);
        AdvanceText.Text = Format(_supplier?.AdvanceAmount ?? 0);
        PackagesText.Text = Format(_lines.Sum(l => l.Quantity));
    }

    /// <summary>Shares Additional Charges over the items' effective rate per unit, by value, when ticked.</summary>
    private void ShareCharges()
    {
        var share = ChargesCheck.IsChecked == true && _charges != 0;
        var total = _lines.Sum(l => l.SubTotalAfterTax);
        foreach (var line in _lines)
            line.ChargesSharePerUnit = share && total > 0 && line.Quantity > 0
                ? R(_charges * line.SubTotalAfterTax / total / line.Quantity)
                : 0;
    }

    // ================= Adding items =================

    private void AddItem(Product product, decimal quantity = 1)
    {
        var line = _lines.FirstOrDefault(l => l.Product.Code == product.Code);
        if (line is not null) line.Quantity += quantity;
        else
        {
            line = new GrnLine(product, quantity);
            _lines.Add(line);
            Renumber();
        }
        ShareCharges();
        LineGrid.SelectedItem = line;
        LineGrid.ScrollIntoView(line);
        if (KeepFocusCheck.IsChecked == true)
            Dispatcher.BeginInvoke(DispatcherPriority.Input, () =>
            {
                LineGrid.Focus();
                LineGrid.CurrentCell = new DataGridCellInfo(line, QtyColumn);
                LineGrid.BeginEdit();
            });
        else BarcodeBox.Focus();
    }

    private void BarcodeBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        e.Handled = true;
        var text = BarcodeBox.Text.Trim();
        if (text.Length == 0) return;
        if ((Catalog.FindByBarcode(text) ?? Catalog.FindByCode(text)) is not { } product)
        {
            MessageWindow.ShowWarning(this, "GRN", $"No item has the barcode \"{text}\".");
            BarcodeBox.SelectAll();
            return;
        }
        BarcodeBox.Text = "";
        AddItem(product);
    }

    private void ItemNameBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        e.Handled = true;
        var text = ItemNameBox.Text.Trim();
        if (text.Length == 0) return;
        AddFromMatches(Catalog.AllForManager().Where(p => p.Name.Contains(text, StringComparison.OrdinalIgnoreCase)).ToList(),
            $"No item name has \"{text}\" in it.", ItemNameBox);
    }

    private void SearchCodeBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        e.Handled = true;
        var text = SearchCodeBox.Text.Trim();
        if (text.Length == 0) return;
        AddFromMatches(Catalog.AllForManager().Where(p => p.SearchCode.Contains(text, StringComparison.OrdinalIgnoreCase)).ToList(),
            $"No item has the search code \"{text}\".", SearchCodeBox);
    }

    /// <summary>Print Barcode Labels: the sticker sheet form of Barcode Printing with this GRN's items, one sticker per unit received.</summary>
    private void PrintBarcodes_Click(object sender, RoutedEventArgs e)
    {
        var items = _lines.Where(l => l.TotalQuantity > 0).Select(l => (l.Product, l.TotalQuantity)).ToList();
        if (items.Count == 0)
        {
            MessageWindow.ShowInfo(this, Title, "Add an item to print its barcode labels.");
            return;
        }
        StickerSheetWindow.OpenForItems(this, _context.Store, items, _context.Register);
    }

    private void ItemName_Click(object sender, RoutedEventArgs e) =>
        AddFromMatches(Catalog.AllForManager(), "There are no items.", ItemNameBox, alwaysPick: true);

    private void SearchCode_Click(object sender, RoutedEventArgs e) =>
        AddFromMatches(Catalog.AllForManager().Where(p => p.SearchCode.Length > 0).ToList(), "No item has a search code.", SearchCodeBox, alwaysPick: true);

    /// <summary>One match is added at once; several open a picker.</summary>
    private void AddFromMatches(IReadOnlyList<Product> matches, string none, TextBox box, bool alwaysPick = false)
    {
        if (matches.Count == 0)
        {
            MessageWindow.ShowWarning(this, "GRN", none);
            box.SelectAll();
            return;
        }
        var product = matches.Count == 1 && !alwaysPick ? matches[0] : PickItem(matches);
        if (product is null) return;
        box.Text = "";
        AddItem(product);
    }

    private Product? PickItem(IReadOnlyList<Product> items)
    {
        var picker = new PickerWindow("Select Item",
        [
            new ReportColumn("Item Name", "Name", 230), new ReportColumn("Barcode", "Barcode", 90),
            new ReportColumn("Search Code", "SearchCode", 90), new ReportColumn("Stock", "Stock", 60, true, "0.###"),
            new ReportColumn("Last Purchase Price", "LastPurchasePrice", 110, true, "N2"),
        ], items.ToList(), o => ((Product)o).Code, null) { Owner = this };
        return picker.ShowDialog() == true && picker.SelectedName is { } code ? Catalog.FindByCode(code) : null;
    }

    // ================= Header =================

    private void Location_Click(object sender, RoutedEventArgs e)
    {
        var name = PickLocation("Select Business Location", _location.ShopName);
        if (name is null || name == _location.ShopName) return;
        var oldName = _location.ShopName;
        _location = Store.LocationNamed(name);
        LocationBox.Text = _location.ShopName;
        if (_warehouse == oldName) WarehouseBox.Text = _warehouse = _location.ShopName;
        if (_original is null) _number = Store.PeekGrnNumber(_location);
        ShowNumberAndDate();
    }

    private void Warehouse_Click(object sender, RoutedEventArgs e)
    {
        // Goods are received into a stock warehouse of the GRN's location (09_Stock/0076 picker layout).
        var picker = new WarehousePickerWindow(Store, w => !w.IsUsedForStockCorrection && w.Location == _location, _warehouse) { Owner = this };
        if (picker.ShowDialog() == true && picker.Selected is { } warehouse) WarehouseBox.Text = _warehouse = warehouse.Name;
    }

    private string? PickLocation(string title, string current)
    {
        var picker = new PickerWindow(title, [new ReportColumn("Name", "ShopName", 260), new ReportColumn("Document Prefix", "DocumentPrefix", 110)],
            Store.Locations.ToList(), o => ((BusinessLocation)o).ShopName, current) { Owner = this };
        return picker.ShowDialog() == true ? picker.SelectedName : null;
    }

    private void Number_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(this, "GRN Number", _original is null
            ? $"{_number} is the next GRN number of {_location.ShopName}. It is taken when the GRN is saved, held or drafted."
            : $"This GRN keeps the number {_number}.");

    private void Date_Click(object sender, RoutedEventArgs e)
    {
        var prompt = new TextPromptWindow("GRN Date", "Date (dd/MM/yyyy)", _date.ToString("dd/MM/yyyy", CultureInfo.CurrentCulture)) { Owner = this };
        if (prompt.ShowDialog() != true) return;
        if (!DateTime.TryParseExact(prompt.Value, ["dd/MM/yyyy", "d/M/yyyy"], CultureInfo.CurrentCulture, DateTimeStyles.None, out var date))
        {
            MessageWindow.ShowWarning(this, "GRN Date", "Type the date as dd/MM/yyyy.");
            return;
        }
        if (date.Date > DateTime.Today)
        {
            MessageWindow.ShowWarning(this, "GRN Date", "The GRN date cannot be in the future.");
            return;
        }
        if (!Access.AllowsDate(this, Store, date)) return;
        _date = date.Date + _date.TimeOfDay;
        _dateChanged = true;
        _dirty = true;
        ShowNumberAndDate();
    }

    private void PoCheck_Click(object sender, RoutedEventArgs e)
    {
        PoCheck.IsChecked = false;
        MessageWindow.ShowInfo(this, "GRN", "Receiving items with an existing purchase order is not built yet.");
    }

    private void Supplier_Click(object sender, RoutedEventArgs e)
    {
        var picker = new SupplierManagerWindow(Store, isPicker: true, _supplier?.Name ?? SupplierBox.Text.Trim()) { Owner = this };
        if (picker.ShowDialog() == true && picker.SelectedSupplier is { } supplier) SetSupplier(supplier);
    }

    private void SupplierBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        e.Handled = true;
        var text = SupplierBox.Text.Trim();
        if (text.Length == 0) return;
        if (FindSupplier(text) is { } supplier) SetSupplier(supplier);
        else Supplier_Click(sender, e);
    }

    private void SupplierBox_LostFocus(object sender, RoutedEventArgs e)
    {
        var text = SupplierBox.Text.Trim();
        if (_supplier is not null && text == _supplier.Name) return;
        if (text.Length == 0) SetSupplier(null);
        else if (FindSupplier(text) is { } supplier) SetSupplier(supplier);
    }

    /// <summary>An active supplier whose name, code or search code is the text, or the only one whose name has it.</summary>
    private Supplier? FindSupplier(string text)
    {
        var active = Store.Suppliers.Where(s => s.IsActive).ToList();
        var exact = active.FirstOrDefault(s => string.Equals(s.Name, text, StringComparison.OrdinalIgnoreCase) ||
                                                string.Equals(s.Code, text, StringComparison.OrdinalIgnoreCase) ||
                                                string.Equals(s.SearchCode, text, StringComparison.OrdinalIgnoreCase));
        if (exact is not null) return exact;
        var partial = active.Where(s => s.Name.Contains(text, StringComparison.OrdinalIgnoreCase)).ToList();
        return partial.Count == 1 ? partial[0] : null;
    }

    private void SetSupplier(Supplier? supplier)
    {
        var changed = supplier != _supplier;
        _supplier = supplier;
        SupplierBox.Text = supplier?.Name ?? "";
        if (changed && supplier is not null) TermsBox.Text = supplier.PaymentTermsDays.ToString(CultureInfo.CurrentCulture);
        if (changed) _advanceUsed = 0;
        _dirty = true;
        UpdateTotals();
    }

    private void AutoSave_Click(object sender, RoutedEventArgs e)
    {
        if (AutoSaveCheck.IsChecked == true) _autoSave.Start();
        else _autoSave.Stop();
    }

    /// <summary>Every 2 minutes, while ticked: the entry is kept as a draft GRN (it keeps its number from then on).</summary>
    private void AutoSave_Tick(object? sender, EventArgs e)
    {
        if (_lines.Count == 0 || !_dirty || _mode is not (GrnWindowMode.New or GrnWindowMode.Continue)) return;
        if (LineGrid.IsKeyboardFocusWithin) LineGrid.CommitEdit(DataGridEditingUnit.Row, true);
        try
        {
            var saved = Store.SaveGrn(Build(GrnStatus.Draft), Catalog, null);
            _original = saved;
            _number = saved.Number;
            _mode = GrnWindowMode.Continue;
            LocationLookup.IsEnabled = false;
            ShowNumberAndDate();
            _dirty = false;
            SavedGrn = saved;
        }
        catch (InvalidOperationException ex)
        {
            AutoSaveCheck.IsChecked = false;
            _autoSave.Stop();
            MessageWindow.ShowWarning(this, "Auto Save", ex.Message);
        }
    }

    private void Images_Click(object sender, RoutedEventArgs e) =>
        ImageColumn.Visibility = ImagesCheck.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;

    // ================= Grid =================

    private void LineGrid_BeginningEdit(object? sender, DataGridBeginningEditEventArgs e)
    {
        if (_mode == GrnWindowMode.View) e.Cancel = true;
    }

    private void LineGrid_CellEditEnding(object? sender, DataGridCellEditEndingEventArgs e)
    {
        if (e.EditAction != DataGridEditAction.Commit) return;
        // Charges are shared by value, so they follow a changed quantity or price once the edit is in.
        Dispatcher.BeginInvoke(DispatcherPriority.Background, ShareCharges);
    }

    private void LineGrid_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        var editing = e.OriginalSource is TextBox;
        if (e.Key == Key.Enter && editing)
        {
            // Enter puts the typed value in and goes back to the barcode box, ready for the next item.
            LineGrid.CommitEdit(DataGridEditingUnit.Cell, true);
            LineGrid.CommitEdit(DataGridEditingUnit.Row, true);
            BarcodeBox.Focus();
            e.Handled = true;
        }
        else if (e.Key == Key.Delete && !editing && _mode != GrnWindowMode.View)
        {
            RemoveItem_Click(sender, e);
            e.Handled = true;
        }
    }

    /// <summary>Double-click on Tax Name picks another tax in the Tax Manager (0056).</summary>
    private void LineGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (_mode == GrnWindowMode.View || SelectedLine is not { } line || LineGrid.CurrentColumn != TaxColumn) return;
        var picker = new TaxManagerWindow(Store, true, line.TaxName) { Owner = this };
        if (picker.ShowDialog() != true || picker.SelectedTax is not { } tax) return;
        SetTax(line, tax);
        ShareCharges();
    }

    private static void SetTax(GrnLine line, TaxDefinition tax)
    {
        line.TaxRate = tax.Percent;
        line.TaxLabel = TaxCatalog.NameOf(tax.Percent) == tax.Name ? null : tax.Name;
    }

    /// <summary>Change Purchase Tax (tutorial D134 step 2.3): a tax for the selected items or the complete GRN.</summary>
    private void ChangeTax_Click(object sender, RoutedEventArgs e)
    {
        if (_lines.Count == 0)
        {
            MessageWindow.ShowInfo(this, "Change Purchase Tax", "Add an item first.");
            return;
        }
        LineGrid.CommitEdit(DataGridEditingUnit.Row, true);
        var selected = LineGrid.SelectedItems.OfType<GrnLine>().ToList();
        var picker = new TaxManagerWindow(Store, true, applyTo: "GRN") { Owner = this };
        if (picker.ShowDialog() != true || picker.InvoiceChoice is not { } choice) return;
        foreach (var line in choice.WholeInvoice ? _lines.ToList() : selected) SetTax(line, choice.Tax);
        ShareCharges();
    }

    // ================= Tool bar =================

    private void RemoveItem_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedLine is not { } line)
        {
            MessageWindow.ShowInfo(this, "Remove Item", "Select the item to remove.");
            return;
        }
        var index = _lines.IndexOf(line);
        _lines.Remove(line);
        Renumber();
        ShareCharges();
        if (_lines.Count > 0) LineGrid.SelectedItem = _lines[Math.Min(index, _lines.Count - 1)];
        BarcodeBox.Focus();
    }

    private void PickHeld_Click(object sender, RoutedEventArgs e)
    {
        var held = Store.Grns.Where(g => g.Status is GrnStatus.Held or GrnStatus.Draft).OrderByDescending(g => g.Date).ToList();
        if (held.Count == 0)
        {
            MessageWindow.ShowInfo(this, "Pick Held GRN", "There are no held or draft GRNs.");
            return;
        }
        if (_lines.Count > 0 && !MessageWindow.Confirm(this, "Pick Held GRN", "The items entered here are replaced by the held GRN. Carry on?")) return;
        var picker = new PickerWindow("Pick Held GRN",
        [
            new ReportColumn("GRN Number", "Number", 110), new ReportColumn("Date", "Date", 120, Format: "dd/MM/yyyy hh:mm tt"),
            new ReportColumn("Status", "StatusText", 60), new ReportColumn("Supplier Name", "SupplierName", 160),
            new ReportColumn("Sub Total", "SubTotal", 90, true, "N2"),
        ], held, o => ((Grn)o).Number, null) { Owner = this };
        if (picker.ShowDialog() != true || held.FirstOrDefault(g => g.Number == picker.SelectedName) is not { } grn) return;
        Load(grn, GrnWindowMode.Continue);
        BarcodeBox.Focus();
    }

    private void PriceHistory_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedLine is not { } line)
        {
            MessageWindow.ShowInfo(this, "Purchase Price History", "Select an item first.");
            return;
        }
        var code = line.Product.Code;
        var rows = Store.Grns.Where(g => g.Status == GrnStatus.Saved)
            .SelectMany(g => g.Lines.Where(l => l.Product.Code == code).Select(l => new
            {
                g.Date, GrnNumber = g.Number, Supplier = g.SupplierName, l.Quantity, l.MeasuringUnit,
                PriceBeforeTax = l.UnitPriceBeforeTax, PriceAfterTax = l.UnitPriceAfterTax, l.EffectiveRate,
            }))
            .OrderByDescending(r => r.Date).ToList();
        new ListReportWindow("Purchase Price History", $"{line.ItemName}: last purchase price {line.Product.LastPurchasePrice:N2}",
        [
            new ReportColumn("Date", "Date", 120, Format: "dd/MM/yyyy HH:mm"), new ReportColumn("GRN Number", "GrnNumber", 110),
            new ReportColumn("Supplier Name", "Supplier", 170), new ReportColumn("Qty", "Quantity", 60, true, "0.###"),
            new ReportColumn("Measuring Unit", "MeasuringUnit", 90), new ReportColumn("Unit Price Before Tax", "PriceBeforeTax", 120, true, "N2"),
            new ReportColumn("Unit Price After Tax", "PriceAfterTax", 120, true, "N2"), new ReportColumn("Effective Rate", "EffectiveRate", 100, true, "N2"),
        ], rows) { Owner = this }.ShowDialog();
    }

    private void Renumber_Click(object sender, RoutedEventArgs e)
    {
        if (_lines.Count < 2) return;
        var selected = SelectedLine;
        SetLines(_lines.OrderBy(l => l.ItemName, StringComparer.OrdinalIgnoreCase).ToList());
        LineGrid.SelectedItem = selected;
    }

    private void ShowStock_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedLine is not { } line)
        {
            MessageWindow.ShowInfo(this, "Show Stock", "Select an item first.");
            return;
        }
        var item = Catalog.FindByCode(line.Product.Code) ?? line.Product;
        new StockDetailsWindow(item, _warehouse, Store, includeNotForSale: true) { Owner = this }.ShowDialog();
    }

    /// <summary>Create New Item: the item form (0054); each item created is added to the GRN.</summary>
    private void CreateItem_Click(object sender, RoutedEventArgs e)
    {
        if (_mode == GrnWindowMode.View) return;
        var form = new ItemFormWindow(_context, null, ItemFormMode.Add) { Owner = this };
        form.ShowDialog();
        foreach (var item in form.Saved) AddItem(Catalog.FindByCode(item.Code) ?? item);
        if (form.Saved.Count > 0) _context.Messages.Add($"{form.Saved.Count} item(s) added from the GRN.");
    }

    private void Markup_Click(object sender, RoutedEventArgs e)
    {
        if (_lines.Count == 0) return;
        if (AskPercent("Set Sales Price By Markup", "Markup percent on each item's effective cost (before tax)") is not { } markup) return;
        foreach (var line in _lines)
        {
            var cost = line.Quantity == 0 ? line.UnitPriceBeforeTax : line.SubTotalBeforeTax / line.Quantity;
            var before = cost * (1 + markup / 100m);
            line.SalesPrice = R(line.Product.PriceIncludesTax ? before * (1 + line.Product.TaxRate / 100m) : before);
            if (line.Mrp < line.SalesPrice) line.Mrp = line.SalesPrice;
        }
    }

    private void DiscountAll_Click(object sender, RoutedEventArgs e)
    {
        if (_lines.Count == 0) return;
        if (AskPercent("Apply Item Discount To All Items", "Item level discount percent") is not { } percent) return;
        foreach (var line in _lines) line.ItemDiscountPercent = percent;
        ShareCharges();
    }

    private void SalesPriceAll_Click(object sender, RoutedEventArgs e)
    {
        if (_lines.Count == 0) return;
        if (!MessageWindow.Confirm(this, "Sales Price", "Set the sales price of every item to its MRP?")) return;
        foreach (var line in _lines.Where(l => l.Mrp > 0)) line.SalesPrice = line.Mrp;
    }

    private decimal? AskPercent(string title, string label)
    {
        var prompt = new TextPromptWindow(title, label, "0", numeric: true) { Owner = this };
        if (prompt.ShowDialog() != true) return null;
        var max = title.Contains("Discount") ? 100m : 1000m;
        if (TryParseAmount(prompt.Value, out var value) && value >= 0 && value <= max) return value;
        MessageWindow.ShowWarning(this, title, "Enter a valid percent.");
        return null;
    }

    // ================= Bottom panel =================

    private void Packages_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(this, "Number of Packages", "The number of packages is the total received quantity of the items on this GRN.");

    private void Employee_Click(object sender, RoutedEventArgs e)
    {
        var picker = new PickerWindow("Receiving Employee", [new ReportColumn("Employee Name", "Name", 220)],
            Store.EmployeeNames.Select(n => new NameRow(n)).ToList(), o => ((NameRow)o).Name, EmployeeBox.Text.Trim()) { Owner = this };
        if (picker.ShowDialog() == true && picker.SelectedName is { } name) EmployeeBox.Text = name;
    }

    private void PickMessage_Click(object sender, RoutedEventArgs e)
    {
        var picker = new PickerWindow("Pick Message", [new ReportColumn("Message", "Name", 330)],
            StandardMessages.Select(m => new NameRow(m)).ToList(), o => ((NameRow)o).Name, null) { Owner = this };
        if (picker.ShowDialog() != true || picker.SelectedName is not { } message) return;
        NoteBox.Text = NoteBox.Text.Trim().Length == 0 ? message : NoteBox.Text.TrimEnd() + Environment.NewLine + message;
    }

    private void Discount_Changed(object sender, RoutedEventArgs e)
    {
        PercentBox.IsEnabled = PercentRadio.IsChecked == true;
        FlatBox.IsEnabled = FlatRadio.IsChecked == true;
    }

    /// <summary>
    /// Discount On Total Before Tax ticked: the discount is shared over the items as Invoice Level Discount Percent.
    /// Not ticked: it comes off the total after tax. Percent or flat, as chosen.
    /// </summary>
    private void ApplyDiscount_Click(object sender, RoutedEventArgs e)
    {
        var flat = FlatRadio.IsChecked == true;
        var box = flat ? FlatBox : PercentBox;
        if (!TryParseAmount(box.Text, out var value) || value < 0 || (!flat && value > 100))
        {
            MessageWindow.ShowWarning(this, "Apply Discount", flat ? "Enter the discount amount." : "Enter a discount percent from 0 to 100.");
            box.Focus();
            return;
        }
        if (BeforeTaxCheck.IsChecked == true)
        {
            var gross = _lines.Sum(l => Gross(l));
            if (flat && value > gross)
            {
                MessageWindow.ShowWarning(this, "Apply Discount", $"The discount is more than the total before tax ({gross:N2}).");
                return;
            }
            var percent = flat ? (gross == 0 ? 0 : value / gross * 100m) : value;
            foreach (var line in _lines) line.InvoiceDiscountPercent = percent;
            _invoiceDiscountAmount = 0;
        }
        else
        {
            foreach (var line in _lines) line.InvoiceDiscountPercent = 0;
            var amount = flat ? value : R(SubTotal * value / 100m);
            if (amount > SubTotal)
            {
                MessageWindow.ShowWarning(this, "Apply Discount", $"The discount is more than the sub total ({SubTotal:N2}).");
                return;
            }
            _invoiceDiscountAmount = amount;
        }
        box.Text = Format(value);
        _dirty = true;
        ShareCharges();
        UpdateTotals();
    }

    private void AmountBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter || sender is not TextBox box) return;
        box.MoveFocus(new TraversalRequest(FocusNavigationDirection.Next));
        e.Handled = true;
    }

    private void Charges_LostFocus(object sender, RoutedEventArgs e)
    {
        if (!TryParseAmount(ChargesBox.Text.Length == 0 ? "0" : ChargesBox.Text, out var value) || value < 0)
        {
            MessageWindow.ShowWarning(this, "Additional Charges", "Enter the additional charges as an amount.");
            value = _charges;
        }
        _charges = R(value);
        ChargesBox.Text = _charges.ToString("0.00", CultureInfo.CurrentCulture);
        _dirty = true;
        ShareCharges();
        UpdateTotals();
    }

    private void Charges_Changed(object sender, RoutedEventArgs e) => ShareCharges();

    private void ChargesSupplier_Click(object sender, RoutedEventArgs e)
    {
        _dirty = true;
        UpdateTotals();
    }

    private void RoundOff_LostFocus(object sender, RoutedEventArgs e)
    {
        if (!TryParseAmount(RoundOffBox.Text.Length == 0 ? "0" : RoundOffBox.Text, out var value) || Math.Abs(value) >= Math.Max(1, SubTotal))
        {
            MessageWindow.ShowWarning(this, "Round Off", "Enter a small round off amount (it can be below zero).");
            value = _roundOff;
        }
        _roundOff = R(value);
        _dirty = true;
        UpdateTotals();
    }

    private void PaymentDiscount_LostFocus(object sender, RoutedEventArgs e)
    {
        var text = PaymentDiscountBox.Text.Trim();
        if (!TryParseAmount(text.Length == 0 ? "0" : text, out var value)) value = -1;
        SetPaymentDiscount(value);
    }

    /// <summary>Double click on the box, or the link: the discount as a percent of the sub total before tax.</summary>
    private void PaymentDiscountPercent_Click(object sender, RoutedEventArgs e)
    {
        var amount = _lines.Sum(l => l.SubTotalBeforeTax);
        var prompt = new TextPromptWindow("Apply Discount", $"Discount percent on {amount:N2}", "0", numeric: true) { Owner = this };
        if (prompt.ShowDialog() != true || !TryParseAmount(prompt.Value, out var percent)) return;
        SetPaymentDiscount(R(amount * percent / 100m));
    }

    private void SetPaymentDiscount(decimal value)
    {
        if (value < 0 || value > Math.Max(0, TotalAmount))
            MessageWindow.ShowWarning(this, "Discount Amount", $"Enter a discount from 0 to {Math.Max(0, TotalAmount):N2}.");
        else if (R(value) != _paymentDiscount)
        {
            _paymentDiscount = R(value);
            _dirty = true;
        }
        UpdateTotals();
        // The box keeps the focus after a double click, so show the value it now stands for.
        PaymentDiscountBox.Text = Format(_paymentDiscount);
    }

    private void AdvanceUsed_LostFocus(object sender, RoutedEventArgs e)
    {
        var text = AdvanceUsedBox.Text.Trim();
        if (!TryParseAmount(text.Length == 0 ? "0" : text, out var value) || value < 0)
        {
            MessageWindow.ShowWarning(this, "Supplier Advance", "Enter the advance amount to use.");
            value = _advanceUsed;
        }
        else if (value > AvailableAdvance)
        {
            MessageWindow.ShowWarning(this, "Supplier Advance",
                _supplier is null ? "Select the supplier first." : $"{_supplier.Name} has only {AvailableAdvance:N2} in advance.");
            value = AvailableAdvance;
        }
        _advanceUsed = R(value);
        _dirty = true;
        UpdateTotals();
    }

    private void Cash_Click(object sender, RoutedEventArgs e) => _dirty = true;

    private void TaxDetail_Click(object sender, RoutedEventArgs e)
    {
        var rows = _lines.GroupBy(l => l.TaxName).Select(g => new
        {
            TaxName = g.Key, TaxPercent = g.First().TaxRate, Taxable = g.Sum(l => l.SubTotalBeforeTax), Tax = g.Sum(l => l.TotalTax),
        }).OrderBy(r => r.TaxPercent).ToList();
        new ListReportWindow("Tax Detail", $"Total tax amount {_lines.Sum(l => l.TotalTax):N2}",
        [
            new ReportColumn("Tax Name", "TaxName", 120), new ReportColumn("Tax Percent", "TaxPercent", 90, true, "0.##"),
            new ReportColumn("Taxable Amount", "Taxable", 120, true, "N2"), new ReportColumn("Tax Amount", "Tax", 110, true, "N2"),
        ], rows) { Owner = this }.ShowDialog();
    }

    // ================= Saving =================

    private Grn Build(GrnStatus status)
    {
        int.TryParse(TermsBox.Text.Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, out var terms);
        Renumber();
        var now = DateTime.Now;
        var date = _mode == GrnWindowMode.Edit && !_dateChanged && _original is not null ? _original.Date
            : (_dateChanged ? _date.Date : now.Date) + now.TimeOfDay;
        return new Grn
        {
            Number = _number,
            Date = date,
            ReceivedOn = (ReceivedPicker.SelectedDate ?? date.Date).Date + _openedAt.TimeOfDay,
            BusinessLocation = _location.ShopName,
            Warehouse = _warehouse,
            Supplier = _supplier,
            SupplierInvoiceNumber = InvoiceNumberBox.Text.Trim(),
            SupplierInvoiceDate = InvoiceDatePicker.SelectedDate,
            PaymentTermsDays = Math.Max(0, terms),
            ReceivingEmployee = EmployeeBox.Text.Trim(),
            Note = NoteBox.Text.Trim(),
            Lines = _lines.ToList(),
            InvoiceDiscountAmount = _invoiceDiscountAmount,
            AdditionalCharges = _charges,
            RoundOff = _roundOff,
            PaymentDiscount = _paymentDiscount,
            ChargesSeparate = _chargesSeparate,
            ChargesToSupplier = _chargesSeparate && ChargesSupplierCheck.IsChecked == true,
            SupplierAdvanceUsed = _advanceUsed,
            IsPaymentByCash = CashCheck.IsChecked == true,
            Status = status,
        };
    }

    protected override void Accept() => Save(GrnStatus.Saved, print: false);

    private void SavePrint_Click(object sender, RoutedEventArgs e) => Save(GrnStatus.Saved, print: true);
    private void Draft_Click(object sender, RoutedEventArgs e) => Save(GrnStatus.Draft, print: false);
    private void Hold_Click(object sender, RoutedEventArgs e) => Save(GrnStatus.Held, print: false);

    private void Save(GrnStatus status, bool print)
    {
        if (_mode == GrnWindowMode.View) return;
        if (status != GrnStatus.Saved && _mode == GrnWindowMode.Edit) return;
        if (LineGrid.IsKeyboardFocusWithin)
        {
            LineGrid.CommitEdit(DataGridEditingUnit.Cell, true);
            LineGrid.CommitEdit(DataGridEditingUnit.Row, true);
        }
        // Boxes that check their value on leaving: make sure a typed value is in.
        if (Keyboard.FocusedElement is TextBox { } focused && focused != BarcodeBox) SaveButton.Focus();

        if (_lines.Count == 0)
        {
            MessageWindow.ShowWarning(this, Title, "Add at least one item.");
            BarcodeBox.Focus();
            return;
        }
        if (!int.TryParse(TermsBox.Text.Trim().Length == 0 ? "0" : TermsBox.Text.Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, out var terms) || terms < 0)
        {
            MessageWindow.ShowWarning(this, Title, "Payment terms must be a number of days.");
            TermsBox.Focus();
            return;
        }

        CashRegisterInfo? register = null;
        if (status == GrnStatus.Saved)
        {
            if (_lines.FirstOrDefault(l => l.TotalQuantity <= 0) is { } empty)
            {
                MessageWindow.ShowWarning(this, Title, $"{empty.ItemName} has no quantity. Type the quantity or remove the item.");
                LineGrid.SelectedItem = empty;
                return;
            }
            if (_supplier is null && SupplierBox.Text.Trim().Length > 0 && FindSupplier(SupplierBox.Text.Trim()) is { } typed) SetSupplier(typed);
            if (_supplier is null)
            {
                MessageWindow.ShowWarning(this, Title, "Select the supplier.");
                SupplierBox.Focus();
                return;
            }
            if (GrandTotal < 0)
            {
                MessageWindow.ShowWarning(this, Title, "The grand total is below zero. Check the discount, round off and advance.");
                return;
            }
            if (CashCheck.IsChecked == true && Payable > 0)
            {
                var picker = new CashRegisterManagerWindow(Store, isPicker: true, _context.Register) { Owner = this };
                if (picker.ShowDialog() != true || picker.SelectedRegister is not { } picked) return;
                var available = picked.Cash + CashBackOnEdit(picked);
                if (available < Payable)
                {
                    MessageWindow.ShowWarning(this, "Pay In Cash", $"{picked.Name} has only {available:N2} in cash, so it cannot pay {Payable:N2}.");
                    return;
                }
                register = picked;
            }
        }

        try
        {
            var grn = Build(status);
            // An edit takes the old stock and cash payment back first; it is refused if the stock is sold.
            var saved = Store.SaveGrn(grn, Catalog, register, _mode == GrnWindowMode.Edit ? _original : null);
            SavedGrn = saved;
            _saved = true;
            _autoSave.Stop();
            var items = saved.Lines.Count == 1 ? "1 item" : $"{saved.Lines.Count} items";
            _context.Messages.Add(status switch
            {
                GrnStatus.Saved => $"GRN {saved.Number} saved: {items}, {saved.GrandTotal:N2}" +
                                   (saved.IsPaymentByCash && register is not null ? $" paid from {register.Name}." : "."),
                GrnStatus.Held => $"GRN {saved.Number} held.",
                _ => $"GRN {saved.Number} saved in draft.",
            });
            if (print && PrintGrn(saved)) _context.Messages[^1] += " Printed.";
            DialogResult = true;
        }
        catch (InvalidOperationException ex)
        {
            MessageWindow.ShowWarning(this, Title, ex.Message);
        }
    }

    /// <summary>Save &amp; Print (F5): the GRN on the default printer as a slip (Views/DocumentPrint).</summary>
    private bool PrintGrn(Grn grn)
    {
        var rows = grn.Lines.Select(l => (IReadOnlyList<string>)[l.ItemName, DocumentPrint.Qty(l.Quantity),
            DocumentPrint.Money(l.UnitPriceAfterTax), DocumentPrint.Money(l.SubTotalAfterTax)]).ToList();
        var totals = new List<(string, string)>
        {
            ("Sub Total Before Tax", DocumentPrint.Money(grn.SubTotalBeforeTax)),
            ("Total Tax", DocumentPrint.Money(grn.TotalTax)),
        };
        if (grn.InvoiceDiscountAmount != 0) totals.Add(("Invoice Discount", DocumentPrint.Money(grn.InvoiceDiscountAmount)));
        if (grn.AdditionalCharges != 0) totals.Add(("Additional Charges", DocumentPrint.Money(grn.AdditionalCharges)));
        if (grn.RoundOff != 0) totals.Add(("Round Off", DocumentPrint.Money(grn.RoundOff)));
        if (grn.PaymentDiscount != 0) totals.Add(("Discount Amount", DocumentPrint.Money(grn.PaymentDiscount)));
        if (grn.SupplierAdvanceUsed != 0) totals.Add(("Advance Used", DocumentPrint.Money(grn.SupplierAdvanceUsed)));
        totals.Add(("Grand Total", DocumentPrint.Money(grn.GrandTotal)));
        if (grn.SupplierCharges != 0) totals.Add(("Total Credit Amount To Supplier", DocumentPrint.Money(grn.Payable)));
        return DocumentPrint.Print(this, "GOODS RECEIVED NOTE", grn.Number, grn.Date,
            [("Supplier", grn.SupplierName), ("Supplier Invoice", grn.SupplierInvoiceNumber), ("Business Location", grn.BusinessLocation),
             ("Warehouse", grn.Warehouse), ("Received By", grn.ReceivingEmployee), ("Paid In Cash", grn.IsPaymentByCash ? grn.CashRegister : "")],
            new DocumentPrint.SlipTable(["Item", ">Qty", ">Rate", ">Amount"], rows), totals, grn.Note.Length > 0 ? grn.Note : null);
    }

    /// <summary>Cash an edited GRN gives back to the register before it is saved again.</summary>
    private decimal CashBackOnEdit(CashRegisterInfo register) =>
        _mode != GrnWindowMode.Edit || _original is null ? 0 : Store.CashReturnedByDeleting(_original, register);

    private void Clone_Click(object sender, RoutedEventArgs e)
    {
        if (_mode != GrnWindowMode.View || _original is null) return;
        Load(_original, GrnWindowMode.New);
        _dirty = _lines.Count > 0;
        BarcodeBox.Focus();
    }

    // ================= Keys and closing =================

    private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (_mode == GrnWindowMode.View) return;
        if (e.Key == Key.S && Keyboard.Modifiers == ModifierKeys.Control && DraftButton.IsEnabled)
        {
            Save(GrnStatus.Draft, print: false);
            e.Handled = true;
        }
        else if (e.Key == Key.F5 && Keyboard.Modifiers == ModifierKeys.None)
        {
            Save(GrnStatus.Saved, print: true);
            e.Handled = true;
        }
        else if (e.Key == Key.F2 && Keyboard.Modifiers == ModifierKeys.None && e.OriginalSource is not TextBox && !LineGrid.IsKeyboardFocusWithin)
        {
            CreateItem_Click(sender, e);
            e.Handled = true;
        }
    }

    protected override void OnClosing(CancelEventArgs e)
    {
        if (!_saved && _dirty && _mode != GrnWindowMode.View && _lines.Count > 0 &&
            !MessageWindow.Confirm(this, Title, "Close without saving? The items entered here are lost."))
        {
            e.Cancel = true;
            return;
        }
        _autoSave.Stop();
        base.OnClosing(e);
    }

    private void PrintBarcode_Click(object sender, RoutedEventArgs e)
    {
        if (_lines.Count == 0)
        {
            MessageWindow.ShowInfo(this, "Print Barcode Labels", "Add items to the GRN before printing barcode labels.");
            return;
        }
        var print = new PrintDialog();
        if (print.ShowDialog() != true) return;
        var doc = new System.Windows.Documents.FlowDocument
        {
            FontFamily = new System.Windows.Media.FontFamily("Microsoft Sans Serif, Arial"),
            FontSize = 14,
            PagePadding = new Thickness(36),
            PageWidth = print.PrintableAreaWidth,
            PageHeight = print.PrintableAreaHeight,
            ColumnWidth = print.PrintableAreaWidth,
        };
        foreach (var line in _lines)
        {
            doc.Blocks.Add(new System.Windows.Documents.Paragraph(
                new System.Windows.Documents.Bold(new System.Windows.Documents.Run(line.ItemName))));
            doc.Blocks.Add(new System.Windows.Documents.Paragraph(
                new System.Windows.Documents.Run($"Barcode: {line.Product.Barcode}")));
            doc.Blocks.Add(new System.Windows.Documents.Paragraph(
                new System.Windows.Documents.Run($"Qty: {line.Quantity:0.###}  MRP: {line.Mrp:N2}")));
            doc.Blocks.Add(new System.Windows.Documents.Paragraph(new System.Windows.Documents.Run(" ")));
        }
        print.PrintDocument(((System.Windows.Documents.IDocumentPaginatorSource)doc).DocumentPaginator,
            $"GRN barcodes {_number}");
    }

    private void Calculator_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            Process.Start(new ProcessStartInfo("calc.exe") { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            MessageWindow.ShowWarning(this, "Calculator", $"Could not open Calculator: {ex.Message}");
        }
    }

    /// <summary>
    /// Create EXCEL Template For GRN (live original, D2-007): Item Template for Received Item Entry, then
    /// ItemListForGRN.XLSX in Documents\SmartPOS. An existing file asks "File exists" first; Yes keeps the old file under
    /// a timestamped name, No stops. The result is reported in an Information box and the file is opened.
    /// </summary>
    private void GrnTemplate_Click(object sender, RoutedEventArgs e)
    {
        var pick = new GrnTemplateWindow { Owner = this };
        if (pick.ShowDialog() != true) return;
        var folder = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "SmartPOS");
        var target = ItemImport.GrnTemplatePath(folder);
        if (System.IO.File.Exists(target)
            && !MessageWindow.Confirm(this, "File exists", $"You already have a data file \"{target}\".\nDo you want to overwrite it?")) return;
        string path;
        string? keptAs;
        try { path = ItemImport.WriteGrnTemplate(folder, pick.Columns, out keptAs); }
        catch (Exception ex)
        {
            MessageWindow.ShowWarning(this, "Error", $"Could not start up Import data file. Error was \"{ex.Message}\"");
            return;
        }
        var created = $"Your start up Import data file is created as \"{path}\".";
        MessageWindow.ShowInfo(this, "Information", keptAs is null ? created : $"Your existing Import file was saved as \"{keptAs}\"\n\n{created}");
        try { Process.Start(new ProcessStartInfo(path) { UseShellExecute = true }); }
        catch (Exception ex) { MessageWindow.ShowWarning(this, "Error", $"The file cannot be opened.\n{ex.Message}"); }
    }

    /// <summary>
    /// Upload Items for GRN (D651 p4-p5): reads the template file, logs each line in Processing Excel File and adds the
    /// lines to this GRN with the file's quantity, discount and prices. Items must already exist.
    /// </summary>
    private void ImportExcel_Click(object sender, RoutedEventArgs e)
    {
        if (_mode == GrnWindowMode.View)
        {
            MessageWindow.ShowInfo(this, "Upload Items for GRN", "Items cannot be added while viewing a GRN.");
            return;
        }
        // The original's plain Open dialog, Excel files only (live, D2-007).
        var dialog = new OpenFileDialog { Filter = "Excel Files (*.xls;*.xlsx;*.xlsm)|*.xls;*.xlsx;*.xlsm" };
        if (dialog.ShowDialog(this) != true) return;
        UploadGrnFile(dialog.FileName);
    }

    /// <summary>Adds the rows of an Upload Items for GRN file to the lines (also used by automation tests through the file path).</summary>
    private void UploadGrnFile(string path)
    {
        var log = new List<string>();
        List<ItemImport.GrnRow> rows;
        try { rows = ItemImport.ReadGrnRows(Catalog, ItemImport.Read(path, out _), log.Add); }
        catch (Exception ex)
        {
            MessageWindow.ShowWarning(this, "Error", ex.Message);
            return;
        }
        foreach (var row in rows)
        {
            AddItem(row.Item, row.Quantity);
            var line = _lines.Last(l => l.Product.Code == row.Item.Code);
            if (row.FreeQuantity is { } free) line.FreeQuantity += free;
            if (row.DiscountPercent is { } discount) line.ItemDiscountPercent = discount;
            if (row.UnitPriceBeforeTax is { } unit) line.UnitPriceBeforeTax = unit;
            else if (row.SubTotalAfterTax is { } sub && line.Quantity > 0 && line.ItemDiscountPercent < 100)
            {
                // Work the unit price back out of the line total: total = unit * qty * (1 - discount) * (1 + tax).
                line.UnitPriceBeforeTax = sub / line.Quantity / (1 - line.ItemDiscountPercent / 100m) / (1 + line.TaxRate / 100m);
            }
            if (row.Mrp is { } mrp) line.Mrp = mrp;
            if (row.SalesPrice is { } sales) line.SalesPrice = sales;
        }
        ShareCharges();
        new ListReportWindow("Processing Excel File", $"{rows.Count} of {log.Count} line(s) added to the GRN.",
            [new ReportColumn("Processing Excel File", "Line", 620)], log.Select(l => new { Line = l }).ToList()) { Owner = this }.ShowDialog();
    }

    private void SetExpiry_Click(object sender, RoutedEventArgs e)
    {
        if (_mode == GrnWindowMode.View) return;
        if (SelectedLine is not { } line)
        {
            MessageWindow.ShowInfo(this, "Set Expiry Dates", "Select an item first.");
            return;
        }
        var prompt = new TextPromptWindow("Set Expiry Dates",
            $"Expiry date for {line.ItemName} (dd/MM/yyyy)", "") { Owner = this };
        if (prompt.ShowDialog() != true) return;
        if (string.IsNullOrWhiteSpace(prompt.Value))
        {
            MessageWindow.ShowInfo(this, "Set Expiry Dates", "No expiry date entered.");
            return;
        }
        if (!DateTime.TryParseExact(prompt.Value.Trim(), "dd/MM/yyyy", CultureInfo.CurrentCulture,
                DateTimeStyles.None, out var date) &&
            !DateTime.TryParse(prompt.Value, CultureInfo.CurrentCulture, DateTimeStyles.None, out date))
        {
            MessageWindow.ShowWarning(this, "Set Expiry Dates", "Enter a date as dd/MM/yyyy.");
            return;
        }
        MessageWindow.ShowInfo(this, "Set Expiry Dates",
            $"Expiry {date:dd/MM/yyyy} for {line.ItemName} noted for UI only. Saving expiry on the GRN line awaits batch support.");
    }

    private void ItemVariants_Click(object sender, RoutedEventArgs e)
    {
        var heading = SelectedLine is { } line
            ? $"Variants of {line.ItemName} (none defined yet)"
            : "Item variants (select a line for a named list; none defined yet)";
        new ListReportWindow("Item Variants", heading,
        [
            new ReportColumn("Variant Code", "Code", 120), new ReportColumn("Variant Name", "Name", 200),
            new ReportColumn("Barcode", "Barcode", 120), new ReportColumn("Sales Price", "Price", 100, true, "N2"),
        ], Array.Empty<object>()) { Owner = this }.ShowDialog();
    }

    private void NotBuilt_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(this, "GRN", $"{(sender as Button)?.ToolTip} is not built yet.");
}
