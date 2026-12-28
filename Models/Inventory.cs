using SmartPOSv1.Infrastructure;

namespace SmartPOSv1.Models;

/// <summary>
/// A warehouse of a business location (Manage Stock > List of Warehouses, 09_Stock/0068; Warehouse Management,
/// 0076/0077). Every location has a default warehouse named after the shop and a "-Stock Correction" warehouse that
/// holds the difference written off by stock corrections. Stock in a correction warehouse is not counted in the item's
/// stock.
/// </summary>
public sealed class Warehouse
{
    public required string Name { get; set; }
    public required BusinessLocation Location { get; set; }
    public bool IsDefault { get; set; }
    public bool IsUsedForStockCorrection { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsTransit { get; set; }
    /// <summary>The customer whose warehouse this is (tutorial D139), by code; empty for the shop's own.</summary>
    public string CustomerCode { get; set; } = "";

    public bool IsAssociatedWithCustomer => CustomerCode.Length > 0;

    /// <summary>The customer's name, filled in for the warehouse list's Customer column.</summary>
    public string CustomerName { get; set; } = "";

    /// <summary>The "All Warehouses" row at the top of Manage Stock's warehouse list (not a real warehouse).</summary>
    public bool IsAllRow { get; init; }

    public string LocationName => IsAllRow ? "" : Location.ShopName;
    public string IsDefaultText => IsAllRow ? "" : IsDefault ? "Yes" : "No";
    public string IsUsedForStockCorrectionText => IsAllRow ? "" : IsUsedForStockCorrection ? "Yes" : "No";
    public string IsActiveText => IsActive ? "Yes" : "No";
    public string IsTransitText => IsTransit ? "Yes" : "No";

    public override string ToString() => Name;
}

/// <summary>Kinds of document listed in Transfer Stock (09_Stock/0074): the "Stock Transfer Type" column.</summary>
public enum StockDocumentType { StockTransfer, StockCorrection, DumpStock, TransferRequest }

/// <summary>Where a stock document stands. Held documents keep their lines and move no stock.</summary>
public enum StockDocumentStatus { Saved, Held }

/// <summary>One item line of a stock transfer or a stock correction.</summary>
public sealed class StockDocumentLine : ObservableObject
{
    private int _serialNo;
    private decimal _quantity;
    private string _note = "";

    public StockDocumentLine(Product product, decimal quantity, decimal systemStock)
    {
        Product = product;
        _quantity = quantity;
        SystemStock = systemStock;
    }

    public Product Product { get; }
    public string Barcode => Product.Barcode;
    public string SearchCode => Product.SearchCode;
    public string ItemName => Product.Name;
    public string Unit => Product.Unit;
    public string Category => Product.Category;
    public decimal SalesPrice => Product.Price;
    public decimal Mrp => Product.Mrp;
    public decimal PurchasePrice => Product.LastPurchasePrice;

    public int SerialNo { get => _serialNo; set => SetProperty(ref _serialNo, value); }

    /// <summary>Transfer: quantity moved. Correction: the actual stock counted.</summary>
    public decimal Quantity
    {
        get => _quantity;
        set
        {
            if (!SetProperty(ref _quantity, value)) return;
            OnPropertyChanged(nameof(MissingStock));
        }
    }

    /// <summary>Stock in the source warehouse when the line was added (System Stock / Available Quantity).</summary>
    public decimal SystemStock { get; set; }

    /// <summary>Correction: system stock minus the actual stock counted (0073 shows System 0, Actual 1, Missing -1).</summary>
    public decimal MissingStock => SystemStock - Quantity;

    public string Note { get => _note; set => SetProperty(ref _note, value); }

    public StockDocumentLine Copy() => new(Product, Quantity, SystemStock) { SerialNo = SerialNo, Note = Note };
}

/// <summary>
/// A stock transfer between two warehouses (Warehouse To Warehouse Stock Transfer, 09_Stock/0075-0080) or a stock
/// correction (Stock Correction, 0073). Both list in Transfer Stock (0074) with their type.
/// </summary>
public sealed class StockDocument
{
    public required string Number { get; init; }
    public required StockDocumentType Type { get; init; }
    public DateTime Date { get; set; }
    public required string BusinessLocation { get; set; }
    public string FromWarehouse { get; set; } = "";
    public string ToWarehouse { get; set; } = "";
    public string Employee { get; set; } = "Admin";
    public string Comment { get; set; } = "";
    public string DriverName { get; set; } = "";
    public bool IsContainerTransfer { get; set; }
    public StockDocumentStatus Status { get; set; } = StockDocumentStatus.Saved;
    public List<StockDocumentLine> Lines { get; set; } = [];

    public string TypeText => Type switch
    {
        StockDocumentType.StockTransfer => "STOCK TRANSFER",
        StockDocumentType.StockCorrection => "STOCK CORRECTION",
        StockDocumentType.DumpStock => "DUMP STOCK",
        _ => "STOCK TRANSFER REQUEST",
    };
    public string StatusText => Status.ToString();
    public string IsContainerTransferText => IsContainerTransfer ? "Yes" : "No";
    public decimal TotalQuantity => Lines.Sum(l => l.Quantity);
}

/// <summary>One row of the Cash Register Transaction window (10_Cash_Registers/0082).</summary>
public sealed record CashRegisterTransaction(DateTime Date, string Type, string CurrencyType, string CurrencySubType,
    decimal Credit, decimal Debit, string Narration, string DocumentNumber);

/// <summary>Cash moved between registers from the billing screen's Cash Transfer (credited to one, debited from the other).</summary>
public sealed record CashTransferRecord(string Number, DateTime Date, string FromRegister, string ToRegister, decimal Amount,
    string StartEndRegister = "")
{
    /// <summary>The bank account number the money went to; then <see cref="ToRegister"/> is empty.</summary>
    public string ToBankAccount { get; init; } = "";
    /// <summary>The card slips sent with the transfer.</summary>
    public decimal CardAmount { get; init; }
    /// <summary>The note typed on Add New Cash Transfer or End Cash Register (Transfer Cash, Note column).</summary>
    public string Note { get; init; } = "";
    public string Destination => ToBankAccount.Length > 0 ? $"Bank {ToBankAccount}" : ToRegister;
    /// <summary>What Transfer Cash shows under Start /End Cash Register for a transfer made by Start Cash Register.</summary>
    public const string Started = "Started CashRegister";
    /// <summary>The same column for a transfer made by End Cash Register (tutorial D408).</summary>
    public const string Ended = "Ended CashRegister";
}

/// <summary>An employee (Employees, 13_Business_Location_Employees/0094, 0095).</summary>
public sealed class Employee
{
    public required string Code { get; init; }
    public string FirstName { get; set; } = "";
    public string MiddleName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string SearchCode { get; set; } = "";
    public DateTime? DateOfBirth { get; set; }
    public string MaritalStatus { get; set; } = "";
    public string Gender { get; set; } = "";
    public DateTime JoiningDate { get; set; } = DateTime.Today;
    public string BusinessLocation { get; set; } = "";
    public string Department { get; set; } = "";
    public string Designation { get; set; } = "";
    public bool CanRequestReportsBySms { get; set; }
    public bool CanApproveAccessBySms { get; set; }
    public bool NotAnEmployee { get; set; }
    public bool CanHaveAppointment { get; set; }
    public bool CanBeAttachedToAppointment { get; set; } = true;
    public string UserName { get; set; } = "";
    /// <summary>SHA-256 of the login password (hex), or empty when none is set. The password itself is never kept.</summary>
    public string PasswordHash { get; private set; } = "";
    public bool HasPassword => PasswordHash.Length > 0;

    public void SetPassword(string password) =>
        PasswordHash = password.Length == 0 ? "" : SmartPOSv1.Infrastructure.Data.PasswordHasher.Hash(password);

    /// <summary>Loads a stored hash from the database (never a plaintext password).</summary>
    public void RestorePasswordHash(string hash) => PasswordHash = hash ?? "";

    public bool IsActive { get; set; } = true;
    public bool NeedsAdministratorPermission { get; set; }
    public string Address1 { get; set; } = "";
    public string Address2 { get; set; } = "";
    public string City { get; set; } = "";
    public string State { get; set; } = "";
    public string Country { get; set; } = "Sri Lanka";
    public string Zip { get; set; } = "";
    public string Telephone { get; set; } = "";
    public string Fax { get; set; } = "";
    public string Mobile { get; set; } = "";
    public string Email { get; set; } = "";
    public string Website { get; set; } = "";
    public string WorkShift { get; set; } = "";
    public decimal HourRate { get; set; }
    public decimal SalesCommissionPercent { get; set; }
    public string CommissionQuickPosition { get; set; } = "";
    public bool ApplyCommissionByCalculation { get; set; }
    public bool HasLimitedSpotDiscount { get; set; }
    public decimal MaximumSpotDiscountPercent { get; set; }
    public string Qualification { get; set; } = "";

    public string Name => string.Join(" ", new[] { FirstName, MiddleName, LastName }.Where(s => s.Length > 0));
    public string IsActiveText => IsActive ? "Yes" : "No";
    public string CanHaveAppointmentText => CanHaveAppointment ? "Yes" : "No";
    public string PicturePath => "/Assets/Customers/person.png";
    public override string ToString() => Name;
}

/// <summary>Customer loyalty points earned or spent (Loyalty Transaction Details, 11_Customers/0086).</summary>
public sealed record LoyaltyTransaction(string Location, string CustomerName, DateTime Date, decimal CreditPoints,
    decimal DebitPoints, decimal UsedCreditPoints, string Narration);
