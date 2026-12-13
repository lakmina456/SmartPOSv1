using System.Windows;
using SmartPOSv1.Views;

namespace SmartPOSv1;

/// <summary>
/// Application entry. Shows the HDPOS-style Initializing loader while the billing screen is built, then opens MainWindow.
/// </summary>
public partial class App : Application
{
    private void Application_Startup(object sender, StartupEventArgs e)
    {
        MainWindow? main = null;
        InitializingWindow.Run(
            owner: null,
            caption: "Initializing",
            firstStatus: "Starting SmartPOS...",
            work: report =>
            {
                report("Loading product catalog...", null);
                report("Preparing billing screen...", null);
                main = new MainWindow();
                report("Opening billing screen...", null);
            });

        if (main is null)
        {
            Shutdown();
            return;
        }

        MainWindow = main;
        main.Show();
    }
}
