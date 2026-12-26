using System.Windows;
using System.Windows.Controls;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>
/// Bulk Edit (07_Items/0059), and Assign Price (the same window with only Pricing open). Every field is off until its
/// check box is ticked. "Apply to selected Item" changes the item selected in the Item Manager; "Apply to all with
/// search condition" changes every item the Item Manager now lists. An item the change would make invalid (for
/// example a sales price above the MRP) is left as it was and named afterwards.
/// </summary>
public partial class BulkEditWindow : DialogBase
{
    private readonly SetUpContext _context;
    private readonly Product? _selected;
    private readonly IReadOnlyList<Product> _matches;
    private readonly CheckBox[] _apply;
    private readonly CheckBox[] _value;
    private readonly ItemFlags[] _flags =
    [
        ItemFlags.IsActive, ItemFlags.NotForSale, ItemFlags.IsPurchased, ItemFlags.PrintBarcodeSticker,
        ItemFlags.HasLabel, ItemFlags.IsSortable, ItemFlags.EshopWhenOutOfStock,
    ];

    public BulkEditWindow(SetUpContext context, Product? selected, IReadOnlyList<Product> matches, bool pricingOnly)
    {
        InitializeComponent();
        _context = context;
        _selected = selected;
        _matches = matches;
        _apply = [Apply0, Apply1, Apply2, Apply3, Apply4, Apply5, Apply6];
        _value = [Value0, Value1, Value2, Value3, Value4, Value5, Value6];

        if (pricingOnly)
        {
            Title = "Assign Price";
            foreach (UIElement child in Form.Children)
                if (child is Control control && !IsPricing(control) &&
                    !ReferenceEquals(control, ApplySelectedButton) && !ReferenceEquals(control, ApplyAllButton) && !ReferenceEquals(control, CancelButton))
                    control.IsEnabled = false;
        }
        ApplySelectedButton.IsEnabled = selected is not null;
        ApplyAllButton.IsEnabled = matches.Count > 0;
        ApplyAllButton.ToolTip = $"{matches.Count} item(s) match the Item Manager's search and filters.";
        IncreaseRadio.IsChecked = true;
    }

    /// <summary>How many items were changed.</summary>
    public int ChangedCount { get; private set; }

    private bool IsPricing(Control c) =>
        c == LastPurchaseApply || c == LastPurchaseBox || c == BeforeTaxApply || c == BeforeTaxBox || c == MrpApply || c == MrpBox ||
        c == IncreaseRadio || c == DecreaseRadio;

    private ProductCatalog Catalog => _context.Catalog;

    protected override void Accept()
    {
        if (_selected is not null) ApplyTo([_selected]);
    }

    private void ApplySelected_Click(object sender, RoutedEventArgs e) => Accept();

    private void ApplyAll_Click(object sender, RoutedEventArgs e)
    {
        if (_matches.Count == 0) return;
        if (!MessageWindow.Confirm(this, Title, $"Apply these changes to all {_matches.Count} item(s) that match the search condition?")) return;
        ApplyTo(_matches);
    }

    // ================= Field states =================

    private void Apply_Click(object sender, RoutedEventArgs e) { }

    /// <summary>Append / Replace (/ Prepend) behave like option buttons that can all be off.</summary>
    private void Mode_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not CheckBox { IsChecked: true } box) return;
        CheckBox[][] groups =
        [
            [KeywordsAppend, KeywordsReplace],
            [AccessoriesAppend, AccessoriesReplace],
            [DescriptionAppend, DescriptionReplace, DescriptionPrepend],
        ];
        foreach (var group in groups)
            if (group.Contains(box))
                foreach (var other in group)
                    if (!ReferenceEquals(other, box)) other.IsChecked = false;
    }

    private void Online_Click(object sender, RoutedEventArgs e)
    {
        if (ReferenceEquals(sender, OnlyOnlineCheck) && OnlyOnlineCheck.IsChecked == true) NotOnlineCheck.IsChecked = false;
        if (ReferenceEquals(sender, NotOnlineCheck) && NotOnlineCheck.IsChecked == true) OnlyOnlineCheck.IsChecked = false;
    }

    private void Pricing_Click(object sender, RoutedEventArgs e)
    {
        LastPurchaseBox.IsEnabled = LastPurchaseApply.IsChecked == true;
        BeforeTaxBox.IsEnabled = BeforeTaxApply.IsChecked == true;
        MrpBox.IsEnabled = MrpApply.IsChecked == true;
        if (sender is CheckBox { IsChecked: true } box)
        {
            var target = box == LastPurchaseApply ? LastPurchaseBox : box == BeforeTaxApply ? BeforeTaxBox : MrpBox;
            target.Focus();
            target.SelectAll();
        }
    }

    // ================= Pickers =================

    private void Category_Click(object sender, RoutedEventArgs e)
    {
        var picker = new CategoryManagerWindow(_context.Store, isPicker: true, CategoryBox.Text) { Owner = this };
        if (picker.ShowDialog() != true || picker.SelectedCategory is not { } c) return;
        CategoryBox.Text = c.Name;
        CategoryApply.IsChecked = true;
    }

    private void Supplier_Click(object sender, RoutedEventArgs e)
    {
        var picker = new SupplierManagerWindow(_context.Store, isPicker: true, SupplierBox.Text) { Owner = this };
        if (picker.ShowDialog() != true || picker.SelectedSupplier is not { } s) return;
        SupplierBox.Text = s.Name;
        SupplierApply.IsChecked = true;
    }

    private void PurchaseUnit_Click(object sender, RoutedEventArgs e) => PickUnit(PurchaseUnitBox, PurchaseUnitApply);

    private void SalesUnit_Click(object sender, RoutedEventArgs e) => PickUnit(SalesUnitBox, SalesUnitApply);

    private void PickUnit(TextBox target, CheckBox apply)
    {
        var picker = new PickerWindow("Measuring Unit Manager",
            [new ReportColumn("Name", "Name", 110), new ReportColumn("Description", "Description", 190),
             new ReportColumn("Decimal Places", "DecimalPlaces", 100, true)],
            Catalog.Units.ToList(), o => ((MeasuringUnit)o).Name, target.Text) { Owner = this };
        if (picker.ShowDialog() != true || picker.SelectedName is not { } name) return;
        target.Text = name;
        apply.IsChecked = true;
    }

    private void PurchaseTax_Click(object sender, RoutedEventArgs e) => PickTax(PurchaseTaxBox, PurchaseTaxApply);

    private void SalesTax_Click(object sender, RoutedEventArgs e) => PickTax(SalesTaxBox, SalesTaxApply);

    private void PickTax(TextBox target, CheckBox apply)
    {
        var picker = new TaxManagerWindow(_context.Store, isPicker: true, target.Text) { Owner = this };
        if (picker.ShowDialog() != true || picker.SelectedTax is not { } tax) return;
        target.Text = tax.Name;
        apply.IsChecked = true;
    }

    private void Brand_Click(object sender, RoutedEventArgs e) => PickName(BrandBox, BrandApply, "Brand", Catalog.Brands());

    private void Type_Click(object sender, RoutedEventArgs e) => PickName(TypeBox, TypeApply, "Type", Catalog.ItemTypes());

    private void PickName(TextBox target, CheckBox apply, string field, IReadOnlyList<string> names)
    {
        var picker = new PickerWindow($"Select {field}", [new ReportColumn(field, "Name", 260)],
            names.Select(n => new NameRow(n)).ToList(), o => ((NameRow)o).Name, target.Text) { Owner = this };
        if (picker.ShowDialog() != true || picker.SelectedName is not { } name) return;
        target.Text = name;
        apply.IsChecked = true;
    }

    // ================= Applying =================

    private static bool On(CheckBox box) => box.IsChecked == true;

    /// <summary>Reads and checks the form, then changes the items. Returns without closing when something is wrong.</summary>
    private void ApplyTo(IReadOnlyList<Product> items)
    {
        if (Read() is not { } edit) return;
        if (!edit.Any)
        {
            MessageWindow.ShowWarning(this, Title, "Tick at least one field to change.");
            return;
        }

        var changed = 0;
        var skipped = new List<string>();
        foreach (var original in items)
        {
            var current = Catalog.FindByCode(original.Code) ?? original;
            var updated = edit.ApplyTo(current);
            if (Catalog.Validate(updated, current) is { } error)
            {
                skipped.Add($"{current.Name}: {error}");
                continue;
            }
            if (updated == current) continue;
            Catalog.Replace(current, updated);
            changed++;
        }
        ChangedCount = changed;
        if (skipped.Count > 0)
            MessageWindow.ShowWarning(this, Title,
                $"{changed} item(s) changed. {skipped.Count} item(s) were left as they were:\n" + string.Join("\n", skipped.Take(10)) +
                (skipped.Count > 10 ? $"\n... and {skipped.Count - 10} more." : ""));
        DialogResult = true;
    }

    private BulkEdit? Read()
    {
        var edit = new BulkEdit();
        for (var i = 0; i < _apply.Length; i++)
            if (On(_apply[i])) edit.Flags.Add((_flags[i], On(_value[i])));
        if (On(ApplyOnline))
        {
            edit.Flags.Add((ItemFlags.OnlyOnline, On(OnlyOnlineCheck)));
            edit.Flags.Add((ItemFlags.NotOnline, On(NotOnlineCheck)));
        }
        if (On(ApplyHsn)) edit.Hsn = HsnBox.Text.Trim();

        if (On(CategoryApply))
        {
            var category = Catalog.ItemCategories.FirstOrDefault(c => c.Name.Equals(CategoryBox.Text.Trim(), StringComparison.OrdinalIgnoreCase));
            if (category is null) return Fail($"Category \"{CategoryBox.Text.Trim()}\" is not in the Category Manager.", CategoryBox);
            edit.Category = category.Name;
        }
        if (On(SupplierApply))
        {
            var name = SupplierBox.Text.Trim();
            var supplier = _context.Store.Suppliers.FirstOrDefault(s => s.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (name.Length > 0 && supplier is null) return Fail($"Supplier \"{name}\" is not in Supplier Management.", SupplierBox);
            edit.Supplier = supplier?.Name ?? "";
        }
        edit.Keywords = Mode(KeywordsAppend, KeywordsReplace, null, KeywordsBox.Text);
        edit.Accessories = Mode(AccessoriesAppend, AccessoriesReplace, null, AccessoriesBox.Text);
        edit.Description = Mode(DescriptionAppend, DescriptionReplace, DescriptionPrepend, DescriptionBox.Text);

        if (On(PurchaseUnitApply)) edit.PurchaseUnit = Unit(PurchaseUnitBox) ?? (string?)null;
        if (On(PurchaseUnitApply) && edit.PurchaseUnit is null) return Fail($"\"{PurchaseUnitBox.Text.Trim()}\" is not a measuring unit.", PurchaseUnitBox);
        if (On(SalesUnitApply)) edit.SalesUnit = Unit(SalesUnitBox);
        if (On(SalesUnitApply) && edit.SalesUnit is null) return Fail($"\"{SalesUnitBox.Text.Trim()}\" is not a measuring unit.", SalesUnitBox);
        if (On(UnitsPerApply))
        {
            if (!TryParseAmount(UnitsPerBox.Text, out var per) || per <= 0) return Fail("Enter how many sales units make 1 purchase unit (more than 0).", UnitsPerBox);
            edit.UnitsPer = per;
        }
        if (On(PurchaseTaxApply))
        {
            if (TaxCatalog.Find(PurchaseTaxBox.Text.Trim().Length == 0 ? "Exempt" : PurchaseTaxBox.Text) is not { } tax)
                return Fail($"Tax \"{PurchaseTaxBox.Text.Trim()}\" is not in the Tax Manager.", PurchaseTaxBox);
            edit.PurchaseTax = tax;
        }
        if (On(SalesTaxApply))
        {
            if (TaxCatalog.Find(SalesTaxBox.Text.Trim().Length == 0 ? "Exempt" : SalesTaxBox.Text) is not { } tax)
                return Fail($"Tax \"{SalesTaxBox.Text.Trim()}\" is not in the Tax Manager.", SalesTaxBox);
            edit.SalesTax = tax;
        }

        var sign = DecreaseRadio.IsChecked == true ? -1m : 1m;
        foreach (var (apply, box, set) in new (CheckBox, TextBox, Action<decimal>)[]
                 {
                     (LastPurchaseApply, LastPurchaseBox, v => edit.LastPurchasePercent = v),
                     (BeforeTaxApply, BeforeTaxBox, v => edit.BeforeTaxPercent = v),
                     (MrpApply, MrpBox, v => edit.MrpPercent = v),
                 })
        {
            if (!On(apply)) continue;
            if (!TryParseAmount(box.Text, out var percent) || percent < 0 || (sign < 0 && percent >= 100))
                return Fail(sign < 0 ? "Enter a percentage from 0 to less than 100." : "Enter a percentage of 0 or more.", box);
            set(sign * percent);
        }

        if (On(BrandApply)) edit.Brand = BrandBox.Text.Trim();
        if (On(TypeApply)) edit.Type = TypeBox.Text.Trim();
        return edit;
    }

    private string? Unit(TextBox box) =>
        Catalog.Units.FirstOrDefault(u => u.Name.Equals(box.Text.Trim(), StringComparison.OrdinalIgnoreCase))?.Name;

    private static (TextMode Mode, string Text)? Mode(CheckBox append, CheckBox replace, CheckBox? prepend, string text) =>
        On(append) ? (TextMode.Append, text.Trim()) :
        On(replace) ? (TextMode.Replace, text.Trim()) :
        prepend is not null && On(prepend) ? (TextMode.Prepend, text.Trim()) : null;

    private BulkEdit? Fail(string message, TextBox focus)
    {
        MessageWindow.ShowWarning(this, Title, message);
        focus.Focus();
        focus.SelectAll();
        return null;
    }
}

internal enum TextMode { Append, Replace, Prepend }

/// <summary>The changes read from the Bulk Edit form; null / empty means "leave as it is".</summary>
internal sealed class BulkEdit
{
    public List<(ItemFlags Flag, bool On)> Flags { get; } = [];
    public string? Hsn { get; set; }
    public string? Category { get; set; }
    public string? Supplier { get; set; }
    public (TextMode Mode, string Text)? Keywords { get; set; }
    public (TextMode Mode, string Text)? Accessories { get; set; }
    public (TextMode Mode, string Text)? Description { get; set; }
    public string? PurchaseUnit { get; set; }
    public string? SalesUnit { get; set; }
    public decimal? UnitsPer { get; set; }
    public TaxDefinition? PurchaseTax { get; set; }
    public TaxDefinition? SalesTax { get; set; }
    public decimal? LastPurchasePercent { get; set; }
    public decimal? BeforeTaxPercent { get; set; }
    public decimal? MrpPercent { get; set; }
    public string? Brand { get; set; }
    public string? Type { get; set; }

    public bool Any => Flags.Count > 0 || Hsn is not null || Category is not null || Supplier is not null || Keywords is not null ||
                       Accessories is not null || Description is not null || PurchaseUnit is not null || SalesUnit is not null ||
                       UnitsPer is not null || PurchaseTax is not null || SalesTax is not null || LastPurchasePercent is not null ||
                       BeforeTaxPercent is not null || MrpPercent is not null || Brand is not null || Type is not null;

    private static string Combine(string current, (TextMode Mode, string Text)? change, string separator) => change switch
    {
        null => current,
        { Mode: TextMode.Replace } c => c.Text,
        { Mode: TextMode.Append } c => current.Length == 0 ? c.Text : c.Text.Length == 0 ? current : current + separator + c.Text,
        { Mode: TextMode.Prepend } c => current.Length == 0 ? c.Text : c.Text.Length == 0 ? current : c.Text + separator + current,
        _ => current,
    };

    private static decimal Percent(decimal value, decimal? percent) =>
        percent is { } p ? Math.Round(value * (1 + p / 100m), 2, MidpointRounding.AwayFromZero) : value;

    private static string? LabelOf(TaxDefinition tax) => TaxCatalog.NameOf(tax.Percent) == tax.Name ? null : tax.Name;

    public Product ApplyTo(Product p)
    {
        var flags = p.Flags;
        foreach (var (flag, on) in Flags) flags = on ? flags | flag : flags & ~flag;

        var item = p with
        {
            Flags = flags,
            Hsn = Hsn ?? p.Hsn,
            Category = Category ?? p.Category,
            PreferredSupplier = Supplier ?? p.PreferredSupplier,
            Keywords = Combine(p.Keywords, Keywords, ", "),
            AccessoriesKeywords = Combine(p.AccessoriesKeywords, Accessories, ", "),
            Description = Combine(p.Description, Description, " "),
            PurchaseUnit = PurchaseUnit ?? p.PurchaseUnit,
            Unit = SalesUnit ?? p.Unit,
            SalesUnitsPerPurchaseUnit = UnitsPer ?? p.SalesUnitsPerPurchaseUnit,
            Brand = Brand ?? p.Brand,
            ItemType = Type ?? p.ItemType,
        };
        if (PurchaseTax is { } purchaseTax) item = item with { PurchaseTaxRate = purchaseTax.Percent, PurchaseTaxLabel = LabelOf(purchaseTax) };
        if (SalesTax is { } salesTax) item = item with { TaxRate = salesTax.Percent, SalesTaxLabel = LabelOf(salesTax) };

        if (LastPurchasePercent is not null)
        {
            var purchase = Percent(item.LastPurchasePrice, LastPurchasePercent);
            item = item with { LastPurchasePrice = purchase, Cost = purchase };
        }
        if (BeforeTaxPercent is not null)
        {
            // The percentage moves the price before tax; the stored sales price keeps tax in or out as the item says.
            var before = Percent(item.PriceBeforeTax, BeforeTaxPercent);
            var price = item.PriceIncludesTax ? Math.Round(before * (1 + item.TaxRate / 100m), 2, MidpointRounding.AwayFromZero) : before;
            item = item with { Price = price };
        }
        if (MrpPercent is not null) item = item with { Mrp = Percent(item.Mrp, MrpPercent) };
        return item;
    }
}
