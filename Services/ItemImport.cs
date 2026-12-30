using System.Globalization;
using System.IO;
using System.Text;
using ClosedXML.Excel;
using SmartPOSv1.Models;

namespace SmartPOSv1.Services;

/// <summary>
/// Set-Up > Items > Upload Items (tutorials D652, 025, 150, 190): reads an Excel 2007+ sheet, a CSV file or a text file with
/// values separated by '|' characters, checks every row and creates the items. The first row holds the column names
/// (case and spaces ignored), so the Simple and Standard templates and hand-made sheets all import.
/// </summary>
public sealed class ItemImport(ProductCatalog catalog, StoreData store, BusinessLocation location)
{
    public sealed record Options(bool NoNewSuppliers, bool NoNewWarehouses, bool SpecialCharsInBarcode, bool IgnoreErrors);

    /// <summary>The Simple template columns (D652 p8).</summary>
    public static readonly string[] SimpleColumns =
    [
        "Category", "Barcode", "ItemName", "SalesPriceBeforeTax", "SalesTaxName", "SalesTaxPercent", "SalesPriceAfterTax",
        "MRP", "PurchasePriceBeforeTax", "PurchaseTaxName", "PurchaseTaxPercent", "PurchasePriceAfterTax", "CustomFields",
    ];

    /// <summary>The Standard template columns (D652 p9).</summary>
    public static readonly string[] StandardColumns =
    [
        "Category", "Barcode", "ItemName", "Searchcode", "NameInRegionalLanguage", "Description", "SalesPriceAfterTax", "MRP",
        "PurchaseMeasuringUnit", "SalesMeasuringUnit", "ConversionFactor", "CustomFields",
    ];

    /// <summary>Every column the import reads. Other columns (CustomFields and the like) are listed in the log and skipped.</summary>
    public static readonly string[] KnownColumns =
    [
        "Category", "Barcode", "ItemName", "Searchcode", "NameInRegionalLanguage", "Description", "Brand", "HSN",
        "SalesPriceBeforeTax", "SalesTaxName", "SalesTaxPercent", "SalesPriceAfterTax", "MRP",
        "PurchasePriceBeforeTax", "PurchaseTaxName", "PurchaseTaxPercent", "PurchasePriceAfterTax",
        "PurchaseMeasuringUnit", "SalesMeasuringUnit", "ConversionFactor", "Stock", "Warehouse", "Supplier",
    ];

    public const string ColumnHelp =
        "The first row of the file holds the column names. Required: Category, ItemName.\n" +
        "Barcode: left empty, the item code is used.\n" +
        "Prices: SalesPriceAfterTax (or SalesPriceBeforeTax), MRP, PurchasePriceAfterTax (or PurchasePriceBeforeTax).\n" +
        "Taxes: SalesTaxName / SalesTaxPercent, PurchaseTaxName / PurchaseTaxPercent (a name must exist in Tax Manager).\n" +
        "Other: Searchcode, NameInRegionalLanguage, Description, Brand, HSN, PurchaseMeasuringUnit, SalesMeasuringUnit,\n" +
        "ConversionFactor, Stock, Warehouse, Supplier.\n" +
        "New categories are created. Measuring units must exist. Columns not listed here are skipped.";

    /// <summary>Reads the file into rows of column name to text. Throws with a readable message when the file cannot be read.</summary>
    public static List<Dictionary<string, string>> Read(string path, out List<string> unknownColumns)
    {
        var ext = Path.GetExtension(path).ToLowerInvariant();
        List<string[]> table = ext switch
        {
            ".xlsx" or ".xlsm" => ReadExcel(path),
            ".csv" => ReadDelimited(path, ','),
            ".txt" => ReadDelimited(path, '|'),
            ".xls" => throw new InvalidDataException(
                "Files of older Excel versions (.xls) cannot be read. Save the file as Excel Workbook (.xlsx) or as a text file with '|' separated values."),
            _ => throw new InvalidDataException("Select an Excel (.xlsx), CSV (.csv) or '|' separated text (.txt) file."),
        };
        if (table.Count == 0) throw new InvalidDataException("The file is empty.");
        var header = table[0].Select(Key).ToArray();
        unknownColumns = table[0].Where((h, i) => header[i].Length > 0 && !KnownColumns.Any(k => Key(k) == header[i])).ToList();
        var rows = new List<Dictionary<string, string>>();
        foreach (var cells in table.Skip(1))
        {
            if (cells.All(c => c.Trim().Length == 0)) continue;
            var row = new Dictionary<string, string>();
            for (var i = 0; i < header.Length && i < cells.Length; i++)
                if (header[i].Length > 0) row[header[i]] = cells[i].Trim();
            rows.Add(row);
        }
        return rows;
    }

    private static List<string[]> ReadExcel(string path)
    {
        // FileShare.ReadWrite: the sheet may still be open in Excel.
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using var book = new XLWorkbook(stream);
        var sheet = book.Worksheets.First();
        var used = sheet.RangeUsed();
        if (used is null) return [];
        var lastCol = used.LastColumn().ColumnNumber();
        return sheet.Rows(1, used.LastRow().RowNumber())
            .Select(r => Enumerable.Range(1, lastCol).Select(c => r.Cell(c).GetFormattedString()).ToArray())
            .ToList();
    }

    private static List<string[]> ReadDelimited(string path, char separator)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        var rows = new List<string[]>();
        while (reader.ReadLine() is { } line)
            rows.Add(separator == ',' ? SplitCsv(line) : line.Split(separator));
        return rows;
    }

    /// <summary>One CSV line, with "quoted, values" and "" for a quote.</summary>
    private static string[] SplitCsv(string line)
    {
        var cells = new List<string>();
        var cell = new StringBuilder();
        var quoted = false;
        for (var i = 0; i < line.Length; i++)
        {
            var ch = line[i];
            if (quoted)
            {
                if (ch == '"' && i + 1 < line.Length && line[i + 1] == '"') { cell.Append('"'); i++; }
                else if (ch == '"') quoted = false;
                else cell.Append(ch);
            }
            else if (ch == '"') quoted = true;
            else if (ch == ',') { cells.Add(cell.ToString()); cell.Clear(); }
            else cell.Append(ch);
        }
        cells.Add(cell.ToString());
        return [.. cells];
    }

    internal static string Key(string name) => new string(name.Where(char.IsLetterOrDigit).ToArray()).ToLowerInvariant();

    /// <summary>A checked row: the item to add, or the reasons it cannot be added.</summary>
    public sealed record Checked(int RowNumber, Product? Item, decimal Stock, string Warehouse, string Supplier, string Category, List<string> Errors);

    /// <summary>Checks every row against the catalog and against the rows above it (barcode and name must be unique).</summary>
    public List<Checked> Check(IReadOnlyList<Dictionary<string, string>> rows, Options options)
    {
        var result = new List<Checked>();
        var barcodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var nextCode = int.Parse(catalog.NextCode().TrimStart('T'), CultureInfo.InvariantCulture);
        for (var i = 0; i < rows.Count; i++)
        {
            var r = rows[i];
            var errors = new List<string>();
            string Get(string column) => r.TryGetValue(Key(column), out var v) ? v : "";
            decimal Num(string column, decimal fallback = 0)
            {
                var text = Get(column);
                if (text.Length == 0) return fallback;
                if (decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out var v)
                    || decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out v)) return v;
                errors.Add($"{column} \"{text}\" is not a number.");
                return fallback;
            }
            decimal? Tax(string nameColumn, string percentColumn, decimal fallback)
            {
                var name = Get(nameColumn);
                if (name.Length > 0)
                {
                    if (TaxCatalog.Find(name) is { } tax) return tax.Percent;
                    errors.Add($"{nameColumn} \"{name}\" does not exist.");
                    return fallback;
                }
                return Get(percentColumn).Length > 0 ? Num(percentColumn, fallback) : null;
            }

            var code = $"T{nextCode:00000}";
            var category = Get("Category");
            var itemName = Get("ItemName");
            var barcode = Get("Barcode");
            if (category.Length == 0) errors.Add("Category cannot be empty.");
            if (itemName.Length == 0) errors.Add("ItemName cannot be empty.");
            if (barcode.Length == 0) barcode = code;
            else if (!options.SpecialCharsInBarcode && !barcode.All(char.IsLetterOrDigit))
                errors.Add($"Barcode \"{barcode}\" has special characters.");
            if (!barcodes.Add(barcode)) errors.Add($"Barcode {barcode} is repeated in the file.");
            if (itemName.Length > 0 && !names.Add(itemName)) errors.Add($"ItemName \"{itemName}\" is repeated in the file.");

            var salesRate = Tax("SalesTaxName", "SalesTaxPercent", 0) ?? 0;
            var purchaseRate = Tax("PurchaseTaxName", "PurchaseTaxPercent", salesRate) ?? salesRate;
            var price = Get("SalesPriceAfterTax").Length > 0 ? Num("SalesPriceAfterTax")
                : Math.Round(Num("SalesPriceBeforeTax") * (1 + salesRate / 100), 2);
            var mrp = Num("MRP", price);
            var cost = Get("PurchasePriceAfterTax").Length > 0 ? Num("PurchasePriceAfterTax")
                : Math.Round(Num("PurchasePriceBeforeTax") * (1 + purchaseRate / 100), 2);

            var salesUnit = Unit(Get("SalesMeasuringUnit"), "SalesMeasuringUnit", errors) ?? catalog.Units.FirstOrDefault()?.Name ?? "Nos";
            var purchaseUnit = Unit(Get("PurchaseMeasuringUnit"), "PurchaseMeasuringUnit", errors) ?? salesUnit;
            var factor = Num("ConversionFactor", 1);
            var stock = Num("Stock");

            var warehouse = Get("Warehouse");
            if (warehouse.Length > 0 && store.FindWarehouse(warehouse) is null && options.NoNewWarehouses)
                errors.Add($"Warehouse \"{warehouse}\" does not exist.");
            var supplier = Get("Supplier");
            if (supplier.Length > 0 && options.NoNewSuppliers
                && !store.Suppliers.Any(s => s.Name.Equals(supplier, StringComparison.OrdinalIgnoreCase)))
                errors.Add($"Supplier \"{supplier}\" does not exist.");

            if (mrp == 0 && !store.Settings.AllowZeroMrp) errors.Add("MRP cannot be zero.");

            Product? item = null;
            if (errors.Count == 0)
            {
                item = new Product(code, barcode, itemName, salesUnit, price, cost, salesRate, 0)
                {
                    Mrp = mrp, Category = category, SearchCode = Get("Searchcode"), RegionalName = Get("NameInRegionalLanguage"),
                    Description = Get("Description"), Brand = Get("Brand"), Hsn = Get("HSN"), PreferredSupplier = supplier,
                    PurchaseTaxRate = purchaseRate, PurchaseUnit = purchaseUnit, SalesUnitsPerPurchaseUnit = factor,
                    LastPurchasePrice = cost, HasPicture = false,
                    SalesTaxLabel = Get("SalesTaxName").Length > 0 ? TaxCatalog.Find(Get("SalesTaxName"))!.Name : null,
                    PurchaseTaxLabel = Get("PurchaseTaxName").Length > 0 ? TaxCatalog.Find(Get("PurchaseTaxName"))!.Name : null,
                };
                if (catalog.Validate(item, null) is { } problem) errors.Add(problem);
                if (stock < 0) errors.Add("Stock cannot be negative.");
            }
            if (errors.Count == 0) nextCode++;
            result.Add(new Checked(i + 2, errors.Count == 0 ? item : null, stock, warehouse, supplier, category, errors));
        }
        return result;
    }

    private string? Unit(string name, string column, List<string> errors)
    {
        if (name.Length == 0) return null;
        var unit = catalog.Units.FirstOrDefault(u => u.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        if (unit is null) errors.Add($"{column} \"{name}\" does not exist.");
        return unit?.Name;
    }

    private bool IsNewCategory(string name) => !catalog.ItemCategories.Any(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
        && !catalog.Categories().Contains(name, StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Creates the valid items with their categories, suppliers and warehouses. When some rows had errors (Ignore Errors),
    /// stock is not created, as the original's check box says.
    /// </summary>
    public List<Product> Apply(IReadOnlyList<Checked> rows, Action<string> log)
    {
        var withStock = rows.All(r => r.Errors.Count == 0);
        var added = new List<Product>();
        store.Require("Item - Add");
        if (rows.Any(r => r.Item is not null && r.Supplier.Length > 0 && !store.Suppliers.Any(s => s.Name.Equals(r.Supplier, StringComparison.OrdinalIgnoreCase))))
            store.Require("Supplier - Add");
        if (rows.Any(r => r.Item is not null && IsNewCategory(r.Category))) store.Require("Category - Add");
        foreach (var row in rows.Where(r => r.Item is not null))
        {
            if (IsNewCategory(row.Category))
            {
                catalog.AddCategory(new ItemCategory { Name = row.Category });
                log($"Category {row.Category} created.");
            }
            if (row.Supplier.Length > 0 && !store.Suppliers.Any(s => s.Name.Equals(row.Supplier, StringComparison.OrdinalIgnoreCase)))
            {
                store.SaveSupplier(new Supplier { Code = store.NextSupplierCode(), Name = row.Supplier });
                log($"Supplier {row.Supplier} created.");
            }
            if (withStock && row.Stock != 0 && row.Warehouse.Length > 0 && store.FindWarehouse(row.Warehouse) is null)
            {
                store.SaveWarehouse(new Warehouse { Name = row.Warehouse, Location = location }, null, "");
                log($"Warehouse {row.Warehouse} created.");
            }
            var item = catalog.Add(row.Item!, withStock ? row.Stock : 0, row.Warehouse);
            added.Add(item);
            log($"Row {row.RowNumber}: {item.Code} {item.Name} created.");
        }
        return added;
    }

    // ================= Item Manager export: Item List.xlsx (live original, LIVE-G10) =================

    /// <summary>The 67 columns of the original's item list export, in its order (live_parity/D2-005).</summary>
    public static readonly string[] ItemListColumns =
    [
        "CATEGORY", "BARCODE", "ITEMNAME", "UFBRAND", "UFTYPE", "SEARCHCODE", "NAMEINREGIONALLANGUAGE", "DESCRIPTION",
        "DESCRIPTIONHTML", "CONVERSIONFACTOR", "WEIGHINGSCALEITEMCODE", "HSN", "SALESPRICEBEFORETAX", "SALESTAXNAME",
        "SALESTAXPERCENT", "SALESPRICEAFTERTAX", "MRP", "SALESMEASURINGUNIT", "PURCHASEPRICEBEFORETAX", "PURCHASETAXNAME",
        "PURCHASETAXPERCENT", "PURCHASEPRICEAFTERTAX", "PURCHASEMEASURINGUNIT", "STOCK", "WAREHOUSENAME",
        "LOCATIONINWAREHOUSE", "ISACTIVE", "HASLABEL", "LABELHEADINGS", "SUPPLIERNAME", "ITEMRECEIVEDDATE",
        "SUPPLIERINVOICENUMBER", "SUPPLIERINVOICEDATE", "NEEDTOPRINTBARCODESTICKER", "ISSERVICEITEM", "ISPURCHASED",
        "ISAUTOMAKE", "ISAUTOBREAK", "ISSORTABLEITEM", "ISGIFTCARD", "GIFTCARDVALUE", "NOTFORSALE",
        "ISMEASUREDATTHETIMEOFSALE", "ISMEASUREDINWEIGHT", "ISPHOENIXWEIGHINGSCALEUSED", "HASBOM", "ISDENOMINATIONSTRING",
        "ONLYFORPORTAL", "NOTFORPORTAL", "HASAUTOBATCH", "HASMANUALBATCH", "STOCKBATCHNUMBER", "STOCKBATCHEXPIRYDATE",
        "OPENINGSTOCKBATCHNUMBER", "OPENINGSTOCKBATCHEXPIRYDATE", "DISPLAYINDEX", "ITEMIMAGE", "CATEGORYIMAGE",
        "UNIQUEITEMNAME", "KEYWORDS", "ACCESSORIESKEYWORD", "ALLOWTOSALESINESHOPWHENNOTINSTOCK", "SYSTEMNUMBER", "ISAKIT",
        "DURATION", "CREATETIMETOKEN", "PREFERREDSUPPLIER",
    ];

    /// <summary>
    /// Writes the items as the original's "Item List.xlsx": sheet ItemList, upper-case headers, flags as 1 / 0, empty
    /// text as an empty cell. As in the original, ITEMNAME is the name before the name template, UNIQUEITEMNAME the
    /// full name, and STOCK is left empty (the file is an upload template, not a stock report).
    /// </summary>
    public static void WriteItemList(string path, IEnumerable<Product> items)
    {
        using var book = new XLWorkbook();
        var sheet = book.Worksheets.Add("ItemList");
        for (var c = 0; c < ItemListColumns.Length; c++) sheet.Cell(1, c + 1).Value = ItemListColumns[c];
        var row = 2;
        foreach (var p in items)
        {
            int F(ItemFlags flag) => p.Flags.HasFlag(flag) ? 1 : 0;
            var purchaseBefore = p.PriceIncludesTax
                ? Math.Round(p.LastPurchasePrice / (1 + p.PurchaseTaxRate / 100m), 2, MidpointRounding.AwayFromZero) : p.LastPurchasePrice;
            var values = new Dictionary<string, XLCellValue>
            {
                ["CATEGORY"] = p.Category, ["BARCODE"] = p.Barcode, ["ITEMNAME"] = p.BaseName.Length > 0 ? p.BaseName : p.Name,
                ["UFBRAND"] = p.Brand, ["UFTYPE"] = p.ItemType, ["SEARCHCODE"] = p.SearchCode, ["NAMEINREGIONALLANGUAGE"] = p.RegionalName,
                ["DESCRIPTION"] = p.Description, ["DESCRIPTIONHTML"] = p.WebsiteDescription, ["CONVERSIONFACTOR"] = p.SalesUnitsPerPurchaseUnit,
                ["WEIGHINGSCALEITEMCODE"] = 0, ["HSN"] = p.Hsn, ["SALESPRICEBEFORETAX"] = p.PriceBeforeTax, ["SALESTAXNAME"] = p.SalesTaxName,
                ["SALESTAXPERCENT"] = p.SalesTaxPercentText, ["SALESPRICEAFTERTAX"] = p.Price, ["MRP"] = p.Mrp, ["SALESMEASURINGUNIT"] = p.Unit,
                ["PURCHASEPRICEBEFORETAX"] = purchaseBefore, ["PURCHASETAXNAME"] = p.PurchaseTaxName,
                ["PURCHASETAXPERCENT"] = p.PurchaseTaxPercentText, ["PURCHASEPRICEAFTERTAX"] = p.LastPurchasePrice,
                ["PURCHASEMEASURINGUNIT"] = p.PurchaseUnit, ["ISACTIVE"] = F(ItemFlags.IsActive), ["HASLABEL"] = F(ItemFlags.HasLabel),
                ["NEEDTOPRINTBARCODESTICKER"] = F(ItemFlags.PrintBarcodeSticker), ["ISSERVICEITEM"] = F(ItemFlags.IsServiceItem),
                ["ISPURCHASED"] = F(ItemFlags.IsPurchased), ["ISAUTOMAKE"] = F(ItemFlags.IsAutoMake), ["ISAUTOBREAK"] = F(ItemFlags.IsAutoBreak),
                ["ISSORTABLEITEM"] = F(ItemFlags.IsSortable), ["ISGIFTCARD"] = F(ItemFlags.IsGiftCard), ["GIFTCARDVALUE"] = 0,
                ["NOTFORSALE"] = F(ItemFlags.NotForSale), ["ISMEASUREDATTHETIMEOFSALE"] = F(ItemFlags.MeasuredAtSale),
                ["ISMEASUREDINWEIGHT"] = p.IsWeighed ? 1 : 0, ["ISPHOENIXWEIGHINGSCALEUSED"] = F(ItemFlags.WeighingScale),
                ["HASBOM"] = F(ItemFlags.HasBom), ["ISDENOMINATIONSTRING"] = F(ItemFlags.UseMeasuringDenomination),
                ["ONLYFORPORTAL"] = F(ItemFlags.OnlyOnline), ["NOTFORPORTAL"] = F(ItemFlags.NotOnline), ["HASAUTOBATCH"] = F(ItemFlags.HasAutoBatch),
                ["HASMANUALBATCH"] = F(ItemFlags.HasManualBatch), ["DISPLAYINDEX"] = p.DisplayIndex, ["UNIQUEITEMNAME"] = p.Name,
                ["KEYWORDS"] = p.Keywords, ["ACCESSORIESKEYWORD"] = p.AccessoriesKeywords,
                ["ALLOWTOSALESINESHOPWHENNOTINSTOCK"] = F(ItemFlags.EshopWhenOutOfStock), ["SYSTEMNUMBER"] = p.Code,
                ["ISAKIT"] = F(ItemFlags.IsKit), ["CREATETIMETOKEN"] = F(ItemFlags.CreateTimeToken), ["PREFERREDSUPPLIER"] = p.PreferredSupplier,
            };
            for (var c = 0; c < ItemListColumns.Length; c++)
                if (values.TryGetValue(ItemListColumns[c], out var v) && !(v.IsText && v.GetText().Length == 0))
                    sheet.Cell(row, c + 1).Value = v;
            row++;
        }
        book.SaveAs(path);
    }

    // ================= GRN: Create Excel Template for GRN / Upload Items for GRN (D651) =================

    /// <summary>
    /// Columns of ItemListForGRN.XLSX for "Simple Item Template", as the live original writes them (D2-007,
    /// live_parity/D2-007/original_ItemListForGRN.xlsx). They differ from the dialog's caption, as in the original.
    /// </summary>
    public static readonly string[] GrnSimpleColumns =
    [
        "CATEGORY", "ITEMNAME", "HSN", "BARCODE", "SEARCHCODE", "RECEIVEDPAIDQTYORWEIGHT", "RECEIVEDFREEQTYORWEIGHT",
        "ITEMUNITPRICEBEFORETAX", "ITEMLEVELDISCOUNTPERCENT", "SUBTOTALBEFORETAX", "ITEMUNITPRICEAFTERTAX", "SUBTOTALAFTERTAX",
        "SALESPRICE", "MRP",
    ];

    /// <summary>"ItemTemplate with Batch": the simple columns and BATCHNUMBER, EXPIRYDATE.</summary>
    public static readonly string[] GrnBatchColumns = [.. GrnSimpleColumns, "BATCHNUMBER", "EXPIRYDATE"];

    /// <summary>"Advanced Item Template" (live original).</summary>
    public static readonly string[] GrnAdvancedColumns =
    [
        "CATEGORY", "ITEMNAME", "HSN", "BARCODE", "SEARCHCODE", "RECEIVEDPAIDQTYORWEIGHT", "SECONDARYRECEIVEDPAIDQTYORWEIGHT",
        "SECONDARYMEASURINGUNIT", "ITEMUNITPRICEBEFORETAX", "PURCHASETAXNAME", "PURCHASETAXPERCENT", "PURCHASEMEASURINGUNIT",
        "CONVERSIONFACTOR", "SALESPRICE", "SALESTAXNAME", "SALESTAXPERCENT", "SALESMEASURINGUNIT", "ITEMLEVELDISCOUNTPERCENT",
        "SUBTOTALAFTERTAX", "MRP",
    ];

    /// <summary>One GRN line read from the file. A blank (null) discount or price keeps the line's current value.</summary>
    /// <summary>
    /// Create Invoice From Excel (tutorial D292): the rows of a file with the columns Barcode and Quantity. A row whose
    /// item or quantity cannot be read is told in <paramref name="errors"/> and left out.
    /// </summary>
    public static List<(Product Item, decimal Quantity)> ReadInvoiceRows(ProductCatalog catalog, string path, List<string> errors)
    {
        var rows = Read(path, out _);
        var result = new List<(Product, decimal)>();
        for (var i = 0; i < rows.Count; i++)
        {
            var barcode = rows[i].GetValueOrDefault(Key("Barcode"), "");
            var text = rows[i].GetValueOrDefault(Key("Quantity"), "");
            var item = barcode.Length > 0 ? catalog.FindByBarcode(barcode) ?? catalog.FindByCode(barcode) : null;
            var read = decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out var quantity)
                || decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out quantity);
            if (item is null) errors.Add($"Row {i + 2}: no item has the barcode \"{barcode}\".");
            else if (!read || quantity <= 0) errors.Add($"Row {i + 2}: Quantity \"{text}\" must be a number above zero.");
            else result.Add((item, quantity));
        }
        return result;
    }

    /// <summary>Export Item Price List (guide D364): the file the upload reads back after the prices are edited.</summary>
    public static void WritePriceList(string path, IEnumerable<(Product Item, decimal Price, decimal Mrp)> rows)
    {
        using var book = new XLWorkbook();
        var sheet = book.Worksheets.Add("PriceList");
        string[] columns = ["BARCODE", "ITEMNAME", "SALESPRICEAFTERTAX", "MRP"];
        for (var c = 0; c < columns.Length; c++) sheet.Cell(1, c + 1).Value = columns[c];
        var row = 2;
        foreach (var (item, price, mrp) in rows)
        {
            sheet.Cell(row, 1).Value = item.Barcode;
            sheet.Cell(row, 2).Value = item.Name;
            sheet.Cell(row, 3).Value = price;
            sheet.Cell(row++, 4).Value = mrp;
        }
        sheet.Row(1).Style.Font.Bold = true;
        sheet.Columns().AdjustToContents();
        book.SaveAs(path);
    }

    /// <summary>Upload Item Price List: the good rows of the file; each bad row adds a message to <paramref name="errors"/>.</summary>
    public static List<(Product Item, decimal Price, decimal Mrp)> ReadPriceList(ProductCatalog catalog, string path, List<string> errors)
    {
        var rows = Read(path, out _);
        var result = new List<(Product, decimal, decimal)>();
        static bool Money(string text, out decimal value) =>
            decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out value)
            || decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out value);
        for (var i = 0; i < rows.Count; i++)
        {
            var barcode = rows[i].GetValueOrDefault(Key("Barcode"), "");
            var text = rows[i].GetValueOrDefault(Key("SalesPriceAfterTax"), "");
            var mrpText = rows[i].GetValueOrDefault(Key("MRP"), "");
            var item = barcode.Length > 0 ? catalog.FindByBarcode(barcode) ?? catalog.FindByCode(barcode) : null;
            var mrp = 0m;
            if (item is null) errors.Add($"Row {i + 2}: no item has the barcode \"{barcode}\".");
            else if (!Money(text, out var price) || price <= 0) errors.Add($"Row {i + 2}: price \"{text}\" must be a number above zero.");
            else if (mrpText.Length > 0 && (!Money(mrpText, out mrp) || mrp < 0)) errors.Add($"Row {i + 2}: MRP \"{mrpText}\" is not a number.");
            else if (mrp > 0 && price > mrp) errors.Add($"Row {i + 2}: Sales Price cannot be more than MRP.");
            else result.Add((item, price, mrp));
        }
        return result;
    }

    /// <summary>Export Customers: the columns Upload Customers reads back (guides D085, D086).</summary>
    public static void WriteCustomerList(string path, IEnumerable<Customer> customers)
    {
        using var book = new XLWorkbook();
        var sheet = book.Worksheets.Add("Customers");
        string[] columns =
        [
            "CUSTOMERCODE", "FIRSTNAME", "LASTNAME", "SEARCHCODE", "CUSTOMERGROUP", "ISENROLLEDFORLOYALTY", "LOYALTYNUMBER",
            "LOYALTYPOINTSOPENINGBALANCE", "MOBILENUMBER", "TELEPHONENUMBER", "EMAIL", "ADDRESS1", "ADDRESS2", "CITY", "GSTNUMBER",
        ];
        for (var c = 0; c < columns.Length; c++) sheet.Cell(1, c + 1).Value = columns[c];
        var row = 2;
        foreach (var x in customers)
        {
            var first = x.FirstName.Length > 0 ? x.FirstName : x.Name;
            // The opening balance stays empty: it is for points brought over from before, not the points held now.
            string[] values = [x.Code, first, x.LastName, x.SearchCode, x.Group, x.IsLoyaltyEnrolled ? "1" : "0", x.LoyaltyNumber,
                "", x.Mobile, x.Telephone, x.Email, x.Address1, x.Address2, x.City, x.GstNo];
            for (var c = 0; c < values.Length; c++) sheet.Cell(row, c + 1).Value = values[c];
            row++;
        }
        sheet.Row(1).Style.Font.Bold = true;
        sheet.Columns().AdjustToContents();
        book.SaveAs(path);
    }

    public sealed record GrnRow(int LineNo, Product Item, decimal Quantity, decimal? FreeQuantity, decimal? DiscountPercent, decimal? UnitPriceBeforeTax,
        decimal? SubTotalAfterTax, decimal? SalesPrice, decimal? Mrp, string BatchNumber, string ExpiryDate);

    /// <summary>
    /// Reads the rows of an Upload Items for GRN file. An item is found by Barcode, else by ItemName; it must already exist.
    /// Each row is logged as the original's Processing Excel File log does ('LineNo: "5" Item with barcode "T00011" added successfully.').
    /// </summary>
    public static List<GrnRow> ReadGrnRows(ProductCatalog catalog, IReadOnlyList<Dictionary<string, string>> rows, Action<string> log)
    {
        var result = new List<GrnRow>();
        for (var i = 0; i < rows.Count; i++)
        {
            var r = rows[i];
            var lineNo = i + 2;
            var errors = new List<string>();
            string Get(string column) => r.TryGetValue(Key(column), out var v) ? v : "";
            decimal? Num(string column)
            {
                var text = Get(column);
                if (text.Length == 0) return null;
                if (decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out var v)
                    || decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out v)) return v;
                errors.Add($"{column} \"{text}\" is not a number.");
                return null;
            }

            var barcode = Get("Barcode");
            var name = Get("ItemName");
            var item = barcode.Length > 0 ? catalog.FindByBarcode(barcode) ?? catalog.FindByCode(barcode)
                : name.Length > 0 ? catalog.AllForManager().FirstOrDefault(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                : null;
            var label = barcode.Length > 0 ? $"barcode \"{barcode}\"" : $"name \"{name}\"";
            if (item is null) errors.Add(barcode.Length == 0 && name.Length == 0 ? "Barcode and ItemName are empty." : $"Item with {label} does not exist.");

            var quantity = Num("ReceivedPaidQtyorWeight") ?? 0;
            var free = Num("ReceivedFreeQtyorWeight");
            if (quantity < 0 || free < 0 || quantity + (free ?? 0) <= 0) errors.Add("ReceivedPaidQtyorWeight must be more than 0.");
            var discount = Num("ItemLevelDiscountPercent");
            if (discount is < 0 or > 100) errors.Add("ItemLevelDiscountPercent must be from 0 to 100.");
            var unitPrice = Num("ItemUnitPriceBeforeTax");
            var subTotal = Num("SubTotalAfterTax");
            var sales = Num("SalesPrice");
            var mrp = Num("MRP");
            if (unitPrice < 0 || subTotal < 0 || sales < 0 || mrp < 0) errors.Add("Prices cannot be negative.");
            if (item is not null && (sales ?? item.Price) > (mrp ?? item.Mrp) && (mrp ?? item.Mrp) > 0)
                errors.Add("Sales Price cannot be more than the MRP.");

            if (errors.Count > 0)
            {
                log($"LineNo: \"{lineNo}\" {string.Join(" ", errors)}");
                continue;
            }
            result.Add(new GrnRow(lineNo, item!, quantity, free, discount, unitPrice, subTotal, sales, mrp, Get("BatchNumber"), Get("ExpiryDate")));
            log($"LineNo: \"{lineNo}\" Item with barcode \"{item!.Barcode}\" added successfully.");
        }
        return result;
    }

    /// <summary>ItemListForGRN.XLSX in the folder (the original's file name, Documents\HDPOS there, Documents\SmartPOS here).</summary>
    public static string GrnTemplatePath(string folder) => Path.Combine(folder, "ItemListForGRN.XLSX");

    /// <summary>
    /// Writes the GRN template. When <paramref name="keepOld"/> is true and the file exists, the old file is first
    /// renamed ItemListForGRN_yyyy-MM-dd HH-mm-ss-fff.XLSX, as in the live original; its new path is returned in
    /// <paramref name="keptAs"/>.
    /// </summary>
    public static string WriteGrnTemplate(string folder, IReadOnlyList<string> columns, out string? keptAs)
    {
        Directory.CreateDirectory(folder);
        var path = GrnTemplatePath(folder);
        keptAs = null;
        if (File.Exists(path))
        {
            keptAs = Path.Combine(folder, $"ItemListForGRN_{DateTime.Now:yyyy-MM-dd HH-mm-ss-fff}.XLSX");
            File.Move(path, keptAs);
        }
        using var book = new XLWorkbook();
        var sheet = book.Worksheets.Add("ItemList");
        for (var i = 0; i < columns.Count; i++) sheet.Cell(1, i + 1).Value = columns[i];
        book.SaveAs(path);
        return path;
    }

    /// <summary>Writes an empty template with the given columns (Item Template Wizard).</summary>
    public static void WriteTemplate(string path, IReadOnlyList<string> columns)
    {
        switch (Path.GetExtension(path).ToLowerInvariant())
        {
            case ".txt":
                File.WriteAllText(path, string.Join("|", columns) + Environment.NewLine, Encoding.UTF8);
                break;
            case ".csv":
                File.WriteAllText(path, string.Join(",", columns) + Environment.NewLine, Encoding.UTF8);
                break;
            default:
                using (var book = new XLWorkbook())
                {
                    var sheet = book.Worksheets.Add("Items");
                    for (var i = 0; i < columns.Count; i++) sheet.Cell(1, i + 1).Value = columns[i];
                    sheet.Row(1).Style.Font.Bold = true;
                    sheet.Columns(1, columns.Count).AdjustToContents();
                    book.SaveAs(path);
                }
                break;
        }
    }
}
