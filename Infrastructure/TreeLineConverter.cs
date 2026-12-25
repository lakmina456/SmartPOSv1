using System.Globalization;
using System.Windows.Controls;
using System.Windows.Data;

namespace SmartPOSv1.Infrastructure;

/// <summary>
/// Where a tree node sits among its siblings, for the classic dotted tree lines (<c>WinTree</c> in Theme.xaml):
/// "Root" (a top node: no line from above), "Last" (the line stops at the node) or "Middle" (the line runs on).
/// </summary>
public sealed class TreeLineConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not TreeViewItem item) return "Middle";
        var owner = ItemsControl.ItemsControlFromItemContainer(item);
        if (owner is null or TreeView) return "Root";
        return owner.ItemContainerGenerator.IndexFromContainer(item) == owner.Items.Count - 1 ? "Last" : "Middle";
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
