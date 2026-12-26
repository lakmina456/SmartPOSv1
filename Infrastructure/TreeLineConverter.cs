using System.Globalization;
using System.Windows.Controls;
using System.Windows.Data;

namespace SmartPOSv1.Infrastructure;

/// <summary>
/// Where a tree node sits among its siblings, for the classic dotted tree lines (<c>WinTree</c> in Theme.xaml):
/// "Root" (the only top node: no line), "First" (the first of several top nodes: the line starts at the node), "Last" (the line
/// stops at the node) or "Middle" (the line runs on).
/// </summary>
public sealed class TreeLineConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not TreeViewItem item) return "Middle";
        var owner = ItemsControl.ItemsControlFromItemContainer(item);
        if (owner is null || (owner is TreeView && owner.Items.Count == 1)) return "Root";
        var index = owner.ItemContainerGenerator.IndexFromContainer(item);
        return index == owner.Items.Count - 1 ? "Last" : index == 0 && owner is TreeView ? "First" : "Middle";
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
