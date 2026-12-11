namespace SmartPOSv1.Models;

/// <summary>
/// A spot discount on the whole invoice. A percentage discount follows the invoice as items change;
/// an amount discount stays fixed (capped at the invoice amount). Amounts include tax.
/// </summary>
public sealed record SpotDiscount(decimal? Percent, decimal Amount, string Reason)
{
    public decimal AmountFor(decimal invoiceAmount) =>
        Percent is { } p ? Math.Round(invoiceAmount * p / 100m, 2) : Math.Min(Amount, invoiceAmount);
}
