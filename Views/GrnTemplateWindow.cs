using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>
/// Item Template for Received Item Entry (New GRN > Create EXCEL Template For GRN; live original D2-007,
/// live_parity/D2-007/original_template.png): a bold prompt, three template radios (Simple, with Batch, Advanced), each
/// with its column caption under it, and a green OK. Client 501 x 276 at the original's control positions.
/// Built in code, so it has no XAML file.
/// </summary>
public sealed class GrnTemplateWindow : DialogBase
{
    private readonly RadioButton _simple;
    private readonly RadioButton _batch;

    public GrnTemplateWindow()
    {
        Title = "Item Template for Received Item Entry";
        SetResourceReference(FontFamilyProperty, "UiFont");
        FontSize = 11;
        Background = Brushes.White;
        TextOptions.SetTextFormattingMode(this, TextFormattingMode.Display);

        var canvas = new Canvas { Width = 501, Height = 276, Background = Brushes.White };
        At(canvas, new TextBlock { Text = "Please Select the Item Template, which you want to Create.", FontWeight = FontWeights.Bold }, 19, 14);
        _simple = Radio("Simple Item Template");
        _simple.IsChecked = true;
        _batch = Radio("ItemTemplate with Batch");
        var advanced = Radio("Advanced Item Template");
        At(canvas, _simple, 13, 37);
        At(canvas, Caption("[Category, ItemName, Barcode, HSN,Searchcode, ReceivedPaidQtyorWeight, ItemLevelDiscountPercent, SubTotalAfterTax, ItemUnitPriceBeforeTax, SalesPrice, MRP]"), 45, 56);
        At(canvas, _batch, 13, 90);
        At(canvas, Caption("[Category, ItemName, Barcode, HSN,Searchcode, ReceivedPaidQtyorWeight, ItemLevelDiscountPercent, SubTotalAfterTax, ItemUnitPriceBeforeTax, SalesPrice, MRP, BatchNumber, ExpiryDate]"), 45, 108);
        At(canvas, advanced, 13, 155);
        At(canvas, Caption("[Category, ItemName, Barcode, HSN, SearchCode,ReceivedPaidQtyOrWeight, ItemUnitPriceBeforeTax, PurchaseTaxName,PurchaseTaxPercent, PurchaseMeasuringUnit, ConversionFactor,SalesPrice, SalesTaxName, SalesTaxPercent, SalesMeasuringUnit, ItemLevelDiscountPercent, SubTotalAfterTax, MRP]"), 45, 174);

        var ok = new Button { Content = "OK", Width = 81, Height = 24, IsDefault = true };
        ok.SetResourceReference(StyleProperty, "GreenOkButton");
        ok.Click += Accept_Click;
        At(canvas, ok, 408, 246);
        Content = canvas;
    }

    protected override void Accept() => DialogResult = true;

    /// <summary>The picked template's columns, as the original writes them in ItemListForGRN.XLSX.</summary>
    public IReadOnlyList<string> Columns => _simple.IsChecked == true ? ItemImport.GrnSimpleColumns
        : _batch.IsChecked == true ? ItemImport.GrnBatchColumns : ItemImport.GrnAdvancedColumns;

    private static void At(Canvas canvas, UIElement element, double x, double y)
    {
        Canvas.SetLeft(element, x);
        Canvas.SetTop(element, y);
        canvas.Children.Add(element);
    }

    private static RadioButton Radio(string caption) => new()
    {
        Content = caption, Height = 17, FontWeight = FontWeights.Bold,
        GroupName = "GrnTemplate", VerticalContentAlignment = VerticalAlignment.Center,
    };

    private static TextBlock Caption(string text) => new() { Text = text, Width = 452, TextWrapping = TextWrapping.Wrap };
}
