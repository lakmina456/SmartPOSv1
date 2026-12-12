using System.Windows;
using System.Windows.Input;
using SmartPOSv1.Models;

namespace SmartPOSv1.Views;

/// <summary>
/// Cash Register Amount Details (behaviour_map 10): read-only summary.
/// Total = Cash + ChequeAmount + CardAmount + FoodCouponAmount. Esc/Close dismiss; Print (F5) returns true.
/// </summary>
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
        // Prefer computed sum so the footer always matches the parts (HDPOS deep arithmetic).
        TotalText.Text = Format(register.Cash + register.ChequeAmount + register.CardAmount + register.FoodCouponAmount);
        PreviewKeyDown += (_, e) =>
        {
            if (e.Key != Key.F5 || Keyboard.Modifiers != ModifierKeys.None) return;
            DialogResult = true;
            e.Handled = true;
        };
    }

    /// <summary>F8 does nothing on this window (HDPOS: only Close / Esc / Print).</summary>
    protected override void Accept() { }

    private void Close_Click(object sender, RoutedEventArgs e) => DialogResult = false;

    private void Print_Click(object sender, RoutedEventArgs e) => DialogResult = true;
}
