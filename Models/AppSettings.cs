using System.Globalization;

namespace SmartPOSv1.Models;

/// <summary>
/// The values of every Settings dialog (Set-Up > Settings, 19_Settings/0168-0204), kept by key for this session.
/// Defaults are the values the reference screenshots show. The settings the app acts on have typed properties below;
/// the others are saved and shown again but change nothing yet (see reports/settings-gap-list.md).
/// </summary>
public sealed class AppSettings
{
    private readonly Dictionary<string, string> _values = new(StringComparer.OrdinalIgnoreCase);

    public AppSettings()
    {
        foreach (var (key, value) in Defaults) _values[key] = value;
    }

    public event EventHandler? Changed;

    public string Get(string key, string fallback = "") => _values.TryGetValue(key, out var v) ? v : fallback;
    public bool Flag(string key) => Get(key) == bool.TrueString;
    public decimal Number(string key) =>
        decimal.TryParse(Get(key), NumberStyles.Number, CultureInfo.CurrentCulture, out var n) ? n : 0;

    public void Set(string key, string value) => _values[key] = value;

    /// <summary>All current keys for persistence (ConfigSettings seed / sync).</summary>
    public IReadOnlyDictionary<string, string> Snapshot() =>
        new Dictionary<string, string>(_values, StringComparer.OrdinalIgnoreCase);

    /// <summary>Saves a dialog's values at once and tells the screens that read them.</summary>
    public void Apply(IEnumerable<KeyValuePair<string, string>> values)
    {
        foreach (var (k, v) in values) _values[k] = v;
        Changed?.Invoke(this, EventArgs.Empty);
    }

    // ---- Invoice Settings (0169) the billing screen acts on ----
    public bool WarnNegativeStock => Flag("inv.warn_negative_stock");
    public bool WarnPriceBelowPurchase => Flag("inv.warn_price_below_purchase");
    public bool WarnExpired => Flag("inv.warn_expired");
    public bool UseCustomerGroupPrice => Flag("inv.use_group_price");
    public bool CustomerWarehouses => Flag("gen.customer_warehouse");
    public bool IsCustomerMandatory => Flag("inv.customer_mandatory");
    public bool CollectCommission => Flag("inv.card_commission_from_customer");
    public bool MultipleCards => Flag("gen.card_types");
    public bool CardTerminals => Flag("gen.card_terminals");
    public bool MultipleFoodCoupons => Flag("gen.coupon_types");
    public bool UseFinanceAgency => Flag("inv.finance_agency");
    public bool EmailInvoice => Flag("inv.email_customer");
    public bool AlwaysSendEmail => Flag("inv.always_email");
    public int InvoicesToPrint => Math.Max(1, (int)Number("inv.invoices_to_print"));

    /// <summary>The key a login's value is kept under: "Startup Windows" is its own for each login (tutorial D227), the rest is shared.</summary>
    public static string KeyFor(string key, string login) => key == StartupKey && login.Length > 0 ? $"{key}@{login.ToLowerInvariant()}" : key;
    private const string StartupKey = "gen.startup";

    /// <summary>The window a login starts with: "Billing Window", "Setup Window" or "Dashboard".</summary>
    public string StartupWindow(string login) => Get(KeyFor(StartupKey, login), Get(StartupKey));

    public bool ShowHoldNotePanel => Flag("inv.hold_note_panel");
    public bool AskForHoldNote => Flag("inv.ask_hold_note");
    /// <summary>Held Invoice lists the bills held in the last days; 0 lists all.</summary>
    public int HoldDays => Math.Max(0, (int)Number("inv.hold_days"));
    public bool PrintTokenOnHold => Flag("inv.token_hold");
    public bool PrintTokenForRemovedItem => Flag("inv.token_removed");
    /// <summary>Lines the cashier may remove from one bill; 0 is no limit.</summary>
    public int MaxItemsRemoved => Math.Max(0, (int)Number("inv.max_items_removed"));
    public bool AskQuantity => Flag("inv.ask_quantity");
    public bool AskPrice => Flag("inv.ask_price");
    /// <summary>Code Format's Document Prefix for invoices: the letters in "SP-I00012" (tutorial D570).</summary>
    public const string InvoiceLettersKey = "code.prefix.invoice";
    public string InvoiceLetters => Get(InvoiceLettersKey, "I");

    public bool ManualDiscount => Flag("inv.manual_discount");
    public bool EveryItemOnNewLine => ManualDiscount && Flag("inv.discount_line");
    public bool SearchNameByBarcode => Flag("inv.accept_barcode");
    public bool SearchNameByCode => Flag("inv.accept_search_code");
    public bool AllowZeroTotal => Flag("inv.zero_total");
    public bool IsExecutiveMandatory => Flag("inv.exec_mandatory");
    public bool ShowItemExecutivePanel => Flag("inv.exec_item_panel");
    public bool CommissionForItemsWithoutExecutiveOnly => Flag("inv.exec_commission_items") && Flag("inv.exec_invoice_level") && ShowItemExecutivePanel;
    public bool ShowExpressPay => Flag("inv.show_express");
    public bool ShowOfferDetails => Flag("inv.offer_details");
    public bool ShowUnitColumn => Flag("inv.show_mu_column");
    public bool ShowDescriptionColumn => Flag("inv.show_description");
    public bool ShowMrpColumn => Flag("inv.show_mrp");
    public bool ShowHsnColumn => Flag("inv.show_hsn");
    public string FirstControl => Get("inv.first_control", "Barcode");
    public string DefaultPaymentMode => Get("inv.default_payment_mode", "Cash");
    public bool CommissionWithCharges => Get("inv.exec_commission_with_charges", "True") == "True";
    public bool ChangePriceOnEnter => Flag("inv.price_on_enter");
    public bool GrnDuplicateSupplierInvoiceAllowed => Get("gen.grn_duplicate_supplier_no", "True") == "True";
    public string DefaultSalesTax => Get("gen.default_sales_tax");
    public string DefaultPurchaseTax => Get("gen.default_purchase_tax");
    public string DefaultSalesUnit => Get("gen.default_sales_unit") is { Length: > 0 } unit ? unit : "Qty";
    public string DefaultPurchaseUnit => Get("gen.default_purchase_unit") is { Length: > 0 } unit ? unit : "Qty";
    public string NumpadShow => Get("gen.numpad", "none");
    public bool NumpadSevenOnTop => Get("gen.numpad_layout") == "789";
    public bool GrnChargesToSupplier => Flag("gen.grn_charges_supplier");
    public bool GrnDiscountNoEffect => Flag("gen.grn_discount_no_effect");
    public bool ApplyAdditionalCharges => Flag("inv.additional_charges");
    public bool ApplyAdditionalTax => Flag("inv.additional_tax");
    public string DefaultAdditionalTax => Get("inv.default_additional_tax");
    /// <summary>Added to every purchase price in Show Purchase Price.</summary>
    public decimal PurchasePriceAddPercent => Number("inv.purchase_price_add_percent");
    /// <summary>Digits that make a mobile number unique (tutorial D692); 0 compares the whole number.</summary>
    public int PhoneLength => Math.Max(0, (int)Number("gen.phone_length"));
    /// <summary>Sales returns are taken against invoices of the last days; 0 is no limit.</summary>
    public int ReturnDays => Math.Max(0, (int)Number("gen.return_days"));
    public decimal DefaultCreditLimit => Number("gen.credit_limit");
    public bool WarnNegativeTransfer => Flag("gen.warn_transfer_negative");
    public bool AllowZeroMrp => Flag("gen.zero_mrp");

    /// <summary>
    /// The earliest date a document may be given (Settings > General > Back Date, tutorial D474), or null without a limit:
    /// a number of days before today, or the last time the chosen day of the month came round.
    /// </summary>
    public DateTime? EarliestDocumentDate(DateTime today)
    {
        if (!Flag("gen.max_back_date")) return null;
        if (Get("gen.back_mode") == "days")
            return Get("gen.back_days").Trim().Length == 0 ? null : today.Date.AddDays(-Math.Max(0, (int)Number("gen.back_days")));
        var day = (int)Number("gen.back_day_of_month");
        if (Get("gen.back_mode") != "month" || day is < 1 or > 31) return null;
        DateTime In(DateTime month) => new(month.Year, month.Month, Math.Min(day, DateTime.DaysInMonth(month.Year, month.Month)));
        return In(today) <= today.Date ? In(today) : In(today.AddMonths(-1));
    }

    /// <summary>Copies of a Receive Payment receipt (Settings > General > All Documents).</summary>
    /// <summary>The code types of "Specify Order To Scan From Barcode" (tutorial D582), and the ones chosen at first.</summary>
    public static readonly string[] ScanTypes = ["Barcode", "CustomFieldBarcode", "AlternateBarcode", "LabelNumber", "BatchNumber"];
    public const string ScanOrderKey = "gen.scan_order", DefaultScanOrder = "Barcode,CustomFieldBarcode,AlternateBarcode";

    /// <summary>What the Barcode box is matched against, in order.</summary>
    public IReadOnlyList<string> ScanOrder => Get(ScanOrderKey, DefaultScanOrder).Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    public int ReceiptsToPrint => Math.Max(1, (int)Number("gen.receipts"));
    public bool ShowReturnablePopup => Flag("inv.show_returnable_popup");
    public bool ShowExpressPayWarning => Flag("inv.express_warning");
    public bool PrintInExpressPay => Flag("inv.express_print");
    public bool AskPrintFormat => Flag("inv.ask_print_format");
    public bool ExpressReturnablePopup => Flag("inv.express_returnable_popup");
    public string ExpressPayMode => Get("inv.express_mode", "Cash");
    public bool AskExpressPayMode => Flag("inv.express_ask_mode");

    // ---- Currency (0174) and Date (0185) ----
    public int AmountDecimals => (int)Number("cur.decimals");
    public bool IndianGrouping => Get("cur.grouping") == "indian";
    public string CurrencySymbol => Get("cur.symbol");
    public bool SymbolRight => Get("cur.position") == "right";
    public string DateFormat => Get("date.format", "dd/MM/yyyy");
    public string TimeFormat => Get("date.time", "hh:mm tt");

    // ---- General (0177) ----
    public bool RemindBackup => Flag("gen.remind_backup");

    /// <summary>12,34,56,789.00 (Indian) or 123,456,789.00, with the symbol on its side, as the Currency Setting sample.</summary>
    public string FormatAmount(decimal value, int? decimals = null)
    {
        var places = decimals ?? AmountDecimals;
        var number = IndianGrouping ? IndianFormat(value, places) : value.ToString("N" + places, CultureInfo.InvariantCulture);
        var symbol = CurrencySymbol;
        return symbol.Length == 0 ? number : SymbolRight ? $"{number} {symbol}" : $"{symbol} {number}";
    }

    public static string IndianFormat(decimal value, int places)
    {
        var negative = value < 0;
        var text = Math.Abs(value).ToString("F" + places, CultureInfo.InvariantCulture);
        var parts = text.Split('.');
        var whole = parts[0];
        var grouped = whole.Length <= 3 ? whole : whole[..^3];
        if (whole.Length > 3)
        {
            var head = grouped;
            var groups = new List<string>();
            while (head.Length > 2) { groups.Insert(0, head[^2..]); head = head[..^2]; }
            if (head.Length > 0) groups.Insert(0, head);
            grouped = string.Join(",", groups) + "," + whole[^3..];
        }
        var result = parts.Length > 1 ? grouped + "." + parts[1] : grouped;
        return negative ? "-" + result : result;
    }

    private static readonly (string, string)[] Defaults =
    [
        // Invoice Settings, Page1 (0169)
        ("inv.warn_negative_stock", "True"), ("inv.warn_price_below_purchase", "True"), ("inv.warn_expired", "False"),
        ("inv.accept_barcode", "True"), ("inv.accept_alt_barcode", "True"), ("inv.warn_not_found", "True"),
        ("inv.invoices_to_print", "1"), ("inv.receipts_to_print", "1"), ("inv.use_group_price", "True"),
        ("inv.show_mu_column", "True"), ("inv.default_payment_mode", "Cash"), ("inv.show_returnable_popup", "True"),
        ("inv.round_off", "0.01"), ("inv.finance_agency", "True"), ("inv.show_express", "True"), ("inv.express_print", "True"),
        ("inv.express_mode", "Cash"), ("inv.express_returnable_popup", "True"), ("inv.card_commission", "0"),
        ("inv.mark_down_percent", "0"),
        // Page2 (0170, 0171)
        ("inv.exec_commission_with_charges", "True"), ("inv.max_items_removed", "0"), ("inv.hold_days", "1"),
        ("inv.purchase_price_add_percent", "0"), ("inv.pictorial_scan", "True"), ("inv.first_control", "Barcode"),
        ("inv.drawer_commands", "27,112,48,55,121"),
        // Currency (0174)
        ("cur.decimals", "2"), ("cur.grouping", "indian"), ("cur.price_decimals", ""), ("cur.qty_decimals", ""),
        ("cur.symbol", ""), ("cur.position", "right"), ("cur.special_symbol", ""), ("cur.special_position", "right"),
        ("cur.font", "Verdana, 8.25, style=Regular"),
        // Technical (0175, 0176)
        ("tech.pictures", "database"), ("tech.quality", "low"), ("tech.cache", "True"), ("tech.cache_folder", "ImageCache"),
        ("tech.cache_size", "1000"), ("tech.cache_days", "30"), ("tech.barcode", "code128"), ("tech.log_days", "30"),
        ("tech.delete_log_days", "30"), ("tech.keep_log", "False"),
        // General (0177-0184)
        ("gen.idle_minutes", "9999"), ("gen.startup", "Billing Window"), ("gen.remind_backup", "True"),
        ("gen.fy_day", "01"), ("gen.fy_month", "04"), ("gen.numpad", "none"), ("gen.scale_prefix_len", "0"),
        ("gen.scale_prefix", "W"), ("gen.scale_includes_prefix", "True"), ("gen.scale_item_len", "6"), ("gen.scale_qty_len", "6"),
        ("gen.scale_qty_decimals", "3"), ("gen.scale_checksum", "0"), ("gen.scale_total_len", "12"),
        ("gen.image_selection_box", "True"), ("gen.advance_tax", "True"), ("gen.emp_autocomplete", "True"),
        ("gen.receive_payment_enforce", "True"), ("gen.grn_duplicate_supplier_no", "True"), ("gen.zero_mrp", "True"),
        ("gen.markup", "0"), ("gen.phone_length", "10"), ("gen.credit_limit", "0"), ("gen.search_delay", "500"),
        ("gen.doc_round_off", "0.01"), ("gen.regional_font", "Verdana, 8.25, style=Regular"), ("gen.receipts", "1"),
        ("gen.receipt_returnable", "True"), ("gen.return_days", "0"), ("gen.camera", "True"), ("gen.customer_item", "True"),
        // Date (0185), Backup (0186)
        ("date.format", "dd/MM/yyyy"), ("date.time", "hh:mm tt"),
        ("bak.on_close", "True"), ("bak.keep", "10"), ("bak.folder", @"C:\SmartPOS\Backup"),
        // Weighing scale, pole display: 19_Settings_Deep/08_Weighing_Scale and 18_Pole_Display (the values their enable rules show)
        ("ws.port", "COM3"), ("ws.baud", "2400"), ("ws.data_bits", "8"), ("ws.parity", "None"), ("ws.stop_bits", "1"),
        ("ws.handshake", "None"), ("ws.allow_change", "True"),
        ("pd.port", "COM3"), ("pd.baud", "9600"), ("pd.data_bits", "8"), ("pd.parity", "None"), ("pd.stop_bits", "1"),
        ("pd.handshake", "None"), ("pd.welcome", "Welcome."), ("pd.thanks", "Thank You!"), ("pd.total", "Total"),
        ("pd.balance", "Balance"), ("pd.wait", "7"), ("pd.line1", "[Name]"), ("pd.line2", "[Price:FormatString=SysCurrency]"),
        ("pd.measured_line1", "[Name]"), ("pd.measured_line2", "[TotalAmount:FormatString=SysCurrency] ([Price:FormatString=SysCurrency] / [MeasuringUnit])"),
        // Code format (0189)
        ("code.type", "Advance Booking"), ("code.prefix", "-AB"), ("code.min_length", "5"), ("code.start", "00001"),
        // User Interface: 19_Settings_Deep/19_User_Interface screenshot
        ("ui.normal_back", "#FFFFFF"), ("ui.normal_text", "#000000"), ("ui.alt_back", "#B0C4DE"), ("ui.alt_text", "#000000"),
        ("ui.sel_back", "#0000FF"), ("ui.sel_text", "#FFFFFF"), ("ui.empty_back", "#D3D3D3"), ("ui.header_text", "#808080"),
        ("ui.header_back", "#D7E2E4"), ("ui.header_font", "Verdana, 12, style=Bold"), ("ui.cell_font", "Verdana, 18, style=Bold"),
        ("ui.tool_size", "40"), ("ui.resize_columns", "True"), ("ui.remember_sizes", "True"),
        // Online shop (0199), FA settings (0200)
        ("shop.url", ""), ("shop.prefix", "ONLC"), ("shop.start", "1"),
        ("fa.purchase", "Purchase A/c"), ("fa.sales", "Sales A/c"), ("fa.purchase_return", "Purchase A/c"),
        ("fa.sales_return", "Sales A/c"), ("fa.exchange", "Purchase A/c"),
    ];
}
