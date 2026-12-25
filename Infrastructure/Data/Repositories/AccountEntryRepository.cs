using System.Text;
using SmartPOSv1.Models;

namespace SmartPOSv1.Infrastructure.Data.Repositories;

public interface IAccountEntryRepository
{
    Task<IReadOnlyList<FaPosting>> LoadAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Writes the account entries of one document in place of those it had. No entries removes them.</summary>
    Task ReplaceDocumentAsync(string documentNumber, IReadOnlyList<FaPosting> entries, CancellationToken cancellationToken = default);

    /// <summary>Adds the entries of many documents at once (documents saved before entries were stored).</summary>
    Task AddAsync(IReadOnlyList<FaPosting> entries, CancellationToken cancellationToken = default);

    Task RenameAccountAsync(string oldName, string newName, CancellationToken cancellationToken = default);

    Task RenameLocationAsync(string oldShop, string newShop, CancellationToken cancellationToken = default);
}

public sealed class AccountEntryRepository(IDbConnectionFactory factory) : IAccountEntryRepository
{
    private const string Columns = "DocumentNumber, TransactionDate, TransactionType, BusinessLocationName, AccountName, CreditAmount, " +
        "DebitAmount, NarrationText, ChequeDate, ChequeNumber, BankName, CashRegisterName";

    // SQL Server takes at most 2100 parameters in one command, and a row has 12.
    private const int RowsPerCommand = 150;

    public async Task<IReadOnlyList<FaPosting>> LoadAllAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await factory.CreateOpenConnectionAsync(cancellationToken).ConfigureAwait(false);
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = $"SELECT {Columns} FROM dbo.AccountEntries ORDER BY Id";
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
        var list = new List<FaPosting>();
        while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            list.Add(new FaPosting(reader.GetString(3), reader.GetString(2), reader.GetString(4), reader.GetDateTime(1),
                reader.GetDecimal(5), reader.GetDecimal(6), reader.GetString(7), reader.GetString(0))
            {
                ChequeDate = reader.GetString(8), ChequeNumber = reader.GetString(9),
                BankName = reader.GetString(10), CashRegister = reader.GetString(11),
            });
        return list;
    }

    public async Task ReplaceDocumentAsync(string documentNumber, IReadOnlyList<FaPosting> entries, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.AccountEntries WHERE DocumentNumber = @n", cancellationToken, ("@n", documentNumber)).ConfigureAwait(false);
        await InsertAsync(uow, entries, cancellationToken).ConfigureAwait(false);
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task AddAsync(IReadOnlyList<FaPosting> entries, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await InsertAsync(uow, entries, cancellationToken).ConfigureAwait(false);
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task RenameAccountAsync(string oldName, string newName, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "UPDATE dbo.AccountEntries SET AccountName = @new WHERE AccountName = @old", cancellationToken,
            ("@new", newName), ("@old", oldName)).ConfigureAwait(false);
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task RenameLocationAsync(string oldShop, string newShop, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "UPDATE dbo.AccountEntries SET BusinessLocationName = @new WHERE BusinessLocationName = @old", cancellationToken,
            ("@new", newShop), ("@old", oldShop)).ConfigureAwait(false);
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task InsertAsync(UnitOfWork uow, IReadOnlyList<FaPosting> entries, CancellationToken cancellationToken)
    {
        foreach (var rows in entries.Chunk(RowsPerCommand))
        {
            var sql = new StringBuilder($"INSERT INTO dbo.AccountEntries ({Columns}) VALUES ");
            var values = new List<(string, object?)>(rows.Length * 12);
            for (var i = 0; i < rows.Length; i++)
            {
                var e = rows[i];
                object[] row = [e.DocumentNumber, e.TransactionDate, e.TransactionType, e.BusinessLocation, e.AccountName, e.CreditAmount,
                    e.DebitAmount, e.NarrationText, e.ChequeDate, e.ChequeNumber, e.BankName, e.CashRegister];
                sql.Append(i == 0 ? "(" : ",(").AppendJoin(',', row.Select((_, c) => $"@p{i}_{c}")).Append(')');
                values.AddRange(row.Select((value, c) => ($"@p{i}_{c}", (object?)value)));
            }
            await ExecAsync(uow, sql.ToString(), cancellationToken, [.. values]).ConfigureAwait(false);
        }
    }

    private async Task ExecAsync(UnitOfWork uow, string sql, CancellationToken cancellationToken, params (string Name, object? Value)[] values)
    {
        await using var cmd = uow.Connection.CreateCommand();
        cmd.Transaction = uow.Transaction;
        cmd.CommandText = sql;
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        foreach (var (name, value) in values) SqlUtil.Add(cmd, name, value);
        await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }
}
