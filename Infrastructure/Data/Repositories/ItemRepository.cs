using Microsoft.Data.SqlClient;
using SmartPOSv1.Models;

namespace SmartPOSv1.Infrastructure.Data.Repositories;

public interface IItemRepository
{
    Task<bool> HasAnyItemsAsync(CancellationToken cancellationToken = default);
    Task<CatalogueSnapshot> LoadAllAsync(CancellationToken cancellationToken = default);
    Task ReplaceAllAsync(CatalogueSnapshot snapshot, CancellationToken cancellationToken = default);
    Task ReplaceMastersAsync(
        IReadOnlyList<ItemCategory> categories,
        IReadOnlyList<MeasuringUnit> units,
        IReadOnlyList<TaxDefinition> taxes,
        CancellationToken cancellationToken = default);
    Task UpsertItemAsync(Product item, IReadOnlyList<ProductBatch>? batches = null, CancellationToken cancellationToken = default);
    Task DeleteItemAsync(string itemCode, CancellationToken cancellationToken = default);
}

public sealed record CatalogueSnapshot(
    IReadOnlyList<ItemCategory> Categories,
    IReadOnlyList<MeasuringUnit> Units,
    IReadOnlyList<TaxDefinition> Taxes,
    IReadOnlyList<Product> Products,
    IReadOnlyDictionary<string, IReadOnlyList<ProductBatch>> Batches);

public sealed class ItemRepository(IDbConnectionFactory factory) : IItemRepository
{
    public async Task<bool> HasAnyItemsAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await factory.CreateOpenConnectionAsync(cancellationToken).ConfigureAwait(false);
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT CASE WHEN EXISTS (SELECT 1 FROM dbo.Items) THEN 1 ELSE 0 END";
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        return Convert.ToInt32(await cmd.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false)) == 1;
    }

    public async Task<CatalogueSnapshot> LoadAllAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await factory.CreateOpenConnectionAsync(cancellationToken).ConfigureAwait(false);

        var categories = new List<ItemCategory>();
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = "SELECT Name, Description, BarcodePrefix, NotForPortal, DisplayIndex FROM dbo.Categories ORDER BY DisplayIndex, Name";
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                categories.Add(new ItemCategory
                {
                    Name = reader.GetString(0),
                    Description = SqlUtil.Str(reader, 1),
                    BarcodePrefix = SqlUtil.Str(reader, 2),
                    NotForPortal = SqlUtil.Bit(reader, 3),
                    DisplayIndex = SqlUtil.Int(reader, 4),
                });
            }
        }

        var units = new List<MeasuringUnit>();
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = "SELECT Name, Description, DecimalPlaces FROM dbo.MeasuringUnits ORDER BY Name";
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                units.Add(new MeasuringUnit(reader.GetString(0), SqlUtil.Str(reader, 1), SqlUtil.Int(reader, 2)));
        }

        var partsByStructure = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = "SELECT StructureName, PartName FROM dbo.TaxStructureElements ORDER BY StructureName, SortOrder, PartName";
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                var structure = reader.GetString(0);
                if (!partsByStructure.TryGetValue(structure, out var list))
                    partsByStructure[structure] = list = [];
                list.Add(reader.GetString(1));
            }
        }

        var taxes = new List<TaxDefinition>();
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = "SELECT Name, [Percent], IsStructure, InState FROM dbo.TaxDefinitions ORDER BY Name";
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                var name = reader.GetString(0);
                var parts = partsByStructure.TryGetValue(name, out var p) ? (IReadOnlyList<string>)p : Array.Empty<string>();
                taxes.Add(new TaxDefinition(name, SqlUtil.Dec(reader, 1), SqlUtil.Bit(reader, 2), SqlUtil.Int(reader, 3), parts));
            }
        }

        var products = new List<Product>();
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = """
                SELECT ItemCode, Barcode, Name, SalesMeasuringUnit, SalesPrice, PurchasePrice, SalesTaxRate, Stock,
                       MRP, BatchNumber, ExpiryDate, CategoryName, HasPicture, PictureFile, SearchCode, Brand, ItemType,
                       ItemGroupName, NameInRegionalLanguage, HSNSAC, KeyWords, AccessoriesKeyword, Description, DescriptionHTML,
                       PreferredSupplierName, DisplayIndex, LowWaterMark, MaxQtyInEshop, PurchaseTaxRate, IsPriceIncludesTax,
                       PurchaseMeasuringUnit, ConversionFactor, LastPurchasePrice, ItemFlags, CreatedOrder, SalesTaxName, PurchaseTaxName, BaseName
                FROM dbo.Items ORDER BY CreatedOrder DESC, Name
                """;
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                products.Add(new Product(
                    SqlUtil.Str(reader, 0),
                    SqlUtil.Str(reader, 1),
                    SqlUtil.Str(reader, 2),
                    SqlUtil.Str(reader, 3),
                    SqlUtil.Dec(reader, 4),
                    SqlUtil.Dec(reader, 5),
                    SqlUtil.Dec(reader, 6),
                    SqlUtil.Dec(reader, 7))
                {
                    Mrp = SqlUtil.Dec(reader, 8),
                    BatchNo = SqlUtil.Str(reader, 9),
                    ExpiryDate = SqlUtil.Date(reader, 10),
                    Category = SqlUtil.Str(reader, 11),
                    HasPicture = SqlUtil.Bit(reader, 12),
                    PictureFile = reader.IsDBNull(13) ? null : reader.GetString(13),
                    SearchCode = SqlUtil.Str(reader, 14),
                    Brand = SqlUtil.Str(reader, 15),
                    ItemType = SqlUtil.Str(reader, 16),
                    GroupName = SqlUtil.Str(reader, 17),
                    RegionalName = SqlUtil.Str(reader, 18),
                    Hsn = SqlUtil.Str(reader, 19),
                    Keywords = reader.IsDBNull(20) ? "" : reader.GetString(20),
                    AccessoriesKeywords = reader.IsDBNull(21) ? "" : reader.GetString(21),
                    Description = reader.IsDBNull(22) ? "" : reader.GetString(22),
                    WebsiteDescription = reader.IsDBNull(23) ? "" : reader.GetString(23),
                    PreferredSupplier = SqlUtil.Str(reader, 24),
                    DisplayIndex = SqlUtil.Int(reader, 25),
                    ReorderLevel = SqlUtil.Dec(reader, 26),
                    MaxEshopQty = SqlUtil.Dec(reader, 27),
                    PurchaseTaxRate = SqlUtil.Dec(reader, 28),
                    PriceIncludesTax = SqlUtil.Bit(reader, 29),
                    PurchaseUnit = SqlUtil.Str(reader, 30),
                    SalesUnitsPerPurchaseUnit = SqlUtil.Dec(reader, 31),
                    LastPurchasePrice = SqlUtil.Dec(reader, 32),
                    Flags = (ItemFlags)SqlUtil.Int(reader, 33),
                    CreatedOrder = SqlUtil.Int(reader, 34),
                    SalesTaxLabel = reader.IsDBNull(35) ? null : reader.GetString(35),
                    PurchaseTaxLabel = reader.IsDBNull(36) ? null : reader.GetString(36),
                    BaseName = SqlUtil.Str(reader, 37),
                });
            }
        }

        var batches = new Dictionary<string, IReadOnlyList<ProductBatch>>(StringComparer.OrdinalIgnoreCase);
        var batchLists = new Dictionary<string, List<ProductBatch>>(StringComparer.OrdinalIgnoreCase);
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = """
                SELECT ItemCode, BatchNumber, ExpiryDate, SalesPrice, MRP, Stock, PurchasePrice
                FROM dbo.ItemBatchs ORDER BY ItemCode, BatchNumber
                """;
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                var code = reader.GetString(0);
                if (!batchLists.TryGetValue(code, out var list))
                    batchLists[code] = list = [];
                list.Add(new ProductBatch(
                    SqlUtil.Str(reader, 1),
                    SqlUtil.Date(reader, 2),
                    SqlUtil.Dec(reader, 3),
                    SqlUtil.Dec(reader, 4),
                    SqlUtil.Dec(reader, 5),
                    SqlUtil.Dec(reader, 6)));
            }
        }
        foreach (var (code, list) in batchLists)
            batches[code] = list;

        return new CatalogueSnapshot(categories, units, taxes, products, batches);
    }

    public async Task ReplaceAllAsync(CatalogueSnapshot snapshot, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.ItemBatchs", cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.Items", cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.TaxStructureElements", cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.TaxDefinitions", cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.MeasuringUnits", cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.Categories", cancellationToken).ConfigureAwait(false);

        var catOrder = 0;
        foreach (var c in snapshot.Categories)
        {
            await using var cmd = uow.Connection.CreateCommand();
            cmd.Transaction = uow.Transaction;
            cmd.CommandText = """
                INSERT INTO dbo.Categories (Name, Description, BarcodePrefix, NotForPortal, DisplayIndex)
                VALUES (@n,@d,@p,@np,@i)
                """;
            SqlUtil.Add(cmd, "@n", c.Name);
            SqlUtil.Add(cmd, "@d", c.Description);
            SqlUtil.Add(cmd, "@p", c.BarcodePrefix);
            SqlUtil.Add(cmd, "@np", c.NotForPortal);
            SqlUtil.Add(cmd, "@i", c.DisplayIndex != 0 ? c.DisplayIndex : catOrder++);
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }

        foreach (var u in snapshot.Units)
        {
            await using var cmd = uow.Connection.CreateCommand();
            cmd.Transaction = uow.Transaction;
            cmd.CommandText = "INSERT INTO dbo.MeasuringUnits (Name, Description, DecimalPlaces) VALUES (@n,@d,@p)";
            SqlUtil.Add(cmd, "@n", u.Name);
            SqlUtil.Add(cmd, "@d", u.Description);
            SqlUtil.Add(cmd, "@p", u.DecimalPlaces);
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }

        foreach (var t in snapshot.Taxes)
        {
            await using var cmd = uow.Connection.CreateCommand();
            cmd.Transaction = uow.Transaction;
            cmd.CommandText = "INSERT INTO dbo.TaxDefinitions (Name, [Percent], IsStructure, InState) VALUES (@n,@p,@s,@i)";
            SqlUtil.Add(cmd, "@n", t.Name);
            SqlUtil.Add(cmd, "@p", t.Percent);
            SqlUtil.Add(cmd, "@s", t.IsStructure);
            SqlUtil.Add(cmd, "@i", t.InState);
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);

            var order = 0;
            foreach (var part in t.Parts)
            {
                await using var partCmd = uow.Connection.CreateCommand();
                partCmd.Transaction = uow.Transaction;
                partCmd.CommandText = "INSERT INTO dbo.TaxStructureElements (StructureName, PartName, SortOrder) VALUES (@s,@p,@o)";
                SqlUtil.Add(partCmd, "@s", t.Name);
                SqlUtil.Add(partCmd, "@p", part);
                SqlUtil.Add(partCmd, "@o", order++);
                partCmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
                await partCmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
            }
        }

        foreach (var item in snapshot.Products)
        {
            await InsertItemAsync(uow, item, cancellationToken).ConfigureAwait(false);
            if (snapshot.Batches.TryGetValue(item.Code, out var itemBatches))
            {
                foreach (var batch in itemBatches)
                    await InsertBatchAsync(uow, item.Code, batch, cancellationToken).ConfigureAwait(false);
            }
        }

        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task ReplaceMastersAsync(
        IReadOnlyList<ItemCategory> categories,
        IReadOnlyList<MeasuringUnit> units,
        IReadOnlyList<TaxDefinition> taxes,
        CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.TaxStructureElements", cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.TaxDefinitions", cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.MeasuringUnits", cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.Categories", cancellationToken).ConfigureAwait(false);

        var catOrder = 0;
        foreach (var c in categories)
        {
            await using var cmd = uow.Connection.CreateCommand();
            cmd.Transaction = uow.Transaction;
            cmd.CommandText = """
                INSERT INTO dbo.Categories (Name, Description, BarcodePrefix, NotForPortal, DisplayIndex)
                VALUES (@n,@d,@p,@np,@i)
                """;
            SqlUtil.Add(cmd, "@n", c.Name);
            SqlUtil.Add(cmd, "@d", c.Description);
            SqlUtil.Add(cmd, "@p", c.BarcodePrefix);
            SqlUtil.Add(cmd, "@np", c.NotForPortal);
            SqlUtil.Add(cmd, "@i", c.DisplayIndex != 0 ? c.DisplayIndex : catOrder++);
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }

        foreach (var u in units)
        {
            await using var cmd = uow.Connection.CreateCommand();
            cmd.Transaction = uow.Transaction;
            cmd.CommandText = "INSERT INTO dbo.MeasuringUnits (Name, Description, DecimalPlaces) VALUES (@n,@d,@p)";
            SqlUtil.Add(cmd, "@n", u.Name);
            SqlUtil.Add(cmd, "@d", u.Description);
            SqlUtil.Add(cmd, "@p", u.DecimalPlaces);
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }

        foreach (var t in taxes)
        {
            await using var cmd = uow.Connection.CreateCommand();
            cmd.Transaction = uow.Transaction;
            cmd.CommandText = "INSERT INTO dbo.TaxDefinitions (Name, [Percent], IsStructure, InState) VALUES (@n,@p,@s,@i)";
            SqlUtil.Add(cmd, "@n", t.Name);
            SqlUtil.Add(cmd, "@p", t.Percent);
            SqlUtil.Add(cmd, "@s", t.IsStructure);
            SqlUtil.Add(cmd, "@i", t.InState);
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);

            var order = 0;
            foreach (var part in t.Parts)
            {
                await using var partCmd = uow.Connection.CreateCommand();
                partCmd.Transaction = uow.Transaction;
                partCmd.CommandText = "INSERT INTO dbo.TaxStructureElements (StructureName, PartName, SortOrder) VALUES (@s,@p,@o)";
                SqlUtil.Add(partCmd, "@s", t.Name);
                SqlUtil.Add(partCmd, "@p", part);
                SqlUtil.Add(partCmd, "@o", order++);
                partCmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
                await partCmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
            }
        }

        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task UpsertItemAsync(Product item, IReadOnlyList<ProductBatch>? batches = null, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await using (var del = uow.Connection.CreateCommand())
        {
            del.Transaction = uow.Transaction;
            del.CommandText = "DELETE FROM dbo.ItemBatchs WHERE ItemCode = @c; DELETE FROM dbo.Items WHERE ItemCode = @c";
            SqlUtil.Add(del, "@c", item.Code);
            del.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await del.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }
        await InsertItemAsync(uow, item, cancellationToken).ConfigureAwait(false);
        if (batches is not null)
        {
            foreach (var batch in batches)
                await InsertBatchAsync(uow, item.Code, batch, cancellationToken).ConfigureAwait(false);
        }
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task DeleteItemAsync(string itemCode, CancellationToken cancellationToken = default)
    {
        await using var connection = await factory.CreateOpenConnectionAsync(cancellationToken).ConfigureAwait(false);
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = "DELETE FROM dbo.ItemBatchs WHERE ItemCode = @c; DELETE FROM dbo.Items WHERE ItemCode = @c";
        SqlUtil.Add(cmd, "@c", itemCode);
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task InsertItemAsync(UnitOfWork uow, Product p, CancellationToken cancellationToken)
    {
        await using var cmd = uow.Connection.CreateCommand();
        cmd.Transaction = uow.Transaction;
        cmd.CommandText = """
            INSERT INTO dbo.Items
            (ItemCode, Barcode, Name, SearchCode, SalesMeasuringUnit, PurchaseMeasuringUnit, ConversionFactor, CategoryName,
             Brand, ItemType, ItemGroupName, NameInRegionalLanguage, HSNSAC, KeyWords, AccessoriesKeyword, Description, DescriptionHTML,
             PreferredSupplierName, DisplayIndex, CreatedOrder, SalesPrice, MRP, PurchasePrice, LastPurchasePrice, Stock,
             LowWaterMark, MaxQtyInEshop, SalesTaxRate, PurchaseTaxRate, SalesTaxName, PurchaseTaxName, IsPriceIncludesTax,
             BatchNumber, ExpiryDate, HasPicture, PictureFile, ItemFlags, HasManualBatch, BaseName)
            VALUES
            (@code,@bc,@name,@sc,@smu,@pmu,@cf,@cat,@brand,@type,@grp,@reg,@hsn,@kw,@ak,@desc,@html,@sup,@di,@co,
             @price,@mrp,@cost,@lpp,@stock,@low,@max,@str,@ptr,@stn,@ptn,@inc,@batch,@exp,@pic,@pfile,@flags,@hman,@base)
            """;
        SqlUtil.Add(cmd, "@code", p.Code);
        SqlUtil.Add(cmd, "@bc", p.Barcode);
        SqlUtil.Add(cmd, "@name", p.Name);
        SqlUtil.Add(cmd, "@base", p.BaseName);
        SqlUtil.Add(cmd, "@sc", p.SearchCode);
        SqlUtil.Add(cmd, "@smu", p.Unit);
        SqlUtil.Add(cmd, "@pmu", p.PurchaseUnit);
        SqlUtil.Add(cmd, "@cf", p.SalesUnitsPerPurchaseUnit);
        SqlUtil.Add(cmd, "@cat", p.Category);
        SqlUtil.Add(cmd, "@brand", p.Brand);
        SqlUtil.Add(cmd, "@type", p.ItemType);
        SqlUtil.Add(cmd, "@grp", p.GroupName);
        SqlUtil.Add(cmd, "@reg", p.RegionalName);
        SqlUtil.Add(cmd, "@hsn", p.Hsn);
        SqlUtil.Add(cmd, "@kw", string.IsNullOrEmpty(p.Keywords) ? null : p.Keywords);
        SqlUtil.Add(cmd, "@ak", string.IsNullOrEmpty(p.AccessoriesKeywords) ? null : p.AccessoriesKeywords);
        SqlUtil.Add(cmd, "@desc", string.IsNullOrEmpty(p.Description) ? null : p.Description);
        SqlUtil.Add(cmd, "@html", string.IsNullOrEmpty(p.WebsiteDescription) ? null : p.WebsiteDescription);
        SqlUtil.Add(cmd, "@sup", p.PreferredSupplier);
        SqlUtil.Add(cmd, "@di", p.DisplayIndex);
        SqlUtil.Add(cmd, "@co", p.CreatedOrder);
        SqlUtil.Add(cmd, "@price", p.Price);
        SqlUtil.Add(cmd, "@mrp", p.Mrp);
        SqlUtil.Add(cmd, "@cost", p.Cost);
        SqlUtil.Add(cmd, "@lpp", p.LastPurchasePrice);
        SqlUtil.Add(cmd, "@stock", p.Stock);
        SqlUtil.Add(cmd, "@low", p.ReorderLevel);
        SqlUtil.Add(cmd, "@max", p.MaxEshopQty);
        SqlUtil.Add(cmd, "@str", p.TaxRate);
        SqlUtil.Add(cmd, "@ptr", p.PurchaseTaxRate);
        SqlUtil.Add(cmd, "@stn", p.SalesTaxLabel);
        SqlUtil.Add(cmd, "@ptn", p.PurchaseTaxLabel);
        SqlUtil.Add(cmd, "@inc", p.PriceIncludesTax);
        SqlUtil.Add(cmd, "@batch", p.BatchNo);
        SqlUtil.Add(cmd, "@exp", p.ExpiryDate);
        SqlUtil.Add(cmd, "@pic", p.HasPicture);
        SqlUtil.Add(cmd, "@pfile", p.PictureFile);
        SqlUtil.Add(cmd, "@flags", (int)p.Flags);
        SqlUtil.Add(cmd, "@hman", p.Flags.HasFlag(ItemFlags.HasManualBatch) || p.Flags.HasFlag(ItemFlags.HasAutoBatch));
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task InsertBatchAsync(UnitOfWork uow, string itemCode, ProductBatch batch, CancellationToken cancellationToken)
    {
        await using var cmd = uow.Connection.CreateCommand();
        cmd.Transaction = uow.Transaction;
        cmd.CommandText = """
            INSERT INTO dbo.ItemBatchs (ItemCode, BatchNumber, ExpiryDate, SalesPrice, MRP, Stock, PurchasePrice)
            VALUES (@c,@b,@e,@sp,@mrp,@st,@pp)
            """;
        SqlUtil.Add(cmd, "@c", itemCode);
        SqlUtil.Add(cmd, "@b", batch.BatchNo);
        SqlUtil.Add(cmd, "@e", batch.ExpiryDate);
        SqlUtil.Add(cmd, "@sp", batch.SalesPrice);
        SqlUtil.Add(cmd, "@mrp", batch.Mrp);
        SqlUtil.Add(cmd, "@st", batch.Stock);
        SqlUtil.Add(cmd, "@pp", batch.PurchasePrice);
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task ExecAsync(UnitOfWork uow, string sql, CancellationToken cancellationToken)
    {
        await using var cmd = uow.Connection.CreateCommand();
        cmd.Transaction = uow.Transaction;
        cmd.CommandText = sql;
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }
}
