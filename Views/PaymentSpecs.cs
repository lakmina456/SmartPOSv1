using System.Windows;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>
/// The two lists Pay Now picks from: Credit Card Terminal Manager (tutorial D479: General Settings "Use Multiple Credit Card
/// Terminals") and Food Coupon Manager (D483, D546: "Use Multiple Types of Food Coupons"). Each is opened from its "..."
/// button as a picker with Add / Edit / View / Delete.
/// </summary>
public static class PaymentSpecs
{
    public const string Terminals = "card_terminals";
    public const string FoodCoupons = "food_coupons";

    private static TablePageSpec Terminal()
    {
        var s = new TablePageSpec(Terminals, "Credit Card Terminal Manager", "Terminal");
        s.Std();
        s.Col("Name", "Name", required: true).Col("Credit Card Terminal Number", "TerminalNumber").Col("Bank Name", "BankName")
            .Col("Is Active", "IsActive", edit: Views.DetailKind.Check, def: true).Col("Account Name", "AccountName");
        return s;
    }

    private static TablePageSpec Coupon()
    {
        var s = new TablePageSpec(FoodCoupons, "Food Coupon Manager", "Food Coupon");
        s.Std();
        s.Col("Name", "Name", required: true).Col("Commission Percent", "CommissionPercent", CellKind.Number, "0.##");
        s.Validate = r => r.Number("CommissionPercent") is < 0 or >= 100 ? "Commission Percent must be from 0 to below 100." : null;
        return s;
    }

    /// <summary>Opens the picker over the window in front; the picked row, or null when cancelled.</summary>
    public static Models.SetUpRecord? Pick(StoreData store, string table, Window? owner)
    {
        var view = new TablePageView(store, table == Terminals ? Terminal() : Coupon(), isPicker: true);
        var window = new TablePageWindow(view, 820, 460, isPicker: true) { Owner = owner };
        return window.ShowDialog() == true ? view.SelectedRecord : null;
    }
}
