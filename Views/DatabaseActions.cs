using System.Globalization;
using System.IO;
using System.Windows;
using Microsoft.Data.SqlClient;
using Microsoft.Win32;
using SmartPOSv1.Infrastructure.Data;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>Backup Database, Restore Database and the backup when the app closes, with the original's boxes (tutorials D629, D571, D148).</summary>
public static class DatabaseActions
{
    private const string RestoreWarning = "Database Restore Warning";
    private const string LastBackupKey = "bak.last";
    private const string LastBackupFormat = "yyyy-MM-dd HH:mm:ss";

    /// <summary>Asks for a file and backs the database up to it. False when the user cancels or it fails.</summary>
    public static bool Backup(Window owner, StoreData store)
    {
        if (!Access.Allows(owner, store, "Database - Backup") || Session(owner) is not { } session) return false;
        var dialog = new SaveFileDialog { Title = "Save Database backup file as", Filter = DatabaseBackup.FileFilter, InitialDirectory = Folder(store) };
        if (dialog.ShowDialog(owner) != true) return false;
        if (Try(owner, BusyKind.Backup, () => DatabaseBackup.Save(session, dialog.FileName)) is { } error)
        {
            MessageWindow.ShowInfo(owner, "Error", $"Could not save database backup.\n\n{error}");
            return false;
        }
        NoteBackup(session, store);
        MessageWindow.ShowInfo(owner, "Success", "Database is backed up successfully.");
        return true;
    }

    /// <summary>Replaces the database with the one in a backup file and starts SmartPOS again.</summary>
    public static void Restore(Window owner, StoreData store)
    {
        if (!Access.Allows(owner, store, "Database - Restore") || Session(owner) is not { } session) return;
        if (!Warn(owner, "You will lose all current data after \"Restoring the database\". The application will work according to the data in the file you are restoring from.\n" +
                         "You should take a backup of your current database before restoring if you have not done so already.\n\nAre you sure to Proceed?")) return;
        var dialog = new OpenFileDialog { Title = "Restore Database from file", Filter = DatabaseBackup.FileFilter, InitialDirectory = Folder(store) };
        if (dialog.ShowDialog(owner) != true) return;
        if (!Warn(owner, "You will lose all current data after \"Restoring the database\".\n\n" +
                         $"The application will work according to the data in \"{dialog.FileName}\".\n\nAre you sure to Proceed?")) return;
        if (Try(owner, BusyKind.Restore, () => DatabaseBackup.Restore(session, dialog.FileName, store.Settings.Get("bak.folder"))) is { } error)
        {
            MessageWindow.ShowInfo(owner, "Error", $"Could not restore the database. Your current data has not changed.\n\n{error}");
            return;
        }
        DatabaseSession.Clear(); // what is in memory belongs to the replaced database: nothing may be saved any more
        MessageWindow.ShowInfo(owner, "Restore Success",
            "Database is restored successfully. You will need to now restart the application. Click OK button to close \"SmartPOS\" now.");
        App.AllowNextCopy();
        if (Environment.ProcessPath is { } app) System.Diagnostics.Process.Start(app);
        Application.Current.Shutdown();
    }

    /// <summary>Settings > Backup > "Backup on Application is Close".</summary>
    public static void BackupOnClose(StoreData store)
    {
        if (!store.Settings.Flag("bak.on_close") || DatabaseSession.Current is not { } session) return;
        if (Try(null, BusyKind.Backup, () => DatabaseBackup.SaveDated(session, store.Settings.Get("bak.folder"), (int)store.Settings.Number("bak.keep"))) is { } error)
            new MessageWindow("Error", $"Could not save database backup.\n\n{error}", MessageKind.Error, ["OK"], 0).ShowDialog();
        else NoteBackup(session, store);
    }

    /// <summary>
    /// Settings > General > "Remind Database Backup": offers a backup when the last one was made before yesterday.
    /// The original's own box and interval are not known (E-139).
    /// </summary>
    public static void RemindBackup(Window owner, StoreData store)
    {
        if (!store.Settings.RemindBackup || !store.May("Database - Backup")) return;
        var made = DateTime.TryParseExact(store.Settings.Get(LastBackupKey), LastBackupFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var last);
        if (made && last >= DateTime.Today.AddDays(-1)) return;
        var box = new MessageWindow("Backup Database", (made ? $"The database was last backed up on {last:d}." : "The database has not been backed up yet.") +
            "\n\nDo you want to back it up now?", MessageKind.Question, ["Yes", "No"], 0) { Owner = owner };
        box.ShowDialog();
        if (box.Choice == 0) Backup(owner, store);
    }

    /// <summary>Keeps the time for the reminder. The backup itself is good when this fails: the reminder then only comes too early.</summary>
    private static void NoteBackup(DatabaseSession session, StoreData store)
    {
        var now = DateTime.Now.ToString(LastBackupFormat, CultureInfo.InvariantCulture);
        store.Settings.Set(LastBackupKey, now);
        try { session.Settings.UpsertAsync(LastBackupKey, now).GetAwaiter().GetResult(); }
        catch (SqlException) { }
    }

    private static bool Warn(Window owner, string message)
    {
        var box = new MessageWindow(RestoreWarning, message, MessageKind.Warning, ["Yes", "No"], 0) { Owner = owner };
        box.ShowDialog();
        return box.Choice == 0;
    }

    private static DatabaseSession? Session(Window owner)
    {
        if (DatabaseSession.Current is { } session) return session;
        MessageWindow.ShowInfo(owner, "Error", "The database is not connected.");
        return null;
    }

    private static string Folder(StoreData store) => store.Settings.Get("bak.folder") is var folder && Directory.Exists(folder) ? folder : "";

    /// <summary>Runs the work behind the waiting box. The reason when it failed, or null.</summary>
    private static string? Try(Window? owner, BusyKind kind, Action work)
    {
        try
        {
            InitializingWindow.While(owner, kind, work);
            return null;
        }
        catch (Exception ex) when (ex is SqlException or IOException or UnauthorizedAccessException or InvalidOperationException or ArgumentException or NotSupportedException)
        {
            return ex.Message;
        }
    }
}
