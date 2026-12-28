using SmartPOSv1.Models;

namespace SmartPOSv1.Infrastructure.Data.Repositories;

/// <summary>Printer Settings with their report formats, and the Additional Receipt Printers (migration 0037).</summary>
public interface IPrinterSettingRepository
{
    Task<bool> HasAnyAsync(CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<PrinterSetting> Settings, IReadOnlyList<AdditionalReceiptPrinter> Additional)> LoadAllAsync(
        CancellationToken cancellationToken = default);

    /// <summary>Rewrites both lists and the setting of each location (by shop name) in one transaction.</summary>
    Task ReplaceAllAsync(IEnumerable<PrinterSetting> settings, IEnumerable<AdditionalReceiptPrinter> additional,
        IEnumerable<(string Location, Guid? SettingId)> assignments, CancellationToken cancellationToken = default);
}

public sealed class PrinterSettingRepository(IDbConnectionFactory factory) : IPrinterSettingRepository
{
    public async Task<bool> HasAnyAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await factory.CreateOpenConnectionAsync(cancellationToken).ConfigureAwait(false);
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT CASE WHEN EXISTS (SELECT 1 FROM dbo.PrinterSetting) THEN 1 ELSE 0 END";
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        return Convert.ToInt32(await cmd.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false)) == 1;
    }

    public async Task<(IReadOnlyList<PrinterSetting> Settings, IReadOnlyList<AdditionalReceiptPrinter> Additional)> LoadAllAsync(
        CancellationToken cancellationToken = default)
    {
        await using var connection = await factory.CreateOpenConnectionAsync(cancellationToken).ConfigureAwait(false);
        var settings = new List<PrinterSetting>();
        var byId = new Dictionary<Guid, PrinterSetting>();
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = "SELECT Id, Name, IsSystem FROM dbo.PrinterSetting ORDER BY SortOrder, Name";
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                var setting = new PrinterSetting { Id = SqlUtil.Guid(reader, 0), Name = SqlUtil.Str(reader, 1), IsSystem = SqlUtil.Bit(reader, 2) };
                settings.Add(setting);
                byId[setting.Id] = setting;
            }
        }
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = "SELECT PrinterSettingId, DocumentType, ReportFormat FROM dbo.PrinterSettingFormat";
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                if (byId.TryGetValue(SqlUtil.Guid(reader, 0), out var setting))
                    setting.Formats[SqlUtil.Str(reader, 1)] = SqlUtil.Str(reader, 2);
        }
        var additional = new List<AdditionalReceiptPrinter>();
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = """
                SELECT Id, Name, IsActive, PrinterName, PrintFormat, PrintCount, IsPrintAsToken, IsPrintedWithInvoice,
                       IsPrintedWithEstimate, IsPrintedWithAdvanceBooking
                FROM dbo.AdditionalReceiptPrinter ORDER BY SortOrder, Name
                """;
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                additional.Add(new AdditionalReceiptPrinter
                {
                    Id = SqlUtil.Guid(reader, 0), Name = SqlUtil.Str(reader, 1), IsActive = SqlUtil.Bit(reader, 2),
                    PrinterName = SqlUtil.Str(reader, 3), PrintFormat = SqlUtil.Str(reader, 4), PrintCount = SqlUtil.Int(reader, 5),
                    IsPrintAsToken = SqlUtil.Bit(reader, 6), IsPrintedWithInvoice = SqlUtil.Bit(reader, 7),
                    IsPrintedWithEstimate = SqlUtil.Bit(reader, 8), IsPrintedWithAdvanceBooking = SqlUtil.Bit(reader, 9),
                });
        }
        return (settings, additional);
    }

    public async Task ReplaceAllAsync(IEnumerable<PrinterSetting> settings, IEnumerable<AdditionalReceiptPrinter> additional,
        IEnumerable<(string Location, Guid? SettingId)> assignments, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.PrinterSettingFormat", null, cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.PrinterSetting", null, cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.AdditionalReceiptPrinter", null, cancellationToken).ConfigureAwait(false);
        var order = 0;
        foreach (var setting in settings)
        {
            await ExecAsync(uow, "INSERT INTO dbo.PrinterSetting (Id, Name, IsSystem, SortOrder) VALUES (@id,@n,@sys,@o)",
                cmd =>
                {
                    SqlUtil.Add(cmd, "@id", setting.Id);
                    SqlUtil.Add(cmd, "@n", setting.Name);
                    SqlUtil.Add(cmd, "@sys", setting.IsSystem);
                    SqlUtil.Add(cmd, "@o", order++);
                }, cancellationToken).ConfigureAwait(false);
            foreach (var (type, format) in setting.Formats)
                await ExecAsync(uow, "INSERT INTO dbo.PrinterSettingFormat (PrinterSettingId, DocumentType, ReportFormat) VALUES (@id,@t,@f)",
                    cmd =>
                    {
                        SqlUtil.Add(cmd, "@id", setting.Id);
                        SqlUtil.Add(cmd, "@t", type);
                        SqlUtil.Add(cmd, "@f", format);
                    }, cancellationToken).ConfigureAwait(false);
        }
        order = 0;
        foreach (var r in additional)
            await ExecAsync(uow, """
                INSERT INTO dbo.AdditionalReceiptPrinter
                (Id, Name, IsActive, PrinterName, PrintFormat, PrintCount, IsPrintAsToken, IsPrintedWithInvoice,
                 IsPrintedWithEstimate, IsPrintedWithAdvanceBooking, SortOrder)
                VALUES (@id,@n,@a,@p,@f,@c,@t,@i,@e,@b,@o)
                """,
                cmd =>
                {
                    SqlUtil.Add(cmd, "@id", r.Id);
                    SqlUtil.Add(cmd, "@n", r.Name);
                    SqlUtil.Add(cmd, "@a", r.IsActive);
                    SqlUtil.Add(cmd, "@p", r.PrinterName);
                    SqlUtil.Add(cmd, "@f", r.PrintFormat);
                    SqlUtil.Add(cmd, "@c", r.PrintCount);
                    SqlUtil.Add(cmd, "@t", r.IsPrintAsToken);
                    SqlUtil.Add(cmd, "@i", r.IsPrintedWithInvoice);
                    SqlUtil.Add(cmd, "@e", r.IsPrintedWithEstimate);
                    SqlUtil.Add(cmd, "@b", r.IsPrintedWithAdvanceBooking);
                    SqlUtil.Add(cmd, "@o", order++);
                }, cancellationToken).ConfigureAwait(false);
        foreach (var (location, settingId) in assignments)
            await ExecAsync(uow, "UPDATE dbo.BusinessLocations SET PrinterSettingId = @id WHERE LocationName = @n",
                cmd =>
                {
                    SqlUtil.Add(cmd, "@id", settingId);
                    SqlUtil.Add(cmd, "@n", location);
                }, cancellationToken).ConfigureAwait(false);
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task ExecAsync(UnitOfWork uow, string sql, Action<Microsoft.Data.SqlClient.SqlCommand>? parameters,
        CancellationToken cancellationToken)
    {
        await using var cmd = uow.Connection.CreateCommand();
        cmd.Transaction = uow.Transaction;
        cmd.CommandText = sql;
        parameters?.Invoke(cmd);
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }
}
