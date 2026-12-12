using System.Windows;
using System.Windows.Input;
using SmartPOSv1.Models;

namespace SmartPOSv1.Views;

/// <summary>
/// Select Item With Batch (05_Test_Sale_Workflow/0026): picks which batch of a batch-tracked item goes on the bill.
/// By default batches with no stock are hidden and expired batches are shown (the reference's check boxes start unticked).
/// </summary>
public partial class BatchPickerWindow : DialogBase
{
    private readonly IReadOnlyList<ProductBatch> _batches;

    public BatchPickerWindow(Product product, IReadOnlyList<ProductBatch> batches)
    {
        InitializeComponent();
        _batches = batches;
        NameText.Text = product.Name;
        BarcodeText.Text = product.Barcode;
        PriceText.Text = Format(product.Price);
        MrpText.Text = Format(product.Mrp);
        Loaded += (_, _) =>
        {
            Refresh();
            FocusGrid(BatchGrid);
        };
    }

    public ProductBatch? Picked { get; private set; }

    protected override void Accept()
    {
        if (BatchGrid.SelectedItem is not ProductBatch batch)
        {
            MessageWindow.ShowInfo(this, "Select Item With Batch", "There is no batch to pick. Tick Show Batches With Zero Stock to see empty batches.");
            return;
        }
        if (batch.IsExpired &&
            !MessageWindow.Confirm(this, "Select Item With Batch", $"Batch {batch.BatchNo} expired on {batch.ExpiryDate:dd/MM/yyyy}. Do you want to sell from it?"))
            return;
        Picked = batch;
        DialogResult = true;
    }

    private void Refresh()
    {
        IEnumerable<ProductBatch> rows = _batches;
        if (ZeroStockCheck.IsChecked != true) rows = rows.Where(b => b.Stock > 0);
        if (HideExpiredCheck.IsChecked == true) rows = rows.Where(b => !b.IsExpired);
        var list = rows.OrderBy(b => b.ExpiryDate ?? DateTime.MaxValue).ToList();
        BatchGrid.ItemsSource = list;
        BatchGrid.SelectedItem = list.FirstOrDefault(b => !b.IsExpired) ?? list.FirstOrDefault();
    }

    private void Filter_Changed(object sender, RoutedEventArgs e) => Refresh();

    private void PurchasePrice_Click(object sender, RoutedEventArgs e) =>
        PurchaseColumn.Visibility = PurchasePriceCheck.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;

    private void AddBatch_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(this, "Select Item With Batch", "Adding a new batch is not built yet.");

    private void BatchGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e) => Accept();

    private void BatchGrid_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        Accept();
        e.Handled = true;
    }
}
