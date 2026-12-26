using System.Windows;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>Missing Sales Invoice Numbers (tutorial D045): the gaps in one prefix's series within a date range.</summary>
public partial class MissingNumbersWindow : DialogBase
{
    public sealed record Gap(string Prefix, int Number, string Document);

    private readonly StoreData _store;

    public MissingNumbersWindow(StoreData store, string prefix)
    {
        InitializeComponent();
        _store = store;
        // "SP-I00012" belongs to the prefix "SP-I".
        var current = $"{prefix}-{store.Settings.InvoiceLetters}";
        var prefixes = store.Invoices.Select(i => i.Number.TrimEnd("0123456789".ToCharArray()))
            .Where(p => p.Length > 0).Append(current)
            .Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(p => p, StringComparer.OrdinalIgnoreCase).ToList();
        PrefixBox.ItemsSource = prefixes;
        PrefixBox.SelectedItem = prefixes.First(p => p.Equals(current, StringComparison.OrdinalIgnoreCase));
        ToDate.SelectedDate = DateTime.Today;
        FromDate.SelectedDate = DateTime.Today.AddYears(-1);
    }

    protected override void Accept() => Load();

    private void Load_Click(object sender, RoutedEventArgs e) => Load();

    private void Load()
    {
        if (PrefixBox.SelectedItem is not string prefix) return;
        var missing = _store.MissingInvoiceNumbers(prefix, FromDate.SelectedDate, ToDate.SelectedDate);
        NumberGrid.ItemsSource = missing.Select(n => new Gap(prefix, int.Parse(n[prefix.Length..]), n)).ToList();
    }
}
