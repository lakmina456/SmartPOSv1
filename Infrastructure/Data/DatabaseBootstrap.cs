using System.Windows;
using SmartPOSv1.Models;
using SmartPOSv1.Views;

namespace SmartPOSv1.Infrastructure.Data;

/// <summary>
/// Startup helper: a working SmartPOS SQL Server database is required. There is no in-memory fallback.
/// </summary>
public static class DatabaseBootstrap
{
    /// <summary>Tries the saved connection. Returns null when the file is missing, disabled, or the server cannot be opened.</summary>
    public static DatabaseSession? TrySaved()
    {
        var options = ConnectionConfigStore.Load();
        if (!options.Enabled) return null;
        try
        {
            return DatabaseSession.TryAttach(options);
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Opens the Database Connection dialog until a live session is attached, or the user cancels (app then shuts down).
    /// </summary>
    public static DatabaseSession? PromptUntilReady(Window? owner = null)
    {
        var options = ConnectionConfigStore.Load();
        if (options.Enabled)
        {
            try
            {
                return DatabaseSession.TryAttach(options);
            }
            catch (Exception ex)
            {
                ShowError(owner, "Could not open the SmartPOS database.\n\n" + ex.Message +
                    "\n\nFix the connection. SmartPOS cannot start without the database.");
            }
        }

        while (true)
        {
            var dialog = new DatabaseConnectionWindow(options);
            if (owner is { IsVisible: true }) dialog.Owner = owner;
            if (dialog.ShowDialog() != true) return null;
            try
            {
                return DatabaseSession.TryAttach(dialog.ResultOptions)
                    ?? throw new InvalidOperationException("The database connection was not enabled.");
            }
            catch (Exception ex)
            {
                ShowError(owner, "Database setup failed.\n\n" + ex.Message);
                options = dialog.ResultOptions;
            }
        }
    }

    /// <summary>Load ConfigSettings into the store's AppSettings; seed defaults on first empty DB.</summary>
    public static void ApplySettings(DatabaseSession session, AppSettings settings)
    {
        ArgumentNullException.ThrowIfNull(session);
        session.SeedSettingsFromAsync(settings).GetAwaiter().GetResult();
        session.LoadSettingsIntoAsync(settings).GetAwaiter().GetResult();
    }

    /// <summary>Phase 3: sync locations, users, catalogue, customers, sales, cash, and returns with the database.</summary>
    public static void SyncMasters(DatabaseSession session, Services.StoreData store)
    {
        ArgumentNullException.ThrowIfNull(session);
        MasterDataSync.Sync(session, store);
    }

    private static void ShowError(Window? owner, string message)
    {
        var box = new MessageWindow("Error", message, MessageKind.Error, ["OK"], 0);
        if (owner is not null && owner.IsVisible) box.Owner = owner;
        box.ShowDialog();
    }
}
