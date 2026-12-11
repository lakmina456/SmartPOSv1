using System.Windows;
using System.Windows.Input;
using SmartPOSv1.Models;

namespace SmartPOSv1.Views;

/// <summary>Cash Register Amount Details: what the current drawer holds. Closing with Print returns true.</summary>
public partial class CashRegisterAmountWindow : DialogBase
{
    public CashRegisterAmountWindow(CashRegisterInfo register)
    {
        InitializeComponent();
        LocationText.Text = register.Location.ShopName;
        RegisterText.Text = register.Name;
        CashText.Text = Format(register.Cash);
        ChequeCountText.Text = register.ChequeCount.ToString();
        ChequeAmountText.Text = Format(register.ChequeAmount);
        SlipCountText.Text = register.CardSlips.Count.ToString();
        SlipAmountText.Text = Format(register.CardAmount);
        CouponText.Text = Format(register.FoodCouponAmount);
        TotalText.Text = Format(register.Total);
        PreviewKeyDown += (_, e) =>
        {
            if (e.Key != Key.F5 || Keyboard.Modifiers != ModifierKeys.None) return;
            DialogResult = true;
            e.Handled = true;
        };
    }

    /// <summary>F8 has no meaning here; Close is the only accept.</summary>
    protected override void Accept() => DialogResult = false;

    private void Print_Click(object sender, RoutedEventArgs e) => DialogResult = true;
}
