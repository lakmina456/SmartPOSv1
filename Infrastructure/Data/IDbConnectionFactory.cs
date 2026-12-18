using Microsoft.Data.SqlClient;

namespace SmartPOSv1.Infrastructure.Data;

public interface IDbConnectionFactory
{
    DbOptions Options { get; }

    /// <summary>Opens a connection to the configured SmartPOS database.</summary>
    SqlConnection CreateOpenConnection();

    Task<SqlConnection> CreateOpenConnectionAsync(CancellationToken cancellationToken = default);

    /// <summary>Opens a connection to master (create-database / existence checks).</summary>
    SqlConnection CreateOpenMasterConnection();
}
