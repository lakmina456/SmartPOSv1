using Microsoft.Data.SqlClient;

namespace SmartPOSv1.Infrastructure.Data.Repositories;

public sealed class SettingsRepository(IDbConnectionFactory factory) : ISettingsRepository
{
    public async Task<IReadOnlyDictionary<string, string>> LoadAllAsync(CancellationToken cancellationToken = default)
    {
        var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        await using var connection = await factory.CreateOpenConnectionAsync(cancellationToken).ConfigureAwait(false);
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT SettingName, SettingValue FROM dbo.ConfigSettings";
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
        while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
        {
            var name = reader.GetString(0);
            var value = reader.IsDBNull(1) ? "" : reader.GetString(1);
            map[name] = value;
        }
        return map;
    }

    public async Task UpsertAsync(string settingName, string? settingValue, string? userLoginId = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(settingName);
        await using var connection = await factory.CreateOpenConnectionAsync(cancellationToken).ConfigureAwait(false);
        await UpsertCoreAsync(connection, transaction: null, settingName, settingValue, userLoginId, cancellationToken).ConfigureAwait(false);
    }

    public async Task UpsertManyAsync(IEnumerable<KeyValuePair<string, string>> values, string? userLoginId = null, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        foreach (var (name, value) in values)
        {
            if (string.IsNullOrWhiteSpace(name)) continue;
            await UpsertCoreAsync(uow.Connection, uow.Transaction, name, value, userLoginId, cancellationToken).ConfigureAwait(false);
        }
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task UpsertCoreAsync(
        SqlConnection connection,
        SqlTransaction? transaction,
        string settingName,
        string? settingValue,
        string? userLoginId,
        CancellationToken cancellationToken)
    {
        await using var cmd = connection.CreateCommand();
        if (transaction is not null) cmd.Transaction = transaction;
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        // SQL Server 2012: MERGE is allowed.
        cmd.CommandText = """
            MERGE dbo.ConfigSettings AS target
            USING (SELECT @name AS SettingName) AS source
            ON target.SettingName = source.SettingName
            WHEN MATCHED THEN
                UPDATE SET SettingValue = @value,
                           ModificationDate = SYSUTCDATETIME(),
                           UserLoginId = @login
            WHEN NOT MATCHED THEN
                INSERT (SettingName, SettingValue, CreationDate, ModificationDate, UserLoginId)
                VALUES (@name, @value, SYSUTCDATETIME(), SYSUTCDATETIME(), @login);
            """;
        cmd.Parameters.AddWithValue("@name", settingName);
        cmd.Parameters.AddWithValue("@value", (object?)settingValue ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@login", (object?)userLoginId ?? DBNull.Value);
        await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }
}
