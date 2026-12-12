namespace SmartPOSv1.Models;

/// <summary>One returned item of a saved sales return.</summary>
public sealed record ReturnedItem(InvoiceLine Line, int SourceIndex);

/// <summary>A saved sales return, as listed in the Sales Return Manager and opened in View Sales Return.</summary>
public sealed class SalesReturnRecord
{
    public required string Number { get; init; }
    public required DateTime Date { get; init; }

    /// <summary>Invoice the items came back from; null for a return without invoice.</summary>
    public SavedInvoice? Invoice { get; init; }
    public required IReadOnlyList<ReturnedItem> Items { get; init; }

    /// <summary>How the money went back: "Issue StoreCredit" or "Return Cash".</summary>
    public required string RefundMode { get; init; }
    public required string CashRegister { get; init; }
    public string BusinessLocation { get; init; } = "";
    public string Warehouse { get; init; } = "";
    public string Customer { get; init; } = "";
    public Customer? CustomerInfo { get; init; }
    public string CustomerEmail { get; init; } = "";
    public string CustomerMobile { get; init; } = "";
    public string ReferenceNumber { get; init; } = "";
    public string SalesExecutive { get; init; } = "";
    public string Notes { get; init; } = "";

    public string InvoiceNumber => Invoice?.Number ?? "";
    public decimal TotalItemQty => Items.Sum(i => i.Line.Quantity);
    public decimal TotalAmount => Items.Sum(i => i.Line.LineTotal);
    public decimal ReturnAmount => Math.Round(TotalAmount, 0, MidpointRounding.AwayFromZero);
    public decimal RoundOff => ReturnAmount - TotalAmount;
    public bool IsCashRefund => RefundMode == "Return Cash";
}
