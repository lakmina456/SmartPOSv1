using SmartPOSv1.Infrastructure;

namespace SmartPOSv1.Models;

/// <summary>A shop (business location) with its own document numbering and cash registers.</summary>
public sealed class BusinessLocation
{
    public required string ShopName { get; init; }
    public required string DocumentPrefix { get; init; }
    public int DocumentStartNumber { get; init; } = 1;
    public string TinNo { get; init; } = "";
    public required string CompanyName { get; init; }
    public required string Address1 { get; init; }
    public string Address2 { get; init; } = "";
    public required string City { get; init; }
    public required string Phone { get; init; }
    public List<CashRegisterInfo> Registers { get; } = [];

    public string FullAddress => string.Join(Environment.NewLine,
        new[] { Address1, Address2, City }.Where(s => s.Length > 0));

    public override string ToString() => ShopName;
}

/// <summary>A cash drawer and what it currently holds.</summary>
public sealed class CashRegisterInfo
{
    public required string Name { get; init; }
    public required BusinessLocation Location { get; init; }
    public decimal Cash { get; set; }
    public int ChequeCount { get; set; }
    public decimal ChequeAmount { get; set; }
    public decimal FoodCouponAmount { get; set; }
    public List<CardSlip> CardSlips { get; } = [];

    public decimal CardAmount => CardSlips.Sum(s => s.Amount);
    public decimal Total => Cash + ChequeAmount + CardAmount + FoodCouponAmount;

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
    object? parameter = null)
{
    public const string BlankId = "blank";

    public string Id { get; } = id;
    public string Caption { get; } = caption;
    public string Icon { get; } = icon;
    public System.Windows.Input.ICommand? Command { get; } = command;
    public object? Parameter { get; } = parameter;
    public bool IsBlank => Id == BlankId;

    public static ToolStripButton Blank() => new(BlankId, "Blank", "", null);
}
