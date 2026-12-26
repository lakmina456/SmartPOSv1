using System.Windows;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>
/// Warehouse Management (09_Stock/0076, 0077): the warehouses of every business location with Add / Edit / View /
/// Delete and the four filters (active, inactive, associated with a customer, all). The Set-Up page "Warehouses" and
/// the From / To / Correction Warehouse pickers of the stock transfer, stock correction and GRN forms. A picker only
/// lists the warehouses the form allows (0077: To leaves out the From warehouse) and cannot pick an inactive one.
/// Measured on 0076 (1019 px screenshot, 1 px ≈ 1.89 WPF units).
/// </summary>
public sealed class WarehouseManagerView : RecordManagerView
{
    private readonly Func<Warehouse, bool> _allowed;
    private readonly System.Windows.Controls.RadioButton _active, _inactive, _customer, _all;

    public WarehouseManagerView(StoreData store, bool isPicker = false, Func<Warehouse, bool>? allowed = null, string? current = null)
        : base(store, isPicker)
    {
        _allowed = allowed ?? (_ => true);
        AddTile("im_add", "Add Warehouse (Insert)", (_, _) => Add());
        AddTile("sim_edit", "Edit Warehouse", (_, _) => Edit(), needsRow: true);
        AddTile("sim_view", "View Warehouse (Enter)", (_, _) => { if (Selected is { } r) Open(r); }, needsRow: true);
        AddTile("sim_delete", "Delete Warehouse (Delete)", (_, _) => { if (Selected is { } r) Delete(r); }, needsRow: true);

        var row1 = AddFilterRow();
        _active = AddRadio(row1, "show", "Show Active Warehouse only", left: 14, width: 265);
        _inactive = AddRadio(row1, "show", "Show Inactive Warehouse only");
        var row2 = AddFilterRow();
        _customer = AddRadio(row2, "show", "Show Only Warehouse Associated With Customer", left: 14, width: 265);
        // No radio shows as chosen in 0076; Show All is a guess that matches the 3 records listed there.
        _all = AddRadio(row2, "show", "Show All", isChecked: true);

        AddColumn("Business Location Name", "LocationName");
        AddColumn("Warehouse Name", "Name");
        AddColumn("Is Default Warehouse", "IsDefaultText");
        AddColumn("Is Used For Stock Correction", "IsUsedForStockCorrectionText");
        AddColumn("Is Active", "IsActiveText");
        AddColumn("Is Transit Warehouse", "IsTransitText");
        AddColumn("Customer", "CustomerName");

        Reload();
        if (current is not null) SelectWhere(r => ((Warehouse)r).Name == current);
    }

    protected override string Title => "Warehouse Management";
    public Warehouse? SelectedWarehouse => Selected as Warehouse;

    protected override IEnumerable<object> LoadRows()
    {
        foreach (var warehouse in Store.Warehouses)
            warehouse.CustomerName = Store.Customers.FirstOrDefault(c => c.Code == warehouse.CustomerCode)?.Name ?? "";
        return Store.Warehouses.Where(_allowed)
            .Where(w => _all.IsChecked == true
                        || (_active.IsChecked == true && w.IsActive)
                        || (_inactive.IsChecked == true && !w.IsActive)
                        || (_customer.IsChecked == true && w.IsAssociatedWithCustomer))
            .OrderBy(w => Store.Locations.IndexOf(w.Location)).ThenBy(w => w.IsUsedForStockCorrection).ThenByDescending(w => w.IsDefault).ThenBy(w => w.Name);
    }

    protected override string SearchTextOf(object row) => $"{((Warehouse)row).Name} {((Warehouse)row).LocationName}";

    protected override void ResetFilters() => _all.IsChecked = true;

    protected override string? CannotPick(object row) =>
        ((Warehouse)row).IsActive ? null : $"{((Warehouse)row).Name} is inactive, so it cannot be picked.";

    protected override void Add() => ShowForm(null, readOnly: false);
    private void Edit() { if (SelectedWarehouse is { } w) ShowForm(w, readOnly: false); }
    protected override void Open(object row) => ShowForm((Warehouse)row, readOnly: true);

    private void ShowForm(Warehouse? warehouse, bool readOnly)
    {
        var location = warehouse?.Location ?? CurrentLocation;
        var title = warehouse is null ? "Add Warehouse" : readOnly ? "View Warehouse" : "Edit Warehouse";
        var form = new DetailFormWindow(title,
        [
            new DetailSection(null, 0,
                new DetailField("location", "Business Location", location.ShopName, DetailKind.Lookup)
                {
                    Required = true, BoxWidth = 220, ReadOnly = warehouse is not null,
                    Pick = current =>
                    {
                        var picker = new PickerWindow("Select Business Location", [new ReportColumn("Shop Name", "ShopName", 260)],
                            Store.Locations, o => ((BusinessLocation)o).ShopName, current) { Owner = Owner };
                        return picker.ShowDialog() == true ? picker.SelectedName : null;
                    },
                },
                new DetailField("name", "Warehouse Name", warehouse?.Name ?? "") { Required = true, BoxWidth = 220 },
                new DetailField("default", "Is Default Warehouse", (warehouse?.IsDefault ?? false).ToString(), DetailKind.Check),
                new DetailField("correction", "Is Used For Stock Correction", (warehouse?.IsUsedForStockCorrection ?? false).ToString(), DetailKind.Check)
                    { ReadOnly = warehouse is not null },
                new DetailField("active", "Is Active", (warehouse?.IsActive ?? true).ToString(), DetailKind.Check),
                new DetailField("transit", "Is Transit Warehouse", (warehouse?.IsTransit ?? false).ToString(), DetailKind.Check),
                // Settings > General > Allow To Associate Customer With Warehouse (tutorial D139).
                new DetailField("customer", "Customer", Store.Customers.FirstOrDefault(c => c.Code == warehouse?.CustomerCode)?.Name ?? "", DetailKind.Lookup)
                {
                    BoxWidth = 220, ReadOnly = !Store.Settings.CustomerWarehouses,
                    Pick = _ => new CustomerManagerWindow(Store) { Owner = Owner } is var picker && picker.ShowDialog() == true ? picker.Picked?.Name : null,
                }),
        ], readOnly, validate: f =>
        {
            if (f.Checked("default") && f.Checked("correction")) return "A stock correction warehouse cannot be the default warehouse.";
            if (f.Checked("default") && !f.Checked("active")) return "The default warehouse must be active.";
            if (warehouse is { IsDefault: true } && !f.Checked("default"))
                return "Make another warehouse the default instead; a location always has one default warehouse.";
            if (f.Text("customer").Trim().Length > 0 && Store.FindCustomer(f.Text("customer")) is null)
                return $"{f.Text("customer")} is not a customer.";
            return null;
        }) { Owner = Owner };
        if (form.ShowDialog() != true || readOnly) return;
        var oldName = warehouse?.Name ?? "";
        var target = warehouse ?? new Warehouse { Name = "", Location = Store.LocationNamed(form.Text("location")) };
        var backup = (target.Name, target.IsDefault, target.IsUsedForStockCorrection, target.IsActive, target.IsTransit, target.CustomerCode);
        target.Name = form.Text("name");
        target.IsDefault = form.Checked("default");
        target.IsUsedForStockCorrection = form.Checked("correction");
        target.IsActive = form.Checked("active");
        target.IsTransit = form.Checked("transit");
        target.CustomerCode = Store.FindCustomer(form.Text("customer"))?.Code ?? "";
        try
        {
            Store.SaveWarehouse(target, warehouse, oldName);
            if (target.IsDefault) target.Location.DefaultWarehouse = target.Name;
        }
        catch (InvalidOperationException ex)
        {
            (target.Name, target.IsDefault, target.IsUsedForStockCorrection, target.IsActive, target.IsTransit, target.CustomerCode) = backup;
            MessageWindow.ShowWarning(Owner, title, ex.Message);
            return;
        }
        Reload(target);
        if (Grid.SelectedItem != target) { _all.IsChecked = true; Reload(target); }
    }

    protected override void Delete(object row)
    {
        var warehouse = (Warehouse)row;
        if (!MessageWindow.Confirm(Owner, "Delete Warehouse", $"Delete warehouse {warehouse.Name}?")) return;
        try { Store.DeleteWarehouse(warehouse); }
        catch (InvalidOperationException ex)
        {
            MessageWindow.ShowWarning(Owner, "Delete Warehouse", ex.Message);
            return;
        }
        Reload();
    }
}

/// <summary>The Warehouse Management picker (0076 From warehouse, 0077 To warehouse), 777 x 471 as in the reference.</summary>
public sealed class WarehousePickerWindow : ManagerHostWindow
{
    private readonly WarehouseManagerView _view;

    public WarehousePickerWindow(StoreData store, Func<Warehouse, bool> allowed, string? current)
        : this(new WarehouseManagerView(store, isPicker: true, allowed, current)) { }

    private WarehousePickerWindow(WarehouseManagerView view) : base(view, "Warehouse Management", 777, 471, isPicker: true) => _view = view;

    public Warehouse? Selected => _view.SelectedWarehouse;
}
