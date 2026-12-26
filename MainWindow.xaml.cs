using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Threading;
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
        private readonly System.Windows.Media.ImageSource _defaultLogo;
        private readonly DispatcherTimer _idleTimer;
        private DateTime _lastActivity = DateTime.Now;

        /// <summary>Raised when Idle Time For Logout is reached. The CR session is not ended.</summary>
        public event EventHandler? IdleLogoutRequested;

        public MainWindow(ProductCatalog catalog, StoreData store, LoginService login, string loginName)
        {
            InitializeComponent();
            _defaultLogo = LogoImage.Source;
            _taxColumns = [BasePriceColumn, BaseTotalColumn, TaxNameColumn, TaxRateColumn, TaxAmountColumn];
            _vm = new BillingViewModel(catalog, new DialogService(), store, login, loginName);
            _vm.EntryFocusRequested += (_, _) => FocusEntry();
            _vm.SelectEntryTextRequested += (_, _) => Dispatcher.BeginInvoke(() => { BarcodeBox.Focus(); BarcodeBox.SelectAll(); });
            _vm.PropertyChanged += ViewModel_PropertyChanged;
            _vm.ScreenSettingsChanged += (_, _) => ApplyScreenSettings();
            _vm.SelectedLinesSource = () => InvoiceGrid.SelectedItems.OfType<Models.InvoiceLine>().ToList();
            DataContext = _vm;
            ApplyScreenSettings();
            Loaded += (_, _) => FocusEntry();
            PreviewMouseMove += (_, _) => _lastActivity = DateTime.Now;
            PreviewKeyDown += (_, _) => _lastActivity = DateTime.Now;
            _idleTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(15) };
            _idleTimer.Tick += IdleTimer_Tick;
            _idleTimer.Start();
            Closed += (_, _) => _idleTimer.Stop();
            Closed += (_, _) => _vm.KeepOpenBillNow();
        }

        public void OpenStartupWindow() => _vm.OpenStartupWindow();

        private void IdleTimer_Tick(object? sender, EventArgs e)
        {
            var minutes = _vm.IdleLogoutMinutes;
            if (minutes <= 0 || minutes >= 9999) return;
            if ((DateTime.Now - _lastActivity).TotalMinutes < minutes) return;
            IdleLogoutRequested?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Puts the cursor in Invoice Settings > "First Control on Billing Window". Customer and Sales Executive are first only on
        /// an empty bill; after that the next item comes, so the cursor goes to Barcode.
        /// </summary>
        private void NumberOrDate_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2) _vm.EditNumberAndDate();
        }

        private void FocusEntry() => Dispatcher.BeginInvoke(() => (_vm.Settings.FirstControl switch
        {
            "Item Name" => ItemNameBox,
            "Search Code" => SearchCodeBox,
            "Customer" when !_vm.HasLines => CustomerBox,
            "Sales Executive" when !_vm.HasLines => ExecutiveBox,
            _ => BarcodeBox,
        }).Focus());

        /// <summary>The settings this screen shows: the store logo, the grid columns of Invoice Screen Grid and HSN Code.</summary>
        private void ApplyScreenSettings()
        {
            LogoImage.Source = Views.StoreLogo.Decode(_vm.Settings.Get(Views.StoreLogo.SettingKey)) ?? _defaultLogo;
            static Visibility Shown(bool on) => on ? Visibility.Visible : Visibility.Collapsed;
            UnitColumn.Visibility = Shown(_vm.Settings.ShowUnitColumn);
            DescriptionColumn.Visibility = Shown(_vm.Settings.ShowDescriptionColumn);
            MrpColumn.Visibility = Shown(_vm.Settings.ShowMrpColumn);
            HsnColumn.Visibility = Shown(_vm.Settings.ShowHsnColumn);
        }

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
                    case Key.H when _vm.ShowHoldNotePanel: Focus(HoldNoteBox); break;
                    case Key.F11 or Key.L: _vm.RunShortcut(key, ModifierKeys.Alt); break;
                    default: return;
                }
                e.Handled = true;
                return;
            }

            if (Keyboard.Modifiers == ModifierKeys.Control && key == Key.L)
            {
                e.Handled = _vm.RunShortcut(key, ModifierKeys.Control);
                return;
            }
            if (Keyboard.Modifiers != ModifierKeys.None) return;

            if (_vm.RunShortcut(key, ModifierKeys.None))
            {
                e.Handled = true;
                return;
            }

            var handled = key switch
            {
                Key.Enter or Key.Tab when CustomerBox.IsKeyboardFocused => _vm.OfferNewCustomer(),
                Key.Enter when _vm.Settings.ChangePriceOnEnter && IsIdleOnBill() => _vm.RunShortcut(Key.F3, ModifierKeys.None),
                Key.Up when !IsSuggestionNavigation() => MoveSelection(-1),
                Key.Down when !IsSuggestionNavigation() => MoveSelection(1),
                _ => false,
            };
            e.Handled = handled;
        }

        private static void Focus(TextBox box)
        {
            box.Focus();
            box.SelectAll();
        }

        /// <summary>Invoice Settings > Change Price On Enter Key: Enter on the bill or on an empty entry box.</summary>
        private bool IsIdleOnBill() =>
            _vm.SelectedLine is not null && !_vm.IsSuggestionOpen
            && (InvoiceGrid.IsKeyboardFocusWithin
                || Keyboard.FocusedElement is TextBox box && box.Text.Length == 0
                    && (box == BarcodeBox || box == ItemNameBox || box == SearchCodeBox || box == StockSearchBox));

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
                    SuggestionPopup.HorizontalOffset = 0;
                    SuggestionPopup.Width = host.ActualWidth;
                    SuggestionPicturePopup.PlacementTarget = host;
                    break;
            }
        }
    }
}
