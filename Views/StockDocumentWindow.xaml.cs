using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>
/// Stock Correction (09_Stock/0073) and Warehouse To Warehouse Stock Transfer (0075-0079), one window in two modes.
/// Items are added by barcode, item name, search code, the Item Grid (F9) or Add All Items. Correction: each line's
/// Actual Stock is the count (scanning an item again adds 1), System Stock is the counted warehouse's stock and
/// Missing Stock = System - Actual; saving moves the difference into the location's stock correction warehouse.
/// Transfer: each line's Transfer Qty moves from the From warehouse to the To warehouse. Hold keeps the document for
/// later (Pick Held Document tile) and moves no stock.
/// Keys: F2 change quantity, F3 search item (transfer) / remove all (correction), F4 remove, F5 save and print,
/// F6 barcode (transfer) / hold and print (correction), F7 hold, F8 save, F9 item grid, Esc cancel.
/// </summary>
public partial class StockDocumentWindow : DialogBase
{
    private readonly SetUpContext _context;
    private readonly StockDocumentType _type;
    private readonly ObservableCollection<StockDocumentLine> _lines = [];
    private BusinessLocation _location;
    private string _number;
    private DateTime _date = DateTime.Now;
    private Warehouse? _from;          // transfer: source; correction: the warehouse that was counted
    private Warehouse? _to;            // transfer: destination; correction: the stock correction warehouse

    public StockDocumentWindow(SetUpContext context, StockDocumentType type, BusinessLocation location, Warehouse? warehouse,
        IReadOnlyList<Product> items, StockDocument? held = null)
    {
        InitializeComponent();
        _context = context;
        _type = type;
        _location = location;
        _number = IsCorrection ? Store.PeekStockCorrectionNumber(location) : Store.PeekStockTransferNumber(location);
        _from = warehouse;
        _to = IsCorrection ? Store.CorrectionWarehouseOf(location) : null;
        LineGrid.ItemsSource = _lines;
        SetUpMode();
        if (held is not null) LoadHeld(held);
        else
        {
            var employee = Store.EmployeeNames.FirstOrDefault() ?? "";
            if (IsCorrection) CorrectedByBox.Text = employee;
            foreach (var product in items) AddItem(product, focusGrid: false);
        }
        ShowHeader();
        UpdateTotal();
        PreviewKeyDown += Window_PreviewKeyDown;
        Loaded += (_, _) =>
        {
            if (_lines.Count > 0 && IsCorrection) FocusQuantityCell(_lines[0]);
            else BarcodeBox.Focus();
        };
    }

    /// <summary>The document saved or held, or null when cancelled.</summary>
    public StockDocument? Saved { get; private set; }

    private StoreData Store => _context.Store;
    private ProductCatalog Catalog => _context.Catalog;
    private bool IsCorrection => _type == StockDocumentType.StockCorrection;
    private StockDocumentLine? SelectedLine => LineGrid.SelectedItem as StockDocumentLine;

    // ================= Mode =================

    private void SetUpMode()
    {
        if (IsCorrection)
        {
            Title = "Stock Correction";
            NumberLabel.Text = "Stock Correction Number :";
            TransferPanel.Visibility = Visibility.Collapsed;
            CorrectionPanel.Visibility = Visibility.Visible;
            foreach (var c in new DataGridColumn[] { TransferQtyColumn, AvailableColumn, NoteColumn, CategoryColumn }) c.Visibility = Visibility.Collapsed;
            TotalLabel.Text = "Total Actual Stock Quantity :";
            SearchItemButton.Visibility = BarcodeButton.Visibility = ItemGridButton.Visibility = Visibility.Collapsed;
            RemoveAllButton.Visibility = Visibility.Visible;
            ReorderTile.Visibility = ExportTile.Visibility = ScanTile.Visibility = InfoTile.Visibility = Visibility.Collapsed;
            TransferGap.Visibility = TransferGap2.Visibility = Visibility.Collapsed;
            CompanyText.Text = _location.CompanyName.Length > 0 ? _location.CompanyName : _location.ShopName;
        }
        else
        {
            Title = "Warehouse To Warehouse Stock Transfer";
            foreach (var c in new DataGridColumn[] { SystemStockColumn, ActualStockColumn, MissingStockColumn }) c.Visibility = Visibility.Collapsed;
            ChartTile.Visibility = CreateItemTile.Visibility = Visibility.Collapsed;
            // 0079 order: Hold & Print, Hold (F7), Save & Print (F5), Save (F8), Cancel. Hold & Print has no key there.
            ButtonRow.Children.Remove(HoldPrintButton);
            ButtonRow.Children.Insert(0, HoldPrintButton);
            HoldPrintButton.Content = "Hold & Print";
            EmailBox.Text = _location.Email;
            _to ??= Store.StockWarehouses.FirstOrDefault(w => w.Location == _location && w != _from);
        }
    }

    private void ShowHeader()
    {
        LocationBox.Text = _location.ShopName;
        NumberLink.Content = _number;
        DateLink.Content = _date.ToString("dd/MM/yyyy", CultureInfo.CurrentCulture);
        if (IsCorrection)
        {
            WarehouseText.Text = _from?.Name ?? "All Warehouses";
            CorrectionWarehouseBox.Text = _to?.Name ?? "";
        }
        else
        {
            FromBox.Text = _from?.Name ?? "";
            ToBox.Text = _to?.Name ?? "";
        }
    }

    /// <summary>Stock the line is compared with: the counted warehouse (correction) or the From warehouse (transfer).</summary>
    private decimal SystemStockOf(Product product) => _from is { } w ? Catalog.StockIn(product.Code, w.Name) : 0;

    private void RefreshSystemStock()
    {
        foreach (var line in _lines) line.SystemStock = SystemStockOf(line.Product);
        LineGrid.Items.Refresh();
        UpdateTotal();
    }

    // ================= Adding items =================

    private void AddItem(Product product, bool focusGrid = true, decimal? quantity = null)
    {
        var line = _lines.FirstOrDefault(l => l.Product.Code == product.Code);
        if (line is null)
        {
            line = new StockDocumentLine(product, quantity ?? 1, SystemStockOf(product)) { SerialNo = _lines.Count + 1 };
            if (!IsCorrection && !CheckStock(product, line.Quantity, line.SystemStock)) return;
            _lines.Add(line);
        }
        else
        {
            var qty = line.Quantity + (quantity ?? 1);
            if (!IsCorrection && !CheckStock(product, qty, line.SystemStock)) return;
            line.Quantity = qty;
        }
        UpdateTotal();
        if (!focusGrid) return;
        LineGrid.SelectedItem = line;
        LineGrid.ScrollIntoView(line);
        var keep = IsCorrection ? CorrectionKeepFocusCheck.IsChecked == true : KeepFocusCheck.IsChecked == true;
        if (keep) FocusQuantityCell(line);
        else BarcodeBox.Focus();
    }

    /// <summary>Negative stock warning of the transfer form (switched off by its check box).</summary>
    private bool CheckStock(Product product, decimal quantity, decimal available)
    {
        if (quantity <= available || NoNegativeWarningCheck.IsChecked == true) return true;
        return MessageWindow.Confirm(this, "Warning",
            $"{product.Name} has only {available:0.###} {product.Unit} in {FromBox.Text}. Transferring {quantity:0.###} leaves its stock negative. Do you want to continue?");
    }

    private void FocusQuantityCell(StockDocumentLine line)
    {
        LineGrid.Focus();
        LineGrid.SelectedItem = line;
        LineGrid.CurrentCell = new DataGridCellInfo(line, IsCorrection ? ActualStockColumn : TransferQtyColumn);
    }

    private void BarcodeBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        e.Handled = true;
        var text = BarcodeBox.Text.Trim();
        if (text.Length == 0) return;
        if ((Catalog.FindByBarcode(text) ?? Catalog.FindByCode(text)) is not { } product)
        {
            MessageWindow.ShowWarning(this, Title, $"No item has the barcode \"{text}\".");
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
        SearchName();
    }

    private void SearchName()
    {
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

    private void ItemName_Click(object sender, RoutedEventArgs e) =>
        AddFromMatches(Catalog.AllForManager(), "There are no items.", ItemNameBox, alwaysPick: true);

    private void SearchCode_Click(object sender, RoutedEventArgs e) =>
        AddFromMatches(Catalog.AllForManager().Where(p => p.SearchCode.Length > 0).ToList(), "No item has a search code.", SearchCodeBox, alwaysPick: true);

    private void AddFromMatches(IReadOnlyList<Product> matches, string none, TextBox box, bool alwaysPick = false)
    {
        if (matches.Count == 0)
        {
            MessageWindow.ShowWarning(this, Title, none);
            box.SelectAll();
            return;
        }
        var product = matches.Count == 1 && !alwaysPick ? matches[0] : PickItem(matches, "Select Item");
        if (product is null) return;
        box.Text = "";
        AddItem(product);
    }

    private Product? PickItem(IReadOnlyList<Product> items, string title)
    {
        var rows = items.Select(p => new ItemStockRow(p, SystemStockOf(p))).ToList();
        var picker = new PickerWindow(title,
        [
            new ReportColumn("Item Name", "Name", 240), new ReportColumn("Barcode", "Barcode", 90), new ReportColumn("Search Code", "SearchCode", 90),
            new ReportColumn(_from is null ? "Stock" : $"Stock In {_from.Name}", "Quantity", 120, true, "0.###"),
            new ReportColumn("Category", "Category", 130),
        ], rows, o => ((ItemStockRow)o).Product.Code, null) { Owner = this };
        return picker.ShowDialog() == true && picker.SelectedName is { } code ? Catalog.FindByCode(code) : null;
    }

    /// <summary>Add All Items (0079): every item with stock in the From warehouse, with all of that stock.</summary>
    private void AddAll_Click(object sender, RoutedEventArgs e)
    {
        if (_from is null)
        {
            ShowError("Warehouse not found.");
            return;
        }
        var added = 0;
        foreach (var product in Catalog.AllForManager())
        {
            var stock = Catalog.StockIn(product.Code, _from.Name);
            if (stock <= 0 || _lines.Any(l => l.Product.Code == product.Code)) continue;
            _lines.Add(new StockDocumentLine(product, stock, stock) { SerialNo = _lines.Count + 1 });
            added++;
        }
        UpdateTotal();
        if (added == 0) MessageWindow.ShowInfo(this, Title, $"No other item has stock in {_from.Name}.");
        else if (_lines.Count > 0) LineGrid.SelectedItem = _lines[^1];
    }

    private void AddReorder_Click(object sender, RoutedEventArgs e)
    {
        var items = Catalog.AllForManager().Where(p => p.ReorderLevel > 0 && p.Stock <= p.ReorderLevel).ToList();
        if (items.Count == 0)
        {
            MessageWindow.ShowInfo(this, Title, "No item is at or below its reorder level.");
            return;
        }
        foreach (var p in items) if (_lines.All(l => l.Product.Code != p.Code)) AddItem(p, focusGrid: false);
    }

    // ================= Lines =================

    private void UpdateTotal()
    {
        for (var i = 0; i < _lines.Count; i++) _lines[i].SerialNo = i + 1;
        TotalBox.Text = _lines.Sum(l => l.Quantity).ToString("0.00", CultureInfo.CurrentCulture);
    }

    private void LineGrid_CellEditEnding(object? sender, DataGridCellEditEndingEventArgs e)
    {
        if (e.EditAction != DataGridEditAction.Commit || e.Row.Item is not StockDocumentLine line) return;
        if (e.Column != TransferQtyColumn && e.Column != ActualStockColumn) return;
        var text = ((TextBox)e.EditingElement).Text.Trim();
        if (!TryParseAmount(text, out var qty) || qty < 0 || (!IsCorrection && qty == 0))
        {
            e.Cancel = true;
            MessageWindow.ShowWarning(this, Title, IsCorrection ? "Enter the actual stock counted (0 or more)." : "Enter a quantity more than zero.");
            return;
        }
        if (!IsCorrection && !CheckStock(line.Product, qty, line.SystemStock)) { e.Cancel = true; return; }
        Dispatcher.BeginInvoke(UpdateTotal);
    }

    /// <summary>Change Item Quantity (0078): Code, Name and Quantity with the unit, Change (F8) / Cancel.</summary>
    private void ChangeQuantity_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedLine is not { } line)
        {
            MessageWindow.ShowInfo(this, Title, "Select an item first.");
            return;
        }
        var form = new DetailFormWindow("Change Item Quantity",
        [
            new DetailSection(null, 0,
                new DetailField("code", "Code", line.Product.Code, DetailKind.Label),
                new DetailField("name", "Name", line.ItemName, DetailKind.Label),
                new DetailField("qty", "Quantity", line.Quantity.ToString("0.###", CultureInfo.CurrentCulture), DetailKind.Number)
                { Suffix = line.Unit, BoxWidth = 60, Required = true }),
        ], validate: f => f["qty"].Number < 0 || (!IsCorrection && f["qty"].Number == 0) ? "Enter a quantity more than zero." : null,
            acceptText: "Change (F8)") { Owner = this };
        if (form.ShowDialog() != true) return;
        var qty = form["qty"].Number;
        if (!IsCorrection && !CheckStock(line.Product, qty, line.SystemStock)) return;
        line.Quantity = qty;
        UpdateTotal();
        FocusQuantityCell(line);
    }

    private void RemoveItem_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedLine is not { } line) return;
        var index = _lines.IndexOf(line);
        _lines.Remove(line);
        UpdateTotal();
        if (_lines.Count > 0) LineGrid.SelectedItem = _lines[Math.Min(index, _lines.Count - 1)];
        else BarcodeBox.Focus();
    }

    private void RemoveAll_Click(object sender, RoutedEventArgs e)
    {
        if (_lines.Count == 0 || !MessageWindow.Confirm(this, Title, "Remove all items from this document?")) return;
        _lines.Clear();
        UpdateTotal();
        BarcodeBox.Focus();
    }

    private void SearchItem_Click(object sender, RoutedEventArgs e)
    {
        ItemNameBox.Focus();
        if (ItemNameBox.Text.Trim().Length == 0) ItemName_Click(sender, e);
        else SearchName();
    }

    private void BarcodeKey_Click(object sender, RoutedEventArgs e)
    {
        BarcodeBox.Focus();
        BarcodeBox.SelectAll();
    }

    /// <summary>Item Grid (F9): the items that have stock in the From warehouse.</summary>
    private void ItemGrid_Click(object sender, RoutedEventArgs e)
    {
        var items = Catalog.AllForManager().Where(p => SystemStockOf(p) > 0).ToList();
        if (items.Count == 0)
        {
            MessageWindow.ShowInfo(this, Title, _from is null ? "Select the From warehouse first." : $"No item has stock in {_from.Name}.");
            return;
        }
        if (PickItem(items, "Item Grid") is { } product) AddItem(product);
    }

    private void Images_Click(object sender, RoutedEventArgs e) =>
        ImageColumn.Visibility = (sender as CheckBox)?.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;

    private void PriceColumns_Click(object sender, RoutedEventArgs e)
    {
        SalesPriceColumn.Visibility = MrpColumn.Visibility = SalesPriceCheck.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        PurchasePriceColumn.Visibility = PurchasePriceCheck.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
    }

    private void ShowStock_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedLine is not { } line)
        {
            MessageWindow.ShowInfo(this, Title, "Select an item first.");
            return;
        }
        var stock = string.Join("\n", Store.Warehouses
            .Select(w => (w.Name, Qty: Catalog.StockIn(line.Product.Code, w.Name))).Where(x => x.Qty != 0)
            .Select(x => $"{x.Name} : {x.Qty:0.###} {line.Unit}"));
        MessageWindow.ShowInfo(this, line.ItemName,
            $"Barcode : {line.Barcode}\nCategory : {line.Category}\nSales Price : {line.SalesPrice:N2}   MRP : {line.Mrp:N2}\n\nStock by warehouse:\n" +
            (stock.Length > 0 ? stock : "No stock in any warehouse."));
    }

    private void ExportItems_Click(object sender, RoutedEventArgs e) =>
        CsvExport.Save(this, "Export Items To Excel", $"{_number}.csv",
        [
            new ReportColumn("S No.", "SerialNo", 0), new ReportColumn("Barcode", "Barcode", 0), new ReportColumn("Item Name", "ItemName", 0),
            new ReportColumn("Quantity", "Quantity", 0, true, "0.###"), new ReportColumn("Unit", "Unit", 0),
            new ReportColumn("Available Quantity", "SystemStock", 0, true, "0.###"), new ReportColumn("Note", "Note", 0),
        ], _lines);

    private void LineGrid_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Delete && LineGrid.CurrentColumn?.IsReadOnly != false)
        {
            RemoveItem_Click(sender, e);
            e.Handled = true;
        }
        else if (e.Key == Key.Enter && IsCorrection && EnterToItemCheck.IsChecked == true)
        {
            LineGrid.CommitEdit();
            BarcodeBox.Focus();
            e.Handled = true;
        }
    }

    // ================= Header =================

    private void Location_Click(object sender, RoutedEventArgs e)
    {
        var picker = new PickerWindow("Select Business Location", [new ReportColumn("Name", "ShopName", 260), new ReportColumn("Document Prefix", "DocumentPrefix", 110)],
            Store.Locations.ToList(), o => ((BusinessLocation)o).ShopName, _location.ShopName) { Owner = this };
        if (picker.ShowDialog() != true || picker.SelectedName is not { } name || name == _location.ShopName) return;
        _location = Store.LocationNamed(name);
        _number = IsCorrection ? Store.PeekStockCorrectionNumber(_location) : Store.PeekStockTransferNumber(_location);
        if (IsCorrection)
        {
            _from = null;
            _to = Store.CorrectionWarehouseOf(_location);
            CompanyText.Text = _location.CompanyName;
        }
        else
        {
            _from = Store.DefaultWarehouseOf(_location);
            _to = Store.StockWarehouses.FirstOrDefault(w => w.Location == _location && w != _from);
            EmailBox.Text = _location.Email;
        }
        ShowHeader();
        RefreshSystemStock();
    }

    private void Number_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(this, NumberLabel.Text.TrimEnd(' ', ':'),
            $"{_number} is the next number of {_location.ShopName}. It is taken when the document is saved or held.");

    private void Date_Click(object sender, RoutedEventArgs e)
    {
        var prompt = new TextPromptWindow("Date", "Date (dd/MM/yyyy)", _date.ToString("dd/MM/yyyy", CultureInfo.CurrentCulture)) { Owner = this };
        if (prompt.ShowDialog() != true) return;
        if (!DateTime.TryParseExact(prompt.Value, ["dd/MM/yyyy", "d/M/yyyy"], CultureInfo.CurrentCulture, DateTimeStyles.None, out var date))
        {
            MessageWindow.ShowWarning(this, "Date", "Enter the date as dd/MM/yyyy.");
            return;
        }
        if (date.Date > DateTime.Today)
        {
            MessageWindow.ShowWarning(this, "Date", "The date cannot be in the future.");
            return;
        }
        if (!Access.AllowsDate(this, Store, date)) return;
        _date = date.Date == DateTime.Today ? DateTime.Now : date.Date.Add(DateTime.Now.TimeOfDay);
        ShowHeader();
    }

    /// <summary>From Warehouse (0076): the location's warehouses that are not stock correction warehouses.</summary>
    private void From_Click(object sender, RoutedEventArgs e)
    {
        if (PickWarehouse(w => !w.IsUsedForStockCorrection && w.Location == _location, _from) is not { } picked) return;
        _from = picked;
        if (_to == picked) _to = null;
        ShowHeader();
        RefreshSystemStock();
    }

    /// <summary>To Warehouse (0077): as From, without the From warehouse.</summary>
    private void To_Click(object sender, RoutedEventArgs e)
    {
        if (PickWarehouse(w => !w.IsUsedForStockCorrection && w.Location == _location && w != _from, _to) is not { } picked) return;
        _to = picked;
        ShowHeader();
    }

    private void CountedWarehouse_Click(object sender, RoutedEventArgs e)
    {
        if (PickWarehouse(w => !w.IsUsedForStockCorrection && w.Location == _location, _from) is not { } picked) return;
        _from = picked;
        ShowHeader();
        RefreshSystemStock();
    }

    private void CorrectionWarehouse_Click(object sender, RoutedEventArgs e)
    {
        if (PickWarehouse(w => w.IsUsedForStockCorrection && w.Location == _location, _to) is not { } picked) return;
        _to = picked;
        ShowHeader();
    }

    private Warehouse? PickWarehouse(Func<Warehouse, bool> allowed, Warehouse? current)
    {
        var picker = new WarehousePickerWindow(Store, allowed, current?.Name) { Owner = this };
        return picker.ShowDialog() == true ? picker.Selected : null;
    }

    private void Employee_Click(object sender, RoutedEventArgs e)
    {
        var box = IsCorrection ? CorrectedByBox : ReceivedByBox;
        var picker = new PickerWindow("Select Employee", [new ReportColumn("Employee Name", "Name", 220)],
            Store.EmployeeNames.Select(n => new NameRow(n)).ToList(), o => ((NameRow)o).Name, box.Text.Trim()) { Owner = this };
        if (picker.ShowDialog() == true && picker.SelectedName is { } name) box.Text = name;
    }

    private void PickMessage_Click(object sender, RoutedEventArgs e)
    {
        string[] messages = IsCorrection
            ? ["Stock count at the end of the month", "Damaged items written off", "Expired items written off", "Items found during the stock count"]
            : ["Restocking the branch store", "Returning slow-moving stock to the main store", "Stock moved for the weekend sale"];
        var picker = new PickerWindow("Pick Message", [new ReportColumn("Message", "Name", 330)],
            messages.Select(m => new NameRow(m)).ToList(), o => ((NameRow)o).Name, null) { Owner = this };
        if (picker.ShowDialog() != true || picker.SelectedName is not { } message) return;
        NoteBox.Text = NoteBox.Text.Trim().Length == 0 ? message : NoteBox.Text.TrimEnd() + Environment.NewLine + message;
    }

    // ================= Held documents =================

    private void PickHeld_Click(object sender, RoutedEventArgs e)
    {
        var held = Store.StockDocuments.Where(d => d.Type == _type && d.Status == StockDocumentStatus.Held).ToList();
        if (held.Count == 0)
        {
            MessageWindow.ShowInfo(this, Title, "There is no held document.");
            return;
        }
        if (_lines.Count > 0 && !MessageWindow.Confirm(this, Title, "The items on this form are replaced by the held document. Continue?")) return;
        var picker = new PickerWindow("Pick Held Document",
        [
            new ReportColumn("Number", "Number", 120), new ReportColumn("Date", "Date", 130, false, "dd/MM/yyyy hh:mm tt"),
            new ReportColumn("From Warehouse", "FromWarehouse", 170), new ReportColumn("To Warehouse", "ToWarehouse", 170),
            new ReportColumn("Total Quantity", "TotalQuantity", 90, true, "0.###"),
        ], held, o => ((StockDocument)o).Number, null) { Owner = this };
        if (picker.ShowDialog() != true || held.FirstOrDefault(d => d.Number == picker.SelectedName) is not { } doc) return;
        LoadHeld(doc);
        ShowHeader();
        UpdateTotal();
    }

    private void LoadHeld(StockDocument doc)
    {
        _location = Store.LocationNamed(doc.BusinessLocation);
        _number = doc.Number;
        _date = doc.Date;
        _from = Store.FindWarehouse(doc.FromWarehouse);
        _to = Store.FindWarehouse(doc.ToWarehouse);
        if (IsCorrection) CorrectedByBox.Text = doc.Employee;
        else ReceivedByBox.Text = doc.Employee;
        NoteBox.Text = doc.Comment;
        _lines.Clear();
        foreach (var line in doc.Lines) _lines.Add(line.Copy());
        RefreshSystemStock();
    }

    // ================= Saving =================

    protected override void Accept() => Save(StockDocumentStatus.Saved, print: false);

    private void SavePrint_Click(object sender, RoutedEventArgs e) => Save(StockDocumentStatus.Saved, print: true);
    private void Hold_Click(object sender, RoutedEventArgs e) => Save(StockDocumentStatus.Held, print: false);
    private void HoldPrint_Click(object sender, RoutedEventArgs e) => Save(StockDocumentStatus.Held, print: true);

    private void Save(StockDocumentStatus status, bool print)
    {
        LineGrid.CommitEdit(DataGridEditingUnit.Row, true);
        if (_lines.Count == 0)
        {
            MessageWindow.ShowWarning(this, Title, "Add at least one item.");
            BarcodeBox.Focus();
            return;
        }
        if (_from is null || _to is null)
        {
            ShowError("Warehouse not found.");
            return;
        }
        var employee = (IsCorrection ? CorrectedByBox.Text : ReceivedByBox.Text).Trim();
        if (status == StockDocumentStatus.Saved && IsCorrection && _lines.All(l => l.MissingStock == 0) &&
            !MessageWindow.Confirm(this, Title, "The actual stock of every item equals its system stock, so nothing is corrected. Save anyway?"))
            return;
        if (status == StockDocumentStatus.Saved && !IsCorrection && Store.Settings.WarnNegativeTransfer)
        {
            var from = _from.Name;
            var lacking = _lines.GroupBy(l => l.Product.Code).Where(g => g.Sum(l => l.Quantity) > Store.Catalog.StockIn(g.Key, from)).Select(g => g.First().Product.Name).ToList();
            if (lacking.Count > 0 && !MessageWindow.Confirm(this, Title,
                    $"The stock in {from} becomes negative for :\n{string.Join("\n", lacking.Take(10))}{(lacking.Count > 10 ? "\n..." : "")}\nSave anyway?"))
                return;
        }
        var draft = new StockDocument
        {
            Number = _number,
            Type = _type,
            Date = _date,
            BusinessLocation = _location.ShopName,
            FromWarehouse = _from.Name,
            ToWarehouse = _to.Name,
            Employee = employee.Length > 0 ? employee : "Admin",
            Comment = NoteBox.Text.Trim(),
            Status = status,
            Lines = _lines.ToList(),
        };
        try
        {
            Saved = IsCorrection ? Store.SaveStockCorrection(draft) : Store.SaveStockTransfer(draft);
        }
        catch (InvalidOperationException ex)
        {
            if (ex.Message == "Warehouse not found.") ShowError(ex.Message);
            else MessageWindow.ShowWarning(this, Title, ex.Message);
            return;
        }
        var notes = new List<string>();
        if (print) PrintDocument(Saved);
        if (!IsCorrection && SendEmailCheck.IsChecked == true) notes.Add("Sending the transfer by email is not built yet.");
        if (notes.Count > 0) MessageWindow.ShowInfo(this, Title, $"{Saved.Number} is {Saved.StatusText.ToLowerInvariant()}. " + string.Join(" ", notes));
        DialogResult = true;
    }

    /// <summary>Save &amp; Print / Hold &amp; Print: the document on the default printer as a slip (Views/DocumentPrint).</summary>
    private void PrintDocument(StockDocument document)
    {
        var rows = IsCorrection
            ? document.Lines.Select(l => (IReadOnlyList<string>)[l.ItemName, DocumentPrint.Qty(l.SystemStock), DocumentPrint.Qty(l.Quantity),
                DocumentPrint.Qty(l.MissingStock)]).ToList()
            : document.Lines.Select(l => (IReadOnlyList<string>)[l.ItemName, DocumentPrint.Qty(l.Quantity)]).ToList();
        string[] headers = IsCorrection ? ["Item", ">System", ">Actual", ">Missing"] : ["Item", ">Qty"];
        DocumentPrint.Print(this, document.TypeText.ToUpperInvariant(), document.Number, document.Date,
            IsCorrection
                ? [("Business Location", document.BusinessLocation), ("Warehouse", document.FromWarehouse), ("Corrected By", document.Employee), ("Status", document.StatusText)]
                : [("Business Location", document.BusinessLocation), ("From", document.FromWarehouse), ("To", document.ToWarehouse),
                   ("Received By", document.Employee), ("Status", document.StatusText)],
            new DocumentPrint.SlipTable(headers, rows),
            [("Total Quantity", DocumentPrint.Qty(document.Lines.Sum(l => l.Quantity)))],
            document.Comment.Length > 0 ? document.Comment : null);
    }

    /// <summary>The reference's Error box (0072): Send Error to Support Team... / Close.</summary>
    private void ShowError(string message)
    {
        var box = new MessageWindow("Error", message, MessageKind.Info, ["Send Error to Support Team...", "Close"], 1) { Owner = this };
        box.ShowDialog();
        if (box.Choice == 0) MessageWindow.ShowInfo(this, "Error", "Sending errors to the support team is not built yet.");
    }

    // ================= Keys =================

    private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (Keyboard.Modifiers != ModifierKeys.None) return;
        switch (e.Key)
        {
            case Key.F2: ChangeQuantity_Click(sender, e); break;
            case Key.F3 when IsCorrection: RemoveAll_Click(sender, e); break;
            case Key.F3: SearchItem_Click(sender, e); break;
            case Key.F4: RemoveItem_Click(sender, e); break;
            case Key.F5: SavePrint_Click(sender, e); break;
            case Key.F6 when IsCorrection: HoldPrint_Click(sender, e); break;
            case Key.F6: BarcodeKey_Click(sender, e); break;
            case Key.F7: Hold_Click(sender, e); break;
            case Key.F9 when !IsCorrection: ItemGrid_Click(sender, e); break;
            default: return;
        }
        e.Handled = true;
    }

    private void Help_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(this, "Shortcut keys", IsCorrection
            ? "F2 : Change Quantity\nF3 : Remove All Item\nF4 : Remove Item\nF5 : Save & Print\nF6 : Hold & Print\nF7 : Hold\nF8 : Save\nEsc : Cancel\n\n" +
              "Scanning an item again adds 1 to its actual stock."
            : "F2 : Change Quantity\nF3 : Search Item\nF4 : Remove Item\nF5 : Save & Print\nF6 : Barcode\nF7 : Hold\nF8 : Save\nF9 : Item Grid\nEsc : Cancel");

    private void NotBuilt_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(this, Title, $"{(sender as Button)?.ToolTip} is not built yet.");
}
