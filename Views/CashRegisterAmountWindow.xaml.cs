using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using SmartPOSv1.Models;

namespace SmartPOSv1.Views;

/// <summary>
/// Cash Register Amount Details (behaviour_map 10): read-only summary.
/// Total = Cash + ChequeAmount + CardAmount + FoodCouponAmount. Esc/Close dismiss. Print (F5) opens the Windows
/// print dialog and the window stays open afterwards, as in the original (verified live, behaviour_map 10, 200-203).
/// </summary>
public partial class CashRegisterAmountWindow : DialogBase
{
    public CashRegisterAmountWindow(CashRegisterInfo register)
    {
        InitializeComponent();
        LocationText.Text = register.Location.ShopName;
        RegisterText.Text = register.Name;
        CashText.Text = Format(register.Cash);
        ChequeCountText.Text = register.ChequeCount.ToString();
        ChequeAmountText.Text = Format(register.ChequeAmount);
        SlipCountText.Text = register.CardSlips.Count.ToString();
        SlipAmountText.Text = Format(register.CardAmount);
        CouponText.Text = Format(register.FoodCouponAmount);
        // Prefer computed sum so the footer always matches the parts (HDPOS deep arithmetic).
        TotalText.Text = Format(register.Cash + register.ChequeAmount + register.CardAmount + register.FoodCouponAmount);
        PreviewKeyDown += (_, e) =>
        {
            if (e.Key != Key.F5 || Keyboard.Modifiers != ModifierKeys.None) return;
            Print();
            e.Handled = true;
        };
    }

    /// <summary>F8 does nothing on this window (HDPOS: only Close / Esc / Print).</summary>
    protected override void Accept() { }

    private void Close_Click(object sender, RoutedEventArgs e) => DialogResult = false;

    private void Print_Click(object sender, RoutedEventArgs e) => Print();

    /// <summary>Prints the dialog's own lines. The original shows no preview, just the Windows print dialog.</summary>
    private void Print()
    {
        var printDialog = new PrintDialog();
        if (printDialog.ShowDialog() != true) return;
        var lines = new (string Label, string Value)[]
        {
            ("Business Location:", LocationText.Text),
            ("Cash Register Number :", RegisterText.Text),
            ("Current Cash :", CashText.Text),
            ("Number of Cheques :", $"{ChequeCountText.Text}   with amount: {ChequeAmountText.Text}"),
            ("Number of credit card slips :", $"{SlipCountText.Text}   with amount: {SlipAmountText.Text}"),
            ("Current Food Coupon Amount :", CouponText.Text),
            ("Total :", TotalText.Text),
        };
        var document = new FlowDocument { FontFamily = new FontFamily("Microsoft Sans Serif, Arial"), FontSize = 14, PagePadding = new Thickness(48) };
        document.Blocks.Add(new Paragraph(new Bold(new Run(Title))) { FontSize = 18 });
        var table = new Table { CellSpacing = 0 };
        table.Columns.Add(new System.Windows.Documents.TableColumn { Width = new GridLength(260) });
        table.Columns.Add(new System.Windows.Documents.TableColumn());
        var rows = new TableRowGroup();
        foreach (var (label, value) in lines)
        {
            var row = new TableRow();
            row.Cells.Add(new TableCell(new Paragraph(new Run(label)) { Margin = new Thickness(0, 4, 0, 4) }));
            row.Cells.Add(new TableCell(new Paragraph(new Run(value)) { Margin = new Thickness(0, 4, 0, 4), FontWeight = FontWeights.Bold }));
            rows.Rows.Add(row);
        }
        table.RowGroups.Add(rows);
        document.Blocks.Add(table);
        document.PageWidth = printDialog.PrintableAreaWidth;
        document.PageHeight = printDialog.PrintableAreaHeight;
        document.ColumnWidth = printDialog.PrintableAreaWidth;
        printDialog.PrintDocument(((IDocumentPaginatorSource)document).DocumentPaginator, Title);
    }
}
