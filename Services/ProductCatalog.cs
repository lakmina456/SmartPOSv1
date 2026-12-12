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

    /// <summary>True when the item is picked by batch (Select Item With Batch opens when it is added).</summary>
    public bool IsBatchItem(Product product) => _batches.ContainsKey(product.Code);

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

    public Product? FindByCode(string code) =>
        _products.FirstOrDefault(p => p.Code.Equals(code.Trim(), StringComparison.OrdinalIgnoreCase));

    public IReadOnlyList<Product> All(bool inStockOnly = false) =>
        _products.Where(p => !inStockOnly || p.Stock > 0).OrderBy(p => p.Name).ToList();

    public IReadOnlyList<string> Categories() => _products.Select(p => p.Category).Distinct().Order().ToList();

    public IReadOnlyList<Product> Search(string query, bool inStockOnly = false, int max = 12)
    {
        var q = query.Trim();
        if (q.Length == 0) return [];
        return _products
            .Where(p => !inStockOnly || p.Stock > 0)
            .Where(p => p.Name.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                        p.Code.Contains(q, StringComparison.OrdinalIgnoreCase))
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
        return updated;
    }
}
