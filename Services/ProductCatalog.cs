using SmartPOSv1.Infrastructure.Data;
using SmartPOSv1.Infrastructure.Data.Repositories;
using SmartPOSv1.Models;

namespace SmartPOSv1.Services;

/// <summary>In-memory sample catalog. Replace with the database-backed item store when it exists.</summary>
public sealed class ProductCatalog
{
    private readonly List<Product> _products =
    [
        Item("T00071", "8906001200017", "Organic Corn Flakes 500g", "Qty", 149.00m, 135.00m, 18m, 42, "569820", 240, category: "Breakfast"),
        Item("T00072", "8906001200024", "Whole Wheat Bread 400g", "Qty", 55.00m, 46.00m, 5m, 18, "BR1211", 4, category: "Bakery"),
        Item("T00073", "8906001200031", "Basmati Rice", "Kg", 128.00m, 110.00m, 5m, 250, "RC0925", 365, mrp: 140.00m, category: "Grocery"),
        Item("T00074", "8906001200048", "Toor Dal", "Kg", 142.00m, 124.00m, 5m, 120, "TD1004", 300, category: "Grocery"),
        Item("T00075", "8906001200055", "Sunflower Oil 1L", "Qty", 165.00m, 148.00m, 5m, 60, "SO7781", 270, mrp: 175.00m, category: "Grocery"),
        Item("T00076", "8906001200062", "Green Tea 100 Bags", "Qty", 245.00m, 205.00m, 18m, 24, "GT4410", 540, mrp: 260.00m, category: "Beverages"),
        Item("T00077", "8906001200079", "Instant Coffee 100g", "Qty", 310.00m, 268.00m, 18m, 30, "IC3302", 450, category: "Beverages"),
        Item("T00078", "8906001200086", "Dark Chocolate 90g", "Qty", 99.00m, 82.00m, 18m, 75, "DC5521", 200, mrp: 110.00m, category: "Snacks"),
        Item("T00079", "8906001200093", "Bath Soap 125g", "Qty", 45.00m, 36.00m, 18m, 140, "BS0099", 730, category: "Household"),
        Item("T00080", "8906001200109", "Pasteurised Butter 100g", "Qty", 40.00m, 34.00m, 12m, 28, "569851", 120, category: "Dairy"),
        Item("T00081", "8906001200116", "Fresh Milk 1L", "Qty", 62.00m, 55.00m, 0m, 48, "MK1212", 2, category: "Dairy"),
        Item("T00082", "8906001200123", "Brown Sugar", "Kg", 68.00m, 58.00m, 5m, 90, "SG2290", 365, category: "Grocery"),
        Item("T00083", "8906001200130", "Detergent Powder 1Kg", "Qty", 120.00m, 101.00m, 18m, 36, "DP6610", 730, category: "Household"),
        Item("T00084", "8906001200147", "Tomato Ketchup 500g", "Qty", 135.00m, 112.00m, 12m, 0, "TK8812", 300, category: "Grocery"),
    ];

    /// <summary>
    /// Items sold by batch. Adding one opens Select Item With Batch. The other items have a single batch and are added at once.
    /// Each item's Stock is the sum of its batches.
    /// </summary>
    private readonly Dictionary<string, List<ProductBatch>> _batches = new()
    {
        ["T00080"] = [new("569851", DateTime.Today.AddDays(120), 40.00m, 40.00m, 28, 34.00m)],
        ["T00071"] =
        [
            new("569820", DateTime.Today.AddDays(240), 149.00m, 149.00m, 30, 135.00m),
            new("569833", DateTime.Today.AddDays(300), 149.00m, 155.00m, 12, 138.00m),
        ],
        ["T00081"] =
        [
            new("MK1212", DateTime.Today.AddDays(2), 62.00m, 62.00m, 40, 55.00m),
            new("MK1209", DateTime.Today.AddDays(-1), 60.00m, 62.00m, 8, 54.00m),
            new("MK1201", DateTime.Today.AddDays(-9), 60.00m, 62.00m, 0, 54.00m),
        ],
    };

    /// <summary>Brand, type and search code of the sample items (Set-Up > Items filters, 07_Items/0053).</summary>
    private static readonly Dictionary<string, (string Brand, string Type, string SearchCode)> SampleDetails = new()
    {
        ["T00071"] = ("Golden Harvest", "Cereals", "CORNF"),
        ["T00072"] = ("Hill Bakers", "Bread", "WBREAD"),
        ["T00073"] = ("Paddy Fields", "Rice", "BRICE"),
        ["T00074"] = ("Paddy Fields", "Pulses", "TDAL"),
        ["T00075"] = ("Sunny Kitchen", "Oil", "SOIL"),
        ["T00076"] = ("Highland Leaf", "Tea", "GTEA"),
        ["T00077"] = ("Highland Leaf", "Coffee", "ICOF"),
        ["T00078"] = ("Cocoa Isle", "Chocolate", "DCHOC"),
        ["T00079"] = ("Pure Glow", "Soap", "BSOAP"),
        ["T00080"] = ("Lanka Dairy", "Butter", "BUTR"),
        ["T00081"] = ("Lanka Dairy", "Milk", "FMILK"),
        ["T00082"] = ("Sweet Cane", "Sugar", "BSUG"),
        ["T00083"] = ("Pure Glow", "Detergent", "DPOW"),
        ["T00084"] = ("Sunny Kitchen", "Sauce", "KETCH"),
    };

    private readonly List<ItemCategory> _categories =
    [
        new() { Name = "Bakery", Description = "Bread, buns and cakes", BarcodePrefix = "BK" },
        new() { Name = "Beverages", Description = "Tea, coffee and drinks", BarcodePrefix = "BV" },
        new() { Name = "Biscuits & Cookies", Description = "Biscuits, crackers and cookies", BarcodePrefix = "BC" },
        new() { Name = "Breakfast", Description = "Cereals and oats", BarcodePrefix = "BF" },
        new() { Name = "Dairy", Description = "Milk, butter and cheese", BarcodePrefix = "DY" },
        new() { Name = "Grocery", Description = "Rice, pulses, oil and sugar", BarcodePrefix = "GR" },
        new() { Name = "Household", Description = "Soaps and detergents", BarcodePrefix = "HH" },
        new() { Name = "Snacks", Description = "Chocolates and snacks", BarcodePrefix = "SN" },
    ];

    /// <summary>Measuring units offered by the item form and the GRN (Sales / Purchase Measuring Unit).</summary>
    /// <summary>Editable in Set-Up > Measuring Units (17_SetUp_Page2/0156).</summary>
    public List<MeasuringUnit> Units { get; } =
    [
        new("Box", "Box of items", 0),
        new("Dozen", "12 pieces", 0),
        new("g", "Gram", 0),
        new("Kg", "Kilogram", 3),
        new("L", "Litre", 3),
        new("ml", "Millilitre", 0),
        new("Pack", "Pack", 0),
        new("Pcs", "Pieces", 0),
        new("Qty", "Quantity (each)", 0),
    ];

    /// <summary>Reorder levels of the sample items (Manage Stock > "Show only items to be reordered", 09_Stock/0068).</summary>
    private static readonly Dictionary<string, decimal> SampleReorderLevels = new()
    {
        ["T00071"] = 20, ["T00072"] = 20, ["T00073"] = 50, ["T00074"] = 30, ["T00075"] = 24, ["T00076"] = 12,
        ["T00077"] = 12, ["T00078"] = 24, ["T00079"] = 40, ["T00080"] = 30, ["T00081"] = 50, ["T00082"] = 30,
        ["T00083"] = 12, ["T00084"] = 12,
    };

    private int _createdCount;

    public ProductCatalog()
    {
        for (var i = 0; i < _products.Count; i++)
            if (SampleDetails.TryGetValue(_products[i].Code, out var d))
                _products[i] = _products[i] with
                {
                    Brand = d.Brand, ItemType = d.Type, SearchCode = d.SearchCode, GroupName = _products[i].Name,
                    ReorderLevel = SampleReorderLevels.GetValueOrDefault(_products[i].Code),
                };
    }

    /// <summary>
    /// Warehouse that a move without a warehouse goes to: the main location's default warehouse. Set by StoreData.
    /// </summary>
    public string DefaultWarehouse { get; set; } = "";

    public IReadOnlyList<ItemCategory> ItemCategories => _categories;

    /// <summary>
    /// Stock ledger: every movement of every item, per warehouse (opening stock, GRNs, sales, returns, transfers and
    /// corrections). An item's stock in a warehouse is the sum of its moves there; Product.Stock is the sum over the
    /// warehouses that count (not the stock correction warehouses).
    /// </summary>
    public List<StockMove> StockMoves { get; } = [];

    /// <summary>Stock of an item in one warehouse, worked out from the stock ledger.</summary>
    public decimal StockIn(string code, string warehouse) =>
        StockMoves.Where(m => m.ItemCode == code && WarehouseOf(m) == warehouse).Sum(m => m.Quantity);

    /// <summary>Stock of an item in one warehouse as on a date (Stock Drill Down "As on Date").</summary>
    public decimal StockIn(string code, string warehouse, DateTime asOn) =>
        StockMoves.Where(m => m.ItemCode == code && WarehouseOf(m) == warehouse && m.Date <= asOn).Sum(m => m.Quantity);

    /// <summary>Warehouse of a move; older moves without one belong to the default warehouse.</summary>
    public string WarehouseOf(StockMove move) => move.Warehouse.Length > 0 ? move.Warehouse : DefaultWarehouse;

    /// <summary>
    /// Records one stock movement. <paramref name="countsInStock"/> is false for a stock correction warehouse, whose
    /// stock is not part of the item's stock. Batch items take the movement off (or put it on) the named batch, else
    /// the first batch with stock.
    /// </summary>
    public Product MoveStock(string code, decimal quantity, string warehouse, DateTime at, string narration,
        string documentType, string documentNumber, bool countsInStock = true, string batchNo = "")
    {
        var index = _products.FindIndex(p => p.Code == code);
        if (index < 0) throw new InvalidOperationException($"Item {code} is not in the catalog.");
        if (_products[index].IsServiceItem) return _products[index];
        var move = new StockMove(at, code, quantity, narration)
        {
            Warehouse = warehouse.Length > 0 ? warehouse : DefaultWarehouse,
            DocumentType = documentType,
            DocumentNumber = documentNumber,
        };
        StockMoves.Add(move);
        PersistStockMove(move);
        if (!countsInStock) return _products[index];
        _products[index] = _products[index] with { Stock = _products[index].Stock + quantity };
        if (_batches.TryGetValue(code, out var batches) && batches.Count > 0)
        {
            var b = batches.FindIndex(x => x.BatchNo == batchNo);
            if (b < 0) b = quantity < 0 ? Math.Max(0, batches.FindIndex(x => x.Stock > 0)) : 0;
            batches[b] = batches[b] with { Stock = batches[b].Stock + quantity };
        }
        PersistItem(_products[index]);
        return _products[index];
    }

    /// <summary>True when the item is picked by batch (Select Item With Batch opens when it is added).</summary>
    public bool IsBatchItem(Product product) => _batches.ContainsKey(product.Code);

    /// <summary>Item Batch Manager > Update Batch details: renames a batch and sets its expiry date.</summary>
    public void UpdateBatch(Product product, string batchNo, string newBatchNo, DateTime? expiry)
    {
        if (!_batches.TryGetValue(product.Code, out var list)) throw new InvalidOperationException($"{product.Name} is not sold by batch.");
        var index = list.FindIndex(b => b.BatchNo == batchNo);
        if (index < 0) throw new InvalidOperationException($"Batch {batchNo} was not found.");
        newBatchNo = newBatchNo.Trim();
        if (newBatchNo.Length == 0) throw new InvalidOperationException("Enter a batch number.");
        if (newBatchNo != batchNo && list.Any(b => b.BatchNo == newBatchNo))
            throw new InvalidOperationException($"{product.Name} already has a batch {newBatchNo}.");
        list[index] = list[index] with { BatchNo = newBatchNo, ExpiryDate = expiry };
        PersistItem(_products.First(p => p.Code == product.Code));
    }

    /// <summary>Item Batch Manager > Delete Item Batch Detail. The caller checks that no transaction used the batch.</summary>
    public void DeleteBatch(Product product, string batchNo)
    {
        if (!_batches.TryGetValue(product.Code, out var list) || list.RemoveAll(b => b.BatchNo == batchNo) == 0)
            throw new InvalidOperationException($"Batch {batchNo} was not found.");
        PersistItem(_products.First(p => p.Code == product.Code));
    }

    /// <summary>Batches of an item, or its one built-in batch for items not sold by batch.</summary>
    public IReadOnlyList<ProductBatch> BatchesOf(Product product) =>
        _batches.TryGetValue(product.Code, out var list)
            ? list
            : [new ProductBatch(product.BatchNo, product.ExpiryDate, product.Price, product.Mrp, product.Stock, product.Cost)];

    private static Product Item(string code, string barcode, string name, string unit, decimal price, decimal cost,
        decimal taxRate, decimal stock, string batch, int shelfLifeDays, decimal? mrp = null, string category = "General") =>
        new(code, barcode, name, unit, price, cost, taxRate, stock)
        {
            Mrp = mrp ?? price,
            BatchNo = batch,
            ExpiryDate = DateTime.Today.AddDays(shelfLifeDays),
            Category = category,
        };

    /// <summary>Matches a scanned barcode or an item code exactly.</summary>
    public Product? FindByBarcode(string text)
    {
        var key = text.Trim();
        return _products.FirstOrDefault(p =>
            p.Barcode.Equals(key, StringComparison.OrdinalIgnoreCase) ||
            p.Code.Equals(key, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// What a text in the Barcode box stands for, tried in the chosen order (tutorial D582). SmartPOS stores barcodes and batch
    /// numbers, so the other code types never match. A batch number that several items share picks none of them.
    /// </summary>
    public (Product? Product, ProductBatch? Batch, int SharedBy) Scan(string text, IReadOnlyList<string> order)
    {
        var key = text.Trim();
        foreach (var type in order)
        {
            if (type == "Barcode" && FindByBarcode(key) is { } item) return (item, null, 0);
            if (type != "BatchNumber" || key.Length == 0) continue;
            var found = _products.Select(p => (Item: p, Batch: BatchesOf(p).FirstOrDefault(b => b.BatchNo.Equals(key, StringComparison.OrdinalIgnoreCase))))
                .Where(x => x.Batch is not null).Take(100).ToList();
            if (found.Count == 1) return (found[0].Item, found[0].Batch, 0);
            if (found.Count > 1) return (null, null, found.Count);
        }
        return (null, null, 0);
    }

    /// <summary>
    /// A weighing scale label (General Settings > Application > Weighing Scale Barcode Sticker Settings, tutorial D391): prefix, item
    /// barcode, weight, check digit. It adds the item with that weight when the item is measured at sale and uses the weighing scale.
    /// Null when the text is not such a label (the barcode is then looked up as it is).
    /// </summary>
    public (Product Item, decimal Weight)? ScaleLabel(string text, AppSettings settings)
    {
        static int N(AppSettings s, string key) => int.TryParse(s.Get(key), out var n) ? n : 0;
        int prefixLen = N(settings, "gen.scale_prefix_len"), itemLen = N(settings, "gen.scale_item_len"),
            qtyLen = N(settings, "gen.scale_qty_len"), decimals = N(settings, "gen.scale_qty_decimals"), check = N(settings, "gen.scale_checksum");
        var key = text.Trim();
        if (itemLen == 0 || qtyLen == 0 || key.Length != prefixLen + itemLen + qtyLen + check || !key.All(char.IsLetterOrDigit)) return null;
        var itemKey = settings.Flag("gen.scale_includes_prefix") ? key[..(prefixLen + itemLen)] : key.Substring(prefixLen, itemLen);
        var digits = key.Substring(prefixLen + itemLen, qtyLen);
        if (FindByBarcode(itemKey) is not { } item || !item.Flags.HasFlag(ItemFlags.MeasuredAtSale) || !item.Flags.HasFlag(ItemFlags.WeighingScale)
            || !long.TryParse(digits, out var raw) || raw <= 0) return null;
        return (item, raw / (decimal)Math.Pow(10, decimals));
    }

    public Product? FindByCode(string code) =>
        _products.FirstOrDefault(p => p.Code.Equals(code.Trim(), StringComparison.OrdinalIgnoreCase));

    public IReadOnlyList<Product> All(bool inStockOnly = false) =>
        _products.Where(p => !inStockOnly || p.Stock > 0).OrderBy(p => p.Name).ToList();

    /// <summary>Items the billing screen offers: active and not marked Not For Sale (Set-Up > Items attributes).</summary>
    public IReadOnlyList<Product> ForSale() => _products.Where(p => p.IsSellable).OrderBy(p => p.Name).ToList();

    public IReadOnlyList<string> Categories() => _products.Select(p => p.Category).Distinct().Order().ToList();

    /// <summary>Every item, active or not, for Set-Up > Items: items added this session first (newest on top), then by name.</summary>
    public IReadOnlyList<Product> AllForManager() =>
        _products.OrderByDescending(p => p.CreatedOrder).ThenBy(p => p.Name, StringComparer.OrdinalIgnoreCase).ToList();

    public IReadOnlyList<string> Brands() => _products.Select(p => p.Brand).Where(b => b.Length > 0).Distinct().Order().ToList();
    public IReadOnlyList<string> ItemTypes() => _products.Select(p => p.ItemType).Where(t => t.Length > 0).Distinct().Order().ToList();

    /// <summary>Next item code, which is also the automatic barcode of a new item ("Define my own" unticked).</summary>
    public string NextCode()
    {
        var max = _products.Select(p => int.TryParse(p.Code.TrimStart('T'), out var n) ? n : 0).DefaultIfEmpty(0).Max();
        return $"T{max + 1:00000}";
    }

    /// <summary>Checks a new or edited item. Returns an error message, or null when the item can be saved.</summary>
    public string? Validate(Product item, Product? original)
    {
        if (item.Name.Trim().Length == 0) return "Item Name cannot be empty.";
        if (item.Barcode.Trim().Length == 0) return "Barcode cannot be empty.";
        bool Other(Product p) => original is null || p.Code != original.Code;
        if (_products.Any(p => Other(p) && p.Barcode.Equals(item.Barcode.Trim(), StringComparison.OrdinalIgnoreCase)))
            return $"Barcode {item.Barcode} is already used by another item.";
        if (_products.Any(p => Other(p) && p.Name.Equals(item.Name.Trim(), StringComparison.OrdinalIgnoreCase)))
            return $"An item named \"{item.Name.Trim()}\" already exists.";
        if (item.Price < 0 || item.Mrp < 0 || item.LastPurchasePrice < 0) return "Prices cannot be negative.";
        if (item.Mrp > 0 && item.Price > item.Mrp) return "Sales Price cannot be more than the MRP.";
        if (item.SalesUnitsPerPurchaseUnit <= 0) return "Sales units per purchase unit must be above 0.";
        return null;
    }

    /// <summary>Adds an item created in Set-Up > Items. It is sellable at once (billing reads the catalog).</summary>
    public Product Add(Product item, decimal openingStock, string? warehouse = null)
    {
        if (item.IsServiceItem) openingStock = 0;
        var added = item with { Stock = openingStock, CreatedOrder = ++_createdCount, Cost = item.LastPurchasePrice };
        _products.Add(added);
        if (openingStock != 0)
        {
            var opening = new StockMove(DateTime.Now, added.Code, openingStock, "OPENING STOCK")
            {
                Warehouse = string.IsNullOrWhiteSpace(warehouse) ? DefaultWarehouse : warehouse.Trim(), DocumentType = "OPENING STOCK", DocumentNumber = added.Code,
            };
            StockMoves.Add(opening);
            PersistStockMove(opening);
        }
        PersistItem(added);
        return added;
    }

    /// <summary>Replaces an item after Edit Item or Bulk Edit. Stock and code never change here.</summary>
    public Product Replace(Product original, Product edited)
    {
        var index = _products.FindIndex(p => p.Code == original.Code);
        if (index < 0) throw new InvalidOperationException($"Item {original.Code} is not in the catalog.");
        var updated = edited with { Code = original.Code, Stock = _products[index].Stock, CreatedOrder = _products[index].CreatedOrder };
        _products[index] = updated;
        PersistItem(updated);
        return updated;
    }

    /// <summary>Deletes an item. Not allowed once it has stock movements or appears on a document.</summary>
    public void Remove(Product item)
    {
        if (item.Stock != 0) throw new InvalidOperationException($"{item.Name} has stock {item.Stock:0.##}, so it cannot be deleted. Mark it inactive instead.");
        _products.RemoveAll(p => p.Code == item.Code);
        _batches.Remove(item.Code);
        PersistDelete(item.Code);
    }

    /// <summary>
    /// Receives stock on a GRN: adds the quantity (in sales units), records the purchase price and the new
    /// sales price / MRP, and writes the stock ledger line. Batch items get a new batch named after the GRN.
    /// </summary>
    public Product ReceiveStock(Product item, decimal salesQty, decimal purchasePrice, decimal salesPrice, decimal mrp,
        string grnNumber, DateTime at, string warehouse = "")
    {
        var index = _products.FindIndex(p => p.Code == item.Code);
        if (index < 0) throw new InvalidOperationException($"Item {item.Code} is not in the catalog.");
        var current = _products[index];
        var updated = current with
        {
            Stock = current.IsServiceItem ? current.Stock : current.Stock + salesQty,
            Cost = purchasePrice,
            LastPurchasePrice = purchasePrice,
            Price = salesPrice > 0 ? salesPrice : current.Price,
            Mrp = mrp > 0 ? mrp : current.Mrp,
        };
        _products[index] = updated;
        if (updated.IsServiceItem)
        {
            PersistItem(updated);
            return updated;
        }
        if (_batches.TryGetValue(item.Code, out var batches))
            batches.Add(new ProductBatch(grnNumber, null, updated.Price, updated.Mrp, salesQty, purchasePrice));
        var purchaseMove = new StockMove(at, item.Code, salesQty, $"PURCHASE based on {grnNumber}")
        {
            Warehouse = warehouse.Length > 0 ? warehouse : DefaultWarehouse, DocumentType = "PURCHASE", DocumentNumber = grnNumber,
        };
        StockMoves.Add(purchaseMove);
        PersistStockMove(purchaseMove);
        PersistItem(updated);
        return updated;
    }

    /// <summary>Takes back the stock of a deleted GRN.</summary>
    public void ReverseStock(string code, decimal salesQty, string grnNumber, DateTime at, string warehouse = "")
    {
        var index = _products.FindIndex(p => p.Code == code);
        if (index < 0 || _products[index].IsServiceItem) return;
        _products[index] = _products[index] with { Stock = _products[index].Stock - salesQty };
        if (_batches.TryGetValue(code, out var batches)) batches.RemoveAll(b => b.BatchNo == grnNumber);
        var reverseMove = new StockMove(at, code, -salesQty, $"PURCHASE DELETED {grnNumber}")
        {
            Warehouse = warehouse.Length > 0 ? warehouse : DefaultWarehouse, DocumentType = "PURCHASE DELETE", DocumentNumber = grnNumber,
        };
        StockMoves.Add(reverseMove);
        PersistStockMove(reverseMove);
        PersistItem(_products[index]);
    }

    public void AddCategory(ItemCategory category)
    {
        _categories.Add(category);
        PersistMasters();
    }

    /// <summary>Renames a category on its items too (Category Manager > Edit).</summary>
    public void RenameCategory(ItemCategory category, string oldName)
    {
        if (oldName == category.Name) return;
        for (var i = 0; i < _products.Count; i++)
            if (_products[i].Category == oldName) _products[i] = _products[i] with { Category = category.Name };
        PersistMasters();
        if (DatabaseSession.Current is not null)
        {
            foreach (var p in _products.Where(p => p.Category == category.Name))
                PersistItem(p);
        }
    }

    /// <summary>Deletes a category that no item uses.</summary>
    public void RemoveCategory(ItemCategory category)
    {
        if (_products.Any(p => p.Category == category.Name))
            throw new InvalidOperationException($"{category.Name} is used by items, so it cannot be deleted.");
        _categories.Remove(category);
        PersistMasters();
    }

    /// <summary>Snapshot of categories, units, taxes, items and batches for Phase 3 catalogue sync.</summary>
    public CatalogueSnapshot CaptureSnapshot()
    {
        var batches = new Dictionary<string, IReadOnlyList<ProductBatch>>(StringComparer.OrdinalIgnoreCase);
        foreach (var (code, list) in _batches)
            batches[code] = list.ToList();
        return new CatalogueSnapshot(
            _categories.ToList(),
            Units.ToList(),
            TaxCatalog.All.ToList(),
            _products.ToList(),
            batches);
    }

    /// <summary>Copies items, batches and the stock ledger; the returned action puts them back (a posting that failed).</summary>
    public Action CaptureForUndo()
    {
        var products = _products.ToList();
        var batches = _batches.ToDictionary(b => b.Key, b => b.Value.ToList());
        var moves = StockMoves.ToList();
        return () =>
        {
            _products.Clear();
            _products.AddRange(products);
            _batches.Clear();
            foreach (var (code, list) in batches) _batches[code] = list;
            StockMoves.Clear();
            StockMoves.AddRange(moves);
        };
    }

    /// <summary>Replaces the in-memory catalogue from the database (Phase 3 catalogue sync).</summary>
    public void ApplySnapshot(CatalogueSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        _products.Clear();
        _products.AddRange(snapshot.Products);
        _categories.Clear();
        _categories.AddRange(snapshot.Categories);
        Units.Clear();
        Units.AddRange(snapshot.Units);
        _batches.Clear();
        foreach (var (code, list) in snapshot.Batches)
            _batches[code] = list.ToList();
        _createdCount = _products.Count == 0 ? 0 : _products.Max(p => p.CreatedOrder);
        TaxCatalog.ReplaceAll(snapshot.Taxes);
    }

    /// <summary>Writes tax / category / unit masters after Tax Manager or Category Manager changes.</summary>
    public void PersistMasters()
    {
        var session = DatabaseSession.Current;
        if (session is null) return;
        try
        {
            session.Items.ReplaceMastersAsync(_categories.ToList(), Units.ToList(), TaxCatalog.All.ToList())
                .GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Could not save catalogue masters to the database.\n" + ex.Message, ex);
        }
    }

    private void PersistItem(Product item)
    {
        var session = DatabaseSession.Current;
        if (session is null) return;
        IReadOnlyList<ProductBatch>? batches = _batches.TryGetValue(item.Code, out var list) ? list.ToList() : null;
        try { session.Items.UpsertItemAsync(item, batches).GetAwaiter().GetResult(); }
        catch (Exception ex) { throw new InvalidOperationException("Could not save the item to the database.\n" + ex.Message, ex); }
    }

    private void PersistStockMove(StockMove move)
    {
        var session = DatabaseSession.Current;
        if (session is null) return;
        try { session.Stock.InsertMoveAsync(move).GetAwaiter().GetResult(); }
        catch (Exception ex) { throw new InvalidOperationException("Could not save the stock movement to the database.\n" + ex.Message, ex); }
    }

    private void PersistDelete(string itemCode)
    {
        var session = DatabaseSession.Current;
        if (session is null) return;
        try { session.Items.DeleteItemAsync(itemCode).GetAwaiter().GetResult(); }
        catch (Exception ex) { throw new InvalidOperationException("Could not delete the item from the database.\n" + ex.Message, ex); }
    }

    /// <summary>Billing's item search: sellable items only unless includeNotForSale (GRN and history screens look at every item).</summary>
    public IReadOnlyList<Product> Search(string query, bool inStockOnly = false, int max = 12, bool includeNotForSale = false,
        bool byBarcode = true, bool bySearchCode = true, bool nameStartsWith = false)
    {
        var q = query.Trim();
        if (q.Length == 0) return [];
        return _products
            .Where(p => !inStockOnly || p.Stock > 0)
            .Where(p => includeNotForSale || p.IsSellable)
            .Where(p => (nameStartsWith ? p.Name.StartsWith(q, StringComparison.OrdinalIgnoreCase) : p.Name.Contains(q, StringComparison.OrdinalIgnoreCase)) ||
                        (byBarcode && (p.Code.Contains(q, StringComparison.OrdinalIgnoreCase) || p.Barcode.Contains(q, StringComparison.OrdinalIgnoreCase))) ||
                        (bySearchCode && p.SearchCode.Length > 0 && p.SearchCode.Contains(q, StringComparison.OrdinalIgnoreCase)))
            .OrderBy(p => p.Name.StartsWith(q, StringComparison.OrdinalIgnoreCase) ? 0 : 1)
            .ThenBy(p => p.Name)
            .Take(max)
            .ToList();
    }

    /// <summary>
    /// The main screen's Search with Stock, by Settings > Invoice > Search with Stock Settings (tutorial D380): the
    /// fields looked in, barcode and search code whole when "Exact Match" is ticked, items without stock only with
    /// "Show Zero Item Stock". The boxes for user fields and item location have nothing to search here.
    /// </summary>
    public IReadOnlyList<Product> SearchWithStock(string query, AppSettings settings, int max = 12)
    {
        var q = query.Trim();
        if (q.Length == 0) return [];
        bool On(string key, bool unsaved = false) => settings.Get("inv.search_with." + key, unsaved.ToString()) == bool.TrueString;
        var (category, name, zero) = (On("category_x", true), On("name_x", true), On("show_zero_item_stock"));
        var (barcode, wholeBarcode, code, wholeCode) = (On("barcode_x", true), On("exact_match"), On("searchcode_x"), On("exact_match_x"));
        bool Has(string value, bool whole) => whole ? value.Equals(q, StringComparison.OrdinalIgnoreCase) : value.Contains(q, StringComparison.OrdinalIgnoreCase);

        return _products
            .Where(p => p.IsSellable && (zero || p.Stock > 0))
            .Where(p => (name && Has(p.Name, false)) || (category && Has(p.Category, false))
                || (barcode && (Has(p.Barcode, wholeBarcode) || Has(p.Code, wholeBarcode)))
                || (code && p.SearchCode.Length > 0 && Has(p.SearchCode, wholeCode)))
            .OrderBy(p => p.Name.StartsWith(q, StringComparison.OrdinalIgnoreCase) ? 0 : 1)
            .ThenBy(p => p.Name)
            .Take(max)
            .ToList();
    }

    /// <summary>Saves a new selling price and MRP for an item (the "Apply Change Permanently" option).</summary>
    public Product UpdatePrice(Product product, decimal price, decimal mrp)
    {
        var index = _products.FindIndex(p => p.Code == product.Code);
        if (index < 0) throw new InvalidOperationException($"Item {product.Code} is not in the catalog.");
        var updated = _products[index] with { Price = price, Mrp = mrp };
        _products[index] = updated;
        PersistItem(updated);
        return updated;
    }
}
