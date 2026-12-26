using SmartPOSv1.Infrastructure.Data;
using SmartPOSv1.Models;

namespace SmartPOSv1.Services;

/// <summary>One saved Receive Payment (Set-Up > Receive Payments list, behaviour_map/25_Set_Up/deep/p1_07).</summary>
public sealed class CustomerReceipt(string number, DateTime date, Customer customer, CashRegisterInfo register,
    IReadOnlyList<InvoicePayment> tenders, IReadOnlyList<(SavedInvoice Invoice, decimal Amount)> allocations,
    decimal returnable, bool returnableAsAdvance, string note)
{
    public string Number { get; } = number;
    public DateTime Date { get; } = date;
    public Customer Customer { get; } = customer;
    public CashRegisterInfo Register { get; } = register;
    public IReadOnlyList<InvoicePayment> Tenders { get; } = tenders;
    public IReadOnlyList<(SavedInvoice Invoice, decimal Amount)> Allocations { get; } = allocations;
    public decimal Returnable { get; } = returnable;
    public bool ReturnableAsAdvance { get; } = returnableAsAdvance;
    public string Note { get; } = note;
    public DateTime? CanceledAt { get; set; }

    // ---- Columns of the list ----
    public string CustomerName => Customer.Name;
    public string RegisterName => Register.Name;
    public string LocationName => Register.Location.ShopName;
    public decimal Amount => Tenders.Sum(t => t.Amount);
    public decimal AdjustedAmount => Allocations.Sum(a => a.Amount);
    public string PaymentMode => string.Join(" + ", Tenders.Select(t => t.Mode).Distinct());
    public string InvoiceNumbers => string.Join(", ", Allocations.Where(a => a.Amount > 0).Select(a => a.Invoice.Number));
    public string Status => CanceledAt is null ? "Received" : "Canceled";
}

public sealed partial class StoreData
{
    /// <summary>Receive Payments saved this session, newest last.</summary>
    public List<CustomerReceipt> Receipts { get; } = [];

    /// <summary>
    /// Cancel Receive Payment: the invoices get their pending amount back, the money comes out of the register it went
    /// into (cash, card slips, cheques, food coupons), store credit or advance used is given back, and an advance made
    /// from the returnable balance is taken back. The receipt stays in the list as Canceled.
    /// </summary>
    public void CancelReceipt(CustomerReceipt receipt) =>
        Post("Receive Payment - Delete", "Could not cancel the receive payment.", () => CancelReceiptCore(receipt), InvoicesOf(receipt));

    private static SavedInvoice[] InvoicesOf(CustomerReceipt receipt) => receipt.Allocations.Select(a => a.Invoice).Distinct().ToArray();

    private void CancelReceiptCore(CustomerReceipt receipt)
    {
        if (receipt.CanceledAt is not null) throw new InvalidOperationException($"Receive payment {receipt.Number} is already canceled.");
        Reverse(receipt);
        receipt.CanceledAt = DateTime.Now;
        PersistAfterReceiptReverse(receipt);
        PersistReceipt(receipt);
        PostAccounts(EntriesOf(receipt));
    }

    /// <summary>Delete Receive Payment: as Cancel, then the receipt leaves the list.</summary>
    public void DeleteReceipt(CustomerReceipt receipt) => Post("Receive Payment - Delete", "Could not delete the receive payment.", () =>
    {
        if (receipt.CanceledAt is null) Reverse(receipt);
        Receipts.Remove(receipt);
        PersistAfterReceiptReverse(receipt);
        PersistDeleteReceipt(receipt.Number);
        RemoveAccounts(receipt.Number);
        PersistReceiptSeries();
    }, InvoicesOf(receipt));

    private void PersistAfterReceiptReverse(CustomerReceipt receipt)
    {
        foreach (var invoice in InvoicesOf(receipt)) PersistInvoice(invoice);
        PersistRegisterState(receipt.Register);
        PersistCustomer(receipt.Customer);
    }

    private void PersistReceipt(CustomerReceipt receipt)
    {
        if (_seeding) return;
        var session = DatabaseSession.Current;
        if (session is null) return;
        try { session.ReceivedPayments.UpsertAsync(receipt).GetAwaiter().GetResult(); }
        catch (Exception ex) { throw new InvalidOperationException("Could not save the receive payment to the database.\n" + ex.Message, ex); }
    }

    private void PersistDeleteReceipt(string receiptNumber)
    {
        if (_seeding) return;
        var session = DatabaseSession.Current;
        if (session is null) return;
        try { session.ReceivedPayments.DeleteAsync(receiptNumber).GetAwaiter().GetResult(); }
        catch (Exception ex) { throw new InvalidOperationException("Could not delete the receive payment from the database.\n" + ex.Message, ex); }
    }

    private void Reverse(CustomerReceipt receipt)
    {
        foreach (var invoice in InvoicesOf(receipt))
            invoice.RemovePayments(p => p.ReceiptNumber == receipt.Number);
        var register = receipt.Register;
        foreach (var tender in receipt.Tenders)
        {
            switch (tender.Mode)
            {
                case "Cash": register.Cash -= tender.Amount; break;
                case "Card": register.CardSlips.RemoveAll(s => s.ApprovalNumber == tender.ApprovalNumber && s.Amount == tender.Amount); break;
                case "Cheque":
                    register.ChequeCount = Math.Max(0, register.ChequeCount - 1);
                    register.ChequeAmount -= tender.Amount;
                    break;
                case "Food Coupon": register.FoodCouponAmount -= tender.Amount; break;
                case "Store Credit": receipt.Customer.StoreCredit += tender.Amount; break;
                case "Advance Amount": receipt.Customer.AdvanceAmount += tender.Amount; break;
                case "Gift Card" when tender.GiftCardNumber.Length > 0 && FindGiftCard(tender.GiftCardNumber) is not null:
                    RefundToGiftCard(tender.GiftCardNumber, tender.Amount, receipt.Number, DateTime.Now);
                    break;
            }
        }
        if (receipt.Returnable > 0)
        {
            if (receipt.ReturnableAsAdvance) receipt.Customer.AdvanceAmount -= receipt.Returnable;
            else register.Cash += receipt.Returnable;
        }
    }
}
