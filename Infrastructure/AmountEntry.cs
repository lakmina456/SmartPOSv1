using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace SmartPOSv1.Infrastructure;

/// <summary>
/// Number entry as in the original's amount boxes (seen live in Start Cash Register, D2-020): any key that is not a digit
/// or the first decimal separator is ignored, so letters and a minus sign never reach the box.
/// </summary>
public static class AmountEntry
{
    public static void Attach(TextBox box, bool decimals)
    {
        box.PreviewTextInput += (_, e) => e.Handled = !Fits(box, e.Text, decimals);
        box.PreviewKeyDown += (_, e) => e.Handled |= e.Key == Key.Space;
        DataObject.AddPastingHandler(box, (_, e) =>
        {
            if (e.DataObject.GetData(DataFormats.UnicodeText) is not string text || !Fits(box, text.Trim(), decimals)) e.CancelCommand();
        });
    }

    private static bool Fits(TextBox box, string text, bool decimals)
    {
        var separator = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
        var result = box.Text.Remove(box.SelectionStart, box.SelectionLength).Insert(box.SelectionStart, text);
        if (decimals && result.IndexOf(separator, StringComparison.Ordinal) is var at and >= 0) result = result.Remove(at, separator.Length);
        return result.All(char.IsAsciiDigit);
    }
}
