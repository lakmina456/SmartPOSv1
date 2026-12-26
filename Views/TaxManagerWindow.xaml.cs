using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>
/// Tax Manager (07_Items/0056). A picker for the item form's tax boxes, or the Set-Up list of taxes.
/// Add Tax makes a single-rate tax; Add Tax Structure joins existing taxes (GST@5 = CGST@2.5 + SGST@2.5).
/// A tax used by an item keeps its name and percent: only In State can change, and it cannot be deleted.
/// </summary>
public partial class TaxManagerWindow : DialogBase
{
    private readonly StoreData _store;
    private readonly ProductCatalog _catalog;
    private readonly bool _isPicker;
    private readonly bool _forInvoice;
    private readonly AutoGrid _auto;

    /// <summary>Sized to their content; the first and last share the free room (0056).</summary>
    private static readonly AutoColumn[] Columns =
        [new("Tax Name", "Name", Fill: true), new("Tax Percent", "PercentText"), new("Is Tax Structure", "IsStructureText"), new("In State", "InState", Fill: true)];

    public TaxManagerWindow(StoreData store, bool isPicker, string? current = null, string? applyTo = null)
    {
        InitializeComponent();
        _auto = new AutoGrid(TaxGrid);
        _store = store;
        _catalog = store.Catalog;
        Access.HideDenied(this, store);
        _isPicker = isPicker;
        _forInvoice = applyTo is not null;
        if (applyTo is not null)
        {
            Title = applyTo == "GRN" ? "Purchase Tax Manager" : "Invoice Tax Manager";
            ApplyAllButton.Content = $"Apply To Complete {applyTo}";
            RemoveTaxBox.Visibility = InvoiceButtons.Visibility = Visibility.Visible;
            OkButton.Visibility = Visibility.Collapsed;
        }
        if (!isPicker)
        {
            OkButton.Visibility = Visibility.Collapsed;
            CancelButton.Content = "Close";
        }
        Reload(current);
        Loaded += (_, _) => FocusGrid(TaxGrid);
    }

    public TaxDefinition? SelectedTax => TaxGrid.SelectedItem as TaxDefinition;

    /// <summary>Invoice / Purchase Tax Manager: the tax to put on the bill or GRN (Exempt with Remove Tax) and whether on every line.</summary>
    public (TaxDefinition Tax, bool WholeInvoice)? InvoiceChoice { get; private set; }

    private void ApplySelected_Click(object sender, RoutedEventArgs e) => Apply(wholeInvoice: false);

    private void ApplyAll_Click(object sender, RoutedEventArgs e) => Apply(wholeInvoice: true);

    private void Apply(bool wholeInvoice)
    {
        var tax = RemoveTaxBox.IsChecked == true
            ? TaxCatalog.Find("Exempt") ?? new TaxDefinition("Exempt", 0, false, 1, [])
            : SelectedTax;
        if (tax is null) return;
        InvoiceChoice = (tax, wholeInvoice);
        DialogResult = true;
    }

    protected override void Accept()
    {
        if (_forInvoice) { Apply(wholeInvoice: false); return; }
        if (!_isPicker) { DialogResult = true; return; }
        if (SelectedTax is not null) DialogResult = true;
    }

    private void Reload(string? select = null)
    {
        var q = SearchBox.Text.Trim();
        // The reference picker does not list Exempt; an empty tax box means Exempt in the item form.
        var rows = TaxCatalog.All
            .Where(t => (!_isPicker || t.Name != "Exempt") && (q.Length == 0 || t.Name.Contains(q, StringComparison.OrdinalIgnoreCase)))
            .ToList();
        _auto.Show(Columns, rows, null);
        TaxGrid.SelectedItem = rows.FirstOrDefault(t => select is not null && t.Name.Equals(select.Trim(), StringComparison.OrdinalIgnoreCase))
                               ?? rows.FirstOrDefault();
        EditTile.IsEnabled = ViewTile.IsEnabled = DeleteTile.IsEnabled = OkButton.IsEnabled = rows.Count > 0;
    }

    private bool IsUsed(TaxDefinition tax) =>
        _catalog.AllForManager().Any(p => p.SalesTaxName == tax.Name || p.PurchaseTaxName == tax.Name) ||
        TaxCatalog.All.Any(t => t.Parts.Contains(tax.Name));

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        if (!Access.Allows(this, _store, "Tax - Add")) return;
        var form = new FieldFormWindow("Add Tax",
        [
            new("Tax Name", "", required: true),
            new("Tax Percent", "0", FieldKind.Number, required: true),
            new("In State", "1", FieldKind.Number),
        ], validate: f => TaxCatalog.Find(f[0].Value) is not null ? $"A tax named {f[0].Value} already exists."
                        : f[1].Number < 0 || f[1].Number > 100 ? "Tax Percent must be between 0 and 100." : null) { Owner = this };
        if (form.ShowDialog() != true) return;
        var f = form.Fields;
        TaxCatalog.Add(new TaxDefinition(f[0].Value, f[1].Number, false, (int)f[2].Number, []));
        _catalog.PersistMasters();
        Reload(f[0].Value);
    }

    private void AddStructure_Click(object sender, RoutedEventArgs e)
    {
        if (!Access.Allows(this, _store, "Tax - Add")) return;
        var form = new FieldFormWindow("Add Tax Structure",
        [
            new("Tax Name", "", required: true),
            new("Taxes (comma separated)", "", required: true),
            new("In State", "1", FieldKind.Number),
        ], validate: f =>
        {
            if (TaxCatalog.Find(f[0].Value) is not null) return $"A tax named {f[0].Value} already exists.";
            var parts = SplitParts(f[1].Value);
            if (parts.Count < 2) return "A tax structure joins two or more taxes.";
            var missing = parts.FirstOrDefault(p => TaxCatalog.Find(p) is not { IsStructure: false });
            return missing is null ? null : $"\"{missing}\" is not a single-rate tax in the Tax Manager.";
        }) { Owner = this };
        if (form.ShowDialog() != true) return;
        var f = form.Fields;
        var parts = SplitParts(f[1].Value).Select(p => TaxCatalog.Find(p)!).ToList();
        TaxCatalog.Add(new TaxDefinition(f[0].Value, parts.Sum(p => p.Percent), true, (int)f[2].Number, parts.Select(p => p.Name).ToList()));
        _catalog.PersistMasters();
        Reload(f[0].Value);
    }

    private static List<string> SplitParts(string text) =>
        text.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();

    private void Edit_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedTax is not { } tax || !Access.Allows(this, _store, "Tax - Edit")) return;
        var used = IsUsed(tax);
        var form = new FieldFormWindow("Edit Tax",
        [
            new("Tax Name", tax.Name, required: true),
            new("Tax Percent", tax.Percent.ToString("0.##", CultureInfo.CurrentCulture), FieldKind.Number, required: true),
            new("In State", tax.InState.ToString(CultureInfo.CurrentCulture), FieldKind.Number),
        ], validate: f =>
        {
            if (used && (f[0].Value != tax.Name || f[1].Number != tax.Percent))
                return $"{tax.Name} is used by items or a tax structure, so only In State can change.";
            if (tax.IsStructure && f[1].Number != tax.Percent) return "The percent of a tax structure is the sum of its taxes.";
            if (!f[0].Value.Equals(tax.Name, StringComparison.OrdinalIgnoreCase) && TaxCatalog.Find(f[0].Value) is not null)
                return $"A tax named {f[0].Value} already exists.";
            return null;
        }) { Owner = this };
        if (form.ShowDialog() != true) return;
        var fields = form.Fields;
        TaxCatalog.Replace(tax, tax with { Name = fields[0].Value, Percent = fields[1].Number, InState = (int)fields[2].Number });
        _catalog.PersistMasters();
        Reload(fields[0].Value);
    }

    private void View_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedTax is not { } tax) return;
        new FieldFormWindow("View Tax",
        [
            new("Tax Name", tax.Name),
            new("Tax Percent", tax.Percent.ToString("0.##", CultureInfo.CurrentCulture), FieldKind.Number),
            new("Is Tax Structure", tax.IsStructure.ToString(), FieldKind.Check),
            new("Taxes", string.Join(", ", tax.Parts)),
            new("In State", tax.InState.ToString(CultureInfo.CurrentCulture), FieldKind.Number),
        ], readOnly: true) { Owner = this }.ShowDialog();
    }

    private void Structure_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedTax is not { } tax) return;
        MessageWindow.ShowInfo(this, "Tax Structure Detail", tax.IsStructure
            ? $"{tax.Name} = {string.Join(" + ", tax.Parts)} ({tax.Percent:0.##}%)"
            : $"{tax.Name} is a single-rate tax of {tax.Percent:0.##}%.");
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedTax is not { } tax || !Access.Allows(this, _store, "Tax - Delete")) return;
        if (!MessageWindow.Confirm(this, "Delete Tax", $"Delete tax {tax.Name}?")) return;
        try
        {
            TaxCatalog.Remove(tax, _catalog.AllForManager());
            _catalog.PersistMasters();
            Reload();
        }
        catch (InvalidOperationException ex)
        {
            MessageWindow.ShowWarning(this, "Delete Tax", ex.Message);
        }
    }

    private void Search_Click(object sender, RoutedEventArgs e) => Reload();

    private void ClearSearch_Click(object sender, RoutedEventArgs e)
    {
        SearchBox.Text = "";
        Reload();
    }

    /// <summary>The list holds only matches, so the next match is the next row.</summary>
    private void Next_Click(object sender, RoutedEventArgs e)
    {
        if (TaxGrid.Items.Count == 0) return;
        TaxGrid.SelectedIndex = (TaxGrid.SelectedIndex + 1) % TaxGrid.Items.Count;
        TaxGrid.ScrollIntoView(TaxGrid.SelectedItem);
    }

    private void SearchBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        e.Handled = true;
        Reload();
    }

    private void TaxGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (_isPicker) Accept();
        else View_Click(sender, e);
    }

    private void TaxGrid_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter) { e.Handled = true; Accept(); }
        else if (e.Key == Key.Insert) { e.Handled = true; Add_Click(sender, e); }
        else if (e.Key == Key.Delete) { e.Handled = true; Delete_Click(sender, e); }
    }

    private void Help_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(this, "Shortcut keys", "Insert : Add Tax\nEnter / F8 : OK\nDelete : Delete Tax\nEsc : Cancel");

    private void NotBuilt_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(this, Title, $"{(sender as Button)?.ToolTip} is not built yet.");
}
