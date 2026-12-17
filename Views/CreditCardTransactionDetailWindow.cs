using System.Windows;
using System.Windows.Controls;

namespace SmartPOSv1.Views;

/// <summary>
/// Credit Card Transaction Detail (button_audit 11_Window_Add_New_Cash_Transfer/019): read-only card terminal data for
/// one card slip, opened by the "Show Additional Transaction Detail" tile in Add New Cash Transfer and in Credit Card
/// Slips. About 894x470: two columns of right-aligned captions with the value beside each, and one Close button at the
/// bottom right. The captions are copied as the original spells them. Slips entered by hand carry no terminal data, so
/// the values stay empty, as they do in the reference; a card terminal link can fill <paramref name="values"/> later
/// (key = caption without the colon).
/// </summary>
public sealed class CreditCardTransactionDetailWindow : DialogBase
{
    private static readonly string[] LeftCaptions =
    [
        "Billing Reference Number", "Approval Code", "Host Response", "Card Number", "Expiration Date", "Cardholder Name",
        "Card Type", "Invoice Number EDCROC In Case of Reward Transaction", "Batch Number EDC Batch Id In case of Reward Transaction",
        "Terminal ID", "Loyalty Points Awarded", "Remark", "Transaction Acquirer Name", "Merchant Id", "Retrieval Reference Number",
        "Card Entry Mode", "Print Card Holder Name On Receipt", "Merchant Name",
    ];

    private static readonly string[] RightCaptions =
    [
        "Merchnat Address", "Merchnat City", "Plutus Version", "Acquiring Bank Code", "Reward Redeemed Amount", "Reward Redeemed Point",
        "Reward Balance Amount", "Reward Balance Point", "Charge Slip Print Data In Tag Value Format", "RFU1 Coupon Code Loyalty Card Number",
        "Amount Processed Sucessfully By Plutus", "Print Dump Response", "Sattlement Summary", "Date Of Transaction", "Time Of Transaction",
        "Amount", "Type Of Transaction",
    ];

    public CreditCardTransactionDetailWindow(IReadOnlyDictionary<string, string>? values = null)
    {
        Title = "Credit Card Transaction Detail";
        SizeToContent = SizeToContent.Manual;
        ResizeMode = ResizeMode.NoResize;
        Width = 894;
        Height = 470;
        values ??= new Dictionary<string, string>();

        var columns = new Grid { Margin = new Thickness(8, 6, 8, 0) };
        columns.ColumnDefinitions.Add(new ColumnDefinition());
        columns.ColumnDefinitions.Add(new ColumnDefinition());
        var left = Column(LeftCaptions, values, 290);
        var right = Column(RightCaptions, values, 340);
        Grid.SetColumn(right, 1);
        columns.Children.Add(left);
        columns.Children.Add(right);

        var close = new Button { Content = "Close", MinWidth = 73, Height = 24, IsCancel = true, IsDefault = true, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 0, 8, 8) };
        close.SetResourceReference(StyleProperty, "DialogButton");
        close.Click += (_, _) => Close();

        var root = new DockPanel();
        DockPanel.SetDock(close, Dock.Bottom);
        root.Children.Add(close);
        root.Children.Add(columns);
        Content = root;
    }

    private static Grid Column(IReadOnlyList<string> captions, IReadOnlyDictionary<string, string> values, double captionWidth)
    {
        var grid = new Grid();
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(captionWidth) });
        grid.ColumnDefinitions.Add(new ColumnDefinition());
        for (var i = 0; i < captions.Count; i++)
        {
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(21.4) });
            var caption = new TextBlock { Text = captions[i] + " :", HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center };
            Grid.SetRow(caption, i);
            var value = new TextBlock
            {
                Text = values.TryGetValue(captions[i], out var v) ? v : "",
                Margin = new Thickness(8, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis,
            };
            Grid.SetRow(value, i);
            Grid.SetColumn(value, 1);
            grid.Children.Add(caption);
            grid.Children.Add(value);
        }
        return grid;
    }

    protected override void Accept() => Close();
}
