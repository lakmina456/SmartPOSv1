using Microsoft.Data.SqlClient;
using SmartPOSv1.Models;

namespace SmartPOSv1.Infrastructure.Data.Repositories;

public interface ICashRepository
{
    Task<bool> HasAnyCashDataAsync(CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<CashTransferRecord> Transfers, IReadOnlyDictionary<string, IReadOnlyList<CardSlip>> SlipsByRegister)>
        LoadAllAsync(CancellationToken cancellationToken = default);
    Task ReplaceAllAsync(
        IEnumerable<CashTransferRecord> transfers,
        IEnumerable<(string RegisterName, CardSlip Slip)> slips,
        IEnumerable<CashRegisterInfo> registers,
        IReadOnlyDictionary<string, IReadOnlyList<string>>? transferSlipApprovals = null,
        CancellationToken cancellationToken = default);
    Task UpsertTransferAsync(
        CashTransferRecord transfer,
        IReadOnlyList<CardSlip>? transferredSlips = null,
        CancellationToken cancellationToken = default);
    Task SaveRegisterStateAsync(CashRegisterInfo register, CancellationToken cancellationToken = default);
    Task ReplaceSlipsForRegisterAsync(string registerName, IEnumerable<CardSlip> slips, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<(string Approval, decimal Amount, DateTime Date)>> DeleteTransferAsync(string number, CancellationToken cancellationToken = default);
}

public sealed class CashRepository(IDbConnectionFactory factory) : ICashRepository
{
    public async Task<bool> HasAnyCashDataAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await factory.CreateOpenConnectionAsync(cancellationToken).ConfigureAwait(false);
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = """
            SELECT CASE WHEN EXISTS (SELECT 1 FROM dbo.CashTransfers)
                          OR EXISTS (SELECT 1 FROM dbo.CreditCardSlips) THEN 1 ELSE 0 END
            """;
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        return Convert.ToInt32(await cmd.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false)) == 1;
    }

    public async Task<(IReadOnlyList<CashTransferRecord> Transfers, IReadOnlyDictionary<string, IReadOnlyList<CardSlip>> SlipsByRegister)>
        LoadAllAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await factory.CreateOpenConnectionAsync(cancellationToken).ConfigureAwait(false);

        var transfers = new List<CashTransferRecord>();
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = """
                SELECT TransferNumber, TransferDate, FromRegisterName, ToRegisterName, CashAmount, StartEndRegister, ToBankAccount, CardAmount, Note
                FROM dbo.CashTransfers ORDER BY TransferDate, TransferNumber
                """;
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                transfers.Add(new CashTransferRecord(
                    reader.GetString(0), reader.GetDateTime(1), SqlUtil.Str(reader, 2), SqlUtil.Str(reader, 3),
                    SqlUtil.Dec(reader, 4), SqlUtil.Str(reader, 5))
                { ToBankAccount = SqlUtil.Str(reader, 6), CardAmount = SqlUtil.Dec(reader, 7), Note = SqlUtil.Str(reader, 8) });
            }
        }

        var slips = new Dictionary<string, List<CardSlip>>(StringComparer.OrdinalIgnoreCase);
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = """
                SELECT CashRegisterName, ApprovalNumber, SlipDate, Amount
                FROM dbo.CreditCardSlips ORDER BY CashRegisterName, SlipDate, ApprovalNumber
                """;
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                var register = reader.GetString(0);
                if (!slips.TryGetValue(register, out var list))
                    slips[register] = list = [];
                list.Add(new CardSlip(SqlUtil.Str(reader, 1), reader.GetDateTime(2), SqlUtil.Dec(reader, 3)));
            }
        }

        return (transfers, slips.ToDictionary(kv => kv.Key, kv => (IReadOnlyList<CardSlip>)kv.Value,
            StringComparer.OrdinalIgnoreCase));
    }

    public async Task ReplaceAllAsync(
        IEnumerable<CashTransferRecord> transfers,
        IEnumerable<(string RegisterName, CardSlip Slip)> slips,
        IEnumerable<CashRegisterInfo> registers,
        IReadOnlyDictionary<string, IReadOnlyList<string>>? transferSlipApprovals = null,
        CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.CashTransferSlips", cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.CashTransfers", cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.CreditCardSlips", cancellationToken).ConfigureAwait(false);

        foreach (var t in transfers)
        {
            await InsertTransferAsync(uow, t, cancellationToken).ConfigureAwait(false);
            if (transferSlipApprovals is not null && transferSlipApprovals.TryGetValue(t.Number, out var approvals))
            {
                foreach (var approval in approvals)
                    await InsertTransferSlipAsync(uow, t.Number, approval, 0, null, cancellationToken).ConfigureAwait(false);
            }
        }

        foreach (var (registerName, slip) in slips)
            await InsertSlipAsync(uow, registerName, slip, cancellationToken).ConfigureAwait(false);

        foreach (var register in registers)
            await UpdateRegisterMoneyAsync(uow, register, cancellationToken).ConfigureAwait(false);

        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task UpsertTransferAsync(
        CashTransferRecord transfer,
        IReadOnlyList<CardSlip>? transferredSlips = null,
        CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await using (var del = uow.Connection.CreateCommand())
        {
            del.Transaction = uow.Transaction;
            del.CommandText = """
                DELETE FROM dbo.CashTransferSlips WHERE TransferNumber = @n;
                DELETE FROM dbo.CashTransfers WHERE TransferNumber = @n;
                """;
            SqlUtil.Add(del, "@n", transfer.Number);
            del.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await del.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }
        await InsertTransferAsync(uow, transfer, cancellationToken).ConfigureAwait(false);
        if (transferredSlips is not null)
        {
            foreach (var slip in transferredSlips)
                await InsertTransferSlipAsync(uow, transfer.Number, slip.ApprovalNumber, slip.Amount, slip.Date, cancellationToken)
                    .ConfigureAwait(false);
        }
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task SaveRegisterStateAsync(CashRegisterInfo register, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await UpdateRegisterMoneyAsync(uow, register, cancellationToken).ConfigureAwait(false);
        await using (var del = uow.Connection.CreateCommand())
        {
            del.Transaction = uow.Transaction;
            del.CommandText = "DELETE FROM dbo.CreditCardSlips WHERE CashRegisterName = @r";
            SqlUtil.Add(del, "@r", register.Name);
            del.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await del.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }
        foreach (var slip in register.CardSlips)
            await InsertSlipAsync(uow, register.Name, slip, cancellationToken).ConfigureAwait(false);
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task ReplaceSlipsForRegisterAsync(string registerName, IEnumerable<CardSlip> slips, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await using (var del = uow.Connection.CreateCommand())
        {
            del.Transaction = uow.Transaction;
            del.CommandText = "DELETE FROM dbo.CreditCardSlips WHERE CashRegisterName = @r";
            SqlUtil.Add(del, "@r", registerName);
            del.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await del.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }
        foreach (var slip in slips)
            await InsertSlipAsync(uow, registerName, slip, cancellationToken).ConfigureAwait(false);
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task InsertTransferAsync(UnitOfWork uow, CashTransferRecord t, CancellationToken cancellationToken)
    {
        await using var cmd = uow.Connection.CreateCommand();
        cmd.Transaction = uow.Transaction;
        cmd.CommandText = """
            INSERT INTO dbo.CashTransfers (TransferNumber, TransferDate, FromRegisterName, ToRegisterName, CashAmount, StartEndRegister, ToBankAccount, CardAmount, Note)
            VALUES (@n,@d,@f,@t,@a,@s,@b,@c,@o)
            """;
        SqlUtil.Add(cmd, "@n", t.Number);
        SqlUtil.Add(cmd, "@d", t.Date);
        SqlUtil.Add(cmd, "@f", t.FromRegister);
        SqlUtil.Add(cmd, "@t", t.ToRegister);
        SqlUtil.Add(cmd, "@a", t.Amount);
        SqlUtil.Add(cmd, "@s", t.StartEndRegister);
        SqlUtil.Add(cmd, "@b", t.ToBankAccount);
        SqlUtil.Add(cmd, "@c", t.CardAmount);
        SqlUtil.Add(cmd, "@o", t.Note);
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Deletes a cash transfer and returns the card slips it had moved.</summary>
    public async Task<IReadOnlyList<(string Approval, decimal Amount, DateTime Date)>> DeleteTransferAsync(string number, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        var slips = new List<(string, decimal, DateTime)>();
        await using (var cmd = uow.Connection.CreateCommand())
        {
            cmd.Transaction = uow.Transaction;
            cmd.CommandText = """
                SELECT ApprovalNumber, Amount, SlipDate FROM dbo.CashTransferSlips WHERE TransferNumber = @n;
                DELETE FROM dbo.CashTransferSlips WHERE TransferNumber = @n;
                DELETE FROM dbo.CashTransfers WHERE TransferNumber = @n;
                """;
            SqlUtil.Add(cmd, "@n", number);
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                slips.Add((reader.GetString(0), SqlUtil.Dec(reader, 1), reader.IsDBNull(2) ? DateTime.Today : reader.GetDateTime(2)));
            // The errors of the DELETE statements arrive only when the reader goes on to them.
            while (await reader.NextResultAsync(cancellationToken).ConfigureAwait(false)) { }
        }
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
        return slips;
    }

    private async Task InsertTransferSlipAsync(UnitOfWork uow, string transferNumber, string approval, decimal amount,
        DateTime? date, CancellationToken cancellationToken)
    {
        await using var cmd = uow.Connection.CreateCommand();
        cmd.Transaction = uow.Transaction;
        cmd.CommandText = """
            INSERT INTO dbo.CashTransferSlips (TransferNumber, ApprovalNumber, Amount, SlipDate)
            VALUES (@n,@a,@amt,@d)
            """;
        SqlUtil.Add(cmd, "@n", transferNumber);
        SqlUtil.Add(cmd, "@a", approval);
        SqlUtil.Add(cmd, "@amt", amount);
        SqlUtil.Add(cmd, "@d", date is { } d ? d : (object)DBNull.Value);
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task InsertSlipAsync(UnitOfWork uow, string registerName, CardSlip slip, CancellationToken cancellationToken)
    {
        await using var cmd = uow.Connection.CreateCommand();
        cmd.Transaction = uow.Transaction;
        cmd.CommandText = """
            INSERT INTO dbo.CreditCardSlips (CashRegisterName, ApprovalNumber, SlipDate, Amount)
            VALUES (@r,@a,@d,@amt)
            """;
        SqlUtil.Add(cmd, "@r", registerName);
        SqlUtil.Add(cmd, "@a", slip.ApprovalNumber);
        SqlUtil.Add(cmd, "@d", slip.Date);
        SqlUtil.Add(cmd, "@amt", slip.Amount);
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task UpdateRegisterMoneyAsync(UnitOfWork uow, CashRegisterInfo register, CancellationToken cancellationToken)
    {
        await using var cmd = uow.Connection.CreateCommand();
        cmd.Transaction = uow.Transaction;
        cmd.CommandText = """
            UPDATE dbo.CashRegisters
            SET Cash = @cash, ChequeCount = @cc, ChequeAmount = @ca, FoodCouponAmount = @fc,
                ModificationDate = SYSUTCDATETIME()
            WHERE Name = @name
            """;
        SqlUtil.Add(cmd, "@cash", register.Cash);
        SqlUtil.Add(cmd, "@cc", register.ChequeCount);
        SqlUtil.Add(cmd, "@ca", register.ChequeAmount);
        SqlUtil.Add(cmd, "@fc", register.FoodCouponAmount);
        SqlUtil.Add(cmd, "@name", register.Name);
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
