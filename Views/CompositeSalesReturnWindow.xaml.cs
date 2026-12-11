using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SmartPOSv1.ViewModels;

namespace SmartPOSv1.Views;

/// <summary>Composite Sales Return. Rules live in <see cref="SalesReturnViewModel"/>; this handles keys and columns.</summary>
public partial class CompositeSalesReturnWindow : DialogBase
{
    private readonly SalesReturnViewModel _vm;

    public CompositeSalesReturnWindow(SalesReturnViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        DataContext = vm;
        vm.Accepted += (_, _) => DialogResult = true;
        vm.PropertyChanged += Vm_PropertyChanged;
        PreviewKeyDown += Window_PreviewKeyDown;
        Loaded += (_, _) => InvoiceBox.Focus();
    }

    protected override void Accept() => _vm.Accept(print: false);

    private void AcceptPrint_Click(object sender, RoutedEventArgs e) => _vm.Accept(print: true);

    private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (Keyboard.Modifiers != ModifierKeys.None) return;
        ICommand? command = e.Key switch
        {
            Key.F2 => _vm.ChangeQuantityCommand,
            Key.F3 => _vm.ChangePriceCommand,
            Key.F4 => _vm.RemoveItemCommand,
            Key.F11 => _vm.ToggleTaxesCommand,
            _ => null,
        };
        if (e.Key == Key.F5)
        {
            _vm.Accept(print: true);
            e.Handled = true;
        }
        else if (command is not null)
        {
            command.Execute(null);
            e.Handled = true;
        }
    }

    /// <summary>Enter in an entry box runs the command stored in its Tag.</summary>
    private void Entry_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter || (sender as TextBox)?.Tag is not ICommand command) return;
        e.Handled = true;
        command.Execute(null);
        if (sender == InvoiceBox && _vm.Invoice is not null) BarcodeBox.Focus();
    }

    private void Vm_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(SalesReturnViewModel.ShowTaxes))
        {
            var visibility = _vm.ShowTaxes ? Visibility.Visible : Visibility.Collapsed;
            foreach (var column in new[] { BasicPriceColumn, BasicTaxColumn, TaxTypeColumn, TaxPercentColumn })
                column.Visibility = visibility;
        }
        else if (e.PropertyName == nameof(SalesReturnViewModel.SelectedLine) && _vm.SelectedLine is { } line)
        {
            LineGrid.ScrollIntoView(line);
        }
    }
}
