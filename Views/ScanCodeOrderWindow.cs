using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>Specify Order To Scan From Barcode Settings (tutorial D582): every code type on the left, the chosen ones in order on the right.</summary>
public sealed class ScanCodeOrderWindow : DialogBase
{
    private readonly StoreData _store;
    private readonly ListBox _all = new() { ItemsSource = AppSettings.ScanTypes, Width = 160, Height = 160 };
    private readonly ListBox _chosen = new() { Width = 160, Height = 160 };
    private readonly ObservableCollection<string> _order;

    public ScanCodeOrderWindow(StoreData store)
    {
        _store = store;
        Title = "Specify Order To Scan From Barcode Settings";
        _order = new(store.Settings.ScanOrder.Where(AppSettings.ScanTypes.Contains));
        _chosen.ItemsSource = _order;
        _all.SelectedIndex = 0;
        _chosen.SelectedIndex = 0;

        var row = new StackPanel { Orientation = Orientation.Horizontal };
        row.Children.Add(_all);
        var add = Tool("\u25B6", "Add to the order", Add);
        add.VerticalAlignment = VerticalAlignment.Center;
        row.Children.Add(add);
        row.Children.Add(_chosen);
        var tools = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        tools.Children.Add(Tool("\u25B2", "Move up", () => Move(-1)));
        tools.Children.Add(Tool("\u25BC", "Move down", () => Move(1)));
        tools.Children.Add(Tool("\u2715", "Remove from the order", Remove));
        row.Children.Add(tools);

        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 14, 0, 0) };
        buttons.Children.Add(Dialog("Save(F8)", Accept, isCancel: false));
        buttons.Children.Add(Dialog("Cancel", Close, isCancel: true));

        var root = new StackPanel { Margin = new Thickness(12) };
        root.Children.Add(row);
        root.Children.Add(buttons);
        Content = root;
        Loaded += (_, _) => _all.Focus();
    }

    private static Button Tool(string glyph, string tip, Action run)
    {
        var button = new Button { Content = glyph, ToolTip = tip, Width = 28, Height = 28, Margin = new Thickness(8, 2, 8, 2) };
        button.SetResourceReference(StyleProperty, "WinButton");
        button.Click += (_, _) => run();
        return button;
    }

    private static Button Dialog(string caption, Action run, bool isCancel)
    {
        var button = new Button { Content = caption, MinWidth = 80, IsCancel = isCancel, Margin = new Thickness(6, 0, 0, 0) };
        button.SetResourceReference(StyleProperty, "DialogButton");
        button.Click += (_, _) => run();
        return button;
    }

    private void Add()
    {
        if (_all.SelectedItem is not string type) return;
        if (!_order.Contains(type)) _order.Add(type);
        _chosen.SelectedItem = type;
    }

    private void Move(int step)
    {
        var (at, to) = (_chosen.SelectedIndex, _chosen.SelectedIndex + step);
        if (at < 0 || to < 0 || to >= _order.Count) return;
        _order.Move(at, to);
        _chosen.SelectedIndex = to;
    }

    private void Remove()
    {
        var at = _chosen.SelectedIndex;
        if (at < 0) return;
        _order.RemoveAt(at);
        _chosen.SelectedIndex = Math.Min(at, _order.Count - 1);
    }

    protected override void Accept()
    {
        if (_order.Count == 0)
        {
            MessageWindow.ShowInfo(this, "Information", "Choose at least one code type.");
            return;
        }
        try { _store.ChangeSettings([new(AppSettings.ScanOrderKey, string.Join(",", _order))]); }
        catch (InvalidOperationException ex)
        {
            MessageWindow.ShowInfo(this, "Error", ex.Message);
            return;
        }
        DialogResult = true;
    }
}
