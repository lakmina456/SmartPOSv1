using System.Security.Cryptography;
using System.Text;

namespace SmartPOSv1.Infrastructure.Data;

/// <summary>
/// PBKDF2 password hashing for Logins (Phase 3). Never store plaintext like the original Password column.
/// Format: <c>pbkdf2$iterations$saltBase64$hashBase64</c>. Old employee hashes are uppercase SHA-256 hex
/// and are rewritten as PBKDF2 after a successful login.
/// </summary>
public static class PasswordHasher
{
    private const int Iterations = 100_000;
    private const int SaltSize = 16;
    private const int KeySize = 32;

    public static string Hash(string password)
    {
        ArgumentException.ThrowIfNullOrEmpty(password);
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var hash = Pbkdf2(password, salt, Iterations, KeySize);
        return $"pbkdf2${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }

    public static bool IsPbkdf2(string encoded) =>
        encoded.StartsWith("pbkdf2$", StringComparison.Ordinal);

    public static bool Verify(string password, string encoded)
    {
        if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(encoded)) return false;
        if (!IsPbkdf2(encoded)) return VerifyLegacySha256(password, encoded);
        var parts = encoded.Split('$');
        if (parts.Length != 4 || parts[0] != "pbkdf2") return false;
        if (!int.TryParse(parts[1], out var iterations) || iterations < 1) return false;
        byte[] salt, expected;
        try
        {
            salt = Convert.FromBase64String(parts[2]);
            expected = Convert.FromBase64String(parts[3]);
        }
        catch
        {
            return false;
        }

        var actual = Pbkdf2(password, salt, iterations, expected.Length);
        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }

    public static bool VerifyLegacySha256(string password, string encoded)
    {
        if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(encoded) || IsPbkdf2(encoded)) return false;
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(password)));
        return hash.Equals(encoded, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>A one-time recovery code shown once after onboard (not a license key).</summary>
    public static string NewRecoveryCode()
    {
        const string alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
        var bytes = RandomNumberGenerator.GetBytes(12);
        var chars = new char[14];
        var n = 0;
        for (var i = 0; i < 12; i++)
        {
            if (i is 4 or 8) chars[n++] = '-';
            chars[n++] = alphabet[bytes[i] % alphabet.Length];
        }
        return new string(chars);
    }

    private static byte[] Pbkdf2(string password, byte[] salt, int iterations, int keySize) =>
        Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, keySize);
}
