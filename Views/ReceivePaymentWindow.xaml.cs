using System.Windows;
using System.Windows.Input;
using SmartPOSv1.ViewModels;

namespace SmartPOSv1.Views;

/// <summary>
/// Receive Payment (04_Receive_Payment/0014). F8 Save, F5 Save &amp; Print, F4 keep the change as advance,
/// Alt+C customer, Alt+A amount box, Ctrl+P put the pending amount in.
/// </summary>
public partial class ReceivePaymentWindow : DialogBase
{
    private readonly ReceivePaymentViewModel _vm;

    public ReceivePaymentWindow(ReceivePaymentViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        DataContext = vm;
        PreviewKeyDown += Window_PreviewKeyDown;
        Loaded += (_, _) => Tabs.ShowFirstTab();
    }

    protected override void Accept() => Save(print: false);

    private void Save(bool print)
    {
        if (_vm.TrySave(print))
        {
            DialogResult = true;
            return;
        }
        // Original refuses with an Information modal, not only a status line (behaviour_map 15).
        if (!string.IsNullOrWhiteSpace(_vm.Error))
            MessageWindow.ShowInfo(this, "Information", _vm.Error);
    }

    private void SavePrint_Click(object sender, RoutedEventArgs e) => Save(print: true);

    private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        var key = e.Key == Key.System ? e.SystemKey : e.Key;
        var mods = Keyboard.Modifiers;
        if (mods == ModifierKeys.None && key == Key.F5) Save(print: true);
        else if (mods == ModifierKeys.None && key == Key.F4) _vm.SaveReturnableAsAdvance = !_vm.SaveReturnableAsAdvance;
        else if (mods == ModifierKeys.Alt && key == Key.C) _vm.PickCustomerCommand.Execute(null);
        else if (mods == ModifierKeys.Alt && key == Key.A) Tabs.FocusAmount();
        else if (mods == ModifierKeys.Control && key == Key.P) Tabs.FillCurrent();
        else return;
        e.Handled = true;
    }

    private void Help_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(this, "Receive Payment Shortcut Keys",
            "F8 : Save\nF5 : Save & Print\nF4 : Save Returnable Amount as Customer Advance\nAlt+C : pick customer\n" +
            "Alt+A : amount box of the open tab\nCtrl+P : put the pending amount in the open tab\nEsc : Cancel");
}
