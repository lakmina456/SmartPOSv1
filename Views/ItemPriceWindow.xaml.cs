using System.Windows.Media;
using SmartPOSv1.Models;

namespace SmartPOSv1.Views;

/// <summary>Show Purchase Price: cost against sale for the selected line and the whole invoice.</summary>
public partial class ItemPriceWindow : DialogBase
{
    /// <param name="invoiceSales">Invoice total after all discounts.</param>
    /// <param name="addPercent">Invoice Settings > "While showing purchase price from Invoice screen add % Amount".</param>
    public ItemPriceWindow(InvoiceLine line, IEnumerable<InvoiceLine> lines, decimal invoiceSales, decimal addPercent)
    {
        InitializeComponent();
        var p = line.Product;
        decimal CostOf(InvoiceLine l) => l.Product.Cost * (1 + addPercent / 100m);
        var cost = CostOf(line);
        var invoiceCost = lines.Sum(l => l.Quantity * CostOf(l));
        var lineCost = line.Quantity * cost;

        NameText.Text = p.Name;
        CodeText.Text = p.Code;
        QtyText.Text = line.Quantity.ToString(p.IsWeighed ? "0.000" : "0.00");
        UnitCostText.Text = Format(cost);
        UnitSaleText.Text = Format(line.UnitPrice);
        TotalCostText.Text = Format(lineCost);
        TotalSaleText.Text = Format(line.LineTotal);
        InvoiceCostText.Text = Format(invoiceCost);
        InvoiceSaleText.Text = Format(invoiceSales);

        SetDiff(UnitDiffText, line.UnitPrice - cost);
        SetDiff(TotalDiffText, line.LineTotal - lineCost);
        SetDiff(InvoiceDiffText, invoiceSales - invoiceCost);
        MarginText.Text = invoiceSales == 0 ? "-" : $"{(invoiceSales - invoiceCost) / invoiceSales * 100:0.00} %";
    }

    protected override void Accept() => DialogResult = true;

    private void SetDiff(System.Windows.Controls.TextBlock target, decimal value)
    {
        target.Text = Format(value);
        if (value < 0) target.Foreground = (Brush)FindResource("ErrorBrush");
    }
}
