using System.Globalization;

namespace SmartPOSv1.Models;

/// <summary>
/// One row of a Set-Up master list that has no model of its own yet (Banks, Bank Accounts, Offers, Schedules, Document
/// Notes, Purchase Orders and the other lists of Set-Up pages 2 to 4, folders 17, 18 and 20). Values are kept by
/// field key; the list pages bind their columns to "[Key]". A bool shows as Yes / No, as the reference grids do.
/// </summary>
public sealed class SetUpRecord
{
    private readonly Dictionary<string, object?> _values = new(StringComparer.OrdinalIgnoreCase);

    public SetUpRecord(string table) => Table = table;

    public string Table { get; }

    /// <summary>Grid value: bool as "Yes" / "No", missing keys as "".</summary>
    public object? this[string key]
    {
        get => _values.TryGetValue(key, out var v) ? v is bool b ? (b ? "Yes" : "No") : v : "";
        set => _values[key] = value;
    }

    public object? Raw(string key) => _values.TryGetValue(key, out var v) ? v : null;

    public string Text(string key) => Raw(key) switch
    {
        null => "",
        DateTime d => d.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
        decimal m => m.ToString("0.##", CultureInfo.CurrentCulture),
        bool b => b ? "Yes" : "No",
        IEnumerable<string> list => string.Join(", ", list),
        var o => o.ToString() ?? "",
    };

    /// <summary>Names kept as a list, or as text with commas between them.</summary>
    public IReadOnlyList<string> List(string key) => Raw(key) switch
    {
        IEnumerable<string> list => list.ToList(),
        string text => text.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries),
        _ => [],
    };

    public decimal Number(string key) => Raw(key) switch
    {
        decimal m => m,
        int i => i,
        string s when decimal.TryParse(s, NumberStyles.Number, CultureInfo.CurrentCulture, out var n) => n,
        _ => 0,
    };

    public DateTime? Date(string key) => Raw(key) as DateTime?;
    public bool Flag(string key) => Raw(key) is true || Raw(key) is "Yes";

    public IEnumerable<string> Keys => _values.Keys;

    public SetUpRecord Clone()
    {
        var copy = new SetUpRecord(Table);
        foreach (var (k, v) in _values) copy._values[k] = v;
        return copy;
    }

    public void CopyFrom(SetUpRecord other)
    {
        _values.Clear();
        foreach (var (k, v) in other._values) _values[k] = v;
    }
}

/// <summary>One line of a purchase order.</summary>
public sealed class PoLine
{
    public int SNo { get; set; }
    public required string ItemCode { get; init; }
    public required string ItemName { get; init; }
    public string Barcode { get; init; } = "";
    public decimal PaidQty { get; set; } = 1;
    public decimal FreeQty { get; set; }
    public decimal TotalQty => PaidQty + FreeQty;
    public decimal UnitPrice { get; set; }
    public decimal DiscountPercent { get; set; }
    public decimal TaxPercent { get; init; }
    public decimal SubTotalBeforeTax => Math.Round(PaidQty * UnitPrice * (1 - DiscountPercent / 100m), 2);
    public decimal TaxAmount => Math.Round(SubTotalBeforeTax * TaxPercent / 100m, 2);
    public decimal SubTotal => SubTotalBeforeTax + TaxAmount;
}

/// <summary>A cheque received from a customer (Set-Up > Cheques, 17_SetUp_Page2/0142).</summary>
public sealed class ChequeRecord
{
    public required string BusinessLocation { get; set; }
    public required string CustomerName { get; init; }
    public required string ChequeNumber { get; init; }
    public DateTime ChequeDate { get; init; }
    public decimal ChequeAmount { get; init; }
    public string ReceivedBankName { get; init; } = "";
    public string InvoiceNumber { get; init; } = "";

    /// <summary>Received, Deposited To Bank, Cleared, Bounced, Returned To Customer or Lost.</summary>
    public string ChequeStatus { get; set; } = "Received";
    public string DepositedBankName { get; set; } = "";
    public DateTime LastUpdatedDate { get; set; }
    public string Note { get; set; } = "";
}

/// <summary>One posting of a financial transaction (Set-Up > Financial Transactions, 17_SetUp_Page2/0145, 0146).</summary>
public sealed record FaPosting(string BusinessLocation, string TransactionType, string AccountName, DateTime TransactionDate,
    decimal CreditAmount, decimal DebitAmount, string NarrationText, string DocumentNumber)
{
    public string ChequeDate { get; init; } = "";
    public string ChequeNumber { get; init; } = "";
    public string BankName { get; init; } = "";
    public string CashRegister { get; init; } = "";
}

/// <summary>A row of a two-column statement (Balance Sheet / Profit And Loss / Trial Balance, 20_SetUp_Page4/0213, 0214).</summary>
public sealed record StatementLine(string Name, decimal Amount)
{
    public string AmountText => Amount == 0 && Name.Length == 0 ? "" : Amount.ToString("N2", CultureInfo.CurrentCulture);
}

/// <summary>
/// Both sides of a statement. The smaller side also shows the difference, so the totals agree: Net Profit / Net Loss of the
/// Profit And Loss, "Diff. in Opening Balances" of the other two (live original, E-129).
/// </summary>
public sealed record Statement(IReadOnlyList<StatementLine> Left, IReadOnlyList<StatementLine> Right)
{
    private decimal Difference { get; } = Right.Sum(l => l.Amount) - Left.Sum(l => l.Amount);
    public decimal LeftDifference => Math.Max(0, Difference);
    public decimal RightDifference => Math.Max(0, -Difference);
    public decimal Total => Math.Max(Left.Sum(l => l.Amount), Right.Sum(l => l.Amount));
}

/// <summary>A chart definition of Set-Up > Graph (20_SetUp_Page4/0221), run by the graph engine.</summary>
public sealed class GraphDefinition
{
    public required string Name { get; set; }
    public string SearchCode { get; set; } = "";
    public string HotKey { get; set; } = "";
    /// <summary>What the graph measures: BrandSales, BrandStock, RegisterAmounts, CategoryStock, DateProfit.</summary>
    public required string Source { get; set; }
    /// <summary>Bar, Pie, StackedColumn, Funnel, Area or Column.</summary>
    public required string ChartType { get; set; }
    public string Group { get; set; } = "All";
    public string Description { get; set; } = "";
    public DateTime? LastRunDate { get; set; }
    public int RunCount { get; set; }
    public DateTime LastUpdateDate { get; set; } = DateTime.Today;
    public DateTime CreationDate { get; set; } = DateTime.Today;
    public bool IsActive { get; set; } = true;
    public string CreatorName { get; set; } = "Admin";
    public string IsActiveText => IsActive ? "Yes" : "No";
}
