using System.Windows.Input;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>Item Additional Price Manager (tutorials D131, D446): which of an item's prices goes on the bill.</summary>
public partial class PriceChoiceWindow : DialogBase
{
    public PriceChoiceWindow(Product product, IReadOnlyList<ItemPrice> prices)
    {
        InitializeComponent();
        NameText.Text = product.Name;
        BarcodeText.Text = product.Barcode;
        PriceText.Text = Format(product.Price);
        MrpText.Text = Format(product.Mrp);
        PriceGrid.ItemsSource = prices;
        PriceGrid.SelectedIndex = 0;
        Loaded += (_, _) => FocusGrid(PriceGrid);
    }

    public ItemPrice? Picked { get; private set; }

    protected override void Accept()
    {
        if (PriceGrid.SelectedItem is not ItemPrice price) return;
        Picked = price;
        DialogResult = true;
    }

    private void PriceGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e) => Accept();

    private void PriceGrid_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        Accept();
        e.Handled = true;
    }
}
