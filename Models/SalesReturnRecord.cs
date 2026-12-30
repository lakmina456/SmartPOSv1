namespace SmartPOSv1.Models;

/// <summary>One returned item of a saved sales return.</summary>
public sealed record ReturnedItem(InvoiceLine Line, int SourceIndex);

/// <summary>A saved sales return, as listed in the Sales Return Manager and opened in View Sales Return.</summary>
public sealed class SalesReturnRecord
{
    public required string Number { get; init; }
    public required DateTime Date { get; init; }

    /// <summary>Invoice the items came back from; null for a return without invoice.</summary>
    private SavedInvoice? _invoice;
    public SavedInvoice? Invoice { get => _invoice; init => _invoice = value; }

    /// <summary>Re-points the source invoice after a DB reload (Phase 3 sync).</summary>
    public void RebindInvoice(SavedInvoice? invoice) => _invoice = invoice;
    public required IReadOnlyList<ReturnedItem> Items { get; init; }

    /// <summary>How the money went back: Issue StoreCredit, Return Cash, Issue GiftCard, Issue Cheque, Bank Transfer, Save Advance Amount.</summary>
    public required string RefundMode { get; init; }
    public required string CashRegister { get; init; }
    public string BusinessLocation { get; set; } = "";
    public string Warehouse { get; init; } = "";
    public string Customer { get; init; } = "";
    private Customer? _customerInfo;
    public Customer? CustomerInfo { get => _customerInfo; init => _customerInfo = value; }

    /// <summary>Re-points the customer after a DB master reload (Phase 3 sync).</summary>
    public void RebindCustomer(Customer? customer) => _customerInfo = customer;
    public string CustomerEmail { get; init; } = "";
    public string CustomerMobile { get; init; } = "";
    public string ReferenceNumber { get; init; } = "";
    public string SalesExecutive { get; init; } = "";
    public string Notes { get; init; } = "";
    public decimal FreightCharge { get; init; }
    public decimal PackingCharge { get; init; }
    public decimal AdditionalTax { get; init; }

    /// <summary>Issue GiftCard: the gift card the refund was put on (Set-Up &gt; Gift Cards); empty for other refunds.</summary>
    public string GiftCardNumber { get; set; } = "";

    public string InvoiceNumber => Invoice?.Number ?? "";
    public decimal TotalItemQty => Items.Sum(i => i.Line.Quantity);
    public decimal TotalAmount => Items.Sum(i => i.Line.LineTotal);
    public decimal ChargesTotal => FreightCharge + PackingCharge + AdditionalTax;
    public decimal ReturnAmount => Math.Round(TotalAmount + ChargesTotal, 0, MidpointRounding.AwayFromZero);
    public decimal RoundOff => ReturnAmount - (TotalAmount + ChargesTotal);
    public bool IsCashRefund => RefundMode == "Return Cash";

    /// <summary>Payment mode on an invoice that a cash return paid off (guide D124); its ReceiptNumber is the return's number.</summary>
    public const string AdjustedMode = "Return Adjusted";

    /// <summary>The part of a cash return that paid off the customer's pending invoices; only the rest left the drawer.</summary>
    public decimal PendingAdjusted { get; set; }
    public decimal CashPaidOut => IsCashRefund ? ReturnAmount - PendingAdjusted : 0;

    /// <summary>Issue Cheque / Bank Transfer: the shop's account the money leaves (guides D485, D509).</summary>
    public string BankAccountNumber { get; init; } = "";
    public string ChequeNumber { get; init; } = "";
    public DateTime? ChequeDate { get; init; }
    public bool IsStoreCreditRefund => RefundMode == "Issue StoreCredit";
    public bool IsAdvanceRefund => RefundMode == "Save Advance Amount";
    public bool IsGiftCardRefund => RefundMode == "Issue GiftCard";
}
