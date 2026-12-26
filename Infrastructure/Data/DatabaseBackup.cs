using System.IO;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace SmartPOSv1.Infrastructure.Data;

/// <summary>
/// Writes the database to a .bak file and puts one back. SQL Server's own service writes and reads the file, and that account cannot
/// open the user's folders, so the file always goes through a small folder both may use (<see cref="Exchange"/>).
/// </summary>
public static class DatabaseBackup
{
    public const string FileFilter = "Database Backup Files (*.bak)|*.bak";

    /// <summary>Backs the database up to <paramref name="path"/> and checks the file. An older file there stays until the new one is complete.</summary>
    public static void Save(DatabaseSession session, string path)
    {
        using var master = session.Factory.CreateOpenMasterConnection();
        RequireLocalServer(master);
        var staged = Path.Combine(Exchange(master), $"{Guid.NewGuid():N}.bak");
        var partial = path + ".part";
        try
        {
            // COPY_ONLY: a shop with its own backup plan keeps its chain of differential backups.
            Run(master, "BACKUP DATABASE @db TO DISK = @file WITH COPY_ONLY, FORMAT, INIT, CHECKSUM; RESTORE VERIFYONLY FROM DISK = @file WITH CHECKSUM",
                ("@db", session.Options.Database), ("@file", staged));
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.Copy(staged, partial, overwrite: true);
            File.Move(partial, path, overwrite: true);
        }
        finally
        {
            TryDelete(staged);
            TryDelete(partial);
        }
    }

    /// <summary>A backup in <paramref name="folder"/>, named by its time as the original names it; only the newest <paramref name="keep"/> of these files stay.</summary>
    public static string SaveDated(DatabaseSession session, string folder, int keep)
    {
        var name = FileName(session);
        var path = Path.Combine(folder, $"{name} - {DateTime.Now:yyyy-MM-dd HH-mm-ss-fff}.bak");
        Save(session, path);
        var own = new Regex($@"^{Regex.Escape(name)} - \d{{4}}-\d\d-\d\d \d\d-\d\d-\d\d-\d{{3}}\.bak$", RegexOptions.IgnoreCase);
        foreach (var old in Directory.GetFiles(folder, "*.bak").Where(f => own.IsMatch(Path.GetFileName(f)))
                     .OrderByDescending(Path.GetFileName, StringComparer.OrdinalIgnoreCase).Skip(Math.Max(1, keep)))
            TryDelete(old);
        return path;
    }

    /// <summary>
    /// Replaces the database with the one in <paramref name="path"/>. The file is restored beside the current database and checked first;
    /// then the current one is backed up to <paramref name="safetyFolder"/> and the two change places. Until that moment a failure
    /// changes nothing. The session's memory is stale afterwards, so the app must start again. Returns the safety backup.
    /// </summary>
    public static string Restore(DatabaseSession session, string path, string safetyFolder)
    {
        var database = session.Options.Database;
        var stamp = DateTime.Now.ToString("yyyyMMdd_HHmmssfff");
        string restored = $"{database}_restoring_{stamp}", replaced = $"{database}_replaced_{stamp}";
        using var master = session.Factory.CreateOpenMasterConnection();
        RequireLocalServer(master);
        RequireAlone(master, database);
        var staged = Path.Combine(Exchange(master), $"{Guid.NewGuid():N}.bak");
        var swapped = false;
        try
        {
            File.Copy(path, staged);
            RestoreAs(session, master, staged, restored, $"{FileName(session)}_{stamp}");
            RequireSmartPos(master, restored);

            var safety = Path.Combine(safetyFolder, $"{FileName(session)}_before_restore_{stamp}.bak");
            Save(session, safety);

            SqlConnection.ClearAllPools();
            Run(master, $"ALTER DATABASE {Quote(database)} SET SINGLE_USER WITH ROLLBACK IMMEDIATE; ALTER DATABASE {Quote(database)} MODIFY NAME = {Quote(replaced)}");
            try
            {
                Run(master, $"ALTER DATABASE {Quote(restored)} MODIFY NAME = {Quote(database)}");
                swapped = true;
            }
            catch
            {
                Run(master, $"ALTER DATABASE {Quote(replaced)} MODIFY NAME = {Quote(database)}; ALTER DATABASE {Quote(database)} SET MULTI_USER");
                throw;
            }
            // The old data is in the safety backup. A database that cannot be dropped now does no harm under its new name.
            TryDrop(master, replaced);
            return safety;
        }
        catch (SqlException) when (!swapped && !IsOnline(master, database))
        {
            // The first rename failed after SINGLE_USER: open the database again before the error is shown.
            Run(master, $"IF DB_ID(@db) IS NOT NULL ALTER DATABASE {Quote(database)} SET MULTI_USER", ("@db", database));
            throw;
        }
        finally
        {
            if (!swapped) TryDrop(master, restored);
            TryDelete(staged);
        }
    }

    private static void RestoreAs(DatabaseSession session, SqlConnection master, string file, string name, string fileName)
    {
        // The new files go where the current ones are.
        string dataFolder = "", logFolder = "";
        using (var current = session.Factory.CreateOpenConnection())
        using (var cmd = current.CreateCommand())
        {
            cmd.CommandText = "SELECT type, physical_name FROM sys.database_files ORDER BY file_id";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var folder = Path.GetDirectoryName(reader.GetString(1)) ?? "";
                if (reader.GetByte(0) == 1) { if (logFolder.Length == 0) logFolder = folder; }
                else if (dataFolder.Length == 0) dataFolder = folder;
            }
        }

        var parameters = new List<(string, object)> { ("@db", name), ("@file", file) };
        var moves = new List<string>();
        using (var cmd = master.CreateCommand())
        {
            cmd.CommandText = "RESTORE FILELISTONLY FROM DISK = @file";
            cmd.CommandTimeout = 0;
            cmd.Parameters.AddWithValue("@file", file);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var i = moves.Count;
                var isLog = reader.GetString(reader.GetOrdinal("Type")) == "L";
                parameters.Add(($"@n{i}", reader.GetString(reader.GetOrdinal("LogicalName"))));
                parameters.Add(($"@p{i}", Path.Combine(isLog ? logFolder : dataFolder, $"{fileName}_{i}{(isLog ? ".ldf" : i == 0 ? ".mdf" : ".ndf")}")));
                moves.Add($"MOVE @n{i} TO @p{i}");
            }
        }
        Run(master, $"RESTORE DATABASE @db FROM DISK = @file WITH {string.Join(", ", moves)}", [.. parameters]);
    }

    private static void RequireSmartPos(SqlConnection master, string database)
    {
        var table = $"{Quote(database)}.dbo.SchemaVersion";
        if (Scalar(master, "SELECT OBJECT_ID(@t, N'U')", ("@t", table)) is not int)
            throw new InvalidOperationException("The file is not a SmartPOS database backup.");
        var version = Convert.ToInt32(Scalar(master, $"SELECT ISNULL(MAX(Version), 0) FROM {table}"));
        if (version == 0) throw new InvalidOperationException("The file is not a SmartPOS database backup.");
        if (version > DbMigrator.LatestVersion)
            throw new InvalidOperationException("The backup was made by a newer version of SmartPOS. Update SmartPOS first.");
    }

    private static void RequireLocalServer(SqlConnection master)
    {
        var server = Scalar(master, "SELECT CAST(SERVERPROPERTY('MachineName') AS nvarchar(128))") as string ?? "";
        if (!server.Equals(Environment.MachineName, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException($"The database is on the computer {server}. Do this on that computer.");
    }

    /// <summary>Another till with this database open would go on with the old data. SQL Server lists it only while it is connected.</summary>
    private static void RequireAlone(SqlConnection master, string database)
    {
        if (Scalar(master, """
            SELECT TOP 1 host_name FROM sys.dm_exec_sessions
            WHERE database_id = DB_ID(@db) AND program_name = N'SmartPOS' AND NOT (host_name = HOST_NAME() AND host_process_id = @pid)
            """, ("@db", database), ("@pid", Environment.ProcessId)) is string host)
            throw new InvalidOperationException($"SmartPOS is also open on {host}. Close it there first.");
    }

    /// <summary>A folder of this user that the SQL Server service may use too.</summary>
    private static string Exchange(SqlConnection master)
    {
        var folder = Directory.CreateDirectory(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SmartPOSv1", "Backup"));
        var instance = Scalar(master, "SELECT CAST(SERVERPROPERTY('InstanceName') AS nvarchar(128))") as string;
        try
        {
            var service = new NTAccount("NT SERVICE", instance is null ? "MSSQLSERVER" : $"MSSQL${instance}").Translate(typeof(SecurityIdentifier));
            var access = folder.GetAccessControl();
            access.AddAccessRule(new FileSystemAccessRule(service, FileSystemRights.Modify,
                InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
            folder.SetAccessControl(access);
        }
        catch (IdentityNotMappedException)
        {
            // LocalDB has no service: it runs as this user.
        }
        return folder.FullName;
    }

    private static string FileName(DatabaseSession session) => string.Join("_", session.Options.Database.Split(Path.GetInvalidFileNameChars()));

    private static string Quote(string name) => $"[{name.Replace("]", "]]")}]";

    private static bool IsOnline(SqlConnection master, string database) =>
        Scalar(master, "SELECT CASE WHEN user_access = 0 THEN 1 END FROM sys.databases WHERE name = @db", ("@db", database)) is int;

    private static void TryDrop(SqlConnection master, string database)
    {
        try { Run(master, $"IF DB_ID(@db) IS NOT NULL DROP DATABASE {Quote(database)}", ("@db", database)); }
        catch (SqlException) { }
    }

    private static void TryDelete(string path)
    {
        try { File.Delete(path); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
    }

    private static void Run(SqlConnection connection, string sql, params (string Name, object Value)[] parameters)
    {
        using var cmd = Command(connection, sql, parameters);
        cmd.ExecuteNonQuery();
    }

    private static object? Scalar(SqlConnection connection, string sql, params (string Name, object Value)[] parameters)
    {
        using var cmd = Command(connection, sql, parameters);
        return cmd.ExecuteScalar();
    }

    private static SqlCommand Command(SqlConnection connection, string sql, (string Name, object Value)[] parameters)
    {
        var cmd = connection.CreateCommand();
        cmd.CommandText = sql;
        cmd.CommandTimeout = 0; // a large database takes as long as it takes
        foreach (var (name, value) in parameters) cmd.Parameters.AddWithValue(name, value);
        return cmd;
    }
}
