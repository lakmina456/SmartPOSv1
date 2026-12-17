using System.Windows;
using System.Windows.Controls;

namespace SmartPOSv1.Views;

/// <summary>
/// Shows a Set-Up page in a window of its own, for screens the original opens outside Set-Up: Invoice Estimate Manager
/// from Pictorial Billing's Invoice Estimate tile (behaviour_map/21), Receive Payment Manager. The page fills the
/// window; Esc or Close shuts it. Built in code, so it has no XAML file.
/// </summary>
public sealed class PageHostWindow : DialogBase
{
    public PageHostWindow(FrameworkElement page, string title, double width = 1000, double height = 650)
    {
        Title = title;
        SizeToContent = SizeToContent.Manual;
        ResizeMode = ResizeMode.CanResize;
        Width = width;
        Height = height;
        var close = new Button { Content = "Close", MinWidth = 79, IsCancel = true, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 4, 6, 6) };
        close.SetResourceReference(StyleProperty, "DialogButton");
        var root = new DockPanel();
        DockPanel.SetDock(close, Dock.Bottom);
        root.Children.Add(close);
        root.Children.Add(page);
        Content = root;
        if (page is ISetUpPage setUpPage) Loaded += (_, _) => setUpPage.Refresh();
    }

    protected override void Accept() => Close();
}
