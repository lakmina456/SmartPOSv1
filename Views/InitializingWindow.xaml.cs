using System.Windows;
using System.Windows.Threading;

namespace SmartPOSv1.Views;

/// <summary>
/// HDPOS-style busy / access-check loader: blue "Initializing" caption, white body, no close button.
/// Flash for short access checks; Run for work that updates the status (startup, backup).
/// </summary>
public partial class InitializingWindow : Window
{
    public InitializingWindow(string caption, string status, bool showProgress = false)
    {
        InitializeComponent();
        CaptionText.Text = caption;
        Title = caption;
        StatusText.Text = status;
        ProgressBar.Visibility = showProgress ? Visibility.Visible : Visibility.Collapsed;
    }

    public string Status
    {
        get => StatusText.Text;
        set => StatusText.Text = value;
    }

    public double Progress
    {
        get => ProgressBar.Value;
        set
        {
            ProgressBar.Visibility = Visibility.Visible;
            ProgressBar.IsIndeterminate = false;
            ProgressBar.Value = Math.Clamp(value, 0, 100);
        }
    }

    public void SetIndeterminate(bool on)
    {
        ProgressBar.Visibility = Visibility.Visible;
        ProgressBar.IsIndeterminate = on;
    }

    /// <summary>Brief access-check flash, matching "Checking for Access to \"…\"".</summary>
    public static void FlashAccess(Window? owner, string area, int milliseconds = 380)
    {
        var status = $"Checking for Access to \"{area}\"";
        Flash(owner, "Initializing", status, milliseconds);
    }

    /// <summary>Shows the loader for a short fixed time, then closes (nested dispatcher frame).</summary>
    public static void Flash(Window? owner, string caption, string status, int milliseconds = 380)
    {
        var window = Create(owner, caption, status, showProgress: false);
        window.Show();
        Wait(window, milliseconds);
        window.Close();
    }

    /// <summary>
    /// Shows the loader, runs <paramref name="work"/> on the UI thread with a reporter for status / percent,
    /// then closes. Use for startup and Backup / Restore.
    /// </summary>
    public static void Run(Window? owner, string caption, string firstStatus, Action<Action<string, double?>> work,
        bool showProgress = false)
    {
        var window = Create(owner, caption, firstStatus, showProgress);
        window.Show();
        Pump();
        try
        {
            work((status, percent) =>
            {
                window.Status = status;
                if (percent is { } p) window.Progress = p;
                Pump();
            });
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Simulated multi-step progress with timed status lines (UI-first; no real I/O).</summary>
    public static void RunSteps(Window? owner, string caption, IReadOnlyList<(string Status, int Ms, double? Percent)> steps)
    {
        if (steps.Count == 0) return;
        var showProgress = steps.Any(s => s.Percent is not null);
        var window = Create(owner, caption, steps[0].Status, showProgress);
        if (steps[0].Percent is { } first) window.Progress = first;
        window.Show();
        foreach (var step in steps)
        {
            window.Status = step.Status;
            if (step.Percent is { } p) window.Progress = p;
            Wait(window, step.Ms);
        }
        window.Close();
    }

    private static InitializingWindow Create(Window? owner, string caption, string status, bool showProgress)
    {
        var window = new InitializingWindow(caption, status, showProgress);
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

    private static void Wait(Window window, int milliseconds)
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
        _ = window;
    }

    private static void Pump() =>
        Dispatcher.CurrentDispatcher.Invoke(DispatcherPriority.Background, static () => { });
}
