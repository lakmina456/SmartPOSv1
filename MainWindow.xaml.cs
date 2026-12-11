using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using SmartPOSv1.Services;
using SmartPOSv1.ViewModels;

namespace SmartPOSv1
{
    /// <summary>
    /// Main billing screen. Holds view-only concerns: keyboard routing, focus and column visibility.
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly BillingViewModel _vm;
        private readonly DataGridColumn[] _taxColumns;

        public MainWindow()
        {
            InitializeComponent();
            _taxColumns = [BasePriceColumn, BaseTotalColumn, TaxNameColumn, TaxRateColumn, TaxAmountColumn];
            _vm = new BillingViewModel(new ProductCatalog(), new DialogService());
            _vm.EntryFocusRequested += (_, _) => FocusBarcode();
            _vm.PropertyChanged += ViewModel_PropertyChanged;
            DataContext = _vm;
            Loaded += (_, _) => FocusBarcode();
        }

        private void FocusBarcode() => Dispatcher.BeginInvoke(() => BarcodeBox.Focus());

        /// <summary>
        /// Routes function keys and Alt shortcuts. Handled here (not with KeyBindings) so F10 and
        /// Alt combinations, which Windows reports as system keys, work the same as other keys.
        /// </summary>
        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            var key = e.Key == Key.System ? e.SystemKey : e.Key;
            var alt = Keyboard.Modifiers == ModifierKeys.Alt;

            if (alt)
            {
                switch (key)
                {
                    case Key.B: Focus(BarcodeBox); break;
                    case Key.I: Focus(ItemNameBox); break;
                    case Key.T: Focus(SearchCodeBox); break;
                    case Key.F11: Run(_vm.NotBuiltCommand, "Save & Print Estimate"); break;
                    default: return;
                }
                e.Handled = true;
                return;
            }

            if (Keyboard.Modifiers != ModifierKeys.None) return;

            var handled = key switch
            {
                Key.F1 => Run(_vm.ShowShortcutsCommand),
                Key.F2 => Run(_vm.ChangeQuantityCommand),
                Key.F3 => Run(_vm.ChangePriceCommand),
                Key.F4 => Run(_vm.RemoveItemCommand),
                Key.F5 => Run(_vm.ExpressPayCommand),
                Key.F6 => Run(_vm.HoldInvoiceCommand),
                Key.F7 => Run(_vm.PickHeldInvoiceCommand),
                Key.F8 => Run(_vm.NotBuiltCommand, "Pay Now (F8) payment window"),
                Key.F10 => Run(_vm.CancelInvoiceCommand),
                Key.F11 => Run(_vm.NotBuiltCommand, "Estimate (F11)"),
                Key.F12 => Run(_vm.ShowOfferDetailsCommand),
                Key.Up when !IsSuggestionNavigation() => MoveSelection(-1),
                Key.Down when !IsSuggestionNavigation() => MoveSelection(1),
                _ => false,
            };
            e.Handled = handled;
        }

        private bool Run(ICommand command, object? parameter = null)
        {
            _vm.CloseSuggestions();
            if (command.CanExecute(parameter)) command.Execute(parameter);
            return true; // Swallow the key either way so F10 never activates the window menu.
        }

        private static void Focus(TextBox box)
        {
            box.Focus();
            box.SelectAll();
        }

        private bool IsSuggestionNavigation() =>
            _vm.IsSuggestionOpen && (ItemNameBox.IsKeyboardFocused || StockSearchBox.IsKeyboardFocused);

        /// <summary>Up/Down move the selected invoice line while typing in an entry box.</summary>
        private bool MoveSelection(int delta)
        {
            if (_vm.Lines.Count == 0) return false;
            var index = _vm.SelectedLine is null ? _vm.Lines.Count - 1 : _vm.Lines.IndexOf(_vm.SelectedLine) + delta;
            index = Math.Clamp(index, 0, _vm.Lines.Count - 1);
            _vm.SelectedLine = _vm.Lines[index];
            InvoiceGrid.ScrollIntoView(_vm.SelectedLine);
            return true;
        }

        /// <summary>Keyboard control of the autocomplete list from Item Name or Search with Stock.</summary>
        private void SuggestionHost_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (!_vm.IsSuggestionOpen) return;
            switch (e.Key)
            {
                case Key.Down:
                case Key.Up:
                    var count = SuggestionList.Items.Count;
                    if (count == 0) return;
                    var next = SuggestionList.SelectedIndex + (e.Key == Key.Down ? 1 : -1);
                    SuggestionList.SelectedIndex = (next + count) % count;
                    SuggestionList.ScrollIntoView(SuggestionList.SelectedItem);
                    e.Handled = true;
                    break;
                case Key.Enter:
                    _vm.AddSuggestionCommand.Execute(_vm.SelectedSuggestion);
                    e.Handled = true;
                    break;
                case Key.Escape:
                    _vm.CloseSuggestions();
                    e.Handled = true;
                    break;
            }
        }

        private void SuggestionList_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            var item = ItemsControl.ContainerFromElement(SuggestionList, (DependencyObject)e.OriginalSource) as ListBoxItem;
            if (item?.DataContext is { } product) _vm.AddSuggestionCommand.Execute(product);
        }

        private void ViewModel_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case nameof(BillingViewModel.ShowTaxDetails):
                    var visibility = _vm.ShowTaxDetails ? Visibility.Visible : Visibility.Collapsed;
                    foreach (var column in _taxColumns) column.Visibility = visibility;
                    break;
                case nameof(BillingViewModel.IsSuggestionOpen) when _vm.IsSuggestionOpen:
                    // The list drops down under whichever search box it belongs to.
                    var host = _vm.SuggestionsFromStockSearch ? (FrameworkElement)StockSearchBox : ItemNameBox;
                    SuggestionPopup.PlacementTarget = host;
                    SuggestionPopup.Placement = PlacementMode.Bottom;
                    SuggestionPopup.HorizontalOffset = _vm.SuggestionsFromStockSearch ? host.ActualWidth - 640 : 0;
                    SuggestionPopup.Width = Math.Max(ItemNameBox.ActualWidth, 640);
                    break;
            }
        }
    }
}
