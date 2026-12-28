namespace SmartPOSv1.Models;

/// <summary>
/// A Printer Setting (Manage Printer Setting, Business Location > Printer Setting): the report format each document type prints
/// with. Default_Laser and Default_Text are the two system settings and cannot be changed; every business location points at
/// one setting, and its own "&lt;shop&gt;_Printer Setting" is a copy of Default_Laser (live original, STEP0 bl_*.png).
/// </summary>
public sealed class PrinterSetting
{
    public const string DefaultLaser = "Default_Laser";
    public const string DefaultText = "Default_Text";
    public const string SalesInvoice = "Sales Invoice";
    public const string Estimate = "Estimate";

    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public bool IsSystem { get; set; }

    /// <summary>Document type to report format; an empty format is a cleared one.</summary>
    public Dictionary<string, string> Formats { get; } = new(StringComparer.OrdinalIgnoreCase);

    public string IsSystemText => IsSystem ? "Yes" : "No";

    public string FormatOf(string documentType) => Formats.TryGetValue(documentType, out var format) ? format : "";

    public PrinterSetting CloneAs(string name)
    {
        var copy = new PrinterSetting { Name = name };
        foreach (var (type, format) in Formats) copy.Formats[type] = format;
        return copy;
    }

    /// <summary>The two system settings, as the live original holds them (its database, 28 Dec 2026).</summary>
    public static IEnumerable<PrinterSetting> SystemSettings()
    {
        yield return Of(DefaultLaser, Laser);
        yield return Of(DefaultText, Text);
    }

    /// <summary>The document types of the system settings and their factory report formats, in the original's order.</summary>
    public static IReadOnlyList<(string Type, string Format)> Factory(string systemName) => systemName == DefaultText ? Text : Laser;

    private static PrinterSetting Of(string name, (string Type, string Format)[] rows)
    {
        var setting = new PrinterSetting { Name = name, IsSystem = true };
        foreach (var (type, format) in rows) setting.Formats[type] = format;
        return setting;
    }

    private static readonly (string Type, string Format)[] Laser =
    [
        ("Advance Booking", "Advance Booking Laser"),
        ("C.R. Session", "Cash Register Session Details_Laser"),
        ("Cancel Appointment Details", "Cancel Appointment Details_Laser"),
        ("Cash Register Amount Details", "Cash_Register_Amount_Details_3_Inch_Thermal_Laser"),
        ("Cash Transfer Document Details", "Cash_Transfer_Document_Details_3_Inch_Thermal_Laser"),
        ("Change Price", "ChangePriceDocument_Laser"),
        ("Cheque", "Cheque Details Laser"),
        ("Customer Item", "Customer Item Details_Laser"),
        ("Customer Receipt", "Customer Receipt 3 Inches_Laser"),
        ("Delivery Challan", "DeliveryNote_Laser"),
        ("Dump Stock Correction", "Stock Correction For Dump Items_Laser"),
        ("Estimate", "Estimate Slip_Laser"),
        ("FA Transaction Document", "FA Transaction Document Laser"),
        ("Financial Account Transaction", "FA Transaction Laser"),
        ("Gift Card", "Gift Card _Laser"),
        ("GRN", "GRN_Laser"),
        ("Loading Document", "Loading Document Detail_Laser"),
        ("Loyalty Point Redemption OTP", "Loyalty Point Redemption OTP_Laser"),
        ("Make Plan", "Make Plan_Laser"),
        ("New Appointment Details", "New Appointment Details_Laser"),
        ("Notes", "Notes_Laser"),
        ("Package Utilization", "Package Utilization Laser"),
        ("Payment To Supplier Details", "Payment To Supplier Details_Laser"),
        ("Purchase Order", "Purchase Order_Laser"),
        ("Purchase Return", "Purchase Return_Laser"),
        ("Received Payments By Customer", "Payment Acknowledgement_Laser"),
        ("Sales Invoice", "Sales Invoice_Laser"),
        ("Sales Return", "Sales Return_Laser"),
        ("Sell Package", "Package Details Laser"),
        ("Sold Package Item Details", "Sold Package Item Details Laser"),
        ("Stock Correction", "Stock Correction_Laser"),
        ("Stock Transfer", "Stock Transfer_Laser"),
        ("Stock Transfer Request", "Stock Transfer Request_Laser"),
        ("Supplier Credit Note", "Supplier Credit Note_Laser"),
        ("Time Token", "Time Token Details Laser"),
        ("Time Token Detail", "Time Token Sticker_Laser"),
        ("Update Appointment Details", "Update Appointment Details_Laser"),
        ("Visit", "Visit Details Laser"),
    ];

    private static readonly (string Type, string Format)[] Text =
    [
        ("Advance Booking", "Advance Booking Text"),
        ("C.R. Session", "Cash Register Session Details_Text"),
        ("Cancel Appointment Details", "Cancel Appointment Details_Text"),
        ("Cash Register Amount Details", "Cash_Register_Amount_Details_3_Inch_Thermal_Text"),
        ("Cash Transfer Document Details", "Cash_Transfer_Document_Details_3_Inch_Thermal_Text"),
        ("Change Price", "ChangePriceDocument_Text"),
        ("Cheque", "Cheque Details Text"),
        ("Customer Item", "Customer Item Details_Text"),
        ("Customer Receipt", "Customer Receipt 3 Inches_Text"),
        ("Delivery Challan", "DeliveryNote_Text"),
        ("Dump Stock Correction", "Stock Correction For Dump Items_Text"),
        ("Estimate", "Estimate Slip_Text"),
        ("FA Transaction Document", "FA Transaction Text"),
        ("Financial Account Transaction", "FA Transaction Text"),
        ("Gift Card", "Gift Card _Text"),
        ("GRN", "GRN_Text"),
        ("Make Plan", "Make Plan_Text"),
        ("New Appointment Details", "New Appointment Details_Text"),
        ("Notes", "Notes_Text"),
        ("Package Utilization", "Package Utilization Text"),
        ("Payment To Supplier Details", "Payment To Supplier Details_Text"),
        ("Purchase Order", "Purchase Order_Text"),
        ("Purchase Return", "Purchase Return_Text"),
        ("Received Payments By Customer", "Payment Acknowledgement_Text"),
        ("Sales Invoice", "Sales Invoice_Text"),
        ("Sales Return", "Sales Return_Text"),
        ("Sell Package", "Package Details Text"),
        ("Sold Package Item Details", "Sold Package Item Details Text"),
        ("Stock Correction", "Stock Correction_Text"),
        ("Stock Transfer", "Stock Transfer_Text"),
        ("Stock Transfer Request", "Stock Transfer Request_Text"),
        ("Supplier Credit Note", "Supplier Credit Note_Text"),
        ("Time Token", "Time Token Details Text"),
        ("Time Token Detail", "Time Token Sticker_Text"),
        ("Update Appointment Details", "Update Appointment Details_Text"),
    ];
}

/// <summary>A row of the Document Type / Report Format grid of Manage Printer Setting.</summary>
public sealed record PrinterFormatRow(string DocumentType, string ReportFormat);

/// <summary>
/// An Additional Receipts Printer (Business Location > Additional Receipt Printers, tutorial D377): an extra copy of the bill
/// that goes to its own printer with its own report format, with the invoice or the estimate. The list is one for the store.
/// </summary>
public sealed class AdditionalReceiptPrinter
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public bool IsActive { get; set; } = true;
    public string PrinterName { get; set; } = "";
    public string PrintFormat { get; set; } = "";
    public int PrintCount { get; set; } = 1;
    public bool IsPrintAsToken { get; set; }
    public bool IsPrintedWithInvoice { get; set; }
    public bool IsPrintedWithEstimate { get; set; }
    public bool IsPrintedWithAdvanceBooking { get; set; }

    public string IsActiveText => IsActive ? "Yes" : "No";
    public string IsPrintedWithInvoiceText => IsPrintedWithInvoice ? "Yes" : "No";
    public string IsPrintedWithEstimateText => IsPrintedWithEstimate ? "Yes" : "No";
}
