using System.Windows;
using System.Windows.Controls;

namespace SmartPOSv1.Views;

/// <summary>
/// A Set-Up manager page that also works as a picker (Supplier, Cash Register, Customer, Business Location,
/// Warehouse). The same page shows inside the Set-Up window as the full manager, and inside a ManagerHostWindow
/// with OK / Cancel when another screen needs to pick a record, so the two never drift apart.
/// </summary>
public interface IManagerView
{
    /// <summary>True when a record can be picked now; shows the reason otherwise.</summary>
    bool TryPick();

    /// <summary>Raised on double-click or Enter in picker mode: the host then accepts.</summary>
    event EventHandler? PickRequested;

    void FocusList();
}

/// <summary>
/// The picker window around a manager page: the page fills the window and OK / Cancel sit at the bottom right
/// (OK = F8 or Enter on the list, Cancel = Esc). Built in code, so it has no XAML file.
/// </summary>
public abstract class ManagerHostWindow : DialogBase
{
    private readonly IManagerView _view;

    /// <summary>OK and Cancel (picker) or Close.</summary>
    protected StackPanel Buttons { get; }

    protected ManagerHostWindow(UserControl view, string title, double width, double height, bool isPicker)
    {
        _view = (IManagerView)view;
        Title = title;
        SizeToContent = SizeToContent.Manual;
        ResizeMode = ResizeMode.CanResize;
        Width = width;
        Height = height;

        Buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 4, 6, 6) };
        if (isPicker)
        {
            var ok = new Button { Content = "OK", MinWidth = 79 };
            ok.SetResourceReference(StyleProperty, "DialogButton");
            ok.Click += Accept_Click;
            Buttons.Children.Add(ok);
        }
        var cancel = new Button { Content = isPicker ? "Cancel" : "Close", MinWidth = 79, IsCancel = true };
        cancel.SetResourceReference(StyleProperty, "DialogButton");
        Buttons.Children.Add(cancel);

        var root = new DockPanel();
        DockPanel.SetDock(Buttons, Dock.Bottom);
        root.Children.Add(Buttons);
        root.Children.Add(view);
        Content = root;
        _view.PickRequested += (_, _) => Accept();
        Loaded += (_, _) => _view.FocusList();
    }

    protected override void Accept()
    {
        if (_view.TryPick()) DialogResult = true;
    }
}
