using System.Data;
using SmartPOSv1.Models;

namespace SmartPOSv1.Services;

/// <summary>
/// The data behind the reports: the fields of a sales invoice for the invoice layouts (the Selected Fields of the
/// layout designer, 14_Reports/0110 to 0114 and 15_XML4_Invoice_Format_Test/0117 to 0121), and the store queries of
/// the grid reports (the Report Result of 14_Reports/0133). Everything is worked out from the session's store data.
/// </summary>
public static class ReportQueries
{
    /// <summary>Every field an invoice record has, in the order the designer lists them.</summary>
    public static readonly IReadOnlyList<string> InvoiceFields =
    [
        "ItemCode", "ItemName", "QTY", "BillNumber", "InvoiceDate", "MeasuringUnit", "BasicPrice", "LocationName",
        "Address1", "Address2", "City", "State", "Pin", "CashRegisterNo", "Phone", "CityStatePin", "Price",
        "ItemCreationDate", "IsOfferItem", "Id", "CustomerName", "TotalItemQty", "QTYn", "PaymentType", "ItemTotal",
        "VatAmount", "TaxName", "TaxDetailString", "TINNo", "MRP", "SpotDiscountAmount", "DiscountTotal", "SalesPrice",
        "LandLineNumber", "TotalMRP", "TaxGrandTotal", "GrandTotal", "AdditionalCharges", "ReceivedAmount", "ChangeDue", "CreditPoints",
        "ClosingBalance", "LoyaltyPoints", "MRPT", "MobileNumber", "Mobile", "SalesDifference", "ItemLevelDiscAmount",
        "OriginalPrice",
    ];

    /// <summary>Fields of a sticker record (16_Barcode_Printing).</summary>
    public static readonly IReadOnlyList<string> StickerFields =
    [
        "ItemCode", "ItemName", "Barcode", "SalesPrice", "MRP", "MeasuringUnit", "Quantity", "PackagingDate",
        "BatchNumber", "ExpiryDate", "StickerField1", "StickerField2", "Category", "Brand",
    ];

    /// <summary>One record per invoice line, each with the bill's own fields too (as a joined query would give them).</summary>
    public static IReadOnlyList<IReadOnlyDictionary<string, object?>> InvoiceRecords(StoreData store, SavedInvoice invoice)
    {
        var location = store.Locations.FirstOrDefault(l => l.ShopName == invoice.BusinessLocation) ?? store.Locations[0];
        var customer = invoice.CustomerInfo;
        var received = invoice.TenderedAmount > 0 ? invoice.TenderedAmount : invoice.PaidAmount;
        var bill = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase)
        {
            ["BillNumber"] = invoice.Number,
            ["Id"] = store.Invoices.IndexOf(invoice) + 1,
            ["InvoiceDate"] = invoice.SavedAt,
            ["LocationName"] = location.ShopName,
            ["Address1"] = location.Address1,
            ["Address2"] = location.Address2,
            ["City"] = location.City,
            ["State"] = location.State,
            ["Pin"] = location.Pin,
            ["CityStatePin"] = string.Join(", ", new[] { location.City, location.State, location.Pin }.Where(s => s.Length > 0)),
            ["Phone"] = location.Phone,
            ["LandLineNumber"] = location.Phone,
            ["MobileNumber"] = location.Mobile,
            ["Mobile"] = customer?.Mobile ?? "",
            ["TINNo"] = location.TinNo,
            ["CashRegisterNo"] = invoice.CashRegister,
            ["CustomerName"] = invoice.Customer.Length > 0 ? invoice.Customer : "Walk-in Customer",
            ["LoyaltyPoints"] = customer?.LoyaltyPoints ?? 0m,
            ["CreditPoints"] = customer?.LoyaltyPoints ?? 0m,
            ["ClosingBalance"] = customer is null ? 0m : store.PendingInvoicesOf(customer).Sum(i => i.PendingAmount),
            ["PaymentType"] = invoice.PaymentMode,
            ["GrandTotal"] = invoice.Total,
            ["AdditionalCharges"] = invoice.Charges.Total,
            ["TaxGrandTotal"] = invoice.TaxTotal,
            ["DiscountTotal"] = invoice.DiscountTotal,
            ["SpotDiscountAmount"] = invoice.Lines.Sum(l => l.Discount),
            ["TotalItemQty"] = invoice.QuantityTotal,
            ["ReceivedAmount"] = received,
            ["ChangeDue"] = invoice.ChangeDue,
            ["TaxDetailString"] = string.Join(", ", invoice.Lines.GroupBy(l => l.Product.TaxName)
                .Select(g => $"{g.Key} {g.Sum(l => l.TaxAmount):0.00}")),
        };
        var records = new List<IReadOnlyDictionary<string, object?>>();
        foreach (var line in invoice.Lines)
        {
            var row = new Dictionary<string, object?>(bill, StringComparer.OrdinalIgnoreCase)
            {
                ["ItemCode"] = line.Product.Code,
                ["ItemName"] = line.Product.Name,
                ["QTY"] = line.Quantity,
                ["QTYn"] = line.Quantity,
                ["MeasuringUnit"] = line.Product.Unit,
                ["BasicPrice"] = line.BasePrice,
                ["Price"] = line.UnitPrice,
                ["SalesPrice"] = line.UnitPrice,
                ["OriginalPrice"] = line.CatalogPrice,
                ["MRP"] = line.Mrp,
                ["MRPT"] = line.Mrp * line.Quantity,
                ["TotalMRP"] = Math.Max(0, line.Mrp * line.Quantity - line.LineTotal),
                ["SalesDifference"] = Math.Max(0, (line.Mrp - line.UnitPrice) * line.Quantity),
                ["ItemTotal"] = line.LineTotal,
                ["ItemLevelDiscAmount"] = line.Discount,
                ["VatAmount"] = line.TaxAmount,
                ["TaxName"] = line.Product.TaxName,
                ["IsOfferItem"] = line.Discount > 0 ? 1 : 0,
                ["ItemCreationDate"] = store.Catalog.FindByCode(line.Product.Code)?.CreatedOrder is { } order
                    ? invoice.SavedAt.Date.AddDays(-30 - order) : invoice.SavedAt.Date,
            };
            records.Add(row);
        }
        return records;
    }

    /// <summary>The sticker records of a sticker sheet: one per row of the grid, printed Quantity times.</summary>
    public static IReadOnlyList<IReadOnlyDictionary<string, object?>> StickerRecords(StickerSheetSetting setting) =>
        setting.Lines.Select(l => (IReadOnlyDictionary<string, object?>)new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase)
        {
            ["ItemCode"] = l.Item.Code,
            ["ItemName"] = l.Item.Name,
            ["Barcode"] = l.Barcode,
            ["SalesPrice"] = l.Item.Price,
            ["MRP"] = l.Item.Mrp,
            ["MeasuringUnit"] = l.Item.Unit,
            ["Quantity"] = l.Quantity,
            ["PackagingDate"] = l.PackagingDate,
            ["BatchNumber"] = l.BatchNumber,
            ["ExpiryDate"] = l.ExpiryDate,
            ["StickerField1"] = l.StickerField1,
            ["StickerField2"] = l.StickerField2,
            ["Category"] = l.Item.Category,
            ["Brand"] = l.Item.Brand,
        }).ToList();

    /// <summary>The rows of a grid report. A report whose source SmartPOS does not have yet gives its columns and no rows.</summary>
    public static DataTable Table(StoreData store, ReportDefinition report)
    {
        var catalog = store.Catalog;
        var sales = store.Invoices.Where(i => !i.IsCanceled).ToList();
        var lines = sales.SelectMany(i => i.Lines.Select(l => (Invoice: i, Line: l))).ToList();
        DataTable table;
        switch (report.Source)
        {
            case "profit":
                // 14_Reports/0133: one row of totals, the amounts left unrounded as the reference shows them.
                table = New("Qty", typeof(decimal), "Cost", typeof(decimal), "Sales", typeof(decimal), "Profit", typeof(decimal));
                var cost = lines.Sum(x => x.Line.Quantity * x.Line.Product.Cost);
                var amount = lines.Sum(x => x.Line.BaseTotal);
                table.Rows.Add(lines.Sum(x => x.Line.Quantity), cost, amount, amount - cost);
                break;
            case "stock_value":
                table = New("Item Code", typeof(string), "Item Name", typeof(string), "Stock", typeof(decimal), "Sales Price", typeof(decimal), "Stock Value", typeof(decimal));
                foreach (var p in catalog.AllForManager().Where(p => p.Stock > 0))
                    table.Rows.Add(p.Code, p.Name, p.Stock, p.Price, p.Stock * p.Price);
                break;
            case "brand_sales":
                table = New("Brand", typeof(string), "Qty", typeof(decimal), "Sales Amount", typeof(decimal));
                foreach (var g in lines.GroupBy(x => Or(x.Line.Product.Brand, "No Brand")).OrderBy(g => g.Key))
                    table.Rows.Add(g.Key, g.Sum(x => x.Line.Quantity), g.Sum(x => x.Line.LineTotal));
                break;
            case "category_sales":
                table = New("Category", typeof(string), "Qty", typeof(decimal), "Sales Amount", typeof(decimal));
                foreach (var g in lines.GroupBy(x => x.Line.Product.Category).OrderBy(g => g.Key))
                    table.Rows.Add(g.Key, g.Sum(x => x.Line.Quantity), g.Sum(x => x.Line.LineTotal));
                break;
            case "item_sales":
                table = New("Item Code", typeof(string), "Item Name", typeof(string), "Qty", typeof(decimal), "Sales Amount", typeof(decimal));
                foreach (var g in lines.GroupBy(x => x.Line.Product.Code).OrderBy(g => g.Key))
                    table.Rows.Add(g.Key, g.First().Line.Product.Name, g.Sum(x => x.Line.Quantity), g.Sum(x => x.Line.LineTotal));
                break;
            case "customer_sales":
                table = New("Customer", typeof(string), "Invoices", typeof(int), "Sales Amount", typeof(decimal), "Pending Amount", typeof(decimal));
                foreach (var g in sales.GroupBy(i => Or(i.Customer, "Walk-in Customer")).OrderBy(g => g.Key))
                    table.Rows.Add(g.Key, g.Count(), g.Sum(i => i.Total), g.Sum(i => i.PendingAmount));
                break;
            case "daily_sales":
                table = New("Date", typeof(string), "Invoices", typeof(int), "Qty", typeof(decimal), "Tax", typeof(decimal), "Sales Amount", typeof(decimal));
                foreach (var g in sales.GroupBy(i => i.SavedAt.Date).OrderBy(g => g.Key))
                    table.Rows.Add(g.Key.ToString("dd/MM/yyyy"), g.Count(), g.Sum(i => i.QuantityTotal), g.Sum(i => i.TaxTotal), g.Sum(i => i.Total));
                break;
            case "register_amounts":
                table = New("Cash Register", typeof(string), "Cash", typeof(decimal), "Card", typeof(decimal), "Cheque", typeof(decimal), "Food Coupon", typeof(decimal), "Total", typeof(decimal));
                foreach (var r in store.Locations.SelectMany(l => l.Registers))
                    table.Rows.Add(r.Name, r.Cash, r.CardAmount, r.ChequeAmount, r.FoodCouponAmount, r.Total);
                break;
            case "brand_stock":
                table = New("Brand", typeof(string), "Stock", typeof(decimal), "Stock Value", typeof(decimal));
                foreach (var g in catalog.AllForManager().GroupBy(p => Or(p.Brand, "No Brand")).OrderBy(g => g.Key))
                    table.Rows.Add(g.Key, g.Sum(p => p.Stock), g.Sum(p => p.Stock * p.Cost));
                break;
            case "category_stock":
                table = New("Category", typeof(string), "Stock", typeof(decimal), "Stock Value", typeof(decimal));
                foreach (var g in catalog.AllForManager().GroupBy(p => p.Category).OrderBy(g => g.Key))
                    table.Rows.Add(g.Key, g.Sum(p => p.Stock), g.Sum(p => p.Stock * p.Cost));
                break;
            case "stock":
                table = New("Item Code", typeof(string), "Item Name", typeof(string), "Category", typeof(string), "Stock", typeof(decimal), "Unit", typeof(string));
                foreach (var p in catalog.AllForManager())
                    table.Rows.Add(p.Code, p.Name, p.Category, p.Stock, p.Unit);
                break;
            case "reorder":
                table = New("Item Code", typeof(string), "Item Name", typeof(string), "Stock", typeof(decimal), "Reorder Level", typeof(decimal));
                foreach (var p in catalog.AllForManager().Where(p => p.ReorderLevel > 0 && p.Stock <= p.ReorderLevel))
                    table.Rows.Add(p.Code, p.Name, p.Stock, p.ReorderLevel);
                break;
            case "expiry":
                table = New("Item Code", typeof(string), "Item Name", typeof(string), "Batch Number", typeof(string), "Expiry Date", typeof(string), "Stock", typeof(decimal));
                foreach (var p in catalog.AllForManager())
                {
                    var batches = catalog.BatchesOf(p);
                    if (batches.Count == 0 && p.ExpiryDate is { } d) table.Rows.Add(p.Code, p.Name, p.BatchNo, d.ToString("dd/MM/yyyy"), p.Stock);
                    foreach (var b in batches.Where(b => b.ExpiryDate is not null))
                        table.Rows.Add(p.Code, p.Name, b.BatchNo, b.ExpiryDate!.Value.ToString("dd/MM/yyyy"), b.Stock);
                }
                break;
            case "grn":
                table = New("GRN Number", typeof(string), "Date", typeof(string), "Supplier", typeof(string), "Amount", typeof(decimal), "Pending Amount", typeof(decimal));
                foreach (var g in store.Grns.OrderBy(g => g.Date))
                    table.Rows.Add(g.Number, g.Date.ToString("dd/MM/yyyy"), g.SupplierName, g.GrandTotal, g.PendingAmount);
                break;
            case "supplier_purchase":
                table = New("Supplier", typeof(string), "GRNs", typeof(int), "Amount", typeof(decimal), "Pending Amount", typeof(decimal));
                foreach (var g in store.Grns.GroupBy(g => Or(g.SupplierName, "No Supplier")).OrderBy(g => g.Key))
                    table.Rows.Add(g.Key, g.Count(), g.Sum(x => x.GrandTotal), g.Sum(x => x.PendingAmount));
                break;
            case "tax":
                table = New("Tax Name", typeof(string), "Taxable Amount", typeof(decimal), "Tax Amount", typeof(decimal));
                foreach (var g in lines.GroupBy(x => x.Line.Product.TaxName).OrderBy(g => g.Key))
                    table.Rows.Add(g.Key, g.Sum(x => x.Line.BaseTotal), g.Sum(x => x.Line.TaxAmount));
                break;
            case "returns":
                table = New("Return Number", typeof(string), "Date", typeof(string), "Invoice Number", typeof(string), "Customer", typeof(string), "Return Amount", typeof(decimal));
                foreach (var r in store.Returns.OrderBy(r => r.Date))
                    table.Rows.Add(r.Number, r.Date.ToString("dd/MM/yyyy"), r.InvoiceNumber, r.Customer, r.ReturnAmount);
                break;
            case "profit_loss":
                table = New("Account", typeof(string), "Debit", typeof(decimal), "Credit", typeof(decimal));
                var salesBase = lines.Sum(x => x.Line.BaseTotal);
                var costOfSales = lines.Sum(x => x.Line.Quantity * x.Line.Product.Cost);
                var returnsTotal = store.Returns.Sum(r => r.TotalAmount);
                table.Rows.Add("Sales", 0m, salesBase);
                table.Rows.Add("Sales Returns", returnsTotal, 0m);
                table.Rows.Add("Cost Of Goods Sold", costOfSales, 0m);
                table.Rows.Add("Gross Profit", 0m, salesBase - returnsTotal - costOfSales);
                break;
            case "item_catalogue":
                table = New("Item Code", typeof(string), "Item Name", typeof(string), "Category", typeof(string), "Sales Price", typeof(decimal), "MRP", typeof(decimal));
                foreach (var p in catalog.ForSale())
                    table.Rows.Add(p.Code, p.Name, p.Category, p.Price, p.Mrp);
                break;
            default:
                table = new DataTable();
                foreach (var column in report.SelectColumns.DefaultIfEmpty("Name"))
                    if (!table.Columns.Contains(Clean(column))) table.Columns.Add(Clean(column), typeof(string));
                break;
        }
        return table;
    }

    /// <summary>The rows of a grid report as layout records (a grid report that has been given a layout).</summary>
    public static IReadOnlyList<IReadOnlyDictionary<string, object?>> Records(DataTable table) =>
        table.Rows.Cast<DataRow>().Select(r =>
        {
            var record = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
            foreach (DataColumn c in table.Columns)
            {
                var value = r[c] is DBNull ? null : r[c];
                record[c.ColumnName] = value;
                record[c.ColumnName.Replace(" ", "")] = value;
            }
            return (IReadOnlyDictionary<string, object?>)record;
        }).ToList();

    /// <summary>The column names a report's grid has (its Select Columns in Modify Report).</summary>
    public static IReadOnlyList<string> ColumnsOf(StoreData store, ReportDefinition report) =>
        report.Kind switch
        {
            ReportKind.Layout when report.Source == "invoice" => InvoiceFields,
            ReportKind.Sticker => StickerFields,
            _ => Table(store, report).Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToList(),
        };

    private static DataTable New(params object[] columns)
    {
        var table = new DataTable();
        for (var i = 0; i < columns.Length; i += 2) table.Columns.Add((string)columns[i], (Type)columns[i + 1]);
        return table;
    }

    private static string Or(string value, string fallback) => string.IsNullOrWhiteSpace(value) ? fallback : value;

    private static string Clean(string column)
    {
        var dot = column.LastIndexOf('.');
        return (dot >= 0 ? column[(dot + 1)..] : column).Trim('[', ']', ' ');
    }
}
