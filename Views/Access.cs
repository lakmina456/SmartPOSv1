using System.Windows;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>
/// Access rights on the screens (D439: a login does not see what it may not use). A tile names its functionality with
/// <c>v:Access.Right="Item - Add"</c> and <see cref="HideDenied"/> takes away those the signed-in login may not use; the
/// action behind it asks <see cref="Allows"/>, because a key reaches it too. The store refuses the save itself.
/// </summary>
public static class Access
{
    public static readonly DependencyProperty RightProperty =
        DependencyProperty.RegisterAttached("Right", typeof(string), typeof(Access), new PropertyMetadata(""));

    public static string GetRight(DependencyObject element) => (string)element.GetValue(RightProperty);
    public static void SetRight(DependencyObject element, string value) => element.SetValue(RightProperty, value);

    /// <summary>Hides every element under <paramref name="root"/> whose functionality the login may not use.</summary>
    public static void HideDenied(DependencyObject root, StoreData store)
    {
        foreach (var child in LogicalTreeHelper.GetChildren(root).OfType<DependencyObject>())
        {
            if (child is UIElement element && GetRight(child) is { Length: > 0 } right && !store.May(right)) element.Visibility = Visibility.Collapsed;
            else HideDenied(child, store);
        }
    }

    /// <summary>Whether the signed-in login may use a functionality; when not, a box says so.</summary>
    public static bool Allows(Window owner, StoreData store, string functionality)
    {
        if (store.May(functionality)) return true;
        MessageWindow.ShowInfo(owner, "Error", StoreData.NoAccess(functionality));
        return false;
    }
}
