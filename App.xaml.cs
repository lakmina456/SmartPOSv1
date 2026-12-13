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
}
