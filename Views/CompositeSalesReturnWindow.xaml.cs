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
    private bool _allowClose;

    public CompositeSalesReturnWindow(SalesReturnViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        DataContext = vm;
        vm.Accepted += (_, _) =>
        {
            _allowClose = true;
            DialogResult = true;
        };
        vm.PropertyChanged += Vm_PropertyChanged;
        PreviewKeyDown += Window_PreviewKeyDown;
        Closing += Window_Closing;
        ApplyMode();
        Loaded += (_, _) =>
        {
            if (vm.IsViewMode) LineGrid.Focus();
            else InvoiceBox.Focus();
        };
    }

    /// <summary>View Sales Return (0012): grey labels and links, Send buttons, Print/Close, tax columns hidden, "Total" column.
    /// New Sales Return (0013): Send SMS disabled. Composite: Send SMS stays disabled (HDPOS).</summary>
    private void ApplyMode()
    {
        SendSmsCheck.IsEnabled = false;
        if (_vm.IsOneLine) SelectInvoiceGroup.IsEnabled = false;
        if (!_vm.IsViewMode) return;
        var grey = (System.Windows.Media.Brush)FindResource("KeyHintBrush");
        foreach (var label in new[] { LocationLabel, NumberLabel, DateLabel, NumberLink, DateLink })
        {
            label.Foreground = grey;
            label.FontWeight = FontWeights.Normal;
        }
        SelectInvoiceGroup.IsEnabled = false;
        SendEmailCheck.Visibility = Visibility.Collapsed;
        SendSmsCheck.Visibility = Visibility.Collapsed;
        SendEmailButton.Visibility = Visibility.Visible;
        SendSmsButton.Visibility = Visibility.Visible;
        PrintButton.Content = "Print (F5)";
        PrintButton.MinWidth = 90;
        CloseButton.Content = "Close";
        AmountColumn.Header = "Total";
        foreach (var column in new[] { BasicPriceColumn, BasicTaxColumn, TaxTypeColumn, TaxPercentColumn })
            column.Visibility = Visibility.Collapsed;
    }

    protected override void Accept() => _vm.Accept(print: false);

    private void AcceptPrint_Click(object sender, RoutedEventArgs e) => _vm.Accept(print: true);

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        if (!_vm.RequestClose()) return;
        _allowClose = true;
        DialogResult = false;
    }

    private void Window_Closing(object? sender, CancelEventArgs e)
    {
        if (_allowClose || DialogResult == true) return;
        if (_vm.RequestClose())
        {
            _allowClose = true;
            return;
        }
        e.Cancel = true;
    }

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
        else if (e.Key == Key.Escape)
        {
            Cancel_Click(sender, e);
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
