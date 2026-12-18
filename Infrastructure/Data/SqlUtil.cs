using Microsoft.Data.SqlClient;

namespace SmartPOSv1.Infrastructure.Data;

internal static class SqlUtil
{
    public static object Db(string? value) => value ?? (object)DBNull.Value;
    public static object Db(DateTime? value) => value.HasValue ? value.Value : DBNull.Value;

    public static string Str(SqlDataReader r, int i) => r.IsDBNull(i) ? "" : r.GetString(i);
    public static decimal Dec(SqlDataReader r, int i) => r.IsDBNull(i) ? 0m : r.GetDecimal(i);
    public static int Int(SqlDataReader r, int i) => r.IsDBNull(i) ? 0 : r.GetInt32(i);
    public static bool Bit(SqlDataReader r, int i) => !r.IsDBNull(i) && r.GetBoolean(i);
    public static DateTime? Date(SqlDataReader r, int i) => r.IsDBNull(i) ? null : r.GetDateTime(i);
    public static Guid Guid(SqlDataReader r, int i) => r.GetGuid(i);

    public static void Add(SqlCommand cmd, string name, object? value) =>
        cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
}
