using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Infrastructure.Data.Repositories;

public interface ISalesReturnRepository
{
    Task<bool> HasAnyReturnsAsync(CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<SalesReturnRecord> Returns, int NextReturnNumber)> LoadAllAsync(
        ProductCatalog catalog,
        IReadOnlyList<SavedInvoice> invoices,
        IReadOnlyList<Customer> customers,
        CancellationToken cancellationToken = default);
    Task ReplaceAllAsync(IEnumerable<SalesReturnRecord> returns, CancellationToken cancellationToken = default);
    Task UpsertAsync(SalesReturnRecord record, CancellationToken cancellationToken = default);
    Task DeleteAsync(string returnNumber, CancellationToken cancellationToken = default);
    Task SyncReturnSeriesAsync(string prefix, int nextReturn, CancellationToken cancellationToken = default);
}

public sealed class SalesReturnRepository(IDbConnectionFactory factory) : ISalesReturnRepository
{
    public async Task<bool> HasAnyReturnsAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await factory.CreateOpenConnectionAsync(cancellationToken).ConfigureAwait(false);
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT CASE WHEN EXISTS (SELECT 1 FROM dbo.SalesReturns) THEN 1 ELSE 0 END";
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        return Convert.ToInt32(await cmd.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false)) == 1;
    }

    public async Task<(IReadOnlyList<SalesReturnRecord> Returns, int NextReturnNumber)> LoadAllAsync(
        ProductCatalog catalog,
        IReadOnlyList<SavedInvoice> invoices,
        IReadOnlyList<Customer> customers,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        await using var connection = await factory.CreateOpenConnectionAsync(cancellationToken).ConfigureAwait(false);

        var headers = new List<HeaderRow>();
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = """
                SELECT ReturnNumber, ReturnDate, InvoiceNumber, CustomerCode, CustomerName, CustomerEmail, CustomerMobile,
                       CashRegisterName, BusinessLocationName, WarehouseName, RefundMode, ReferenceNumber, SalesExecutive,
                       Notes, FreightCharge, PackingCharge, AdditionalTax, GiftCardNumber, ReturnAmount, PendingAdjusted,
                       BankAccountNumber, ChequeNumber, ChequeDate
                FROM dbo.SalesReturns ORDER BY ReturnDate, ReturnNumber
                """;
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                headers.Add(new HeaderRow(
                    SqlUtil.Str(reader, 0), reader.GetDateTime(1),
                    reader.IsDBNull(2) ? null : reader.GetString(2),
                    reader.IsDBNull(3) ? null : reader.GetString(3),
                    SqlUtil.Str(reader, 4), SqlUtil.Str(reader, 5), SqlUtil.Str(reader, 6),
                    SqlUtil.Str(reader, 7), SqlUtil.Str(reader, 8), SqlUtil.Str(reader, 9), SqlUtil.Str(reader, 10),
                    SqlUtil.Str(reader, 11), SqlUtil.Str(reader, 12),
                    reader.IsDBNull(13) ? "" : reader.GetString(13),
                    SqlUtil.Dec(reader, 14), SqlUtil.Dec(reader, 15), SqlUtil.Dec(reader, 16),
                    SqlUtil.Str(reader, 17), SqlUtil.Dec(reader, 18), SqlUtil.Dec(reader, 19),
                    SqlUtil.Str(reader, 20), SqlUtil.Str(reader, 21), reader.IsDBNull(22) ? null : reader.GetDateTime(22)));
            }
        }

        var linesByReturn = new Dictionary<string, List<LineRow>>(StringComparer.OrdinalIgnoreCase);
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = """
                SELECT ReturnNumber, LineIndex, SourceLineIndex, ItemCode, ItemName, Barcode, MeasuringUnit, Quantity,
                       UnitPrice, MRP, CatalogPrice, Discount, TaxRate, TaxRateOverride, BatchNumber, ExpiryDate, TaxName
                FROM dbo.SalesReturnItems ORDER BY ReturnNumber, LineIndex
                """;
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                var number = reader.GetString(0);
                if (!linesByReturn.TryGetValue(number, out var list))
                    linesByReturn[number] = list = [];
                list.Add(new LineRow(
                    SqlUtil.Int(reader, 1), SqlUtil.Int(reader, 2), SqlUtil.Str(reader, 3), SqlUtil.Str(reader, 4),
                    SqlUtil.Str(reader, 5), SqlUtil.Str(reader, 6), SqlUtil.Dec(reader, 7), SqlUtil.Dec(reader, 8),
                    SqlUtil.Dec(reader, 9), SqlUtil.Dec(reader, 10), SqlUtil.Dec(reader, 11), SqlUtil.Dec(reader, 12),
                    reader.IsDBNull(13) ? null : reader.GetDecimal(13),
                    SqlUtil.Str(reader, 14), SqlUtil.Date(reader, 15), SqlUtil.Str(reader, 16)));
            }
        }

        var invoiceByNumber = invoices.ToDictionary(i => i.Number, StringComparer.OrdinalIgnoreCase);
        var returns = new List<SalesReturnRecord>();
        foreach (var header in headers)
        {
            var lineRows = (linesByReturn.GetValueOrDefault(header.Number) ?? [])
                .OrderBy(l => l.LineIndex).ToList();
            var items = lineRows.Select(l => new ReturnedItem(ToLine(catalog, l), l.SourceLineIndex)).ToList();
            SavedInvoice? invoice = null;
            if (header.InvoiceNumber is { Length: > 0 } invNo)
                invoiceByNumber.TryGetValue(invNo, out invoice);

            Customer? customer = null;
            if (header.CustomerCode is { Length: > 0 } code)
                customer = customers.FirstOrDefault(c => c.Code.Equals(code, StringComparison.OrdinalIgnoreCase));
            if (customer is null && header.CustomerName.Length > 0)
                customer = customers.FirstOrDefault(c => c.Name.Equals(header.CustomerName, StringComparison.OrdinalIgnoreCase));

            returns.Add(new SalesReturnRecord
            {
                Number = header.Number,
                Date = header.ReturnDate,
                Invoice = invoice,
                Items = items,
                RefundMode = header.RefundMode,
                CashRegister = header.CashRegister,
                BusinessLocation = header.BusinessLocation,
                Warehouse = header.Warehouse,
                Customer = header.CustomerName,
                CustomerInfo = customer,
                CustomerEmail = header.CustomerEmail,
                CustomerMobile = header.CustomerMobile,
                ReferenceNumber = header.ReferenceNumber,
                SalesExecutive = header.SalesExecutive,
                Notes = header.Notes,
                FreightCharge = header.FreightCharge,
                PackingCharge = header.PackingCharge,
                AdditionalTax = header.AdditionalTax,
                GiftCardNumber = header.GiftCardNumber,
                PendingAdjusted = header.PendingAdjusted,
                BankAccountNumber = header.BankAccountNumber,
                ChequeNumber = header.ChequeNumber,
                ChequeDate = header.ChequeDate,
            });
        }

        var next = await ReadSeriesAsync(connection, cancellationToken).ConfigureAwait(false);
        // Never at or below a number in use: a save under a used number would replace that document.
        next = Math.Max(next, returns.Select(ParseTrailing).DefaultIfEmpty(0).Max() + 1);
        return (returns, (int)Math.Min(int.MaxValue, next));
    }

    public async Task ReplaceAllAsync(IEnumerable<SalesReturnRecord> returns, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.SalesReturnItems", cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.SalesReturns", cancellationToken).ConfigureAwait(false);
        foreach (var record in returns)
            await InsertAsync(uow, record, cancellationToken).ConfigureAwait(false);
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task UpsertAsync(SalesReturnRecord record, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await DeleteCoreAsync(uow, record.Number, cancellationToken).ConfigureAwait(false);
        await InsertAsync(uow, record, cancellationToken).ConfigureAwait(false);
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task DeleteAsync(string returnNumber, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await DeleteCoreAsync(uow, returnNumber, cancellationToken).ConfigureAwait(false);
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task SyncReturnSeriesAsync(string prefix, int nextReturn, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await DocumentNumberAllocator.SetNextAsync(uow, "SalesReturn", prefix, nextReturn, factory.Options.CommandTimeoutSeconds, cancellationToken)
            .ConfigureAwait(false);
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task InsertAsync(UnitOfWork uow, SalesReturnRecord record, CancellationToken cancellationToken)
    {
        await using (var cmd = uow.Connection.CreateCommand())
        {
            cmd.Transaction = uow.Transaction;
            cmd.CommandText = """
                INSERT INTO dbo.SalesReturns
                (ReturnNumber, ReturnDate, InvoiceNumber, CustomerCode, CustomerName, CustomerEmail, CustomerMobile,
                 CashRegisterName, BusinessLocationName, WarehouseName, RefundMode, ReferenceNumber, SalesExecutive,
                 Notes, FreightCharge, PackingCharge, AdditionalTax, GiftCardNumber, ReturnAmount, PendingAdjusted,
                 BankAccountNumber, ChequeNumber, ChequeDate)
                VALUES
                (@n,@d,@inv,@cc,@cn,@em,@mob,@cr,@bl,@wh,@mode,@ref,@se,@notes,@fr,@pk,@tax,@gc,@amt,@adj,@acc,@chq,@chqd)
                """;
            SqlUtil.Add(cmd, "@n", record.Number);
            SqlUtil.Add(cmd, "@d", record.Date);
            SqlUtil.Add(cmd, "@inv", record.Invoice?.Number ?? (record.ReferenceNumber.Length > 0 ? record.ReferenceNumber : null));
            SqlUtil.Add(cmd, "@cc", record.CustomerInfo?.Code);
            SqlUtil.Add(cmd, "@cn", record.Customer);
            SqlUtil.Add(cmd, "@em", record.CustomerEmail);
            SqlUtil.Add(cmd, "@mob", record.CustomerMobile);
            SqlUtil.Add(cmd, "@cr", record.CashRegister);
            SqlUtil.Add(cmd, "@bl", record.BusinessLocation);
            SqlUtil.Add(cmd, "@wh", record.Warehouse);
            SqlUtil.Add(cmd, "@mode", record.RefundMode);
            SqlUtil.Add(cmd, "@ref", record.ReferenceNumber);
            SqlUtil.Add(cmd, "@se", record.SalesExecutive);
            SqlUtil.Add(cmd, "@notes", string.IsNullOrEmpty(record.Notes) ? null : record.Notes);
            SqlUtil.Add(cmd, "@fr", record.FreightCharge);
            SqlUtil.Add(cmd, "@pk", record.PackingCharge);
            SqlUtil.Add(cmd, "@tax", record.AdditionalTax);
            SqlUtil.Add(cmd, "@gc", record.GiftCardNumber);
            SqlUtil.Add(cmd, "@amt", record.ReturnAmount);
            SqlUtil.Add(cmd, "@adj", record.PendingAdjusted);
            SqlUtil.Add(cmd, "@acc", record.BankAccountNumber);
            SqlUtil.Add(cmd, "@chq", record.ChequeNumber);
            SqlUtil.Add(cmd, "@chqd", record.ChequeDate);
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }

        for (var i = 0; i < record.Items.Count; i++)
        {
            var item = record.Items[i];
            var line = item.Line;
            await using var cmd = uow.Connection.CreateCommand();
            cmd.Transaction = uow.Transaction;
            cmd.CommandText = """
                INSERT INTO dbo.SalesReturnItems
                (ReturnNumber, LineIndex, SourceLineIndex, ItemCode, ItemName, Barcode, MeasuringUnit, Quantity,
                 UnitPrice, MRP, CatalogPrice, Discount, TaxRate, TaxRateOverride, BatchNumber, ExpiryDate, TaxName)
                VALUES
                (@n,@i,@src,@code,@name,@bc,@u,@qty,@up,@mrp,@cp,@d,@tr,@tro,@batch,@exp,@taxName)
                """;
            SqlUtil.Add(cmd, "@n", record.Number);
            SqlUtil.Add(cmd, "@i", i);
            SqlUtil.Add(cmd, "@src", item.SourceIndex);
            SqlUtil.Add(cmd, "@code", line.Product.Code);
            SqlUtil.Add(cmd, "@name", line.Product.Name);
            SqlUtil.Add(cmd, "@bc", line.Product.Barcode);
            SqlUtil.Add(cmd, "@u", line.Product.Unit);
            SqlUtil.Add(cmd, "@qty", line.Quantity);
            SqlUtil.Add(cmd, "@up", line.UnitPrice);
            SqlUtil.Add(cmd, "@mrp", line.Mrp);
            SqlUtil.Add(cmd, "@cp", line.CatalogPrice);
            SqlUtil.Add(cmd, "@d", line.Discount);
            SqlUtil.Add(cmd, "@tr", line.Product.TaxRate);
            SqlUtil.Add(cmd, "@tro", line.TaxRateOverride);
            SqlUtil.Add(cmd, "@taxName", line.TaxNameOverride ?? "");
            SqlUtil.Add(cmd, "@batch", line.BatchNo);
            SqlUtil.Add(cmd, "@exp", line.ExpiryDate);
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task DeleteCoreAsync(UnitOfWork uow, string returnNumber, CancellationToken cancellationToken)
    {
        await using var cmd = uow.Connection.CreateCommand();
        cmd.Transaction = uow.Transaction;
        cmd.CommandText = """
            DELETE FROM dbo.SalesReturnItems WHERE ReturnNumber = @n;
            DELETE FROM dbo.SalesReturns WHERE ReturnNumber = @n;
            """;
        SqlUtil.Add(cmd, "@n", returnNumber);
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private static InvoiceLine ToLine(ProductCatalog catalog, LineRow row)
    {
        var product = catalog.FindByCode(row.ItemCode)
                      ?? new Product(row.ItemCode, row.Barcode, row.ItemName, row.Unit, row.UnitPrice, 0, row.TaxRate, 0)
                      {
                          Mrp = row.Mrp,
                          BatchNo = row.BatchNumber,
                          ExpiryDate = row.ExpiryDate ?? DateTime.Today,
                      };
        return new InvoiceLine(product, row.Quantity)
        {
            UnitPrice = row.UnitPrice,
            Mrp = row.Mrp,
            Discount = row.Discount,
            CatalogPrice = row.CatalogPrice,
            TaxRateOverride = row.TaxRateOverride,
            TaxNameOverride = row.TaxName.Length == 0 ? null : row.TaxName,
            BatchNo = row.BatchNumber,
            ExpiryDate = row.ExpiryDate,
        };
    }

    private static async Task<long> ReadSeriesAsync(Microsoft.Data.SqlClient.SqlConnection connection, CancellationToken cancellationToken)
    {
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT MAX(NextValue) FROM dbo.DocumentNumberSeries WHERE Series = N'SalesReturn'";
        cmd.CommandTimeout = 60;
        var value = await cmd.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false);
        return value is null or DBNull ? 0 : Convert.ToInt64(value);
    }

    private async Task ExecAsync(UnitOfWork uow, string sql, CancellationToken cancellationToken)
    {
        await using var cmd = uow.Connection.CreateCommand();
        cmd.Transaction = uow.Transaction;
        cmd.CommandText = sql;
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private static int ParseTrailing(SalesReturnRecord record)
    {
        var digits = new string(record.Number.Reverse().TakeWhile(char.IsDigit).Reverse().ToArray());
        return int.TryParse(digits, out var n) ? n : 0;
    }

    private sealed record HeaderRow(
        string Number, DateTime ReturnDate, string? InvoiceNumber, string? CustomerCode, string CustomerName,
        string CustomerEmail, string CustomerMobile, string CashRegister, string BusinessLocation, string Warehouse,
        string RefundMode, string ReferenceNumber, string SalesExecutive, string Notes,
        decimal FreightCharge, decimal PackingCharge, decimal AdditionalTax, string GiftCardNumber, decimal ReturnAmount, decimal PendingAdjusted,
        string BankAccountNumber, string ChequeNumber, DateTime? ChequeDate);

    private sealed record LineRow(
        int LineIndex, int SourceLineIndex, string ItemCode, string ItemName, string Barcode, string Unit,
        decimal Quantity, decimal UnitPrice, decimal Mrp, decimal CatalogPrice, decimal Discount, decimal TaxRate,
        decimal? TaxRateOverride, string BatchNumber, DateTime? ExpiryDate, string TaxName);
}
