using SmartPOSv1.Infrastructure;

namespace SmartPOSv1.Models;

/// <summary>A shop (business location) with its own document numbering and cash registers.</summary>
public sealed class BusinessLocation
{
    public required string ShopName { get; set; }
    public required string DocumentPrefix { get; set; }
    public int DocumentStartNumber { get; set; } = 1;
    public string TinNo { get; set; } = "";
    public required string CompanyName { get; set; }
    public required string Address1 { get; set; }
    public string Address2 { get; set; } = "";
    public required string City { get; set; }
    public required string Phone { get; set; }
    public List<CashRegisterInfo> Registers { get; } = [];

    // ---- View / Add Business Location (13_Business_Location_Employees/0092, 0093) ----
    public string State { get; set; } = "Western";
    public string Country { get; set; } = "Sri Lanka";
    public string Pin { get; set; } = "";
    public string Mobile { get; set; } = "";
    public string Email { get; set; } = "";
    public string Website { get; set; } = "";
    public string LocationTinNo { get; set; } = "";
    public string EsicNo { get; set; } = "";
    public string LbtNo { get; set; } = "";
    public string CstNo { get; set; } = "";
    public string PtRegistrationNo { get; set; } = "";
    public string Fax { get; set; } = "";
    public string ServiceTaxNo { get; set; } = "";
    public string GstNo { get; set; } = "";
    public string UdyamRegNo { get; set; } = "";
    public string FssaiNo { get; set; } = "";
    public string DefaultWarehouse { get; set; } = "";
    public string TermsAndConditions { get; set; } = "Goods once sold are exchanged within 7 days with the bill.";
    public bool EnableEmail { get; set; }
    /// <summary>The Printer Setting this location prints its documents with (<see cref="PrinterSetting"/>).</summary>
    public Guid? PrinterSettingId { get; set; }
    public bool PrintSecondReceipt { get; set; }
    public bool AskToPrintSecondReceipt { get; set; }
    public string SecondReceiptPrinter { get; set; } = "";
    public const string DefaultPrinterChoice = "Default Printer";
    public string SecondReceiptFormat { get; set; } = "";
    public int SecondReceiptCount { get; set; } = 1;
    public bool MoveStockOfDeletedInvoices { get; set; }
    public string DeletedInvoiceWarehouse { get; set; } = "";
    public bool SaveInvoiceAsFile { get; set; }
    public string InvoiceReportFormat { get; set; } = "";
    public string InvoiceFilePathTemplate { get; set; } = "";
    public bool SaveSalesReturnAsFile { get; set; }
    public string SalesReturnReportFormat { get; set; } = "";
    public string SalesReturnFilePathTemplate { get; set; } = "";

    public string FullAddress => string.Join(Environment.NewLine,
        new[] { Address1, Address2, City }.Where(s => s.Length > 0));

    public override string ToString() => ShopName;
}

/// <summary>A cash drawer and what it currently holds.</summary>
public sealed class CashRegisterInfo
{
    public required string Name { get; set; }
    public required BusinessLocation Location { get; init; }
    public decimal Cash { get; set; }
    public int ChequeCount { get; set; }
    public decimal ChequeAmount { get; set; }
    public decimal FoodCouponAmount { get; set; }
    public List<CardSlip> CardSlips { get; } = [];

    public decimal CardAmount => CardSlips.Sum(s => s.Amount);
    public decimal Total => Cash + ChequeAmount + CardAmount + FoodCouponAmount;

    // ---- Manage Cash Register columns (08_GRN_Purchase/0066, 10_Cash_Registers/0081) ----
    /// <summary>"01" of "01 - Manager's Drawer".</summary>
    public string RegisterNumber => Name.Split(" - ", 2)[0];
    /// <summary>"Manager's Drawer" of "01 - Manager's Drawer".</summary>
    public string RegisterName => Name.Contains(" - ") ? Name.Split(" - ", 2)[1] : Name;
    public string LocationName => Location.ShopName;
    /// <summary>The first register of a location is its main cash register.</summary>
    public bool IsMain => Location.Registers.Count > 0 && ReferenceEquals(Location.Registers[0], this);
    public string IsMainText => IsMain ? "Yes" : "No";
    /// <summary>False once the register is disabled in Manage Cash Register.</summary>
    public bool IsInUse { get; set; } = true;
    public string IsInUseText => IsInUse ? "Yes" : "No";

    /// <summary>Cash Register Prefix (0083), e.g. "MD" for the Manager's Drawer.</summary>
    public string Prefix { get; set; } = "";
    /// <summary>Login the register is associated with ("Associate Cash Register with this Login").</summary>
    public string Login { get; set; } = "";
    /// <summary>An adjustment register only takes adjustments (Show Adjusted Cash Register).</summary>
    public bool IsAdjustment { get; set; }
    /// <summary>The location's master cash register: Start Cash Register takes the opening balance from it. Set by hand
    /// (Is Master Cash Register, shown while gen.master_register_only is on); it is not the main register.</summary>
    public bool IsMaster { get; set; }
    public bool IsLimitedItem { get; set; }
    public string IsAdjustmentText => IsAdjustment ? "Yes" : "No";
    public string IsLimitedItemText => IsLimitedItem ? "Yes" : "No";

    public override string ToString() => Name;
}

/// <summary>A card payment slip kept in a register until it is transferred.</summary>
public sealed class CardSlip(string approvalNumber, DateTime date, decimal amount) : ObservableObject
{
    private bool _isSelected;

    public string ApprovalNumber { get; } = approvalNumber;
    public DateTime Date { get; } = date;
    public decimal Amount { get; } = amount;
    public bool IsSelected { get => _isSelected; set => SetProperty(ref _isSelected, value); }
}

/// <summary>A tool strip button on the billing screen. "Blank" entries are the gaps between groups.</summary>
public sealed class ToolStripButton(string id, string caption, string icon, System.Windows.Input.ICommand? command,
    object? parameter = null, string right = "")
{
    public const string BlankId = "blank";

    public string Id { get; } = id;
    /// <summary>The tooltip. "Add Spot Discount" reads "Apply Manual Discount" while only manual discounts are used.</summary>
    public string Caption { get; set; } = caption;
    public string Icon { get; } = icon;
    public System.Windows.Input.ICommand? Command { get; } = command;
    public object? Parameter { get; } = parameter;
    /// <summary>The functionality it needs (Access Rights), or empty.</summary>
    public string Right { get; } = right;
    public bool IsBlank => Id == BlankId;

    public static ToolStripButton Blank() => new(BlankId, "Blank", "", null);
}
