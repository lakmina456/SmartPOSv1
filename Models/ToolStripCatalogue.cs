namespace SmartPOSv1.Models;

/// <summary>
/// Optional tool strip buttons offered by Manage Tool Strip Button (beyond the factory layout).
/// Ids match the icon files ts_&lt;id&gt;.png drawn by Assets/Toolbar/make_icons.py (CATALOGUE).
/// </summary>
public static class ToolStripCatalogue
{
    public static readonly IReadOnlyList<(string Id, string Caption)> Buttons =
    [
        ("add_item_note", "Add Invoice Item Note"),
        ("invoice_estimate", "Invoice Estimate"),
        ("add_money", "Add Money To Cash Register"),
        ("dining_table", "Dining Table Manager"),
        ("invoice_from_excel", "Create Invoice From Excel"),
        ("daily_sales", "Daily Sales Manager"),
        ("gift_card", "Gift Card Manager"),
        ("purchase_return", "Purchase Return Manager"),
        ("purchase_order", "Purchase Order Manager"),
        ("grn", "GRN Manager"),
        ("receive_payment_mgr", "Receive Payment Manager"),
        ("customer_receipt", "New Customer Receipt"),
        ("customer_item", "Add Customer Item"),
        ("fa_transaction", "Add New FA Transaction"),
        ("cheque_fa", "Issue Cheque FA Transaction"),
        ("simple_price", "Simple Change Price"),
        ("tax_structure", "Show Tax Structure Detail"),
        ("edit_sales_tax", "Edit Tax"),
        ("change_sales_tax", "Change Sales Tax"),
        ("purchase_history", "View Purchase Price History"),
        ("appointments", "Appointment Calendar"),
        ("licenses", "Additional Licenses"),
        ("apply_coupon", "Apply Coupon To Invoice"),
        ("invoice_token", "Print Invoice As Token"),
        ("sell_package", "Sell Package"),
        ("package_history", "Sales History For Package"),
        ("break_item", "Break Invoice Item"),
        ("time_token", "Time Token"),
        ("time_in_out", "Time In Time Out"),
        ("stock_transfer", "Add Stock Transfer"),
        ("start_register", "Start Cash Register"),
        ("end_register", "End Cash Register"),
        ("open_register", "Open Cash Register"),
        ("add_notes", "Add Notes"),
        ("calculator", "Calculator"),
        ("on_screen_keyboard", "On Screen Keyboard"),
        ("currency_calculator", "Currency Calculator"),
        ("add_label", "Add Label ( Ctrl+L or Alt +L )"),
        ("apply_offer", "Apply Offer on Complete Sales Invoice"),
    ];
}
