using Microsoft.Data.SqlClient;

namespace SmartPOSv1.Infrastructure.Data;

/// <summary>
/// Allocates the next absolute document number for a prefix inside an open transaction.
/// Uses a counter row with UPDLOCK, HOLDLOCK (SQL Server 2012 safe; no MAX()+1).
/// Table is created in a later migration; Phase 2 ships the helper for Phase 3 billing.
/// </summary>
public static class DocumentNumberAllocator
{
    public static long Next(SqlConnection connection, SqlTransaction transaction, string series, string prefix, int commandTimeout = 60)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(series);
        ArgumentException.ThrowIfNullOrWhiteSpace(prefix);

        using var cmd = connection.CreateCommand();
        cmd.Transaction = transaction;
        cmd.CommandTimeout = commandTimeout;
        cmd.CommandText = """
            DECLARE @next bigint;
            SELECT @next = NextValue
            FROM dbo.DocumentNumberSeries WITH (UPDLOCK, HOLDLOCK)
            WHERE Series = @series AND Prefix = @prefix;

            IF @next IS NULL
            BEGIN
                INSERT INTO dbo.DocumentNumberSeries (Series, Prefix, NextValue, ModificationDate)
                VALUES (@series, @prefix, 2, SYSUTCDATETIME());
                SET @next = 1;
            END
            ELSE
            BEGIN
                UPDATE dbo.DocumentNumberSeries
                SET NextValue = @next + 1,
                    ModificationDate = SYSUTCDATETIME()
                WHERE Series = @series AND Prefix = @prefix;
            END

            SELECT @next;
            """;
        cmd.Parameters.AddWithValue("@series", series);
        cmd.Parameters.AddWithValue("@prefix", prefix);
        return Convert.ToInt64(cmd.ExecuteScalar());
    }

    /// <summary>Keeps the next number of a series, in the transaction of the document that used the last one.</summary>
    public static async Task SetNextAsync(UnitOfWork uow, string series, string prefix, int next, int commandTimeout,
        CancellationToken cancellationToken)
    {
        await using var cmd = uow.Connection.CreateCommand();
        cmd.Transaction = uow.Transaction;
        cmd.CommandText = """
            IF EXISTS (SELECT 1 FROM dbo.DocumentNumberSeries WHERE Series = @s AND Prefix = @p)
                UPDATE dbo.DocumentNumberSeries SET NextValue = @n, ModificationDate = SYSUTCDATETIME()
                WHERE Series = @s AND Prefix = @p;
            ELSE
                INSERT INTO dbo.DocumentNumberSeries (Series, Prefix, NextValue) VALUES (@s, @p, @n);
            """;
        SqlUtil.Add(cmd, "@s", series);
        SqlUtil.Add(cmd, "@p", prefix);
        SqlUtil.Add(cmd, "@n", Math.Max(1, next));
        cmd.CommandTimeout = commandTimeout;
        await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }
}
