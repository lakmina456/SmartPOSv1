using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using Microsoft.Win32;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>
/// Purchase Return Details (Set-Up > Purchase Returns > Add / Edit) and View Purchase Return Details; live original, log
/// E-109. The items come from one GRN, or from the catalog when "Allow to return without GRN Number" is ticked. F2
/// changes the quantity, F4 removes the item, F9 goes to the grid, F5 saves and prints, F8 saves, Esc closes at once.
/// </summary>
public partial class PurchaseReturnWindow : DialogBase
{
    private const string Information = "Information";
    private static readonly string[] TemplateColumns = ["BARCODE", "QUANTITY", "RETURNFREEQUANTITY"];
    private static readonly string[] StandardMessages =
    [
        "Damaged items returned to the supplier.",
        "Expired items returned to the supplier.",
        "Wrong items received, returned to the supplier.",
        "More items received than ordered.",
    ];

    private readonly SetUpContext _context;
    private readonly PurchaseReturn? _original;
    private readonly bool _view;
    private readonly ObservableCollection<PurchaseReturnLine> _lines = [];
    private DataGridColumn _paidColumn = null!, _freeColumn = null!, _imageColumn = null!;
    private BusinessLocation _location;
    private Grn? _grn;
    private Supplier? _supplier;
    private string _warehouse = "";
    private DateTime _date = DateTime.Now;

    /// <param name="existing">A draft to go on with, or any return to view.</param>
    public PurchaseReturnWindow(SetUpContext context, PurchaseReturn? existing = null, bool view = false)
    {
        _context = context;
        _original = existing;
        _view = view;
        _location = existing is null ? (context.Register ?? Store.Locations[0].Registers[0]).Location : Store.LocationNamed(existing.BusinessLocation);
        InitializeComponent();
        BuildColumns();
        LineGrid.ItemsSource = _lines;
        LocationBox.Text = _location.ShopName;
        if (existing is not null) Fill(existing);
        else SetGrn(null);
        if (view) MakeReadOnly();
        ShowNumberAndDate();
        UpdateState();
        PreviewKeyDown += Window_PreviewKeyDown;
        Loaded += (_, _) => (view ? CancelButton : (UIElement)(_grn is null && NoGrnCheck.IsChecked != true ? GrnBox : ItemNameBox)).Focus();
    }

    protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
    {
        base.OnClosing(e);
        if (!_view && DialogResult != true && _lines.Count > 0) e.Cancel = !MessageWindow.Confirm(this, "Confirm", "Do you want to cancel purchase return ?");
    }

    private StoreData Store => _context.Store;
    private ProductCatalog Catalog => Store.Catalog;
    private PurchaseReturnLine? SelectedLine => LineGrid.SelectedItem as PurchaseReturnLine;
    private bool WithoutGrn => NoGrnCheck.IsChecked == true;
    private bool HasParties => _supplier is not null && _warehouse.Length > 0;

    /// <summary>The return that was saved.</summary>
    public PurchaseReturn? Saved { get; private set; }

    // ================= Building =================

    private void BuildColumns()
    {
        Text("SNo", "SerialNo", 100).CellStyle = (Style)FindResource("SerialCell");
        LineGrid.Columns.Add(_imageColumn = ImageColumn());
        Text("Barcode", "Item.Barcode", 100);
        Text("Item Name", "Item.ItemName", 250);
        _paidColumn = Number("Return Paid Qty/Weight", "Item.Quantity", 100, "0.###", entry: true);
        _freeColumn = Number("Return Free Qty/Weight", "Item.FreeQuantity", 100, "0.###", entry: true);
        if (!_view)
        {
            Number("Available Stock", "AvailableStock", 100, "0.###");
            Number("Maximum Return Paid Qty/Weight", "MaximumPaid", 80, "0.###");
            Number("Maximum Return Free Qty/Weight", "MaximumFreeText", 100, "");
        }
        Number("Total Return Qty/Weight", "Item.TotalQuantity", 100, "0.###");
        Text("Measuring Unit", "Item.MeasuringUnit", 100);
        if (!_view) Number("Unit Price After Discount", "UnitPriceAfterDiscount", 100, "N2");
        Number("Sub Total Before Tax", "Item.SubTotalBeforeTax", 100, "N2");
        Text("Tax Name", "Item.TaxName", 100);
        Number("Tax Percent", "TaxPercentText", 100, "");
        Number("Total Tax Amount", "Item.TotalTax", 100, "N2");
        Number("Unit Price After Tax", "UnitPriceAfterTax", 100, "N2");
        Number("Sub Total After Tax", "Item.SubTotalAfterTax", 120, "N2");
    }

    private DataGridTextColumn Text(string header, string path, double width, string style = "TextCell", string? format = null, bool entry = false)
    {
        var column = new DataGridTextColumn
        {
            // The word joiner keeps "Qty/Weight" on one line, as the original does.
            Header = header.Replace("/", "/\u2060"), Width = width, IsReadOnly = !entry || _view, ElementStyle = (Style)FindResource(style),
            Binding = new Binding(path) { StringFormat = format, Mode = entry && !_view ? BindingMode.TwoWay : BindingMode.OneWay, UpdateSourceTrigger = UpdateSourceTrigger.Explicit },
        };
        if (entry && !_view)
        {
            column.EditingElementStyle = (Style)FindResource("EditBox");
            column.CellStyle = (Style)FindResource("EntryCell");
        }
        LineGrid.Columns.Add(column);
        return column;
    }

    private DataGridTextColumn Number(string header, string path, double width, string format, bool entry = false) =>
        Text(header, path, width, "NumberCell", format, entry);

    private static DataGridTemplateColumn ImageColumn()
    {
        var image = new FrameworkElementFactory(typeof(Image));
        image.SetBinding(Image.SourceProperty, new Binding("Item.Product.PicturePath"));
        image.SetValue(HeightProperty, 26.0);
        return new DataGridTemplateColumn { Header = "Image", Width = 60, IsReadOnly = true, Visibility = Visibility.Collapsed, CellTemplate = new DataTemplate { VisualTree = image } };
    }

    private void Fill(PurchaseReturn entry)
    {
        NoGrnCheck.IsChecked = entry.GrnNumber.Length == 0;
        _grn = Store.Grns.FirstOrDefault(g => g.Number == entry.GrnNumber);
        GrnBox.Text = entry.GrnNumber;
        (_date, _supplier, _warehouse) = (entry.Date, entry.Supplier, entry.Warehouse);
        NoteBox.Text = entry.Note;
        RoundOffBox.Text = Format(entry.RoundOff);
        AdjustmentBox.Text = Format(entry.Adjustment);
        foreach (var saved in entry.Lines)
        {
            var line = _view ? new PurchaseReturnLine(saved.Item.Copy(), saved.GrnLineIndex)
                : Store.NewPurchaseReturnLine(_warehouse, saved.Item, _grn, saved.GrnLineIndex);
            (line.Item.Quantity, line.Item.FreeQuantity) = (saved.Item.Quantity, saved.Item.FreeQuantity);
            AddLine(line);
        }
        ShowParties();
    }

    private void MakeReadOnly()
    {
        Title = "View Purchase Return Details";
        foreach (Control control in new Control[]
                 {
                     UploadTile, TemplateTile, DiscountTile, LocationBox, LocationButton, NumberLink, GrnBox, GrnButton, WarehouseBox, WarehouseButton,
                     SupplierBox, SupplierButton, NoGrnCheck, DateLink, BarcodeBox, ItemNameBox, ItemNameButton, SearchCodeBox, SearchCodeButton,
                     GrnByItemButton, AddAllButton, AdvanceRadio, CreditNoteRadio, NoteBox, PickMessageButton, SubTotalBox, RoundOffBox, AdjustmentBox, TotalBox,
                     QuantityButton, RemoveButton, ItemGridButton, HistoryButton, DraftButton, SaveButton,
                 }) control.IsEnabled = false;
        LocationLabel.Foreground = NumberLabel.Foreground = DateLabel.Foreground = SystemColors.ControlDarkBrush;
        ItemLabelButton.Visibility = BatchButton.Visibility = Visibility.Visible;
        DiscountLabel.Visibility = DiscountText.Visibility = GrnRoundLabel.Visibility = GrnRoundText.Visibility = Visibility.Collapsed;
        PrintButton.Content = "Print (F5)";
        CancelButton.Content = "Close";
    }

    /// <summary>Which boxes are open: a GRN gives the warehouse and supplier; without one they are picked here.</summary>
    private void UpdateState()
    {
        if (_view)
        {
            ShowGrnButton.IsEnabled = _grn is not null;
            return;
        }
        GrnBox.IsEnabled = GrnButton.IsEnabled = GrnByItemButton.IsEnabled = AddAllButton.IsEnabled = ShowGrnButton.IsEnabled = !WithoutGrn;
        WarehouseBox.IsEnabled = WarehouseButton.IsEnabled = SupplierBox.IsEnabled = SupplierButton.IsEnabled = WithoutGrn;
        SearchCodeBox.IsEnabled = SearchCodeButton.IsEnabled = WithoutGrn ? HasParties : _grn is not null;
        BarcodeBox.IsEnabled = ItemNameBox.IsEnabled = ItemNameButton.IsEnabled = !WithoutGrn || HasParties;
        LocationBox.IsEnabled = LocationButton.IsEnabled = _original is null;
        LocationLabel.Foreground = _original is null ? SystemColors.ControlTextBrush : SystemColors.ControlDarkBrush;
        UpdateTotals();
    }

    private void ShowNumberAndDate()
    {
        NumberLink.Content = _original?.Number ?? Store.PeekPurchaseReturnNumber(_location);
        DateLink.Content = _date.ToString("dd/MM/yyyy", CultureInfo.CurrentCulture);
    }

    private void ShowParties()
    {
        WarehouseBox.Text = _warehouse;
        SupplierBox.Text = _supplier?.Name ?? "";
        OutstandingText.Text = Format(_supplier is null ? 0 : Store.PendingToSupplier(_supplier) + _supplier.OtherPendingAmount);
        UpdateState();
    }

    // ================= Totals =================

    private PurchaseReturn Build(PurchaseReturnStatus status)
    {
        TryAmount(RoundOffBox, out var roundOff);
        TryAmount(AdjustmentBox, out var adjustment);
        return new PurchaseReturn
        {
            Number = _original?.Number ?? "", Date = _date, BusinessLocation = _location.ShopName, Warehouse = _warehouse,
            GrnNumber = WithoutGrn ? "" : _grn?.Number ?? "", Supplier = _supplier, Lines = _lines.ToList(),
            RoundOff = roundOff, Adjustment = adjustment, CashRegister = _original?.CashRegister ?? _context.Register?.Name ?? "",
            Note = NoteBox.Text.Trim(), Status = status,
        }.WithSharesOf(WithoutGrn ? null : _grn);
    }

    private static bool TryAmount(TextBox box, out decimal amount)
    {
        amount = 0;
        return box.Text.Trim().Length == 0 || TryParseAmount(box.Text, out amount);
    }

    private void UpdateTotals()
    {
        if (TotalBox is null || !IsInitialized) return;
        var entry = _view ? _original! : Build(PurchaseReturnStatus.Saved);
        TaxBox.Text = Format(entry.TotalTax);
        PackagesText.Text = Format(entry.Lines.Sum(l => l.Item.Quantity));
        DiscountText.Text = Format(entry.InvoiceDiscountAmount);
        GrnRoundText.Text = Format(entry.GrnRoundOff);
        SubTotalBox.Text = Format(entry.SubTotal);
        TotalBox.Text = Format(entry.TotalAmount);
    }

    private void Amount_Changed(object sender, TextChangedEventArgs e) => UpdateTotals();

    private void Amount_Focus(object sender, KeyboardFocusChangedEventArgs e) => ((TextBox)sender).SelectAll();

    private void Amount_Left(object sender, KeyboardFocusChangedEventArgs e)
    {
        if (TryAmount((TextBox)sender, out var amount)) ((TextBox)sender).Text = Format(amount);
    }

    // ================= GRN =================

    private void SetGrn(Grn? grn)
    {
        ClearLines();
        _grn = grn;
        GrnBox.Text = grn?.Number ?? "";
        _supplier = grn?.Supplier;
        _warehouse = grn is null ? "" : grn.Warehouse.Length > 0 ? grn.Warehouse : Store.DefaultWarehouseOf(Store.LocationNamed(grn.BusinessLocation)).Name;
        ShowParties();
        UpdateState();
    }

    private void Grn_Click(object sender, RoutedEventArgs e) => PickGrn(SavedGrns);

    private List<Grn> SavedGrns => Store.Grns.Where(g => g.Status == GrnStatus.Saved && g.BusinessLocation == _location.ShopName)
        .OrderByDescending(g => g.Date).ToList();

    private void PickGrn(IReadOnlyList<Grn> grns)
    {
        var picker = new GrnPickerWindow(Store, grns) { Owner = this };
        if (picker.ShowDialog() == true && picker.Selected is { } grn && grn != _grn) ChangeGrn(grn);
        (_grn is null ? GrnBox : ItemNameBox).Focus();
    }

    private void ChangeGrn(Grn grn)
    {
        if (_lines.Count > 0 && !ConfirmRemoveAll())
        {
            GrnBox.Text = _grn?.Number ?? "";
            return;
        }
        SetGrn(grn);
    }

    private void GrnBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        e.Handled = true;
        if (SavedGrns.FirstOrDefault(g => g.Number.Equals(GrnBox.Text.Trim(), StringComparison.OrdinalIgnoreCase)) is not { } grn)
        {
            Grn_Click(sender, e);
            return;
        }
        if (grn != _grn) ChangeGrn(grn);
        ItemNameBox.Focus();
    }

    private void GrnByItem_Click(object sender, RoutedEventArgs e)
    {
        var received = SavedGrns.SelectMany(g => g.Lines).Select(l => l.Product.Code).ToHashSet();
        if (PickItem(Catalog.AllForManager().Where(p => received.Contains(p.Code)).ToList()) is not { } product) return;
        PickGrn(SavedGrns.Where(g => g.Lines.Any(l => l.Product.Code == product.Code)).ToList());
    }

    private void AddAll_Click(object sender, RoutedEventArgs e)
    {
        if (!HasSource()) return;
        var lines = _grn!.Lines.Select((l, i) => Store.NewPurchaseReturnLine(_warehouse, l, _grn, i))
            .Where(l => l.MaximumPaid + l.MaximumFree > 0).ToList();
        if (lines.Count == 0)
        {
            MessageWindow.ShowInfo(this, Information, "All the Items in the selected GRN are either returned or there is no stock in the selected warehouse.");
            return;
        }
        ClearLines();
        foreach (var line in lines)
        {
            // Two GRN lines of one item, and its free units, share the same stock.
            var left = line.AvailableStock - _lines.Where(l => l.Item.Product.Code == line.Item.Product.Code).Sum(l => l.Item.TotalQuantity);
            line.Item.Quantity = Math.Clamp(line.MaximumPaid, 0, Math.Max(0, left));
            line.Item.FreeQuantity = Math.Clamp(line.MaximumFree, 0, Math.Max(0, left - line.Item.Quantity));
            if (line.Item.TotalQuantity > 0) AddLine(line);
        }
        LineGrid.SelectedIndex = 0;
    }

    private void NoGrn_Click(object sender, RoutedEventArgs e)
    {
        if (_lines.Count > 0 && !ConfirmRemoveAll())
        {
            NoGrnCheck.IsChecked = !WithoutGrn;
            return;
        }
        SetGrn(null);
        (WithoutGrn ? WarehouseBox : GrnBox).Focus();
    }

    private bool ConfirmRemoveAll() => MessageWindow.Confirm(this, Information, "Do you want to remove all added entries ?");

    // ================= Items =================

    private void ClearLines()
    {
        _lines.Clear();
        UpdateTotals();
    }

    private void AddLine(PurchaseReturnLine line)
    {
        line.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(PurchaseReturnLine.Item)) UpdateTotals(); };
        line.SerialNo = _lines.Count + 1;
        _lines.Add(line);
        UpdateTotals();
    }

    /// <summary>Items can be added when a GRN is picked, or the warehouse and supplier of a return without one.</summary>
    private bool HasSource()
    {
        var missing = WithoutGrn ? _supplier is null ? "Select the supplier." : _warehouse.Length == 0 ? "Select the warehouse." : null
            : _grn is null ? "Select the GRN." : null;
        if (missing is not null) MessageWindow.ShowInfo(this, Information, missing);
        return missing is null;
    }

    private IEnumerable<Product> Choices => WithoutGrn ? Catalog.AllForManager()
        : _grn!.Lines.Select(l => l.Product.Code).Distinct().Select(c => Catalog.FindByCode(c)).OfType<Product>();

    private void AddItem(Product product)
    {
        if (!TryAddItem(product, 1, 0, out var maximum)) ShowOverMaximum(maximum);
    }

    /// <summary>Adds to a line of the item that can still take the quantity: the first GRN line of it, then the next one.</summary>
    private bool TryAddItem(Product product, decimal paid, decimal free, out decimal maximum)
    {
        var candidates = _grn is not null
            ? _grn.Lines.Select((l, i) => (Line: l, Index: i)).Where(x => x.Line.Product.Code == product.Code)
                .Select(x => Store.NewPurchaseReturnLine(_warehouse, x.Line, _grn, x.Index)).ToList()
            : [Store.NewPurchaseReturnLine(_warehouse, new GrnLine(product, 0), null)];
        maximum = candidates.Sum(c => c.MaximumPaid);
        var added = _lines.Where(l => l.Item.Product.Code == product.Code).ToList();
        if (added.Sum(l => l.Item.TotalQuantity) + paid + free > candidates.Max(c => c.AvailableStock)) return false;
        foreach (var candidate in candidates)
        {
            var line = added.FirstOrDefault(l => l.GrnLineIndex == candidate.GrnLineIndex) ?? candidate;
            if (line.Item.Quantity + paid > line.MaximumPaid || line.Item.FreeQuantity + free > line.MaximumFree) continue;
            line.Item.Quantity += paid;
            line.Item.FreeQuantity += free;
            if (line == candidate) AddLine(line);
            LineGrid.SelectedItem = line;
            LineGrid.ScrollIntoView(line);
            return true;
        }
        return false;
    }

    private void ShowOverMaximum(decimal maximum) => MessageWindow.ShowInfo(this, Information, $"Cannot Return more than \"{maximum:0.###}\" quantity.");

    private void AddFromMatches(Func<Product, bool> match, string none, TextBox box, bool alwaysPick = false)
    {
        if (!HasSource()) return;
        var matches = Choices.Where(match).ToList();
        if (matches.Count == 0)
        {
            MessageWindow.ShowInfo(this, Information, none);
            box.SelectAll();
            return;
        }
        if ((matches.Count == 1 && !alwaysPick ? matches[0] : PickItem(matches)) is not { } product) return;
        box.Text = "";
        AddItem(product);
        box.Focus();
    }

    private void EnterItem(KeyEventArgs e, TextBox box, Func<Product, string, bool> match, string none)
    {
        if (e.Key != Key.Enter) return;
        e.Handled = true;
        var text = box.Text.Trim();
        if (text.Length > 0) AddFromMatches(p => match(p, text), string.Format(CultureInfo.CurrentCulture, none, text), box);
    }

    private void BarcodeBox_KeyDown(object sender, KeyEventArgs e) => EnterItem(e, BarcodeBox,
        (p, t) => p.Code.Equals(t, StringComparison.OrdinalIgnoreCase) || p.Barcode.Equals(t, StringComparison.OrdinalIgnoreCase), "No item has the barcode \"{0}\".");

    private void ItemNameBox_KeyDown(object sender, KeyEventArgs e) => EnterItem(e, ItemNameBox,
        (p, t) => p.Name.Contains(t, StringComparison.OrdinalIgnoreCase), "No item name has \"{0}\" in it.");

    private void SearchCodeBox_KeyDown(object sender, KeyEventArgs e) => EnterItem(e, SearchCodeBox,
        (p, t) => p.SearchCode.Contains(t, StringComparison.OrdinalIgnoreCase), "No item has the search code \"{0}\".");

    private void ItemName_Click(object sender, RoutedEventArgs e) => AddFromMatches(_ => true, "There are no items.", ItemNameBox, alwaysPick: true);

    private void SearchCode_Click(object sender, RoutedEventArgs e) =>
        AddFromMatches(p => p.SearchCode.Length > 0, "No item has a search code.", SearchCodeBox, alwaysPick: true);

    private Product? PickItem(List<Product> items)
    {
        var picker = new PickerWindow("Select Item",
        [
            new ReportColumn("Item Name", "Name", 230), new ReportColumn("Barcode", "Barcode", 90),
            new ReportColumn("Search Code", "SearchCode", 90), new ReportColumn("Stock", "Stock", 60, true, "0.###"),
        ], items, o => ((Product)o).Code, null, o => $"{((Product)o).Name} {((Product)o).Barcode} {((Product)o).SearchCode}") { Owner = this };
        return picker.ShowDialog() == true && picker.SelectedName is { } code ? Catalog.FindByCode(code) : null;
    }

    // ================= Grid =================

    private void LineGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_view) return;
        QuantityButton.IsEnabled = RemoveButton.IsEnabled = HistoryButton.IsEnabled = SelectedLine is not null || _lines.Count == 0;
    }

    private void LineGrid_PreparingCellForEdit(object sender, DataGridPreparingCellForEditEventArgs e) => (e.EditingElement as TextBox)?.SelectAll();

    private void LineGrid_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
    {
        if (e.EditAction != DataGridEditAction.Commit || e.EditingElement is not TextBox box || e.Row.Item is not PurchaseReturnLine line) return;
        if (!SetQuantity(line, box.Text, free: e.Column == _freeColumn))
            box.Text = (e.Column == _freeColumn ? line.Item.FreeQuantity : line.Item.Quantity).ToString("0.###", CultureInfo.CurrentCulture);
    }

    /// <summary>Takes a typed quantity when it is allowed; shows the original's message when not.</summary>
    private bool SetQuantity(PurchaseReturnLine line, string text, bool free)
    {
        var other = free ? line.Item.Quantity : line.Item.FreeQuantity;
        if (!TryParseAmount(text, out var quantity) || quantity < 0 || quantity + other <= 0)
        {
            MessageWindow.ShowInfo(this, Information, "Enter the correct 'quantity'.");
            return false;
        }
        var maximum = Math.Min(free ? line.MaximumFree : line.MaximumPaid, Math.Max(0, line.AvailableStock - other));
        if (quantity > maximum)
        {
            ShowOverMaximum(maximum);
            return false;
        }
        if (free) line.Item.FreeQuantity = quantity;
        else line.Item.Quantity = quantity;
        return true;
    }

    private void LineGrid_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (_view || e.OriginalSource is TextBox || e.Key != Key.Delete) return;
        e.Handled = true;
        RemoveSelected();
    }

    private bool NeedsLine()
    {
        if (SelectedLine is not null) return true;
        MessageWindow.ShowInfo(this, Information, _lines.Count == 0 ? "Add an item first." : "Select an item first.");
        return false;
    }

    private void Quantity_Click(object sender, RoutedEventArgs e) => ChangeQuantity();

    private void ChangeQuantity()
    {
        if (!NeedsLine()) return;
        var line = SelectedLine!;
        new PurchaseReturnQuantityWindow(line, text => SetQuantity(line, text, free: false)) { Owner = this }.ShowDialog();
    }

    private void Remove_Click(object sender, RoutedEventArgs e) => RemoveSelected();

    private void RemoveSelected()
    {
        if (!NeedsLine()) return;
        var index = LineGrid.SelectedIndex;
        _lines.RemoveAt(index);
        for (var i = 0; i < _lines.Count; i++) _lines[i].SerialNo = i + 1;
        LineGrid.SelectedIndex = Math.Min(index, _lines.Count - 1);
        UpdateTotals();
    }

    private void ItemGrid_Click(object sender, RoutedEventArgs e) => FocusEntry();

    /// <summary>Item Grid (F9): the Return Paid cell of the picked row.</summary>
    private void FocusEntry()
    {
        if (_lines.Count == 0) return;
        if (LineGrid.SelectedIndex < 0) LineGrid.SelectedIndex = 0;
        LineGrid.Focus();
        LineGrid.CurrentCell = new DataGridCellInfo(LineGrid.SelectedItem, _paidColumn);
        LineGrid.BeginEdit();
    }

    private void Images_Click(object sender, RoutedEventArgs e) => _imageColumn.Visibility = ImagesCheck.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;

    private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (Keyboard.Modifiers == ModifierKeys.Control && e.Key == Key.S && !_view)
        {
            e.Handled = true;
            Save(PurchaseReturnStatus.Draft, print: false);
            return;
        }
        if (Keyboard.Modifiers != ModifierKeys.None) return;
        Action? run = e.Key switch
        {
            Key.F5 => () => Save(PurchaseReturnStatus.Saved, print: true),
            Key.F2 when !_view => ChangeQuantity,
            Key.F4 when !_view => RemoveSelected,
            Key.F9 when !_view => FocusEntry,
            _ => null,
        };
        if (run is null) return;
        e.Handled = true;
        run();
    }

    // ================= Header links and lookups =================

    private void Location_Click(object sender, RoutedEventArgs e)
    {
        var picker = new BusinessLocationManagerWindow(Store, isPicker: true, _location.ShopName) { Owner = this };
        if (picker.ShowDialog() != true || picker.SelectedLocation is not { } location || location == _location) return;
        if (_lines.Count > 0 && !ConfirmRemoveAll()) return;
        _location = location;
        LocationBox.Text = location.ShopName;
        SetGrn(null);
        ShowNumberAndDate();
    }

    private void Warehouse_Click(object sender, RoutedEventArgs e)
    {
        var picker = new WarehousePickerWindow(Store, w => !w.IsUsedForStockCorrection && w.Location == _location, _warehouse) { Owner = this };
        if (picker.ShowDialog() != true || picker.Selected is not { } warehouse || warehouse.Name == _warehouse) return;
        // The limits of the added items belong to the warehouse they were added from.
        if (_lines.Count > 0 && !ConfirmRemoveAll()) return;
        ClearLines();
        _warehouse = warehouse.Name;
        ShowParties();
    }

    private void Supplier_Click(object sender, RoutedEventArgs e)
    {
        var picker = new SupplierManagerWindow(Store, isPicker: true, _supplier?.Name) { Owner = this };
        if (picker.ShowDialog() != true || picker.SelectedSupplier is not { } supplier) return;
        _supplier = supplier;
        if (_warehouse.Length == 0) _warehouse = Store.DefaultWarehouseOf(_location).Name;
        ShowParties();
    }

    private void Number_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(this, "Purchase Return Number", _original is null
            ? $"{NumberLink.Content} is the next purchase return number. It is taken when the return is saved or drafted."
            : $"This purchase return keeps the number {_original.Number}.");

    private void Date_Click(object sender, RoutedEventArgs e)
    {
        var prompt = new TextPromptWindow("Purchase Return Date", "Date (dd/MM/yyyy)", _date.ToString("dd/MM/yyyy", CultureInfo.CurrentCulture)) { Owner = this };
        if (prompt.ShowDialog() != true) return;
        if (!DateTime.TryParseExact(prompt.Value, ["dd/MM/yyyy", "d/M/yyyy"], CultureInfo.CurrentCulture, DateTimeStyles.None, out var date) || date > DateTime.Today)
        {
            MessageWindow.ShowWarning(this, "Purchase Return Date", "Type a date as dd/MM/yyyy that is not in the future.");
            return;
        }
        if (!Access.AllowsDate(this, Store, date)) return;
        _date = date + DateTime.Now.TimeOfDay;
        ShowNumberAndDate();
    }

    private void CreditNote_Click(object sender, RoutedEventArgs e)
    {
        AdvanceRadio.IsChecked = true;
        MessageWindow.ShowInfo(this, Information, "Supplier Credit Note is not built yet. The amount clears the supplier's pending GRNs or is kept as advance.");
    }

    private void NotBuilt_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(this, Information, $"{((Button)sender).ToolTip ?? ((Button)sender).Content} is not built yet.");

    private void Help_Click(object sender, RoutedEventArgs e) => MessageWindow.ShowInfo(this, Title,
        "F2 : Change Quantity\nF4 : Remove Item\nF9 : Item Grid\nF5 : Save & Print\nF8 : Save\nEsc : Cancel");

    private void PickMessage_Click(object sender, RoutedEventArgs e)
    {
        var picker = new PickerWindow("Pick Message", [new ReportColumn("Message", "Name", 330)],
            StandardMessages.Select(m => new NameRow(m)).ToList(), o => ((NameRow)o).Name, null) { Owner = this };
        if (picker.ShowDialog() != true || picker.SelectedName is not { } message) return;
        NoteBox.Text = NoteBox.Text.Trim().Length == 0 ? message : NoteBox.Text.TrimEnd() + Environment.NewLine + message;
    }

    // ================= Lists =================

    private void ShowGrn_Click(object sender, RoutedEventArgs e)
    {
        if (_grn is null) MessageWindow.ShowInfo(this, Information, "Select the GRN.");
        else if (Access.Allows(this, _context.Store, "GRN - View")) new GrnWindow(_context, _grn, GrnWindowMode.View) { Owner = this }.ShowDialog();
    }

    private void History_Click(object sender, RoutedEventArgs e)
    {
        if (!NeedsLine()) return;
        var item = SelectedLine!.Item;
        var rows = Store.Grns.Where(g => g.Status == GrnStatus.Saved).OrderBy(g => g.Date)
            .SelectMany(g => g.Lines.Where(l => l.Product.Code == item.Product.Code)
                .Select(l => new { g.Date, g.Number, g.SupplierName, l.Quantity, l.FreeQuantity, l.MeasuringUnit, l.UnitPriceAfterTax }))
            .ToList();
        ShowList("Purchase History With FIFO", $"GRNs that received {item.ItemName}, oldest first",
        [
            new("Date", "Date", 120, Format: "dd/MM/yyyy HH:mm"), new("GRN Number", "Number", 110), new("Supplier Name", "SupplierName", 170),
            new("Paid Qty", "Quantity", 70, true, "0.###"), new("Free Qty", "FreeQuantity", 70, true, "0.###"),
            new("Measuring Unit", "MeasuringUnit", 90), new("Unit Price After Tax", "UnitPriceAfterTax", 120, true, "N2"),
        ], rows);
    }

    private void TaxDetail_Click(object sender, RoutedEventArgs e) =>
        ShowList("Tax Detail", $"Total tax amount {TaxBox.Text}",
        [
            new("Tax Name", "TaxName", 120), new("Tax Percent", "TaxPercent", 140, true, "0.##"),
            new("Taxable Amount", "Taxable", 170, true, "N2"), new("Tax Amount", "Tax", 140, true, "N2"),
        ], _lines.GroupBy(l => l.Item.TaxName).Select(g => new
        {
            TaxName = g.Key, TaxPercent = g.First().Item.TaxRate, Taxable = g.Sum(l => l.Item.SubTotalBeforeTax), Tax = g.Sum(l => l.Item.TotalTax),
        }).ToList());

    private void Batch_Click(object sender, RoutedEventArgs e)
    {
        var rows = _lines.Where(l => Catalog.IsBatchItem(l.Item.Product)).Select(l => new
        {
            l.Item.ItemName, l.Item.Barcode, BatchNumber = _original!.GrnNumber, l.Item.Quantity, l.Item.FreeQuantity,
        }).ToList();
        if (rows.Count == 0) MessageWindow.ShowInfo(this, Information, "There is no batch item in this purchase return.");
        else ShowList("View Batch Quantity", $"Batches returned with {_original!.Number}",
        [
            new("Item Name", "ItemName", 220), new("Barcode", "Barcode", 100), new("Batch Number", "BatchNumber", 120),
            new("Return Paid Quantity", "Quantity", 130, true, "0.###"), new("Return Free Quantity", "FreeQuantity", 130, true, "0.###"),
        ], rows);
    }

    private void ShowList(string title, string heading, IReadOnlyList<ReportColumn> columns, System.Collections.IList rows) =>
        new ListReportWindow(title, heading, columns, rows) { Owner = this }.ShowDialog();

    // ================= Excel (tutorial D374) =================

    private void Template_Click(object sender, RoutedEventArgs e)
    {
        var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "SmartPOS", "ItemListForPurchaseReturnEntry.xlsx");
        if (File.Exists(path) && !MessageWindow.Confirm(this, "Create Template", $"\"{path}\" is already there. Replace it with an empty template?")) return;
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            ItemImport.WriteTemplate(path, TemplateColumns);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageWindow.ShowWarning(this, "Create Template", ex.Message);
            return;
        }
        MessageWindow.ShowInfo(this, Information, $"Your start up Import data file is created as \"{path}\".");
    }

    private void Upload_Click(object sender, RoutedEventArgs e)
    {
        if (!HasSource()) return;
        var open = new OpenFileDialog { Title = "Upload Items", Filter = "Item lists (*.xlsx;*.csv;*.txt)|*.xlsx;*.csv;*.txt" };
        if (open.ShowDialog(this) == true) UploadFile(open.FileName);
    }

    /// <summary>Adds the rows of a filled template. A row that cannot be returned is left out and named.</summary>
    private void UploadFile(string path)
    {
        List<Dictionary<string, string>> rows;
        try { rows = ItemImport.Read(path, out _); }
        catch (Exception ex)
        {
            MessageWindow.ShowWarning(this, "Upload Items", ex.Message);
            return;
        }
        var left = new List<string>();
        foreach (var (row, number) in rows.Select((r, i) => (r, i + 2)))
        {
            var code = row.GetValueOrDefault("barcode", "").Trim();
            var product = Choices.FirstOrDefault(p => p.Barcode.Equals(code, StringComparison.OrdinalIgnoreCase) || p.Code.Equals(code, StringComparison.OrdinalIgnoreCase));
            if (product is null) { left.Add($"Row {number}: no item of this return has the barcode \"{code}\"."); continue; }
            if (!Quantity("quantity", out var paid) || !Quantity("returnfreequantity", out var free) || paid + free <= 0)
            {
                left.Add($"Row {number}: Enter the correct 'quantity'.");
                continue;
            }
            if (!TryAddItem(product, paid, free, out var maximum)) left.Add($"Row {number}: Cannot Return more than \"{maximum:0.###}\" quantity.");

            bool Quantity(string column, out decimal value)
            {
                value = 0;
                var text = row.GetValueOrDefault(column, "").Trim();
                return text.Length == 0 || (TryParseAmount(text, out value) && value >= 0);
            }
        }
        if (left.Count > 0) MessageWindow.ShowWarning(this, "Upload Items", "These rows were left out:\n" + string.Join("\n", left.Take(12)) + (left.Count > 12 ? $"\n… and {left.Count - 12} more." : ""));
    }

    // ================= Saving =================

    protected override void Accept()
    {
        if (!_view) Save(PurchaseReturnStatus.Saved, print: false);
    }

    private void Draft_Click(object sender, RoutedEventArgs e) => Save(PurchaseReturnStatus.Draft, print: false);
    private void Print_Click(object sender, RoutedEventArgs e) => Save(PurchaseReturnStatus.Saved, print: true);

    private void Save(PurchaseReturnStatus status, bool print)
    {
        if (_view)
        {
            Print(_original!);
            return;
        }
        LineGrid.CommitEdit(DataGridEditingUnit.Row, true);
        if (!HasSource()) return;
        if (_lines.Count == 0)
        {
            MessageWindow.ShowInfo(this, Information, "Add an item first.");
            return;
        }
        foreach (var box in new[] { RoundOffBox, AdjustmentBox })
            if (!TryAmount(box, out _))
            {
                MessageWindow.ShowInfo(this, Information, "Enter the correct amount.");
                box.Focus();
                return;
            }
        var entry = Build(status);
        IReadOnlyList<(Grn Grn, decimal Amount)> adjusted = [];
        var otherPending = 0m;
        if (status == PurchaseReturnStatus.Saved && entry.TotalAmount > 0 && _supplier is { } supplier &&
            (supplier.OtherPendingAmount > 0 || Store.PendingGrnsOf(supplier).Count > 0))
        {
            var adjust = new AdjustPendingGrnWindow(Store, supplier, entry.TotalAmount) { Owner = this };
            if (adjust.ShowDialog() != true) return;
            (adjusted, otherPending) = (adjust.Adjusted, adjust.OtherPending);
        }
        try { Saved = Store.SavePurchaseReturn(entry, adjusted, otherPending); }
        catch (InvalidOperationException ex)
        {
            MessageWindow.ShowWarning(this, Title, ex.Message);
            return;
        }
        if (print) Print(Saved);
        DialogResult = true;
    }

    private void Print(PurchaseReturn entry)
    {
        var totals = new List<(string Label, string Value)>
        {
            ("Sub Total", DocumentPrint.Money(entry.SubTotal)), ("Tax Included", DocumentPrint.Money(entry.TotalTax)),
        };
        if (entry.InvoiceDiscountAmount != 0) totals.Add(("Invoice Level Discount", DocumentPrint.Money(entry.InvoiceDiscountAmount)));
        if (entry.GrnRoundOff + entry.RoundOff is var roundOff and not 0) totals.Add(("Round Off", DocumentPrint.Money(roundOff)));
        if (entry.Adjustment != 0) totals.Add(("Adjustment", DocumentPrint.Money(entry.Adjustment)));
        totals.Add(("Total Amount", DocumentPrint.Money(entry.TotalAmount)));
        DocumentPrint.Print(this, "PURCHASE RETURN", entry.Number, entry.Date,
            [("Supplier", entry.SupplierName), ("GRN Number", entry.GrnNumber), ("Business Location", entry.BusinessLocation), ("Warehouse", entry.Warehouse)],
            new DocumentPrint.SlipTable(["Item", ">Qty", ">Rate", ">Amount"], entry.Lines.Select(l => (IReadOnlyList<string>)
                [l.Item.ItemName, DocumentPrint.Qty(l.Item.TotalQuantity), DocumentPrint.Money(l.UnitPriceAfterTax), DocumentPrint.Money(l.Item.SubTotalAfterTax)]).ToList()),
            totals, entry.Note.Length > 0 ? entry.Note : null);
    }
}
