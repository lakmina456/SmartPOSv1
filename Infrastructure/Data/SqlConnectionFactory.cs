using Microsoft.Data.SqlClient;

namespace SmartPOSv1.Infrastructure.Data;

public sealed class SqlConnectionFactory(DbOptions options) : IDbConnectionFactory
{
    public DbOptions Options { get; } = options ?? throw new ArgumentNullException(nameof(options));

    public SqlConnection CreateOpenConnection()
    {
        EnsureEnabled();
        var connection = new SqlConnection(Options.BuildConnectionString());
        connection.Open();
        return connection;
    }

    public async Task<SqlConnection> CreateOpenConnectionAsync(CancellationToken cancellationToken = default)
    {
        EnsureEnabled();
        var connection = new SqlConnection(Options.BuildConnectionString());
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
        return connection;
    }

    public SqlConnection CreateOpenMasterConnection()
    {
        EnsureEnabled();
        var connection = new SqlConnection(Options.BuildConnectionString(includeInitialCatalog: false));
        connection.Open();
        return connection;
    }

    private void EnsureEnabled()
    {
        if (!Options.Enabled)
            throw new InvalidOperationException("The database is not enabled. Configure a SQL Server connection first.");
    }
}
