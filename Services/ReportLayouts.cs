using System.Globalization;

namespace SmartPOSv1.Services;

/// <summary>
/// The layouts SmartPOS ships with. Layout XML follows the element and attribute names of the reference's layout
/// format (14_Reports/0108, 0109): Report > PageSettings, PageHeaderTemplate, ItemTemplate > CompositeElement >
/// HeaderTemplate / ItemTemplate / FooterTemplate, TotalFields, PageFooterTemplate. PositionRect is
/// "x,y,width,height" in pixels of the page (96 per inch).
/// </summary>
public static class ReportLayouts
{
    /// <summary>
    /// The 3 inch sales invoice with customer loyalty points and MRP savings, element for element as the reference shows
    /// it in Show Layout XML (14_Reports/0108, 0109). It holds no shop data: the shop's name and address come from the
    /// invoice's business location.
    /// </summary>
    public const string LoyaltyMrp3Inch = """
<Report LineStyle="Solid" AutoBreakLineFeeds="True" TextMode="False" RepeatHorizontalCount="1" Align="Center" FontColor="Black" NeedTotalNumberOfPages="True" Name="Sales Invoice" NeedRowIndex="True" RenderEmptyReport="True" VAlign="Middle" LineThickness="1" VerticalColumns="1" LineColor="Black" Font="Arial Narrow, 8.25pt" SpaceBetweenColumns="0"  >
    <PageSettings LinesOnSinglePage="0" PrintFooterOnLastPage="True" LinesOnFirstPage="0" PageHeight="1100" Landscape="False" LinesOnLastPage="0" NumberOfLines="0" PageWidth="306"  />
    <PageHeaderTemplate>
    </PageHeaderTemplate>
    <ItemTemplate>
        <CompositeElement UniqueField="[BillNumber]"  >
            <HeaderTemplate>
                <TextElement  Value="[LoyaltyPoints]" PositionRect="214,104,71,16" Align="Left"  />
                <TextElement  Value="Loyalty :" PositionRect="173,104,44,16"  />
                <TextElement  Value="[Address1]" PositionRect="3,32,284,13"  />
                <TextElement  Value="S.No" PositionRect="-1,125,30,27"  />
                <TextElement  Value="[CityStatePin]" PositionRect="3,46,285,17" Align="Center"  />
                <TextElement  Value="[CustomerName]" PositionRect="54,104,127,16" Align="Left"  />
                <TextElement  Value="Date :" PositionRect="181,85,36,16"  />
                <TextElement  Value="Customer :" PositionRect="0,104,52,16" Align="Right"  />
                <TextElement  Value="Total" PositionRect="211,124,62,27" Align="Center"  />
                <LineElement  PositionRect="1,82,285,6"  />
                <LineElement  PositionRect="1,124,285,10"  />
                <TextElement  Value="Item Name" PositionRect="23,125,68,27" Align="Center"  />
                <TextElement  Value="Price" PositionRect="165,125,50,27" Align="Center"  />
                <TextElement  Value="Qty" PositionRect="82,125,25,27" Align="Center" ValueWidth="3"  />
                <LineElement  PositionRect="1,155,285,8"  />
                <TextElement  Value="BILL NO :" PositionRect="2,85,50,16" Align="Right"  />
                <TextElement  Value="[BillNumber]" PositionRect="54,85,145,16" Align="Left"  />
                <TextElement  Value="[InvoiceDate:FormatString=SYSDATE;]" PositionRect="214,85,71,16" Align="Left"  />
                <TextElement  Value="Sales Invoice" PositionRect="2,-1,285,11"  />
                <TextElement  Value="MRP" PositionRect="110,125,50,27" ValueWidth="4"  />
                <TextElement  Value="[MobileNumber]" PositionRect="2,60,285,20" Align="Center"  />
                <TextElement  Value="[LocationName]" PositionRect="2,11,285,19" Font="Microsoft Sans Serif, 9pt, style=Bold"  />
            </HeaderTemplate>
            <ItemTemplate Align="Center"  >
                <TextElement  Value="[Price:FormatString=SYSCURRENCY;]" PositionRect="150,-2,63,14" Align="Right"  />
                <TextElement  Value="[S]" PositionRect="0,-2,20,14" Align="Center"  />
                <TextElement  Value="[If([IsOfferItem])(1)   *][ItemTotal:FormatString=SYSCURRENCY;]" PositionRect="209,-2,62,14" Align="Right"  />
                <TextElement  Value="[ItemName:ValueType=String;MaxWidth=10;]" PositionRect="20,-2,70,14" Align="Left" VAlign="Middle"  />
                <TextElement  Value="[QTY]" PositionRect="79,-2,25,14" Align="Center" VAlign="Middle"  />
                <TextElement  Value="[MRP:FormatString=SYSCURRENCY;]" PositionRect="94,-2,60,14" Align="Right"  />
            </ItemTemplate>
            <FooterTemplate>
                <TextElement  Value="*****" PositionRect="0,127,284,9"  />
                <TextElement  Value="[AmountInWords([GrandTotal])]" PositionRect="104,45,183,28" Align="Left" VAlign="Top"  />
                <TextElement  Value="Amount In Words :" PositionRect="5,45,94,15" Align="Right"  />
                <TextElement  Value="Amount Payable :" PositionRect="12,30,87,15" Font="Arial Narrow, 8.25pt, style=Bold" Align="Right"  />
                <TextElement  Value="[A:ValueType=Float;FormatString=SysCurrency;]" PositionRect="105,3,103,15" Font="Arial Narrow, 8.25pt" Align="Right"  />
                <LineElement  PositionRect="1,74,285,6"  />
                <TextElement  Value="[Savings:ValueType=Float;FormatString=SysCurrency;]" PositionRect="105,16,103,15" Font="Arial Narrow, 8.25pt" Align="Right"  />
                <TextElement  Value="Savings :" PositionRect="12,16,87,15" Font="Arial Narrow, 8.25pt" Align="Right"  />
                <TextElement  Value="[ChangeDue:FormatString=syscurrency;]" PositionRect="200,91,70,15" Align="Right"  />
                <TextElement  Value="[ReceivedAmount:FormatString=syscurrency;]" PositionRect="200,76,70,15" Align="Right"  />
                <TextElement  Value="[GrandTotal:FormatString=syscurrency;]" PositionRect="105,30,103,15" Font="Arial Narrow, 8.25pt, style=Bold" Align="Right"  />
                <TextElement  Value="Change Due :" PositionRect="121,91,80,15" Align="Right"  />
                <TextElement  Value="[ifnot([AdditionalCharges])(0)Charges :]" PositionRect="5,91,55,15" Align="Right"  />
                <TextElement  Value="[ifnot([AdditionalCharges])(0)[AdditionalCharges:FormatString=SYSCURRENCY;]]" PositionRect="62,91,55,15" Align="Right"  />
                <TextElement  Value="Tendered-AMT :" PositionRect="126,76,75,15" Align="Right"  />
                <TextElement  Value="MRP Total :" PositionRect="19,3,80,15" Font="Arial Narrow, 8.25pt" Align="Right"  />
                <LineElement  PositionRect="0,2,285,6"  />
                <LineElement  PositionRect="0,108,284,6"  />
                <TextElement  Value="THANK YOU FOR SHOPPING" PositionRect="0,111,284,14"  />
            </FooterTemplate>
        </CompositeElement>
    </ItemTemplate>
    <TotalFields>
        <TotalField Name="TotalDifference" SumFieldMetaName="SalesDifference" />
        <TotalField Name="TotalItem" IsRowCount="True" />
        <TotalField Name="S" IsRowCount="True" />
        <TotalField Name="TotalDiscount" SumFieldMetaName="ItemCode" IsCalculated="True" Formula="[DiscountTotal]+[TotalDifference]" />
        <TotalField Name="MRPTotal" SumFieldMetaName="MRP" />
        <TotalField Name="Savings" SumFieldMetaName="TotalMRP" />
        <TotalField Name="A" SumFieldMetaName="MRPT" />
    </TotalFields>
    <PageFooterTemplate>
    </PageFooterTemplate>
</Report>
""";

    /// <summary>
    /// The 3 inch grocery invoice (Sales Invoice_Grocery). The reference never shows its XML (0116 shows only the
    /// designer), so this layout is SmartPOS's own on the same 306 px roll: shop, bill, items with quantity, price
    /// and amount, then totals, tax and tender. Guess, listed in reports/invoice-layout-gap-list.md.
    /// </summary>
    public const string Grocery3Inch = """
<Report LineStyle="Solid" AutoBreakLineFeeds="True" TextMode="False" RepeatHorizontalCount="1" Align="Center" FontColor="Black" NeedTotalNumberOfPages="True" Name="Sales Invoice" NeedRowIndex="True" RenderEmptyReport="True" VAlign="Middle" LineThickness="1" VerticalColumns="1" LineColor="Black" Font="Arial Narrow, 8.25pt" SpaceBetweenColumns="0"  >
    <PageSettings LinesOnSinglePage="0" PrintFooterOnLastPage="True" LinesOnFirstPage="0" PageHeight="1100" Landscape="False" LinesOnLastPage="0" NumberOfLines="0" PageWidth="306"  />
    <PageHeaderTemplate>
    </PageHeaderTemplate>
    <ItemTemplate>
        <CompositeElement UniqueField="[BillNumber]"  >
            <HeaderTemplate>
                <TextElement  Value="[LocationName]" PositionRect="2,2,283,20" Font="Microsoft Sans Serif, 11.25pt, style=Bold"  />
                <TextElement  Value="[Address1]" PositionRect="2,22,283,14"  />
                <TextElement  Value="[Address2] [City]" PositionRect="2,35,283,14"  />
                <TextElement  Value="Tel : [Phone]" PositionRect="2,48,283,14"  />
                <LineElement  PositionRect="1,62,284,6"  />
                <TextElement  Value="Bill No :" PositionRect="2,68,48,15" Align="Left"  />
                <TextElement  Value="[BillNumber]" PositionRect="50,68,110,15" Align="Left"  />
                <TextElement  Value="[InvoiceDate:FormatString=SYSDATE;]" PositionRect="200,68,84,15" Align="Right"  />
                <TextElement  Value="Counter :" PositionRect="2,83,48,15" Align="Left"  />
                <TextElement  Value="[CashRegisterNo]" PositionRect="50,83,110,15" Align="Left"  />
                <TextElement  Value="[InvoiceDate:FormatString=SYSTIME;]" PositionRect="200,83,84,15" Align="Right"  />
                <TextElement  Value="Customer :" PositionRect="2,98,48,15" Align="Left"  />
                <TextElement  Value="[CustomerName]" PositionRect="50,98,234,15" Align="Left"  />
                <LineElement  PositionRect="1,113,284,6"  />
                <TextElement  Value="No" PositionRect="0,119,18,15"  />
                <TextElement  Value="Item" PositionRect="18,119,110,15" Align="Left"  />
                <TextElement  Value="Qty" PositionRect="128,119,40,15" Align="Right"  />
                <TextElement  Value="Price" PositionRect="168,119,55,15" Align="Right"  />
                <TextElement  Value="Amount" PositionRect="223,119,62,15" Align="Right"  />
                <LineElement  PositionRect="1,134,284,6"  />
            </HeaderTemplate>
            <ItemTemplate Align="Center"  >
                <TextElement  Value="[S]" PositionRect="0,0,18,14"  />
                <TextElement  Value="[ItemName:ValueType=String;MaxWidth=20;]" PositionRect="18,0,110,14" Align="Left"  />
                <TextElement  Value="[QTY]" PositionRect="128,0,40,14" Align="Right"  />
                <TextElement  Value="[SalesPrice:FormatString=SYSCURRENCY;]" PositionRect="168,0,55,14" Align="Right"  />
                <TextElement  Value="[If([IsOfferItem])(1)*][ItemTotal:FormatString=SYSCURRENCY;]" PositionRect="223,0,62,14" Align="Right"  />
            </ItemTemplate>
            <FooterTemplate>
                <LineElement  PositionRect="1,0,284,6"  />
                <TextElement  Value="Items : [TotalItem]   Qty : [TotalItemQty]" PositionRect="2,6,150,15" Align="Left"  />
                <TextElement  Value="Grand Total :" PositionRect="100,22,100,18" Font="Arial Narrow, 11.25pt, style=Bold" Align="Right"  />
                <TextElement  Value="[GrandTotal:FormatString=SYSCURRENCY;]" PositionRect="200,22,84,18" Font="Arial Narrow, 11.25pt, style=Bold" Align="Right"  />
                <TextElement  Value="[ifnot([DiscountTotal])(0)You Saved :]" PositionRect="100,40,100,15" Align="Right"  />
                <TextElement  Value="[ifnot([DiscountTotal])(0)[DiscountTotal:FormatString=SYSCURRENCY;]]" PositionRect="200,40,84,15" Align="Right"  />
                <TextElement  Value="Tax Included :" PositionRect="100,55,100,15" Align="Right"  />
                <TextElement  Value="[TaxGrandTotal:FormatString=SYSCURRENCY;]" PositionRect="200,55,84,15" Align="Right"  />
                <TextElement  Value="[PaymentType] :" PositionRect="100,70,100,15" Align="Right"  />
                <TextElement  Value="[ReceivedAmount:FormatString=SYSCURRENCY;]" PositionRect="200,70,84,15" Align="Right"  />
                <TextElement  Value="Balance :" PositionRect="100,85,100,15" Align="Right"  />
                <TextElement  Value="[ChangeDue:FormatString=SYSCURRENCY;]" PositionRect="200,85,84,15" Align="Right"  />
                <TextElement  Value="[ifnot([AdditionalCharges])(0)Charges :]" PositionRect="2,55,45,15" Align="Left"  />
                <TextElement  Value="[ifnot([AdditionalCharges])(0)[AdditionalCharges:FormatString=SYSCURRENCY;]]" PositionRect="47,55,52,15" Align="Left"  />
                <LineElement  PositionRect="1,101,284,6"  />
                <TextElement  Value="THANK YOU, COME AGAIN" PositionRect="0,108,285,15"  />
                <TextElement  Value="*****" PositionRect="0,123,285,9"  />
            </FooterTemplate>
        </CompositeElement>
    </ItemTemplate>
    <TotalFields>
        <TotalField Name="TotalItem" IsRowCount="True" />
        <TotalField Name="S" IsRowCount="True" />
    </TotalFields>
    <PageFooterTemplate>
    </PageFooterTemplate>
</Report>
""";

    /// <summary>
    /// An A4 tax invoice for the laser formats of the SalesInvoice group. SmartPOS's own layout (the reference never
    /// opens a laser format); guess, listed in reports/invoice-layout-gap-list.md.
    /// </summary>
    public const string A4Invoice = """
<Report LineStyle="Solid" AutoBreakLineFeeds="True" TextMode="False" RepeatHorizontalCount="1" Align="Left" FontColor="Black" NeedTotalNumberOfPages="True" Name="Tax Invoice" NeedRowIndex="True" RenderEmptyReport="True" VAlign="Middle" LineThickness="1" VerticalColumns="1" LineColor="Black" Font="Arial, 9pt" SpaceBetweenColumns="0"  >
    <PageSettings LinesOnSinglePage="0" PrintFooterOnLastPage="True" LinesOnFirstPage="0" PageHeight="1123" Landscape="False" LinesOnLastPage="0" NumberOfLines="0" PageWidth="794"  />
    <PageHeaderTemplate>
        <TextElement  Value="[LocationName]" PositionRect="40,30,500,26" Font="Arial, 15.75pt, style=Bold"  />
        <TextElement  Value="[Address1], [Address2]" PositionRect="40,56,500,16"  />
        <TextElement  Value="[CityStatePin]" PositionRect="40,72,500,16"  />
        <TextElement  Value="Tel : [Phone]   TIN : [TINNo]" PositionRect="40,88,500,16"  />
        <TextElement  Value="TAX INVOICE" PositionRect="540,30,214,26" Align="Right" Font="Arial, 14.25pt, style=Bold"  />
        <LineElement  PositionRect="40,108,714,6"  />
    </PageHeaderTemplate>
    <ItemTemplate>
        <CompositeElement UniqueField="[BillNumber]"  >
            <HeaderTemplate>
                <TextElement  Value="Invoice No :" PositionRect="40,4,90,18"  />
                <TextElement  Value="[BillNumber]" PositionRect="130,4,200,18" Font="Arial, 9pt, style=Bold"  />
                <TextElement  Value="Date :" PositionRect="540,4,60,18"  />
                <TextElement  Value="[InvoiceDate:FormatString=SYSDATE;] [InvoiceDate:FormatString=SYSTIME;]" PositionRect="600,4,154,18"  />
                <TextElement  Value="Bill To :" PositionRect="40,24,90,18"  />
                <TextElement  Value="[CustomerName]" PositionRect="130,24,300,18" Font="Arial, 9pt, style=Bold"  />
                <TextElement  Value="Payment :" PositionRect="540,24,60,18"  />
                <TextElement  Value="[PaymentType]" PositionRect="600,24,154,18"  />
                <RectElement  PositionRect="40,48,714,22" LineStyle="Solid" LineThickness="1"  />
                <TextElement  Value="No" PositionRect="42,48,30,22" Align="Center" Font="Arial, 9pt, style=Bold"  />
                <TextElement  Value="Code" PositionRect="72,48,80,22" Font="Arial, 9pt, style=Bold"  />
                <TextElement  Value="Description" PositionRect="152,48,250,22" Font="Arial, 9pt, style=Bold"  />
                <TextElement  Value="Qty" PositionRect="402,48,60,22" Align="Right" Font="Arial, 9pt, style=Bold"  />
                <TextElement  Value="Rate" PositionRect="462,48,90,22" Align="Right" Font="Arial, 9pt, style=Bold"  />
                <TextElement  Value="Tax" PositionRect="552,48,90,22" Align="Right" Font="Arial, 9pt, style=Bold"  />
                <TextElement  Value="Amount" PositionRect="642,48,108,22" Align="Right" Font="Arial, 9pt, style=Bold"  />
            </HeaderTemplate>
            <ItemTemplate>
                <TextElement  Value="[S]" PositionRect="42,2,30,18" Align="Center"  />
                <TextElement  Value="[ItemCode]" PositionRect="72,2,80,18"  />
                <TextElement  Value="[ItemName:ValueType=String;MaxWidth=40;]" PositionRect="152,2,250,18"  />
                <TextElement  Value="[QTY] [MeasuringUnit]" PositionRect="402,2,60,18" Align="Right"  />
                <TextElement  Value="[SalesPrice:FormatString=SYSCURRENCY;]" PositionRect="462,2,90,18" Align="Right"  />
                <TextElement  Value="[VatAmount:FormatString=SYSCURRENCY;]" PositionRect="552,2,90,18" Align="Right"  />
                <TextElement  Value="[ItemTotal:FormatString=SYSCURRENCY;]" PositionRect="642,2,108,18" Align="Right"  />
            </ItemTemplate>
            <FooterTemplate>
                <LineElement  PositionRect="40,0,714,6"  />
                <TextElement  Value="Discount :" PositionRect="540,8,100,18" Align="Right"  />
                <TextElement  Value="[DiscountTotal:FormatString=SYSCURRENCY;]" PositionRect="642,8,108,18" Align="Right"  />
                <TextElement  Value="Tax :" PositionRect="540,26,100,18" Align="Right"  />
                <TextElement  Value="[TaxGrandTotal:FormatString=SYSCURRENCY;]" PositionRect="642,26,108,18" Align="Right"  />
                <TextElement  Value="Grand Total :" PositionRect="540,44,100,20" Align="Right" Font="Arial, 11.25pt, style=Bold"  />
                <TextElement  Value="[GrandTotal:FormatString=SYSCURRENCY;]" PositionRect="642,44,108,20" Align="Right" Font="Arial, 11.25pt, style=Bold"  />
                <TextElement  Value="[ifnot([AdditionalCharges])(0)Charges :]" PositionRect="240,8,100,15" Align="Right"  />
                <TextElement  Value="[ifnot([AdditionalCharges])(0)[AdditionalCharges:FormatString=SYSCURRENCY;]]" PositionRect="342,8,108,15" Align="Right"  />
                <TextElement  Value="Amount In Words : [AmountInWords([GrandTotal])]" PositionRect="40,70,714,18"  />
                <TextElement  Value="Customer Signature" PositionRect="40,130,200,18"  />
                <TextElement  Value="For [LocationName]" PositionRect="504,130,250,18" Align="Right"  />
            </FooterTemplate>
        </CompositeElement>
    </ItemTemplate>
    <TotalFields>
        <TotalField Name="S" IsRowCount="True" />
    </TotalFields>
    <PageFooterTemplate>
        <LineElement  PositionRect="40,0,714,6"  />
        <TextElement  Value="Page [PageNumber] of [TotalPages]" PositionRect="40,6,714,16" Align="Right"  />
    </PageFooterTemplate>
</Report>
""";

    /// <summary>Plain text bill for SMS / dot matrix reports (TextMode), SmartPOS's own.</summary>
    public const string TextInvoice = """
<Report LineStyle="Solid" AutoBreakLineFeeds="True" TextMode="True" RepeatHorizontalCount="1" Align="Left" FontColor="Black" NeedTotalNumberOfPages="False" Name="Text Invoice" NeedRowIndex="True" RenderEmptyReport="True" VAlign="Middle" LineThickness="1" VerticalColumns="1" LineColor="Black" Font="Courier New, 9pt" SpaceBetweenColumns="0"  >
    <PageSettings LinesOnSinglePage="0" PrintFooterOnLastPage="True" LinesOnFirstPage="0" PageHeight="1100" Landscape="False" LinesOnLastPage="0" NumberOfLines="0" PageWidth="306"  />
    <ItemTemplate>
        <CompositeElement UniqueField="[BillNumber]"  >
            <HeaderTemplate>
                <TextElement  Value="[LocationName]" PositionRect="0,0,300,15"  />
                <TextElement  Value="Bill [BillNumber]  [InvoiceDate:FormatString=SYSDATE;]" PositionRect="0,15,300,15"  />
            </HeaderTemplate>
            <ItemTemplate>
                <TextElement  Value="[ItemName:ValueType=String;MaxWidth=22;]" PositionRect="0,0,190,15"  />
                <TextElement  Value="[QTY] x [SalesPrice:FormatString=SYSCURRENCY;]" PositionRect="190,0,110,15" Align="Right"  />
            </ItemTemplate>
            <FooterTemplate>
                <TextElement  Value="Total [GrandTotal:FormatString=SYSCURRENCY;]  Thank you" PositionRect="0,0,300,15"  />
            </FooterTemplate>
        </CompositeElement>
    </ItemTemplate>
</Report>
""";

    /// <summary>
    /// A barcode sticker design of the given label size: item name on top, the Code 128 barcode with its code under it,
    /// and "Product Price:" with the sales price, as the sticker printed in 16_Barcode_Printing/0138, 0139. The
    /// BarcodeElement is SmartPOS's own element (the reference's sticker XML is never shown).
    /// </summary>
    public static string Sticker(decimal widthMm, decimal heightMm)
    {
        static int Px(decimal mm) => (int)Math.Round(mm * 96m / 25.4m);
        var w = Px(widthMm);
        var h = Px(heightMm);
        var inv = CultureInfo.InvariantCulture;
        var nameH = Math.Max(12, h / 6);
        var priceH = Math.Max(12, h / 5);
        var barTop = nameH + 1;
        var barH = Math.Max(16, h - nameH - priceH - 4);
        return string.Create(inv, $"""
<Report LineStyle="Solid" AutoBreakLineFeeds="True" TextMode="False" RepeatHorizontalCount="4" Align="Center" FontColor="Black" NeedTotalNumberOfPages="False" Name="Sticker" NeedRowIndex="False" RenderEmptyReport="False" VAlign="Middle" LineThickness="1" VerticalColumns="1" LineColor="Black" Font="Arial, 6.75pt" SpaceBetweenColumns="0"  >
    <PageSettings LinesOnSinglePage="0" PrintFooterOnLastPage="False" LinesOnFirstPage="0" PageHeight="1123" Landscape="False" LinesOnLastPage="0" NumberOfLines="0" PageWidth="794" StickerWidth="{w}" StickerHeight="{h}"  />
    <ItemTemplate>
        <TextElement  Value="[ItemName]" PositionRect="2,0,{w - 4},{nameH}"  />
        <BarcodeElement  Value="[Barcode]" PositionRect="4,{barTop},{w - 8},{barH}" ShowText="True"  />
        <TextElement  Value="Product Price:  [SalesPrice:FormatString=SYSCURRENCY;]" PositionRect="2,{h - priceH - 1},{w - 4},{priceH}" Font="Arial, 8.25pt, style=Bold"  />
    </ItemTemplate>
</Report>
""");
    }

    /// <summary>
    /// The A4 page a grid report prints on when it has no layout of its own (Print Report of a report whose result
    /// shows in the Report Result grid, 14_Reports/0132, 0133): the report's name, one column per field and the page
    /// number. SmartPOS's own layout; the reference's printed grid is never shown.
    /// </summary>
    public static string Grid(IReadOnlyList<string> columns)
    {
        var inv = CultureInfo.InvariantCulture;
        const int left = 30, width = 734;
        var n = Math.Max(1, columns.Count);
        var w = width / n;
        var header = new System.Text.StringBuilder();
        var item = new System.Text.StringBuilder();
        for (var i = 0; i < columns.Count; i++)
        {
            var name = System.Security.SecurityElement.Escape(columns[i]) ?? "";
            var key = name.Replace(" ", "");
            var x = left + i * w;
            header.Append(string.Create(inv, $"""                <TextElement  Value="{name}" PositionRect="{x},34,{w},18" Align="{(i == 0 ? "Left" : "Center")}" Font="Arial, 8.25pt, style=Bold"  />""")).Append('\n');
            item.Append(string.Create(inv, $"""                <TextElement  Value="[{key}]" PositionRect="{x},0,{w},16" Align="{(i == 0 ? "Left" : "Right")}"  />""")).Append('\n');
        }
        return string.Create(inv, $"""
<Report LineStyle="Solid" AutoBreakLineFeeds="True" TextMode="False" RepeatHorizontalCount="1" Align="Center" FontColor="Black" NeedTotalNumberOfPages="True" Name="Report" NeedRowIndex="True" RenderEmptyReport="True" VAlign="Middle" LineThickness="1" VerticalColumns="1" LineColor="Black" Font="Arial, 8.25pt" SpaceBetweenColumns="0"  >
    <PageSettings LinesOnSinglePage="0" PrintFooterOnLastPage="True" LinesOnFirstPage="0" PageHeight="1123" Landscape="False" LinesOnLastPage="0" NumberOfLines="0" PageWidth="794"  />
    <PageHeaderTemplate>
        <TextElement  Value="[ReportName]" PositionRect="{left},6,{width},24" Font="Arial, 12pt, style=Bold"  />
{header}        <LineElement  PositionRect="{left},50,{width},6"  />
    </PageHeaderTemplate>
    <ItemTemplate>
{item}    </ItemTemplate>
    <PageFooterTemplate>
        <LineElement  PositionRect="{left},0,{width},6"  />
        <TextElement  Value="Page [PageNumber] of [TotalPages]" PositionRect="{left},8,{width},16" Align="Right"  />
    </PageFooterTemplate>
</Report>
""");
    }
}
