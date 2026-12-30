using SmartPOSv1.Models;

namespace SmartPOSv1.Services;

/// <summary>
/// Open Cash Register (tool strip; tutorial D628, live original Q17 and Q22): money taken out of a drawer to pay an expense.
/// The document is a Cash Payment ("...-CP00001"): the account is debited, the shop's petty cash is credited and the drawer
/// goes down. It is kept as its two account lines, so Financial Transactions lists it and deletes it like a journal entry.
/// </summary>
public sealed partial class StoreData
{
    public const string CashPaymentType = "Cash Payment";
    private const string CashPaymentSeries = "fa_cash_payment";

    /// <summary>The accounts with "Allow Transaction from Billing Screen": the only ones Paying To lists.</summary>
    public IReadOnlyList<string> BillingPayoutAccounts() =>
        [.. Table("financial_accounts").Where(a => a.Flag("AllowFromBilling")).Select(a => a.Text("AccountName")).Order()];

    /// <summary>The number the next cash payment of this shop gets.</summary>
    public string PeekCashPaymentNumber(BusinessLocation location) =>
        NextNumber(CashPaymentSeries, $"{location.DocumentPrefix}-CP", take: false);

    /// <summary>The petty cash account of a shop: paying from it takes the money out of one of the shop's drawers.</summary>
    public static bool IsPettyCash(string account) => account.StartsWith("Petty Cash A/c (", StringComparison.Ordinal);

    /// <summary>Pays <paramref name="amount"/> out of the register to <paramref name="account"/>. Gives the document number.</summary>
    public string SaveCashPayment(CashRegisterInfo register, string account, decimal amount, string note, DateTime at) =>
        Post("Cash Register - Cash Transfer", "Could not save the cash payment.", () =>
        {
            var shop = register.Location.ShopName;
            var cash = PettyCash(shop).Name;
            if (!Table("financial_accounts").Any(a => a.Text("AccountName") == account) || account == cash)
                throw new InvalidOperationException("Select the account you are paying to.");
            if (amount <= 0) throw new InvalidOperationException("Cash Amount must be more than zero.");
            if (amount > register.Cash)
                throw new InvalidOperationException($"{register.Name} has only {register.Cash:N2} in cash.");
            return AddCashPayment(register, account, amount, note, at, "");
        });

    /// <summary>The two account lines and the drawer of a cash payment; inside a Post.</summary>
    private string AddCashPayment(CashRegisterInfo register, string account, decimal amount, string note, DateTime at, string customerCode)
    {
            var shop = register.Location.ShopName;
            var cash = PettyCash(shop).Name;
            var number = NextNumber(CashPaymentSeries, $"{register.Location.DocumentPrefix}-CP");
            var narration = note.Trim().Length > 0 ? note.Trim() : $"Cash payment {number}";
            var rows = new[] { (account, Credit: 0m, Debit: amount), (account: cash, Credit: amount, Debit: 0m) }
                .Select(line => AddRow("fa_manual", ("BusinessLocation", shop), ("TransactionType", CashPaymentType), ("AccountName", line.account),
                    ("TransactionDate", at), ("CreditAmount", line.Credit), ("DebitAmount", line.Debit), ("NarrationText", narration),
                    ("DocumentNumber", number), ("CashRegister", register.Name), ("CustomerCode", customerCode)))
                .ToList();
            _undoSteps.Add(() => { foreach (var row in rows) Table("fa_manual").Remove(row); });
            register.Cash -= amount;
            PersistTables("fa_manual", CashPaymentSeries);
            PersistRegisterState(register);
            LogEvent("CASH_PAYMENT", "Open Cash Register", $"{number}: {amount:N2} from {register.Name} to {account}.");
            return number;
    }

    /// <summary>Deletes a cash payment: its account lines go and the money is back in the drawer.</summary>
    public void DeleteCashPayment(string number) => Post("Cash Register - Cash Transfer", "Could not delete the cash payment.", () =>
    {
        var table = Table("fa_manual");
        var rows = table.Where(r => r.Text("DocumentNumber") == number && r.Text("TransactionType") == CashPaymentType).ToList();
        if (rows.Count == 0) return;
        var paid = rows.FirstOrDefault(r => IsPettyCash(r.Text("AccountName")));
        var register = FindRegister(rows[0].Text("CashRegister"))
            ?? throw new InvalidOperationException($"Cash register {rows[0].Text("CashRegister")} is no longer there.");
        foreach (var row in rows) table.Remove(row);
        _undoSteps.Add(() => table.AddRange(rows));
        register.Cash += paid?.Number("CreditAmount") ?? 0;
        // A store credit paid out in cash: the customer gets the credit back.
        if (rows[0].Text("CustomerCode") is { Length: > 0 } code && Customers.FirstOrDefault(c => c.Code == code) is { } customer)
        {
            customer.StoreCredit += paid?.Number("CreditAmount") ?? 0;
            PersistCustomer(customer);
        }
        PersistTables("fa_manual");
        PersistRegisterState(register);
        LogEvent("CASH_PAYMENT_DELETE", "Delete Cash Payment", $"{number} deleted; the cash is back in {register.Name}.");
    });
}
