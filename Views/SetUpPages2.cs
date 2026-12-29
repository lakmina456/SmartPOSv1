using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

// Set-Up page 2 (17_SetUp_Page2) pages that are worked out from the store's own data rather than kept as a plain
// list: Item Locations 0141, Cheques 0142, Transfer Cash 0143, Financial Transactions 0145/0146, Reorder Management
// 0149, Stock Transactions 0150, Credit Card Slips 0155 and Measuring Units 0156. All built in code (no XAML).

/// <summary>An item row of the warehouse / item pages (0141, 0149).</summary>
public sealed record WarehouseItemRow(Product Item, string Warehouse, string LocationName, decimal Maximum, decimal ReorderQty, decimal WebShopMinimum)
{
    public string Name => Item.Name;
    public string Barcode => Item.Barcode;
    public string Description => Item.Description;
    public string PurchaseUnit => Item.PurchaseUnit.Length > 0 ? Item.PurchaseUnit : Item.Unit;
    public string SalesUnit => Item.Unit;
    public string SearchCode => Item.SearchCode;
    public string Category => Item.Category;
    public string Brand => Item.Brand;
    public string ItemType => Item.ItemType;
    public decimal? MinimumQuantity => Item.ReorderLevel > 0 ? Item.ReorderLevel : null;
    public decimal? MaximumQuantity => Maximum > 0 ? Maximum : null;
    public decimal? ReOrderQuantity => ReorderQty > 0 ? ReorderQty : null;
    public decimal? WebShopMinimumQuantity => WebShopMinimum > 0 ? WebShopMinimum : null;
}

/// <summary>
/// The warehouse / item pages (Item Locations 0141, Reorder Management 0149): the "Warehouses" pane on the left
/// (Business Location Name, Warehouse Name, Is Default, its own search box and "Total Records"), and "Items" on the
/// right with two "Show items with / without ..." checks, paged 25 at a time ("Showing "25" Records", Next Page).
/// </summary>
public abstract class WarehouseItemPage : RecordManagerView
{
    private readonly DataGrid _warehouses;
    private readonly AutoGrid _warehousesAuto;
    private static readonly AutoColumn[] WarehouseColumns =
    [
        new("Business Location Name", "Location") { Value = w => ((Warehouse)w).Location.ShopName }, new("Warehouse Name", "Name"), new("Is Default", "IsDefaultText", Fill: true),
    ];
    private readonly TextBlock _warehouseCount;
    private readonly TextBox _warehouseSearch;
    private CheckBox? _with, _without;

    protected WarehouseItemPage(StoreData store, string withText, string withoutText) : base(store, false)
    {
        var pane = new DockPanel();
        var header = new TextBlock { Text = "Warehouses", FontWeight = FontWeights.Bold, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 3, 0, 8) };
        _warehouseSearch = new TextBox { Width = 60, Height = 18 };
        _warehouseSearch.SetResourceReference(StyleProperty, "FormBox");
        _warehouseSearch.KeyDown += (_, e) => { if (e.Key == System.Windows.Input.Key.Enter) LoadWarehouses(); };
        var searchRow = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(4, 0, 4, 4) };
        searchRow.Children.Add(_warehouseSearch);
        foreach (var (text, width, action) in new (string, double, Action)[]
                 { ("Search", 44, LoadWarehouses), ("!", 14, () => { _warehouseSearch.Text = ""; LoadWarehouses(); }), ("->", 16, LoadWarehouses) })
        {
            var b = new Button { Content = text, Width = width, Margin = new Thickness(3, 0, 0, 0) };
            b.SetResourceReference(StyleProperty, "WinButton");
            b.Click += (_, _) => action();
            searchRow.Children.Add(b);
        }
        _warehouses = new DataGrid { HeadersVisibility = DataGridHeadersVisibility.Column };
        _warehouses.SetResourceReference(StyleProperty, "HdListGrid");
        _warehousesAuto = new AutoGrid(_warehouses);
        _warehouses.SelectionChanged += (_, _) => FilterChanged();
        _warehouseCount = new TextBlock { HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 4, 0, 6) };
        DockPanel.SetDock(header, Dock.Top);
        DockPanel.SetDock(searchRow, Dock.Top);
        DockPanel.SetDock(_warehouseCount, Dock.Bottom);
        pane.Children.Add(header);
        pane.Children.Add(searchRow);
        pane.Children.Add(_warehouseCount);
        pane.Children.Add(_warehouses);
        LeftPane.Width = 250;
        LeftPane.Child = pane;
        LeftPane.Visibility = Visibility.Visible;

        FilterPanel.Children.Add(new TextBlock { Text = "Items", FontWeight = FontWeights.Bold, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 0, 0, 4) });
        var row1 = AddFilterRow();
        _with = AddCheck(row1, withText, left: 4);
        var row2 = AddFilterRow();
        _without = AddCheck(row2, withoutText, left: 4);

        UsePages(25);
        LoadWarehouses();
    }

    private void LoadWarehouses()
    {
        var text = _warehouseSearch.Text.Trim();
        var list = Store.Warehouses.Where(w => !w.IsAllRow && (text.Length == 0 || w.Name.Contains(text, StringComparison.OrdinalIgnoreCase)
            || w.Location.ShopName.Contains(text, StringComparison.OrdinalIgnoreCase))).ToList();
        var keep = _warehouses.SelectedItem;
        _warehousesAuto.Show(WarehouseColumns, list, null);
        _warehouses.SelectedItem = keep is not null && list.Contains(keep) ? keep : list.FirstOrDefault();
        _warehouseCount.Text = $"Total Records : {list.Count}";
    }

    protected Warehouse? CurrentWarehouse => _warehouses.SelectedItem as Warehouse;

    /// <summary>True when the item has the page's value (a location / a reorder quantity) in the warehouse.</summary>
    protected abstract bool HasValue(WarehouseItemRow row);

    protected override IEnumerable<object> LoadRows()
    {
        if (CurrentWarehouse is not { } warehouse) return [];
        var rows = Catalog.All().Select(p =>
        {
            Store.ItemLocations.TryGetValue($"{warehouse.Name}|{p.Code}", out var rack);
            Store.ReorderExtras.TryGetValue(p.Code, out var extra);
            return new WarehouseItemRow(p, warehouse.Name, rack ?? "", extra.Maximum, extra.ReorderQty, extra.WebShopMinimum);
        });
        var with = _with?.IsChecked == true;
        var without = _without?.IsChecked == true;
        if (with != without) rows = rows.Where(r => HasValue(r) == with);
        // Items with a value first, as the reference lists them.
        return rows.OrderByDescending(HasValue).ThenBy(r => r.Name);
    }

    protected override string SearchTextOf(object row) => row is WarehouseItemRow r ? $"{r.Name} {r.Barcode} {r.SearchCode} {r.Category} {r.Brand} {r.LocationName}" : "";

    protected override void ResetFilters()
    {
        if (_with is not null) _with.IsChecked = false;
        if (_without is not null) _without.IsChecked = false;
    }
}

/// <summary>Item Locations (0141): the rack / shelf of each item in each warehouse ("First Floor").</summary>
public sealed class ItemLocationsView : WarehouseItemPage
{
    public ItemLocationsView(StoreData store) : base(store, "Show Items With Location", "Show Items Without Location")
    {
        AddTile("im_add", "Set Item Location (Insert)", (_, _) => Add(), needsRow: true);
        AddTile("sim_delete", "Remove Item Location (Delete)", (_, _) => { if (Selected is { } r) Delete(r); }, needsRow: true);
        AddTile("st_columns", "Set Location For Many Items", (_, _) => SetForMany());
        AddTile("st_label_edit", "Print Location Labels");
        AddColumn("Location Name", "LocationName");
        AddColumn("Name", "Name");
        AddColumn("Barcode", "Barcode");
        AddColumn("Description", "Description");
        AddColumn("Purchase Measuring Unit", "PurchaseUnit");
        AddColumn("Sales Measuring Unit", "SalesUnit");
        AddColumn("Search Code", "SearchCode");
        AddColumn("Category Name", "Category");
        AddColumn("Uf Brand", "Brand");
        AddColumn("Uf Type", "ItemType");
        Reload();
    }

    protected override string Title => "Item Locations";
    protected override bool HasValue(WarehouseItemRow row) => row.LocationName.Length > 0;

    protected override void Add()
    {
        if (Selected is not WarehouseItemRow row) return;
        var form = new DetailFormWindow("Set Item Location",
        [
            new DetailSection(null, 0,
                new DetailField("item", "Item Name", row.Name) { ReadOnly = true, BoxWidth = 240 },
                new DetailField("wh", "Warehouse Name", row.Warehouse) { ReadOnly = true, BoxWidth = 240 },
                new DetailField("loc", "Location Name", row.LocationName) { Required = true, BoxWidth = 240 }),
        ]) { Owner = Owner };
        if (form.ShowDialog() != true) return;
        Store.ItemLocations[$"{row.Warehouse}|{row.Item.Code}"] = form.Text("loc");
        Store.LogEvent("ITEM_LOCATION", "Set Item Location", $"{row.Name} in {row.Warehouse}: {form.Text("loc")}.");
        Reload();
        SelectWhere(o => ((WarehouseItemRow)o).Item.Code == row.Item.Code);
    }

    protected override void Open(object row) => Add();

    protected override void Delete(object row)
    {
        var r = (WarehouseItemRow)row;
        if (r.LocationName.Length == 0) { MessageWindow.ShowInfo(Owner, Title, $"{r.Name} has no location in {r.Warehouse}."); return; }
        if (!MessageWindow.Confirm(Owner, Title, $"Remove the location of {r.Name} in {r.Warehouse}?")) return;
        Store.ItemLocations.Remove($"{r.Warehouse}|{r.Item.Code}");
        Reload();
    }

    private void SetForMany()
    {
        if (CurrentWarehouse is not { } warehouse) return;
        var form = new DetailFormWindow("Set Location For Many Items",
        [
            new DetailSection(null, 0,
                new DetailField("cat", "Category Name", "", DetailKind.Combo) { Options = Catalog.All().Select(p => p.Category).Distinct().Order().ToList(), Required = true },
                new DetailField("loc", "Location Name", "") { Required = true, BoxWidth = 220 },
                new DetailField("keep", "Keep locations already set", bool.TrueString, DetailKind.Check)),
        ]) { Owner = Owner };
        if (form.ShowDialog() != true) return;
        var count = 0;
        foreach (var p in Catalog.All().Where(p => p.Category == form.Text("cat")))
        {
            var key = $"{warehouse.Name}|{p.Code}";
            if (form.Checked("keep") && Store.ItemLocations.ContainsKey(key)) continue;
            Store.ItemLocations[key] = form.Text("loc");
            count++;
        }
        MessageWindow.ShowInfo(Owner, Title, $"{count} item(s) now have location {form.Text("loc")} in {warehouse.Name}.");
        Reload();
    }
}

/// <summary>Reorder Management (0149): minimum (the item's reorder level), maximum, reorder and web shop quantities.</summary>
public sealed class ReorderManagementView : WarehouseItemPage
{
    public ReorderManagementView(StoreData store) : base(store, "Show items with Reorder Quantity", "Show items without Reorder Quantity")
    {
        UseRights(add: "Item - Edit", delete: "Item - Edit");
        AddTile("im_add", "Set Reorder Quantity (Insert)", (_, _) => Add(), needsRow: true, right: "Item - Edit");
        AddTile("sim_delete", "Clear Reorder Quantity (Delete)", (_, _) => { if (Selected is { } r) Delete(r); }, needsRow: true, right: "Item - Edit");
        AddTile("st_columns", "Set Reorder Quantity For Many Items", (_, _) => SetForMany(), right: "Item - Edit");
        AddTile("st_label_edit", "Items Below Reorder Level", (_, _) => ShowBelow());
        AddColumn("Name", "Name");
        AddColumn("Barcode", "Barcode");
        AddColumn("Minimum Quantity", "MinimumQuantity", format: "0.###");
        AddColumn("Maximum Quantity", "MaximumQuantity", format: "0.###");
        AddColumn("Re Order Quantity", "ReOrderQuantity", format: "0.###");
        AddColumn("Minimum Quantity Required For Web Shop", "WebShopMinimumQuantity", format: "0.###");
        AddColumn("Sales Measuring Unit", "SalesUnit");
        AddColumn("Search Code", "SearchCode");
        AddColumn("Category Name", "Category");
        AddColumn("Uf Brand", "Brand");
        Reload();
    }

    protected override string Title => "Reorder Management";
    protected override bool HasValue(WarehouseItemRow row) => row.MinimumQuantity is not null || row.ReOrderQuantity is not null;

    protected override void Add()
    {
        if (Selected is not WarehouseItemRow row) return;
        var form = new DetailFormWindow("Set Reorder Quantity",
        [
            new DetailSection(null, 0,
                new DetailField("item", "Item Name", row.Name) { ReadOnly = true, BoxWidth = 240 },
                new DetailField("min", "Minimum Quantity", Num(row.MinimumQuantity), DetailKind.Number),
                new DetailField("max", "Maximum Quantity", Num(row.MaximumQuantity), DetailKind.Number),
                new DetailField("reorder", "Re Order Quantity", Num(row.ReOrderQuantity), DetailKind.Number),
                new DetailField("web", "Minimum Quantity Required For Web Shop", Num(row.WebShopMinimumQuantity), DetailKind.Number)),
        ], validate: f =>
        {
            var min = f["min"].Number; var max = f["max"].Number;
            if (min < 0 || max < 0 || f["reorder"].Number < 0 || f["web"].Number < 0) return "Quantities cannot be negative.";
            return max > 0 && max < min ? "Maximum Quantity cannot be less than Minimum Quantity." : null;
        }) { Owner = Owner };
        if (form.ShowDialog() != true) return;
        Save(row.Item, form["min"].Number, form["max"].Number, form["reorder"].Number, form["web"].Number);
        Reload();
        SelectWhere(o => ((WarehouseItemRow)o).Item.Code == row.Item.Code);
    }

    private static string Num(decimal? value) => value is { } v ? v.ToString("0.###") : "";

    private void Save(Product item, decimal min, decimal max, decimal reorder, decimal web)
    {
        // The minimum is the item's reorder level, so the billing screen's stock warnings and Items Below Reorder Level use it.
        if (item.ReorderLevel != min) Catalog.Replace(item, item with { ReorderLevel = min });
        Store.ReorderExtras[item.Code] = (max, reorder, web);
    }

    protected override void Open(object row) => Add();

    protected override void Delete(object row)
    {
        var r = (WarehouseItemRow)row;
        if (!MessageWindow.Confirm(Owner, Title, $"Clear the reorder quantities of {r.Name}?")) return;
        Save(r.Item, 0, 0, 0, 0);
        Reload();
    }

    private void SetForMany()
    {
        var form = new DetailFormWindow("Set Reorder Quantity For Many Items",
        [
            new DetailSection(null, 0,
                new DetailField("cat", "Category Name", "", DetailKind.Combo) { Options = Catalog.All().Select(p => p.Category).Distinct().Order().ToList(), Required = true },
                new DetailField("min", "Minimum Quantity", "", DetailKind.Number) { Required = true },
                new DetailField("max", "Maximum Quantity", "", DetailKind.Number),
                new DetailField("reorder", "Re Order Quantity", "", DetailKind.Number)),
        ]) { Owner = Owner };
        if (form.ShowDialog() != true) return;
        var items = Catalog.All().Where(p => p.Category == form.Text("cat")).ToList();
        foreach (var p in items)
        {
            Store.ReorderExtras.TryGetValue(p.Code, out var extra);
            Save(p, form["min"].Number, form["max"].Number, form["reorder"].Number, extra.WebShopMinimum);
        }
        MessageWindow.ShowInfo(Owner, Title, $"Reorder quantities set for {items.Count} item(s).");
        Reload();
    }

    private void ShowBelow()
    {
        var rows = Catalog.All().Where(p => p.ReorderLevel > 0 && p.Stock <= p.ReorderLevel).ToList();
        ShowList("Items Below Reorder Level", $"{rows.Count} item(s) are at or below their minimum quantity.",
            [new("Name", "Name", 220), new("Barcode", "Barcode", 100), new("Stock", "Stock", 80, true, "0.###"), new("Minimum Quantity", "ReorderLevel", 110, true, "0.###")], rows);
    }
}

/// <summary>
/// Cheques (0142): every cheque taken on a bill, with six status tiles and six status checks (no check ticked shows
/// all). Columns as 0142: Business Location, Customer Name, Cheque Number, Cheque Date, Cheque Status, Cheque Amount,
/// Received Cheques Bank Name, Deposited Bank Name, Last Updated Date, Note.
/// </summary>
public sealed class ChequesView : RecordManagerView
{
    private readonly List<(CheckBox Box, string Status)> _checks = [];

    public ChequesView(StoreData store) : base(store, false)
    {
        AddTile("chq_deposit", "Deposit Cheque To Bank", (_, _) => SetStatus("Deposited To Bank"), needsRow: true);
        AddTile("chq_return", "Return Cheque To Customer", (_, _) => SetStatus("Returned To Customer"), needsRow: true);
        AddTile("chq_clear", "Mark Cheque As Cleared", (_, _) => SetStatus("Cleared"), needsRow: true);
        AddTile("chq_receive", "Mark Cheque As Received", (_, _) => SetStatus("Received"), needsRow: true);
        AddTile("chq_bounced", "Mark Cheque As Bounced", (_, _) => SetStatus("Bounced"), needsRow: true);
        AddTile("chq_lost", "Mark Cheque As Lost", (_, _) => SetStatus("Lost"), needsRow: true);
        var row1 = AddFilterRow();
        var row2 = AddFilterRow();
        foreach (var (row, status, left) in new[] { (row1, "Deposited To Bank", 4.0), (row1, "Received", 0.0), (row1, "Bounced", 0.0),
                     (row2, "Returned To Customer", 4.0), (row2, "Cleared", 0.0), (row2, "Lost", 0.0) })
            _checks.Add((AddCheck(row, status, left: left, width: status.Length > 10 ? 130 : 70), status));
        AddColumn("Business Location", "BusinessLocation");
        AddColumn("Customer Name", "CustomerName");
        AddColumn("Cheque Number", "ChequeNumber");
        AddColumn("Cheque Date", "ChequeDate", format: "dd/MM/yyyy");
        AddColumn("Cheque Status", "ChequeStatus");
        AddColumn("Cheque Amount", "ChequeAmount", CellKind.Number, "N2");
        AddColumn("Received Cheques Bank Name", "ReceivedBankName");
        AddColumn("Deposited Bank Name", "DepositedBankName");
        AddColumn("Last Updated Date", "LastUpdatedDate", format: "dd/MM/yyyy");
        AddColumn("Note", "Note");
        Reload();
    }

    protected override string Title => "Cheques";

    protected override IEnumerable<object> LoadRows()
    {
        IEnumerable<ChequeRecord> rows = Store.SyncCheques();
        var on = _checks.Where(c => c.Box.IsChecked == true).Select(c => c.Status).ToList();
        if (on.Count > 0) rows = rows.Where(c => on.Contains(c.ChequeStatus));
        return rows.OrderByDescending(c => c.ChequeDate);
    }

    protected override string SearchTextOf(object row) => row is ChequeRecord c ? $"{c.CustomerName} {c.ChequeNumber} {c.ReceivedBankName} {c.Note}" : "";

    protected override void ResetFilters()
    {
        foreach (var (box, _) in _checks) box.IsChecked = false;
    }

    protected override void Open(object row)
    {
        var c = (ChequeRecord)row;
        new DetailFormWindow("View Cheque",
        [
            new DetailSection(null, 0,
                new DetailField("loc", "Business Location", c.BusinessLocation), new DetailField("cust", "Customer Name", c.CustomerName),
                new DetailField("no", "Cheque Number", c.ChequeNumber), new DetailField("date", "Cheque Date", c.ChequeDate.ToString("dd/MM/yyyy")),
                new DetailField("amount", "Cheque Amount", c.ChequeAmount.ToString("N2")), new DetailField("status", "Cheque Status", c.ChequeStatus),
                new DetailField("bank", "Received Cheques Bank Name", c.ReceivedBankName), new DetailField("dep", "Deposited Bank Name", c.DepositedBankName),
                new DetailField("note", "Note", c.Note, DetailKind.Multiline) { BoxWidth = 300 }),
        ], readOnly: true) { Owner = Owner }.ShowDialog();
    }

    /// <summary>Which status a cheque can move to from where it stands.</summary>
    private static string? Problem(string from, string to) => (from, to) switch
    {
        _ when from == to => $"The cheque is already {to.ToLowerInvariant()}.",
        ("Cleared", _) => "A cleared cheque cannot change.",
        (_, "Deposited To Bank") when from is not ("Received" or "Bounced") => "Only a received or bounced cheque can be deposited.",
        (_, "Cleared" or "Bounced") when from != "Deposited To Bank" => "Deposit the cheque to a bank first.",
        (_, "Returned To Customer" or "Lost") when from is "Deposited To Bank" => "A cheque in the bank cannot be returned or lost.",
        _ => null,
    };

    private void SetStatus(string status)
    {
        if (Selected is not ChequeRecord c) return;
        if (Problem(c.ChequeStatus, status) is { } why) { MessageWindow.ShowWarning(Owner, "Error", why); return; }
        var bank = c.DepositedBankName;
        if (status == "Deposited To Bank")
        {
            var banks = Store.Table("bank_accounts").Select(a => $"{a.Text("BankName")} - {a.Text("BankAccountNumber")}").ToList();
            if (banks.Count == 0) { MessageWindow.ShowWarning(Owner, "Error", "Add a bank account in Set-Up > Bank Accounts first."); return; }
            var form = new DetailFormWindow("Deposit Cheque To Bank",
                [new DetailSection(null, 0, new DetailField("bank", "Deposited Bank Name", banks[0], DetailKind.Combo) { Options = banks, BoxWidth = 260 })],
                acceptText: "OK (F8)") { Owner = Owner };
            if (form.ShowDialog() != true) return;
            bank = form.Text("bank");
        }
        else if (!MessageWindow.Confirm(Owner, Title, $"Mark cheque {c.ChequeNumber} ({c.ChequeAmount:N2}) as {status.ToLowerInvariant()}?")) return;
        try { Store.SetChequeStatus(c, status, bank); }
        catch (InvalidOperationException ex) { MessageWindow.ShowWarning(Owner, "Error", ex.Message); return; }
        Store.LogEvent("CHEQUE_STATUS", "Change Cheque Status", $"Cheque {c.ChequeNumber} of {c.CustomerName}: {status}.");
        Reload(c);
    }
}

/// <summary>A row of Transfer Cash (0143).</summary>
public sealed record CashTransferRow(CashTransferRecord Record)
{
    public string TransferNumber => Record.Number;
    public string Status => "Approved";
    public DateTime Date => Record.Date;
    public string Creator => "Admin";
    public string FromRegister => Record.FromRegister;
    public string ToRegister => Record.Destination;
    public decimal Amount => Record.Amount;
    public string ReasonToReject => "";
    public string Note => Record.Note;
    public string IsDeletable => Record.StartEndRegister.Length > 0 ? "No" : "Yes";
    public string StartEndRegister => Record.StartEndRegister;
}

/// <summary>Transfer Cash (0143): the cash transfers between registers; Add opens Cash Transfer (the billing screen's one).</summary>
public sealed class TransferCashView : RecordManagerView
{
    private readonly CheckBox _pending, _approved, _rejected;

    public TransferCashView(StoreData store, CashRegisterInfo? register) : base(store, false)
    {
        Register = register;
        UseRights(add: "Cash Register - Cash Transfer", delete: "Cash Register - Cash Transfer");
        AddTile("im_add", "Transfer Cash (Insert)", (_, _) => Add(), right: "Cash Register - Cash Transfer");
        AddTile("sim_view", "View Transfer (Enter)", (_, _) => { if (Selected is { } r) Open(r); }, needsRow: true);
        AddTile("sim_delete", "Delete Transfer (Delete)", (_, _) => { if (Selected is { } r) Delete(r); }, needsRow: true, right: "Cash Register - Cash Transfer");
        // Live original (26 Dec 2026, LIVE-G15): filters and search on one line, 21 px under the tiles; the list 41 px under them.
        FilterPanel.Margin = new Thickness(4, 11, 0, 0);
        FilterArea.MinHeight = 33;
        Grid.Margin = new Thickness(0, 8, 3, 0);
        var row = AddFilterRow();
        _pending = AddCheck(row, "Show Pending", true, left: 15, width: 115);
        _approved = AddCheck(row, "Show Approved", true, width: 124);
        _rejected = AddCheck(row, "Show Rejected", true, width: 124);
        UseAutoColumns(
            new AutoColumn("Transfer Number", "TransferNumber"),
            new AutoColumn("Status", "Status"),
            new AutoColumn("Date", "Date", "dd/MM/yyyy hh:mm tt", FixedWidth: 140, Sorted: ListSortDirection.Descending),
            new AutoColumn("Creator", "Creator"),
            new AutoColumn("From Cash Register", "FromRegister"),
            new AutoColumn("To Cash Register", "ToRegister"),
            new AutoColumn("Reason To Reject", "ReasonToReject"),
            new AutoColumn("Note", "Note", Sortable: false),
            new AutoColumn("Is Deletable", "IsDeletable"),
            new AutoColumn("Start /End Cash Register", "StartEndRegister", Fill: true));
        Reload();
    }

    protected override string Title => "Transfer Cash";

    // Transfers are approved when saved in SmartPOS (no approval step), so only "Show Approved" changes the list.
    protected override IEnumerable<object> LoadRows() => _approved?.IsChecked == true
        ? Store.CashTransfers.OrderByDescending(t => t.Date).Select(t => new CashTransferRow(t)) : [];

    protected override string SearchTextOf(object row) => row is CashTransferRow r ? $"{r.TransferNumber} {r.FromRegister} {r.ToRegister}" : "";

    protected override void ResetFilters() { _pending.IsChecked = _approved.IsChecked = _rejected.IsChecked = true; }

    protected override void Add()
    {
        var from = Register ?? Store.Locations[0].Registers[0];
        var dialog = new CashTransferWindow(Store.PeekTransferNumber(from.Location), from, Store.Locations, Store) { Owner = Owner };
        if (dialog.ShowDialog() != true || dialog.Result is not { } result) return;
        try
        {
            var number = result.To is { } register
                ? Store.SaveCashTransfer(from, register, result.Cash, result.Slips, result.Note, result.Adjustment)
                : Store.SaveCashTransferToBank(from, result.BankAccount, result.Cash, result.Slips, result.Note, result.Adjustment);
            Store.LogEvent("CASH_TRANSFER", "Transfer Cash", $"{number}: {result.Cash:N2} from {from.Name} to {result.Destination}.");
        }
        catch (InvalidOperationException ex) { MessageWindow.ShowWarning(Owner, "Error", ex.Message); }
        Reload();
    }

    protected override void Open(object row)
    {
        var r = (CashTransferRow)row;
        new DetailFormWindow("View Cash Transfer",
        [
            new DetailSection(null, 0, new DetailField("no", "Transfer Number", r.TransferNumber), new DetailField("date", "Date", Services.DateFormatting.Stamp(r.Date, "dd/MM/yyyy hh:mm tt")),
                new DetailField("from", "From Cash Register", r.FromRegister), new DetailField("to", "To Cash Register", r.ToRegister),
                new DetailField("amount", "Amount", r.Amount.ToString("N2")), new DetailField("status", "Status", r.Status)),
        ], readOnly: true) { Owner = Owner }.ShowDialog();
    }

    // The original asks first, then refuses the transfer of a started cash register; no message after a delete (live 26 Dec 2026).
    protected override void Delete(object row)
    {
        var transfer = ((CashTransferRow)row).Record;
        if (!MessageWindow.Confirm(Owner, "Information", "Are you sure, you want to delete transfer document?")) return;
        try { Store.DeleteCashTransfer(transfer); }
        catch (InvalidOperationException ex)
        {
            MessageWindow.ShowWarning(Owner, "Error", ex.Message);
            return;
        }
        Store.LogEvent("CASH_TRANSFER_DELETE", "Transfer Cash", $"{transfer.Number}: {transfer.Amount:N2} from {transfer.FromRegister} to {transfer.Destination} deleted.");
        Reload();
    }
}

/// <summary>
/// Financial Transactions (0145, 0146; live original 25 Dec 2026, log E-108): the account lines of every document and
/// journal entry. It opens with all of them, newest first, 15 on a page. The dates, company, business location and
/// financial account count only after View Details. Show FA Transaction Documents lists the journal entries.
/// </summary>
public sealed class FinancialTransactionsView : RecordManagerView
{
    private const int PageSize = 15;
    private readonly DateTimeBox _from, _to;
    private readonly CheckBox _timeRange, _related;
    private readonly RadioButton _documents, _transactions;
    private readonly ComboBox _company, _location, _account;
    private readonly TextBlock _previous, _next;
    private bool _filtered, _chequesOnly;
    private int _page, _matching;

    public FinancialTransactionsView(StoreData store) : base(store, false)
    {
        AddTile("im_add", "Add Journal Entry (Insert)", (_, _) => Add());
        AddTile("sim_delete", "Delete Journal Entry (Delete)", (_, _) => { if (Selected is { } r) Delete(r); }, needsRow: true);
        AddTile("ts_cheque_fa", "Cheque Transactions", (_, _) => { _chequesOnly = !_chequesOnly; FilterChanged(); });
        AddTile("pk_ledger", "Financial Account Ledger", (_, _) => ShowLedger(), needsRow: true);
        AddTile("cm_check", "Trial Balance", (_, _) => ShowTrialBalance());
        AddTile("cm_doc", "Export Financial Transactions", (_, _) => CsvExport.Save(Owner, "Financial Transactions", "FinancialTransactions.csv",
            [new("Business Location", "BusinessLocation", 0), new("Transaction Type", "TransactionType", 0), new("Account Name", "AccountName", 0),
             new("Transaction Date", "TransactionDate", 0, false, "dd/MM/yyyy HH:mm"), new("Credit Amount", "CreditAmount", 0, true, "0.00"),
             new("Debit Amount", "DebitAmount", 0, true, "0.00"), new("Narration Text", "NarrationText", 0), new("Document Number", "DocumentNumber", 0)], Rows));

        var row1 = AddFilterRow();
        AddLabel(row1, "From :", left: 14);
        _from = AddDate(row1, DateTime.Today, 150);
        AddLabel(row1, "To :", left: 8);
        _to = AddDate(row1, DateTime.Today, 150);
        _timeRange = AddCheck(row1, "Apply Time Range", left: 8);
        DateTimeBox.BindRange(_timeRange, _from, _to);
        var details = new Button { Content = "View Details", Width = 72, Margin = new Thickness(6, 0, 0, 0) };
        details.SetResourceReference(StyleProperty, "WinButton");
        details.Click += (_, _) => { _filtered = true; FilterChanged(); };
        row1.Children.Add(details);
        var row2 = AddFilterRow();
        _documents = AddRadio(row2, "fa", "Show FA Transaction Documents", left: 14);
        _transactions = AddRadio(row2, "fa", "Show FA Transactions", true);
        _related = AddCheck(row2, "Show Related Transactions", left: 20);
        var row3 = AddFilterRow();
        AddLabel(row3, "Select Company :", left: 40);
        _company = Combo(row3, Store.Locations.Select(l => l.CompanyName).Distinct());
        AddLabel(row3, "Select Business Location :", left: 10);
        _location = Combo(row3, Store.Locations.Select(l => l.ShopName));
        var row4 = AddFilterRow();
        AddLabel(row4, "Select Financial Account :", left: 6);
        _account = Combo(row4, Store.Table("financial_accounts").Select(a => a.Text("AccountName")).Order());
        FilterPanel.Height = 92;

        // Header height and widths as the live original shows them.
        AddColumn("Business Location", "BusinessLocation");
        AddColumn("Transaction Type", "TransactionType");
        AddColumn("Account Name", "AccountName");
        AddColumn("Transaction Date", "TransactionDate", format: "dd/MM/yyyy hh:mm tt");
        AddColumn("Credit Amount", "CreditAmount", CellKind.Number, "N2");
        AddColumn("Debit Amount", "DebitAmount", CellKind.Number, "N2");
        AddColumn("Narration Text", "NarrationText");
        AddColumn("Cheque Date", "ChequeDate");
        AddColumn("Cheque Number", "ChequeNumber");
        AddColumn("Bank Name", "BankName");
        AddColumn("Cash Register Name", "CashRegister");

        _previous = PageLink("Previous Page", -1);
        _next = PageLink("Next Page", +1);
        var links = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, Height = 18 };
        links.Children.Add(_previous);
        links.Children.Add(_next);
        DockPanel.SetDock(links, Dock.Bottom);
        Body.Children.Insert(Body.Children.IndexOf(RecordsText) + 1, links); // above the count
        Reload();
    }

    private TextBlock PageLink(string text, int step)
    {
        var link = new System.Windows.Documents.Hyperlink(new System.Windows.Documents.Run(text));
        link.Click += (_, _) => { _page += step; Reload(); };
        return new TextBlock(link) { FontWeight = FontWeights.Bold, Margin = new Thickness(8, 0, 8, 0) };
    }

    private ComboBox Combo(StackPanel row, IEnumerable<string> items)
    {
        var box = new ComboBox { Width = 170, Height = 18, IsEditable = true, FontSize = 11 };
        box.Items.Add("");
        foreach (var item in items) box.Items.Add(item);
        row.Children.Add(box);
        return box;
    }

    protected override string Title => "Financial Transactions";

    protected override IEnumerable<object> LoadRows()
    {
        IEnumerable<FaPosting> rows = Store.FaPostings();
        if (_chequesOnly) rows = rows.Where(p => p.TransactionType == "Cheque");
        if (_filtered) rows = Filtered(rows);
        if (_documents.IsChecked == true)
            rows = rows.Where(p => p.TransactionType == "JOURNAL").GroupBy(p => p.DocumentNumber).Select(g => g.First() with
            {
                AccountName = $"{g.Count()} posting(s)", CreditAmount = g.Sum(p => p.CreditAmount), DebitAmount = g.Sum(p => p.DebitAmount),
            });
        return rows.OrderByDescending(p => p.TransactionDate);
    }

    private IEnumerable<FaPosting> Filtered(IEnumerable<FaPosting> rows)
    {
        var (from, to) = (_from.Value, _to.End);
        rows = rows.Where(p => p.TransactionDate >= from && p.TransactionDate <= to);
        if (_location.Text.Length > 0) rows = rows.Where(p => p.BusinessLocation == _location.Text);
        if (_company.Text.Length > 0)
        {
            var shops = Store.Locations.Where(l => l.CompanyName == _company.Text).Select(l => l.ShopName).ToHashSet();
            rows = rows.Where(p => shops.Contains(p.BusinessLocation));
        }
        if (_account.Text.Length > 0)
        {
            var account = _account.Text;
            var matches = rows.Where(p => p.AccountName.StartsWith(account, StringComparison.OrdinalIgnoreCase)).ToList();
            // Show Related Transactions: the other side of each matching document as well.
            rows = _related.IsChecked == true ? rows.Where(p => matches.Any(m => m.DocumentNumber == p.DocumentNumber)) : matches;
        }
        return rows;
    }

    protected override IReadOnlyList<object> PageOf(IReadOnlyList<object> rows)
    {
        _matching = rows.Count;
        _page = Math.Clamp(_page, 0, Math.Max(0, (_matching - 1) / PageSize));
        _previous.Visibility = _page > 0 ? Visibility.Visible : Visibility.Collapsed;
        _next.Visibility = (_page + 1) * PageSize < _matching ? Visibility.Visible : Visibility.Collapsed;
        return rows.Skip(_page * PageSize).Take(PageSize).ToList();
    }

    protected override void FilterChanged()
    {
        _page = 0;
        base.FilterChanged();
    }

    protected override string RecordsCaption(int count) => _matching > PageSize ? $"Showing \"{count}\" Records" : $"Total Records : {count}";

    protected override string SearchTextOf(object row) => row is FaPosting p ? $"{p.AccountName} {p.NarrationText} {p.DocumentNumber} {p.TransactionType}" : "";

    protected override void ResetFilters()
    {
        _filtered = _chequesOnly = false;
        _page = 0;
        _from.SelectedDate = _to.SelectedDate = DateTime.Today;
        _timeRange.IsChecked = _related.IsChecked = false;
        _transactions.IsChecked = true;
        _company.Text = _location.Text = _account.Text = "";
    }

    protected override void Open(object row)
    {
        var p = (FaPosting)row;
        var lines = Store.FaPostings().Where(x => x.DocumentNumber == p.DocumentNumber).ToList();
        ShowList($"Financial Transaction - {p.DocumentNumber}", $"{p.TransactionType} {p.DocumentNumber}: Debit {lines.Sum(x => x.DebitAmount):N2}, Credit {lines.Sum(x => x.CreditAmount):N2}",
            [new("Account Name", "AccountName", 220), new("Debit Amount", "DebitAmount", 110, true, "N2"), new("Credit Amount", "CreditAmount", 110, true, "N2"),
             new("Narration Text", "NarrationText", 320)], lines);
    }

    /// <summary>A journal entry: one debit and one credit posting of the same amount, numbered JV00001...</summary>
    protected override void Add()
    {
        var accounts = Store.Table("financial_accounts").Select(a => a.Text("AccountName")).Order().ToList();
        var form = new DetailFormWindow("Add Journal Entry",
        [
            new DetailSection(null, 0,
                new DetailField("loc", "Business Location", Store.Locations[0].ShopName, DetailKind.Combo) { Options = Store.Locations.Select(l => l.ShopName).ToList(), BoxWidth = 240 },
                new DetailField("date", "Transaction Date", DetailField.DateText(DateTime.Today), DetailKind.Date),
                new DetailField("dr", "Debit Account", "", DetailKind.Combo) { Options = accounts, Required = true, BoxWidth = 240 },
                new DetailField("cr", "Credit Account", "", DetailKind.Combo) { Options = accounts, Required = true, BoxWidth = 240 },
                new DetailField("amount", "Amount", "", DetailKind.Number) { Required = true },
                new DetailField("note", "Narration Text", "", DetailKind.Multiline) { BoxWidth = 300 },
                // Crediting petty cash pays out of a drawer, so it asks which one (live original, Q17).
                new DetailField("register", "Cash Register", Register?.Name ?? "", DetailKind.Combo)
                    { Options = Store.Locations.SelectMany(l => l.Registers).Where(r => r.IsInUse).Select(r => r.Name).ToList(), BoxWidth = 240 }),
        ], validate: f => f.Text("dr") == f.Text("cr") ? "Debit Account and Credit Account must differ."
            : f["amount"].Number <= 0 ? "Amount must be more than zero."
            : StoreData.IsPettyCash(f.Text("cr")) && Store.FindRegister(f.Text("register"))?.Location.ShopName is var shop
                && (shop is null || !f.Text("cr").EndsWith($"({shop})", StringComparison.Ordinal))
                ? "Select a Cash Register of the shop whose petty cash pays." : null) { Owner = Owner };
        if (form.ShowDialog() != true) return;
        if (StoreData.IsPettyCash(form.Text("cr")))
        {
            try
            {
                Store.SaveCashPayment(Store.FindRegister(form.Text("register"))!, form.Text("dr"), form["amount"].Number, form.Text("note"),
                    (form["date"].Date ?? DateTime.Today).Add(DateTime.Now.TimeOfDay));
            }
            catch (InvalidOperationException ex) { MessageWindow.ShowWarning(Owner, "Add Journal Entry", ex.Message); }
            Reload();
            return;
        }
        var number = Store.NextNumber("fa_manual", "JV");
        var date = (form["date"].Date ?? DateTime.Today).Add(DateTime.Now.TimeOfDay);
        var amount = form["amount"].Number;
        var note = form.Text("note").Length > 0 ? form.Text("note") : $"Journal entry {number}";
        Store.AddRow("fa_manual", ("BusinessLocation", form.Text("loc")), ("TransactionType", "JOURNAL"), ("AccountName", form.Text("dr")),
            ("TransactionDate", date), ("CreditAmount", 0m), ("DebitAmount", amount), ("NarrationText", note), ("DocumentNumber", number));
        Store.AddRow("fa_manual", ("BusinessLocation", form.Text("loc")), ("TransactionType", "JOURNAL"), ("AccountName", form.Text("cr")),
            ("TransactionDate", date), ("CreditAmount", amount), ("DebitAmount", 0m), ("NarrationText", note), ("DocumentNumber", number));
        Store.LogEvent("FA_JOURNAL", "Add Journal Entry", $"{number}: {amount:N2} from {form.Text("cr")} to {form.Text("dr")}.");
        Reload();
    }

    protected override void Delete(object row)
    {
        var p = (FaPosting)row;
        if (p.TransactionType == StoreData.CashPaymentType)
        {
            if (!MessageWindow.Confirm(Owner, Title, $"Delete cash payment {p.DocumentNumber}? The money goes back into {p.CashRegister}.")) return;
            try { Store.DeleteCashPayment(p.DocumentNumber); }
            catch (InvalidOperationException ex) { MessageWindow.ShowWarning(Owner, Title, ex.Message); }
            Reload();
            return;
        }
        if (p.TransactionType != "JOURNAL")
        {
            MessageWindow.ShowWarning(Owner, "Error", $"This transaction was posted by {p.DocumentNumber}; it changes only with that document.");
            return;
        }
        if (!MessageWindow.Confirm(Owner, Title, $"Delete journal entry {p.DocumentNumber} (both postings)?")) return;
        Store.Table("fa_manual").RemoveAll(r => r.Text("DocumentNumber") == p.DocumentNumber);
        Store.PersistTables("fa_manual");
        Reload();
    }

    private void ShowLedger()
    {
        if (Selected is not FaPosting p) return;
        var lines = Store.FaPostings().Where(x => x.AccountName == p.AccountName).ToList();
        ShowList($"Financial Account Ledger - {p.AccountName}", $"Balance {lines.Sum(x => x.DebitAmount - x.CreditAmount):N2} Dr",
            [new("Transaction Date", "TransactionDate", 150, false, "dd/MM/yyyy hh:mm tt"), new("Transaction Type", "TransactionType", 120),
             new("Debit Amount", "DebitAmount", 110, true, "N2"), new("Credit Amount", "CreditAmount", 110, true, "N2"), new("Narration Text", "NarrationText", 300)], lines);
    }

    private void ShowTrialBalance()
    {
        // Every account; the statement on the Balance Sheet page lists the account groups.
        var rows = Store.AccountBalances(DateTime.MinValue, DateTime.Today.AddDays(1).AddTicks(-1)).Where(b => b.Value != 0)
            .OrderBy(b => b.Value < 0).ThenBy(b => b.Key)
            .Select(b => new { Account = b.Key, Debit = Math.Max(0, b.Value), Credit = Math.Max(0, -b.Value) }).ToList();
        ShowList("Trial Balance", $"Debit {rows.Sum(r => r.Debit):N2}, Credit {rows.Sum(r => r.Credit):N2}",
            [new("Account Name", "Account", 260), new("Debit", "Debit", 120, true, "N2"), new("Credit", "Credit", 120, true, "N2")], rows);
    }
}

/// <summary>A stock move with its item and warehouse (Stock Transactions 0150).</summary>
public sealed record StockTransactionRow(StockMove Move, Product? Item, string WarehouseName)
{
    public string Name => Item?.Name ?? Move.ItemCode;
    public string Barcode => Item?.Barcode ?? "";
    public DateTime Date => Move.Date;
    public string TransactionType => Move.DocumentType.Length > 0 ? Move.DocumentType : "STOCK";
    public decimal StockIn => Move.StockIn;
    public decimal StockOut => Move.StockOut;
    public string BatchNumber => "";
    public DateTime? ExpiryDate => Item?.ExpiryDate;
    public string Narration => Move.Narration;
    public string DocumentNumber => Move.DocumentNumber;
}

/// <summary>
/// Stock Transactions (0150): company / warehouse / item boxes, the three "Show ... Transactions" checks, From / To,
/// Apply Time Range, View Details; a category tree pane on the left; paged 25. The page opens with every transaction;
/// the dates count from the first View Details on (live original, E-129).
/// </summary>
public sealed class StockTransactionsView : RecordManagerView
{
    private readonly TextBox _company, _warehouse, _item;
    private readonly CheckBox _corrections, _dumps, _transfers, _timeRange;
    private readonly DateTimeBox _from, _to;
    private readonly TreeView _categories = new() { BorderThickness = new Thickness(0) };
    private (DateTime From, DateTime To)? _dates;

    public StockTransactionsView(StoreData store) : base(store, false)
    {
        PutFiltersOnTop();
        AddTile("cm_back", "Hide / Show Category Tree", (_, _) => LeftPane.Visibility =
            LeftPane.Visibility == Visibility.Visible ? Visibility.Collapsed : Visibility.Visible);
        var row1 = FormRow("Company :");
        _company = Box(row1, Store.Locations[0].ShopName);
        _corrections = AddCheck(row1, "Show Stock Correction Transactions", left: 14);
        var row2 = FormRow("Warehouse :");
        _warehouse = Box(row2, "");
        _dumps = AddCheck(row2, "Show Dump Stock Transactions", left: 14);
        var row3 = FormRow("Item :");
        _item = Box(row3, "");
        _transfers = AddCheck(row3, "Show Stock Transfer Transactions", left: 14);
        var row4 = FormRow("From :");
        _from = AddDate(row4, DateTime.Today, 150);
        AddLabel(row4, "To :", left: 18);
        _to = AddDate(row4, DateTime.Today, 150);
        _timeRange = AddCheck(row4, "Apply Time Range", left: 8);
        DateTimeBox.BindRange(_timeRange, _from, _to);
        var details = new Button { Content = "View Details", Width = 95, Height = 22, Margin = new Thickness(6, 0, 0, 0) };
        details.SetResourceReference(StyleProperty, "WinButton");
        details.Click += (_, _) =>
        {
            _dates = (_from.Value, _to.End);
            FilterChanged();
        };
        row4.Children.Add(details);

        // ----- category tree pane (0150 left) -----
        var pane = new DockPanel();
        var tools = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(2) };
        foreach (var (icon, tip, action) in new (string, string, Action)[]
                 {
                     ("cm_list", "Show All Categories", ShowAllCategories), ("cm_filter", "Filter By Category", () => FilterChanged()),
                     ("pb_category", "Expand All", () => DrillTree.SetExpanded(_categories, true)), ("pb_filter", "Collapse All", () => DrillTree.SetExpanded(_categories, false)),
                     ("cm_collapse", "Clear Category Filter", ShowAllCategories),
                 })
        {
            var b = new Button { Content = $"/Assets/Toolbar/{icon}.png", Tag = $"/Assets/Toolbar/{icon}_off.png", ToolTip = tip };
            b.SetResourceReference(StyleProperty, "WindowToolTile");
            b.Click += (_, _) => action();
            tools.Children.Add(b);
        }
        var treeRow = new StackPanel { Margin = new Thickness(8, 4, 4, 4) };
        treeRow.Children.Add(new TextBlock { Text = "Select Category Tree :" });
        var treeBox = new StackPanel { Orientation = Orientation.Horizontal };
        var treeName = new TextBox { Width = 99, Height = 20, Text = "Default", IsReadOnly = true };
        treeName.SetResourceReference(StyleProperty, "FormBox");
        treeName.SetResourceReference(BackgroundProperty, "WindowBrush"); // white in the original
        var apply = new Button { Content = "Apply", Width = 48, Height = 22, Margin = new Thickness(8, 0, 0, 0) };
        apply.SetResourceReference(StyleProperty, "WinButton");
        apply.Click += (_, _) => DrillTree.Fill(_categories, Catalog.AllForManager(), Store.CategoryTreeOrder(treeName.Text));
        var pickTree = new Button { Content = "...", Width = 24, Height = 22, Margin = new Thickness(2, 0, 0, 0) };
        pickTree.SetResourceReference(StyleProperty, "WinButton");
        pickTree.Click += (_, _) =>
        {
            if (CategoryTreeWindow.Pick(Owner, Store) is { } tree) treeName.Text = tree;
        };
        treeBox.Children.Add(treeName);
        treeBox.Children.Add(pickTree);
        treeBox.Children.Add(apply);
        treeRow.Children.Add(treeBox);
        // Empty until Apply (live original, live_parity/D2-066/original/st_open.png).
        _categories.SetResourceReference(StyleProperty, "WinTree");
        _categories.SelectedItemChanged += (_, _) => FilterChanged();
        DockPanel.SetDock(tools, Dock.Top);
        DockPanel.SetDock(treeRow, Dock.Top);
        pane.Children.Add(tools);
        pane.Children.Add(treeRow);
        pane.Children.Add(_categories);
        LeftPane.Width = 272;
        LeftPane.Child = pane;
        LeftPane.Visibility = Visibility.Visible;

        UseAutoColumns(
            new AutoColumn("Name", "Name", FixedWidth: 115),
            new AutoColumn("Barcode", "Barcode"),
            new AutoColumn("Warehouse Name", "WarehouseName", HeaderOnly: true),
            new AutoColumn("Date", "Date", "dd/MM/yyyy hh:mm tt", FixedWidth: 140, Sorted: ListSortDirection.Descending),
            new AutoColumn("Transaction Type", "TransactionType"),
            new AutoColumn("Transaction Stock In", "StockIn", "0.###"),
            new AutoColumn("Transaction Stock Out", "StockOut", "0.###"),
            new AutoColumn("Batch Number", "BatchNumber"),
            new AutoColumn("Expiry Date", "ExpiryDate", "dd/MM/yyyy hh:mm tt", FixedWidth: 140),
            new AutoColumn("Narration", "Narration"),
            new AutoColumn("Document Type", "TransactionType"),
            new AutoColumn("Document Number Number", "DocumentNumber")); // the original's caption

        UsePages(25);
        Reload();
    }

    /// <summary>A filter row with its caption right-aligned before the boxes.</summary>
    private StackPanel FormRow(string caption)
    {
        var row = AddFilterRow();
        row.Height = 26;
        row.Children.Add(new TextBlock { Text = caption, Width = 72, Margin = new Thickness(0, 0, 8, 0), TextAlignment = TextAlignment.Right, VerticalAlignment = VerticalAlignment.Center });
        return row;
    }

    private TextBox Box(StackPanel row, string text)
    {
        var box = new TextBox { Width = 220, Text = text, Height = 20 };
        box.SetResourceReference(StyleProperty, "FormBox");
        box.KeyDown += (_, e) => { if (e.Key == System.Windows.Input.Key.Enter) FilterChanged(); };
        row.Children.Add(box);
        var dots = new Button { Content = "...", Width = 24, Height = 20, Margin = new Thickness(2, 0, 0, 0) };
        dots.SetResourceReference(StyleProperty, "WinButton");
        dots.Click += (_, _) => FilterChanged();
        row.Children.Add(dots);
        return box;
    }

    private void ShowAllCategories()
    {
        if (_categories.Items.OfType<TreeViewItem>().FirstOrDefault() is { } all) all.IsSelected = true;
    }

    protected override string Title => "Stock Transactions";

    protected override IEnumerable<object> LoadRows()
    {
        var items = Catalog.All().ToDictionary(p => p.Code);
        IEnumerable<StockTransactionRow> rows = Catalog.StockMoves.Select(m => new StockTransactionRow(m, items.GetValueOrDefault(m.ItemCode), Catalog.WarehouseOf(m)));
        if (_dates is { } dates) rows = rows.Where(r => r.Date >= dates.From && r.Date <= dates.To);
        // 0150 lists transfers with the three checks clear, so the checks narrow the list to their kinds and none shows all.
        var kinds = new List<string>();
        if (_corrections?.IsChecked == true) kinds.Add("STOCK CORRECTION");
        if (_dumps?.IsChecked == true) kinds.Add("DUMP STOCK");
        if (_transfers?.IsChecked == true) kinds.Add("STOCK TRANSFER");
        if (kinds.Count > 0) rows = rows.Where(r => kinds.Contains(r.TransactionType));
        if (_warehouse is { Text.Length: > 0 }) rows = rows.Where(r => r.WarehouseName.Contains(_warehouse.Text.Trim(), StringComparison.OrdinalIgnoreCase));
        if (_item is { Text.Length: > 0 }) rows = rows.Where(r => r.Name.Contains(_item.Text.Trim(), StringComparison.OrdinalIgnoreCase) || r.Barcode == _item.Text.Trim());
        if (DrillTree.Picked(_categories) is { Path.Count: > 0 } node) rows = rows.Where(r => r.Item is { } item && node.Holds(item));
        return rows.OrderByDescending(r => r.Date);
    }


    protected override string SearchTextOf(object row) => row is StockTransactionRow r ? $"{r.Name} {r.Barcode} {r.TransactionType} {r.Narration}" : "";

    protected override void Open(object row)
    {
        var r = (StockTransactionRow)row;
        // The original opens the document itself (seen for a sale; a purchase is assumed to do the same).
        if (SetUpContextHolder.Context is { } context)
        {
            if (r.TransactionType == "SALES" && Store.Invoices.FirstOrDefault(i => i.Number == r.DocumentNumber) is { } invoice)
            {
                if (Access.Allows(Owner, Store, "Sales Invoice - View")) new InvoiceDetailsWindow(invoice, Store, context.Register) { Owner = Owner }.ShowDialog();
                return;
            }
            if (r.TransactionType == "PURCHASE" && Store.Grns.FirstOrDefault(g => g.Number == r.DocumentNumber) is { } grn)
            {
                if (Access.Allows(Owner, Store, "GRN - View")) new GrnWindow(context, grn, GrnWindowMode.View) { Owner = Owner }.ShowDialog();
                return;
            }
        }
        new DetailFormWindow("View Stock Transaction",
        [
            new DetailSection(null, 0, new DetailField("name", "Name", r.Name), new DetailField("wh", "Warehouse Name", r.WarehouseName),
                new DetailField("date", "Date", Services.DateFormatting.Stamp(r.Date, "dd/MM/yyyy hh:mm tt")), new DetailField("type", "Transaction Type", r.TransactionType),
                new DetailField("doc", "Document Number", r.Move.DocumentNumber), new DetailField("in", "Transaction Stock In", r.StockIn.ToString("0.###")),
                new DetailField("out", "Transaction Stock Out", r.StockOut.ToString("0.###")), new DetailField("note", "Narration", r.Narration, DetailKind.Multiline) { BoxWidth = 300 }),
        ], readOnly: true) { Owner = Owner }.ShowDialog();
    }
}

/// <summary>
/// Credit Card Slips (0155): every card slip in every register. Tiles: Mark Settled (grey tick), Mark Received, Transfer
/// Slips, Change Status, View. Columns as 0155.
/// </summary>
public sealed class CreditCardSlipsView : RecordManagerView
{
    public CreditCardSlipsView(StoreData store) : base(store, false)
    {
        AddTile("cm_check", "Mark Slip As Settled", (_, _) => SetStatus("Settled"), needsRow: true);
        AddTile("cu_loyalty_check", "Mark Slip As Received", (_, _) => SetStatus("Received"), needsRow: true);
        AddGap();
        AddTile("pk_transfer", "Transfer Slips To Another Cash Register", (_, _) => MessageWindow.ShowInfo(Owner, Title,
            "Card slips move with Transfer Cash (Set-Up > Transfer Cash): tick the slips there."));
        AddTile("pk_register_txn", "Settled Slips Summary", (_, _) => Summary());
        AddTile("sim_view", "View Slip (Enter)", (_, _) => { if (Selected is { } r) Open(r); }, needsRow: true);
        AddTile("sd_find", "Show Additional Transaction Detail",
            (_, _) => new CreditCardTransactionDetailWindow { Owner = Owner }.ShowDialog(), needsRow: true);
        AddColumn("Card Holder Name", "CardHolderName");
        AddColumn("Approval Number", "ApprovalNumber");
        AddColumn("Bank Name", "BankName");
        AddColumn("Date", "Date", format: "dd/MM/yyyy hh:mm");
        AddColumn("Amount", "Amount", CellKind.Number, "N2");
        AddColumn("Status", "Status");
        AddColumn("Register Number", "RegisterNumber");
        AddColumn("Register Name", "RegisterName");
        AddColumn("Location Name", "LocationName");
        AddColumn("Login Name", "LoginName");
        Reload();
    }

    protected override string Title => "Credit Card Slips";
    protected override IEnumerable<object> LoadRows() => Store.CardSlipRows();
    protected override string SearchTextOf(object row) => row is StoreData.CardSlipRow r ? $"{r.CardHolderName} {r.ApprovalNumber} {r.BankName} {r.RegisterName}" : "";

    private void SetStatus(string status)
    {
        if (Selected is not StoreData.CardSlipRow r) return;
        if (r.Status == status) { MessageWindow.ShowInfo(Owner, Title, $"The slip is already {status.ToLowerInvariant()}."); return; }
        Store.CardSlipStatus[r.ApprovalNumber] = status;
        Store.LogEvent("CARD_SLIP", "Change Card Slip Status", $"Card slip {r.ApprovalNumber} ({r.Amount:N2}): {status}.");
        Reload();
        SelectWhere(o => ((StoreData.CardSlipRow)o).ApprovalNumber == r.ApprovalNumber);
    }

    private void Summary()
    {
        var rows = Store.CardSlipRows();
        MessageWindow.ShowInfo(Owner, Title,
            $"Received: {rows.Count(r => r.Status == "Received")} slip(s), {rows.Where(r => r.Status == "Received").Sum(r => r.Amount):N2}\n" +
            $"Settled: {rows.Count(r => r.Status == "Settled")} slip(s), {rows.Where(r => r.Status == "Settled").Sum(r => r.Amount):N2}");
    }

    protected override void Open(object row)
    {
        var r = (StoreData.CardSlipRow)row;
        new DetailFormWindow("View Card Slip",
        [
            new DetailSection(null, 0, new DetailField("holder", "Card Holder Name", r.CardHolderName), new DetailField("approval", "Approval Number", r.ApprovalNumber),
                new DetailField("bank", "Bank Name", r.BankName), new DetailField("date", "Date", Services.DateFormatting.Stamp(r.Date, "dd/MM/yyyy hh:mm tt")),
                new DetailField("amount", "Amount", r.Amount.ToString("N2")), new DetailField("status", "Status", r.Status),
                new DetailField("register", "Register Name", $"{r.RegisterNumber} - {r.RegisterName}"), new DetailField("loc", "Location Name", r.LocationName)),
        ], readOnly: true) { Owner = Owner }.ShowDialog();
    }
}

/// <summary>A measuring unit row (0156): Name, Sort Index, Color.</summary>
public sealed record MeasuringUnitRow(MeasuringUnit Unit, int SortIndex, string Color)
{
    public string Name => Unit.Name;
}

/// <summary>
/// Measuring Units (0156): Show Images; add / edit / delete / two layout tiles; Name, Sort Index, Color. A unit in
/// use by an item cannot be deleted or renamed away.
/// </summary>
public sealed class MeasuringUnitsView : RecordManagerView
{
    public MeasuringUnitsView(StoreData store) : base(store, false)
    {
        AddTile("im_add", "Add Measuring Unit (Insert)", (_, _) => Add());
        AddTile("sim_edit", "Edit Measuring Unit", (_, _) => { if (Selected is { } r) Edit((MeasuringUnitRow)r); }, needsRow: true);
        AddTile("sim_delete", "Delete Measuring Unit (Delete)", (_, _) => { if (Selected is { } r) Delete(r); }, needsRow: true);
        AddTile("st_columns", "Show / Hide Columns");
        AddTile("st_report", "Measuring Unit Report", (_, _) => ShowList("Measuring Units", "Items per measuring unit",
            [new("Name", "Name", 160), new("Items", "Count", 80, true)],
            Rows.Cast<MeasuringUnitRow>().Select(u => new { u.Name, Count = Catalog.All().Count(p => p.Unit == u.Name) }).ToList()));
        AddTile("im_tiles_view", "Show As Tiles");
        var row = AddFilterRow();
        AddCheck(row, "Show Images", left: 4);
        AddColumn("Name", "Name", sorted: System.ComponentModel.ListSortDirection.Ascending);
        AddColumn("Sort Index", "SortIndex");
        AddColumn("Color", "Color");
        Reload();
    }

    protected override string Title => "Measuring Units";

    protected override IEnumerable<object> LoadRows() => Catalog.Units.Select(u =>
    {
        Store.UnitExtras.TryGetValue(u.Name, out var extra);
        return new MeasuringUnitRow(u, extra.SortIndex, extra.Color);
    }).OrderBy(r => r.Name, StringComparer.OrdinalIgnoreCase);

    protected override string SearchTextOf(object row) => ((MeasuringUnitRow)row).Name;

    protected override void Add() => Edit(null);
    protected override void Open(object row) => Edit((MeasuringUnitRow)row, readOnly: true);

    private void Edit(MeasuringUnitRow? row, bool readOnly = false)
    {
        var form = new DetailFormWindow(row is null ? "Add Measuring Unit" : readOnly ? "View Measuring Unit" : "Edit Measuring Unit",
        [
            new DetailSection(null, 0,
                new DetailField("name", "Name", row?.Name ?? "") { Required = true },
                new DetailField("desc", "Description", row?.Unit.Description ?? "") { BoxWidth = 240 },
                new DetailField("dec", "Decimal Places", (row?.Unit.DecimalPlaces ?? 0).ToString(), DetailKind.Number),
                new DetailField("sort", "Sort Index", (row?.SortIndex ?? 0).ToString(), DetailKind.Number),
                new DetailField("color", "Color", row?.Color ?? "", DetailKind.Combo) { Options = ["", "Red", "Green", "Blue", "Orange", "Purple", "Grey"] }),
        ], readOnly, validate: f =>
        {
            var name = f.Text("name");
            if (Catalog.Units.Any(u => u != row?.Unit && u.Name.Equals(name, StringComparison.OrdinalIgnoreCase))) return $"Measuring unit {name} already exists.";
            if (f["dec"].Number is < 0 or > 4) return "Decimal Places must be 0 to 4.";
            if (row is not null && !row.Name.Equals(name, StringComparison.OrdinalIgnoreCase) && Catalog.All().Any(p => p.Unit == row.Name || p.PurchaseUnit == row.Name))
                return $"{row.Name} is used by items, so it cannot be renamed.";
            return null;
        }) { Owner = Owner };
        if (form.ShowDialog() != true || readOnly) return;
        var unit = new MeasuringUnit(form.Text("name"), form.Text("desc"), (int)form["dec"].Number);
        if (row is null) Catalog.Units.Add(unit);
        else
        {
            Catalog.Units[Catalog.Units.IndexOf(row.Unit)] = unit;
            Store.UnitExtras.Remove(row.Name);
        }
        Store.UnitExtras[unit.Name] = ((int)form["sort"].Number, form.Text("color"));
        Store.LogEvent("MEASURING_UNIT", row is null ? "Add Measuring Unit" : "Edit Measuring Unit", $"Measuring unit {unit.Name} saved.");
        Reload();
        SelectWhere(o => ((MeasuringUnitRow)o).Name == unit.Name);
    }

    protected override void Delete(object row)
    {
        var r = (MeasuringUnitRow)row;
        var used = Catalog.All().Count(p => p.Unit == r.Name || p.PurchaseUnit == r.Name);
        if (used > 0) { MessageWindow.ShowWarning(Owner, "Error", $"{r.Name} is used by {used} item(s), so it cannot be deleted."); return; }
        if (!MessageWindow.Confirm(Owner, Title, $"Delete measuring unit {r.Name}?")) return;
        Catalog.Units.Remove(r.Unit);
        Store.UnitExtras.Remove(r.Name);
        Reload();
    }
}
