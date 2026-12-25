using System.Globalization;
using SmartPOSv1.Infrastructure;

namespace SmartPOSv1.Models;

public enum PurchaseReturnStatus { Saved, Draft }

/// <summary>
/// Goods sent back to a supplier (Set-Up > Purchase Returns; live original, log E-109). The money never goes to the
/// drawer: it clears the supplier's pending GRNs that were ticked, and the rest is the supplier's advance. A draft
/// changes nothing until it is saved.
/// </summary>
public sealed class PurchaseReturn
{
    public required string Number { get; init; }
    public DateTime Date { get; init; }
    public string BusinessLocation { get; set; } = "";
    public string Warehouse { get; set; } = "";

    /// <summary>The GRN the goods came with; empty for a return without a GRN number.</summary>
    public string GrnNumber { get; init; } = "";
    public Supplier? Supplier { get; set; }
    public IReadOnlyList<PurchaseReturnLine> Lines { get; init; } = [];

    /// <summary>Share of the GRN's discount after tax and of its round off that belongs to the returned items.</summary>
    public decimal InvoiceDiscountAmount { get; private set; }
    public decimal GrnRoundOff { get; private set; }
    public decimal RoundOff { get; init; }
    public decimal Adjustment { get; init; }

    /// <summary>What the amount cleared: pending GRNs, the supplier's other pending amount, and the advance that is left.</summary>
    public IReadOnlyList<(string GrnNumber, decimal Amount)> Allocations { get; init; } = [];
    public decimal OtherPendingCleared { get; init; }
    public decimal AdvanceAmount { get; init; }

    public string CashRegister { get; init; } = "";
    public string Creator { get; init; } = "Admin";
    public string Note { get; init; } = "";
    public PurchaseReturnStatus Status { get; init; } = PurchaseReturnStatus.Saved;

    public decimal SubTotal => Lines.Sum(l => l.Item.SubTotalAfterTax);
    public decimal TotalTax => Lines.Sum(l => l.Item.TotalTax);
    public decimal TotalAmount => SubTotal - InvoiceDiscountAmount + GrnRoundOff + RoundOff + Adjustment;
    public string SupplierName => Supplier?.Name ?? "";
    public string StatusText => Status.ToString();

    public PurchaseReturn WithShares(decimal invoiceDiscount, decimal grnRoundOff)
    {
        (InvoiceDiscountAmount, GrnRoundOff) = (invoiceDiscount, grnRoundOff);
        return this;
    }

    /// <summary>Works the shares out of the GRN, by value. A return of the whole GRN takes all of both.</summary>
    public PurchaseReturn WithSharesOf(Grn? grn)
    {
        var whole = grn?.SubTotal ?? 0;
        return whole == 0 ? WithShares(0, 0)
            : WithShares(GrnLine.Round(grn!.InvoiceDiscountAmount * SubTotal / whole), GrnLine.Round(grn.RoundOff * SubTotal / whole));
    }
}

/// <summary>
/// One item of a purchase return. <see cref="Item"/> has the price, discounts and tax of the GRN line, with Quantity as
/// the paid quantity returned and FreeQuantity as the free quantity returned.
/// </summary>
public sealed class PurchaseReturnLine : ObservableObject
{
    private int _serialNo;

    public PurchaseReturnLine(GrnLine item, int grnLineIndex = -1)
    {
        Item = item;
        GrnLineIndex = grnLineIndex;
        item.PropertyChanged += (_, _) => OnPropertyChanged(nameof(Item));
    }

    public GrnLine Item { get; }

    /// <summary>Position of the line on its GRN, or -1 for a return without a GRN.</summary>
    public int GrnLineIndex { get; }

    public int SerialNo { get => _serialNo; set => SetProperty(ref _serialNo, value); }

    /// <summary>Limits in purchase units, worked out when the item is added to the form.</summary>
    public decimal AvailableStock { get; init; }
    public decimal MaximumPaid { get; init; }
    public decimal MaximumFree { get; init; }

    /// <summary>Grid texts of the original: no free maximum without a GRN, and *** for a tax that is made of other taxes.</summary>
    public string MaximumFreeText => GrnLineIndex < 0 ? "" : MaximumFree.ToString("0.###", CultureInfo.CurrentCulture);
    public string TaxPercentText => Item.TaxPercent == 0 && Item.TaxRate != 0 ? "***" : Item.TaxPercent.ToString("N2", CultureInfo.CurrentCulture);

    public decimal UnitPriceAfterDiscount =>
        GrnLine.Round(Item.UnitPriceBeforeTax * (1 - Item.ItemDiscountPercent / 100m) * (1 - Item.InvoiceDiscountPercent / 100m));
    public decimal UnitPriceAfterTax => GrnLine.Round(UnitPriceAfterDiscount * (1 + Item.TaxRate / 100m));
}
