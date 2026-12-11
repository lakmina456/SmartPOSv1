using System.Windows;
using SmartPOSv1.Models;
using SmartPOSv1.Views;

namespace SmartPOSv1.Services;

/// <summary>Opens modal dialogs on behalf of view models so they stay free of window code.</summary>
public sealed class DialogService
{
    private static Window? Owner => Application.Current?.MainWindow;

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
}
