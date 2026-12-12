using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SmartPOSv1.Models;

namespace SmartPOSv1.Views;

public sealed record PriceChange(decimal Price, decimal Mrp, string Reason, bool Permanent);

/// <summary>
/// Change Price (F3). The new price can be typed directly, derived from a % increase/decrease,
/// or derived from a new base (pre-tax) price. Price may not exceed MRP.
/// </summary>
public partial class ChangePriceWindow : DialogBase
{
    private readonly InvoiceLine _line;
    private readonly decimal _taxFactor;
    private bool _syncing;

    private readonly decimal? _maxPrice;

    /// <param name="maxPrice">Highest price Change may accept (a sales return cannot refund above the sold price); null for no cap.</param>
    public ChangePriceWindow(InvoiceLine line, decimal? maxPrice = null)
    {
        InitializeComponent();
        _line = line;
        _maxPrice = maxPrice;
        _taxFactor = 1 + line.Product.TaxRate / 100m;

        CodeText.Text = line.Product.Code;
        NameText.Text = line.Product.Name;
        OldPriceText.Text = Format(line.UnitPrice);
        OldMrpText.Text = Format(line.Mrp);

        _syncing = true;
        PriceBox.Text = Format(line.UnitPrice);
        BasePriceBox.Text = Format(line.BasePrice);
        MrpBox.Text = Format(line.Mrp);
        _syncing = false;

        Loaded += (_, _) => { PriceBox.Focus(); PriceBox.SelectAll(); };
    }

    public PriceChange? Result { get; private set; }

    protected override void Accept()
    {
        if (!TryParseAmount(PriceBox.Text, out var price) || price <= 0)
        {
            ShowMessage("Enter a new price more than 0.", error: true);
            PriceBox.Focus();
            PriceBox.SelectAll();
            return;
        }
        if (!TryParseAmount(MrpBox.Text, out var mrp) || mrp <= 0)
        {
            ShowMessage("Enter an MRP more than 0.", error: true);
            MrpBox.Focus();
            MrpBox.SelectAll();
            return;
        }
        price = Math.Round(price, 2);
        mrp = Math.Round(mrp, 2);
        if (_maxPrice is { } max && price > max)
        {
            // HDPOS (Composite Sales Return, live 13/12/2026): Information box, the dialog stays open.
            MessageWindow.ShowInfo(this, "Information", "Item 'Price' cannot be more than selected Item 'Price'.");
            PriceBox.Focus();
            PriceBox.SelectAll();
            return;
        }
        if (price > mrp)
        {
            ShowMessage($"Price {Format(price)} is more than MRP {Format(mrp)}. Raise the MRP first.", error: true);
            MrpBox.Focus();
            MrpBox.SelectAll();
            return;
        }
        Result = new PriceChange(price, mrp, ReasonBox.Text.Trim(), PermanentCheck.IsChecked == true);
        DialogResult = true;
    }

    // ---- keep price, base price and percentage in step ----

    private void Percent_Changed(object sender, RoutedEventArgs e)
    {
        PercentBox.IsEnabled = true;
        PercentBox.Focus();
        PercentBox.SelectAll();
        ApplyPercent();
    }

    private void PercentBox_TextChanged(object sender, TextChangedEventArgs e) => ApplyPercent();

    private void ApplyPercent()
    {
        if (_syncing || !PercentBox.IsEnabled || !TryParseAmount(PercentBox.Text, out var pct)) return;
        var sign = DecreaseRadio.IsChecked == true ? -1 : 1;
        SetPrice(Math.Round(_line.UnitPrice * (1 + sign * pct / 100m), 2), updateBase: true);
    }

    private void BasePriceCheck_Changed(object sender, RoutedEventArgs e)
    {
        BasePriceBox.IsReadOnly = BasePriceCheck.IsChecked != true;
        if (!BasePriceBox.IsReadOnly) { BasePriceBox.Focus(); BasePriceBox.SelectAll(); }
    }

    private void BasePriceBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (_syncing || BasePriceBox.IsReadOnly || !TryParseAmount(BasePriceBox.Text, out var basePrice)) return;
        SetPrice(Math.Round(basePrice * _taxFactor, 2), updateBase: false);
    }

    private void PriceBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (!_syncing && TryParseAmount(PriceBox.Text, out var price))
            SetBase(Math.Round(price / _taxFactor, 2));
        Any_TextChanged(sender, e);
    }

    private void CopyPriceToMrp_Click(object sender, RoutedEventArgs e)
    {
        MrpBox.Text = PriceBox.Text;
        MrpBox.Focus();
        MrpBox.SelectAll();
    }

    private void SetPrice(decimal price, bool updateBase)
    {
        _syncing = true;
        PriceBox.Text = Format(price);
        if (updateBase) BasePriceBox.Text = Format(Math.Round(price / _taxFactor, 2));
        _syncing = false;
        Any_TextChanged(this, null);
    }

    private void SetBase(decimal basePrice)
    {
        _syncing = true;
        BasePriceBox.Text = Format(basePrice);
        _syncing = false;
    }

    /// <summary>Live hint: below cost or above MRP, before the user presses Change.</summary>
    private void Any_TextChanged(object sender, TextChangedEventArgs? e)
    {
        if (MessageText is null || MrpBox is null) return;
        if (!TryParseAmount(PriceBox.Text, out var price) || !TryParseAmount(MrpBox.Text, out var mrp))
        {
            ShowMessage("", error: false);
            return;
        }
        if (price > mrp)
            ShowMessage($"New price is more than MRP {Format(mrp)}.", error: true);
        else if (price < _line.Product.Cost)
            ShowMessage($"Below purchase price {Format(_line.Product.Cost)}.", error: true);
        else
            ShowMessage(price == _line.UnitPrice ? "" : $"Margin {Format(price - _line.Product.Cost)} per {_line.Product.Unit}.", error: false);
    }

    private void ShowMessage(string text, bool error)
    {
        MessageText.Text = text;
        MessageText.Foreground = error ? (Brush)FindResource("ErrorBrush") : (Brush)FindResource("GoodBrush");
    }
}
