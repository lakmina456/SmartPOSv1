using System.Threading;
using System.Windows;
using System.Windows.Threading;
using SmartPOSv1.Infrastructure;
using SmartPOSv1.Infrastructure.Data;
using SmartPOSv1.Services;
using SmartPOSv1.Views;

namespace SmartPOSv1;

/// <summary>
/// Application entry. Database, onboard and login run before the billing window. Billing never opens unsigned-in.
/// </summary>
public partial class App : Application
{
    /// <summary>Held while SmartPOS runs, so a second copy on this computer does not open.</summary>
    private static Mutex? _running;

    /// <summary>Lets the next copy start. Call it just before SmartPOS starts itself again.</summary>
    public static void AllowNextCopy()
    {
        _running?.Dispose();
        _running = null;
    }

    private void Application_Startup(object sender, StartupEventArgs e)
    {
        ShutdownMode = ShutdownMode.OnExplicitShutdown;
        NativeAppIcon.WatchWindows();
        // Global\: also one copy when another Windows user is signed in on this computer. The mutex is never
        // owned, only its existence counts, and Windows drops it when the program ends for any reason.
        try
        {
            _running = new Mutex(false, @"Global\SmartPOSv1.Running", out var first);
            if (!first) AllowNextCopy();
        }
        catch (UnauthorizedAccessException) { } // the running copy belongs to another Windows user
        if (_running is null)
        {
            new MessageWindow("SmartPOS", "SmartPOS is already running.", MessageKind.Info, ["OK"], 0).ShowDialog();
            Shutdown();
            return;
        }
        Access.WatchCopy();

        DispatcherUnhandledException += (_, args) =>
        {
            LogError(args.Exception);
            try
            {
                var owner = Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive) ?? Current.MainWindow;
                var box = new MessageWindow("Error", $"An unexpected error occurred.\n\n{args.Exception.Message}", MessageKind.Error, ["OK"], 0);
                if (owner is not null && owner.IsVisible) box.Owner = owner;
                box.ShowDialog();
            }
            catch (Exception boxError)
            {
                LogError(boxError);
            }
            args.Handled = true;
        };
        AppDomain.CurrentDomain.UnhandledException += (_, args) => { if (args.ExceptionObject is Exception ex) LogError(ex); };

        DatabaseSession? session = null;
        InitializingWindow.While(owner: null, BusyKind.Startup, () => session = DatabaseBootstrap.TrySaved());
        if (session is null)
            session = DatabaseBootstrap.PromptUntilReady();
        if (session is null)
        {
            Shutdown();
            return;
        }

        ProductCatalog? catalog = null;
        StoreData? store = null;
        try
        {
            InitializingWindow.While(owner: null, BusyKind.Startup, () =>
            {
                catalog = new ProductCatalog();
                store = new StoreData(catalog);
                DatabaseBootstrap.ApplySettings(session, store.Settings);
                DatabaseBootstrap.SyncMasters(session, store);
            });
        }
        catch (Exception ex)
        {
            LogError(ex);
            var box = new MessageWindow("Error", "SmartPOS could not load the database.\n\n" + ex.Message, MessageKind.Error, ["OK"], 0);
            box.ShowDialog();
            Shutdown();
            return;
        }

        if (catalog is null || store is null)
        {
            Shutdown();
            return;
        }
        DateFormatting.Track(store.Settings);
        Numpad.Attach(store);

        if (!OnboardService.IsOnboarded(store))
        {
            var onboard = new OnboardWindow(store);
            if (onboard.ShowDialog() != true)
            {
                Shutdown();
                return;
            }
        }

        var loginService = new LoginService(store);
        var reminded = false;
        while (true)
        {
            var loginWindow = new LoginWindow(loginService, switchUser: false);
            if (loginWindow.ShowDialog() != true || loginWindow.LoginName is not { } loginName)
            {
                Shutdown();
                return;
            }

            loginService.AfterSuccessfulLogin(null, loginName);

            var main = new MainWindow(catalog, store, loginService, loginName);
            MainWindow = main;
            var idleLogout = false;
            main.IdleLogoutRequested += (_, _) =>
            {
                idleLogout = true;
                main.Close();
            };
            var frame = new DispatcherFrame();
            main.Closed += (_, _) => frame.Continue = false;
            main.Show();
            if (!reminded) DatabaseActions.RemindBackup(main, store); // once for each start, not after an idle logout
            reminded = true;
            if (main.IsVisible) main.OpenStartupWindow();
            Dispatcher.PushFrame(frame);
            if (!idleLogout)
            {
                DatabaseActions.BackupOnClose(store);
                Shutdown();
                return;
            }
        }
    }

    private static void LogError(Exception ex)
    {
        try
        {
            var folder = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SmartPOSv1");
            System.IO.Directory.CreateDirectory(folder);
            System.IO.File.AppendAllText(System.IO.Path.Combine(folder, "error.log"), $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {ex}{Environment.NewLine}{Environment.NewLine}");
        }
        catch
        {
            // Logging must never take the app down.
        }
    }
}
