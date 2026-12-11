using System.Globalization;
using SmartPOSv1.Models;

namespace SmartPOSv1.Views;

/// <summary>Read-only view of a saved sales invoice.</summary>
public partial class InvoiceDetailsWindow : DialogBase
{
    public InvoiceDetailsWindow(SavedInvoice invoice)
    {
        InitializeComponent();
        Title = $"Sales Invoice {invoice.Number}";
        NumberText.Text = invoice.Number;
        DateText.Text = invoice.SavedAt.ToString("dd/MM/yyyy HH:mm", CultureInfo.CurrentCulture);
        CustomerText.Text = invoice.Customer.Length == 0 ? "-" : invoice.Customer;
        RegisterText.Text = invoice.CashRegister;
        TotalText.Text = Format(invoice.Total);
        TaxText.Text = Format(invoice.TaxTotal);
        PaymentText.Text = invoice.PaymentMode;
        LineGrid.ItemsSource = invoice.Lines;
    }

    protected override void Accept() => DialogResult = true;
}
