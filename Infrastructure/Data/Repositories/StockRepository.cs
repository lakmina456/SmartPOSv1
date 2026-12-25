using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Infrastructure.Data.Repositories;

public interface IStockRepository
{
    Task<bool> HasAnyStockDataAsync(CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<StockDocument> Documents, IReadOnlyList<StockMove> Moves, int NextTransfer, int NextCorrection)>
        LoadAllAsync(ProductCatalog catalog, CancellationToken cancellationToken = default);

    Task ReplaceAllAsync(
        IEnumerable<StockDocument> documents,
        IEnumerable<StockMove> moves,
        CancellationToken cancellationToken = default);

    Task UpsertDocumentAsync(StockDocument document, CancellationToken cancellationToken = default);
    Task DeleteDocumentAsync(string documentNumber, CancellationToken cancellationToken = default);

    Task InsertMoveAsync(StockMove move, CancellationToken cancellationToken = default);
    Task ReplaceMovesAsync(IEnumerable<StockMove> moves, CancellationToken cancellationToken = default);

    Task SyncStockSeriesAsync(string prefix, int nextTransfer, int nextCorrection, CancellationToken cancellationToken = default);
}

public sealed class StockRepository(IDbConnectionFactory factory) : IStockRepository
{
    public async Task<bool> HasAnyStockDataAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await factory.CreateOpenConnectionAsync(cancellationToken).ConfigureAwait(false);
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = """
            SELECT CASE WHEN EXISTS (
                SELECT 1 FROM dbo.StockDocuments
                UNION ALL SELECT 1 FROM dbo.StockTransactions) THEN 1 ELSE 0 END
            """;
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        return Convert.ToInt32(await cmd.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false)) == 1;
    }

    public async Task<(IReadOnlyList<StockDocument> Documents, IReadOnlyList<StockMove> Moves, int NextTransfer, int NextCorrection)>
        LoadAllAsync(ProductCatalog catalog, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        await using var connection = await factory.CreateOpenConnectionAsync(cancellationToken).ConfigureAwait(false);

        var headers = new List<DocHeader>();
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = """
                SELECT DocumentNumber, DocumentType, DocumentDate, BusinessLocationName, FromWarehouse, ToWarehouse,
                       EmployeeName, Comment, DriverName, IsContainerTransfer, Status
                FROM dbo.StockDocuments ORDER BY DocumentDate, DocumentNumber
                """;
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                headers.Add(new DocHeader(
                    SqlUtil.Str(reader, 0), SqlUtil.Str(reader, 1), reader.GetDateTime(2),
                    SqlUtil.Str(reader, 3), SqlUtil.Str(reader, 4), SqlUtil.Str(reader, 5),
                    SqlUtil.Str(reader, 6), reader.IsDBNull(7) ? "" : reader.GetString(7),
                    SqlUtil.Str(reader, 8), SqlUtil.Bit(reader, 9), SqlUtil.Str(reader, 10)));
            }
        }

        var linesByDoc = new Dictionary<string, List<DocLine>>(StringComparer.OrdinalIgnoreCase);
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = """
                SELECT DocumentNumber, LineIndex, ItemCode, Quantity, SystemStock, Note
                FROM dbo.StockDocumentItems ORDER BY DocumentNumber, LineIndex
                """;
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                var number = reader.GetString(0);
                if (!linesByDoc.TryGetValue(number, out var list))
                    linesByDoc[number] = list = [];
                list.Add(new DocLine(
                    SqlUtil.Int(reader, 1), SqlUtil.Str(reader, 2), SqlUtil.Dec(reader, 3),
                    SqlUtil.Dec(reader, 4), SqlUtil.Str(reader, 5)));
            }
        }

        var documents = new List<StockDocument>();
        foreach (var header in headers)
        {
            if (!Enum.TryParse<StockDocumentType>(header.DocumentType, ignoreCase: true, out var type))
                type = StockDocumentType.StockTransfer;
            if (!Enum.TryParse<StockDocumentStatus>(header.Status, ignoreCase: true, out var status))
                status = StockDocumentStatus.Saved;

            var lineRows = (linesByDoc.GetValueOrDefault(header.Number) ?? [])
                .OrderBy(l => l.LineIndex).ToList();
            var lines = new List<StockDocumentLine>();
            for (var i = 0; i < lineRows.Count; i++)
            {
                var row = lineRows[i];
                var product = catalog.FindByCode(row.ItemCode)
                              ?? new Product(row.ItemCode, row.ItemCode, row.ItemCode, "Nos", 0, 0, 0, 0);
                lines.Add(new StockDocumentLine(product, row.Quantity, row.SystemStock)
                {
                    SerialNo = i + 1,
                    Note = row.Note,
                });
            }

            documents.Add(new StockDocument
            {
                Number = header.Number,
                Type = type,
                Date = header.DocumentDate,
                BusinessLocation = header.BusinessLocation,
                FromWarehouse = header.FromWarehouse,
                ToWarehouse = header.ToWarehouse,
                Employee = header.EmployeeName,
                Comment = header.Comment,
                DriverName = header.DriverName,
                IsContainerTransfer = header.IsContainerTransfer,
                Status = status,
                Lines = lines,
            });
        }

        var moves = new List<StockMove>();
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = """
                SELECT MoveDate, ItemCode, Quantity, Narration, WarehouseName, DocumentType, DocumentNumber
                FROM dbo.StockTransactions ORDER BY MoveDate, ItemCode, DocumentNumber
                """;
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                moves.Add(new StockMove(reader.GetDateTime(0), SqlUtil.Str(reader, 1), SqlUtil.Dec(reader, 2), SqlUtil.Str(reader, 3))
                {
                    Warehouse = SqlUtil.Str(reader, 4),
                    DocumentType = SqlUtil.Str(reader, 5),
                    DocumentNumber = SqlUtil.Str(reader, 6),
                });
            }
        }

        var nextTransfer = await ReadSeriesAsync(connection, "StockTransfer", cancellationToken).ConfigureAwait(false);
        var nextCorrection = await ReadSeriesAsync(connection, "StockCorrection", cancellationToken).ConfigureAwait(false);
        // Never at or below a number in use: a save under a used number would replace that document.
        nextTransfer = Math.Max(nextTransfer, documents.Where(d => d.Type == StockDocumentType.StockTransfer)
                .Select(d => ParseTrailing(d.Number)).DefaultIfEmpty(0).Max() + 1);
        nextCorrection = Math.Max(nextCorrection, documents.Where(d => d.Type == StockDocumentType.StockCorrection)
                .Select(d => ParseTrailing(d.Number)).DefaultIfEmpty(0).Max() + 1);

        return (documents, moves,
            (int)Math.Min(int.MaxValue, nextTransfer),
            (int)Math.Min(int.MaxValue, nextCorrection));
    }

    public async Task ReplaceAllAsync(
        IEnumerable<StockDocument> documents,
        IEnumerable<StockMove> moves,
        CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.StockDocumentItems", cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.StockDocuments", cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.StockTransactions", cancellationToken).ConfigureAwait(false);
        foreach (var document in documents)
            await InsertDocumentAsync(uow, document, cancellationToken).ConfigureAwait(false);
        foreach (var move in moves)
            await InsertMoveCoreAsync(uow, move, cancellationToken).ConfigureAwait(false);
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task UpsertDocumentAsync(StockDocument document, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await DeleteDocumentCoreAsync(uow, document.Number, cancellationToken).ConfigureAwait(false);
        await InsertDocumentAsync(uow, document, cancellationToken).ConfigureAwait(false);
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task DeleteDocumentAsync(string documentNumber, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await DeleteDocumentCoreAsync(uow, documentNumber, cancellationToken).ConfigureAwait(false);
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task InsertMoveAsync(StockMove move, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await InsertMoveCoreAsync(uow, move, cancellationToken).ConfigureAwait(false);
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task ReplaceMovesAsync(IEnumerable<StockMove> moves, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.StockTransactions", cancellationToken).ConfigureAwait(false);
        foreach (var move in moves)
            await InsertMoveCoreAsync(uow, move, cancellationToken).ConfigureAwait(false);
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task SyncStockSeriesAsync(string prefix, int nextTransfer, int nextCorrection, CancellationToken cancellationToken = default)
    {
        await using var connection = await factory.CreateOpenConnectionAsync(cancellationToken).ConfigureAwait(false);
        await UpsertSeriesAsync(connection, "StockTransfer", prefix, nextTransfer, cancellationToken).ConfigureAwait(false);
        await UpsertSeriesAsync(connection, "StockCorrection", prefix, nextCorrection, cancellationToken).ConfigureAwait(false);
    }

    private static async Task UpsertSeriesAsync(
        Microsoft.Data.SqlClient.SqlConnection connection, string series, string prefix, int next,
        CancellationToken cancellationToken)
    {
        await using var cmd = connection.CreateCommand();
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
        cmd.CommandTimeout = 60;
        await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task InsertDocumentAsync(UnitOfWork uow, StockDocument document, CancellationToken cancellationToken)
    {
        await using (var cmd = uow.Connection.CreateCommand())
        {
            cmd.Transaction = uow.Transaction;
            cmd.CommandText = """
                INSERT INTO dbo.StockDocuments
                (DocumentNumber, DocumentType, DocumentDate, BusinessLocationName, FromWarehouse, ToWarehouse,
                 EmployeeName, Comment, DriverName, IsContainerTransfer, Status)
                VALUES
                (@n,@type,@d,@bl,@from,@to,@emp,@comment,@driver,@container,@status)
                """;
            SqlUtil.Add(cmd, "@n", document.Number);
            SqlUtil.Add(cmd, "@type", document.Type.ToString());
            SqlUtil.Add(cmd, "@d", document.Date);
            SqlUtil.Add(cmd, "@bl", document.BusinessLocation);
            SqlUtil.Add(cmd, "@from", document.FromWarehouse);
            SqlUtil.Add(cmd, "@to", document.ToWarehouse);
            SqlUtil.Add(cmd, "@emp", document.Employee);
            SqlUtil.Add(cmd, "@comment", string.IsNullOrEmpty(document.Comment) ? null : document.Comment);
            SqlUtil.Add(cmd, "@driver", document.DriverName);
            SqlUtil.Add(cmd, "@container", document.IsContainerTransfer);
            SqlUtil.Add(cmd, "@status", document.Status.ToString());
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }

        for (var i = 0; i < document.Lines.Count; i++)
        {
            var line = document.Lines[i];
            await using var cmd = uow.Connection.CreateCommand();
            cmd.Transaction = uow.Transaction;
            cmd.CommandText = """
                INSERT INTO dbo.StockDocumentItems
                (DocumentNumber, LineIndex, ItemCode, Quantity, SystemStock, Note)
                VALUES (@n,@i,@code,@qty,@sys,@note)
                """;
            SqlUtil.Add(cmd, "@n", document.Number);
            SqlUtil.Add(cmd, "@i", i);
            SqlUtil.Add(cmd, "@code", line.Product.Code);
            SqlUtil.Add(cmd, "@qty", line.Quantity);
            SqlUtil.Add(cmd, "@sys", line.SystemStock);
            SqlUtil.Add(cmd, "@note", line.Note);
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task InsertMoveCoreAsync(UnitOfWork uow, StockMove move, CancellationToken cancellationToken)
    {
        await using var cmd = uow.Connection.CreateCommand();
        cmd.Transaction = uow.Transaction;
        cmd.CommandText = """
            INSERT INTO dbo.StockTransactions
            (MoveDate, ItemCode, Quantity, Narration, WarehouseName, DocumentType, DocumentNumber)
            VALUES (@d,@code,@qty,@nar,@wh,@type,@n)
            """;
        SqlUtil.Add(cmd, "@d", move.Date);
        SqlUtil.Add(cmd, "@code", move.ItemCode);
        SqlUtil.Add(cmd, "@qty", move.Quantity);
        SqlUtil.Add(cmd, "@nar", move.Narration);
        SqlUtil.Add(cmd, "@wh", move.Warehouse);
        SqlUtil.Add(cmd, "@type", move.DocumentType);
        SqlUtil.Add(cmd, "@n", move.DocumentNumber);
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task DeleteDocumentCoreAsync(UnitOfWork uow, string documentNumber, CancellationToken cancellationToken)
    {
        await using var cmd = uow.Connection.CreateCommand();
        cmd.Transaction = uow.Transaction;
        cmd.CommandText = """
            DELETE FROM dbo.StockDocumentItems WHERE DocumentNumber = @n;
            DELETE FROM dbo.StockDocuments WHERE DocumentNumber = @n;
            """;
        SqlUtil.Add(cmd, "@n", documentNumber);
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private static async Task<long> ReadSeriesAsync(
        Microsoft.Data.SqlClient.SqlConnection connection, string series, CancellationToken cancellationToken)
    {
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT MAX(NextValue) FROM dbo.DocumentNumberSeries WHERE Series = @s";
        SqlUtil.Add(cmd, "@s", series);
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

    private static int ParseTrailing(string number)
    {
        var digits = new string(number.Reverse().TakeWhile(char.IsDigit).Reverse().ToArray());
        return int.TryParse(digits, out var n) ? n : 0;
    }

    private sealed record DocHeader(
        string Number, string DocumentType, DateTime DocumentDate, string BusinessLocation, string FromWarehouse,
        string ToWarehouse, string EmployeeName, string Comment, string DriverName, bool IsContainerTransfer,
        string Status);

    private sealed record DocLine(int LineIndex, string ItemCode, decimal Quantity, decimal SystemStock, string Note);
}
