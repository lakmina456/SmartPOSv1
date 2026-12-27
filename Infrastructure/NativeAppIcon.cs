using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

namespace SmartPOSv1.Infrastructure;

/// <summary>
/// Puts the multi-size <c>Assets/app.ico</c> on each window. WPF <c>Window.Icon</c> from a PNG
/// makes Windows scale one bitmap, so the title bar and taskbar miss the hand-tuned 16–48px frames.
/// </summary>
internal static class NativeAppIcon
{
    private const int WmSetIcon = 0x0080;
    private const int IconSmall = 0;
    private const int IconBig = 1;
    private const uint ImageIcon = 1;
    private const uint LrLoadFromFile = 0x0010;

    private static string? _icoPath;
    private static IntPtr _small;
    private static IntPtr _big;
    private static int _smallPx;
    private static int _bigPx;
    private static bool _watching;

    /// <summary>Apply the shell icon to every window as it opens, and again when the DPI changes.</summary>
    public static void WatchWindows()
    {
        if (_watching) return;
        _watching = true;
        EventManager.RegisterClassHandler(typeof(Window), FrameworkElement.LoadedEvent,
            new RoutedEventHandler((_, e) =>
            {
                if (e.Source is Window window) Apply(window);
            }));
    }

    public static void Apply(Window window)
    {
        var hwnd = new WindowInteropHelper(window).Handle;
        if (hwnd == IntPtr.Zero) return;
        EnsureIcons(window);
        if (_small != IntPtr.Zero) SendMessage(hwnd, WmSetIcon, (IntPtr)IconSmall, _small);
        if (_big != IntPtr.Zero) SendMessage(hwnd, WmSetIcon, (IntPtr)IconBig, _big);
        window.DpiChanged -= OnDpiChanged;
        window.DpiChanged += OnDpiChanged;
    }

    private static void OnDpiChanged(object sender, DpiChangedEventArgs e)
    {
        if (sender is Window window) Apply(window);
    }

    private static void EnsureIcons(Window window)
    {
        var path = IcoPath();
        if (path is null) return;
        var dpi = VisualTreeHelper.GetDpi(window);
        var smallPx = Math.Max(16, (int)Math.Round(16 * dpi.DpiScaleX));
        var bigPx = Math.Max(32, (int)Math.Round(32 * dpi.DpiScaleX));
        if (_small != IntPtr.Zero && _big != IntPtr.Zero && _smallPx == smallPx && _bigPx == bigPx)
            return;

        var small = LoadImage(IntPtr.Zero, path, ImageIcon, smallPx, smallPx, LrLoadFromFile);
        var big = LoadImage(IntPtr.Zero, path, ImageIcon, bigPx, bigPx, LrLoadFromFile);
        if (small == IntPtr.Zero || big == IntPtr.Zero)
        {
            if (small != IntPtr.Zero) DestroyIcon(small);
            if (big != IntPtr.Zero) DestroyIcon(big);
            return;
        }

        if (_small != IntPtr.Zero) DestroyIcon(_small);
        if (_big != IntPtr.Zero) DestroyIcon(_big);
        _small = small;
        _big = big;
        _smallPx = smallPx;
        _bigPx = bigPx;
    }

    private static string? IcoPath()
    {
        if (_icoPath is not null && File.Exists(_icoPath)) return _icoPath;
        var info = Application.GetResourceStream(new Uri("pack://application:,,,/Assets/app.ico"));
        if (info?.Stream is null) return null;
        var dest = Path.Combine(Path.GetTempPath(), "SmartPOSv1-app.ico");
        using (info.Stream)
        using (var file = File.Create(dest))
            info.Stream.CopyTo(file);
        _icoPath = dest;
        return dest;
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern IntPtr LoadImage(IntPtr hInst, string lpszName, uint uType, int cxDesired, int cyDesired, uint fuLoad);

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool DestroyIcon(IntPtr hIcon);
}
