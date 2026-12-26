using System.Windows;
using System.Windows.Input;
using SmartPOSv1.Infrastructure;
using SmartPOSv1.ViewModels;

namespace SmartPOSv1.Views;

/// <summary>
/// Pay Now (05_Test_Sale_Workflow/0034-0044). F8 Save Invoice, F5 Save &amp; Print Invoice, F11/F12 estimates,
/// F4 keep the change as advance, Alt+A amount box, Ctrl+P put the pending amount in, Alt+C customer, Alt+S sales executive.
/// </summary>
public partial class PayNowWindow : DialogBase
{
    private readonly PayNowViewModel _vm;

    public PayNowWindow(PayNowViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        DataContext = vm;
        PreviewKeyDown += Window_PreviewKeyDown;
        // The two optional blocks need room of their own.
        if (vm.ShowCharges || vm.ShowAdditionalTax) Width += 180;
        AmountEntry.Attach(FreightBox, decimals: true);
        AmountEntry.Attach(PackingBox, decimals: true);
        AdditionalTaxBox.PreviewKeyDown += (_, e) =>
        {
            if (e.Key == Key.Enter) vm.PickAdditionalTaxCommand.Execute(null);
            else if (e.Key is Key.Delete or Key.Back) vm.SetAdditionalTax(null);
            else return;
            e.Handled = true;
        };
        Loaded += (_, _) => Tabs.ShowFirstTab(vm.DefaultPaymentMode);
    }

    protected override void Accept() => Save(print: false);

    private void Save(bool print)
    {
        if (_vm.TrySave(print)) DialogResult = true;
        else Tabs.FocusAmount();
    }

    private void SavePrint_Click(object sender, RoutedEventArgs e) => Save(print: true);
    private void SaveEstimate_Click(object sender, RoutedEventArgs e)
    {
        if (!_vm.TrySaveEstimate(print: false)) return;
        DialogResult = true;
    }

    private void SavePrintEstimate_Click(object sender, RoutedEventArgs e)
    {
        if (!_vm.TrySaveEstimate(print: true)) return;
        DialogResult = true;
    }

    private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        var key = e.Key == Key.System ? e.SystemKey : e.Key;
        var mods = Keyboard.Modifiers;
        if (mods == ModifierKeys.None)
        {
            switch (key)
            {
                case Key.F5:
                    Save(print: true);
                    break;
                case Key.F11:
                    SavePrintEstimate_Click(this, e);
                    break;
                case Key.F12:
                    SaveEstimate_Click(this, e);
                    break;
                case Key.F4:
                    if (_vm.CanKeepAsAdvance) _vm.SaveReturnableAsAdvance = !_vm.SaveReturnableAsAdvance;
                    break;
                default:
                    return;
            }
            e.Handled = true;
        }
        else if (mods == ModifierKeys.Alt && key is Key.A or Key.C or Key.S)
        {
            if (key == Key.A) Tabs.FocusAmount();
            else if (key == Key.C) _vm.PickCustomerCommand.Execute(null);
            else SalesExecutiveBox.Focus();
            e.Handled = true;
        }
        else if (mods == ModifierKeys.Control && key == Key.P)
        {
            Tabs.FillCurrent();
            e.Handled = true;
        }
    }

    private void Help_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(this, "Pay Now Shortcut Keys",
            "F8 : Save Invoice\nF5 : Save & Print Invoice\nF11 : Save & Print Estimate\nF12 : Save Estimate\n" +
            "F4 : Save Returnable Amount as Customer Advance\nAlt+A : amount box of the open tab\n" +
            "Ctrl+P : put the pending amount in the open tab\nAlt+C : pick customer\nAlt+S : sales executive\nEsc : Cancel");
}
