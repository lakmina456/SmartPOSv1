using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace SmartPOSv1.Views;

/// <summary>
/// Base for modal dialogs: F8 accepts (the POS-wide "OK" key), Esc cancels through the IsCancel button.
/// </summary>
public abstract class DialogBase : Window
{
    protected DialogBase()
    {
        SetResourceReference(StyleProperty, "DialogWindow");
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        PreviewKeyDown += (_, e) =>
        {
            if (e.Key == Key.F8 && Keyboard.Modifiers == ModifierKeys.None)
            {
                Accept();
                e.Handled = true;
            }
        };
        Loaded += (_, _) => FitToScreen();
    }

    /// <summary>
    /// Small screens and Windows scaling (ui-review 3): when the dialog is taller or wider than the screen's work area,
    /// its content is scaled down to fit and the window is centred on the work area. Nothing changes when it fits,
    /// so at 1920x1080 and 100% every dialog keeps its HDPOS size.
    /// </summary>
    private void FitToScreen()
    {
        var area = SystemParameters.WorkArea;
        // A maximized window is a few pixels larger than the work area, but it fits.
        if (WindowState == WindowState.Maximized) return;
        if (Content is not UIElement content || content is Viewbox) return;
        if (ActualHeight <= area.Height && ActualWidth <= area.Width) return;
        Content = null;
        Content = new Viewbox { Stretch = System.Windows.Media.Stretch.Uniform, StretchDirection = StretchDirection.DownOnly, Child = content };
        SizeToContent = SizeToContent.Manual;
        Width = Math.Min(ActualWidth, area.Width);
        Height = Math.Min(ActualHeight, area.Height);
        Left = area.Left + (area.Width - Width) / 2;
        Top = area.Top + (area.Height - Height) / 2;
    }

    /// <summary>Validates input and closes with DialogResult = true when valid.</summary>
    protected abstract void Accept();

    protected void Accept_Click(object sender, RoutedEventArgs e) => Accept();

    protected static bool TryParseAmount(string text, out decimal value) =>
        decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out value);

    /// <summary>Puts keyboard focus on the selected row so arrow keys and Enter work at once.</summary>
    protected static void FocusGrid(DataGrid grid)
    {
        grid.Focus();
        if (grid.SelectedItem is null) return;
        grid.ScrollIntoView(grid.SelectedItem);
        grid.CurrentCell = new DataGridCellInfo(grid.SelectedItem, grid.Columns[0]);
    }

    protected static string Format(decimal value) => value.ToString("N2", CultureInfo.CurrentCulture);
}
