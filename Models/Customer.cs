namespace SmartPOSv1.Models;

/// <summary>A registered customer. Sales to a customer post to their ledger account.</summary>
public sealed class Customer
{
    public required string Code { get; init; }
    public required string Name { get; set; }
    public string Mobile { get; set; } = "";
    public string Email { get; set; } = "";

    /// <summary>Customer group (Retail, Wholesale). The group's price list sets the selling prices for this customer.</summary>
    public string Group { get; set; } = "Retail";

    public string SearchCode { get; set; } = "";
    public bool IsActive { get; set; } = true;

    /// <summary>Most the customer may owe on credit (Pay Now "Available Credit Limit"). 0 means no credit.</summary>
    public decimal CreditLimit { get; set; }

    /// <summary>Store credit issued by sales returns, spent on the Store Credit tab of Pay Now.</summary>
    public decimal StoreCredit { get; set; }

    /// <summary>Money paid in advance (a returnable balance saved as advance), spent on the Advance Amount tab.</summary>
    public decimal AdvanceAmount { get; set; }

    // ---- Add New Customer (11_Customers/0085) ----
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public DateTime? BirthDate { get; set; }
    public DateTime? AnniversaryDate { get; set; }
    public string VatNo { get; set; } = "";
    public string CstNo { get; set; } = "";
    public string TinNo { get; set; } = "";
    public string PanNo { get; set; } = "";
    public string GstNo { get; set; } = "";
    public bool IsLoyaltyEnrolled { get; set; }
    public string LoyaltyNumber { get; set; } = "";
    public DateTime? EnrollmentDate { get; set; }
    public string ReferredBy { get; set; } = "";
    public bool LoyaltyToReferrerOnEveryInvoice { get; set; }
    public string Address1 { get; set; } = "";
    public string Address2 { get; set; } = "";
    public string City { get; set; } = "";
    public string State { get; set; } = "";
    public string Zip { get; set; } = "";
    public string Country { get; set; } = "Sri Lanka";
    public string Telephone { get; set; } = "";
    public string BillingAddress1 { get; set; } = "";
    public string BillingAddress2 { get; set; } = "";
    public string BillingCity { get; set; } = "";
    public string BillingState { get; set; } = "";
    public string BillingZip { get; set; } = "";
    public string BillingCountry { get; set; } = "Sri Lanka";
    public string BillingTelephone { get; set; } = "";
    public string BillingMobile { get; set; } = "";
    public string BillingEmail { get; set; } = "";
    public string BillingGstNo { get; set; } = "";
    public bool UseSystemDefaultCreditLimit { get; set; } = true;
    public string BusinessLocation { get; set; } = "SmartPOS Demo Store";
    public string CreatedBy { get; set; } = "Admin";
    public DateTime CustomerSince { get; set; } = DateTime.Today.AddYears(-1);
    public decimal OpeningBalance { get; set; }
    public string DisplayName { get; set; } = "";

    /// <summary>Loyalty points kept by StoreData from the customer's invoices (Customer Manager column).</summary>
    public decimal LoyaltyPoints { get; set; }

    public string IsLoyaltyEnrolledText => IsLoyaltyEnrolled ? "Yes" : "No";

    /// <summary>Fills First / Last Name from Name for the sample customers ("Nimal Perera" = Nimal + Perera).</summary>
    public void SplitName()
    {
        if (FirstName.Length > 0) return;
        var parts = Name.Split(' ', 2);
        FirstName = parts[0];
        LastName = parts.Length > 1 ? parts[1] : "";
    }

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

    /// <summary>For the mode "Finance Agency": the agency that owes this part of the bill instead of the customer.</summary>
    public string FinanceAgency { get; init; } = "";

    /// <summary>Card terminal the card went through, and the kind of food coupon, when the shop keeps several.</summary>
    public string Terminal { get; init; } = "";
    public string CouponName { get; init; } = "";

    /// <summary>What the card or food coupon company keeps of this payment.</summary>
    public decimal CommissionAmount { get; init; }

    /// <summary>True when the customer paid the commission on top, so <see cref="Amount"/> is what is left after it.</summary>
    public bool CommissionCollected { get; init; }

    /// <summary>What was taken from the customer: the card slip or coupon value that goes into the cash register.</summary>
    public decimal Gross => CommissionCollected ? Amount + CommissionAmount : Amount;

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
