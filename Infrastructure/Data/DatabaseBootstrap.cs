using System.Windows;
using SmartPOSv1.Models;
using SmartPOSv1.Views;

namespace SmartPOSv1.Infrastructure.Data;

/// <summary>
/// Startup helper: load saved connection, migrate, attach <see cref="DatabaseSession"/>.
/// In-memory mode remains the default until a connection is saved with Enabled=true.
/// </summary>
public static class DatabaseBootstrap
{
    /// <summary>
    /// Called before MainWindow is shown. Returns the session when the database is ready; otherwise null
    /// (app continues with in-memory StoreData as today).
    /// </summary>
    public static DatabaseSession? Initialize(Window? owner = null, bool promptIfMissing = true)
    {
        var options = ConnectionConfigStore.Load();
        if (!options.Enabled)
        {
            if (!promptIfMissing) return null;
            return PromptAndAttach(owner, options);
        }

        try
        {
            return DatabaseSession.TryAttach(options);
        }
        catch (Exception ex)
        {
            ShowError(owner,
                "Could not open the SmartPOS database.\n\n" + ex.Message +
                "\n\nYou can fix the connection or continue without a database.");
            return PromptAndAttach(owner, options);
        }
    }

    /// <summary>Load ConfigSettings into the store's AppSettings; seed defaults on first empty DB.</summary>
    public static void ApplySettings(DatabaseSession? session, AppSettings settings)
    {
        if (session is null) return;
        try
        {
            session.SeedSettingsFromAsync(settings).GetAwaiter().GetResult();
            session.LoadSettingsIntoAsync(settings).GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            ShowError(null, "Database settings could not be loaded.\n\n" + ex.Message);
        }
    }

    /// <summary>Phase 3: sync locations, users, catalogue, customers, sales, cash, and returns with the database.</summary>
    public static void SyncMasters(DatabaseSession? session, Services.StoreData store)
    {
        if (session is null) return;
        try
        {
            MasterDataSync.Sync(session, store);
        }
        catch (Exception ex)
        {
            ShowError(null, "Database master data could not be synced.\n\n" + ex.Message);
        }
    }

    private static DatabaseSession? PromptAndAttach(Window? owner, DbOptions initial)
    {
        var dialog = new DatabaseConnectionWindow(initial);
        if (owner is not null && owner.IsVisible) dialog.Owner = owner;
        var ok = dialog.ShowDialog() == true;
        if (!ok) return null;
        try
        {
            return DatabaseSession.TryAttach(dialog.ResultOptions);
        }
        catch (Exception ex)
        {
            ShowError(owner, "Database setup failed.\n\n" + ex.Message);
            return null;
        }
    }

    private static void ShowError(Window? owner, string message)
    {
        var box = new MessageWindow("Error", message, MessageKind.Error, ["OK"], 0);
        if (owner is not null && owner.IsVisible) box.Owner = owner;
        box.ShowDialog();
    }
}
