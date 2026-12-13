using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>
/// Change Cash Register and Change Business Location. In register mode the location is fixed and greyed;
/// in location mode the user picks a location first, then one of its registers.
/// </summary>
public partial class ChangeRegisterWindow : DialogBase
{
    private readonly StoreData _store;
    private readonly IReadOnlyList<BusinessLocation> _locations;
    private BusinessLocation? _location;

    public ChangeRegisterWindow(bool locationMode, CashRegisterInfo current, StoreData store)
    {
        InitializeComponent();
        _store = store;
        _locations = store.Locations;
        Title = locationMode ? "Change Business Location" : "Change Cash Register";

        if (locationMode)
        {
            SetLocation(null);
            Loaded += (_, _) => LocationBox.Focus();
        }
        else
        {
            LocationBox.IsReadOnly = true;
            LocationLookup.IsEnabled = false;
            SetLocation(current.Location);
            RegisterBox.Text = current.Name;
            Loaded += (_, _) => { RegisterBox.Focus(); RegisterBox.SelectAll(); };
        }
    }

    public CashRegisterInfo? SelectedRegister { get; private set; }

    protected override void Accept()
    {
        if (_location is null)
        {
            ErrorText.Text = "Select a business location.";
            LocationBox.Focus();
            return;
        }
        var register = FindRegister(RegisterBox.Text);
        if (register is null)
        {
            ErrorText.Text = $"\"{RegisterBox.Text.Trim()}\" is not a cash register of {_location.ShopName}.";
            RegisterBox.Focus();
            RegisterBox.SelectAll();
            return;
        }
        SelectedRegister = register;
        DialogResult = true;
    }

    private void SetLocation(BusinessLocation? location)
    {
        _location = location;
        if (location is not null && LocationBox.Text != location.ShopName) LocationBox.Text = location.ShopName;
        AddressText.Text = location?.FullAddress ?? "";
        RegisterBox.IsEnabled = RegisterLookup.IsEnabled = location is not null;
        OkButton.IsEnabled = location is not null;
        if (location is null) RegisterBox.Text = "";
        else if (FindRegister(RegisterBox.Text) is null) RegisterBox.Text = location.Registers[0].Name;
        ErrorText.Text = "";
    }

    private CashRegisterInfo? FindRegister(string text)
    {
        var key = text.Trim();
        // Accept the full name ("01 - Manager's Drawer") or just its number ("01" / "1").
        return _location?.Registers.FirstOrDefault(r =>
            r.Name.Equals(key, StringComparison.OrdinalIgnoreCase) ||
            (key.Length > 0 && r.Name.Split(" - ")[0].TrimStart('0') == key.TrimStart('0')));
    }

    private void LocationBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (LocationBox.IsReadOnly) return;
        var match = _locations.FirstOrDefault(l => l.ShopName.Equals(LocationBox.Text.Trim(), StringComparison.OrdinalIgnoreCase));
        if (match != _location) SetLocation(match);
    }

    private void LocationBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter || LocationBox.IsReadOnly) return;
        e.Handled = true;
        if (_location is not null) { RegisterBox.Focus(); RegisterBox.SelectAll(); }
        else PickLocation();
    }

    private void RegisterBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        e.Handled = true;
        Accept();
    }

    private void LocationLookup_Click(object sender, RoutedEventArgs e) => PickLocation();

    private void PickLocation()
    {
        var picker = new BusinessLocationManagerWindow(_store, isPicker: true, _location?.ShopName) { Owner = this };
        if (picker.ShowDialog() != true || picker.SelectedLocation is null) return;
        SetLocation(picker.SelectedLocation);
        RegisterBox.Focus();
        RegisterBox.SelectAll();
    }

    private void RegisterLookup_Click(object sender, RoutedEventArgs e)
    {
        if (_location is null) return;
        // Original: Cash Register "..." opens Manage Cash Register (behaviour_map 12).
        var current = FindRegister(RegisterBox.Text);
        var picker = new CashRegisterManagerWindow(_store, isPicker: true, current) { Owner = this };
        if (picker.ShowDialog() != true || picker.SelectedRegister is not { } register) return;
        SetLocation(register.Location);
        RegisterBox.Text = register.Name;
        RegisterBox.Focus();
        RegisterBox.SelectAll();
    }
}
