using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Infrastructure.Data.Repositories;

/// <summary>Purchase returns with their items and the GRNs they cleared (migration 0020).</summary>
public sealed class PurchaseReturnRepository(IDbConnectionFactory factory)
{
    private const string Series = "PurchaseReturn";

    public async Task<(IReadOnlyList<PurchaseReturn> Returns, int Next)> LoadAllAsync(ProductCatalog catalog,
        IReadOnlyList<Supplier> suppliers, CancellationToken cancellationToken = default)
    {
        await using var connection = await factory.CreateOpenConnectionAsync(cancellationToken).ConfigureAwait(false);
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = """
            SELECT ReturnNumber, GrnLineIndex, ItemCode, Quantity, FreeQuantity, UnitPriceBeforeTax, ItemDiscountPercent,
                   InvoiceDiscountPercent, TaxRate, TaxLabel
            FROM dbo.SupplierReturnItems ORDER BY ReturnNumber, LineIndex;
            SELECT ReturnNumber, GrnNumber, Amount FROM dbo.SupplierReturnAllocations ORDER BY ReturnNumber, GrnNumber;
            SELECT MAX(NextValue) FROM dbo.DocumentNumberSeries WHERE Series = @series;
            SELECT ReturnNumber, ReturnDate, BusinessLocationName, WarehouseName, GrnNumber, SupplierCode, InvoiceDiscountAmount,
                   GrnRoundOff, RoundOff, AdjustmentAmount, AdvanceAmount, OtherPendingCleared, CashRegisterName, Status, Creator, Note
            FROM dbo.SupplierReturns ORDER BY ReturnDate, ReturnNumber;
            """;
        SqlUtil.Add(cmd, "@series", Series);
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        await using var r = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);

        var items = new List<(string Number, PurchaseReturnLine Line)>();
        while (await r.ReadAsync(cancellationToken).ConfigureAwait(false))
        {
            var (code, unitPrice, taxRate) = (r.GetString(2), r.GetDecimal(5), r.GetDecimal(8));
            var product = catalog.FindByCode(code) ?? new Product(code, code, code, "Nos", unitPrice, 0, taxRate, 0);
            items.Add((r.GetString(0), new PurchaseReturnLine(new GrnLine(product, r.GetDecimal(3))
            {
                FreeQuantity = r.GetDecimal(4),
                TaxRate = taxRate,
                TaxLabel = r.IsDBNull(9) ? null : r.GetString(9),
                UnitPriceBeforeTax = unitPrice,
                ItemDiscountPercent = r.GetDecimal(6),
                InvoiceDiscountPercent = r.GetDecimal(7),
            }, r.GetInt32(1))));
        }
        var linesOf = items.ToLookup(i => i.Number, i => i.Line, StringComparer.OrdinalIgnoreCase);

        await r.NextResultAsync(cancellationToken).ConfigureAwait(false);
        var allocations = new List<(string Number, string Grn, decimal Amount)>();
        while (await r.ReadAsync(cancellationToken).ConfigureAwait(false))
            allocations.Add((r.GetString(0), r.GetString(1), r.GetDecimal(2)));
        var allocationsOf = allocations.ToLookup(a => a.Number, a => (a.Grn, a.Amount), StringComparer.OrdinalIgnoreCase);

        await r.NextResultAsync(cancellationToken).ConfigureAwait(false);
        var next = await r.ReadAsync(cancellationToken).ConfigureAwait(false) && !r.IsDBNull(0) ? Convert.ToInt64(r.GetValue(0)) : 1;

        await r.NextResultAsync(cancellationToken).ConfigureAwait(false);
        var returns = new List<PurchaseReturn>();
        while (await r.ReadAsync(cancellationToken).ConfigureAwait(false))
        {
            var number = r.GetString(0);
            var supplier = SqlUtil.Str(r, 5);
            var lines = linesOf[number].ToList();
            for (var i = 0; i < lines.Count; i++) lines[i].SerialNo = i + 1;
            returns.Add(new PurchaseReturn
            {
                Number = number, Date = r.GetDateTime(1), BusinessLocation = r.GetString(2), Warehouse = r.GetString(3),
                GrnNumber = r.GetString(4), Supplier = suppliers.FirstOrDefault(s => s.Code.Equals(supplier, StringComparison.OrdinalIgnoreCase)),
                Lines = lines, RoundOff = r.GetDecimal(8), Adjustment = r.GetDecimal(9), AdvanceAmount = r.GetDecimal(10),
                OtherPendingCleared = r.GetDecimal(11), CashRegister = r.GetString(12),
                Status = r.GetString(13) == nameof(PurchaseReturnStatus.Draft) ? PurchaseReturnStatus.Draft : PurchaseReturnStatus.Saved,
                Creator = r.GetString(14), Note = r.GetString(15), Allocations = allocationsOf[number].ToList(),
            }.WithShares(r.GetDecimal(6), r.GetDecimal(7)));
        }
        var used = returns.Select(x => TrailingNumber(x.Number)).DefaultIfEmpty(0).Max();
        return (returns, (int)Math.Max(next, used + 1L));
    }

    public async Task UpsertAsync(PurchaseReturn entry, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await DeleteRowsAsync(uow, entry.Number, cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, """
            INSERT INTO dbo.SupplierReturns
            (ReturnNumber, ReturnDate, BusinessLocationName, WarehouseName, GrnNumber, SupplierCode, InvoiceDiscountAmount, GrnRoundOff,
             RoundOff, AdjustmentAmount, AdvanceAmount, OtherPendingCleared, CashRegisterName, Status, Creator, Note)
            VALUES (@n,@date,@loc,@wh,@grn,@sup,@disc,@grnRound,@round,@adj,@adv,@other,@reg,@status,@creator,@note)
            """, cancellationToken,
            ("@n", entry.Number), ("@date", entry.Date), ("@loc", entry.BusinessLocation), ("@wh", entry.Warehouse),
            ("@grn", entry.GrnNumber), ("@sup", entry.Supplier?.Code), ("@disc", entry.InvoiceDiscountAmount),
            ("@grnRound", entry.GrnRoundOff), ("@round", entry.RoundOff), ("@adj", entry.Adjustment), ("@adv", entry.AdvanceAmount),
            ("@other", entry.OtherPendingCleared), ("@reg", entry.CashRegister), ("@status", entry.StatusText),
            ("@creator", entry.Creator), ("@note", entry.Note)).ConfigureAwait(false);
        for (var i = 0; i < entry.Lines.Count; i++)
        {
            var (line, item) = (entry.Lines[i], entry.Lines[i].Item);
            await ExecAsync(uow, """
                INSERT INTO dbo.SupplierReturnItems
                (ReturnNumber, LineIndex, GrnLineIndex, ItemCode, Quantity, FreeQuantity, UnitPriceBeforeTax, ItemDiscountPercent,
                 InvoiceDiscountPercent, TaxRate, TaxLabel)
                VALUES (@n,@i,@grnLine,@code,@qty,@free,@price,@idisc,@invdisc,@rate,@label)
                """, cancellationToken,
                ("@n", entry.Number), ("@i", i), ("@grnLine", line.GrnLineIndex), ("@code", item.Product.Code), ("@qty", item.Quantity),
                ("@free", item.FreeQuantity), ("@price", item.UnitPriceBeforeTax), ("@idisc", item.ItemDiscountPercent),
                ("@invdisc", item.InvoiceDiscountPercent), ("@rate", item.TaxRate), ("@label", item.TaxLabel)).ConfigureAwait(false);
        }
        foreach (var (grn, amount) in entry.Allocations)
            await ExecAsync(uow, "INSERT INTO dbo.SupplierReturnAllocations (ReturnNumber, GrnNumber, Amount) VALUES (@n,@grn,@amount)",
                cancellationToken, ("@n", entry.Number), ("@grn", grn), ("@amount", amount)).ConfigureAwait(false);
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task DeleteAsync(string number, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await DeleteRowsAsync(uow, number, cancellationToken).ConfigureAwait(false);
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task SyncSeriesAsync(string prefix, int next, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await DocumentNumberAllocator.SetNextAsync(uow, Series, prefix, next, factory.Options.CommandTimeoutSeconds, cancellationToken)
            .ConfigureAwait(false);
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    private Task DeleteRowsAsync(UnitOfWork uow, string number, CancellationToken cancellationToken) =>
        ExecAsync(uow, """
            DELETE FROM dbo.SupplierReturnAllocations WHERE ReturnNumber = @n;
            DELETE FROM dbo.SupplierReturnItems WHERE ReturnNumber = @n;
            DELETE FROM dbo.SupplierReturns WHERE ReturnNumber = @n;
            """, cancellationToken, ("@n", number));

    private async Task ExecAsync(UnitOfWork uow, string sql, CancellationToken cancellationToken, params (string Name, object? Value)[] values)
    {
        await using var cmd = uow.Connection.CreateCommand();
        cmd.Transaction = uow.Transaction;
        cmd.CommandText = sql;
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        foreach (var (name, value) in values) SqlUtil.Add(cmd, name, value);
        await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private static int TrailingNumber(string number) =>
        int.TryParse(number[(number.TrimEnd("0123456789".ToCharArray()).Length)..], out var n) ? n : 0;
}
