using System.Windows;
using SmartPOSv1.Models;
using SmartPOSv1.ViewModels;
using SmartPOSv1.Views;

namespace SmartPOSv1.Services;

/// <summary>Opens modal dialogs on behalf of view models so they stay free of window code.</summary>
public sealed class DialogService
{
    /// <summary>The active window (main screen, Pictorial Billing or another dialog), so dialogs stack on top of it.</summary>
    private static Window? Owner =>
        Application.Current?.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive) ?? Application.Current?.MainWindow;

    private static bool? ShowModal(Window dialog)
    {
        dialog.Owner = Owner;
        return dialog.ShowDialog();
    }

    /// <summary>Shows a prompt with one button per choice. Returns the button index, or -1 if closed.</summary>
    public int Ask(string title, string message, MessageKind kind, int defaultIndex, params string[] buttons)
    {
        var dialog = new MessageWindow(title, message, kind, buttons, defaultIndex);
        ShowModal(dialog);
        return dialog.Choice;
    }

    public void Info(string title, string message) => Ask(title, message, MessageKind.Info, 0, "OK");

    public bool Confirm(string title, string message) =>
        Ask(title, message, MessageKind.Question, 0, "Yes", "No") == 0;

    public decimal? EnterQuantity(InvoiceLine line)
    {
        var dialog = new QuantityWindow(line);
        return ShowModal(dialog) == true ? dialog.Quantity : null;
    }

    public PriceChange? ChangePrice(InvoiceLine line)
    {
        var dialog = new ChangePriceWindow(line);
        return ShowModal(dialog) == true ? dialog.Result : null;
    }

    public HeldInvoice? PickHeldInvoice(IReadOnlyList<HeldInvoice> heldInvoices)
    {
        var dialog = new HeldInvoicesWindow(heldInvoices);
        return ShowModal(dialog) == true ? dialog.SelectedInvoice : null;
    }

    public void ShowStock(Product product, string warehouse, Func<string, string, Product?> lookup) =>
        ShowModal(new StockDetailsWindow(product, warehouse, lookup));

    public void ShowItemPrice(InvoiceLine line, IEnumerable<InvoiceLine> lines, decimal invoiceSales) =>
        ShowModal(new ItemPriceWindow(line, lines, invoiceSales));

    public SpotDiscountResult? SpotDiscount(decimal linesTotal, decimal linesBeforeTax, InvoiceLine? selectedLine, SpotDiscount? current)
    {
        var dialog = new SpotDiscountWindow(linesTotal, linesBeforeTax, selectedLine, current);
        return ShowModal(dialog) == true ? dialog.Result : null;
    }

    /// <summary>Returns true when the user pressed Print (F5).</summary>
    public bool ShowCashRegisterAmount(CashRegisterInfo register) =>
        ShowModal(new CashRegisterAmountWindow(register)) == true;

    public CashTransfer? CashTransfer(string number, CashRegisterInfo from, IReadOnlyList<BusinessLocation> locations)
    {
        var dialog = new CashTransferWindow(number, from, locations);
        return ShowModal(dialog) == true ? dialog.Result : null;
    }

    public CashRegisterInfo? ChangeRegister(bool locationMode, CashRegisterInfo current, IReadOnlyList<BusinessLocation> locations)
    {
        var dialog = new ChangeRegisterWindow(locationMode, current, locations);
        return ShowModal(dialog) == true ? dialog.SelectedRegister : null;
    }

    public void ShowSalesInvoiceManager(IReadOnlyList<SavedInvoice> invoices, IReadOnlyList<HeldInvoice> held) =>
        ShowModal(new SalesInvoiceManagerWindow(invoices, held, isPicker: false));

    public SavedInvoice? PickSalesInvoice(IReadOnlyList<SavedInvoice> invoices)
    {
        var dialog = new SalesInvoiceManagerWindow(invoices, [], isPicker: true);
        return ShowModal(dialog) == true ? dialog.SelectedInvoice : null;
    }

    public void ShowInvoiceDetails(SavedInvoice invoice) => ShowModal(new InvoiceDetailsWindow(invoice));

    /// <summary>Returns true when the return was accepted.</summary>
    public bool ShowCompositeSalesReturn(SalesReturnViewModel vm) =>
        ShowModal(new CompositeSalesReturnWindow(vm)) == true;

    public IReadOnlyList<string>? ManageToolStrip(IReadOnlyList<ToolStripButton> strip, IReadOnlyList<ToolStripButton> all,
        IReadOnlyList<string> defaults)
    {
        var dialog = new ManageToolStripWindow(strip, all, defaults);
        return ShowModal(dialog) == true ? dialog.Layout : null;
    }

    public void ShowPictorialBilling(BillingViewModel vm) => ShowModal(new PictorialBillingWindow(vm));
}
