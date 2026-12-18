using System.Globalization;
using System.IO;
using System.Xml.Linq;
using SmartPOSv1.Models;

namespace SmartPOSv1.Services;

/// <summary>
/// The reports and report groups of the Report Manager (14_Reports/0097 to 0100) and the barcode sticker designs of
/// the Stickers group (16_Barcode_Printing/0137). Reports and groups added, cloned, changed or deleted in this session
/// stay here; Reload System Reports puts back the shipped ones.
/// </summary>
public sealed class ReportCatalog
{
    /// <summary>The report the billing screen prints a saved bill with, and that the invoice screens' Print tiles use.</summary>
    public const string DefaultInvoiceReport = "Sales Invoice_Grocery";

    /// <summary>The 27 folders of the Report Def Groups tree, in the tree's order (0097).</summary>
    public static readonly IReadOnlyList<string> SystemGroups =
    [
        "Analytical", "Appointment", "Batch", "Category", "Coupon", "Drill Down", "FinancialTransaction", "Graph", "GST",
        "ItemUserField", "KOT", "LoadingDocument", "Make And Break", "Package", "Purchase", "Sales", "SalesInvoice",
        "SalesReturn", "Scheduler", "SMS", "Stickers", "Stock", "SupplierCheque", "Tax", "Text", "TimeInTimeOut", "TimeToken",
    ];

    public ReportCatalog()
    {
        foreach (var name in SystemGroups) Groups.Add(new ReportGroup { Name = name, IsSystem = true });
        foreach (var report in SystemReports()) Reports.Add(report);
    }

    public List<ReportDefinition> Reports { get; } = [];
    public List<ReportGroup> Groups { get; } = [];

    public ReportDefinition? Find(string name) =>
        Reports.FirstOrDefault(r => string.Equals(r.Name, name, StringComparison.OrdinalIgnoreCase));

    public IReadOnlyList<ReportDefinition> StickerDesigns =>
        Reports.Where(r => r.Kind == ReportKind.Sticker && r.IsActive).OrderBy(r => r.Name, StringComparer.OrdinalIgnoreCase).ToList();

    /// <summary>Clone Report (15_XML4_Invoice_Format_Test/0115): "Copy of X", then "Copy (2) of X", "Copy (3) of X".</summary>
    public ReportDefinition Clone(ReportDefinition report)
    {
        var name = $"Copy of {report.Name}";
        for (var n = 2; Find(name) is not null; n++) name = $"Copy ({n}) of {report.Name}";
        var copy = report.Clone(name);
        copy.LastRunDate = DateTime.Now;
        Reports.Insert(Reports.IndexOf(report) + 1, copy);
        return copy;
    }

    public string? Validate(ReportDefinition report, ReportDefinition? original)
    {
        if (report.Name.Trim().Length == 0) return "Enter the Report Name.";
        if (Reports.Any(r => !ReferenceEquals(r, original) && string.Equals(r.Name, report.Name.Trim(), StringComparison.OrdinalIgnoreCase)))
            return $"A report named \"{report.Name.Trim()}\" already exists.";
        if (report.HotKey.Length > 0 && Reports.Any(r => !ReferenceEquals(r, original) && r.HotKey.Length > 0 &&
            string.Equals(r.HotKey, report.HotKey, StringComparison.OrdinalIgnoreCase)))
            return $"The hot key {report.HotKey} is already used by another report.";
        return null;
    }

    /// <summary>Reload System Reports: shipped reports that were deleted come back; nothing else changes. Returns how many.</summary>
    public int ReloadSystemReports()
    {
        var added = 0;
        foreach (var report in SystemReports().Where(r => Find(r.Name) is null))
        {
            Reports.Add(report);
            added++;
        }
        foreach (var name in SystemGroups.Where(n => !Groups.Any(g => string.Equals(g.Name, n, StringComparison.OrdinalIgnoreCase))))
            Groups.Add(new ReportGroup { Name = name, IsSystem = true });
        return added;
    }

    // ================= Export / Import =================

    /// <summary>Serialises a report to the SmartPOSReport XML used by file export and DB persistence.</summary>
    public static string ToXml(ReportDefinition r) => ToXmlElement(r).ToString(SaveOptions.DisableFormatting);

    /// <summary>Parses a SmartPOSReport XML blob (file or database). Does not rename on collision.</summary>
    public static ReportDefinition FromXml(string xml, string? fallbackName = null)
    {
        XElement doc;
        try { doc = XElement.Parse(xml); }
        catch (System.Xml.XmlException ex)
        {
            throw new LayoutException($"The report XML is not valid: {ex.Message}");
        }
        return FromXmlElement(doc, fallbackName);
    }

    public static XElement ToXmlElement(ReportDefinition r) =>
        new("SmartPOSReport",
            new XAttribute("Version", "1"),
            new XElement("Name", r.Name),
            new XElement("Description", r.Description),
            new XElement("SearchCode", r.SearchCode),
            new XElement("HotKey", r.HotKey),
            new XElement("Kind", r.Kind),
            new XElement("Source", r.Source),
            new XElement("IsActive", r.IsActive),
            new XElement("IsSystem", r.IsSystem),
            new XElement("IsText", r.IsText),
            new XElement("IsLaser", r.IsLaser),
            r.LastRunDate is { } at ? new XElement("LastRunDate", at.ToString("o", CultureInfo.InvariantCulture)) : null,
            new XElement("PrimaryObject", r.PrimaryObject),
            new XElement("SecondaryJoin", r.SecondaryJoin),
            new XElement("GroupBy", r.GroupBy),
            new XElement("Having", r.Having),
            new XElement("MultipleResultSets", r.MultipleResultSets),
            new XElement("DistinctValues", r.DistinctValues),
            new XElement("LoadInDataPages", r.LoadInDataPages),
            List("Groups", "Group", r.Groups),
            List("SecondaryObjects", "Object", r.SecondaryObjects),
            List("DynamicObjects", "Object", r.DynamicObjects),
            List("SelectColumns", "Column", r.SelectColumns),
            new XElement("Parameters", r.Parameters.Select(p => new XElement("Parameter", new XAttribute("Name", p.Name), new XAttribute("Field", p.Field)))),
            List("SearchConditions", "Condition", r.SearchConditions),
            List("SortOrder", "Column", r.SortOrder),
            new XElement("Layout", new XCData(r.LayoutXml)));

    public static ReportDefinition FromXmlElement(XElement doc, string? fallbackName = null)
    {
        if (doc.Name.LocalName != "SmartPOSReport") throw new LayoutException("The file is not a SmartPOS report file.");
        string S(string name) => (string?)doc.Element(name) ?? "";
        bool B(string name) => bool.TryParse(S(name), out var b) && b;
        var report = new ReportDefinition
        {
            Name = S("Name").Trim().Length > 0 ? S("Name").Trim() : (fallbackName ?? "Report"),
            Description = S("Description"),
            SearchCode = S("SearchCode"),
            HotKey = S("HotKey"),
            Kind = Enum.TryParse<ReportKind>(S("Kind"), out var kind) ? kind : ReportKind.Table,
            Source = S("Source"),
            IsActive = doc.Element("IsActive") is null || B("IsActive"),
            IsSystem = B("IsSystem"),
            IsText = B("IsText"),
            IsLaser = B("IsLaser"),
            PrimaryObject = S("PrimaryObject"),
            SecondaryJoin = S("SecondaryJoin"),
            GroupBy = S("GroupBy"),
            Having = S("Having"),
            MultipleResultSets = B("MultipleResultSets"),
            DistinctValues = doc.Element("DistinctValues") is null || B("DistinctValues"),
            LoadInDataPages = doc.Element("LoadInDataPages") is null || B("LoadInDataPages"),
            LayoutXml = S("Layout"),
        };
        if (DateTime.TryParse(S("LastRunDate"), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var lastRun))
            report.LastRunDate = lastRun;
        report.Groups.UnionWith(Items(doc, "Groups"));
        report.SecondaryObjects.AddRange(Items(doc, "SecondaryObjects"));
        report.DynamicObjects.AddRange(Items(doc, "DynamicObjects"));
        report.SelectColumns.AddRange(Items(doc, "SelectColumns"));
        report.SearchConditions.AddRange(Items(doc, "SearchConditions"));
        report.SortOrder.AddRange(Items(doc, "SortOrder"));
        foreach (var p in doc.Element("Parameters")?.Elements("Parameter") ?? [])
            report.Parameters.Add(new ReportParameter((string?)p.Attribute("Name") ?? "", (string?)p.Attribute("Field") ?? ""));
        return report;
    }

    /// <summary>Writes the report (query and layout) as a SmartPOS report file.</summary>
    public static void Export(ReportDefinition r, string path) => ToXmlElement(r).Save(path);

    /// <summary>Reads a report file written by <see cref="Export"/>. A name already in use gets "Copy of".</summary>
    public ReportDefinition Import(string path)
    {
        XElement doc;
        try
        {
            doc = XElement.Load(path);
        }
        catch (System.Xml.XmlException ex)
        {
            throw new LayoutException($"The file is not a report file: {ex.Message}");
        }
        var report = FromXmlElement(doc, Path.GetFileNameWithoutExtension(path));
        if (report.HasLayout) LayoutDocument.Parse(report.LayoutXml);
        report.IsSystem = false;
        var name = report.Name;
        for (var n = 1; Find(name) is not null; n++) name = n == 1 ? $"Copy of {report.Name}" : $"Copy ({n}) of {report.Name}";
        report.Name = name;
        foreach (var group in report.Groups.Where(g => !Groups.Any(x => string.Equals(x.Name, g, StringComparison.OrdinalIgnoreCase))).ToList())
            Groups.Add(new ReportGroup { Name = group });
        Reports.Add(report);
        return report;
    }

    private static XElement List(string name, string item, IEnumerable<string> values) => new(name, values.Select(v => new XElement(item, v)));

    private static IEnumerable<string> Items(XElement doc, string name) =>
        doc.Element(name)?.Elements().Select(e => e.Value) ?? [];

    // ================= Shipped reports =================

    private static readonly (decimal W, decimal H, string Name)[] StickerSizes =
    [
        (48, 24, "Sticker -  48mmX24mm"), (38.1m, 21.2m, "Sticker - 38.1mm x 21.2mm"), (38, 38, "Sticker - 38mm x 38mm"),
        (38, 25, "Sticker - 38X25mm"), (40, 30, "Sticker - 40mm x 30mm"), (50, 25, "Sticker - 50mm x 25mm"),
        (50, 38, "Sticker - 50mm x 38mm"), (63.5m, 38.1m, "Sticker - 63.5mm x 38.1mm"), (65, 30, "Sticker - 65mm x 30mm"),
        (75, 50, "Sticker - 75mm x 50mm"), (89, 36, "Sticker - 89mm x 36mm"),
    ];

    private static IEnumerable<ReportDefinition> SystemReports()
    {
        var seen = DateTime.Today.AddDays(-2).AddHours(11).AddMinutes(8);

        ReportDefinition Grid(string name, string description, string source, params string[] groups)
        {
            var r = new ReportDefinition { Name = name, Description = description, Kind = ReportKind.Table, Source = source, IsSystem = true, LastRunDate = seen };
            r.Groups.UnionWith(groups);
            return r;
        }

        ReportDefinition Invoice(string name, string description, string layout, bool laser = false, bool text = false, params string[] groups)
        {
            var r = new ReportDefinition
            {
                Name = name, Description = description, Kind = ReportKind.Layout, Source = "invoice", IsSystem = true,
                IsLaser = laser, IsText = text, LayoutXml = layout, LastRunDate = seen, PrimaryObject = "SalesInvoice",
                SecondaryJoin = "SalesInvoice.CompanyId = Company.Id",
            };
            r.SecondaryObjects.Add("Company");
            r.Parameters.Add(new ReportParameter("Sales Invoice Number", "SalesInvoice.SalesInvoiceNumber"));
            r.SearchConditions.Add("SalesInvoice.SalesInvoiceNumber = [Sales Invoice Number]");
            r.SelectColumns.AddRange(ReportQueries.InvoiceFields);
            r.Groups.Add("SalesInvoice");
            r.Groups.UnionWith(groups);
            return r;
        }

        // The All list's first page in the order of 14_Reports/0097.
        yield return Grid("Sales Stock Value", "This report gives the sales value of available stock.", "stock_value", "Analytical", "Stock");
        yield return Grid("Brand Wise Sales Report", "Sales quantity and amount of each brand.", "brand_sales", "Sales");
        yield return Grid("Date Wise Profit Analysis Report-Graph", "Item wise profit analysis in date range", "profit", "Analytical", "Graph");
        yield return Grid("Brand Wise Stock In Date Range", "Stock and stock value of each brand.", "brand_stock", "Stock");
        yield return Grid("Category Wise Stock - Graph", "Stock and stock value of each category.", "category_stock", "Stock", "Graph", "Category");
        yield return Grid("Cash Register Amount Details - Graph", "Cash, card, cheque and coupon amounts in each cash register.", "register_amounts", "Sales", "Graph");
        yield return Invoice(DefaultInvoiceReport, "3 inch sales invoice report", ReportLayouts.Grocery3Inch, groups: "Sales");
        yield return Grid("Account Wise Profit And Loss Report", "Sales, returns, cost of goods sold and gross profit.", "profit_loss", "Analytical", "FinancialTransaction");
        var sms = Invoice("Advance Booking Copy SMS_Text", "Advance booking details as an SMS text.", ReportLayouts.TextInvoice, text: true, groups: ["SMS", "Text"]);
        yield return sms;

        // The SalesInvoice group (0098 to 0100), in its alphabetical order.
        yield return Invoice("Advance Booking Laser", "Advance booking slip on A4.", ReportLayouts.A4Invoice, laser: true);
        foreach (var n in new[] { 1, 2, 6 })
        {
            var catalogue = Grid($"Catalogue With Photo {n} Per Page", $"Item catalogue, {n} item(s) on each A4 page.", "item_catalogue", "SalesInvoice");
            catalogue.IsLaser = true;
            yield return catalogue;
        }
        yield return Invoice("DeliveryChallan_Laser", "Delivery challan on A4.", ReportLayouts.A4Invoice, laser: true);
        yield return Invoice("DeliveryNote_Laser", "Delivery note on A4.", ReportLayouts.A4Invoice, laser: true);
        yield return Invoice("Estimate Slip_Laser", "Estimate slip on A4.", ReportLayouts.A4Invoice, laser: true);
        yield return Invoice("Gift Card _Laser", "Gift card sale on A4.", ReportLayouts.A4Invoice, laser: true);
        yield return Invoice("GST Tax Invoice", "Tax invoice on A4.", ReportLayouts.A4Invoice, laser: true, groups: "GST");
        yield return Invoice("GST Tax Invoice with Composite Sales return by HSN", "Tax invoice with the items returned against it.", ReportLayouts.A4Invoice, laser: true, groups: "GST");
        yield return Invoice("GST Tax Invoice With HSN Summary_A4", "Tax invoice with a summary by HSN code.", ReportLayouts.A4Invoice, laser: true, groups: "GST");
        yield return Invoice("GST Tax Invoice With Tax Summary", "Tax invoice with a summary of each tax.", ReportLayouts.A4Invoice, laser: true, groups: ["GST", "Tax"]);
        yield return Invoice("Sales Invoice With Customer Loyalty Point & MRP Discount", "3 inch sales invoice with the customer's loyalty points and the savings on MRP.", ReportLayouts.LoyaltyMrp3Inch);
        yield return Invoice("Sales Invoice With Discount (4 inch)", "4 inch sales invoice with discounts.", ReportLayouts.Grocery3Inch.Replace("PageWidth=\"306\"", "PageWidth=\"384\""));
        yield return Invoice("Sales Invoice With Discount & Customer Details (A4)", "A4 sales invoice with discounts and the customer's details.", ReportLayouts.A4Invoice, laser: true);
        yield return Invoice("Sales Invoice With Discount & Tax Details (A4)", "A4 sales invoice with discounts and tax details.", ReportLayouts.A4Invoice, laser: true, groups: "Tax");
        yield return Invoice("Sales Invoice with Item level executive (1)", "3 inch sales invoice with the sales executive of each item.", ReportLayouts.Grocery3Inch);
        yield return Invoice("Sales Invoice with Item level executive (1)(Only SQL Server)", "3 inch sales invoice with the sales executive of each item.", ReportLayouts.Grocery3Inch);
        yield return Invoice("Sales Invoice with Item level executive (2)", "3 inch sales invoice with the sales executive of each item.", ReportLayouts.Grocery3Inch);
        yield return Invoice("Sales Invoice with Item level executive (2)(Only SQL Server)", "3 inch sales invoice with the sales executive of each item.", ReportLayouts.Grocery3Inch);
        yield return Invoice("Sales Invoice with Item level executive (3)", "3 inch sales invoice with the sales executive of each item.", ReportLayouts.Grocery3Inch);
        yield return Invoice("Sales Invoice_Text", "Sales invoice as plain text for a dot matrix printer.", ReportLayouts.TextInvoice, text: true, groups: "Text");
        yield return Invoice("Sales Invoice SMS_Text", "Sales invoice as an SMS text.", ReportLayouts.TextInvoice, text: true, groups: ["SMS", "Text"]);

        // Other groups.
        yield return Grid("Category Wise Sales Report", "Sales quantity and amount of each category.", "category_sales", "Sales", "Category");
        yield return Grid("Customer Wise Sales Report", "Invoices, sales and pending amount of each customer.", "customer_sales", "Sales");
        yield return Grid("Daily Sales Summary", "Invoices, quantity, tax and sales of each day.", "daily_sales", "Sales");
        yield return Grid("Item Wise Sales Report", "Sales quantity and amount of each item.", "item_sales", "Sales");
        yield return Grid("Current Stock Report", "Stock in hand of every item.", "stock", "Stock");
        yield return Grid("Reorder Level Report", "Items at or below their reorder level.", "reorder", "Stock");
        yield return Grid("Batch Wise Expiry Report", "Batches and their expiry dates.", "expiry", "Batch", "Stock");
        yield return Grid("GRN Summary Report", "Goods received notes with their amounts.", "grn", "Purchase");
        yield return Grid("Supplier Wise Purchase Report", "GRNs, amount and pending amount of each supplier.", "supplier_purchase", "Purchase");
        yield return Grid("Tax Summary Report", "Taxable amount and tax of each tax.", "tax", "Tax", "GST");
        yield return Grid("Sales Return Summary", "Sales returns with their amounts.", "returns", "SalesReturn");

        // Barcode sticker designs (16_Barcode_Printing/0137).
        foreach (var (w, h, name) in StickerSizes)
        {
            var sticker = new ReportDefinition
            {
                Name = name,
                Description = string.Create(CultureInfo.InvariantCulture, $"Barcode sticker {w:0.#} mm x {h:0.#} mm"),
                Kind = ReportKind.Sticker, Source = "sticker", IsSystem = true, LayoutXml = ReportLayouts.Sticker(w, h),
                PrimaryObject = "Item", LastRunDate = seen,
            };
            sticker.SelectColumns.AddRange(ReportQueries.StickerFields);
            sticker.Groups.Add("Stickers");
            yield return sticker;
        }
    }
}
