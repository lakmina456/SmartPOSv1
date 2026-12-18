using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace SmartPOSv1.Infrastructure.Data;

/// <summary>
/// Loads/saves <see cref="DbOptions"/> under %LocalAppData%\SmartPOSv1\connection.json.
/// SQL passwords (if any) are DPAPI-protected for the current Windows user.
/// </summary>
public static class ConnectionConfigStore
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

    public static string ConfigPath =>
        System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SmartPOSv1", "connection.json");

    public static DbOptions Load()
    {
        var path = ConfigPath;
        if (!System.IO.File.Exists(path))
            return new DbOptions();

        try
        {
            var dto = JsonSerializer.Deserialize<ConnectionDto>(System.IO.File.ReadAllText(path), JsonOptions);
            if (dto is null) return new DbOptions();

            var options = new DbOptions
            {
                Server = string.IsNullOrWhiteSpace(dto.Server) ? @".\SQLEXPRESS" : dto.Server,
                Database = string.IsNullOrWhiteSpace(dto.Database) ? "SmartPOS" : dto.Database,
                IntegratedSecurity = dto.IntegratedSecurity,
                UserId = dto.UserId,
                Encrypt = dto.Encrypt,
                TrustServerCertificate = dto.TrustServerCertificate,
                ConnectTimeoutSeconds = dto.ConnectTimeoutSeconds > 0 ? dto.ConnectTimeoutSeconds : 15,
                CommandTimeoutSeconds = dto.CommandTimeoutSeconds > 0 ? dto.CommandTimeoutSeconds : 60,
                Pooling = dto.Pooling,
                Enabled = dto.Enabled,
            };
            if (!string.IsNullOrEmpty(dto.PasswordProtectedBase64))
                options.Password = Unprotect(dto.PasswordProtectedBase64);
            return options;
        }
        catch
        {
            return new DbOptions();
        }
    }

    public static void Save(DbOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        var folder = System.IO.Path.GetDirectoryName(ConfigPath)!;
        System.IO.Directory.CreateDirectory(folder);

        var dto = new ConnectionDto
        {
            Server = options.Server,
            Database = options.Database,
            IntegratedSecurity = options.IntegratedSecurity,
            UserId = options.UserId,
            Encrypt = options.Encrypt,
            TrustServerCertificate = options.TrustServerCertificate,
            ConnectTimeoutSeconds = options.ConnectTimeoutSeconds,
            CommandTimeoutSeconds = options.CommandTimeoutSeconds,
            Pooling = options.Pooling,
            Enabled = options.Enabled,
            PasswordProtectedBase64 = options.IntegratedSecurity || string.IsNullOrEmpty(options.Password)
                ? null
                : Protect(options.Password),
        };
        System.IO.File.WriteAllText(ConfigPath, JsonSerializer.Serialize(dto, JsonOptions), Encoding.UTF8);
    }

    private static string Protect(string plain)
    {
        var bytes = Encoding.UTF8.GetBytes(plain);
        var protectedBytes = ProtectedData.Protect(bytes, optionalEntropy: null, scope: DataProtectionScope.CurrentUser);
        return Convert.ToBase64String(protectedBytes);
    }

    private static string Unprotect(string base64)
    {
        var protectedBytes = Convert.FromBase64String(base64);
        var bytes = ProtectedData.Unprotect(protectedBytes, optionalEntropy: null, scope: DataProtectionScope.CurrentUser);
        return Encoding.UTF8.GetString(bytes);
    }

    private sealed class ConnectionDto
    {
        public string Server { get; set; } = @".\SQLEXPRESS";
        public string Database { get; set; } = "SmartPOS";
        public bool IntegratedSecurity { get; set; } = true;
        public string? UserId { get; set; }
        public string? PasswordProtectedBase64 { get; set; }
        public bool Encrypt { get; set; } = true;
        public bool TrustServerCertificate { get; set; } = true;
        public int ConnectTimeoutSeconds { get; set; } = 15;
        public int CommandTimeoutSeconds { get; set; } = 60;
        public bool Pooling { get; set; } = true;
        public bool Enabled { get; set; }
    }
}
