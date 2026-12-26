using System.Windows;
using System.Windows.Threading;

namespace SmartPOSv1.Views;

/// <summary>Why the Initializing loader is up — picks one status line; text never changes while shown.</summary>
public enum BusyKind
{
    Startup,
    AccessCheck,
    Backup,
    Restore,
}

/// <summary>
/// HDPOS-style busy loader only: one caption ("Initializing", a backup has its own), one status line, no progress bar / multi-step chatter.
/// </summary>
public partial class InitializingWindow : Window
{
    private InitializingWindow(string status, string caption)
    {
        InitializeComponent();
        Title = CaptionText.Text = caption;
        StatusText.Text = status;
    }

    /// <summary>One line for the kind. Access checks need <paramref name="area"/> (e.g. Set-Up - Databases).</summary>
    public static string StatusFor(BusyKind kind, string? area = null) => kind switch
    {
        BusyKind.AccessCheck when !string.IsNullOrWhiteSpace(area) =>
            $"Checking for Access to \"{area}\"",
        BusyKind.AccessCheck => "Checking for Access...",
        BusyKind.Backup => "Trying to backup the database, please wait...",
        BusyKind.Restore => "Please wait...",
        _ => "Please wait...",
    };

    /// <summary>Brief access-check flash (Set-Up hub / function). No other messages.</summary>
    public static void FlashAccess(Window? owner, string area, int milliseconds = 350) =>
        Flash(owner, BusyKind.AccessCheck, area, milliseconds);

    /// <summary>Show loader with one fixed line, wait, close.</summary>
    public static void Flash(Window? owner, BusyKind kind, string? area = null, int milliseconds = 350)
    {
        var window = Create(owner, kind, area);
        window.Show();
        Wait(milliseconds);
        window.Close();
    }

    /// <summary>Show loader, run work once (status stays put), then close. For startup / backup / restore.</summary>
    public static void While(Window? owner, BusyKind kind, Action work, string? area = null, int? holdMs = null)
    {
        var window = Create(owner, kind, area);
        window.Show();
        Pump();
        try
        {
            work();
            if (holdMs is > 0) Wait(holdMs.Value);
        }
        finally
        {
            window.Close();
        }
    }

    private static InitializingWindow Create(Window? owner, BusyKind kind, string? area)
    {
        var window = new InitializingWindow(StatusFor(kind, area), kind == BusyKind.Backup ? "Database backup in progress" : "Initializing");
        if (owner is { IsVisible: true })
        {
            window.Owner = owner;
            window.WindowStartupLocation = WindowStartupLocation.CenterOwner;
        }
        else
        {
            window.WindowStartupLocation = WindowStartupLocation.CenterScreen;
        }
        return window;
    }

    private static void Wait(int milliseconds)
    {
        if (milliseconds <= 0)
        {
            Pump();
            return;
        }

        var frame = new DispatcherFrame();
        var timer = new DispatcherTimer(DispatcherPriority.Background)
        {
            Interval = TimeSpan.FromMilliseconds(milliseconds),
        };
        timer.Tick += (_, _) =>
        {
            timer.Stop();
            frame.Continue = false;
        };
        timer.Start();
        Dispatcher.PushFrame(frame);
    }

    private static void Pump() =>
        Dispatcher.CurrentDispatcher.Invoke(DispatcherPriority.Background, static () => { });
}
