namespace SmartPOSv1.Models;

public sealed class HeldInvoice
{
    public HeldInvoice(IEnumerable<InvoiceLine> lines, string customer, string salesExecutive,
        string cashRegister, SpotDiscount? invoiceDiscount)
    {
        HeldAt = DateTime.Now;
        Lines = lines.Select(l => l.Clone()).ToList();
        Customer = customer;
        SalesExecutive = salesExecutive;
        CashRegister = cashRegister;
        InvoiceDiscount = invoiceDiscount;
    }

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
