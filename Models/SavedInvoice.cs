namespace SmartPOSv1.Models;

/// <summary>A completed sales invoice, as listed in the Sales Invoice Manager.</summary>
public sealed class SavedInvoice
{
    public SavedInvoice(string number, DateTime savedAt, IEnumerable<InvoiceLine> lines, decimal invoiceDiscount,
        string customer, string cashRegister, string paymentMode)
    {
        Number = number;
        SavedAt = savedAt;
        Lines = lines.Select(l => l.Clone()).ToList();
        var linesTotal = Lines.Sum(l => l.LineTotal);
        Total = linesTotal - invoiceDiscount;
        // Tax is shared out over the invoice discount in proportion to each line's amount.
        var ratio = linesTotal == 0 ? 0 : Total / linesTotal;
        TaxTotal = Math.Round(Lines.Sum(l => l.TaxAmount) * ratio, 2);
        QuantityTotal = Lines.Sum(l => l.Quantity);
        Customer = customer;
        CashRegister = cashRegister;
        PaymentMode = paymentMode;
        _returned = new decimal[Lines.Count];
    }

    private readonly decimal[] _returned;

    public string Number { get; }
    public DateTime SavedAt { get; }
    public IReadOnlyList<InvoiceLine> Lines { get; }
    public decimal Total { get; }
    public decimal TaxTotal { get; }
    public decimal QuantityTotal { get; }
    public string Customer { get; }
    public string CashRegister { get; }
    public string PaymentMode { get; }

    public string HoldNote => "";
    public string PaymentStatus => "Cleared";
    public string InvoiceStatus => "Delivered";
    public decimal PendingAmount => 0;
    public bool IsDelivered => true;

    /// <summary>Net selling price per unit of a line, after its item and invoice discounts.</summary>
    public decimal NetUnitPrice(int lineIndex)
    {
        var line = Lines[lineIndex];
        var linesTotal = Lines.Sum(l => l.LineTotal);
        var ratio = linesTotal == 0 ? 0 : Total / linesTotal;
        return line.Quantity == 0 ? 0 : Math.Round(line.LineTotal * ratio / line.Quantity, 2);
    }

    /// <summary>Quantity of a line that has not been returned yet.</summary>
    public decimal ReturnableQuantity(int lineIndex) => Lines[lineIndex].Quantity - _returned[lineIndex];

    public void RecordReturn(int lineIndex, decimal quantity)
    {
        if (quantity <= 0 || quantity > ReturnableQuantity(lineIndex))
            throw new InvalidOperationException("Return quantity is more than the quantity left on the invoice line.");
        _returned[lineIndex] += quantity;
    }
}
