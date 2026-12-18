using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Win32;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

public enum StickerSheetMode { Add, Edit, View }

/// <summary>
/// Barcode Printing's sticker sheet form (16_Barcode_Printing/0135, 0136, 0137): "Add New Sticker Sheet Setting",
/// "Modify Sticker Sheet Setting" or "View Sticker Sheet Setting". Sizes are 0135 measured at 1019 px wide for a
/// 1920 px screen (1 screenshot px = 1.884 WPF units): 935 x 682.
/// Tool bar, eight tiles in four groups: Remove Item | Add Items From GRN | Add Items From Stock Transfer,
/// Add Items From Purchase Order, Add Items From Sales Invoice | Set Dates For All Items, Import Items From Excel |
/// Design Sticker Layout; "?" at the right. Only the first two and the last were readable on 0135; the others'
/// meanings are guesses from their pictures (see reports/barcode-printing-gap-list.md).
/// Left: Name, Description, Sticker Sheet Design Name with "..." (opens the Report Navigator on the Stickers group,
/// 0137) and the Add Item box (Barcode, Item Name ..., Search Code ...). Right: the margins in millimetres, Blank
/// Stickers, Stickers In one Row (4), Print each page as a separate Print Job, Ask for batch when adding the item and
/// Fill Field1 With Rate Card Text. Then the item grid and, at the bottom, Total Sticker Quantity, the Printer and
/// Print Preview (F5), Print, Save (F8), Cancel. Saving without a design says "You need to select a 'Sticker Layout'." (0136).
/// Built in code, so it has no XAML file.
/// </summary>
public sealed class StickerSheetWindow : DialogBase
{
    private const string TitleText = "Barcode Printing";
    private static readonly CultureInfo DateCulture = CultureInfo.GetCultureInfo("en-GB");

    private readonly StoreData _store;
    private readonly StickerSheetSetting? _original;
    private readonly StickerSheetMode _mode;
    private readonly CashRegisterInfo? _register;
    private readonly List<StickerLine> _lines;
    private readonly TextBox _name, _description, _design, _barcode, _itemName, _searchCode;
    private readonly TextBox _top, _left, _rows, _columns, _blank, _perRow;
    private readonly CheckBox _separateJobs, _askBatch;
    private readonly DataGrid _grid;
    private readonly TextBlock _total;
    private readonly ComboBox _printer;

    public StickerSheetWindow(StoreData store, StickerSheetSetting? setting, StickerSheetMode mode, CashRegisterInfo? register)
    {
        _store = store;
        _original = setting;
        _mode = setting is null ? StickerSheetMode.Add : mode;
        _register = register;
        _lines = setting?.Lines.Select(l => l.Copy()).ToList() ?? [];
        var readOnly = _mode == StickerSheetMode.View;

        Title = _mode switch
        {
            StickerSheetMode.Add => "Add New Sticker Sheet Setting",
            StickerSheetMode.View => "View Sticker Sheet Setting",
            _ => "Modify Sticker Sheet Setting",
        };
        SizeToContent = SizeToContent.Manual;
        Width = 935;
        Height = 682;
        MinWidth = 760;
        MinHeight = 520;
        ResizeMode = ResizeMode.CanResize;
        FontSize = 11;

        // ----- tool bar (0135: tiles 38 px, gaps between the groups) -----
        var tools = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        void Tile(string icon, string tip, Action click, bool enabled = true) =>
            tools.Children.Add(ReportParameterWindow.SmallTile(icon, tip, (_, _) => click(), enabled && !readOnly, 38));
        void Gap() => tools.Children.Add(new Border { Width = 26 });
        Tile("bp_remove_item", "Remove Item (Delete)", RemoveItem);
        Gap();
        Tile("bp_grn_import", "Add Items From GRN", ImportGrn);
        Gap();
        Tile("bp_transfer_import", "Add Items From Stock Transfer", ImportTransfer);
        Tile("bp_po_import", "Add Items From Purchase Order", () =>
            MessageWindow.ShowInfo(this, TitleText, "Purchase orders are not built yet, so there is nothing to add from."));
        Tile("bp_invoice_import", "Add Items From Sales Invoice", ImportInvoice);
        Gap();
        Tile("bp_set_dates", "Set Packaging Date, Batch Number And Expiry Date For All Items", SetDatesForAll);
        Tile("bp_excel_import", "Import Items From Excel (CSV)", ImportCsv);
        Gap();
        tools.Children.Add(ReportParameterWindow.SmallTile("bp_designer", "Design Sticker Layout", (_, _) => DesignLayout(), !readOnly, 38));
        var help = new Button { ToolTip = "Shortcut keys" };
        help.SetResourceReference(StyleProperty, "HelpTile");
        help.Click += (_, _) => MessageWindow.ShowInfo(this, TitleText,
            "Enter in Barcode, Item Name or Search Code adds the item. Adding an item again adds one to its quantity.\n" +
            "Delete removes the selected item. F5 Print Preview, F8 Save, Esc Cancel.");
        var toolBar = new DockPanel { Height = 45, Margin = new Thickness(4, 2, 8, 0) };
        DockPanel.SetDock(help, Dock.Right);
        toolBar.Children.Add(help);
        toolBar.Children.Add(tools);

        // ----- left: names and the Add Item box -----
        _name = Box(setting?.Name ?? "", 226, readOnly);
        _description = Box(setting?.Description ?? "", 226, readOnly);
        _design = Box(setting?.DesignName ?? "", 198, true);
        _design.Background = SystemColors.ControlLightLightBrush;
        _barcode = Box("", 246, readOnly);
        _itemName = Box("", 218, readOnly);
        _searchCode = Box("", 218, readOnly);
        _barcode.KeyDown += (_, e) => { if (e.Key == Key.Enter) { AddByBarcode(); e.Handled = true; } };
        _itemName.KeyDown += (_, e) => { if (e.Key == Key.Enter) { PickItem(byName: true); e.Handled = true; } };
        _searchCode.KeyDown += (_, e) => { if (e.Key == Key.Enter) { AddBySearchCode(); e.Handled = true; } };

        var names = new Grid { Width = 420, VerticalAlignment = VerticalAlignment.Top };
        names.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(180) });
        names.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        for (var i = 0; i < 4; i++) names.RowDefinitions.Add(new RowDefinition { Height = i == 3 ? GridLength.Auto : new GridLength(i == 2 ? 30 : 24) });
        Row(names, 0, "Sticker Sheet Setting Name  :", _name);
        Row(names, 1, "Sticker Sheet Setting Description :", _description);
        Row(names, 2, "Sticker Sheet Design Name :", WithBrowse(_design, PickDesign, !readOnly, 26));

        var addGrid = new Grid { Margin = new Thickness(4, 2, 4, 4) };
        addGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(104) });
        addGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        for (var i = 0; i < 3; i++) addGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(25) });
        Row(addGrid, 0, "Barcode :", _barcode);
        Row(addGrid, 1, "Item Name :", WithBrowse(_itemName, () => PickItem(byName: true), !readOnly, 28));
        Row(addGrid, 2, "Search Code :", WithBrowse(_searchCode, () => PickItem(byName: false), !readOnly, 28));
        var addItem = new GroupBox { Header = "Add Item", Content = addGrid, Margin = new Thickness(38, 2, 0, 0), Width = 372, HorizontalAlignment = HorizontalAlignment.Left };
        Grid.SetRow(addItem, 3);
        Grid.SetColumnSpan(addItem, 2);
        names.Children.Add(addItem);

        // ----- right: margins and switches -----
        _top = Small(setting?.TopMargin ?? 0, readOnly);
        _left = Small(setting?.LeftMargin ?? 0, readOnly);
        _rows = Small(setting?.RowGap ?? 0, readOnly);
        _columns = Small(setting?.ColumnGap ?? 0, readOnly);
        _blank = Small(setting?.BlankStickers ?? 0, readOnly);
        _perRow = Small(setting?.StickersInOneRow ?? 4, readOnly);
        var margins = new Grid { VerticalAlignment = VerticalAlignment.Top };
        margins.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
        margins.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        margins.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        for (var i = 0; i < 6; i++) margins.RowDefinitions.Add(new RowDefinition { Height = new GridLength(24.5) });
        MarginRow(margins, 0, "Additional Top Margin :", _top, true);
        MarginRow(margins, 1, "Additional Left Margin :", _left, true);
        MarginRow(margins, 2, "Distance In two rows :", _rows, true);
        MarginRow(margins, 3, "Distance In two columns :", _columns, true);
        MarginRow(margins, 4, "Blank Stickers :", _blank, false);
        MarginRow(margins, 5, "Stickers In one Row :", _perRow, false);

        _separateJobs = new CheckBox { Content = "Print each page as a separate Print Job", IsChecked = setting?.SeparatePrintJobs ?? false, IsEnabled = !readOnly, Margin = new Thickness(14, 4, 0, 0), VerticalAlignment = VerticalAlignment.Top };
        _askBatch = new CheckBox { Content = "Ask for batch when adding the item", IsChecked = setting?.AskForBatch ?? false, IsEnabled = !readOnly, VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(0, 0, 0, 4) };
        var fill = new Button { Content = "Fill Field1 With Rate Card Text", Width = 205, Height = 21, IsEnabled = !readOnly, VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(0, 0, 0, 2) };
        fill.SetResourceReference(StyleProperty, "PlainButton");
        fill.Click += (_, _) => FillField1();

        var right = new Grid { Margin = new Thickness(8, 0, 0, 0) };
        right.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        right.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        right.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        right.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        var marginsRow = new StackPanel { Orientation = Orientation.Horizontal };
        marginsRow.Children.Add(margins);
        marginsRow.Children.Add(_separateJobs);
        Grid.SetColumnSpan(marginsRow, 2);
        right.Children.Add(marginsRow);
        Grid.SetRow(_askBatch, 1);
        right.Children.Add(_askBatch);
        Grid.SetRow(fill, 1);
        Grid.SetColumn(fill, 1);
        fill.Margin = new Thickness(0, 0, 48, 2);
        right.Children.Add(fill);

        var top = new Grid { Height = 196, Margin = new Thickness(8, 4, 8, 6) };
        top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        top.Children.Add(names);
        Grid.SetColumn(right, 1);
        top.Children.Add(right);

        // ----- the item grid (0135: grey ground, two-line bold headers) -----
        _grid = new DataGrid
        {
            AutoGenerateColumns = false, CanUserAddRows = false, CanUserDeleteRows = false, CanUserSortColumns = false,
            CanUserResizeRows = false, SelectionMode = DataGridSelectionMode.Single, IsReadOnly = readOnly,
            HeadersVisibility = DataGridHeadersVisibility.Column, ColumnHeaderHeight = 41, RowHeight = 22, FontSize = 12,
            Background = new SolidColorBrush(Color.FromRgb(0xAB, 0xAB, 0xAB)), RowBackground = Brushes.White,
            AlternatingRowBackground = Brushes.White, GridLinesVisibility = DataGridGridLinesVisibility.All,
            HorizontalGridLinesBrush = Brushes.LightGray, VerticalGridLinesBrush = Brushes.LightGray, BorderThickness = new Thickness(1),
        };
        _grid.SetResourceReference(BorderBrushProperty, "PanelBorderBrush");
        _grid.ColumnHeaderStyle = HeaderStyle();
        GridColumn("SNo.", nameof(StickerLine.SNo), 94, true);
        GridColumn("Barcode", nameof(StickerLine.Barcode), 104, true);
        GridColumn("Item", nameof(StickerLine.ItemName), 132, true);
        GridColumn("Quantity", nameof(StickerLine.Quantity), 100, false, number: true);
        GridColumn("Packaging\nDate", nameof(StickerLine.PackagingDate), 100, false, date: true);
        GridColumn("Batch\nNumber", nameof(StickerLine.BatchNumber), 100, false);
        GridColumn("Expiry\nDate", nameof(StickerLine.ExpiryDate), 98, false, date: true);
        GridColumn("Sticker\nField1", nameof(StickerLine.StickerField1), 102, false);
        GridColumn("Sticker\nField2", nameof(StickerLine.StickerField2), 102, false);
        _grid.RowEditEnding += (_, _) => Dispatcher.BeginInvoke(UpdateTotal);
        _grid.CellEditEnding += (_, _) => Dispatcher.BeginInvoke(UpdateTotal);
        _grid.PreviewKeyDown += (_, e) =>
        {
            if (e.Key == Key.Delete && !readOnly && !IsEditingCell()) { RemoveItem(); e.Handled = true; }
        };

        // ----- footer -----
        _total = new TextBlock { HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 6, 160, 4) };
        _printer = new ComboBox { Width = 290, Height = 21, VerticalContentAlignment = VerticalAlignment.Center };
        foreach (var p in ReportPrinting.Printers()) _printer.Items.Add(p);
        var wanted = setting?.Printer is { Length: > 0 } saved ? saved : ReportPrinting.DefaultPrinter();
        if (!_printer.Items.Contains(wanted) && wanted.Length > 0) _printer.Items.Insert(0, wanted);
        _printer.SelectedItem = wanted;
        if (_printer.SelectedIndex < 0 && _printer.Items.Count > 0) _printer.SelectedIndex = 0;

        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 0, 6, 6) };
        buttons.Children.Add(new TextBlock { Text = "Printer :", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 8, 0) });
        buttons.Children.Add(_printer);
        buttons.Children.Add(new Border { Width = 14 });
        buttons.Children.Add(GreenButton("Print Preview (F5)", 107, (_, _) => PrintPreview()));
        buttons.Children.Add(GreenButton("Print", 77, (_, _) => Print()));
        var save = GreenButton("Save (F8)", 77, Accept_Click);
        save.IsEnabled = !readOnly;
        buttons.Children.Add(save);
        var cancel = GreenButton("Cancel", 72, (_, _) => DialogResult = false);
        cancel.IsCancel = true;
        buttons.Children.Add(cancel);

        var footer = new StackPanel();
        footer.Children.Add(_total);
        footer.Children.Add(buttons);

        var root = new DockPanel { Background = Brushes.White };
        DockPanel.SetDock(toolBar, Dock.Top);
        DockPanel.SetDock(top, Dock.Top);
        DockPanel.SetDock(footer, Dock.Bottom);
        root.Children.Add(toolBar);
        root.Children.Add(top);
        root.Children.Add(footer);
        root.Children.Add(_grid);
        Content = root;

        PreviewKeyDown += (_, e) =>
        {
            if (e.Key == Key.F5 && Keyboard.Modifiers == ModifierKeys.None) { PrintPreview(); e.Handled = true; }
        };
        Loaded += (_, _) => (readOnly ? (UIElement)_grid : _mode == StickerSheetMode.Add ? _name : _barcode).Focus();
        RefreshLines();
    }

    /// <summary>
    /// "Print Barcode Labels" of the GRN and Manage Stock screens: a new sticker sheet form that already holds the items,
    /// one sticker per unit (a part unit counts as one). Saving it adds a sticker sheet setting to Barcode Printing.
    /// </summary>
    public static void OpenForItems(Window owner, StoreData store, IEnumerable<(Product Product, decimal Quantity)> items, CashRegisterInfo? register)
    {
        var form = new StickerSheetWindow(store, null, StickerSheetMode.Add, register) { Owner = owner };
        foreach (var (product, quantity) in items) form.AddProduct(product, Whole(Math.Max(1, quantity)), ask: false);
        form.ShowDialog();
    }

    /// <summary>The setting that was saved, once Save closed the form.</summary>
    public StickerSheetSetting? Saved { get; private set; }

    // ----- Save (F8), Print Preview (F5), Print -----

    protected override void Accept()
    {
        if (_mode == StickerSheetMode.View) return;
        _grid.CommitEdit(DataGridEditingUnit.Row, true);
        if (Collect() is not { } setting) return;
        if (_store.SaveStickerSheet(setting, _original) is { } error)
        {
            MessageWindow.ShowWarning(this, TitleText, error);
            if (setting.DesignName.Length == 0) PickDesign();
            else _name.Focus();
            return;
        }
        Saved = setting;
        DialogResult = true;
    }

    private void PrintPreview()
    {
        if (Ready() is not { } ready) return;
        var (setting, design) = ready;
        new PrintPreviewWindow(design.Name, () => Render(design, setting), SelectedPrinter) { Owner = this }.ShowDialog();
    }

    private void Print()
    {
        if (Ready() is not { } ready) return;
        var (setting, design) = ready;
        try
        {
            if (ReportPrinting.Print(() => Render(design, setting), SelectedPrinter, $"Stickers - {setting.Name}", setting.SeparatePrintJobs) is { } error)
                MessageWindow.ShowWarning(this, TitleText, error);
        }
        catch (LayoutException ex)
        {
            MessageWindow.ShowWarning(this, TitleText, $"The sticker layout could not be printed. {ex.Message}");
        }
    }

    private static IReadOnlyList<FrameworkElement> Render(ReportDefinition design, StickerSheetSetting setting) =>
        ReportRenderer.RenderStickers(LayoutDocument.Parse(design.LayoutXml), setting, ReportQueries.StickerRecords(setting));

    /// <summary>The form as a setting with its design, ready to preview or print; warns and gives null when it is not.</summary>
    private (StickerSheetSetting, ReportDefinition)? Ready()
    {
        _grid.CommitEdit(DataGridEditingUnit.Row, true);
        if (Collect() is not { } setting) return null;
        if (setting.DesignName.Length == 0 || _store.Reports.Find(setting.DesignName) is not { } design)
        {
            MessageWindow.ShowWarning(this, TitleText, "You need to select a 'Sticker Layout'.");
            return null;
        }
        if (setting.TotalQuantity <= 0)
        {
            MessageWindow.ShowWarning(this, TitleText, "Add an item to print its stickers.");
            _barcode.Focus();
            return null;
        }
        try
        {
            LayoutDocument.Parse(design.LayoutXml);
        }
        catch (LayoutException ex)
        {
            MessageWindow.ShowWarning(this, TitleText, $"The sticker layout \"{design.Name}\" has an error. {ex.Message}");
            return null;
        }
        return (setting, design);
    }

    private string SelectedPrinter => _printer.SelectedItem as string ?? ReportPrinting.DefaultPrinter();

    /// <summary>Reads the form into a new setting; warns and gives null when a number is not valid.</summary>
    private StickerSheetSetting? Collect()
    {
        if (!Millimetres(_top, "Additional Top Margin", out var top) || !Millimetres(_left, "Additional Left Margin", out var left) ||
            !Millimetres(_rows, "Distance In two rows", out var rows) || !Millimetres(_columns, "Distance In two columns", out var columns))
            return null;
        if (!Count(_blank, "Blank Stickers", 0, out var blank) || !Count(_perRow, "Stickers In one Row", 1, out var perRow)) return null;
        if (_lines.Any(l => l.Quantity < 0))
        {
            MessageWindow.ShowWarning(this, TitleText, "A sticker quantity cannot be less than 0.");
            return null;
        }
        var setting = new StickerSheetSetting
        {
            Name = _name.Text.Trim(), Description = _description.Text.Trim(), DesignName = _design.Text.Trim(),
            TopMargin = top, LeftMargin = left, RowGap = rows, ColumnGap = columns, BlankStickers = blank, StickersInOneRow = perRow,
            SeparatePrintJobs = _separateJobs.IsChecked == true, AskForBatch = _askBatch.IsChecked == true, Printer = SelectedPrinter,
        };
        setting.Lines.AddRange(_lines.Select(l => l.Copy()));
        return setting;
    }

    private bool Millimetres(TextBox box, string label, out decimal value)
    {
        if (TryParseAmount(box.Text.Trim().Length == 0 ? "0" : box.Text, out value) && value >= 0 && value <= 500) return true;
        MessageWindow.ShowWarning(this, TitleText, $"Enter {label} in millimetres, from 0 to 500.");
        box.Focus();
        box.SelectAll();
        return false;
    }

    private bool Count(TextBox box, string label, int min, out int value)
    {
        if (int.TryParse(box.Text.Trim().Length == 0 ? min.ToString(CultureInfo.InvariantCulture) : box.Text.Trim(), out value) && value >= min && value <= 100) return true;
        MessageWindow.ShowWarning(this, TitleText, $"Enter {label} as a whole number from {min} to 100.");
        box.Focus();
        box.SelectAll();
        return false;
    }

    // ----- adding items -----

    private void AddByBarcode()
    {
        var text = _barcode.Text.Trim();
        if (text.Length == 0) return;
        if ((_store.Catalog.FindByBarcode(text) ?? _store.Catalog.FindByCode(text)) is not { } product)
        {
            MessageWindow.ShowWarning(this, TitleText, $"No item has the barcode \"{text}\".");
            _barcode.SelectAll();
            return;
        }
        AddProduct(product);
    }

    private void AddBySearchCode()
    {
        var text = _searchCode.Text.Trim();
        if (text.Length == 0) { PickItem(byName: false); return; }
        var product = _store.Catalog.AllForManager().FirstOrDefault(p => string.Equals(p.SearchCode, text, StringComparison.OrdinalIgnoreCase));
        if (product is null) { PickItem(byName: false); return; }
        AddProduct(product);
    }

    /// <summary>The item picker over every item, starting at the item whose name (or search code) matches what is typed.</summary>
    private void PickItem(bool byName)
    {
        var typed = (byName ? _itemName : _searchCode).Text.Trim();
        var all = _store.Catalog.AllForManager();
        IReadOnlyList<Product> rows = typed.Length == 0 ? all : _store.Catalog.Search(typed, max: 500, includeNotForSale: true);
        if (rows.Count == 0) rows = all;
        var columns = new List<ReportColumn>();
        if (byName)
        {
            columns.Add(new ReportColumn("Item Name", nameof(Product.Name), 260));
            columns.Add(new ReportColumn("Barcode", nameof(Product.Barcode), 130));
            columns.Add(new ReportColumn("Sales Price", nameof(Product.Price), 90, true, "N2"));
        }
        else
        {
            columns.Add(new ReportColumn("Search Code", nameof(Product.SearchCode), 110));
            columns.Add(new ReportColumn("Item Name", nameof(Product.Name), 260));
            columns.Add(new ReportColumn("Barcode", nameof(Product.Barcode), 130));
        }
        var picker = new PickerWindow(byName ? "Select Item" : "Select Item By Search Code", columns, rows.ToList(), r => ((Product)r).Code, null) { Owner = this };
        if (picker.ShowDialog() != true || picker.SelectedName is not { } code || _store.Catalog.FindByCode(code) is not { } product) return;
        AddProduct(product);
    }

    /// <summary>Adds one sticker of the item, or one more when the same item and batch is already in the list.</summary>
    private void AddProduct(Product product, int quantity = 1, string batch = "", DateTime? expiry = null, bool ask = true)
    {
        if (ask && _askBatch.IsChecked == true && _store.Catalog.IsBatchItem(product))
        {
            var picker = new BatchPickerWindow(product, _store.Catalog.BatchesOf(product)) { Owner = this };
            if (picker.ShowDialog() != true || picker.Picked is not { } picked) return;
            batch = picked.BatchNo;
            expiry = picked.ExpiryDate;
        }
        var line = _lines.FirstOrDefault(l => l.Item.Code == product.Code && l.BatchNumber == batch);
        if (line is null)
        {
            line = new StickerLine { Item = product, Quantity = 0, BatchNumber = batch, ExpiryDate = expiry };
            _lines.Add(line);
        }
        line.Quantity += Math.Max(1, quantity);
        _barcode.Clear();
        _itemName.Clear();
        _searchCode.Clear();
        RefreshLines(line);
        _barcode.Focus();
    }

    private void RemoveItem()
    {
        if (_grid.SelectedItem is not StickerLine line) return;
        var index = _grid.SelectedIndex;
        _lines.Remove(line);
        RefreshLines(_lines.Count == 0 ? null : _lines[Math.Min(index, _lines.Count - 1)]);
    }

    private void ImportGrn()
    {
        if (_store.Grns.Count == 0)
        {
            MessageWindow.ShowInfo(this, TitleText, "There are no GRNs to add items from.");
            return;
        }
        var rows = _store.Grns.OrderByDescending(g => g.Date)
            .Select(g => new DocumentRow(g.Number, g.Date, g.Supplier?.Name ?? "", g.Lines.Count, g)).ToList();
        if (PickDocument("Select GRN", "GRN Number", "Supplier", rows) is not Grn grn) return;
        foreach (var l in grn.Lines.Where(l => l.Quantity > 0)) AddProduct(l.Product, Whole(l.Quantity), ask: false);
    }

    private void ImportTransfer()
    {
        var transfers = _store.StockDocuments.Where(d => d.Type == StockDocumentType.StockTransfer).ToList();
        if (transfers.Count == 0)
        {
            MessageWindow.ShowInfo(this, TitleText, "There are no stock transfers to add items from.");
            return;
        }
        var rows = transfers.OrderByDescending(d => d.Date)
            .Select(d => new DocumentRow(d.Number, d.Date, $"{d.FromWarehouse} > {d.ToWarehouse}", d.Lines.Count, d)).ToList();
        if (PickDocument("Select Stock Transfer", "Transfer Number", "Warehouses", rows) is not StockDocument document) return;
        foreach (var l in document.Lines.Where(l => l.Quantity > 0)) AddProduct(l.Product, Whole(l.Quantity), ask: false);
    }

    private void ImportInvoice()
    {
        var register = _register ?? _store.Locations.SelectMany(l => l.Registers).FirstOrDefault();
        if (register is null) return;
        var picker = new SalesInvoiceManagerWindow(new SalesInvoiceManagerContext(_store, [], register), isPicker: true) { Owner = this };
        if (picker.ShowDialog() != true || picker.SelectedInvoice is not { } invoice) return;
        foreach (var l in invoice.Lines.Where(l => l.Quantity > 0)) AddProduct(l.Product, Whole(l.Quantity), ask: false);
    }

    /// <summary>A GRN or stock transfer in the document picker (public so the picker's bindings can read it).</summary>
    public sealed record DocumentRow(string Number, DateTime Date, string Detail, int Items, object Document)
    {
        public string DateText => Date.ToString("dd/MM/yyyy", DateCulture);
    }

    private object? PickDocument(string title, string numberHeader, string detailHeader, List<DocumentRow> rows)
    {
        IReadOnlyList<ReportColumn> columns =
        [
            new(numberHeader, nameof(DocumentRow.Number), 130), new("Date", nameof(DocumentRow.DateText), 90),
            new(detailHeader, nameof(DocumentRow.Detail), 200), new("Items", nameof(DocumentRow.Items), 60, true),
        ];
        var picker = new PickerWindow(title, columns, rows, r => ((DocumentRow)r).Number, null) { Owner = this };
        if (picker.ShowDialog() != true || picker.SelectedName is not { } number) return null;
        return rows.FirstOrDefault(r => r.Number == number)?.Document;
    }

    /// <summary>Stickers are whole: a part quantity (2.5 kg) gives one sticker per started unit.</summary>
    private static int Whole(decimal quantity) => (int)Math.Min(10000, Math.Ceiling(quantity));

    private void SetDatesForAll()
    {
        if (_lines.Count == 0)
        {
            MessageWindow.ShowInfo(this, TitleText, "Add an item first.");
            return;
        }
        var form = new FieldFormWindow("Set Dates For All Items",
        [
            new FormField("Packaging Date (dd/MM/yyyy)", DateTime.Today.ToString("dd/MM/yyyy", DateCulture)),
            new FormField("Batch Number"),
            new FormField("Expiry Date (dd/MM/yyyy)"),
        ], false, fields =>
        {
            if (fields[0].Value.Trim().Length > 0 && !TryDate(fields[0].Value, out _)) return "Enter the Packaging Date as dd/MM/yyyy.";
            if (fields[2].Value.Trim().Length > 0 && !TryDate(fields[2].Value, out _)) return "Enter the Expiry Date as dd/MM/yyyy.";
            return null;
        }) { Owner = this };
        if (form.ShowDialog() != true) return;
        var packaging = TryDate(form.Fields[0].Value, out var p) ? p : (DateTime?)null;
        var batch = form.Fields[1].Value.Trim();
        var expiry = TryDate(form.Fields[2].Value, out var x) ? x : (DateTime?)null;
        foreach (var l in _lines)
        {
            if (packaging is not null) l.PackagingDate = packaging;
            if (batch.Length > 0) l.BatchNumber = batch;
            if (expiry is not null) l.ExpiryDate = expiry;
        }
        RefreshLines(_grid.SelectedItem as StickerLine);
    }

    private static bool TryDate(string text, out DateTime date) =>
        DateTime.TryParseExact(text.Trim(), ["dd/MM/yyyy", "d/M/yyyy", "dd-MM-yyyy", "yyyy-MM-dd"], DateCulture, DateTimeStyles.None, out date);

    /// <summary>
    /// Adds items from a CSV file saved from Excel: Barcode, Quantity, Packaging Date, Batch Number, Expiry Date,
    /// Sticker Field1, Sticker Field2 (a header row is skipped). Cancelling the file picker offers a template.
    /// </summary>
    private void ImportCsv()
    {
        var open = new OpenFileDialog { Title = "Import Items From Excel", Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*" };
        if (open.ShowDialog(this) != true)
        {
            if (MessageWindow.Confirm(this, TitleText, "Save an empty template to fill in Excel?")) SaveTemplate();
            return;
        }
        string[] rows;
        try
        {
            rows = File.ReadAllLines(open.FileName);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageWindow.ShowWarning(this, TitleText, $"The file could not be read: {ex.Message}");
            return;
        }
        var added = 0;
        var missing = new List<string>();
        foreach (var raw in rows)
        {
            var cells = SplitCsv(raw);
            if (cells.Count == 0 || cells[0].Trim().Length == 0 || cells[0].Trim().Equals("Barcode", StringComparison.OrdinalIgnoreCase)) continue;
            var code = cells[0].Trim();
            if ((_store.Catalog.FindByBarcode(code) ?? _store.Catalog.FindByCode(code)) is not { } product) { missing.Add(code); continue; }
            var quantity = cells.Count > 1 && int.TryParse(cells[1].Trim(), out var q) && q > 0 ? q : 1;
            var batch = cells.Count > 3 ? cells[3].Trim() : "";
            DateTime? expiry = cells.Count > 4 && TryDate(cells[4], out var e) ? e : null;
            AddProduct(product, quantity, batch, expiry, ask: false);
            var line = _lines.First(l => l.Item.Code == product.Code && l.BatchNumber == batch);
            if (cells.Count > 2 && TryDate(cells[2], out var p)) line.PackagingDate = p;
            if (cells.Count > 5) line.StickerField1 = cells[5].Trim();
            if (cells.Count > 6) line.StickerField2 = cells[6].Trim();
            added++;
        }
        RefreshLines(_grid.SelectedItem as StickerLine);
        var note = missing.Count == 0 ? "" : $"\nThese barcodes were not found: {string.Join(", ", missing.Take(10))}{(missing.Count > 10 ? "..." : "")}";
        MessageWindow.ShowInfo(this, TitleText, $"{added} row(s) were added.{note}");
    }

    private void SaveTemplate()
    {
        var save = new SaveFileDialog { Title = "Save Template", FileName = "Sticker Items.csv", Filter = "CSV files (*.csv)|*.csv" };
        if (save.ShowDialog(this) != true) return;
        try
        {
            File.WriteAllText(save.FileName, "Barcode,Quantity,Packaging Date,Batch Number,Expiry Date,Sticker Field1,Sticker Field2\r\n");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageWindow.ShowWarning(this, TitleText, $"The file could not be written: {ex.Message}");
        }
    }

    private static List<string> SplitCsv(string line)
    {
        var cells = new List<string>();
        var cell = new System.Text.StringBuilder();
        var quoted = false;
        for (var i = 0; i < line.Length; i++)
        {
            var c = line[i];
            if (quoted)
            {
                if (c == '"' && i + 1 < line.Length && line[i + 1] == '"') { cell.Append('"'); i++; }
                else if (c == '"') quoted = false;
                else cell.Append(c);
            }
            else if (c == '"') quoted = true;
            else if (c == ',') { cells.Add(cell.ToString()); cell.Clear(); }
            else cell.Append(c);
        }
        cells.Add(cell.ToString());
        return cells;
    }

    /// <summary>Fills Sticker Field1 of every line with the item's rate card text: its MRP and our price.</summary>
    private void FillField1()
    {
        _grid.CommitEdit(DataGridEditingUnit.Row, true);
        foreach (var l in _lines)
            l.StickerField1 = l.Item.Mrp > l.Item.Price
                ? $"MRP {l.Item.Mrp.ToString("0.00", CultureInfo.InvariantCulture)} Our Price {l.Item.Price.ToString("0.00", CultureInfo.InvariantCulture)}"
                : $"Price {l.Item.Price.ToString("0.00", CultureInfo.InvariantCulture)}";
        RefreshLines(_grid.SelectedItem as StickerLine);
    }

    // ----- design -----

    private void PickDesign()
    {
        if (_mode == StickerSheetMode.View) return;
        var navigator = new ReportNavigatorWindow(_store, "Stickers", _design.Text.Trim().Length == 0 ? null : _design.Text.Trim()) { Owner = this };
        if (navigator.ShowDialog() == true && navigator.SelectedReport is { } report) _design.Text = report.Name;
    }

    private void DesignLayout()
    {
        if (_store.Reports.Find(_design.Text.Trim()) is not { } design)
        {
            MessageWindow.ShowWarning(this, TitleText, "You need to select a 'Sticker Layout'.");
            PickDesign();
            return;
        }
        EditDesign(this, _store, design);
    }

    /// <summary>Opens the layout designer on a sticker design and keeps the saved layout (a sticker design cannot be left without one).</summary>
    public static void EditDesign(Window owner, StoreData store, ReportDefinition design)
    {
        var designer = new ReportLayoutDesignerWindow(design.Name, design.LayoutXml, ReportQueries.StickerFields, laser: false) { Owner = owner };
        if (designer.ShowDialog() != true) return;
        if (designer.LayoutXml.Trim().Length == 0)
        {
            MessageWindow.ShowWarning(owner, TitleText, "A sticker design needs a layout, so the old layout was kept.");
            return;
        }
        design.LayoutXml = designer.LayoutXml;
        store.PersistReport(design);
    }

    // ----- helpers -----

    private void RefreshLines(StickerLine? select = null)
    {
        for (var i = 0; i < _lines.Count; i++) _lines[i].SNo = i + 1;
        _grid.ItemsSource = null;
        _grid.ItemsSource = _lines;
        if (select is not null)
        {
            _grid.SelectedItem = select;
            _grid.ScrollIntoView(select);
        }
        UpdateTotal();
    }

    private void UpdateTotal() => _total.Text = $"Total Sticker Quantity :   {_lines.Sum(l => l.Quantity)}";

    /// <summary>True while a cell's text box has the keyboard, so Delete edits the text and does not remove the line.</summary>
    private static bool IsEditingCell()
    {
        for (var d = Keyboard.FocusedElement as DependencyObject; d is not null; d = VisualTreeHelper.GetParent(d))
            if (d is DataGridCell cell) return cell.IsEditing;
        return false;
    }

    private void GridColumn(string header, string path, double width, bool readOnly, bool number = false, bool date = false)
    {
        var binding = new Binding(path) { Mode = readOnly ? BindingMode.OneWay : BindingMode.TwoWay, UpdateSourceTrigger = UpdateSourceTrigger.LostFocus };
        if (date)
        {
            binding.StringFormat = "dd/MM/yyyy";
            binding.ConverterCulture = DateCulture;
            binding.TargetNullValue = "";
        }
        var column = new DataGridTextColumn { Header = header, Binding = binding, Width = width, IsReadOnly = readOnly };
        if (number)
        {
            var style = new Style(typeof(TextBlock));
            style.Setters.Add(new Setter(TextBlock.HorizontalAlignmentProperty, HorizontalAlignment.Right));
            style.Setters.Add(new Setter(TextBlock.MarginProperty, new Thickness(0, 0, 4, 0)));
            column.ElementStyle = style;
        }
        _grid.Columns.Add(column);
    }

    private static Style HeaderStyle()
    {
        var style = new Style(typeof(System.Windows.Controls.Primitives.DataGridColumnHeader));
        style.Setters.Add(new Setter(FontWeightProperty, FontWeights.Bold));
        style.Setters.Add(new Setter(FontSizeProperty, 15.0));
        style.Setters.Add(new Setter(ForegroundProperty, new SolidColorBrush(Color.FromRgb(0x77, 0x77, 0x77))));
        style.Setters.Add(new Setter(BackgroundProperty, new SolidColorBrush(Color.FromRgb(0xE4, 0xE4, 0xE4))));
        style.Setters.Add(new Setter(BorderBrushProperty, new SolidColorBrush(Color.FromRgb(0xC8, 0xC8, 0xC8))));
        style.Setters.Add(new Setter(BorderThicknessProperty, new Thickness(0, 0, 1, 1)));
        style.Setters.Add(new Setter(PaddingProperty, new Thickness(5, 0, 2, 0)));
        style.Setters.Add(new Setter(VerticalContentAlignmentProperty, VerticalAlignment.Center));
        return style;
    }

    private static TextBox Box(string text, double width, bool readOnly)
    {
        var box = new TextBox { Text = text, Width = width, Height = 20, IsReadOnly = readOnly, VerticalContentAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Left };
        box.SetResourceReference(StyleProperty, "FormBox");
        return box;
    }

    private static TextBox Small(decimal value, bool readOnly)
    {
        var box = Box(value.ToString("0.##", CultureInfo.CurrentCulture), 43, readOnly);
        box.GotKeyboardFocus += (_, _) => box.SelectAll();
        return box;
    }

    private static TextBox Small(int value, bool readOnly) => Small((decimal)value, readOnly);

    private static FrameworkElement WithBrowse(TextBox box, Action click, bool enabled, double gap)
    {
        var panel = new StackPanel { Orientation = Orientation.Horizontal };
        panel.Children.Add(box);
        var browse = new Button { Content = "...", Width = 22, Height = 20, Margin = new Thickness(gap - 22 > 0 ? 6 : 3, 0, 0, 0), IsEnabled = enabled, Focusable = false };
        browse.SetResourceReference(StyleProperty, "PlainButton");
        browse.Click += (_, _) => click();
        panel.Children.Add(browse);
        return panel;
    }

    private static void Row(Grid grid, int row, string label, FrameworkElement field)
    {
        var text = new TextBlock { Text = label, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 6, 0) };
        Grid.SetRow(text, row);
        grid.Children.Add(text);
        field.VerticalAlignment = VerticalAlignment.Center;
        Grid.SetRow(field, row);
        Grid.SetColumn(field, 1);
        grid.Children.Add(field);
    }

    private static void MarginRow(Grid grid, int row, string label, TextBox box, bool millimetres)
    {
        Row(grid, row, label, box);
        if (!millimetres) return;
        var unit = new TextBlock { Text = "Millimeters", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(6, 0, 0, 0) };
        Grid.SetRow(unit, row);
        Grid.SetColumn(unit, 2);
        grid.Children.Add(unit);
    }

    private static Button GreenButton(string text, double width, RoutedEventHandler click)
    {
        var button = new Button { Content = text, Width = width, Height = 23, Margin = new Thickness(4, 0, 0, 0) };
        button.SetResourceReference(StyleProperty, "DialogButton");
        button.Click += click;
        return button;
    }
}
