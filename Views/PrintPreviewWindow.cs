using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>
/// Print preview (14_Reports/0102, 0103; 15_XML4_Invoice_Format_Test/0129, 0130; 16_Barcode_Printing/0138, 0139),
/// opened maximized. Tool bar: Print, the zoom list, the one / two / three / four / six page views and Close; at the
/// right "Page" with a number box and up / down arrows. The pages sit on a grey ground, white with a shadow.
/// Keys: Ctrl+P print, PageUp / PageDown page, Ctrl+plus / Ctrl+minus zoom, Esc close.
/// Built in code, so it has no XAML file.
/// </summary>
public sealed class PrintPreviewWindow : Window
{
    private static readonly string[] Zooms = ["Auto", "500%", "200%", "150%", "100%", "75%", "50%", "25%", "10%"];
    private readonly Func<IReadOnlyList<FrameworkElement>> _render;
    private readonly string _printer;
    private readonly IReadOnlyList<FrameworkElement> _pages;
    private readonly UniformGrid _sheet = new() { Margin = new Thickness(10) };
    private readonly ScrollViewer _scroll;
    private readonly ComboBox _zoom;
    private readonly TextBox _pageBox;
    private readonly ScaleTransform _scale = new(1, 1);
    private int _first;
    private int _perView = 1;

    public PrintPreviewWindow(string title, Func<IReadOnlyList<FrameworkElement>> render, string printer)
    {
        _render = render;
        _printer = printer;
        _pages = render();
        Title = $"Print preview - {title}";
        WindowState = WindowState.Maximized;
        Width = 900;
        Height = 700;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        FontFamily = (FontFamily)FindResource("UiFont");
        FontSize = 12;
        Background = SystemColors.ControlBrush;

        // ----- tool bar -----
        var bar = new DockPanel { Height = 28, LastChildFill = false, Background = SystemColors.ControlBrush };
        var left = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(2, 2, 0, 2) };
        left.Children.Add(ReportParameterWindow.SmallTile("rp_preview_print", "Print (Ctrl+P)", (_, _) => Print(), true, 24));
        _zoom = new ComboBox { Width = 66, Height = 22, Margin = new Thickness(4, 0, 6, 0), IsEditable = true, ToolTip = "Zoom" };
        foreach (var z in Zooms) _zoom.Items.Add(z);
        _zoom.SelectedIndex = 0;
        _zoom.SelectionChanged += (_, _) => ApplyZoom();
        _zoom.LostFocus += (_, _) => ApplyZoom();
        _zoom.KeyDown += (_, e) => { if (e.Key == Key.Enter) ApplyZoom(); };
        left.Children.Add(_zoom);
        foreach (var n in new[] { 1, 2, 3, 4, 6 })
        {
            var count = n;
            left.Children.Add(PagesButton(count, $"{(count == 1 ? "One page" : $"{count} pages")}", () => SetPerView(count)));
        }
        var close = new Button { Content = "Close", Height = 22, Padding = new Thickness(8, 0, 8, 0), Margin = new Thickness(8, 0, 0, 0), IsCancel = true };
        close.SetResourceReference(StyleProperty, "WinButton");
        close.Click += (_, _) => Close();
        left.Children.Add(close);
        bar.Children.Add(left);

        var right = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 3, 6, 3) };
        right.Children.Add(new TextBlock { Text = "Page", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 4, 0) });
        _pageBox = new TextBox { Width = 36, Text = "1", HorizontalContentAlignment = HorizontalAlignment.Right, VerticalContentAlignment = VerticalAlignment.Center };
        _pageBox.KeyDown += (_, e) => { if (e.Key == Key.Enter) GoTo(_pageBox.Text); };
        _pageBox.LostFocus += (_, _) => GoTo(_pageBox.Text);
        right.Children.Add(_pageBox);
        var spin = new StackPanel { Width = 16 };
        spin.Children.Add(SpinButton("▲", () => Move(1)));
        spin.Children.Add(SpinButton("▼", () => Move(-1)));
        right.Children.Add(spin);
        DockPanel.SetDock(right, Dock.Right);
        bar.Children.Add(right);

        // ----- pages -----
        _sheet.LayoutTransform = _scale;
        _scroll = new ScrollViewer
        {
            Background = new SolidColorBrush(Color.FromRgb(0xAB, 0xAB, 0xAB)),
            HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            Content = new Grid { Children = { _sheet }, HorizontalAlignment = HorizontalAlignment.Center },
            Focusable = true,
        };
        _scroll.SizeChanged += (_, _) => { if (_zoom.SelectedIndex == 0) ApplyZoom(); };

        var root = new DockPanel();
        DockPanel.SetDock(bar, Dock.Top);
        root.Children.Add(bar);
        root.Children.Add(_scroll);
        Content = root;

        PreviewKeyDown += Window_PreviewKeyDown;
        Loaded += (_, _) =>
        {
            ShowPages();
            _scroll.Focus();
        };
    }

    private int PageCount => _pages.Count;

    private void ShowPages()
    {
        _sheet.Children.Clear();
        foreach (var page in _pages)
            if (page.Parent is Border b) b.Child = null;
        _first = Math.Clamp(_first, 0, Math.Max(0, PageCount - 1));
        var shown = _pages.Skip(_first).Take(_perView).ToList();
        _sheet.Columns = _perView switch { 1 => 1, 2 => 2, 3 => 3, 4 => 2, _ => 3 };
        _sheet.Rows = _perView is 4 or 6 ? 2 : 1;
        foreach (var page in shown)
        {
            _sheet.Children.Add(new Border
            {
                Child = page,
                Background = Brushes.White,
                Margin = new Thickness(10),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Top,
                Effect = new DropShadowEffect { ShadowDepth = 3, BlurRadius = 4, Opacity = 0.5, Color = Colors.Black },
            });
        }
        _pageBox.Text = (_first + 1).ToString(CultureInfo.CurrentCulture);
        ApplyZoom();
    }

    private void ApplyZoom()
    {
        double factor;
        var text = (_zoom.Text ?? "Auto").Trim();
        if (text.Length == 0 || text.Equals("Auto", StringComparison.OrdinalIgnoreCase))
        {
            // Auto: the shown pages fit the window, as the reference opens (0102).
            var pageW = _pages.Count == 0 ? 794 : _pages.Max(p => p.Width);
            var pageH = _pages.Count == 0 ? 1123 : _pages.Max(p => p.Height);
            var cols = _sheet.Columns == 0 ? 1 : _sheet.Columns;
            var rows = _sheet.Rows == 0 ? 1 : _sheet.Rows;
            var w = cols * (pageW + 20) + 20;
            var h = rows * (pageH + 20) + 20;
            var viewW = Math.Max(100, _scroll.ActualWidth - 20);
            var viewH = Math.Max(100, _scroll.ActualHeight - 4);
            factor = Math.Min(viewW / w, viewH / h);
            // A roll receipt is long and narrow: fit its width, not its 11 inch length.
            if (pageH > pageW * 2.5) factor = Math.Min(viewW / w, 1.5);
        }
        else if (!double.TryParse(text.TrimEnd('%'), NumberStyles.Float, CultureInfo.CurrentCulture, out var percent) || percent <= 0)
        {
            return;
        }
        else
        {
            factor = Math.Clamp(percent, 5, 1000) / 100;
        }
        _scale.ScaleX = _scale.ScaleY = factor;
    }

    private void SetPerView(int count)
    {
        _perView = count;
        ShowPages();
    }

    private void Move(int step)
    {
        var next = Math.Clamp(_first + step, 0, Math.Max(0, PageCount - 1));
        if (next == _first) return;
        _first = next;
        ShowPages();
    }

    private void GoTo(string text)
    {
        if (int.TryParse(text, NumberStyles.Integer, CultureInfo.CurrentCulture, out var n) && n >= 1 && n <= PageCount && n - 1 != _first)
        {
            _first = n - 1;
            ShowPages();
        }
        else
        {
            _pageBox.Text = (_first + 1).ToString(CultureInfo.CurrentCulture);
        }
    }

    private void Print()
    {
        if (ReportPrinting.Print(_render, _printer, Title) is { } failed)
            MessageWindow.ShowWarning(this, Title, $"The report was not printed. {failed}");
    }

    private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        var ctrl = Keyboard.Modifiers == ModifierKeys.Control;
        if (e.Key == Key.Escape)
        {
            Close();
        }
        else if (ctrl && e.Key == Key.P)
        {
            Print();
        }
        else if (e.Key == Key.PageDown && e.OriginalSource is not TextBox)
        {
            Move(_perView);
        }
        else if (e.Key == Key.PageUp && e.OriginalSource is not TextBox)
        {
            Move(-_perView);
        }
        else if (ctrl && e.Key is Key.OemPlus or Key.Add)
        {
            _zoom.Text = $"{Math.Round(_scale.ScaleX * 125)}%";
            ApplyZoom();
        }
        else if (ctrl && e.Key is Key.OemMinus or Key.Subtract)
        {
            _zoom.Text = $"{Math.Round(_scale.ScaleX * 80)}%";
            ApplyZoom();
        }
        else
        {
            return;
        }
        e.Handled = true;
    }

    /// <summary>A page-view button: small white pages in a 2 x 3 grid, as the reference's icons.</summary>
    private static Button PagesButton(int count, string toolTip, Action click)
    {
        var (cols, rows) = count switch { 1 => (1, 1), 2 => (2, 1), 3 => (3, 1), 4 => (2, 2), _ => (3, 2) };
        var grid = new UniformGrid { Columns = cols, Rows = rows, Width = 16, Height = 16 };
        for (var i = 0; i < count; i++)
            grid.Children.Add(new Rectangle { Fill = Brushes.White, Stroke = Brushes.DimGray, StrokeThickness = 1, Margin = new Thickness(0.5) });
        var button = new Button
        {
            Content = grid, Width = 24, Height = 24, Margin = new Thickness(1, 0, 1, 0), ToolTip = toolTip,
            Background = Brushes.Transparent, BorderThickness = new Thickness(0), Focusable = false,
        };
        button.Click += (_, _) => click();
        return button;
    }

    private static RepeatButton SpinButton(string glyph, Action click)
    {
        var button = new RepeatButton { Content = glyph, FontSize = 6, Height = 11, Padding = new Thickness(0), Focusable = false };
        button.Click += (_, _) => click();
        return button;
    }
}
