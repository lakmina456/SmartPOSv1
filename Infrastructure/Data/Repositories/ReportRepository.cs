using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Infrastructure.Data.Repositories;

public interface IReportRepository
{
    Task<bool> HasAnyReportDataAsync(CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<ReportGroup> Groups, IReadOnlyList<ReportDefinition> Reports, IReadOnlyList<StickerSheetSetting> Stickers)>
        LoadAllAsync(ProductCatalog catalog, CancellationToken cancellationToken = default);

    Task ReplaceAllAsync(
        IEnumerable<ReportGroup> groups,
        IEnumerable<ReportDefinition> reports,
        IEnumerable<StickerSheetSetting> stickers,
        CancellationToken cancellationToken = default);

    Task UpsertReportAsync(ReportDefinition report, CancellationToken cancellationToken = default);
    Task DeleteReportAsync(string reportName, CancellationToken cancellationToken = default);

    Task UpsertStickerAsync(StickerSheetSetting setting, CancellationToken cancellationToken = default);
    Task DeleteStickerAsync(string settingName, CancellationToken cancellationToken = default);
}

public sealed class ReportRepository(IDbConnectionFactory factory) : IReportRepository
{
    public async Task<bool> HasAnyReportDataAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await factory.CreateOpenConnectionAsync(cancellationToken).ConfigureAwait(false);
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = """
            SELECT CASE WHEN EXISTS (
                SELECT 1 FROM dbo.ReportDefinitions
                UNION ALL SELECT 1 FROM dbo.StickerSheetSettings) THEN 1 ELSE 0 END
            """;
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        return Convert.ToInt32(await cmd.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false)) == 1;
    }

    public async Task<(IReadOnlyList<ReportGroup> Groups, IReadOnlyList<ReportDefinition> Reports, IReadOnlyList<StickerSheetSetting> Stickers)>
        LoadAllAsync(ProductCatalog catalog, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        await using var connection = await factory.CreateOpenConnectionAsync(cancellationToken).ConfigureAwait(false);

        var groups = new List<ReportGroup>();
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = "SELECT GroupName, Description, IsSystem FROM dbo.ReportGroups ORDER BY SortOrder, GroupName";
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                groups.Add(new ReportGroup
                {
                    Name = SqlUtil.Str(reader, 0),
                    Description = SqlUtil.Str(reader, 1),
                    IsSystem = SqlUtil.Bit(reader, 2),
                });
            }
        }

        var reports = new List<ReportDefinition>();
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = """
                SELECT ReportName, Description, SearchCode, HotKey, Kind, SourceKey, IsActive, IsSystem, IsText, IsLaser,
                       LastRunDate, ReportXml
                FROM dbo.ReportDefinitions ORDER BY ReportName
                """;
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                var name = SqlUtil.Str(reader, 0);
                var xml = reader.IsDBNull(11) ? "" : reader.GetString(11);
                ReportDefinition report;
                try
                {
                    report = xml.Length > 0 ? ReportCatalog.FromXml(xml, name) : new ReportDefinition { Name = name };
                }
                catch (LayoutException)
                {
                    report = new ReportDefinition { Name = name };
                }

                // Indexed columns win over XML for list fields that can change without rewriting every detail.
                report.Name = name;
                report.Description = SqlUtil.Str(reader, 1);
                report.SearchCode = SqlUtil.Str(reader, 2);
                report.HotKey = SqlUtil.Str(reader, 3);
                if (Enum.TryParse<ReportKind>(SqlUtil.Str(reader, 4), ignoreCase: true, out var kind))
                    report.Kind = kind;
                report.Source = SqlUtil.Str(reader, 5);
                report.IsActive = SqlUtil.Bit(reader, 6);
                report.IsSystem = SqlUtil.Bit(reader, 7);
                report.IsText = SqlUtil.Bit(reader, 8);
                report.IsLaser = SqlUtil.Bit(reader, 9);
                report.LastRunDate = SqlUtil.Date(reader, 10);
                reports.Add(report);
            }
        }

        var stickerHeaders = new List<StickerHeader>();
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = """
                SELECT SettingName, Description, DesignName, TopMargin, LeftMargin, RowGap, ColumnGap,
                       BlankStickers, StickersInOneRow, SeparatePrintJobs, AskForBatch, PrinterName
                FROM dbo.StickerSheetSettings ORDER BY SettingName
                """;
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                stickerHeaders.Add(new StickerHeader(
                    SqlUtil.Str(reader, 0), SqlUtil.Str(reader, 1), SqlUtil.Str(reader, 2),
                    SqlUtil.Dec(reader, 3), SqlUtil.Dec(reader, 4), SqlUtil.Dec(reader, 5), SqlUtil.Dec(reader, 6),
                    SqlUtil.Int(reader, 7), SqlUtil.Int(reader, 8), SqlUtil.Bit(reader, 9), SqlUtil.Bit(reader, 10),
                    SqlUtil.Str(reader, 11)));
            }
        }

        var linesBySetting = new Dictionary<string, List<StickerLineRow>>(StringComparer.OrdinalIgnoreCase);
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = """
                SELECT SettingName, LineIndex, ItemCode, Quantity, PackagingDate, BatchNumber, ExpiryDate,
                       StickerField1, StickerField2
                FROM dbo.StickerSheetLines ORDER BY SettingName, LineIndex
                """;
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                var setting = reader.GetString(0);
                if (!linesBySetting.TryGetValue(setting, out var list))
                    linesBySetting[setting] = list = [];
                list.Add(new StickerLineRow(
                    SqlUtil.Int(reader, 1), SqlUtil.Str(reader, 2), SqlUtil.Int(reader, 3),
                    SqlUtil.Date(reader, 4), SqlUtil.Str(reader, 5), SqlUtil.Date(reader, 6),
                    SqlUtil.Str(reader, 7), SqlUtil.Str(reader, 8)));
            }
        }

        var stickers = new List<StickerSheetSetting>();
        foreach (var header in stickerHeaders)
        {
            var setting = new StickerSheetSetting
            {
                Name = header.Name,
                Description = header.Description,
                DesignName = header.DesignName,
                TopMargin = header.TopMargin,
                LeftMargin = header.LeftMargin,
                RowGap = header.RowGap,
                ColumnGap = header.ColumnGap,
                BlankStickers = header.BlankStickers,
                StickersInOneRow = header.StickersInOneRow,
                SeparatePrintJobs = header.SeparatePrintJobs,
                AskForBatch = header.AskForBatch,
                Printer = header.Printer,
            };
            var lineRows = (linesBySetting.GetValueOrDefault(header.Name) ?? [])
                .OrderBy(l => l.LineIndex).ToList();
            for (var i = 0; i < lineRows.Count; i++)
            {
                var row = lineRows[i];
                var product = catalog.FindByCode(row.ItemCode)
                              ?? new Product(row.ItemCode, row.ItemCode, row.ItemCode, "Nos", 0, 0, 0, 0);
                setting.Lines.Add(new StickerLine
                {
                    SNo = i + 1,
                    Item = product,
                    Quantity = row.Quantity,
                    PackagingDate = row.PackagingDate,
                    BatchNumber = row.BatchNumber,
                    ExpiryDate = row.ExpiryDate,
                    StickerField1 = row.StickerField1,
                    StickerField2 = row.StickerField2,
                });
            }
            stickers.Add(setting);
        }

        return (groups, reports, stickers);
    }

    public async Task ReplaceAllAsync(
        IEnumerable<ReportGroup> groups,
        IEnumerable<ReportDefinition> reports,
        IEnumerable<StickerSheetSetting> stickers,
        CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.StickerSheetLines", cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.StickerSheetSettings", cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.ReportDefinitions", cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.ReportGroups", cancellationToken).ConfigureAwait(false);

        var order = 0;
        foreach (var group in groups)
        {
            await using var cmd = uow.Connection.CreateCommand();
            cmd.Transaction = uow.Transaction;
            cmd.CommandText = """
                INSERT INTO dbo.ReportGroups (GroupName, Description, IsSystem, SortOrder)
                VALUES (@n,@d,@sys,@ord)
                """;
            SqlUtil.Add(cmd, "@n", group.Name);
            SqlUtil.Add(cmd, "@d", group.Description);
            SqlUtil.Add(cmd, "@sys", group.IsSystem);
            SqlUtil.Add(cmd, "@ord", order++);
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }

        foreach (var report in reports)
            await InsertReportAsync(uow, report, cancellationToken).ConfigureAwait(false);
        foreach (var sticker in stickers)
            await InsertStickerAsync(uow, sticker, cancellationToken).ConfigureAwait(false);
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task UpsertReportAsync(ReportDefinition report, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await DeleteReportCoreAsync(uow, report.Name, cancellationToken).ConfigureAwait(false);
        await InsertReportAsync(uow, report, cancellationToken).ConfigureAwait(false);
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task DeleteReportAsync(string reportName, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await DeleteReportCoreAsync(uow, reportName, cancellationToken).ConfigureAwait(false);
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task UpsertStickerAsync(StickerSheetSetting setting, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await DeleteStickerCoreAsync(uow, setting.Name, cancellationToken).ConfigureAwait(false);
        await InsertStickerAsync(uow, setting, cancellationToken).ConfigureAwait(false);
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task DeleteStickerAsync(string settingName, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await DeleteStickerCoreAsync(uow, settingName, cancellationToken).ConfigureAwait(false);
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task InsertReportAsync(UnitOfWork uow, ReportDefinition report, CancellationToken cancellationToken)
    {
        await using var cmd = uow.Connection.CreateCommand();
        cmd.Transaction = uow.Transaction;
        cmd.CommandText = """
            INSERT INTO dbo.ReportDefinitions
            (ReportName, Description, SearchCode, HotKey, Kind, SourceKey, IsActive, IsSystem, IsText, IsLaser,
             LastRunDate, ReportXml)
            VALUES
            (@n,@d,@sc,@hk,@kind,@src,@active,@sys,@text,@laser,@run,@xml)
            """;
        SqlUtil.Add(cmd, "@n", report.Name);
        SqlUtil.Add(cmd, "@d", report.Description);
        SqlUtil.Add(cmd, "@sc", report.SearchCode);
        SqlUtil.Add(cmd, "@hk", report.HotKey);
        SqlUtil.Add(cmd, "@kind", report.Kind.ToString());
        SqlUtil.Add(cmd, "@src", report.Source);
        SqlUtil.Add(cmd, "@active", report.IsActive);
        SqlUtil.Add(cmd, "@sys", report.IsSystem);
        SqlUtil.Add(cmd, "@text", report.IsText);
        SqlUtil.Add(cmd, "@laser", report.IsLaser);
        SqlUtil.Add(cmd, "@run", report.LastRunDate);
        SqlUtil.Add(cmd, "@xml", ReportCatalog.ToXml(report));
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task InsertStickerAsync(UnitOfWork uow, StickerSheetSetting setting, CancellationToken cancellationToken)
    {
        await using (var cmd = uow.Connection.CreateCommand())
        {
            cmd.Transaction = uow.Transaction;
            cmd.CommandText = """
                INSERT INTO dbo.StickerSheetSettings
                (SettingName, Description, DesignName, TopMargin, LeftMargin, RowGap, ColumnGap,
                 BlankStickers, StickersInOneRow, SeparatePrintJobs, AskForBatch, PrinterName)
                VALUES
                (@n,@d,@design,@top,@left,@row,@col,@blank,@perrow,@sep,@batch,@printer)
                """;
            SqlUtil.Add(cmd, "@n", setting.Name);
            SqlUtil.Add(cmd, "@d", setting.Description);
            SqlUtil.Add(cmd, "@design", setting.DesignName);
            SqlUtil.Add(cmd, "@top", setting.TopMargin);
            SqlUtil.Add(cmd, "@left", setting.LeftMargin);
            SqlUtil.Add(cmd, "@row", setting.RowGap);
            SqlUtil.Add(cmd, "@col", setting.ColumnGap);
            SqlUtil.Add(cmd, "@blank", setting.BlankStickers);
            SqlUtil.Add(cmd, "@perrow", setting.StickersInOneRow);
            SqlUtil.Add(cmd, "@sep", setting.SeparatePrintJobs);
            SqlUtil.Add(cmd, "@batch", setting.AskForBatch);
            SqlUtil.Add(cmd, "@printer", setting.Printer);
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }

        for (var i = 0; i < setting.Lines.Count; i++)
        {
            var line = setting.Lines[i];
            await using var cmd = uow.Connection.CreateCommand();
            cmd.Transaction = uow.Transaction;
            cmd.CommandText = """
                INSERT INTO dbo.StickerSheetLines
                (SettingName, LineIndex, ItemCode, Quantity, PackagingDate, BatchNumber, ExpiryDate,
                 StickerField1, StickerField2)
                VALUES
                (@n,@i,@code,@qty,@pack,@batch,@exp,@f1,@f2)
                """;
            SqlUtil.Add(cmd, "@n", setting.Name);
            SqlUtil.Add(cmd, "@i", i);
            SqlUtil.Add(cmd, "@code", line.Item.Code);
            SqlUtil.Add(cmd, "@qty", line.Quantity);
            SqlUtil.Add(cmd, "@pack", line.PackagingDate);
            SqlUtil.Add(cmd, "@batch", line.BatchNumber);
            SqlUtil.Add(cmd, "@exp", line.ExpiryDate);
            SqlUtil.Add(cmd, "@f1", line.StickerField1);
            SqlUtil.Add(cmd, "@f2", line.StickerField2);
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task DeleteReportCoreAsync(UnitOfWork uow, string reportName, CancellationToken cancellationToken)
    {
        await using var cmd = uow.Connection.CreateCommand();
        cmd.Transaction = uow.Transaction;
        cmd.CommandText = "DELETE FROM dbo.ReportDefinitions WHERE ReportName = @n";
        SqlUtil.Add(cmd, "@n", reportName);
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task DeleteStickerCoreAsync(UnitOfWork uow, string settingName, CancellationToken cancellationToken)
    {
        await using var cmd = uow.Connection.CreateCommand();
        cmd.Transaction = uow.Transaction;
        cmd.CommandText = """
            DELETE FROM dbo.StickerSheetLines WHERE SettingName = @n;
            DELETE FROM dbo.StickerSheetSettings WHERE SettingName = @n;
            """;
        SqlUtil.Add(cmd, "@n", settingName);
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

    private sealed record StickerHeader(
        string Name, string Description, string DesignName, decimal TopMargin, decimal LeftMargin, decimal RowGap,
        decimal ColumnGap, int BlankStickers, int StickersInOneRow, bool SeparatePrintJobs, bool AskForBatch,
        string Printer);

    private sealed record StickerLineRow(
        int LineIndex, string ItemCode, int Quantity, DateTime? PackagingDate, string BatchNumber,
        DateTime? ExpiryDate, string StickerField1, string StickerField2);
}
