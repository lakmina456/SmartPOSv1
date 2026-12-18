namespace SmartPOSv1.Models;

public sealed class HeldInvoice
{
    public HeldInvoice(IEnumerable<InvoiceLine> lines, string customer, string salesExecutive,
        string cashRegister, SpotDiscount? invoiceDiscount, string? holdKey = null, DateTime? heldAt = null)
    {
        HoldKey = holdKey ?? $"HOLD-{Guid.NewGuid():N}";
        HeldAt = heldAt ?? DateTime.Now;
        Lines = lines.Select(l => l.Clone()).ToList();
        Customer = customer;
        SalesExecutive = salesExecutive;
        CashRegister = cashRegister;
        InvoiceDiscount = invoiceDiscount;
    }

    /// <summary>Stable key used as SalesInvoices.InvoiceNumber while the bill is held.</summary>
    public string HoldKey { get; }

    public DateTime HeldAt { get; }
    public IReadOnlyList<InvoiceLine> Lines { get; }
    public string Customer { get; }
    public string SalesExecutive { get; }
    public string CashRegister { get; }
    public SpotDiscount? InvoiceDiscount { get; }

    public int ItemCount => Lines.Count;
    public decimal QuantityTotal => Lines.Sum(l => l.Quantity);
    public decimal Total
    {
        get
        {
            var lines = Lines.Sum(l => l.LineTotal);
            return lines - (InvoiceDiscount?.AmountFor(lines) ?? 0);
        }
    }
}
