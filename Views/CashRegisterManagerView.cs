using System.Windows;
using System.Windows.Controls;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>
/// Manage Cash Register (10_Cash_Registers/0081, and 08_GRN_Purchase/0066 as the GRN's Pay In Cash picker). The
/// Set-Up page "Cash Registers" and the cash register picker of the GRN form and the GRN manager. 16 tiles in four
/// groups (4 | 4 | 5 | 3); their tooltips are the ones the button audit recorded for this screen
/// (HDPOS_Investigation/button_audit/screenshots/12_Window_Change_Cash_Register_Manage_Cash_Register.md), except the
/// fourth tile of group 2 (the "no entry" sign), which the audit does not list and is taken to disable / enable a
/// register. Show General / Adjusted / All filter on Is Adjustment Cash Register. A register that is not in use cannot
/// be picked. Measured on 0081 (1019 px screenshot, 1 px ≈ 1.89 WPF units): rows hold two lines.
/// </summary>
public sealed class CashRegisterManagerView : RecordManagerView
{
    private readonly RadioButton _general, _adjusted, _all;

    public CashRegisterManagerView(StoreData store, bool isPicker = false, CashRegisterInfo? current = null)
        : base(store, isPicker)
    {
        UseRights(add: "Cash Register - Add", delete: "Cash Register - Edit");
        AddTile("im_add", "Add Cash Register", (_, _) => Add(), right: "Cash Register - Add");
        AddTile("sim_edit", "Edit Cash Register", (_, _) => { if (SelectedRegister is { } r) ShowForm(r, readOnly: false); }, needsRow: true, right: "Cash Register - Edit");
        AddTile("sim_view", "View Cash Register", (_, _) => { if (Selected is { } r) Open(r); }, needsRow: true);
        AddTile("sim_delete", "Delete Cash Register", (_, _) => { if (Selected is { } r) Delete(r); }, needsRow: true, right: "Cash Register - Edit");
        AddGap();
        AddTile("pk_register", "Cash Register Amount Details", (_, _) => AmountDetails(), needsRow: true);
        AddTile("pk_transfer", "View Cash Register Transaction", (_, _) => Transactions(), needsRow: true, right: "Cash Register - View Transactions");
        AddTile("pk_shift", "Transfer Cash", (_, _) => TransferCash(), needsRow: true, right: "Cash Register - Cash Transfer");
        AddTile("pk_disable", "Disable / Enable Cash Register", (_, _) => ToggleInUse(), needsRow: true, right: "Cash Register - Edit");
        AddGap();
        AddTile("pk_register_txn", "Cash Registers Sales invoices", (_, _) => SalesInvoices(), needsRow: true);
        AddTile("pk_cart", "Cash Registers Sales Returns", (_, _) => SalesReturns(), needsRow: true);
        // SmartPOS does not save estimates or advance bookings yet, so these two say so.
        AddTile("pk_register_cash", "Cash Registers Estimates", null);
        AddTile("pk_register_open", "Cash Registers Advance Booking", null);
        AddTile("pk_register_in", "Cash Register Receive Payment", (_, _) => ReceivedPayments(), needsRow: true);
        AddGap();
        AddTile("pk_register_truck", "Cash Register Purchases", (_, _) => Purchases(), needsRow: true);
        // Purchase returns are not built yet.
        AddTile("pk_register_cart", "Cash Register Purchases Returns", null);
        AddTile("pk_register_coins", "Cash Register Payment To Supplier", (_, _) => SupplierPayments(), needsRow: true);

        var row = AddFilterRow();
        _general = AddRadio(row, "show", "Show General Cash Register", isChecked: true, left: 4);
        _adjusted = AddRadio(row, "show", "Show Adjusted Cash Register", left: 18);
        _all = AddRadio(row, "show", "Show All", left: 18);

        // As the GRN's Pay In Cash picker (08_GRN_Purchase/0066) the window is narrower: the first columns are
        // narrower and the rows hold four wrapped lines.
        AddColumn("Location Name", "LocationName");
        AddColumn("Register Number", "RegisterNumber");
        AddColumn("Register Name", "RegisterName");
        AddColumn("Is Main Cash Register", "IsMainText");
        AddColumn("Current Cash Amount", "Cash", CellKind.Number, "N2");
        AddColumn("Is In Use", "IsInUseText");
        AddColumn("Is Adjustment Cash Register", "IsAdjustmentText");
        AddColumn("Prefix", "Prefix");
        AddColumn("Login", "Login");
        AddColumn("Is Limited Item", "IsLimitedItemText");

        Reload();
        if (current is not null)
        {
            if (current.IsAdjustment) { _all.IsChecked = true; Reload(); }
            SelectWhere(r => ReferenceEquals(r, current));
        }
    }

    /// <summary>Set-Up passes its context so Sales invoices / Sales Returns open with the billing screen's services.</summary>
    public SetUpContext? Context { get; set; }

    protected override string Title => "Manage Cash Register";
    public CashRegisterInfo? SelectedRegister => Selected as CashRegisterInfo;

    protected override IEnumerable<object> LoadRows() =>
        Store.Locations.SelectMany(l => l.Registers)
            .Where(r => _all.IsChecked == true || (_adjusted.IsChecked == true ? r.IsAdjustment : !r.IsAdjustment));

    protected override string SearchTextOf(object row)
    {
        var r = (CashRegisterInfo)row;
        return $"{r.LocationName} {r.Name} {r.Prefix} {r.Login}";
    }

    protected override void ResetFilters() => _general.IsChecked = true;

    protected override string? CannotPick(object row) =>
        ((CashRegisterInfo)row).IsInUse ? null : $"{((CashRegisterInfo)row).Name} is disabled, so it cannot be used.";

    protected override void Add() => ShowForm(null, readOnly: false);
    protected override void Open(object row) => ShowForm((CashRegisterInfo)row, readOnly: true);

    /// <summary>
    /// Add New Cash Register (0083): Business Location, Cash Register Number / Name / Prefix, "Associate Cash Register
    /// with this Login" which unlocks For Login, Is Main Cash Register (greyed: the first register of a location is its
    /// main one) and Is Adjustment Cash Register, with Advance, Create and Cancel. Edit and View use the same form.
    /// Invoices keep the register's name, so Edit cannot rename a register or move it to another location.
    /// </summary>
    private void ShowForm(CashRegisterInfo? register, bool readOnly)
    {
        var location = register?.Location ?? SelectedRegister?.Location ?? CurrentLocation;
        var nextNumber = (location.Registers
            .Select(r => int.TryParse(r.RegisterNumber, out var n) ? n : 0).DefaultIfEmpty(0).Max() + 1).ToString("00");
        var limited = register?.IsLimitedItem ?? false;
        // The original shows Is Master Cash Register only while this General setting is on (D2-020).
        var showMaster = Store.Settings.Flag("gen.master_register_only");
        DetailField[] masterField = showMaster
            ? [new DetailField("master", "Is Master Cash Register", (register?.IsMaster ?? false).ToString(), DetailKind.Check)] : [];
        var title = register is null ? "Add New Cash Register" : readOnly ? "View Cash Register" : "Edit Cash Register";
        var form = new DetailFormWindow(title,
        [
            new DetailSection(null, 0,
            [
                new DetailField("location", "Business Location", register is null ? "" : location.ShopName, DetailKind.Lookup)
                {
                    Required = true, BoxWidth = 172, ReadOnly = register is not null,
                    Pick = current =>
                    {
                        var picker = new BusinessLocationManagerWindow(Store, isPicker: true, current) { Owner = Owner };
                        return picker.ShowDialog() == true ? picker.SelectedLocation?.ShopName : null;
                    },
                },
                new DetailField("number", "Cash Register Number", register?.RegisterNumber ?? "") { Required = true, BoxWidth = 195, ReadOnly = register is not null },
                new DetailField("name", "Cash Register Name", register?.RegisterName ?? "") { Required = true, BoxWidth = 195, ReadOnly = register is not null },
                new DetailField("prefix", "Cash Register Prefix", register?.Prefix ?? "") { BoxWidth = 195 },
                new DetailField("associate", "Associate Cash Register with this Login", (register is { Login.Length: > 0 }).ToString(), DetailKind.Check),
                new DetailField("login", "For Login", register?.Login ?? "", DetailKind.Lookup)
                {
                    BoxWidth = 172, EnabledBy = "associate",
                    Pick = current =>
                    {
                        var picker = new PickerWindow("Select Login",
                            [new ReportColumn("Login", "Name", 160), new ReportColumn("Login Group", "Group", 160)],
                            Store.Logins, o => ((LoginAccount)o).Name, current) { Owner = Owner };
                        return picker.ShowDialog() == true ? picker.SelectedName : null;
                    },
                },
                new DetailField("main", "Is Main Cash Register", (register?.IsMain ?? location.Registers.Count == 0).ToString(), DetailKind.Check) { ReadOnly = true },
                new DetailField("adjustment", "Is Adjustment Cash Register", (register?.IsAdjustment ?? false).ToString(), DetailKind.Check)
                    { ReadOnly = register is { IsMain: true } },
                .. masterField,
            ]),
        ], readOnly, validate: f =>
        {
            if (f.Checked("associate") && f.Text("login").Length == 0) return "Select the login to associate the cash register with.";
            if (f.Checked("associate") && Store.Logins.All(l => !l.Name.Equals(f.Text("login"), StringComparison.OrdinalIgnoreCase)))
                return $"There is no login named {f.Text("login")}.";
            if (register is null && Store.Locations.All(l => l.ShopName != f.Text("location"))) return "Select the business location from the list.";
            return null;
        }, acceptText: register is null ? "Create" : "Save (F8)",
        extraButtons: [("Advance", f => limited = AdvanceSettings(f, limited, readOnly))]) { Owner = Owner };
        if (form.ShowDialog() != true || readOnly) return;

        var login = form.Checked("associate") ? form.Text("login") : "";
        if (register is null)
        {
            try
            {
                register = Store.AddCashRegister(Store.LocationNamed(form.Text("location")), form.Text("number"), form.Text("name"),
                    form.Text("prefix"), login, form.Checked("adjustment"));
            }
            catch (InvalidOperationException ex)
            {
                MessageWindow.ShowWarning(Owner, title, ex.Message);
                return;
            }
        }
        else
        {
            register.Prefix = form.Text("prefix");
            register.Login = login;
            if (!register.IsMain) register.IsAdjustment = form.Checked("adjustment");
        }
        register.IsLimitedItem = limited;
        if (showMaster)
        {
            // A location has one master cash register.
            if (form.Checked("master")) foreach (var other in register.Location.Registers) other.IsMaster = false;
            register.IsMaster = form.Checked("master");
        }
        SaveRegisters(title);
        if (register.IsAdjustment != (_adjusted.IsChecked == true) && _all.IsChecked != true) _all.IsChecked = true;
        Reload(register);
    }

    /// <summary>
    /// Advance (0083): the reference does not show what it opens. Taken to hold the register's extra settings, here
    /// Is Limited Item (a column of 0081 that the Add form does not show). A guess.
    /// </summary>
    private bool AdvanceSettings(Window owner, bool limited, bool readOnly)
    {
        var form = new DetailFormWindow("Advance",
        [
            new DetailSection(null, 0,
                new DetailField("limited", "Is Limited Item (sell only the items allowed for this cash register)", limited.ToString(), DetailKind.Check)),
        ], readOnly, acceptText: "OK (F8)") { Owner = owner };
        return form.ShowDialog() == true && !readOnly ? form.Checked("limited") : limited;
    }

    protected override void Delete(object row)
    {
        var r = (CashRegisterInfo)row;
        string? reason = null;
        if (r.IsMain) reason = $"{r.Name} is the main cash register of {r.LocationName}, so it cannot be deleted.";
        else if (ReferenceEquals(r, Register)) reason = $"{r.Name} is the cash register the billing screen is using, so it cannot be deleted.";
        else if (r.Total != 0) reason = $"{r.Name} still holds {r.Total:N2}. Transfer the amount to another cash register first.";
        else if (Store.RegisterTransactions(r).Count > 0) reason = $"{r.Name} has transactions, so it cannot be deleted. Disable it instead.";
        if (reason is not null)
        {
            MessageWindow.ShowWarning(Owner, "Delete Cash Register", reason);
            return;
        }
        if (!MessageWindow.Confirm(Owner, "Delete Cash Register", $"Delete cash register {r.Name}?")) return;
        r.Location.Registers.Remove(r);
        SaveRegisters("Delete Cash Register");
        Reload();
    }

    private void ToggleInUse()
    {
        if (SelectedRegister is not { } r) return;
        if (r.IsInUse && (r.IsMain || ReferenceEquals(r, Register)))
        {
            MessageWindow.ShowWarning(Owner, Title, r.IsMain ? "The main cash register cannot be disabled."
                : $"{r.Name} is the cash register the billing screen is using, so it cannot be disabled.");
            return;
        }
        if (!MessageWindow.Confirm(Owner, Title, $"{(r.IsInUse ? "Disable" : "Enable")} cash register {r.Name}?")) return;
        r.IsInUse = !r.IsInUse;
        SaveRegisters(Title);
        Reload(r);
    }

    /// <summary>Writes the registers to the database, so an added, edited, disabled or deleted register survives a restart.</summary>
    private void SaveRegisters(string title)
    {
        try { Store.PersistLocations(); }
        catch (InvalidOperationException ex) { MessageWindow.ShowWarning(Owner, title, ex.Message); }
    }

    private void AmountDetails()
    {
        if (SelectedRegister is not { } r) return;
        if (new CashRegisterAmountWindow(r) { Owner = Owner }.ShowDialog() == true)
            MessageWindow.ShowInfo(Owner, "Cash Register Amount Details", "Printing the cash register amount is not built yet.");
    }

    private void Transactions()
    {
        if (SelectedRegister is { } r) new CashRegisterTransactionWindow(Store, r) { Owner = Owner }.ShowDialog();
    }

    /// <summary>Transfer Cash: the billing screen's Cash Transfer window, from the selected register.</summary>
    private void TransferCash()
    {
        if (SelectedRegister is not { } from) return;
        if (!from.IsInUse)
        {
            MessageWindow.ShowWarning(Owner, "Transfer Cash", $"{from.Name} is disabled, so cash cannot be transferred from it.");
            return;
        }
        var window = new CashTransferWindow(Store.PeekTransferNumber(from.Location), from, Store.Locations, Store) { Owner = Owner };
        if (window.ShowDialog() != true || window.Result is not { } transfer) return;
        try
        {
            var number = transfer.To is { } register
                ? Store.SaveCashTransfer(from, register, transfer.Cash, transfer.Slips, transfer.Note, transfer.Adjustment)
                : Store.SaveCashTransferToBank(from, transfer.BankAccount, transfer.Cash, transfer.Slips, transfer.Note, transfer.Adjustment);
            var message = $"Cash transfer {number} saved: {transfer.Cash:N2} cash and {transfer.Slips.Count} card slip(s) to {transfer.Destination}.";
            if (transfer.Print) message += " Printing is not built yet.";
            MessageWindow.ShowInfo(Owner, "Transfer Cash", message);
        }
        catch (InvalidOperationException ex)
        {
            MessageWindow.ShowWarning(Owner, "Transfer Cash", ex.Message);
        }
        Reload(from);
    }

    private void SalesInvoices()
    {
        if (SelectedRegister is not { } r) return;
        var context = new SalesInvoiceManagerContext(Store, [], Context?.Register ?? Register ?? r) { CashRegisterName = r.Name };
        new SalesInvoiceManagerWindow(context, isPicker: false) { Owner = Owner }.ShowDialog();
        Reload(r);
    }

    private void SalesReturns()
    {
        if (SelectedRegister is not { } r) return;
        new SalesReturnManagerWindow(Catalog, Context?.Dialogs ?? new DialogService(), Store, Context?.Register ?? Register ?? r)
            { Owner = Owner, CashRegisterName = r.Name }.ShowDialog();
        Reload(r);
    }

    private void ReceivedPayments()
    {
        if (SelectedRegister is not { } r) return;
        var rows = Store.RegisterTransactions(r).Where(t => t.Type == "Receive Payment").OrderByDescending(t => t.Date).ToList();
        ShowList("Cash Register Receive Payment", $"Payments received into {r.Name} ({r.LocationName})",
        [
            new ReportColumn("Document Number", "DocumentNumber", 130), new ReportColumn("Date", "Date", 130, Format: "dd/MM/yyyy hh:mm tt"),
            new ReportColumn("Currency Type", "CurrencyType", 100), new ReportColumn("Amount", "Credit", 110, true, "N2"),
            new ReportColumn("Narration", "Narration", 240),
        ], rows);
    }

    private void Purchases()
    {
        if (SelectedRegister is not { } r) return;
        var rows = Store.Grns.Where(g => g.IsPaymentByCash && g.CashRegister == r.Name).OrderByDescending(g => g.Date).ToList();
        ShowList("Cash Register Purchases", $"GRNs paid in cash from {r.Name} ({r.LocationName})",
        [
            new ReportColumn("GRN Number", "Number", 120), new ReportColumn("Date", "Date", 100, Format: "dd/MM/yyyy"),
            new ReportColumn("Supplier", "SupplierName", 180), new ReportColumn("Grand Total", "GrandTotal", 110, true, "N2"),
            new ReportColumn("Paid Amount", "PaidAmount", 110, true, "N2"), new ReportColumn("Status", "StatusText", 80),
        ], rows);
    }

    private void SupplierPayments()
    {
        if (SelectedRegister is not { } r) return;
        var rows = Store.SupplierPayments.Where(p => p.Mode == "Cash" && p.CashRegister == r.Name).OrderByDescending(p => p.Date).ToList();
        ShowList("Cash Register Payment To Supplier", $"Supplier payments made from {r.Name} ({r.LocationName})",
        [
            new ReportColumn("Payment Number", "Number", 130), new ReportColumn("Date", "Date", 100, Format: "dd/MM/yyyy"),
            new ReportColumn("Supplier", "SupplierName", 180), new ReportColumn("Paid Amount", "MoneyPaid", 110, true, "N2"),
            new ReportColumn("Note", "Note", 240),
        ], rows);
    }
}

/// <summary>
/// The Manage Cash Register picker (GRN Pay In Cash, 08/0066; GRN manager) and its Set-Up window form. Keeps the
/// constructor and SelectedRegister of the old XAML window, so its callers did not change.
/// </summary>
public sealed class CashRegisterManagerWindow : ManagerHostWindow
{
    private readonly CashRegisterManagerView _view;

    public CashRegisterManagerWindow(StoreData store, bool isPicker, CashRegisterInfo? current = null)
        : this(new CashRegisterManagerView(store, isPicker, current), isPicker) { }

    private CashRegisterManagerWindow(CashRegisterManagerView view, bool isPicker)
        : base(view, "Manage Cash Register", isPicker ? 887 : 1000, isPicker ? 497 : 560, isPicker) => _view = view;

    public CashRegisterInfo? SelectedRegister => _view.SelectedRegister;
}
