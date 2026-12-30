namespace SmartPOSv1.Models;

/// <summary>Pay Now's "Additional Charges" and "Additional Tax" (Invoice Settings, Payment Settings).</summary>
public sealed record SalesCharges(decimal Freight, decimal Packing, string AdditionalTaxName, decimal AdditionalTax)
{
    public static SalesCharges None { get; } = new(0, 0, "", 0);
    public decimal Total => Freight + Packing + AdditionalTax;

    /// <summary>The charges that are not zero, with their names, for screens and printing.</summary>
    public IEnumerable<(string Name, decimal Amount)> Parts =>
        new[] { ("Freight", Freight), ("Packing", Packing), (AdditionalTaxName, AdditionalTax) }.Where(p => p.Item2 != 0);
}

/// <summary>A completed sales invoice, as listed in the Sales Invoice Manager.</summary>
public sealed class SavedInvoice
{
    private readonly decimal[] _returned;
    private readonly List<InvoicePayment> _payments = [];

    public SavedInvoice(string number, DateTime savedAt, IEnumerable<InvoiceLine> lines, decimal invoiceDiscount,
        string customer, string cashRegister, string paymentMode)
    {
        Number = number;
        SavedAt = savedAt;
        Lines = lines.Select(l => l.Clone()).ToList();
        var linesTotal = Lines.Sum(l => l.LineTotal);
        InvoiceDiscount = invoiceDiscount;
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

    public string Number { get; }
    public DateTime SavedAt { get; }
    public IReadOnlyList<InvoiceLine> Lines { get; }
    public decimal Total { get; private set; }
    public decimal TaxTotal { get; }
    public decimal QuantityTotal { get; }
    public string Customer { get; private set; }
    public string CashRegister { get; }

    /// <summary>How the invoice was paid at the counter: Cash, Card or Credit (nothing paid yet).</summary>
    public string PaymentMode { get; }

    public decimal InvoiceDiscount { get; }

    /// <summary>Money handed over at the counter (all tenders but Discount), printed as Tendered-AMT on the bill (14_Reports/0103).</summary>
    public decimal TenderedAmount { get; set; }

    /// <summary>Change given back in cash (the returnable balance not kept as advance), printed as Change Due.</summary>
    public decimal ChangeDue { get; set; }

    // ---- Details shown on the Sales Invoice Details screen ----
    private Customer? _customerInfo;
    public Customer? CustomerInfo { get => _customerInfo; init => _customerInfo = value; }
    public string BusinessLocation { get; set; } = "";
    public string SalesExecutive { get; set; } = "";
    public string CreatorName { get; init; } = "Admin";
    public string Note { get; set; } = "";
    public string ReferenceNumber => KeptNumber ?? Number;

    /// <summary>The number the invoice had before the missing numbers were filled, or null when it never changed.</summary>
    public string? KeptNumber { get; set; }
    public string CustomerMobile => CustomerInfo?.Mobile ?? "";
    public string CustomerEmail => CustomerInfo?.Email ?? "";
    public int ItemCount => Lines.Count;

    /// <summary>Item (spot) discounts plus the invoice discount.</summary>
    public decimal DiscountTotal => Lines.Sum(l => l.Discount) + InvoiceDiscount;

    /// <summary>Round off added to the total when it was saved (Settings > Invoice "Round Off"); 0 when the setting is 0.01.</summary>
    public decimal RoundOff { get; private set; }

    /// <summary>Freight, packing and additional tax typed in Pay Now. They are part of <see cref="Total"/>, not of any line.</summary>
    public SalesCharges Charges { get; private set; } = SalesCharges.None;

    /// <summary>The invoice sales executive's commission, worked out when the invoice was saved (tutorial D442).</summary>
    public decimal SalesCommission { get; set; }

    /// <summary>Adds the charges to the total. Once, before the round off and before anything is paid.</summary>
    public void ApplyCharges(SalesCharges charges)
    {
        if (charges.Freight < 0 || charges.Packing < 0 || charges.AdditionalTax < 0)
            throw new InvalidOperationException("Additional charges cannot be below zero.");
        if (Charges != SalesCharges.None || RoundOff != 0 || _payments.Count > 0)
            throw new InvalidOperationException($"Invoice {Number} already has its total.");
        Charges = charges;
        Total += charges.Total;
    }

    /// <summary>Adds the round off to the total. Only while nothing is paid yet (right after saving).</summary>
    public void ApplyRoundOff(decimal amount)
    {
        if (amount == 0) return;
        if (_payments.Count > 0) throw new InvalidOperationException($"Invoice {Number} already has payments.");
        RoundOff += amount;
        Total += amount;
    }

    // ---- Status (changed from the Sales Invoice Manager) ----
    public bool IsCanceled { get; private set; }
    public bool IsDelivered { get; private set; } = true;

    public IReadOnlyList<InvoicePayment> Payments => _payments;
    public decimal PaidAmount => _payments.Sum(p => p.Amount);
    public decimal PendingAmount => IsCanceled ? 0 : Math.Max(0, Total - PaidAmount);

    /// <summary>The note the bill was held with.</summary>
    public string HoldNote { get; init; } = "";
    public string PaymentStatus => IsCanceled ? "Canceled" : PendingAmount > 0 ? "Pending" : "Cleared";
    public string InvoiceStatus => IsCanceled ? "Canceled" : "Saved";

    /// <summary>Date of the payment that cleared the invoice, or null while money is still due.</summary>
    public DateTime? PaymentClearedDate =>
        IsCanceled || PendingAmount > 0 || _payments.Count == 0 ? null : _payments[^1].Date;

    /// <summary>Value of the items already taken back in sales returns.</summary>
    public decimal ReturnedAmount => Enumerable.Range(0, Lines.Count).Sum(i => _returned[i] * NetUnitPrice(i));

    public bool HasReturns => _returned.Any(q => q > 0);

    public void AddPayment(InvoicePayment payment)
    {
        if (IsCanceled) throw new InvalidOperationException($"Invoice {Number} is canceled.");
        if (payment.Amount <= 0) throw new InvalidOperationException("A payment must be above 0.");
        _payments.Add(payment);
    }

    /// <summary>Takes payments off again (Cancel / Delete Receive Payment).</summary>
    public void RemovePayments(Predicate<InvoicePayment> match) => _payments.RemoveAll(match);

    /// <summary>When the invoice was canceled, or null.</summary>
    public DateTime? CanceledAt { get; private set; }

    public void Cancel(DateTime? at = null)
    {
        if (IsCanceled) throw new InvalidOperationException($"Invoice {Number} is already canceled.");
        if (HasReturns) throw new InvalidOperationException($"Invoice {Number} has sales returns, so it cannot be canceled.");
        IsCanceled = true;
        CanceledAt = at ?? DateTime.Now;
    }

    public void SetDelivered(bool delivered)
    {
        if (IsCanceled) throw new InvalidOperationException($"Invoice {Number} is canceled.");
        IsDelivered = delivered;
    }

    /// <summary>Change Customer tile on Sales Invoice Manager. Call it through StoreData, which also saves it.</summary>
    public void SetCustomer(Customer? customer)
    {
        if (IsCanceled) throw new InvalidOperationException($"Invoice {Number} is canceled.");
        _customerInfo = customer;
        Customer = customer?.Name ?? "";
    }

    /// <summary>Re-points the customer after a DB master reload (Phase 3 sync). Allowed on canceled invoices.</summary>
    public void RebindCustomer(Customer? customer)
    {
        _customerInfo = customer;
        if (customer is not null) Customer = customer.Name;
    }

    /// <summary>Copies what can change after saving; the returned action puts it back (a posting that failed).</summary>
    public Action CaptureForUndo()
    {
        var payments = _payments.ToList();
        var returned = _returned.ToArray();
        var (canceled, canceledAt, delivered, info, customer) = (IsCanceled, CanceledAt, IsDelivered, _customerInfo, Customer);
        var (executive, commission) = (SalesExecutive, SalesCommission);
        var lineExecutives = Lines.Select(l => (l.SalesExecutive, l.SalesCommission)).ToList();
        return () =>
        {
            _payments.Clear();
            _payments.AddRange(payments);
            returned.CopyTo(_returned, 0);
            (IsCanceled, CanceledAt, IsDelivered, _customerInfo, Customer) = (canceled, canceledAt, delivered, info, customer);
            (SalesExecutive, SalesCommission) = (executive, commission);
            for (var i = 0; i < lineExecutives.Count; i++) (Lines[i].SalesExecutive, Lines[i].SalesCommission) = lineExecutives[i];
        };
    }

    /// <summary>Net selling price per unit of a line, after its item and invoice discounts.</summary>
    public decimal NetUnitPrice(int lineIndex)
    {
        var line = Lines[lineIndex];
        var linesTotal = Lines.Sum(l => l.LineTotal);
        // Charges are not part of any item, so a return does not give them back.
        var ratio = linesTotal == 0 ? 0 : (Total - Charges.Total) / linesTotal;
        return line.Quantity == 0 ? 0 : Math.Round(line.LineTotal * ratio / line.Quantity, 2);
    }

    /// <summary>Quantity of a line that has not been returned yet.</summary>
    public decimal ReturnableQuantity(int lineIndex) => IsCanceled ? 0 : Lines[lineIndex].Quantity - _returned[lineIndex];

    /// <summary>Quantity of a line already returned.</summary>
    public decimal ReturnedQuantity(int lineIndex) => _returned[lineIndex];

    public void RecordReturn(int lineIndex, decimal quantity)
    {
        if (quantity <= 0 || quantity > ReturnableQuantity(lineIndex))
            throw new InvalidOperationException("Return quantity is more than the quantity left on the invoice line.");
        _returned[lineIndex] += quantity;
    }

    /// <summary>Takes a returned quantity back onto the line (a sales return was deleted).</summary>
    public void UndoReturn(int lineIndex, decimal quantity) =>
        _returned[lineIndex] = Math.Max(0, _returned[lineIndex] - quantity);

    /// <summary>Restores returned quantities from storage without validating against current stock rules.</summary>
    public void RestoreReturnedQuantities(IReadOnlyList<decimal> quantities)
    {
        for (var i = 0; i < _returned.Length && i < quantities.Count; i++)
            _returned[i] = Math.Max(0, quantities[i]);
    }
}
