using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using SmartPOSv1.Models;

namespace SmartPOSv1.Views;

/// <summary>
/// Shared print / PDF text shell for Sales Invoice Manager and Sales Invoice Details.
/// Opens the Windows print dialog (Cancel safe). Layout is a plain FlowDocument until XML4 templates land.
/// </summary>
public static class InvoicePrint
{
    public static void ShowDialog(Window owner, string documentTitle, SavedInvoice invoice) =>
        Print(owner, documentTitle, invoice.Number, invoice.SavedAt, invoice.Customer, invoice.CashRegister,
            invoice.PaymentStatus, invoice.Total, invoice.Lines, invoice.Charges);

    public static void ShowEstimateDialog(Window owner, string documentTitle, SavedEstimate estimate) =>
        Print(owner, documentTitle, estimate.Number, estimate.SavedAt, estimate.Customer, estimate.CashRegister,
            "Estimate", estimate.Total, estimate.Lines, SalesCharges.None);

    private static void Print(Window owner, string documentTitle, string number, DateTime savedAt, string customer,
        string cashRegister, string status, decimal total, IReadOnlyList<InvoiceLine> lines, SalesCharges charges)
    {
        var printDialog = new PrintDialog();
        if (printDialog.ShowDialog() != true) return;

        var document = new FlowDocument
        {
            FontFamily = new FontFamily("Microsoft Sans Serif, Arial"),
            FontSize = 12,
            PagePadding = new Thickness(48),
            PageWidth = printDialog.PrintableAreaWidth,
            PageHeight = printDialog.PrintableAreaHeight,
            ColumnWidth = printDialog.PrintableAreaWidth,
        };
        document.Blocks.Add(new Paragraph(new Bold(new Run(documentTitle))) { FontSize = 16, Margin = new Thickness(0, 0, 0, 12) });
        document.Blocks.Add(Line("Number:", number));
        document.Blocks.Add(Line("Date:", savedAt.ToString("dd/MM/yyyy HH:mm", CultureInfo.CurrentCulture)));
        document.Blocks.Add(Line("Customer:", customer));
        document.Blocks.Add(Line("Cash Register:", cashRegister));
        document.Blocks.Add(Line("Status:", status));
        foreach (var (name, amount) in charges.Parts)
            document.Blocks.Add(Line($"{name}:", amount.ToString("N2", CultureInfo.CurrentCulture)));
        document.Blocks.Add(Line("Total:", total.ToString("N2", CultureInfo.CurrentCulture)));
        document.Blocks.Add(new Paragraph(new Bold(new Run("Items"))) { Margin = new Thickness(0, 12, 0, 6) });

        var table = new Table { CellSpacing = 0 };
        table.Columns.Add(new System.Windows.Documents.TableColumn { Width = new GridLength(40) });
        table.Columns.Add(new System.Windows.Documents.TableColumn { Width = new GridLength(100) });
        table.Columns.Add(new System.Windows.Documents.TableColumn());
        table.Columns.Add(new System.Windows.Documents.TableColumn { Width = new GridLength(60) });
        table.Columns.Add(new System.Windows.Documents.TableColumn { Width = new GridLength(80) });
        table.Columns.Add(new System.Windows.Documents.TableColumn { Width = new GridLength(80) });
        var group = new TableRowGroup();
        group.Rows.Add(HeaderRow("S", "Barcode", "Item Name", "Qty", "Price", "Total"));
        for (var i = 0; i < lines.Count; i++)
        {
            var line = lines[i];
            group.Rows.Add(DataRow(
                (i + 1).ToString(CultureInfo.CurrentCulture),
                line.Product.Code,
                line.Product.Name,
                line.Quantity.ToString("0.##", CultureInfo.CurrentCulture),
                line.UnitPrice.ToString("N2", CultureInfo.CurrentCulture),
                line.LineTotal.ToString("N2", CultureInfo.CurrentCulture)));
        }
        table.RowGroups.Add(group);
        document.Blocks.Add(table);

        printDialog.PrintDocument(((IDocumentPaginatorSource)document).DocumentPaginator, $"{documentTitle} {number}");
    }

    public static string BuildPlainText(SavedInvoice invoice)
    {
        var sb = new StringBuilder();
        sb.AppendLine("SmartPOS Invoice");
        sb.AppendLine($"Invoice Number: {invoice.Number}");
        sb.AppendLine($"Invoice Date: {invoice.SavedAt:dd/MM/yyyy HH:mm}");
        sb.AppendLine($"Customer: {invoice.Customer}");
        sb.AppendLine($"Cash Register: {invoice.CashRegister}");
        sb.AppendLine($"Payment Status: {invoice.PaymentStatus}");
        foreach (var (name, amount) in invoice.Charges.Parts) sb.AppendLine($"{name}: {amount:N2}");
        sb.AppendLine($"Total: {invoice.Total:N2}");
        sb.AppendLine();
        sb.AppendLine("S No.\tBarcode\tItem Name\tQty\tPrice\tTotal");
        for (var i = 0; i < invoice.Lines.Count; i++)
        {
            var line = invoice.Lines[i];
            sb.AppendLine($"{i + 1}\t{line.Product.Code}\t{line.Product.Name}\t{line.Quantity:0.##}\t{line.UnitPrice:N2}\t{line.LineTotal:N2}");
        }
        return sb.ToString();
    }

    private static Paragraph Line(string label, string value) =>
        new(new Run($"{label}  {value}")) { Margin = new Thickness(0, 2, 0, 2) };

    private static TableRow HeaderRow(params string[] cells)
    {
        var row = new TableRow();
        foreach (var cell in cells)
            row.Cells.Add(new TableCell(new Paragraph(new Bold(new Run(cell))) { Margin = new Thickness(0, 2, 8, 2) }));
        return row;
    }

    private static TableRow DataRow(params string[] cells)
    {
        var row = new TableRow();
        foreach (var cell in cells)
            row.Cells.Add(new TableCell(new Paragraph(new Run(cell)) { Margin = new Thickness(0, 2, 8, 2) }));
        return row;
    }
}
