using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Media;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>Small layout helpers shared by the hand-laid Set-Up forms (New General PO 0153, Add New Offer 0161).</summary>
internal static class FormBits
{
    public static TextBlock Label(string text, double width = 0, bool right = true) => new()
    {
        Text = text, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 4, 0),
        TextAlignment = right ? TextAlignment.Right : TextAlignment.Left, Width = width > 0 ? width : double.NaN,
    };

    public static TextBox Box(double width, string text = "", bool readOnly = false)
    {
        var box = new TextBox { Width = width, Text = text, IsReadOnly = readOnly, Height = 20, VerticalContentAlignment = VerticalAlignment.Center };
        box.SetResourceReference(FrameworkElement.StyleProperty, "FormBox");
        if (readOnly) box.Background = new SolidColorBrush(Color.FromRgb(0xF0, 0xF0, 0xF0));
        return box;
    }

    public static Button Dots(RoutedEventHandler click)
    {
        var b = new Button { Content = "...", Width = 22, Height = 20, Margin = new Thickness(2, 0, 0, 0), Padding = new Thickness(0) };
        b.SetResourceReference(FrameworkElement.StyleProperty, "PlainButton");
        b.MinWidth = 0; // PlainButton's MinWidth (84) would stretch the small lookup button.
        b.Click += click;
        return b;
    }

    public static StackPanel Line(params UIElement[] items)
    {
        var line = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 2, 0, 2) };
        foreach (var item in items) line.Children.Add(item);
        return line;
    }

    public static Button Green(string text, double width, RoutedEventHandler click, bool cancel = false)
    {
        var b = new Button { Content = text, MinWidth = width, Margin = new Thickness(4, 0, 0, 0), IsCancel = cancel };
        b.SetResourceReference(FrameworkElement.StyleProperty, "DialogButton");
        if (!cancel) b.Click += click;
        return b;
    }

    public static Button Tile(string icon, string tip, RoutedEventHandler click)
    {
        var b = new Button
        {
            ToolTip = tip, Width = 34, Height = 34, Margin = new Thickness(0, 0, 3, 0), Padding = new Thickness(1),
            // WindowToolTile binds its Image to Content (a path string) and its disabled image to Tag, like RecordManagerView.AddTile.
            Content = $"/Assets/Toolbar/{icon}.png",
            Tag = $"/Assets/Toolbar/{icon}_off.png",
        };
        b.SetResourceReference(FrameworkElement.StyleProperty, "WindowToolTile");
        System.Windows.Automation.AutomationProperties.SetName(b, tip);
        b.Click += click;
        return b;
    }

    public static Hyperlink Link(string text) => new(new Run(text));
}

/// <summary>
/// New General PO (17_SetUp_Page2/0153): business location, delivery date, PO number and date, supplier with email and
/// number, Deliver To, the two send checks (greyed until the supplier has an email / number, as the reference), the
/// barcode / item name / search code entry, the item grid, terms and conditions, Total Tax / Total Amount and
/// Save &amp; Print (F5) / Save (F8) / Cancel. Lines are kept on the record as "Lines".
/// </summary>
public sealed class PurchaseOrderWindow : DialogBase
{
    private readonly StoreData _store;
    private readonly SetUpRecord _record;
    private readonly bool _readOnly;
    private readonly ObservableCollection<PoLine> _lines;
    private readonly ComboBox _location, _deliverTo;
    private readonly DatePicker _deliveryDate;
    private readonly TextBox _supplier, _email, _number, _barcode, _itemName, _searchCode, _terms, _totalTax, _total;
    private readonly CheckBox _sendEmail, _sendSms;
    private readonly DataGrid _grid;
    private bool _print;

    public static SetUpRecord? Show(TablePageView page, SetUpRecord record, bool readOnly)
    {
        var w = new PurchaseOrderWindow(page.Store, record, readOnly, page.Location) { Owner = page.Owner };
        if (w.ShowDialog() != true) return null;
        if (w._print) DialogServicePrint(page, record);
        return record;
    }

    private static void DialogServicePrint(TablePageView page, SetUpRecord record) =>
        MessageWindow.ShowInfo(page.Owner, "Purchase Orders", $"Purchase order {record.Text("PONumber")} is saved. Printing purchase orders is not built yet.");

    private PurchaseOrderWindow(StoreData store, SetUpRecord record, bool readOnly, BusinessLocation location)
    {
        _store = store;
        _record = record;
        _readOnly = readOnly;
        Title = record.Raw("Lines") is null && !readOnly ? "New General PO" : readOnly ? "View General PO" : "Edit General PO";
        Width = 880; Height = 640; SizeToContent = SizeToContent.Manual; ResizeMode = ResizeMode.CanResize; FontSize = 11;
        _lines = new ObservableCollection<PoLine>(record.Raw("Lines") as IEnumerable<PoLine> ?? []);

        var tools = FormBits.Line(
            FormBits.Tile("gr_columns", "Show / Hide Columns", (_, _) => { }),
            FormBits.Tile("gr_note", "Item Note", (_, _) => NotBuilt("Item notes on a purchase order")),
            FormBits.Tile("gr_variants", "Add Item Variants", (_, _) => NotBuilt("Item variants")),
            FormBits.Tile("dlg_cart", "Add Items Below Reorder Level", (_, _) => AddReorderItems()),
            FormBits.Tile("gr_held", "Remove Selected Item", (_, _) => { if (_grid?.SelectedItem is PoLine l) { _lines.Remove(l); Renumber(); } }));

        var locations = store.Locations.Select(l => l.ShopName).ToList();
        _location = new ComboBox { Width = 200, ItemsSource = locations, SelectedItem = record.Text("BusinessLocation") is { Length: > 0 } bl ? bl : location.ShopName };
        _deliveryDate = new DatePicker { Width = 120, SelectedDate = record.Date("DeliveryDate") ?? DateTime.Today };
        _deliveryDate.SetResourceReference(StyleProperty, "HdDatePicker");
        var poNumber = new TextBlock(FormBits.Link(record.Text("PONumber"))) { VerticalAlignment = VerticalAlignment.Center };
        var poDate = new TextBlock(FormBits.Link((record.Date("PODate") ?? DateTime.Today).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)))
            { VerticalAlignment = VerticalAlignment.Center };

        _supplier = FormBits.Box(220, record.Text("SupplierName"));
        _email = FormBits.Box(220, readOnly: true);
        _number = FormBits.Box(220, readOnly: true);
        _deliverTo = new ComboBox { Width = 210, ItemsSource = locations, SelectedItem = record.Text("DeliverTo") is { Length: > 0 } dt ? dt : location.ShopName };
        _sendEmail = new CheckBox { Content = "Send Email To The Supplier", IsEnabled = false, Margin = new Thickness(0, 3, 0, 3) };
        _sendSms = new CheckBox { Content = "Send SMS To The Supplier", IsEnabled = false, Margin = new Thickness(0, 3, 0, 3) };
        _supplier.LostFocus += (_, _) => FillSupplier();

        _barcode = FormBits.Box(220);
        _itemName = FormBits.Box(220);
        _searchCode = FormBits.Box(220);
        _barcode.KeyDown += (_, e) => { if (e.Key == System.Windows.Input.Key.Enter) AddItem(store.Catalog.All().FirstOrDefault(p => p.Barcode == _barcode.Text.Trim())); };
        _searchCode.KeyDown += (_, e) => { if (e.Key == System.Windows.Input.Key.Enter) AddItem(store.Catalog.All().FirstOrDefault(p => p.SearchCode.Equals(_searchCode.Text.Trim(), StringComparison.OrdinalIgnoreCase))); };

        var header = new Grid { Margin = new Thickness(8, 4, 8, 4) };
        header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        var left = new StackPanel();
        left.Children.Add(new TextBlock { Text = "PO Number" });
        left.Children.Add(FormBits.Line(FormBits.Label("Select Business Location :"), _location));
        left.Children.Add(FormBits.Line(FormBits.Label("PO Number :"), poNumber));
        var right = new StackPanel { Margin = new Thickness(0, 14, 0, 0) };
        right.Children.Add(FormBits.Line(FormBits.Label("Delivery Date :", 100), _deliveryDate));
        right.Children.Add(FormBits.Line(FormBits.Label("Date :", 100), poDate));
        Grid.SetColumn(right, 1);
        header.Children.Add(left);
        header.Children.Add(right);

        var supplierGrid = new Grid { Margin = new Thickness(8, 4, 8, 4) };
        supplierGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        supplierGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        var sl = new StackPanel();
        sl.Children.Add(FormBits.Line(FormBits.Label("Supplier :", 100), _supplier, FormBits.Dots((_, _) => PickSupplier())));
        sl.Children.Add(FormBits.Line(FormBits.Label("Supplier's Email :", 100), _email));
        sl.Children.Add(FormBits.Line(FormBits.Label("Supplier's Number :", 100), _number));
        var sr = new StackPanel();
        sr.Children.Add(FormBits.Line(FormBits.Label("Deliver To :", 80), _deliverTo, FormBits.Dots((_, _) => _deliverTo.IsDropDownOpen = true)));
        sr.Children.Add(FormBits.Line(FormBits.Label("", 80), _sendEmail));
        sr.Children.Add(FormBits.Line(FormBits.Label("", 80), _sendSms));
        Grid.SetColumn(sr, 1);
        supplierGrid.Children.Add(sl);
        supplierGrid.Children.Add(sr);

        var showImages = new CheckBox { Content = "Show Images", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10, 0, 0, 0) };
        var itemEntry = new Grid { Margin = new Thickness(8, 4, 8, 4) };
        itemEntry.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        itemEntry.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var il = new StackPanel();
        il.Children.Add(FormBits.Line(FormBits.Label("Barcode :", 100), _barcode));
        il.Children.Add(FormBits.Line(FormBits.Label("Item Name :", 100), _itemName, FormBits.Dots((_, _) => PickItem())));
        il.Children.Add(FormBits.Line(FormBits.Label("Search Code :", 100), _searchCode, FormBits.Dots((_, _) => PickItem()), showImages));
        var withStock = FormBits.Box(110);
        var ir = FormBits.Line(FormBits.Label("Search with Stock :"), withStock);
        ir.VerticalAlignment = VerticalAlignment.Bottom;
        Grid.SetColumn(ir, 1);
        itemEntry.Children.Add(il);
        itemEntry.Children.Add(ir);

        _grid = new DataGrid
        {
            AutoGenerateColumns = false, ItemsSource = _lines, CanUserAddRows = false, IsReadOnly = readOnly, Margin = new Thickness(8, 0, 8, 0),
            HeadersVisibility = DataGridHeadersVisibility.Column, MinHeight = 160,
        };
        _grid.SetResourceReference(StyleProperty, "HdListGrid");
        void Col(string h, string p, double w, bool edit = false, string? f = null) => _grid.Columns.Add(new DataGridTextColumn
        {
            Header = h, Width = w, IsReadOnly = !edit,
            Binding = new Binding(p) { StringFormat = f, UpdateSourceTrigger = UpdateSourceTrigger.LostFocus },
        });
        Col("S No.", "SNo", 50); Col("Item Name", "ItemName", 190); Col("Barcode", "Barcode", 100);
        Col("Paid Qty/Weight", "PaidQty", 80, true, "0.###"); Col("Free Qty/Weight", "FreeQty", 80, true, "0.###"); Col("Total Qty/Weight", "TotalQty", 80, f: "0.###");
        Col("Item Unit Price Before Tax", "UnitPrice", 95, true, "N2"); Col("Discount Percent", "DiscountPercent", 75, true, "0.##");
        Col("Sub Total Before Tax", "SubTotalBeforeTax", 95, f: "N2"); Col("Tax", "TaxAmount", 70, f: "N2"); Col("Sub Total", "SubTotal", 90, f: "N2");
        _grid.CellEditEnding += (_, _) => Dispatcher.BeginInvoke(new Action(() => { _grid.Items.Refresh(); UpdateTotals(); }));

        _terms = new TextBox { Width = 260, Height = 30, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, Text = record.Text("Terms"),
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        _totalTax = FormBits.Box(110, readOnly: true);
        _total = FormBits.Box(110, readOnly: true);
        _totalTax.HorizontalContentAlignment = _total.HorizontalContentAlignment = HorizontalAlignment.Right;
        var footer = new Grid { Margin = new Thickness(8, 4, 8, 4) };
        footer.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        footer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        footer.Children.Add(FormBits.Line(FormBits.Label("Terms and Conditions :"), _terms));
        var totals = new StackPanel();
        totals.Children.Add(FormBits.Line(FormBits.Label("Total Tax :", 90), _totalTax));
        totals.Children.Add(FormBits.Line(FormBits.Label("Total Amount :", 90), _total));
        Grid.SetColumn(totals, 1);
        footer.Children.Add(totals);

        var buttons = FormBits.Line(
            FormBits.Green("Save & Print (F5)", 100, (_, _) => { _print = true; Accept(); }),
            FormBits.Green("Save (F8)", 70, Accept_Click),
            FormBits.Green(readOnly ? "Close" : "Cancel", 70, (_, _) => { }, cancel: true));
        buttons.HorizontalAlignment = HorizontalAlignment.Right;
        buttons.Margin = new Thickness(8);
        foreach (var b in buttons.Children.OfType<Button>().Take(2)) b.IsEnabled = !readOnly;

        var top = new StackPanel();
        top.Children.Add(new Border { Child = tools, Padding = new Thickness(4), BorderThickness = new Thickness(0, 0, 0, 1) });
        top.Children.Add(header);
        top.Children.Add(new Separator());
        top.Children.Add(supplierGrid);
        top.Children.Add(new Separator());
        top.Children.Add(itemEntry);
        var root = new DockPanel();
        DockPanel.SetDock(top, Dock.Top);
        DockPanel.SetDock(buttons, Dock.Bottom);
        DockPanel.SetDock(footer, Dock.Bottom);
        root.Children.Add(top);
        root.Children.Add(buttons);
        root.Children.Add(footer);
        root.Children.Add(_grid);
        Content = root;

        PreviewKeyDown += (_, e) => { if (e.Key == System.Windows.Input.Key.F5 && !_readOnly) { _print = true; Accept(); e.Handled = true; } };
        FillSupplier();
        UpdateTotals();
        Loaded += (_, _) => _supplier.Focus();
    }

    private void NotBuilt(string what) => MessageWindow.ShowInfo(this, "Information", $"{what} is not built yet.");

    private void FillSupplier()
    {
        var s = _store.Suppliers.FirstOrDefault(x => x.Name.Equals(_supplier.Text.Trim(), StringComparison.OrdinalIgnoreCase));
        _email.Text = s?.Email ?? "";
        _number.Text = s?.Mobile ?? "";
        _sendEmail.IsEnabled = !_readOnly && _email.Text.Length > 0;
        _sendSms.IsEnabled = !_readOnly && _number.Text.Length > 0;
    }

    private void PickSupplier()
    {
        var picker = new PickerWindow("Select Supplier",
            [new ReportColumn("Code", "Code", 80), new ReportColumn("Name", "Name", 220), new ReportColumn("Mobile", "Mobile", 110), new ReportColumn("City", "City", 100)],
            _store.Suppliers.Where(s => s.IsActive).ToList(), o => ((Supplier)o).Name, _supplier.Text) { Owner = this };
        if (picker.ShowDialog() != true) return;
        _supplier.Text = picker.SelectedName ?? _supplier.Text;
        FillSupplier();
    }

    private void PickItem()
    {
        var text = _itemName.Text.Trim();
        var items = _store.Catalog.All().Where(p => text.Length == 0 || p.Name.Contains(text, StringComparison.OrdinalIgnoreCase)).ToList();
        var picker = new PickerWindow("Select Item",
            [new ReportColumn("Code", "Code", 70), new ReportColumn("Item Name", "Name", 220), new ReportColumn("Barcode", "Barcode", 110),
             new ReportColumn("Stock", "Stock", 70, true, "0.###"), new ReportColumn("Cost", "Cost", 80, true, "N2")],
            items, o => ((Product)o).Name, null) { Owner = this };
        if (picker.ShowDialog() != true) return;
        AddItem(items.FirstOrDefault(p => p.Name == picker.SelectedName));
    }

    private void AddItem(Product? product)
    {
        if (product is null) { MessageWindow.ShowWarning(this, "Error", "No item matches what you entered."); return; }
        if (_lines.FirstOrDefault(l => l.ItemCode == product.Code) is { } existing) existing.PaidQty++;
        else _lines.Add(new PoLine
        {
            ItemCode = product.Code, ItemName = product.Name, Barcode = product.Barcode, UnitPrice = product.Cost, TaxPercent = product.PurchaseTaxPercent,
        });
        Renumber();
        _barcode.Clear(); _itemName.Clear(); _searchCode.Clear();
    }

    private void AddReorderItems()
    {
        var added = 0;
        foreach (var p in _store.Catalog.All().Where(p => p.ReorderLevel > 0 && p.Stock <= p.ReorderLevel))
        {
            if (_lines.Any(l => l.ItemCode == p.Code)) continue;
            var need = _store.ReorderExtras.TryGetValue(p.Code, out var extra) && extra.ReorderQty > 0 ? extra.ReorderQty : Math.Max(1, p.ReorderLevel * 2 - p.Stock);
            _lines.Add(new PoLine { ItemCode = p.Code, ItemName = p.Name, Barcode = p.Barcode, UnitPrice = p.Cost, TaxPercent = p.PurchaseTaxPercent, PaidQty = need });
            added++;
        }
        Renumber();
        if (added == 0) MessageWindow.ShowInfo(this, "Information", "No item is below its reorder level.");
    }

    private void Renumber()
    {
        for (var i = 0; i < _lines.Count; i++) _lines[i].SNo = i + 1;
        _grid.Items.Refresh();
        UpdateTotals();
    }

    private void UpdateTotals()
    {
        _totalTax.Text = _lines.Sum(l => l.TaxAmount).ToString("N2");
        _total.Text = _lines.Sum(l => l.SubTotal).ToString("N2");
    }

    protected override void Accept()
    {
        if (_readOnly) return;
        _grid.CommitEdit(DataGridEditingUnit.Row, true);
        var supplier = _supplier.Text.Trim();
        if (!_store.Suppliers.Any(s => s.Name.Equals(supplier, StringComparison.OrdinalIgnoreCase)))
        {
            MessageWindow.ShowWarning(this, "Error", supplier.Length == 0 ? "Please select a supplier." : $"{supplier} is not a supplier. Pick one with the ... button.");
            return;
        }
        if (_lines.Count == 0) { MessageWindow.ShowWarning(this, "Error", "Please add at least one item to the purchase order."); return; }
        if (_lines.Any(l => l.PaidQty <= 0)) { MessageWindow.ShowWarning(this, "Error", "Paid Qty/Weight must be more than zero on every line."); return; }
        _record["SupplierName"] = _store.Suppliers.First(s => s.Name.Equals(supplier, StringComparison.OrdinalIgnoreCase)).Name;
        _record["BusinessLocation"] = _location.SelectedItem as string ?? "";
        _record["DeliverTo"] = _deliverTo.SelectedItem as string ?? "";
        _record["DeliveryDate"] = _deliveryDate.SelectedDate ?? DateTime.Today;
        _record["Terms"] = _terms.Text.Trim();
        _record["Lines"] = _lines.ToList();
        _record["TotalAmount"] = _lines.Sum(l => l.SubTotal);
        _record["SendEmail"] = _sendEmail.IsChecked == true;
        _record["SendSms"] = _sendSms.IsChecked == true;
        if (_record.Raw("POStatus") is null) _record["POStatus"] = "Active";
        DialogResult = true;
    }
}

/// <summary>
/// Add New Offer (18_SetUp_Page3/0161): Offer Type with its ... picker (Manage Offer Type 0162), name, Active,
/// Applicable Only for coupons, Preference Weightage, start / end date, Is Repeated with the week days and times
/// (greyed until it is ticked), the business location and customer group choices, Save (F8) / Cancel.
/// </summary>
public sealed class OfferWindow : DialogBase
{
    private static readonly string[] Days = ["Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"];
    private readonly StoreData _store;
    private readonly SetUpRecord _record;
    private readonly bool _readOnly;
    private readonly TextBox _type, _name, _weight, _startTime, _endTime;
    private readonly CheckBox _active, _coupon, _repeated;
    private readonly DatePicker _start, _end;
    private readonly List<CheckBox> _days = [];
    private readonly RadioButton _allLocations, _someLocations, _allGroups, _someGroups, _collections;
    private readonly ListBox _locations;
    private List<string> _groups;
    // What the offer gives: the items or categories it is on, and the discount levels.
    private readonly ObservableCollection<OfferTarget> _targets = [];
    private readonly ObservableCollection<OfferLevel> _levels = [];
    private readonly StackPanel _rules = new() { Margin = new Thickness(8, 8, 8, 0) };
    private readonly CheckBox _repeatQuantity = new() { Content = "Repeat Discount on Quantity", Margin = new Thickness(0, 2, 0, 2) };

    private sealed record OfferTarget(string Key, string Name);
    private sealed class OfferLevel
    {
        public decimal Level { get; set; }
        public decimal Discount { get; set; }
        public bool IsPercent { get; set; }
    }

    public static SetUpRecord? Show(TablePageView page, SetUpRecord record, bool readOnly)
    {
        var w = new OfferWindow(page.Store, record, readOnly) { Owner = page.Owner };
        return w.ShowDialog() == true ? record : null;
    }

    private OfferWindow(StoreData store, SetUpRecord record, bool readOnly)
    {
        _store = store;
        _record = record;
        _readOnly = readOnly;
        Title = record.Text("OfferName").Length == 0 && !readOnly ? "Add New Offer" : readOnly ? "View Offer" : "Edit Offer";
        Width = 760; SizeToContent = SizeToContent.Height; ResizeMode = ResizeMode.NoResize; FontSize = 11;
        _groups = record.List("CustomerGroups").ToList();

        _type = FormBits.Box(260, record.Text("OfferType"), readOnly: true);
        _name = FormBits.Box(260, record.Text("OfferName"));
        _weight = FormBits.Box(110, record.Raw("PreferenceWeightage") is null ? "" : record.Number("PreferenceWeightage").ToString("0"));
        _active = new CheckBox { Content = "Active", IsChecked = record.Raw("IsActive") is null || record.Flag("IsActive"), Margin = new Thickness(10, 0, 10, 0), VerticalAlignment = VerticalAlignment.Center };
        _coupon = new CheckBox { Content = "Applicable Only for coupons", IsChecked = record.Flag("IsAppliedForCoupon"), VerticalAlignment = VerticalAlignment.Center };
        _start = new DatePicker { Width = 130, SelectedDate = record.Date("OfferStartDate") ?? DateTime.Today };
        _end = new DatePicker { Width = 130, SelectedDate = (record.Date("OfferEndDate") ?? DateTime.Today).Date };
        _start.SetResourceReference(StyleProperty, "HdDatePicker");
        _end.SetResourceReference(StyleProperty, "HdDatePicker");
        _repeated = new CheckBox { Content = "Is Repeated", IsChecked = record.Flag("IsRepeated"), Margin = new Thickness(0, 6, 0, 0) };
        var now = DateTime.Now.ToString("hh:mm tt", CultureInfo.InvariantCulture);
        _startTime = FormBits.Box(70, record.Text("RepeatedStartTime") is { Length: > 0 } st ? st : now);
        _endTime = FormBits.Box(70, record.Text("RepeatedEndTime") is { Length: > 0 } et ? et : now);

        var main = new StackPanel { Margin = new Thickness(8, 8, 8, 0) };
        main.Children.Add(FormBits.Line(FormBits.Label("Offer Type :", 110), _type, FormBits.Dots((_, _) => PickType())));
        main.Children.Add(FormBits.Line(FormBits.Label("Offer Name :", 110), _name, _active, _coupon));
        main.Children.Add(FormBits.Line(FormBits.Label("Preference Weightage :", 110), _weight));
        main.Children.Add(FormBits.Line(FormBits.Label("Offer Start Date :", 110), _start, FormBits.Label("Offer End Date :", 110), _end));

        var dayGrid = new UniformGrid { Columns = 4, Margin = new Thickness(4) };
        var chosen = record.Text("WeekDays").Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        foreach (var day in Days)
        {
            var box = new CheckBox { Content = day, IsChecked = chosen.Contains(day), Margin = new Thickness(0, 2, 12, 2) };
            _days.Add(box);
            dayGrid.Children.Add(box);
        }
        var dayPanel = new StackPanel();
        dayPanel.Children.Add(dayGrid);
        dayPanel.Children.Add(FormBits.Line(FormBits.Label("Start Time :"), _startTime, FormBits.Label("   End Time :"), _endTime));
        var dayBox = new GroupBox { Header = "Repeated Day", Content = dayPanel, Width = 360, Margin = new Thickness(10, 0, 0, 0) };
        _repeated.Checked += (_, _) => dayBox.IsEnabled = true;
        _repeated.Unchecked += (_, _) => dayBox.IsEnabled = false;
        dayBox.IsEnabled = _repeated.IsChecked == true;
        var repeatLine = FormBits.Line(FormBits.Label("", 110), _repeated, dayBox);
        main.Children.Add(repeatLine);

        var savedLocations = record.List("Locations");
        _allLocations = new RadioButton { Content = "Applicable To All Business Locations", IsChecked = savedLocations.Count == 0, Margin = new Thickness(4, 2, 0, 2) };
        _someLocations = new RadioButton { Content = "Applicable Only For Selected Business Locations", IsChecked = savedLocations.Count > 0, Margin = new Thickness(4, 2, 0, 2) };
        _locations = new ListBox { Height = 70, Margin = new Thickness(4) };
        foreach (var l in store.Locations) _locations.Items.Add(new CheckBox { Content = l.ShopName, IsChecked = savedLocations.Contains(l.ShopName) });
        _locations.IsEnabled = savedLocations.Count > 0;
        _someLocations.Checked += (_, _) => _locations.IsEnabled = true;
        _allLocations.Checked += (_, _) => _locations.IsEnabled = false;
        var locPanel = new StackPanel();
        locPanel.Children.Add(_allLocations);
        locPanel.Children.Add(_someLocations);
        locPanel.Children.Add(_locations);

        var groupsButton = new Button { Content = "Customer Groups...", Padding = new Thickness(6, 0, 6, 0), IsEnabled = _groups.Count > 0, Margin = new Thickness(10, 0, 0, 0) };
        groupsButton.SetResourceReference(StyleProperty, "PlainButton");
        groupsButton.Click += (_, _) => PickGroups();
        _allGroups = new RadioButton { GroupName = "groups", Content = "Applicable To All Customer Groups", IsChecked = _groups.Count == 0 && !record.Flag("ForCollections"), Margin = new Thickness(4, 2, 0, 2) };
        _someGroups = new RadioButton { GroupName = "groups", Content = "Applicable Only For Selected Customer Groups", IsChecked = _groups.Count > 0, VerticalAlignment = VerticalAlignment.Center };
        _collections = new RadioButton { GroupName = "groups", Content = "Applicable Only For Selected Customer Collections", IsChecked = record.Flag("ForCollections"), Margin = new Thickness(4, 2, 0, 2) };
        _someGroups.Checked += (_, _) => groupsButton.IsEnabled = true;
        _someGroups.Unchecked += (_, _) => groupsButton.IsEnabled = false;
        var groupPanel = new StackPanel();
        groupPanel.Children.Add(_allGroups);
        var someLine = FormBits.Line(_someGroups, groupsButton);
        someLine.Margin = new Thickness(4, 2, 0, 2);
        groupPanel.Children.Add(someLine);
        groupPanel.Children.Add(_collections);

        var lower = new Grid { Margin = new Thickness(8, 10, 8, 0) };
        lower.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        lower.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        var locBox = new GroupBox { Header = "Select Business Locations", Content = locPanel, Margin = new Thickness(0, 0, 4, 0) };
        var groupBox = new GroupBox { Header = "Select Customer Groups", Content = groupPanel, Margin = new Thickness(4, 0, 0, 0) };
        Grid.SetColumn(groupBox, 1);
        lower.Children.Add(locBox);
        lower.Children.Add(groupBox);

        var targetNames = record.Text("OfferType") == OfferEngine.OnCategory ? record.List("OfferCategories") : record.List("OfferItems");
        foreach (var key in targetNames)
            _targets.Add(new OfferTarget(key, store.Catalog.FindByCode(key) is { } item && record.Text("OfferType") == OfferEngine.OnItem ? item.Name : key));
        foreach (var tier in OfferTier.Read(record.Text("Tiers")))
            _levels.Add(new OfferLevel { Level = tier.Level, Discount = tier.Discount, IsPercent = tier.IsPercent });
        _repeatQuantity.IsChecked = record.Flag("IsRepeatDiscountOnQuantity");
        ShowRules();

        var buttons = FormBits.Line(FormBits.Green("Save (F8)", 79, Accept_Click), FormBits.Green(readOnly ? "Close" : "Cancel", 79, (_, _) => { }, cancel: true));
        buttons.HorizontalAlignment = HorizontalAlignment.Right;
        buttons.Margin = new Thickness(8);
        ((Button)buttons.Children[0]).IsEnabled = !readOnly;

        var root = new StackPanel();
        root.Children.Add(main);
        root.Children.Add(lower);
        root.Children.Add(_rules);
        root.Children.Add(buttons);
        if (readOnly) { main.IsEnabled = false; lower.IsEnabled = false; _rules.IsEnabled = false; }
        Content = new ScrollViewer { Content = root, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        MaxHeight = SystemParameters.WorkArea.Height;
        Loaded += (_, _) => _name.Focus();
    }

    /// <summary>The lower part for the offer type: items or categories, then Set Discount Level.</summary>
    private void ShowRules()
    {
        _rules.Children.Clear();
        var type = _type.Text;
        if (type.Length == 0) return;
        if (!OfferEngine.Applies(type))
        {
            _rules.Children.Add(new TextBlock { Text = $"{type} offers are saved, but billing does not apply them yet." });
            return;
        }
        _levelGrid = null;
        if (type is OfferEngine.BuyGetFree or OfferEngine.FreeOnInvoice)
        {
            ShowFreeItemRules(type == OfferEngine.FreeOnInvoice);
            return;
        }
        _repeatQuantity.Content = "Repeat Discount on Quantity";
        if (type != OfferEngine.OnInvoice)
        {
            var names = new ListBox { ItemsSource = _targets, DisplayMemberPath = "Name", Height = 70 };
            var add = new Button { Content = type == OfferEngine.OnItem ? "Add Item..." : "Add Category to list", Padding = new Thickness(6, 0, 6, 0) };
            var remove = new Button { Content = "Remove", Padding = new Thickness(6, 0, 6, 0), Margin = new Thickness(6, 0, 0, 0) };
            add.SetResourceReference(StyleProperty, "PlainButton");
            remove.SetResourceReference(StyleProperty, "PlainButton");
            add.Click += (_, _) => AddTarget();
            remove.Click += (_, _) => { if (names.SelectedItem is OfferTarget target) _targets.Remove(target); };
            _rules.Children.Add(FormBits.Line(add, remove));
            _rules.Children.Add(names);
        }
        _rules.Children.Add(new TextBlock { Text = "Set Discount Level", Margin = new Thickness(0, 6, 0, 2) });
        if (type == OfferEngine.OnItem) _rules.Children.Add(_repeatQuantity);
        var grid = new DataGrid
        {
            ItemsSource = _levels, AutoGenerateColumns = false, Height = 100, CanUserAddRows = true, CanUserDeleteRows = true,
        };
        grid.Columns.Add(new DataGridTextColumn { Header = type == OfferEngine.OnItem ? "Item Quantity" : "Invoice Amount", Binding = new Binding("Level"), Width = new DataGridLength(1, DataGridLengthUnitType.Star) });
        grid.Columns.Add(new DataGridTextColumn { Header = "Discount Amount", Binding = new Binding("Discount"), Width = 140 });
        grid.Columns.Add(new DataGridCheckBoxColumn { Header = "Is Percent", Binding = new Binding("IsPercent") { UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged }, Width = 80, ElementStyle = (Style)FindResource("GridCheck"), EditingElementStyle = (Style)FindResource("GridEditCheck") });
        _levelGrid = grid;
        _rules.Children.Add(grid);
    }

    private DataGrid? _levelGrid;

    // Boxes of Buy X get Y Free and Free Item On Invoice.
    private string _buyItem = "", _freeItem = "";
    private TextBox? _buyQuantity, _freeQuantity, _invoiceTotal;

    private StackPanel ItemLine(string label, string code, Action<string> picked)
    {
        var box = FormBits.Box(260, _store.Catalog.FindByCode(code)?.Name ?? code, readOnly: true);
        return FormBits.Line(FormBits.Label(label, 110), box, FormBits.Dots((_, _) =>
        {
            if (new DialogService().PickItem(_store, _store.Catalog) is not { } item) return;
            box.Text = item.Name;
            picked(item.Code);
        }));
    }

    private TextBox Amount(string label, string key)
    {
        var box = FormBits.Box(110, _record.Number(key) > 0 ? _record.Number(key).ToString("0.###") : "");
        _rules.Children.Add(FormBits.Line(FormBits.Label(label, 110), box));
        return box;
    }

    private void ShowFreeItemRules(bool onInvoice)
    {
        _buyItem = _record.Text("BuyItem");
        _freeItem = _record.Text("FreeItem");
        if (onInvoice)
        {
            _repeatQuantity.Content = "Repeat Discount on Invoice Amount";
            _rules.Children.Add(_repeatQuantity);
            _invoiceTotal = Amount("Invoice Total :", "InvoiceTotal");
        }
        else
        {
            _rules.Children.Add(ItemLine("Buy Item :", _buyItem, code => _buyItem = code));
            _buyQuantity = Amount("Item Quantity :", "BuyQuantity");
        }
        _rules.Children.Add(ItemLine("Free Item :", _freeItem, code => _freeItem = code));
        _freeQuantity = Amount("Free Item Quantity :", "FreeQuantity");
    }

    private static decimal Positive(TextBox? box) =>
        decimal.TryParse(box?.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out var v) && v > 0 ? v : 0;

    private void AddTarget()
    {
        if (_type.Text == OfferEngine.OnItem)
        {
            if (new DialogService().PickItem(_store, _store.Catalog) is { } item && _targets.All(t => t.Key != item.Code))
                _targets.Add(new OfferTarget(item.Code, item.Name));
            return;
        }
        var picker = new CategoryManagerWindow(_store, isPicker: true) { Owner = this };
        if (picker.ShowDialog() == true && picker.SelectedCategory?.Name is { Length: > 0 } category && _targets.All(t => t.Key != category))
            _targets.Add(new OfferTarget(category, category));
    }

    private void PickType()
    {
        var view = new TablePageView(_store, SetUpListSpecs.OfferTypes(), isPicker: true);
        var window = new TablePageWindow(view, 520, 460, isPicker: true) { Owner = this };
        if (window.ShowDialog() == true && view.SelectedRecord is { } type && type.Text("Name") != _type.Text)
        {
            _type.Text = type.Text("Name");
            _targets.Clear();
            _levels.Clear();
            ShowRules();
        }
    }

    private void PickGroups()
    {
        var form = new DetailFormWindow("Customer Groups",
            [new DetailSection(null, 0, _store.CustomerGroups.Select(g => new DetailField(g.Name, g.Name, _groups.Contains(g.Name).ToString(), DetailKind.Check)).ToArray())],
            acceptText: "OK (F8)") { Owner = this };
        if (form.ShowDialog() == true) _groups = _store.CustomerGroups.Where(g => form.Checked(g.Name)).Select(g => g.Name).ToList();
    }

    private static bool TryTime(string text, out TimeSpan time)
    {
        var ok = DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out var d);
        time = d.TimeOfDay;
        return ok;
    }

    protected override void Accept()
    {
        if (_readOnly) return;
        _levelGrid?.CommitEdit(DataGridEditingUnit.Row, true);
        var weight = int.TryParse(_weight.Text.Trim(), out var w) ? w : (int?)null;
        string? problem = null;
        var buyGet = _type.Text == OfferEngine.BuyGetFree;
        var freeOnBill = _type.Text == OfferEngine.FreeOnInvoice;
        var tiered = OfferEngine.Applies(_type.Text) && !buyGet && !freeOnBill;
        if (buyGet && (_buyItem.Length == 0 || Positive(_buyQuantity) == 0))
            problem = "Please choose the Buy Item and its quantity.";
        else if (freeOnBill && Positive(_invoiceTotal) == 0)
            problem = "Please enter the Invoice Total.";
        else if ((buyGet || freeOnBill) && (_freeItem.Length == 0 || Positive(_freeQuantity) == 0))
            problem = "Please choose the Free Item and its quantity.";
        else if (tiered && _type.Text != OfferEngine.OnInvoice && _targets.Count == 0)
            problem = _type.Text == OfferEngine.OnItem ? "Please add at least one item." : "Please add at least one category.";
        else if (tiered && (!_levels.Any(l => l.Discount > 0) || _levels.Any(l => l.Level < 0 || l.Discount < 0 || (l.IsPercent && l.Discount > 100))))
            problem = "Enter a discount level: the discount above 0, and a percent not above 100.";
        else if (weight is not null && _store.Table("offers").Any(o => o.Raw("PreferenceWeightage") is not null && o.Number("PreferenceWeightage") == weight
                     && weight != 0 && !o.Text("OfferName").Equals(_record.Text("OfferName"), StringComparison.OrdinalIgnoreCase)))
            problem = "This Preference Weightage is already in use.";
        else if (_type.Text.Length == 0) problem = "Please select the Offer Type.";
        else if (_name.Text.Trim().Length == 0) problem = "Offer Name cannot be empty.";
        else if (_weight.Text.Trim().Length > 0 && !int.TryParse(_weight.Text.Trim(), out _)) problem = "Preference Weightage must be a whole number.";
        else if (_start.SelectedDate is null || _end.SelectedDate is null) problem = "Please enter the offer start and end dates.";
        else if (_end.SelectedDate < _start.SelectedDate) problem = "Offer End Date cannot be before Offer Start Date.";
        else if (_repeated.IsChecked == true && !_days.Any(d => d.IsChecked == true)) problem = "Please tick at least one repeated day.";
        else if (_repeated.IsChecked == true && (!TryTime(_startTime.Text, out _) || !TryTime(_endTime.Text, out _))) problem = "Enter the start and end times like 09:30 AM.";
        else if (_someLocations.IsChecked == true && !_locations.Items.OfType<CheckBox>().Any(c => c.IsChecked == true)) problem = "Please tick at least one business location.";
        else if (_someGroups.IsChecked == true && _groups.Count == 0) problem = "Please choose the customer groups with the Customer Groups... button.";
        else if (_store.Table("offers").Any(o => o.Text("OfferName").Equals(_name.Text.Trim(), StringComparison.OrdinalIgnoreCase)
                     && !o.Text("OfferName").Equals(_record.Text("OfferName"), StringComparison.OrdinalIgnoreCase)))
            problem = $"An offer named {_name.Text.Trim()} already exists.";
        if (problem is not null) { MessageWindow.ShowWarning(this, "Error", problem); return; }

        _record["OfferType"] = _type.Text;
        _record["OfferName"] = _name.Text.Trim();
        _record["IsActive"] = _active.IsChecked == true;
        _record["IsAppliedForCoupon"] = _coupon.IsChecked == true;
        _record["PreferenceWeightage"] = _weight.Text.Trim().Length == 0 ? 0m : decimal.Parse(_weight.Text.Trim(), CultureInfo.InvariantCulture);
        _record["OfferStartDate"] = _start.SelectedDate!.Value;
        _record["OfferEndDate"] = _end.SelectedDate!.Value.Date.AddDays(1).AddSeconds(-1);
        _record["IsRepeated"] = _repeated.IsChecked == true;
        _record["WeekDays"] = _repeated.IsChecked == true ? string.Join(", ", _days.Where(d => d.IsChecked == true).Select(d => (string)d.Content)) : "";
        _record["RepeatedStartTime"] = _repeated.IsChecked == true ? _startTime.Text.Trim() : "";
        _record["RepeatedEndTime"] = _repeated.IsChecked == true ? _endTime.Text.Trim() : "";
        _record["Locations"] = _someLocations.IsChecked == true
            ? _locations.Items.OfType<CheckBox>().Where(c => c.IsChecked == true).Select(c => (string)c.Content).ToList() : new List<string>();
        _record["CustomerGroups"] = _someGroups.IsChecked == true ? _groups : new List<string>();
        _record["ForCollections"] = _collections.IsChecked == true;
        _record["OfferItems"] = _type.Text == OfferEngine.OnItem ? _targets.Select(t => t.Key).ToList() : new List<string>();
        _record["OfferCategories"] = _type.Text == OfferEngine.OnCategory ? _targets.Select(t => t.Key).ToList() : new List<string>();
        _record["Tiers"] = OfferTier.Write(_levels.Where(l => l.Discount > 0).Select(l => new OfferTier(l.Level, l.Discount, l.IsPercent)));
        _record["IsRepeatDiscountOnQuantity"] = (_type.Text == OfferEngine.OnItem || freeOnBill) && _repeatQuantity.IsChecked == true;
        _record["BuyItem"] = buyGet ? _buyItem : "";
        _record["BuyQuantity"] = buyGet ? Positive(_buyQuantity) : 0m;
        _record["FreeItem"] = buyGet || freeOnBill ? _freeItem : "";
        _record["FreeQuantity"] = buyGet || freeOnBill ? Positive(_freeQuantity) : 0m;
        _record["InvoiceTotal"] = freeOnBill ? Positive(_invoiceTotal) : 0m;
        DialogResult = true;
    }
}
