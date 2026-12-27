using System.Collections;
using System.Globalization;
using System.Text.Json;
using System.Xml.Linq;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Infrastructure.Data.Repositories;

public interface ISetupMiscRepository
{
    Task<bool> HasAnySetupMiscAsync(CancellationToken cancellationToken = default);

    Task<SetupMiscSnapshot> LoadAllAsync(CancellationToken cancellationToken = default);

    Task ReplaceAllAsync(SetupMiscSnapshot snapshot, CancellationToken cancellationToken = default);

    /// <summary>Rewrites the rows of one Set-Up table.</summary>
    /// <summary>Rewrites one list, with the next number of its documents (null: the list has none).</summary>
    Task ReplaceTableAsync(string tableName, IReadOnlyList<SetUpRecord> rows, int? nextNumber, CancellationToken cancellationToken = default);

    /// <summary>Adds one row at the end of a Set-Up table.</summary>
    Task AppendRowAsync(string tableName, SetUpRecord row, CancellationToken cancellationToken = default);
}

public sealed record SetupMiscSnapshot(
    IReadOnlyList<ChequeRecord> Cheques,
    IReadOnlyList<GraphDefinition> Graphs,
    IReadOnlyDictionary<string, IReadOnlyList<SetUpRecord>> Tables,
    IReadOnlyDictionary<string, int> Numbers,
    IReadOnlyDictionary<string, string> ItemLocations,
    IReadOnlyDictionary<string, (decimal Maximum, decimal ReorderQty, decimal WebShopMinimum)> ReorderExtras,
    IReadOnlyDictionary<string, (int SortIndex, string Color)> UnitExtras,
    IReadOnlyDictionary<string, decimal> TaxOverrides,
    IReadOnlyDictionary<string, string> CardSlipStatus);

public sealed class SetupMiscRepository(IDbConnectionFactory factory) : ISetupMiscRepository
{
    public async Task<bool> HasAnySetupMiscAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await factory.CreateOpenConnectionAsync(cancellationToken).ConfigureAwait(false);
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = """
            SELECT CASE WHEN EXISTS (
                SELECT 1 FROM dbo.Cheques
                UNION ALL SELECT 1 FROM dbo.Graphs
                UNION ALL SELECT 1 FROM dbo.SetUpTableRows
                UNION ALL SELECT 1 FROM dbo.SetUpExtras) THEN 1 ELSE 0 END
            """;
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        return Convert.ToInt32(await cmd.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false)) == 1;
    }

    public async Task<SetupMiscSnapshot> LoadAllAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await factory.CreateOpenConnectionAsync(cancellationToken).ConfigureAwait(false);

        var cheques = new List<ChequeRecord>();
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = """
                SELECT BusinessLocation, CustomerName, ChequeNumber, ChequeDate, ChequeAmount, ReceivedBankName,
                       InvoiceNumber, ChequeStatus, DepositedBankName, LastUpdatedDate, Note
                FROM dbo.Cheques ORDER BY ChequeDate, ChequeNumber
                """;
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                cheques.Add(new ChequeRecord
                {
                    BusinessLocation = SqlUtil.Str(reader, 0),
                    CustomerName = SqlUtil.Str(reader, 1),
                    ChequeNumber = SqlUtil.Str(reader, 2),
                    ChequeDate = reader.GetDateTime(3),
                    ChequeAmount = SqlUtil.Dec(reader, 4),
                    ReceivedBankName = SqlUtil.Str(reader, 5),
                    InvoiceNumber = SqlUtil.Str(reader, 6),
                    ChequeStatus = SqlUtil.Str(reader, 7),
                    DepositedBankName = SqlUtil.Str(reader, 8),
                    LastUpdatedDate = reader.GetDateTime(9),
                    Note = reader.IsDBNull(10) ? "" : reader.GetString(10),
                });
            }
        }

        var graphs = new List<GraphDefinition>();
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = """
                SELECT GraphName, SearchCode, HotKey, SourceKey, ChartType, GraphGroup, Description,
                       LastRunDate, RunCount, LastUpdateDate, CreationDate, IsActive, CreatorName
                FROM dbo.Graphs ORDER BY GraphName
                """;
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                graphs.Add(new GraphDefinition
                {
                    Name = SqlUtil.Str(reader, 0),
                    SearchCode = SqlUtil.Str(reader, 1),
                    HotKey = SqlUtil.Str(reader, 2),
                    Source = SqlUtil.Str(reader, 3),
                    ChartType = SqlUtil.Str(reader, 4),
                    Group = SqlUtil.Str(reader, 5),
                    Description = SqlUtil.Str(reader, 6),
                    LastRunDate = SqlUtil.Date(reader, 7),
                    RunCount = SqlUtil.Int(reader, 8),
                    LastUpdateDate = reader.GetDateTime(9),
                    CreationDate = reader.GetDateTime(10),
                    IsActive = SqlUtil.Bit(reader, 11),
                    CreatorName = SqlUtil.Str(reader, 12),
                });
            }
        }

        var tables = new Dictionary<string, List<SetUpRecord>>(StringComparer.OrdinalIgnoreCase);
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = "SELECT TableName, RowIndex, RowXml FROM dbo.SetUpTableRows ORDER BY TableName, RowIndex";
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                var table = SqlUtil.Str(reader, 0);
                if (!tables.TryGetValue(table, out var list))
                    tables[table] = list = [];
                list.Add(FromXml(table, reader.GetString(2)));
            }
        }

        var numbers = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = "SELECT TableName, NextValue FROM dbo.SetUpNumberSeries";
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                numbers[SqlUtil.Str(reader, 0)] = SqlUtil.Int(reader, 1);
        }

        var itemLocations = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var reorder = new Dictionary<string, (decimal, decimal, decimal)>(StringComparer.OrdinalIgnoreCase);
        var units = new Dictionary<string, (int, string)>(StringComparer.OrdinalIgnoreCase);
        var taxOverrides = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
        var cardStatus = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = "SELECT Bucket, EntryKey, Text1, Text2, Number1, Number2, Number3 FROM dbo.SetUpExtras";
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                var bucket = SqlUtil.Str(reader, 0);
                var key = SqlUtil.Str(reader, 1);
                var text1 = SqlUtil.Str(reader, 2);
                var text2 = SqlUtil.Str(reader, 3);
                var n1 = SqlUtil.Dec(reader, 4);
                var n2 = SqlUtil.Dec(reader, 5);
                var n3 = SqlUtil.Dec(reader, 6);
                switch (bucket)
                {
                    case "ItemLocation": itemLocations[key] = text1; break;
                    case "Reorder": reorder[key] = (n1, n2, n3); break;
                    case "UnitExtra": units[key] = ((int)n1, text1); break;
                    case "TaxOverride": taxOverrides[key] = n1; break;
                    case "CardSlipStatus": cardStatus[key] = text1; break;
                }
            }
        }

        return new SetupMiscSnapshot(
            cheques, graphs,
            tables.ToDictionary(kv => kv.Key, kv => (IReadOnlyList<SetUpRecord>)kv.Value, StringComparer.OrdinalIgnoreCase),
            numbers, itemLocations, reorder, units, taxOverrides, cardStatus);
    }

    public async Task ReplaceAllAsync(SetupMiscSnapshot snapshot, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.Cheques", cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.Graphs", cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.SetUpTableRows", cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.SetUpExtras", cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.SetUpNumberSeries", cancellationToken).ConfigureAwait(false);

        foreach (var cheque in snapshot.Cheques)
        {
            await using var cmd = uow.Connection.CreateCommand();
            cmd.Transaction = uow.Transaction;
            cmd.CommandText = """
                INSERT INTO dbo.Cheques
                (BusinessLocation, CustomerName, ChequeNumber, ChequeDate, ChequeAmount, ReceivedBankName,
                 InvoiceNumber, ChequeStatus, DepositedBankName, LastUpdatedDate, Note)
                VALUES
                (@bl,@cn,@num,@d,@amt,@bank,@inv,@status,@dep,@upd,@note)
                """;
            SqlUtil.Add(cmd, "@bl", cheque.BusinessLocation);
            SqlUtil.Add(cmd, "@cn", cheque.CustomerName);
            SqlUtil.Add(cmd, "@num", cheque.ChequeNumber);
            SqlUtil.Add(cmd, "@d", cheque.ChequeDate);
            SqlUtil.Add(cmd, "@amt", cheque.ChequeAmount);
            SqlUtil.Add(cmd, "@bank", cheque.ReceivedBankName);
            SqlUtil.Add(cmd, "@inv", cheque.InvoiceNumber);
            SqlUtil.Add(cmd, "@status", cheque.ChequeStatus);
            SqlUtil.Add(cmd, "@dep", cheque.DepositedBankName);
            SqlUtil.Add(cmd, "@upd", cheque.LastUpdatedDate);
            SqlUtil.Add(cmd, "@note", string.IsNullOrEmpty(cheque.Note) ? null : cheque.Note);
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }

        foreach (var graph in snapshot.Graphs)
        {
            await using var cmd = uow.Connection.CreateCommand();
            cmd.Transaction = uow.Transaction;
            cmd.CommandText = """
                INSERT INTO dbo.Graphs
                (GraphName, SearchCode, HotKey, SourceKey, ChartType, GraphGroup, Description,
                 LastRunDate, RunCount, LastUpdateDate, CreationDate, IsActive, CreatorName)
                VALUES
                (@n,@sc,@hk,@src,@type,@grp,@d,@run,@count,@upd,@create,@active,@creator)
                """;
            SqlUtil.Add(cmd, "@n", graph.Name);
            SqlUtil.Add(cmd, "@sc", graph.SearchCode);
            SqlUtil.Add(cmd, "@hk", graph.HotKey);
            SqlUtil.Add(cmd, "@src", graph.Source);
            SqlUtil.Add(cmd, "@type", graph.ChartType);
            SqlUtil.Add(cmd, "@grp", graph.Group);
            SqlUtil.Add(cmd, "@d", graph.Description);
            SqlUtil.Add(cmd, "@run", graph.LastRunDate);
            SqlUtil.Add(cmd, "@count", graph.RunCount);
            SqlUtil.Add(cmd, "@upd", graph.LastUpdateDate);
            SqlUtil.Add(cmd, "@create", graph.CreationDate);
            SqlUtil.Add(cmd, "@active", graph.IsActive);
            SqlUtil.Add(cmd, "@creator", graph.CreatorName);
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }

        foreach (var (tableName, rows) in snapshot.Tables)
            await InsertRowsAsync(uow, tableName, rows, cancellationToken).ConfigureAwait(false);

        foreach (var (tableName, next) in snapshot.Numbers)
        {
            await using var cmd = uow.Connection.CreateCommand();
            cmd.Transaction = uow.Transaction;
            cmd.CommandText = "INSERT INTO dbo.SetUpNumberSeries (TableName, NextValue) VALUES (@t,@n)";
            SqlUtil.Add(cmd, "@t", tableName);
            SqlUtil.Add(cmd, "@n", Math.Max(1, next));
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }

        async Task InsertExtra(string bucket, string key, string text1, string text2, decimal n1, decimal n2, decimal n3)
        {
            await using var cmd = uow.Connection.CreateCommand();
            cmd.Transaction = uow.Transaction;
            cmd.CommandText = """
                INSERT INTO dbo.SetUpExtras (Bucket, EntryKey, Text1, Text2, Number1, Number2, Number3)
                VALUES (@b,@k,@t1,@t2,@n1,@n2,@n3)
                """;
            SqlUtil.Add(cmd, "@b", bucket);
            SqlUtil.Add(cmd, "@k", key);
            SqlUtil.Add(cmd, "@t1", text1);
            SqlUtil.Add(cmd, "@t2", text2);
            SqlUtil.Add(cmd, "@n1", n1);
            SqlUtil.Add(cmd, "@n2", n2);
            SqlUtil.Add(cmd, "@n3", n3);
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }

        foreach (var (key, value) in snapshot.ItemLocations)
            await InsertExtra("ItemLocation", key, value, "", 0, 0, 0).ConfigureAwait(false);
        foreach (var (key, value) in snapshot.ReorderExtras)
            await InsertExtra("Reorder", key, "", "", value.Maximum, value.ReorderQty, value.WebShopMinimum).ConfigureAwait(false);
        foreach (var (key, value) in snapshot.UnitExtras)
            await InsertExtra("UnitExtra", key, value.Color, "", value.SortIndex, 0, 0).ConfigureAwait(false);
        foreach (var (key, value) in snapshot.TaxOverrides)
            await InsertExtra("TaxOverride", key, "", "", value, 0, 0).ConfigureAwait(false);
        foreach (var (key, value) in snapshot.CardSlipStatus)
            await InsertExtra("CardSlipStatus", key, value, "", 0, 0, 0).ConfigureAwait(false);

        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task ReplaceTableAsync(string tableName, IReadOnlyList<SetUpRecord> rows, int? nextNumber, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await using (var del = uow.Connection.CreateCommand())
        {
            del.Transaction = uow.Transaction;
            del.CommandText = "DELETE FROM dbo.SetUpTableRows WHERE TableName = @t";
            SqlUtil.Add(del, "@t", tableName);
            del.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await del.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }
        await InsertRowsAsync(uow, tableName, rows, cancellationToken).ConfigureAwait(false);
        if (nextNumber is { } next)
        {
            await using var cmd = uow.Connection.CreateCommand();
            cmd.Transaction = uow.Transaction;
            cmd.CommandText = """
                UPDATE dbo.SetUpNumberSeries SET NextValue = @n WHERE TableName = @t;
                IF @@ROWCOUNT = 0 INSERT INTO dbo.SetUpNumberSeries (TableName, NextValue) VALUES (@t,@n);
                """;
            SqlUtil.Add(cmd, "@t", tableName);
            SqlUtil.Add(cmd, "@n", next);
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task AppendRowAsync(string tableName, SetUpRecord row, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await using (var cmd = uow.Connection.CreateCommand())
        {
            cmd.Transaction = uow.Transaction;
            cmd.CommandText = """
                INSERT INTO dbo.SetUpTableRows (TableName, RowIndex, RowXml)
                SELECT @t, ISNULL(MAX(RowIndex), -1) + 1, @xml FROM dbo.SetUpTableRows WHERE TableName = @t
                """;
            SqlUtil.Add(cmd, "@t", tableName);
            SqlUtil.Add(cmd, "@xml", ToXml(row));
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task InsertRowsAsync(UnitOfWork uow, string tableName, IReadOnlyList<SetUpRecord> rows, CancellationToken cancellationToken)
    {
        for (var i = 0; i < rows.Count; i++)
        {
            await using var cmd = uow.Connection.CreateCommand();
            cmd.Transaction = uow.Transaction;
            cmd.CommandText = "INSERT INTO dbo.SetUpTableRows (TableName, RowIndex, RowXml) VALUES (@t,@i,@xml)";
            SqlUtil.Add(cmd, "@t", tableName);
            SqlUtil.Add(cmd, "@i", i);
            SqlUtil.Add(cmd, "@xml", ToXml(rows[i]));
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    /// <summary>The lists a Set-Up row can hold. They are stored as JSON under these kinds.</summary>
    private static readonly Dictionary<string, Type> ListKinds = new()
    {
        ["names"] = typeof(List<string>),
        ["lines"] = typeof(List<DocLine>),
        ["polines"] = typeof(List<PoLine>),
        ["ranges"] = typeof(List<(decimal, decimal)>),
        ["prices"] = typeof(Dictionary<string, decimal>),
    };

    private static readonly JsonSerializerOptions ListOptions = new() { IncludeFields = true, IgnoreReadOnlyProperties = true };

    private static (string Kind, string Text) ListToText(string key, object list)
    {
        var kind = ListKinds.FirstOrDefault(k => k.Value == list.GetType()).Key
            ?? throw new NotSupportedException($"Set-Up field {key} holds a {list.GetType()}, which has no stored form.");
        return (kind, JsonSerializer.Serialize(list, list.GetType(), ListOptions));
    }

    /// <summary>Until E-132 a list was stored as the name of its type and its content was lost: such a field is an empty list.</summary>
    private static object TextOrLostList(string text) =>
        text.StartsWith("System.Collections.Generic.", StringComparison.Ordinal) && ListKinds.Values.FirstOrDefault(t => t.ToString() == text) is { } type
            ? Activator.CreateInstance(type)! : text;

    internal static string ToXml(SetUpRecord row)
    {
        var fields = new List<XElement>();
        foreach (var key in row.Keys)
        {
            var raw = row.Raw(key);
            var (kind, text) = raw switch
            {
                null => ("s", ""),
                bool b => ("b", b ? "true" : "false"),
                DateTime d => ("d", d.ToString("o", CultureInfo.InvariantCulture)),
                decimal m => ("n", m.ToString(CultureInfo.InvariantCulture)),
                int i => ("n", i.ToString(CultureInfo.InvariantCulture)),
                long l => ("n", l.ToString(CultureInfo.InvariantCulture)),
                double x => ("n", Convert.ToDecimal(x).ToString(CultureInfo.InvariantCulture)),
                string s => ("s", s),
                IEnumerable list => ListToText(key, list),
                _ => ("s", raw.ToString() ?? ""),
            };
            fields.Add(new XElement("F", new XAttribute("K", key), new XAttribute("T", kind), text));
        }
        return new XElement("Row", fields).ToString(SaveOptions.DisableFormatting);
    }

    internal static SetUpRecord FromXml(string table, string xml)
    {
        var row = new SetUpRecord(table);
        XElement doc;
        try { doc = XElement.Parse(xml); }
        catch { return row; }
        foreach (var field in doc.Elements("F"))
        {
            var key = (string?)field.Attribute("K") ?? "";
            if (key.Length == 0) continue;
            var kind = (string?)field.Attribute("T") ?? "s";
            var text = field.Value;
            object? value = kind switch
            {
                "b" => text.Equals("true", StringComparison.OrdinalIgnoreCase),
                "n" when decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out var n) => n,
                "d" when DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var d) => d,
                _ when ListKinds.TryGetValue(kind, out var type) => JsonSerializer.Deserialize(text, type, ListOptions),
                _ => TextOrLostList(text),
            };
            row[key] = value;
        }
        return row;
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
