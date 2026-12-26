using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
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

    private static readonly List<string> CopiedNames = [];

    /// <summary>The functionalities copied from buttons, for Paste in Access Rights > Functionality Groups (D393).</summary>
    public static IReadOnlyList<string> Copied => CopiedNames;

    /// <summary>Alt + right click on any button copies its functionality; with Shift it is added to those copied before.</summary>
    public static void WatchCopy() =>
        EventManager.RegisterClassHandler(typeof(ButtonBase), UIElement.PreviewMouseRightButtonDownEvent, new MouseButtonEventHandler((sender, e) =>
        {
            if (Copy((DependencyObject)sender, Keyboard.Modifiers)) e.Handled = true;
        }));

    /// <summary>False when the keys are others or the button has no functionality of its own.</summary>
    public static bool Copy(DependencyObject button, ModifierKeys keys)
    {
        if (keys is not (ModifierKeys.Alt or (ModifierKeys.Alt | ModifierKeys.Shift)) || GetRight(button) is not { Length: > 0 } right) return false;
        if (keys == ModifierKeys.Alt) CopiedNames.Clear();
        if (!CopiedNames.Contains(right)) CopiedNames.Add(right);
        return true;
    }

    /// <summary>Hides every element under <paramref name="root"/> whose functionality the login may not use.</summary>
    public static void HideDenied(DependencyObject root, StoreData store)
    {
        foreach (var child in LogicalTreeHelper.GetChildren(root).OfType<DependencyObject>())
        {
            if (child is UIElement element && GetRight(child) is { Length: > 0 } right && !store.May(right)) element.Visibility = Visibility.Collapsed;
            else HideDenied(child, store);
        }
    }

    /// <summary>Whether a document may be given this date (Settings > General > Back Date); when not, a box says so (tutorial D474).</summary>
    public static bool AllowsDate(Window? owner, StoreData store, DateTime date)
    {
        if (store.Settings.EarliestDocumentDate(DateTime.Today) is not { } first || date.Date >= first) return true;
        MessageWindow.ShowInfo(owner!, "Information", $"Max back date is \"{first:dd/MM/yyyy}\",you can not back date lesser than \"{first:dd/MM/yyyy}\".");
        return false;
    }

    /// <summary>Whether the signed-in login may use a functionality; when not, a box says so.</summary>
    public static bool Allows(Window owner, StoreData store, string functionality)
    {
        if (store.May(functionality)) return true;
        MessageWindow.ShowInfo(owner, "Error", StoreData.NoAccess(functionality));
        return false;
    }
}
