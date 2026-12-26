namespace SmartPOSv1.Models;

/// <summary>A saved estimate (quotation), listed in Set-Up &gt; Estimates. No stock or cash movement.</summary>
public sealed class SavedEstimate
{
    public SavedEstimate(string number, DateTime savedAt, IEnumerable<InvoiceLine> lines, decimal invoiceDiscount,
        string customer, string cashRegister, string businessLocation, string salesExecutive, string note = "")
    {
        Number = number;
        SavedAt = savedAt;
        Lines = lines.Select(l => l.Clone()).ToList();
        var linesTotal = Lines.Sum(l => l.LineTotal);
        InvoiceDiscount = invoiceDiscount;
        Total = linesTotal - invoiceDiscount;
        var ratio = linesTotal == 0 ? 0 : Total / linesTotal;
        TaxTotal = Math.Round(Lines.Sum(l => l.TaxAmount) * ratio, 2);
        QuantityTotal = Lines.Sum(l => l.Quantity);
        Customer = customer;
        CashRegister = cashRegister;
        BusinessLocation = businessLocation;
        SalesExecutive = salesExecutive;
        Note = note;
    }

    public string Number { get; }
    public DateTime SavedAt { get; }
    public IReadOnlyList<InvoiceLine> Lines { get; }
    public decimal Total { get; }
    public decimal TaxTotal { get; }
    public decimal QuantityTotal { get; }
    public decimal InvoiceDiscount { get; }
    public string Customer { get; private set; }
    public string CashRegister { get; }
    public string BusinessLocation { get; set; }
    public string SalesExecutive { get; }
    public string Note { get; set; }
    private Customer? _customerInfo;
    public Customer? CustomerInfo { get => _customerInfo; init => _customerInfo = value; }

    /// <summary>Re-points the customer after a DB master reload (Phase 3 sync).</summary>
    public void RebindCustomer(Customer? customer)
    {
        _customerInfo = customer;
        if (customer is not null) Customer = customer.Name;
    }

    public string CustomerName => Customer;
    public string MobileNumber => CustomerInfo?.Mobile ?? "";
    public string BillingMobileNumber => CustomerInfo?.Mobile ?? "";
    public string InvoiceNote => Note;
    /// <summary>The note the bill was held with.</summary>
    public string HoldNote { get; init; } = "";
    public string InvoiceStatus => "Estimate";
    public DateTime EstimateDate => SavedAt;
    public string EstimateNumber => Number;
    public decimal GrandTotal => Total;
    public decimal TaxGrandTotal => TaxTotal;
    public decimal TotalItemQty => QuantityTotal;
}
