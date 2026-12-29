using System.Windows;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>
/// Business Locations (13_Business_Location_Employees/0091): Add / Edit / View / Delete and no filters, only the
/// search box. The list is sorted on Shop Name (the arrow in 0091). The same page is the business location picker of
/// Change Business Location, Add New Cash Register, the customer form, Loyalty Transaction Details and Make Payment.
/// Add / Edit / View open View Business Location (0092, 0093).
/// </summary>
public sealed class BusinessLocationManagerView : RecordManagerView
{
    public BusinessLocationManagerView(StoreData store, bool isPicker = false, string? current = null) : base(store, isPicker)
    {
        UseRights(add: "Business Location - Add", delete: "Business Location - Delete");
        AddTile("im_add", "Add Business Location (Insert)", (_, _) => Add(), right: "Business Location - Add");
        AddTile("sim_edit", "Edit Business Location", (_, _) => { if (SelectedLocation is { } l) ShowForm(l, readOnly: false); }, needsRow: true, right: "Business Location - Edit");
        AddTile("sim_view", "View Business Location (Enter)", (_, _) => { if (Selected is { } r) Open(r); }, needsRow: true);
        AddTile("sim_delete", "Delete Business Location (Delete)", (_, _) => { if (Selected is { } r) Delete(r); }, needsRow: true, right: "Business Location - Delete");

        // 0091 widths; City is past the right edge of the screenshot (a guess).
        AddColumn("Shop Name", "ShopName", sorted: System.ComponentModel.ListSortDirection.Ascending);
        AddColumn("Document Prefix", "DocumentPrefix");
        AddColumn("Document Start Number", "DocumentStartNumber", format: "00000");
        AddColumn("TINNo", "TinNo");
        AddColumn("Company Name", "CompanyName");
        AddColumn("Address 1", "Address1");
        AddColumn("Address 2", "Address2");
        AddColumn("Phone Number", "Phone");
        AddColumn("Mobile Number", "Mobile");
        AddColumn("State", "State");
        AddColumn("City", "City");
        Reload();
        if (current is not null && Store.Locations.FirstOrDefault(l => l.ShopName.Equals(current.Trim(), StringComparison.OrdinalIgnoreCase)) is { } pick)
            SelectWhere(r => r == pick);
    }

    protected override string Title => "Business Locations";
    public BusinessLocation? SelectedLocation => Selected as BusinessLocation;

    protected override IEnumerable<object> LoadRows() => Store.Locations.OrderBy(l => l.ShopName);

    protected override string SearchTextOf(object row)
    {
        var l = (BusinessLocation)row;
        return $"{l.ShopName} {l.DocumentPrefix} {l.CompanyName} {l.Address1} {l.Address2} {l.City} {l.Phone} {l.Mobile} {l.TinNo}";
    }

    // ================= View Business Location (0092, 0093) =================

    protected override void Add() => ShowForm(null, readOnly: false);
    protected override void Open(object row) => ShowForm((BusinessLocation)row, readOnly: true);

    /// <summary>The window in front (the open location form), so a picker opened from a "..." button sits on top of it.</summary>
    private Window Front => Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive) ?? Owner;

    private string? PickWarehouse(BusinessLocation? location, string current, string title)
    {
        if (location is null)
        {
            MessageWindow.ShowInfo(Front, title, "The location's warehouses are made when the location is created. Pick one after saving it.");
            return null;
        }
        var warehouses = Store.Warehouses.Where(w => w.Location == location && w.IsActive).ToList();
        var picker = new PickerWindow(title, [new ReportColumn("Warehouse", "Name", 260)], warehouses, o => ((Warehouse)o).Name, current) { Owner = Front };
        return picker.ShowDialog() == true ? picker.SelectedName : null;
    }

    private string? PickInvoiceFormat(string current)
    {
        var formats = Store.Reports.Reports.Where(r => r is { IsActive: true, HasLayout: true, Source: "invoice", IsText: false })
            .OrderBy(r => r.Name).ToList();
        var picker = new PickerWindow("Select Format", [new ReportColumn("Name", "Name", 330)], formats,
            o => ((ReportDefinition)o).Name, current) { Owner = Front };
        return picker.ShowDialog() == true ? picker.SelectedName : null;
    }

    private string? PickPrinterSetting(BusinessLocation? location, string current)
    {
        var before = location?.PrinterSettingId;
        var picker = new PrinterSettingWindow(Store, location, current) { Owner = Front };
        if (picker.ShowDialog() == true) return picker.SelectedName;
        // "Yes, create a new setting" has already given the location that setting, so the form must show it even after
        // Cancel; otherwise Update would put the old one back.
        return location is not null && location.PrinterSettingId != before ? Store.PrinterSettingOf(location)?.Name : null;
    }

    /// <summary>"Invoice Printer Settings" (D603): Edit Report Format of the Sales Invoice in the location's Printer Setting.</summary>
    private void InvoicePrinterSettings(DetailFormWindow form, BusinessLocation? location)
    {
        var setting = Store.PrinterSettings.FirstOrDefault(s => s.Name == form.Text("printer"))
            ?? (location is null ? null : Store.PrinterSettingOf(location)) ?? Store.PrinterSettings.First(s => s.Name == PrinterSetting.DefaultLaser);
        if (PrinterSettingActions.EditFormat(form, Store, setting, PrinterSetting.SalesInvoice, location) is { } now) form.SetValue("printer", now.Name);
    }

    private string? NotBuiltPick(string what)
    {
        MessageWindow.ShowInfo(Front, what, $"{what} is not built yet.");
        return null;
    }

    /// <summary>
    /// View Business Location (0092) with the document settings of 0093. Left column: Business Location Details, from
    /// Company Name to Term &amp; Condition. Right column: the picture, Document Settings, Additional Receipt Settings,
    /// Move Stock Setting and File Setting. Adding a location says Create (F8), as in 0092. The shop name is the key
    /// that invoices, GRNs, registers and warehouses keep, so it can be typed only when the location is added.
    /// </summary>
    private void ShowForm(BusinessLocation? location, bool readOnly)
    {
        var l = location;
        var isNew = l is null;
        var title = isNew ? "Add Business Location" : readOnly ? "View Business Location" : "Edit Business Location";
        var shop = l?.ShopName ?? "";
        var setting = (string kind) => shop.Length == 0 ? "" : $"{shop}_{kind} Setting";
        var sections = new List<DetailSection>
        {
            new("Business Location Details", 0,
                new DetailField("company", "Company Name", l?.CompanyName ?? Store.Locations[0].CompanyName, DetailKind.Lookup)
                {
                    BoxWidth = 128,
                    Pick = current =>
                    {
                        var names = Store.Locations.Select(x => x.CompanyName).Where(n => n.Length > 0).Distinct().Select(n => new NameRow(n)).ToList();
                        var picker = new PickerWindow("Company Name", [new ReportColumn("Company Name", "Name", 260)], names, o => ((NameRow)o).Name, current) { Owner = Front };
                        return picker.ShowDialog() == true ? picker.SelectedName : null;
                    },
                },
                new DetailField("shop", "Shop Name (Business Location)", shop) { BoxWidth = 150, ReadOnly = !isNew },
                new DetailField("prefix", "Prefix for Documents", l?.DocumentPrefix ?? "") { BoxWidth = 48 },
                new DetailField("start", "Start Number for all documents", (l?.DocumentStartNumber ?? 1).ToString("00000"), DetailKind.Number) { BoxWidth = 48 },
                new DetailField("tin", "TIN Number", l?.TinNo ?? "") { BoxWidth = 108 },
                new DetailField("addr1", "Address Line 1", l?.Address1 ?? "") { BoxWidth = 150 },
                new DetailField("addr2", "Address Line 2", l?.Address2 ?? "") { BoxWidth = 150 },
                new DetailField("city", "City", l?.City ?? "") { BoxWidth = 120 },
                new DetailField("state", "State", l?.State ?? "Western") { BoxWidth = 120 },
                new DetailField("country", "Country", l?.Country ?? "Sri Lanka") { BoxWidth = 70 },
                new DetailField("pin", "Pin", l?.Pin ?? "") { BoxWidth = 54 },
                new DetailField("phone", "Phone No", l?.Phone ?? "") { BoxWidth = 150 },
                new DetailField("mobile", "Mobile No", l?.Mobile ?? "") { BoxWidth = 150 },
                new DetailField("email", "E Mail", l?.Email ?? "") { BoxWidth = 150 },
                new DetailField("website", "Website", l?.Website ?? "") { BoxWidth = 150 },
                new DetailField("loctin", "Business Location TIN No", l?.LocationTinNo ?? "") { BoxWidth = 120 },
                new DetailField("esic", "ESIC No", l?.EsicNo ?? "") { BoxWidth = 120 },
                new DetailField("lbt", "LBT No", l?.LbtNo ?? "") { BoxWidth = 120 },
                new DetailField("cst", "CST No", l?.CstNo ?? "") { BoxWidth = 120 },
                new DetailField("pt", "PT Registration No", l?.PtRegistrationNo ?? "") { BoxWidth = 120 },
                new DetailField("fax", "Fax No", l?.Fax ?? "") { BoxWidth = 120 },
                new DetailField("stax", "Service Tax No", l?.ServiceTaxNo ?? "") { BoxWidth = 120 },
                new DetailField("gst", "GST No", l?.GstNo ?? "") { BoxWidth = 120 },
                new DetailField("udyam", "Udyam Reg No", l?.UdyamRegNo ?? "") { BoxWidth = 120 },
                new DetailField("fssai", "FSSAI No", l?.FssaiNo ?? "") { BoxWidth = 120 },
                new DetailField("warehouse", "Select Default Warehouse", l?.DefaultWarehouse ?? "", DetailKind.Lookup)
                    { BoxWidth = 128, ReadOnly = isNew, ToolTip = isNew ? "The location's own warehouse is its default until it is changed." : "", Pick = c => PickWarehouse(l, c, "Select Default Warehouse") },
                new DetailField("terms", "Term & Condition", l?.TermsAndConditions ?? "", DetailKind.Multiline) { BoxWidth = 150 }),
            new(null, 1,
                new DetailField("picture", "", "/Assets/logo.png", DetailKind.Picture)),
            new("Document Settings", 1,
                new DetailField("printer", "Printer Setting", l is null ? "" : Store.PrinterSettingOf(l)?.Name ?? "", DetailKind.Lookup)
                {
                    BoxWidth = 104, ButtonText = "Invoice Printer Settings",
                    ButtonAction = f => InvoicePrinterSettings(f, l),
                    Pick = current => PickPrinterSetting(l, current),
                },
                new DetailField("sms", "SMS Setting", setting("SMS"), DetailKind.Lookup) { BoxWidth = 104, Pick = _ => NotBuiltPick("SMS Setting") },
                new DetailField("enableEmail", "Enable Email", (l?.EnableEmail ?? false).ToString(), DetailKind.Check),
                new DetailField("emailSetting", "Email Setting", setting("Email"), DetailKind.Lookup) { BoxWidth = 104, Pick = _ => NotBuiltPick("Email Setting") },
                new DetailField("emailTemplate", "Email Template Setting", setting("Email Template"), DetailKind.Lookup)
                    { BoxWidth = 104, Pick = _ => NotBuiltPick("Email Template Setting") }),
            new("Additional Receipt Settings", 1,
                new DetailField("second", "Print second receipt on different printer", (l?.PrintSecondReceipt ?? false).ToString(), DetailKind.Check),
                new DetailField("askSecond", "Ask to print every time", (l?.AskToPrintSecondReceipt ?? false).ToString(), DetailKind.Check) { EnabledBy = "second" },
                new DetailField("secondPrinter", "Second Receipt Printer", l?.SecondReceiptPrinter ?? "", DetailKind.Combo)
                    { BoxWidth = 140, Options = [BusinessLocation.DefaultPrinterChoice, .. ReportPrinting.Printers()], EnabledBy = "second" },
                new DetailField("secondFormat", "Second Receipt Print Format", l?.SecondReceiptFormat ?? "", DetailKind.Lookup)
                    { BoxWidth = 116, EnabledBy = "second", Pick = current => PickInvoiceFormat(current) },
                new DetailField("secondCount", "Number of second receipts to print", (l?.SecondReceiptCount ?? 1).ToString(), DetailKind.Number)
                {
                    BoxWidth = 36, EnabledBy = "second", ButtonText = "Additional Receipt Printers", ButtonAlwaysOn = true,
                    ButtonAction = f => new AdditionalReceiptManagerWindow(Store) { Owner = f }.ShowDialog(),
                }),
            new("Move Stock Setting", 1,
                new DetailField("moveStock", "Move stock of deleted invoices to a specified warehouse.", (l?.MoveStockOfDeletedInvoices ?? false).ToString(), DetailKind.Check),
                new DetailField("deletedWarehouse", "Warehouse to keep stock of deleted invoices", l?.DeletedInvoiceWarehouse ?? "", DetailKind.Lookup)
                    { BoxWidth = 90, EnabledBy = "moveStock", Pick = c => PickWarehouse(l, c, "Warehouse to keep stock of deleted invoices") }),
            new("File Setting", 1,
                new DetailField("saveInvoice", "Save Invoice as File", (l?.SaveInvoiceAsFile ?? false).ToString(), DetailKind.Check),
                new DetailField("invoiceFormat", "Invoice Report Format", l?.InvoiceReportFormat ?? "", DetailKind.Lookup)
                    { BoxWidth = 140, EnabledBy = "saveInvoice", Pick = current => PickInvoiceFormat(current) },
                new DetailField("invoicePath", "File Path Template", l?.InvoiceFilePathTemplate ?? "") { BoxWidth = 166, EnabledBy = "saveInvoice" },
                new DetailField("saveReturn", "Save Sales Return as File", (l?.SaveSalesReturnAsFile ?? false).ToString(), DetailKind.Check),
                new DetailField("returnFormat", "Invoice Report Format", l?.SalesReturnReportFormat ?? "", DetailKind.Lookup)
                    { BoxWidth = 140, EnabledBy = "saveReturn", Pick = _ => "Sales Return Slip" }, // the only layout a return has
                new DetailField("returnPath", "File Path Template", l?.SalesReturnFilePathTemplate ?? "") { BoxWidth = 166, EnabledBy = "saveReturn" }),
        };

        var form = new DetailFormWindow(title, sections, readOnly, validate: f =>
        {
            var startText = f.Text("start");
            if (!int.TryParse(startText, out var start)) return "Start Number for all documents must be a whole number.";
            if (Store.LocationProblem(l, isNew ? f.Text("shop") : shop, f.Text("prefix"), start) is { } why) return why;
            if (f.Text("company").Length == 0) return "Company Name cannot be empty.";
            if (f.Checked("moveStock") && f.Text("deletedWarehouse").Length == 0)
                return "Pick the warehouse to keep stock of deleted invoices, or untick Move stock of deleted invoices.";
            foreach (var (tick, path) in new[] { ("saveInvoice", "invoicePath"), ("saveReturn", "returnPath") })
                if (f.Checked(tick) && !DocumentFiles.NumberTokens.Any(t => f.Text(path).Contains(t, StringComparison.OrdinalIgnoreCase)))
                    return "File Path Template must contain [InvNumber], for example C:\\Invoices\\Invoice[InvNumber].";
            var count = f["secondCount"].Number;
            if (count < 1 || count != Math.Floor(count)) return "Number of second receipts to print must be a whole number, 1 or more.";
            return null;
        }, acceptText: isNew ? "Create (F8)" : "Update (F8)", width: 839, height: 794, extraButtons:
        [
            ("Attachments", f => MessageWindow.ShowInfo(f, "Attachments", "Attachments is not built yet.")),
        ]) { Owner = Owner };
        if (form.ShowDialog() != true || readOnly) return;

        var target = l ?? new BusinessLocation
        {
            ShopName = form.Text("shop"), DocumentPrefix = form.Text("prefix"), CompanyName = "", Address1 = "", City = "", Phone = "",
        };
        target.DocumentPrefix = form.Text("prefix");
        target.PrinterSettingId = Store.PrinterSettings.FirstOrDefault(s => s.Name == form.Text("printer"))?.Id ?? target.PrinterSettingId;
        target.DocumentStartNumber = int.Parse(form.Text("start"));
        target.CompanyName = form.Text("company");
        target.TinNo = form.Text("tin");
        target.Address1 = form.Text("addr1");
        target.Address2 = form.Text("addr2");
        target.City = form.Text("city");
        target.State = form.Text("state");
        target.Country = form.Text("country");
        target.Pin = form.Text("pin");
        target.Phone = form.Text("phone");
        target.Mobile = form.Text("mobile");
        target.Email = form.Text("email");
        target.Website = form.Text("website");
        target.LocationTinNo = form.Text("loctin");
        target.EsicNo = form.Text("esic");
        target.LbtNo = form.Text("lbt");
        target.CstNo = form.Text("cst");
        target.PtRegistrationNo = form.Text("pt");
        target.Fax = form.Text("fax");
        target.ServiceTaxNo = form.Text("stax");
        target.GstNo = form.Text("gst");
        target.UdyamRegNo = form.Text("udyam");
        target.FssaiNo = form.Text("fssai");
        if (!isNew) target.DefaultWarehouse = form.Text("warehouse");
        target.TermsAndConditions = form.Text("terms");
        target.EnableEmail = form.Checked("enableEmail");
        target.PrintSecondReceipt = form.Checked("second");
        target.AskToPrintSecondReceipt = form.Checked("askSecond");
        target.SecondReceiptPrinter = form.Text("secondPrinter");
        target.SecondReceiptFormat = form.Text("secondFormat");
        target.SecondReceiptCount = (int)form["secondCount"].Number;
        target.MoveStockOfDeletedInvoices = form.Checked("moveStock");
        target.DeletedInvoiceWarehouse = form.Text("deletedWarehouse");
        target.SaveInvoiceAsFile = form.Checked("saveInvoice");
        target.InvoiceReportFormat = form.Text("invoiceFormat");
        target.InvoiceFilePathTemplate = form.Text("invoicePath");
        target.SaveSalesReturnAsFile = form.Checked("saveReturn");
        target.SalesReturnReportFormat = form.Text("returnFormat");
        target.SalesReturnFilePathTemplate = form.Text("returnPath");
        if (isNew)
        {
            try
            {
                Store.AddBusinessLocation(target);
            }
            catch (InvalidOperationException ex)
            {
                MessageWindow.ShowWarning(Owner, title, ex.Message);
                return;
            }
            MessageWindow.ShowInfo(Owner, title,
                $"{target.ShopName} is created with its warehouse {target.DefaultWarehouse} and its cash register {target.Registers[0].Name}.");
        }
        else
        {
            try { Store.PersistLocations(); }
            catch (InvalidOperationException ex) { MessageWindow.ShowWarning(Owner, title, ex.Message); }
        }
        Reload(target);
    }

    protected override void Delete(object row)
    {
        var location = (BusinessLocation)row;
        if (!MessageWindow.Confirm(Owner, "Delete Business Location", $"Delete business location {location.ShopName} with its warehouses and cash registers?")) return;
        try
        {
            Store.DeleteBusinessLocation(location, Register);
        }
        catch (InvalidOperationException ex)
        {
            MessageWindow.ShowWarning(Owner, "Delete Business Location", ex.Message);
            return;
        }
        Reload();
    }
}

/// <summary>
/// The business location picker (Change Business Location, Add New Cash Register, the customer form, Loyalty
/// Transaction Details, Make Payment): the Business Locations page with OK / Cancel. Keeps the old window's
/// constructor and SelectedLocation.
/// </summary>
public sealed class BusinessLocationManagerWindow : ManagerHostWindow
{
    private readonly BusinessLocationManagerView _view;

    public BusinessLocationManagerWindow(StoreData store, bool isPicker, string? current = null)
        : this(new BusinessLocationManagerView(store, isPicker, current), isPicker) { }

    private BusinessLocationManagerWindow(BusinessLocationManagerView view, bool isPicker) : base(view, "Business Locations", 1000, 480, isPicker) => _view = view;

    public BusinessLocation? SelectedLocation => _view.SelectedLocation;
}
