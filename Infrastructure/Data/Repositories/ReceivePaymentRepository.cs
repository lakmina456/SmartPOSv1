using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Infrastructure.Data.Repositories;

public interface IReceivePaymentRepository
{
    Task<bool> HasAnyReceiptsAsync(CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<CustomerReceipt> Receipts, int NextReceipt)> LoadAllAsync(
        IReadOnlyList<Customer> customers,
        IReadOnlyList<SavedInvoice> invoices,
        IReadOnlyList<BusinessLocation> locations,
        CancellationToken cancellationToken = default);

    Task ReplaceAllAsync(IEnumerable<CustomerReceipt> receipts, CancellationToken cancellationToken = default);
    Task UpsertAsync(CustomerReceipt receipt, CancellationToken cancellationToken = default);
    Task DeleteAsync(string receiptNumber, CancellationToken cancellationToken = default);
    Task SyncReceiptSeriesAsync(string prefix, int nextReceipt, CancellationToken cancellationToken = default);
}

public sealed class ReceivePaymentRepository(IDbConnectionFactory factory) : IReceivePaymentRepository
{
    public async Task<bool> HasAnyReceiptsAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await factory.CreateOpenConnectionAsync(cancellationToken).ConfigureAwait(false);
        await using var cmd = connection.CreateCommand();
        // Seed has no receipts — treat a written series row as "already synced" so empty DBs do not re-push forever.
        cmd.CommandText = """
            SELECT CASE WHEN EXISTS (SELECT 1 FROM dbo.ReceivedPayments)
                OR EXISTS (SELECT 1 FROM dbo.DocumentNumberSeries WHERE Series = N'ReceivedPayment')
                THEN 1 ELSE 0 END
            """;
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        return Convert.ToInt32(await cmd.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false)) == 1;
    }

    public async Task<(IReadOnlyList<CustomerReceipt> Receipts, int NextReceipt)> LoadAllAsync(
        IReadOnlyList<Customer> customers,
        IReadOnlyList<SavedInvoice> invoices,
        IReadOnlyList<BusinessLocation> locations,
        CancellationToken cancellationToken = default)
    {
        await using var connection = await factory.CreateOpenConnectionAsync(cancellationToken).ConfigureAwait(false);

        var headers = new List<HeaderRow>();
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = """
                SELECT ReceiptNumber, ReceiptDate, CustomerCode, CashRegisterName, BusinessLocationName,
                       Returnable, ReturnableAsAdvance, Note, CanceledAt
                FROM dbo.ReceivedPayments ORDER BY ReceiptDate, ReceiptNumber
                """;
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                headers.Add(new HeaderRow(
                    SqlUtil.Str(reader, 0), reader.GetDateTime(1), SqlUtil.Str(reader, 2),
                    SqlUtil.Str(reader, 3), SqlUtil.Str(reader, 4), SqlUtil.Dec(reader, 5),
                    SqlUtil.Bit(reader, 6), reader.IsDBNull(7) ? "" : reader.GetString(7),
                    SqlUtil.Date(reader, 8)));
            }
        }

        var tendersByReceipt = new Dictionary<string, List<TenderRow>>(StringComparer.OrdinalIgnoreCase);
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = """
                SELECT ReceiptNumber, TenderIndex, PaidAt, Amount, Mode, BankName, ChequeNumber, GiftCardNumber,
                       Narration, CardHolderName, ApprovalNumber, InRegister
                FROM dbo.ReceivedPaymentTenders ORDER BY ReceiptNumber, TenderIndex
                """;
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                var number = reader.GetString(0);
                if (!tendersByReceipt.TryGetValue(number, out var list))
                    tendersByReceipt[number] = list = [];
                list.Add(new TenderRow(
                    SqlUtil.Int(reader, 1), reader.GetDateTime(2), SqlUtil.Dec(reader, 3), SqlUtil.Str(reader, 4),
                    SqlUtil.Str(reader, 5), SqlUtil.Str(reader, 6), SqlUtil.Str(reader, 7), SqlUtil.Str(reader, 8),
                    SqlUtil.Str(reader, 9), SqlUtil.Str(reader, 10), SqlUtil.Bit(reader, 11)));
            }
        }

        var allocByReceipt = new Dictionary<string, List<(string Invoice, decimal Amount)>>(StringComparer.OrdinalIgnoreCase);
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = """
                SELECT ReceiptNumber, InvoiceNumber, Amount
                FROM dbo.ReceivedPaymentAllocations ORDER BY ReceiptNumber, InvoiceNumber
                """;
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                var number = reader.GetString(0);
                if (!allocByReceipt.TryGetValue(number, out var list))
                    allocByReceipt[number] = list = [];
                list.Add((reader.GetString(1), reader.GetDecimal(2)));
            }
        }

        var invoiceByNumber = invoices.ToDictionary(i => i.Number, StringComparer.OrdinalIgnoreCase);
        var allRegisters = locations.SelectMany(l => l.Registers).ToList();
        var receipts = new List<CustomerReceipt>();
        foreach (var header in headers)
        {
            var customer = customers.FirstOrDefault(c => c.Code.Equals(header.CustomerCode, StringComparison.OrdinalIgnoreCase))
                           ?? new Customer { Code = header.CustomerCode, Name = header.CustomerCode };
            var register = allRegisters.FirstOrDefault(r => r.Name.Equals(header.CashRegisterName, StringComparison.OrdinalIgnoreCase))
                           ?? locations.FirstOrDefault(l => l.ShopName.Equals(header.BusinessLocationName, StringComparison.OrdinalIgnoreCase))?.Registers.FirstOrDefault()
                           ?? allRegisters.FirstOrDefault()
                           ?? throw new InvalidOperationException("No cash register is available to load receive payments.");

            var tenders = (tendersByReceipt.GetValueOrDefault(header.Number) ?? [])
                .OrderBy(t => t.TenderIndex)
                .Select(t => new InvoicePayment(t.PaidAt, t.Amount, t.Mode)
                {
                    BankName = t.BankName,
                    ChequeNumber = t.ChequeNumber,
                    GiftCardNumber = t.GiftCardNumber,
                    Narration = t.Narration,
                    CardHolderName = t.CardHolderName,
                    ApprovalNumber = t.ApprovalNumber,
                    ReceiptNumber = header.Number,
                    InRegister = t.InRegister,
                })
                .ToList();

            var allocations = new List<(SavedInvoice Invoice, decimal Amount)>();
            foreach (var (invoiceNumber, amount) in allocByReceipt.GetValueOrDefault(header.Number) ?? [])
            {
                if (invoiceByNumber.TryGetValue(invoiceNumber, out var invoice))
                    allocations.Add((invoice, amount));
            }

            var receipt = new CustomerReceipt(
                header.Number, header.ReceiptDate, customer, register, tenders, allocations,
                header.Returnable, header.ReturnableAsAdvance, header.Note)
            {
                CanceledAt = header.CanceledAt,
            };
            receipts.Add(receipt);
        }

        var next = await ReadSeriesAsync(connection, cancellationToken).ConfigureAwait(false);
        // Never at or below a number in use: a save under a used number would replace that document.
        next = Math.Max(next, receipts.Select(ParseTrailing).DefaultIfEmpty(0).Max() + 1);
        return (receipts, (int)Math.Min(int.MaxValue, next));
    }

    public async Task ReplaceAllAsync(IEnumerable<CustomerReceipt> receipts, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.ReceivedPaymentAllocations", cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.ReceivedPaymentTenders", cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.ReceivedPayments", cancellationToken).ConfigureAwait(false);
        foreach (var receipt in receipts)
            await InsertAsync(uow, receipt, cancellationToken).ConfigureAwait(false);
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task UpsertAsync(CustomerReceipt receipt, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await DeleteCoreAsync(uow, receipt.Number, cancellationToken).ConfigureAwait(false);
        await InsertAsync(uow, receipt, cancellationToken).ConfigureAwait(false);
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task DeleteAsync(string receiptNumber, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await DeleteCoreAsync(uow, receiptNumber, cancellationToken).ConfigureAwait(false);
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task SyncReceiptSeriesAsync(string prefix, int nextReceipt, CancellationToken cancellationToken = default)
    {
        await using var connection = await factory.CreateOpenConnectionAsync(cancellationToken).ConfigureAwait(false);
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = """
            IF EXISTS (SELECT 1 FROM dbo.DocumentNumberSeries WHERE Series = N'ReceivedPayment' AND Prefix = @p)
                UPDATE dbo.DocumentNumberSeries SET NextValue = @n, ModificationDate = SYSUTCDATETIME()
                WHERE Series = N'ReceivedPayment' AND Prefix = @p;
            ELSE
                INSERT INTO dbo.DocumentNumberSeries (Series, Prefix, NextValue) VALUES (N'ReceivedPayment', @p, @n);
            """;
        SqlUtil.Add(cmd, "@p", prefix);
        SqlUtil.Add(cmd, "@n", Math.Max(1, nextReceipt));
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task InsertAsync(UnitOfWork uow, CustomerReceipt receipt, CancellationToken cancellationToken)
    {
        await using (var cmd = uow.Connection.CreateCommand())
        {
            cmd.Transaction = uow.Transaction;
            cmd.CommandText = """
                INSERT INTO dbo.ReceivedPayments
                (ReceiptNumber, ReceiptDate, CustomerCode, CashRegisterName, BusinessLocationName,
                 Returnable, ReturnableAsAdvance, Note, CanceledAt)
                VALUES
                (@n,@d,@cc,@cr,@bl,@ret,@adv,@note,@canceled)
                """;
            SqlUtil.Add(cmd, "@n", receipt.Number);
            SqlUtil.Add(cmd, "@d", receipt.Date);
            SqlUtil.Add(cmd, "@cc", receipt.Customer.Code);
            SqlUtil.Add(cmd, "@cr", receipt.Register.Name);
            SqlUtil.Add(cmd, "@bl", receipt.LocationName);
            SqlUtil.Add(cmd, "@ret", receipt.Returnable);
            SqlUtil.Add(cmd, "@adv", receipt.ReturnableAsAdvance);
            SqlUtil.Add(cmd, "@note", string.IsNullOrEmpty(receipt.Note) ? null : receipt.Note);
            SqlUtil.Add(cmd, "@canceled", receipt.CanceledAt);
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }

        for (var i = 0; i < receipt.Tenders.Count; i++)
        {
            var tender = receipt.Tenders[i];
            await using var cmd = uow.Connection.CreateCommand();
            cmd.Transaction = uow.Transaction;
            cmd.CommandText = """
                INSERT INTO dbo.ReceivedPaymentTenders
                (ReceiptNumber, TenderIndex, PaidAt, Amount, Mode, BankName, ChequeNumber, GiftCardNumber,
                 Narration, CardHolderName, ApprovalNumber, InRegister)
                VALUES
                (@n,@i,@at,@amt,@mode,@bank,@chq,@gc,@nar,@holder,@appr,@reg)
                """;
            SqlUtil.Add(cmd, "@n", receipt.Number);
            SqlUtil.Add(cmd, "@i", i);
            SqlUtil.Add(cmd, "@at", tender.Date);
            SqlUtil.Add(cmd, "@amt", tender.Amount);
            SqlUtil.Add(cmd, "@mode", tender.Mode);
            SqlUtil.Add(cmd, "@bank", tender.BankName);
            SqlUtil.Add(cmd, "@chq", tender.ChequeNumber);
            SqlUtil.Add(cmd, "@gc", tender.GiftCardNumber);
            SqlUtil.Add(cmd, "@nar", tender.Narration);
            SqlUtil.Add(cmd, "@holder", tender.CardHolderName);
            SqlUtil.Add(cmd, "@appr", tender.ApprovalNumber);
            SqlUtil.Add(cmd, "@reg", tender.InRegister);
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }

        foreach (var (invoice, amount) in receipt.Allocations.Where(a => a.Amount > 0))
        {
            await using var cmd = uow.Connection.CreateCommand();
            cmd.Transaction = uow.Transaction;
            cmd.CommandText = """
                INSERT INTO dbo.ReceivedPaymentAllocations (ReceiptNumber, InvoiceNumber, Amount)
                VALUES (@r, @inv, @a)
                """;
            SqlUtil.Add(cmd, "@r", receipt.Number);
            SqlUtil.Add(cmd, "@inv", invoice.Number);
            SqlUtil.Add(cmd, "@a", amount);
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task DeleteCoreAsync(UnitOfWork uow, string receiptNumber, CancellationToken cancellationToken)
    {
        await using var cmd = uow.Connection.CreateCommand();
        cmd.Transaction = uow.Transaction;
        cmd.CommandText = """
            DELETE FROM dbo.ReceivedPaymentAllocations WHERE ReceiptNumber = @n;
            DELETE FROM dbo.ReceivedPaymentTenders WHERE ReceiptNumber = @n;
            DELETE FROM dbo.ReceivedPayments WHERE ReceiptNumber = @n;
            """;
        SqlUtil.Add(cmd, "@n", receiptNumber);
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private static async Task<long> ReadSeriesAsync(
        Microsoft.Data.SqlClient.SqlConnection connection, CancellationToken cancellationToken)
    {
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT MAX(NextValue) FROM dbo.DocumentNumberSeries WHERE Series = N'ReceivedPayment'";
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

    private static int ParseTrailing(CustomerReceipt receipt)
    {
        var digits = new string(receipt.Number.Reverse().TakeWhile(char.IsDigit).Reverse().ToArray());
        return int.TryParse(digits, out var n) ? n : 0;
    }

    private sealed record HeaderRow(
        string Number, DateTime ReceiptDate, string CustomerCode, string CashRegisterName, string BusinessLocationName,
        decimal Returnable, bool ReturnableAsAdvance, string Note, DateTime? CanceledAt);

    private sealed record TenderRow(
        int TenderIndex, DateTime PaidAt, decimal Amount, string Mode, string BankName, string ChequeNumber,
        string GiftCardNumber, string Narration, string CardHolderName, string ApprovalNumber, bool InRegister);
}
