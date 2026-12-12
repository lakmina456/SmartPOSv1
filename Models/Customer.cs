namespace SmartPOSv1.Models;

/// <summary>A registered customer. Sales to a customer post to their ledger account.</summary>
public sealed class Customer
{
    public required string Code { get; init; }
    public required string Name { get; init; }
    public string Mobile { get; init; } = "";
    public string Email { get; init; } = "";

    /// <summary>Customer group (Retail, Wholesale). The group's price list sets the selling prices for this customer.</summary>
    public string Group { get; init; } = "Retail";

    public string SearchCode { get; init; } = "";
    public bool IsActive { get; init; } = true;

    /// <summary>Most the customer may owe on credit (Pay Now "Available Credit Limit"). 0 means no credit.</summary>
    public decimal CreditLimit { get; init; }

    /// <summary>Store credit issued by sales returns, spent on the Store Credit tab of Pay Now.</summary>
    public decimal StoreCredit { get; set; }

    /// <summary>Money paid in advance (a returnable balance saved as advance), spent on the Advance Amount tab.</summary>
    public decimal AdvanceAmount { get; set; }

    /// <summary>Picture shown in the Customer Manager's Image column (drawn by Assets/Toolbar/make_icons.py).</summary>
    public string PicturePath => "/Assets/Customers/person.png";

    /// <summary>Name of the customer's financial (ledger) account, e.g. "Nimal Perera[C-C00001] A/c".</summary>
    public string LedgerAccount => $"{Name}[C-{Code}] A/c";

    public override string ToString() => Name;
}

/// <summary>Customer group with its price list. Prices for the group are the catalog prices less <see cref="PriceDiscountPercent"/>.</summary>
public sealed record CustomerGroup(string Name, string Description, decimal PriceDiscountPercent)
{
    /// <summary>Selling price of an item for this group, rounded to the cent.</summary>
    public decimal PriceFor(decimal catalogPrice) =>
        Math.Round(catalogPrice * (100m - PriceDiscountPercent) / 100m, 2, MidpointRounding.AwayFromZero);
}

/// <summary>One payment received against a sales invoice.</summary>
public sealed record InvoicePayment(DateTime Date, decimal Amount, string Mode)
{
    public string BankName { get; init; } = "";
    public string ChequeNumber { get; init; } = "";
    public string GiftCardNumber { get; init; } = "";
    public string Narration { get; init; } = "";
    public string CardHolderName { get; init; } = "";
    public string ApprovalNumber { get; init; } = "";
    public string ReceiptNumber { get; init; } = "";

    /// <summary>True when the money went into a cash register this session (taken out again on cancel or delete).</summary>
    public bool InRegister { get; init; }
}

/// <summary>One line of a financial account ledger (View Ledger).</summary>
public sealed record LedgerEntry(DateTime Date, decimal Credit, decimal Debit, string Narration, string DocumentType)
{
    public string GstNumber { get; init; } = "";
}

/// <summary>One tax component of an invoice line (Show Tax Definition).</summary>
public sealed record TaxComponentLine(decimal BaseAmount, string TaxName, decimal TaxBase, decimal TaxPercent, decimal TaxAmount);
