using System.Windows;
using SmartPOSv1.Views;

namespace SmartPOSv1;

/// <summary>
/// Application entry. Shows the Initializing loader once while the billing screen is built, then opens MainWindow.
/// </summary>
public partial class App : Application
{
    private void Application_Startup(object sender, StartupEventArgs e)
    {
        // ui-review 5.2: an unexpected error is logged and shown in the Error box, and the app stays open
        // so the bill on screen is not lost.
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

        MainWindow? main = null;
        InitializingWindow.While(owner: null, BusyKind.Startup, () => main = new MainWindow());

        if (main is null)
        {
            Shutdown();
            return;
        }

        MainWindow = main;
        main.Show();
    }

    /// <summary>Appends the error to %LocalAppData%\SmartPOSv1\error.log. Never throws.</summary>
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
