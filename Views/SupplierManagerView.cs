using System.Windows;
using System.Windows.Controls;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>One line of the supplier ledger.</summary>
public sealed record SupplierLedgerRow(DateTime Date, string Particulars, decimal Purchase, decimal Paid, decimal Balance);

/// <summary>
/// Suppliers (12_Suppliers_Payments/0087, also 08_GRN_Purchase/0064 as the GRN's supplier picker). Tile groups as in
/// 0087: Add / Edit / View / Delete | Supplier Ledger, Upload Suppliers, Export to Excel | the two mail tiles | GRN
/// History, Purchase Order History, Supplier Payment History, and Merge Suppliers alone on the second row. The
/// reference shows no tooltips here, so the names after Delete are guesses (reports/suppliers-payments-gap-list.md).
/// Filters: Show Images, Show Supplier have Pending Payment within [n] Days, Show Active / Show Inactive / Show All.
/// The list is sorted on Is Preferred Supplier (the arrow in 0087), then by code. Add / Edit / View open Supplier
/// Information (0088).
/// </summary>
public sealed class SupplierManagerView : RecordManagerView
{
    private readonly CheckBox _pending;
    private readonly TextBox _days;
    private readonly RadioButton _active, _inactive, _all;
    private readonly DataGridColumn _imageColumn = null!;

    public SupplierManagerView(StoreData store, bool isPicker = false, string? current = null) : base(store, isPicker, lines: 3)
    {
        Grid.RowHeight = 100;
        AddTile("im_add", "Add Supplier (Insert)", (_, _) => Add());
        AddTile("sim_edit", "Edit Supplier", (_, _) => { if (SelectedSupplier is { } s) ShowForm(s, readOnly: false); }, needsRow: true);
        AddTile("sim_view", "View Supplier (Enter)", (_, _) => { if (Selected is { } r) Open(r); }, needsRow: true);
        AddTile("sim_delete", "Delete Supplier (Delete)", (_, _) => { if (Selected is { } r) Delete(r); }, needsRow: true);
        AddGap();
        AddTile("pk_doc", "Supplier Ledger", (_, _) => Ledger(), needsRow: true);
        // The picker of the GRN (08_GRN_Purchase/0064) has no Upload tile; the Set-Up page (0087) has.
        if (!isPicker) AddTile("im_upload", "Upload Suppliers", null);
        AddTile("pk_export", "Export to Excel", (_, _) => Export());
        AddGap();
        AddTile("pk_ledger", "Send Email To Selected Supplier", null);
        AddTile("pk_mail", "Send Email To All Suppliers", null);
        AddGap();
        AddTile("pk_supplier_grn", "GRN History", (_, _) => GrnHistory(), needsRow: true);
        AddTile("pk_supplier_po", "Purchase Order History", null);
        AddTile("pk_supplier_pay", "Supplier Payment History", (_, _) => PaymentHistory(), needsRow: true);
        AddTile("pk_supplier_merge", "Merge Suppliers", (_, _) => Merge(), needsRow: true, strip: 2);

        var row1 = AddFilterRow();
        var images = AddCheck(row1, "Show Images", isChecked: true, left: 4);
        images.Click += (_, _) =>
        {
            var show = images.IsChecked == true;
            _imageColumn.Visibility = show ? Visibility.Visible : Visibility.Collapsed;
            Grid.RowHeight = show ? 100 : Lines * 29 + 3;
        };
        _pending = AddCheck(row1, "Show Supplier have Pending Payment within", left: 16);
        _days = AddNumberBox(row1, "0", 66, "Days");
        var row2 = AddFilterRow();
        _active = AddRadio(row2, "show", "Show Active", isChecked: true, left: 4);
        _inactive = AddRadio(row2, "show", "Show Inactive");
        _all = AddRadio(row2, "show", "Show All");

        // 0087 widths; the columns after Address 1 are past the right edge of the screenshot (guesses).
        _imageColumn = AddImageColumn("PicturePath", 100);
        AddColumn("Supplier Code", "Code", 141);
        AddColumn("Name", "Name", 121);
        AddColumn("Search Code", "SearchCode", 132);
        AddColumn("VATNo", "VatNo", 92);
        AddColumn("CSTNo", "CstNo", 92);
        AddColumn("GSTNumber", "GstNo", 138);
        AddColumn("TINNo", "TinNo", 221);
        AddColumn("PANNo", "PanNo", 94);
        AddColumn("Is Preferred Supplier", "IsPreferredText", 198, sortAscending: true);
        AddColumn("Payment Terms", "PaymentTermsDays", 157);
        AddColumn("Address 1", "Address1", 192);
        AddColumn("Address 2", "Address2", 192);
        AddColumn("City", "City", 150);
        AddColumn("Mobile Number", "Mobile", 170);
        AddColumn("E Mail", "Email", 260);
        Reload();
        if (current is not null && Store.Suppliers.FirstOrDefault(s => s.Name.Equals(current.Trim(), StringComparison.OrdinalIgnoreCase)) is { } pick)
            SelectWhere(r => r == pick);
    }

    protected override string Title => "Suppliers";
    public Supplier? SelectedSupplier => Selected as Supplier;

    protected override IEnumerable<object> LoadRows()
    {
        IEnumerable<Supplier> rows = Store.Suppliers;
        if (_active.IsChecked == true) rows = rows.Where(s => s.IsActive);
        else if (_inactive.IsChecked == true) rows = rows.Where(s => !s.IsActive);
        if (_pending.IsChecked == true)
        {
            var days = int.TryParse(_days.Text, out var d) && d > 0 ? d : 0;
            rows = rows.Where(s => Store.Grns.Any(g => g.Supplier == s && g.PendingAmount > 0 && g.DueDate is { } due && due <= DateTime.Today.AddDays(days)));
        }
        return rows.OrderBy(s => s.IsPreferred).ThenBy(s => s.Code);
    }

    protected override string SearchTextOf(object row)
    {
        var s = (Supplier)row;
        return $"{s.Code} {s.Name} {s.SearchCode} {s.Mobile} {s.City} {s.TinNo} {s.VatNo}";
    }

    protected override void ResetFilters()
    {
        _active.IsChecked = true;
        _pending.IsChecked = false;
        _days.Text = "0";
    }

    protected override string? CannotPick(object row) =>
        ((Supplier)row).IsActive ? null : $"{((Supplier)row).Name} is inactive, so it cannot be picked.";

    // ================= Supplier Information (0088) =================

    protected override void Add() => ShowForm(null, readOnly: false);
    protected override void Open(object row) => ShowForm((Supplier)row, readOnly: true);

    /// <summary>
    /// Supplier Information (0088): code, name and search code over General (VAT / CST / TIN / PAN / GST), Address and
    /// Financial Account in the first column; Preferred Supplier, Is Active, Payment Terms and Contact Info in the
    /// second; the picture in the third; Supplier Display Name under them.
    /// </summary>
    private void ShowForm(Supplier? supplier, bool readOnly)
    {
        var s = supplier;
        var title = s is null ? "Add New Supplier" : readOnly ? "Supplier Information" : "Edit Supplier";
        var code = s?.Code ?? Store.NextSupplierCode();
        void NotBuilt(Window owner, string what) => MessageWindow.ShowInfo(owner, what, $"{what} is not built yet.");
        var sections = new List<DetailSection>
        {
            new(null, 0,
                new DetailField("code", "Supplier Code", code) { ReadOnly = true, BoxWidth = 120 },
                new DetailField("name", "Supplier Name", s?.Name ?? "") { Required = true, BoxWidth = 160 },
                new DetailField("search", "Search Code", s?.SearchCode ?? "") { BoxWidth = 160 }),
            new("General", 0,
                new DetailField("vat", "VAT No", s?.VatNo ?? "") { BoxWidth = 72 },
                new DetailField("cst", "CST No", s?.CstNo ?? "") { BoxWidth = 72 },
                new DetailField("tin", "TIN No", s?.TinNo ?? "") { BoxWidth = 100 },
                new DetailField("pan", "PAN No", s?.PanNo ?? "") { BoxWidth = 72 },
                new DetailField("gst", "GST No", s?.GstNo ?? "") { BoxWidth = 100 }),
            new("Address", 0,
                new DetailField("addr1", "Address Line 1", s?.Address1 ?? "") { BoxWidth = 160 },
                new DetailField("addr2", "Address Line 2", s?.Address2 ?? "") { BoxWidth = 160 },
                new DetailField("city", "City", s?.City ?? "") { BoxWidth = 120 },
                new DetailField("state", "State", s?.State ?? "") { BoxWidth = 120 },
                new DetailField("country", "Country", s?.Country ?? "Sri Lanka") { BoxWidth = 120 },
                new DetailField("zip", "Zip Code", s?.Zip ?? "") { BoxWidth = 80 }),
            new("Financial Account", 0,
                new DetailField("opening", "Opening Balance", (s?.OpeningBalance ?? 0).ToString("N2"), DetailKind.Number)
                {
                    BoxWidth = 60, ReadOnly = true, Suffix = "Db", ButtonText = "Change",
                    ButtonAction = f =>
                    {
                        var prompt = new TextPromptWindow("Opening Balance", "Opening balance owed to the supplier (Db):", f.Current("opening"), numeric: true) { Owner = f };
                        if (prompt.ShowDialog() == true && decimal.TryParse(prompt.Value, out var amount)) f.SetValue("opening", amount.ToString("N2"));
                    },
                }),
            new(null, 1,
                new DetailField("preferred", "Preferred Supplier", (s?.IsPreferred ?? false).ToString(), DetailKind.Check),
                new DetailField("active", "Is Active", (s?.IsActive ?? true).ToString(), DetailKind.Check)),
            new("Payment Terms", 1,
                new DetailField("terms", "Payment needs to be settled within", (s?.PaymentTermsDays ?? 0).ToString(), DetailKind.Number)
                    { BoxWidth = 36, Suffix = "number of days" }),
            new("Contact Info", 1,
                new DetailField("first", "First Name", s?.FirstName ?? "") { BoxWidth = 120 },
                new DetailField("last", "Last Name", s?.LastName ?? "") { BoxWidth = 120 },
                new DetailField("phone", "Telephone Number", s?.Telephone ?? "") { BoxWidth = 120 },
                new DetailField("fax", "Fax Number", s?.Fax ?? "") { BoxWidth = 120 },
                new DetailField("mobile", "Mobile Number", s?.Mobile ?? "") { BoxWidth = 120, ButtonText = "Send SMS", ButtonAction = f => NotBuilt(f, "Send SMS") },
                new DetailField("website", "Website", s?.Website ?? "") { BoxWidth = 180 },
                new DetailField("email", "E Mail", s?.Email ?? "") { BoxWidth = 180, ButtonText = "Send Email", ButtonAction = f => NotBuilt(f, "Send Email") }),
            new(null, 2,
                new DetailField("picture", "", s?.PicturePath ?? "/Assets/Customers/person.png", DetailKind.Picture)),
            new("Supplier Display Name", 2,
                new DetailField("display", "Supplier Name For Display", s?.DisplayName ?? "")
                {
                    BoxWidth = 160, ButtonText = "Name by Template",
                    ButtonAction = f => f.SetValue("display", f.Current("name")),
                }),
        };
        var form = new DetailFormWindow(title, sections, readOnly, validate: f =>
        {
            if (f.Text("name").Length == 0) return "Supplier Name cannot be empty.";
            if (Store.Suppliers.Any(x => x != s && x.Name.Equals(f.Text("name"), StringComparison.OrdinalIgnoreCase)))
                return $"A supplier named {f.Text("name")} already exists.";
            var terms = f["terms"].Number;
            if (terms < 0 || terms != Math.Floor(terms)) return "Payment Terms must be a whole number of days.";
            return null;
        }, width: 885, height: 713, extraButtons:
        [
            ("Attachments", f => NotBuilt(f, "Attachments")),
            ("Supplier Fields", f => NotBuilt(f, "Supplier Fields")),
        ]) { Owner = Owner };
        if (form.ShowDialog() != true || readOnly) return;

        var target = s ?? new Supplier { Code = code, Name = form.Text("name") };
        target.Name = form.Text("name");
        target.SearchCode = form.Text("search");
        target.VatNo = form.Text("vat");
        target.CstNo = form.Text("cst");
        target.TinNo = form.Text("tin");
        target.PanNo = form.Text("pan");
        target.GstNo = form.Text("gst");
        target.Address1 = form.Text("addr1");
        target.Address2 = form.Text("addr2");
        target.City = form.Text("city");
        target.State = form.Text("state");
        target.Country = form.Text("country");
        target.Zip = form.Text("zip");
        target.OpeningBalance = form["opening"].Number;
        target.IsPreferred = form.Checked("preferred");
        target.IsActive = form.Checked("active");
        target.PaymentTermsDays = (int)form["terms"].Number;
        target.FirstName = form.Text("first");
        target.LastName = form.Text("last");
        target.Telephone = form.Text("phone");
        target.Fax = form.Text("fax");
        target.Mobile = form.Text("mobile");
        target.Website = form.Text("website");
        target.Email = form.Text("email");
        target.DisplayName = form.Text("display");
        Store.SaveSupplier(target);
        if (!LoadRows().Contains(target)) { _pending.IsChecked = false; _all.IsChecked = true; }
        Reload(target);
    }

    protected override void Delete(object row)
    {
        var s = (Supplier)row;
        if (Store.Grns.Any(g => g.Supplier == s) || Store.SupplierPayments.Any(p => p.Supplier == s) || Store.PurchaseReturns.Any(r => r.Supplier == s))
        {
            MessageWindow.ShowWarning(Owner, "Delete Supplier", $"{s.Name} is used on GRNs, payments or purchase returns, so it cannot be deleted. Mark it inactive instead.");
            return;
        }
        if (!MessageWindow.Confirm(Owner, "Delete Supplier", $"Delete supplier {s.Name}?")) return;
        try { Store.DeleteSupplier(s); }
        catch (InvalidOperationException ex)
        {
            MessageWindow.ShowWarning(Owner, "Delete Supplier", ex.Message);
            return;
        }
        Reload();
    }

    // ================= Other tiles =================

    /// <summary>Supplier Ledger: GRNs owed, payments made and goods returned, oldest first, with a running balance.</summary>
    private void Ledger()
    {
        if (SelectedSupplier is not { } supplier) return;
        var lines = Store.Grns.Where(g => g.Supplier == supplier && g.Status == GrnStatus.Saved)
            .Select(g => (g.Date, Text: $"GRN {g.Number}", Owed: g.GrandTotal, Paid: 0m))
            .Concat(Store.SupplierPayments.Where(p => p.Supplier == supplier)
                .Select(p => (p.Date, Text: $"Payment {p.Number} ({p.Mode})", Owed: 0m, Paid: p.Amount)))
            .Concat(Store.PurchaseReturns.Where(r => r.Supplier == supplier && r.Status == PurchaseReturnStatus.Saved)
                .Select(r => (r.Date, Text: $"Purchase Return {r.Number}", Owed: 0m, Paid: r.TotalAmount)))
            .OrderBy(l => l.Date)
            .ToList();
        decimal balance = supplier.OpeningBalance;
        var rows = new List<SupplierLedgerRow>();
        if (balance != 0) rows.Add(new SupplierLedgerRow(lines.Count > 0 ? lines[0].Date : DateTime.Today, "Opening Balance", balance, 0, balance));
        foreach (var l in lines)
        {
            balance += l.Owed - l.Paid;
            rows.Add(new SupplierLedgerRow(l.Date, l.Text, l.Owed, l.Paid, balance));
        }
        ShowList("Supplier Ledger", $"{supplier.Name}: balance owed {balance:N2}, advance {supplier.AdvanceAmount:N2}",
        [
            new ReportColumn("Date", "Date", 110, Format: "dd/MM/yyyy"), new ReportColumn("Particulars", "Particulars", 220),
            new ReportColumn("Purchase", "Purchase", 110, true, "N2"), new ReportColumn("Paid", "Paid", 110, true, "N2"),
            new ReportColumn("Balance", "Balance", 110, true, "N2"),
        ], rows);
    }

    private void Export() =>
        CsvExport.Save(Owner, "Export Suppliers", "Suppliers.csv",
        [
            new ReportColumn("Supplier Code", "Code", 0), new ReportColumn("Name", "Name", 0), new ReportColumn("Search Code", "SearchCode", 0),
            new ReportColumn("VATNo", "VatNo", 0), new ReportColumn("CSTNo", "CstNo", 0), new ReportColumn("GSTNumber", "GstNo", 0),
            new ReportColumn("TINNo", "TinNo", 0), new ReportColumn("PANNo", "PanNo", 0), new ReportColumn("Is Preferred Supplier", "IsPreferredText", 0),
            new ReportColumn("Payment Terms", "PaymentTermsDays", 0), new ReportColumn("Address 1", "Address1", 0), new ReportColumn("City", "City", 0),
            new ReportColumn("Mobile Number", "Mobile", 0), new ReportColumn("E Mail", "Email", 0), new ReportColumn("Is Active", "IsActiveText", 0),
        ], Rows);

    private void GrnHistory()
    {
        if (SelectedSupplier is not { } supplier) return;
        ShowList("GRN History", $"GRNs from {supplier.Name}",
        [
            new ReportColumn("GRN Number", "Number", 120), new ReportColumn("Date", "Date", 110, Format: "dd/MM/yyyy"),
            new ReportColumn("Status", "StatusText", 70), new ReportColumn("Payment Status", "PaymentStatus", 110),
            new ReportColumn("Grand Total", "GrandTotal", 110, true, "N2"), new ReportColumn("Pending", "PendingAmount", 110, true, "N2"),
        ], Store.Grns.Where(g => g.Supplier == supplier).OrderByDescending(g => g.Date).ToList());
    }

    private void PaymentHistory()
    {
        if (SelectedSupplier is not { } supplier) return;
        ShowList("Supplier Payment History", $"Payments to {supplier.Name}",
        [
            new ReportColumn("Supplier Payment Number", "Number", 140), new ReportColumn("Date", "Date", 110, Format: "dd/MM/yyyy"),
            new ReportColumn("Paid Amount", "Amount", 110, true, "N2"), new ReportColumn("Payment Mode", "Mode", 90),
            new ReportColumn("Cash Register", "CashRegister", 150), new ReportColumn("Note", "Narration", 260),
        ], Store.SupplierPayments.Where(p => p.Supplier == supplier).OrderByDescending(p => p.Date).ToList());
    }

    /// <summary>Merge Suppliers: the selected supplier's GRNs, payments, advance and other pending move to the supplier picked; the selected one is deleted.</summary>
    private void Merge()
    {
        if (SelectedSupplier is not { } from) return;
        var others = Store.Suppliers.Where(s => s != from).ToList();
        if (others.Count == 0) { MessageWindow.ShowInfo(Owner, "Merge Suppliers", "There is no other supplier to merge into."); return; }
        var picker = new PickerWindow($"Merge {from.Name} into", [new ReportColumn("Supplier Code", "Code", 100), new ReportColumn("Name", "Name", 220)],
            others, o => ((Supplier)o).Name, null) { Owner = Owner };
        if (picker.ShowDialog() != true || others.FirstOrDefault(s => s.Name == picker.SelectedName) is not { } into) return;
        if (!MessageWindow.Confirm(Owner, "Merge Suppliers",
                $"Move every GRN and payment of {from.Name} to {into.Name} and delete {from.Name}? This cannot be undone.")) return;
        foreach (var grn in Store.Grns.Where(g => g.Supplier == from)) grn.Supplier = into;
        foreach (var entry in Store.PurchaseReturns.Where(r => r.Supplier == from)) entry.Supplier = into;
        for (var i = 0; i < Store.SupplierPayments.Count; i++)
            if (Store.SupplierPayments[i].Supplier == from) Store.SupplierPayments[i] = Store.SupplierPayments[i] with { Supplier = into };
        into.AdvanceAmount += from.AdvanceAmount;
        into.OtherPendingAmount += from.OtherPendingAmount;
        into.OpeningBalance += from.OpeningBalance;
        Store.Suppliers.Remove(from);
        Reload(into);
    }
}

/// <summary>
/// The supplier picker of the GRN, the item form and Bulk Edit (08_GRN_Purchase/0064): the Suppliers page with OK /
/// Cancel, or Close when not a picker. Keeps the old window's constructor and SelectedSupplier.
/// </summary>
public sealed class SupplierManagerWindow : ManagerHostWindow
{
    private readonly SupplierManagerView _view;

    public SupplierManagerWindow(StoreData store, bool isPicker, string? current = null)
        : this(new SupplierManagerView(store, isPicker, current), isPicker) { }

    private SupplierManagerWindow(SupplierManagerView view, bool isPicker) : base(view, "Supplier Management", isPicker ? 712 : 1000, isPicker ? 499 : 560, isPicker) => _view = view;

    public Supplier? SelectedSupplier => _view.SelectedSupplier;
}
