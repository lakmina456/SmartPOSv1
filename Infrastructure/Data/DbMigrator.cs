using System.IO;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace SmartPOSv1.Infrastructure.Data;

/// <summary>
/// Applies embedded <c>Infrastructure/Data/Migrations/*.sql</c> scripts in name order.
/// Uses <c>sp_getapplock</c> so two terminals cannot migrate at once. SQL Server 2012 safe.
/// </summary>
public sealed class DbMigrator(IDbConnectionFactory factory)
{
    private const string AppLockName = "SmartPOS_DbMigrator";
    private static readonly Regex GoSplitter = new(@"^\s*GO\s*$", RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.Compiled);

    /// <summary>The newest schema version this build knows.</summary>
    public static int LatestVersion => DiscoverMigrations().Max(m => m.Version);

    public int CurrentVersion()
    {
        EnsureDatabaseExists();
        using var connection = factory.CreateOpenConnection();
        EnsureSchemaVersionTable(connection);
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT ISNULL(MAX(Version), 0) FROM dbo.SchemaVersion";
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    /// <summary>Creates the database if missing, then applies every pending migration. Returns how many scripts ran.</summary>
    public int Migrate()
    {
        EnsureDatabaseExists();
        using var connection = factory.CreateOpenConnection();
        AcquireAppLock(connection);
        try
        {
            EnsureSchemaVersionTable(connection);
            var applied = GetAppliedVersions(connection);
            var pending = DiscoverMigrations().Where(m => !applied.Contains(m.Version)).OrderBy(m => m.Version).ToList();
            if (pending.Count == 0) return 0;

            var maxKnown = DiscoverMigrations().Max(m => m.Version);
            var current = applied.Count == 0 ? 0 : applied.Max();
            if (current > maxKnown)
                throw new InvalidOperationException(
                    $"Database schema version {current} is newer than this SmartPOS build (knows up to {maxKnown}). Upgrade the app.");

            foreach (var migration in pending)
            {
                using var tx = connection.BeginTransaction();
                try
                {
                    foreach (var batch in SplitBatches(migration.Sql))
                    {
                        if (string.IsNullOrWhiteSpace(batch)) continue;
                        using var cmd = connection.CreateCommand();
                        cmd.Transaction = tx;
                        cmd.CommandText = batch;
                        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
                        cmd.ExecuteNonQuery();
                    }

                    using (var mark = connection.CreateCommand())
                    {
                        mark.Transaction = tx;
                        mark.CommandText =
                            "INSERT INTO dbo.SchemaVersion (Version, Name, AppliedOn) VALUES (@v, @n, SYSUTCDATETIME())";
                        mark.Parameters.AddWithValue("@v", migration.Version);
                        mark.Parameters.AddWithValue("@n", migration.Name);
                        mark.CommandTimeout = factory.Options.CommandTimeoutSeconds;
                        mark.ExecuteNonQuery();
                    }

                    tx.Commit();
                }
                catch
                {
                    try { tx.Rollback(); } catch { /* ignore */ }
                    throw;
                }
            }

            return pending.Count;
        }
        finally
        {
            ReleaseAppLock(connection);
        }
    }

    public string TestConnection()
    {
        EnsureDatabaseExists();
        using var connection = factory.CreateOpenConnection();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT @@VERSION";
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        return Convert.ToString(cmd.ExecuteScalar()) ?? "";
    }

    private void EnsureDatabaseExists()
    {
        var name = factory.Options.Database;
        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidOperationException("Database name is required.");

        using var connection = factory.CreateOpenMasterConnection();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = """
            IF DB_ID(@name) IS NULL
            BEGIN
                DECLARE @sql nvarchar(500) = N'CREATE DATABASE ' + QUOTENAME(@name);
                EXEC (@sql);
            END
            """;
        cmd.Parameters.AddWithValue("@name", name);
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        cmd.ExecuteNonQuery();
    }

    private static void EnsureSchemaVersionTable(SqlConnection connection)
    {
        using var cmd = connection.CreateCommand();
        cmd.CommandText = """
            IF OBJECT_ID(N'dbo.SchemaVersion', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.SchemaVersion
                (
                    Version     int            NOT NULL,
                    Name        nvarchar(200)  NOT NULL,
                    AppliedOn   datetime2(3)   NOT NULL CONSTRAINT DF_SchemaVersion_AppliedOn DEFAULT (SYSUTCDATETIME()),
                    CONSTRAINT PK_SchemaVersion PRIMARY KEY CLUSTERED (Version)
                );
            END
            """;
        cmd.ExecuteNonQuery();
    }

    private static HashSet<int> GetAppliedVersions(SqlConnection connection)
    {
        var set = new HashSet<int>();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT Version FROM dbo.SchemaVersion";
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            set.Add(reader.GetInt32(0));
        return set;
    }

    private static void AcquireAppLock(SqlConnection connection)
    {
        using var cmd = connection.CreateCommand();
        cmd.CommandText = """
            DECLARE @result int;
            EXEC @result = sp_getapplock
                @Resource = @name,
                @LockMode = 'Exclusive',
                @LockOwner = 'Session',
                @LockTimeout = 60000;
            IF @result < 0
                THROW 50001, 'Could not acquire SmartPOS migration lock.', 1;
            """;
        cmd.Parameters.AddWithValue("@name", AppLockName);
        cmd.ExecuteNonQuery();
    }

    private static void ReleaseAppLock(SqlConnection connection)
    {
        using var cmd = connection.CreateCommand();
        cmd.CommandText = """
            EXEC sp_releaseapplock @Resource = @name, @LockOwner = 'Session';
            """;
        cmd.Parameters.AddWithValue("@name", AppLockName);
        try { cmd.ExecuteNonQuery(); } catch { /* session end releases anyway */ }
    }

    private static IReadOnlyList<MigrationScript> DiscoverMigrations()
    {
        var assembly = typeof(DbMigrator).Assembly;
        var prefix = "SmartPOSv1.Infrastructure.Data.Migrations.";
        var list = new List<MigrationScript>();
        foreach (var resource in assembly.GetManifestResourceNames()
                     .Where(n => n.StartsWith(prefix, StringComparison.Ordinal) && n.EndsWith(".sql", StringComparison.Ordinal))
                     .OrderBy(n => n, StringComparer.OrdinalIgnoreCase))
        {
            var fileName = resource[prefix.Length..];
            var match = Regex.Match(fileName, @"^(\d+)_(.+)\.sql$", RegexOptions.IgnoreCase);
            if (!match.Success)
                throw new InvalidOperationException($"Migration resource '{fileName}' must be named NNNN_name.sql.");

            using var stream = assembly.GetManifestResourceStream(resource)
                ?? throw new InvalidOperationException($"Missing embedded migration '{resource}'.");
            using var reader = new StreamReader(stream, Encoding.UTF8);
            list.Add(new MigrationScript(int.Parse(match.Groups[1].Value), fileName, reader.ReadToEnd()));
        }

        if (list.Count == 0)
            throw new InvalidOperationException("No embedded SQL migrations were found.");

        return list;
    }

    private static IEnumerable<string> SplitBatches(string sql) =>
        GoSplitter.Split(sql).Select(b => b.Trim()).Where(b => b.Length > 0);

    private sealed record MigrationScript(int Version, string Name, string Sql);
}
