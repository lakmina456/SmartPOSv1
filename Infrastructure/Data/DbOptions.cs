namespace SmartPOSv1.Infrastructure.Data;

/// <summary>
/// SQL Server connection settings for SmartPOS. Defaults suit a local 2012 Express instance
/// (`.\SQLEXPRESS`) with Windows Integrated auth. Secrets never live in source — see
/// <see cref="ConnectionConfigStore"/>.
/// </summary>
public sealed class DbOptions
{
    public string Server { get; set; } = @".\SQLEXPRESS";
    public string Database { get; set; } = "SmartPOS";
    public bool IntegratedSecurity { get; set; } = true;
    public string? UserId { get; set; }
    public string? Password { get; set; }

    /// <summary>Microsoft.Data.SqlClient defaults Encrypt=True; SQL 2012 often needs TrustServerCertificate.</summary>
    public bool Encrypt { get; set; } = true;

    public bool TrustServerCertificate { get; set; } = true;
    public int ConnectTimeoutSeconds { get; set; } = 15;
    public int CommandTimeoutSeconds { get; set; } = 60;
    public bool Pooling { get; set; } = true;

    /// <summary>When false, startup asks for Database Connection. SmartPOS does not open billing without SQL.</summary>
    public bool Enabled { get; set; }

    public string BuildConnectionString(bool includeInitialCatalog = true)
    {
        var b = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder
        {
            DataSource = Server,
            IntegratedSecurity = IntegratedSecurity,
            Encrypt = Encrypt,
            TrustServerCertificate = TrustServerCertificate,
            ConnectTimeout = ConnectTimeoutSeconds,
            Pooling = Pooling,
            PersistSecurityInfo = false,
            ApplicationName = "SmartPOS",
        };
        if (includeInitialCatalog && !string.IsNullOrWhiteSpace(Database))
            b.InitialCatalog = Database;
        if (!IntegratedSecurity)
        {
            b.UserID = UserId ?? "";
            b.Password = Password ?? "";
        }
        return b.ConnectionString;
    }
}
