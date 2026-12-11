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
