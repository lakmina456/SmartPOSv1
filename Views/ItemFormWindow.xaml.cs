using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

public enum ItemFormMode { Add, Edit, View }

/// <summary>
/// Add New Item / Edit Item / View Item (07_Items/0054, 0057). Create (F8) saves and closes, Create &amp; Continue (F7)
/// saves and empties the form for the next item, Create &amp; Clone (F6) saves and keeps the values for a similar item
/// (new barcode, name selected). A created item is sellable at once. The "..." buttons open the Category Manager,
/// the Tax Manager, the measuring unit list, Supplier Management and the brand / type lists.
/// </summary>
public partial class ItemFormWindow : DialogBase
{
    private readonly SetUpContext _context;
    private readonly Product? _original;
    private readonly ItemFormMode _mode;
    private readonly Dictionary<ItemFlags, CheckBox> _flagBoxes;
    private decimal _openingStock;
    private ItemBom _bom = ItemBom.Empty;
    private bool _bomChanged;
    private string? _pictureFile;
    private bool _hasPicture;
    private bool _ownBarcode;
    private bool _groupNameTyped;
    private string _groupName = "";
    private string _description = "";
    private string _websiteDescription = "";

    /// <summary>Barcode scanned on billing that matched no item (Add mode): the form opens with it instead of the next code.</summary>
    private readonly string? _presetBarcode;

    public ItemFormWindow(SetUpContext context, Product? item, ItemFormMode mode, string? presetBarcode = null)
    {
        InitializeComponent();
        _context = context;
        _presetBarcode = presetBarcode;
        _original = item;
        _mode = mode;
        _flagBoxes = new()
        {
            [ItemFlags.IsActive] = ActiveCheck, [ItemFlags.NotForSale] = NotForSaleCheck, [ItemFlags.IsPurchased] = PurchasedCheck,
            [ItemFlags.IsServiceItem] = ServiceCheck, [ItemFlags.HasBom] = BomCheck, [ItemFlags.IsAutoMake] = AutoMakeCheck,
            [ItemFlags.IsAutoBreak] = AutoBreakCheck, [ItemFlags.IsSortable] = SortableCheck, [ItemFlags.HasManualBatch] = ManualBatchCheck,
            [ItemFlags.HasAutoBatch] = AutoBatchCheck, [ItemFlags.IsGiftCard] = GiftCardCheck, [ItemFlags.CreateTimeToken] = TimeTokenCheck,
            [ItemFlags.HasLabel] = LabelCheck, [ItemFlags.PrintBarcodeSticker] = StickerCheck, [ItemFlags.MeasuredAtSale] = MeasuredCheck,
            [ItemFlags.UseMeasuringDenomination] = DenominationCheck, [ItemFlags.WeighingScale] = ScaleCheck, [ItemFlags.IsKit] = KitCheck,
            [ItemFlags.OnlyOnline] = OnlyOnlineCheck, [ItemFlags.NotOnline] = NotOnlineCheck, [ItemFlags.EshopWhenOutOfStock] = EshopStockCheck,
            [ItemFlags.HasVariant] = VariantCheck,
        };

        // Ticking HasBOM turns the caption into the BOM button (D320 step 4).
        var bomButton = new Button { Content = "BOM", Width = 40, Height = 19, Padding = new Thickness(0) };
        bomButton.MinWidth = 0;
        bomButton.Margin = new Thickness(0, -3, 0, -3);
        bomButton.SetResourceReference(StyleProperty, "PlainButton");
        bomButton.Click += Bom_Click;
        BomCheck.Checked += (_, _) => BomCheck.Content = bomButton;
        BomCheck.Unchecked += (_, _) => BomCheck.Content = "HasBOM";

        Load(item);
        switch (mode)
        {
            case ItemFormMode.Add:
                Title = "Add New Item";
                break;
            case ItemFormMode.Edit:
                Title = "Edit Item";
                CloneButton.Visibility = ContinueButton.Visibility = Visibility.Collapsed;
                CreateButton.Content = "Save (F8)";
                OpeningStockButton.IsEnabled = false;
                OpeningStockButton.ToolTip = "Opening stock is entered when the item is created. Use a GRN to add stock.";
                break;
            case ItemFormMode.View:
                Title = "View Item";
                foreach (UIElement child in Form.Children)
                    if (child is Control control && !ReferenceEquals(child, CancelButton)) control.IsEnabled = false;
                foreach (var box in Form.Children.OfType<TextBox>()) { box.IsEnabled = true; box.IsReadOnly = true; }
                CloneButton.Visibility = ContinueButton.Visibility = CreateButton.Visibility = Visibility.Collapsed;
                CancelButton.Content = "Close";
                break;
        }
        PreviewKeyDown += Window_PreviewKeyDown;
        Loaded += (_, _) =>
        {
            if (mode == ItemFormMode.View) CancelButton.Focus();
            else { NameBox.Focus(); NameBox.SelectAll(); }
        };
    }

    /// <summary>Items saved while the form was open (several with Create &amp; Continue / Clone), oldest first.</summary>
    public List<Product> Saved { get; } = [];

    private ProductCatalog Catalog => _context.Catalog;

    // ================= Loading the form =================

    /// <summary>Fills the form from an item, or with the defaults of a new item (0054).</summary>
    private void Load(Product? p)
    {
        _bom = p is null ? ItemBom.Empty : _context.Store.BomOf(p.Code);
        _bomChanged = false;
        _ownBarcode = false;
        BarcodeBox.IsReadOnly = true;
        BarcodeBox.Background = System.Windows.Media.Brushes.Gainsboro;
        BarcodeBox.Text = p?.Barcode ?? _presetBarcode ?? Catalog.NextCode();
        NameBox.Text = p?.TypedName ?? "";
        _groupName = p?.GroupName ?? "";
        _groupNameTyped = p is not null && p.GroupName.Length > 0 && p.GroupName != p.Name;
        ShowNames();
        RegionalBox.Text = p?.RegionalName ?? "";
        CategoryBox.Text = p?.Category ?? "";
        SearchCodeBox.Text = p?.SearchCode ?? "";
        HsnBox.Text = p?.Hsn ?? "";
        KeywordsBox.Text = p?.Keywords ?? "";
        DisplayIndexBox.Text = p is { DisplayIndex: > 0 } ? p.DisplayIndex.ToString(CultureInfo.CurrentCulture) : "";
        AccessoriesBox.Text = p?.AccessoriesKeywords ?? "";
        MaxEshopBox.Text = p is { MaxEshopQty: > 0 } ? p.MaxEshopQty.ToString("0.###", CultureInfo.CurrentCulture) : "";
        _description = p?.Description ?? "";
        _websiteDescription = p?.WebsiteDescription ?? "";
        DescriptionRadio.IsChecked = true;
        DescriptionBox.Text = _description;
        SupplierBox.Text = p?.PreferredSupplier ?? "";
        BrandBox.Text = p?.Brand ?? "";
        TypeBox.Text = p?.ItemType ?? "";

        var flags = p?.Flags ?? ItemFlags.Default;
        foreach (var (flag, box) in _flagBoxes) box.IsChecked = flags.HasFlag(flag);

        PurchaseTaxBox.Text = p?.PurchaseTaxName ?? _context.Store.Settings.DefaultPurchaseTax;
        SalesTaxBox.Text = p?.SalesTaxName ?? _context.Store.Settings.DefaultSalesTax;
        IncludesTaxCheck.IsChecked = p?.PriceIncludesTax ?? true;
        PurchaseUnitBox.Text = p?.PurchaseUnit ?? _context.Store.Settings.DefaultPurchaseUnit;
        SalesUnitBox.Text = p?.Unit ?? _context.Store.Settings.DefaultSalesUnit;
        UnitsPerBox.Text = (p?.SalesUnitsPerPurchaseUnit ?? 1).ToString("0.###", CultureInfo.CurrentCulture);
        PurchasePriceBox.Text = Format(p?.LastPurchasePrice ?? 0);
        SalesPriceBox.Text = Format(p?.Price ?? 0);
        MrpBox.Text = Format(p?.Mrp ?? 0);
        ShowBeforeTax();

        _openingStock = 0;
        ShowStockText(p);
        _pictureFile = p?.PictureFile;
        _hasPicture = p?.HasPicture ?? false;
        ShowPicture(p is null ? null : p.PicturePath);
        ShowNames();
    }

    private void ShowStockText(Product? p)
    {
        var unit = SalesUnitBox.Text.Trim();
        OpeningStockText.Text = _mode == ItemFormMode.Add
            ? (_openingStock == 0 ? unit : $"{_openingStock:0.###} {unit}")
            : $"Stock {p?.Stock ?? 0:0.###} {unit}";
    }

    private void ShowNames()
    {
        var name = NameBox.Text.Trim();
        UniqueNameText.Text = UniqueName(name);
        if (!_groupNameTyped) _groupName = name;
        GroupNameText.Text = _groupName;
    }

    private void NameBox_TextChanged(object sender, TextChangedEventArgs e) => ShowNames();

    /// <summary>Any box a template field reads: the Item Unique Name follows it.</summary>
    private void TemplateField_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (IsLoaded) ShowNames();
    }

    /// <summary>The Item Unique Name of the form's values under the saved Item Name Template (D675).</summary>
    private string UniqueName(string name) => ItemNameTemplate.Build(ItemNameTemplate.Current(_context.Store),
        new Product("", BarcodeBox.Text.Trim(), name, "", 0, 0, 0, 0)
        {
            Category = CategoryBox.Text.Trim(), SearchCode = SearchCodeBox.Text.Trim(),
            Brand = BrandBox.Text.Trim(), ItemType = TypeBox.Text.Trim(),
        });

    /// <summary>Item Name Template: edit the template (Apply) or rename every item with it (Apply to all Items).</summary>
    private void NameTemplate_Click(object sender, RoutedEventArgs e)
    {
        var window = new ItemNameTemplateWindow(_context.Store, Catalog) { Owner = this };
        if (window.ShowDialog() != true) return;
        if (window.Renamed) RenamedOthers = true;
        ShowNames();
    }

    /// <summary>True when Apply to all Items renamed items from this form, so the Item Manager reloads even on Cancel.</summary>
    public bool RenamedOthers { get; private set; }

    /// <summary>"!": the group name follows the item name again.</summary>
    private void ResetGroupName_Click(object sender, RoutedEventArgs e)
    {
        _groupNameTyped = false;
        ShowNames();
    }

    // ================= Picture =================

    private void ShowPicture(string? path)
    {
        PictureImage.Source = null;
        if (path is null || (!_hasPicture && _pictureFile is null)) return;
        try
        {
            var uri = _pictureFile is not null ? new Uri(_pictureFile, UriKind.Absolute) : new Uri("pack://application:,,," + path);
            PictureImage.Source = new BitmapImage(uri);
        }
        catch (Exception ex) when (ex is IOException or UriFormatException or NotSupportedException)
        {
            PictureImage.Source = null;
        }
    }

    private void AddPicture_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog { Title = "Add Picture", Filter = "Pictures (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp" };
        if (dialog.ShowDialog(this) != true) return;
        _pictureFile = dialog.FileName;
        _hasPicture = true;
        ShowPicture(_pictureFile);
    }

    private void RemovePicture_Click(object sender, RoutedEventArgs e)
    {
        _pictureFile = null;
        _hasPicture = false;
        PictureImage.Source = null;
    }

    private void SavePicture_Click(object sender, RoutedEventArgs e)
    {
        if (PictureImage.Source is not BitmapSource bitmap) return;
        var dialog = new SaveFileDialog { Title = "Save Picture As", FileName = $"{NameBox.Text.Trim()}.png", Filter = "PNG picture (*.png)|*.png" };
        if (dialog.ShowDialog(this) != true) return;
        try
        {
            using var stream = File.Create(dialog.FileName);
            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(bitmap));
            encoder.Save(stream);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageWindow.ShowWarning(this, "Save Picture As", $"The picture could not be saved: {ex.Message}");
        }
    }

    // ================= Barcode, description, attributes =================

    /// <summary>Define my own: the barcode box opens for typing. Pressed again, the automatic barcode comes back.</summary>
    private void DefineBarcode_Click(object sender, RoutedEventArgs e)
    {
        _ownBarcode = !_ownBarcode;
        BarcodeBox.IsReadOnly = !_ownBarcode;
        BarcodeBox.Background = _ownBarcode ? System.Windows.Media.Brushes.White : System.Windows.Media.Brushes.Gainsboro;
        if (_ownBarcode)
        {
            BarcodeBox.Focus();
            BarcodeBox.SelectAll();
        }
        else BarcodeBox.Text = _original?.Barcode ?? _presetBarcode ?? Catalog.NextCode();
    }

    /// <summary>The two radio buttons share one box: Item Description, or Item Description For Website.</summary>
    private void DescriptionRadio_Click(object sender, RoutedEventArgs e)
    {
        DescriptionBox.Text = WebsiteRadio.IsChecked == true ? _websiteDescription : _description;
    }

    private void DescriptionBox_LostFocus(object sender, RoutedEventArgs e)
    {
        if (WebsiteRadio.IsChecked == true) _websiteDescription = DescriptionBox.Text;
        else _description = DescriptionBox.Text;
    }

    /// <summary>Only / Not For Online Shop, and Manual / Auto Batch, cannot both be ticked.</summary>
    /// <summary>"Use Measuring denomination" ticks "Is Measured at the time of sale" too (tutorial D659).</summary>
    private void Denomination_Checked(object sender, RoutedEventArgs e) => MeasuredCheck.IsChecked = true;

    private void Attribute_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not CheckBox { IsChecked: true } box) return;
        if (ReferenceEquals(box, OnlyOnlineCheck)) NotOnlineCheck.IsChecked = false;
        else if (ReferenceEquals(box, NotOnlineCheck)) OnlyOnlineCheck.IsChecked = false;
        else if (ReferenceEquals(box, ManualBatchCheck)) AutoBatchCheck.IsChecked = false;
        else if (ReferenceEquals(box, AutoBatchCheck)) ManualBatchCheck.IsChecked = false;
        // Auto make and auto break work from the bill of material.
        else if (ReferenceEquals(box, AutoMakeCheck) || ReferenceEquals(box, AutoBreakCheck)) BomCheck.IsChecked = true;
    }

    // ================= Bill of material =================

    private void Bom_Click(object sender, RoutedEventArgs e)
    {
        var price = TryParseAmount(SalesPriceBox.Text, out var shown) ? shown : 0;
        var cost = TryParseAmount(PurchasePriceBox.Text, out var bought) ? bought : 0;
        var rate = TaxCatalog.Find(SalesTaxBox.Text)?.Percent ?? 0;
        var parent = new Product(_original?.Code ?? Catalog.NextCode(), BarcodeBox.Text.Trim(), NameBox.Text.Trim(), SalesUnitBox.Text.Trim(),
            price, cost, rate, 0) { Category = CategoryBox.Text.Trim(), PriceIncludesTax = IncludesTaxCheck.IsChecked == true };
        var window = new BomWindow(_context.Store, Catalog, parent, _bom) { Owner = this };
        if (window.ShowDialog() != true) return;
        _bom = window.Result;
        _bomChanged = true;
        if (window.NewBasicPrice == parent.PriceBeforeTax) return;
        SalesPriceBox.Text = Format(parent.PriceIncludesTax
            ? Math.Round(window.NewBasicPrice * (1 + rate / 100m), 2, MidpointRounding.AwayFromZero)
            : window.NewBasicPrice);
        Price_LostFocus(SalesPriceBox, new RoutedEventArgs());
    }

    // ================= Prices =================

    private void Price_LostFocus(object sender, RoutedEventArgs e)
    {
        // A first sales price fills an empty MRP, as in 0057 (Sales Price 50.00, MRP 50.00).
        if (ReferenceEquals(sender, SalesPriceBox) && TryParseAmount(SalesPriceBox.Text, out var price) &&
            TryParseAmount(MrpBox.Text, out var mrp) && mrp == 0)
            MrpBox.Text = Format(price);
        if (TryParseAmount(SalesPriceBox.Text, out var shown)) SalesPriceBox.Text = Format(shown);
        ShowBeforeTax();
    }

    private void IncludesTax_Click(object sender, RoutedEventArgs e) => ShowBeforeTax();

    /// <summary>Sales Price Before Tax (grey): the sales price without the tax collected while selling.</summary>
    private void ShowBeforeTax()
    {
        if (!TryParseAmount(SalesPriceBox.Text, out var price)) { BeforeTaxBox.Text = ""; return; }
        var rate = TaxCatalog.Find(SalesTaxBox.Text)?.Percent ?? 0;
        BeforeTaxBox.Text = Format(IncludesTaxCheck.IsChecked == true
            ? Math.Round(price / (1 + rate / 100m), 2, MidpointRounding.AwayFromZero)
            : price);
    }

    /// <summary>The purple arrow copies the Sales Price into MRP.</summary>
    private void FillMrp_Click(object sender, RoutedEventArgs e)
    {
        if (TryParseAmount(SalesPriceBox.Text, out var price)) MrpBox.Text = Format(price);
    }

    private void OpeningStock_Click(object sender, RoutedEventArgs e)
    {
        var unit = SalesUnitBox.Text.Trim();
        var prompt = new TextPromptWindow("Add Opening Stock", $"Opening stock ({unit}) :",
            _openingStock == 0 ? "" : _openingStock.ToString("0.###", CultureInfo.CurrentCulture), numeric: true) { Owner = this };
        if (prompt.ShowDialog() != true) return;
        if (!TryParseAmount(prompt.Value, out var qty) || qty < 0)
        {
            MessageWindow.ShowWarning(this, "Add Opening Stock", "Enter a quantity of 0 or more.");
            return;
        }
        _openingStock = qty;
        ShowStockText(_original);
    }

    private void SalesUnit_LostFocus(object sender, RoutedEventArgs e) => ShowStockText(_original);

    // ================= Pickers =================

    private void Category_Click(object sender, RoutedEventArgs e)
    {
        var picker = new CategoryManagerWindow(_context.Store, isPicker: true, CategoryBox.Text) { Owner = this };
        if (picker.ShowDialog() == true && picker.SelectedCategory is { } category) CategoryBox.Text = category.Name;
    }

    private void PurchaseTax_Click(object sender, RoutedEventArgs e) => PickTax(PurchaseTaxBox);

    private void SalesTax_Click(object sender, RoutedEventArgs e)
    {
        PickTax(SalesTaxBox);
        ShowBeforeTax();
    }

    private void PickTax(TextBox target)
    {
        var picker = new TaxManagerWindow(_context.Store, isPicker: true, target.Text) { Owner = this };
        if (picker.ShowDialog() == true && picker.SelectedTax is { } tax) target.Text = tax.Name;
    }

    private void PurchaseUnit_Click(object sender, RoutedEventArgs e) => PickUnit(PurchaseUnitBox);

    private void SalesUnit_Click(object sender, RoutedEventArgs e)
    {
        PickUnit(SalesUnitBox);
        ShowStockText(_original);
    }

    private void PickUnit(TextBox target)
    {
        var picker = new PickerWindow("Measuring Unit Manager",
            [new ReportColumn("Name", "Name", 110), new ReportColumn("Description", "Description", 190),
             new ReportColumn("Decimal Places", "DecimalPlaces", 100, true)],
            Catalog.Units.ToList(), o => ((MeasuringUnit)o).Name, target.Text) { Owner = this };
        if (picker.ShowDialog() == true && picker.SelectedName is { } name) target.Text = name;
    }

    private void Brand_Click(object sender, RoutedEventArgs e) => PickName(BrandBox, "Brand", Catalog.Brands());

    private void Type_Click(object sender, RoutedEventArgs e) => PickName(TypeBox, "Type", Catalog.ItemTypes());

    private void PickName(TextBox target, string field, IReadOnlyList<string> names)
    {
        var rows = names.Select(n => new NameRow(n)).ToList();
        var picker = new PickerWindow($"Select {field}", [new ReportColumn(field, "Name", 260)], rows, o => ((NameRow)o).Name,
            target.Text) { Owner = this };
        if (picker.ShowDialog() == true && picker.SelectedName is { } name) target.Text = name;
    }

    private void Supplier_Click(object sender, RoutedEventArgs e)
    {
        var picker = new SupplierManagerWindow(_context.Store, isPicker: true) { Owner = this };
        if (picker.ShowDialog() == true && picker.SelectedSupplier is { } supplier) SupplierBox.Text = supplier.Name;
    }

    // ================= Saving =================

    protected override void Accept()
    {
        if (_mode == ItemFormMode.View)
        {
            Close();
            return;
        }
        if (Save() is not null) DialogResult = true;
    }

    private void Continue_Click(object sender, RoutedEventArgs e) => SaveAndContinue();

    private void Clone_Click(object sender, RoutedEventArgs e) => SaveAndClone();

    /// <summary>Create &amp; Continue (F7): saves, then an empty form for the next item.</summary>
    private void SaveAndContinue()
    {
        if (_mode != ItemFormMode.Add || Save() is not { } saved) return;
        Load(null);
        Title = $"Add New Item ({saved.Name} created)";
        NameBox.Focus();
    }

    /// <summary>Create &amp; Clone (F6): saves, then keeps every value with a new barcode and no opening stock.</summary>
    private void SaveAndClone()
    {
        if (_mode != ItemFormMode.Add || Save() is not { } saved) return;
        _ownBarcode = false;
        BarcodeBox.IsReadOnly = true;
        BarcodeBox.Background = System.Windows.Media.Brushes.Gainsboro;
        BarcodeBox.Text = Catalog.NextCode();
        _openingStock = 0;
        ShowStockText(null);
        Title = $"Add New Item ({saved.Name} created, clone)";
        NameBox.Focus();
        NameBox.SelectAll();
    }

    /// <summary>Checks the form and saves the item. Returns the saved item, or null after showing what is wrong.</summary>
    private Product? Save()
    {
        if (!Access.Allows(this, _context.Store, _original is null ? "Item - Add" : "Item - Edit")) return null;
        DescriptionBox_LostFocus(this, new RoutedEventArgs());
        var (item, error, focus) = Build();
        if (error is null && item is not null) error = Catalog.Validate(item, _original);
        if (error is not null || item is null)
        {
            MessageWindow.ShowWarning(this, Title, error ?? "The item could not be saved.");
            if (focus is not null) { focus.Focus(); focus.SelectAll(); }
            return null;
        }

        if (!Catalog.ItemCategories.Any(c => c.Name.Equals(item.Category, StringComparison.OrdinalIgnoreCase)))
        {
            if (!Access.Allows(this, _context.Store, "Category - Add")) return null;
            if (!MessageWindow.Confirm(this, Title, $"Category \"{item.Category}\" is not in the Category Manager. Create it?"))
            {
                CategoryBox.Focus();
                return null;
            }
            Catalog.AddCategory(new ItemCategory { Name = item.Category });
        }
        else
        {
            item = item with { Category = Catalog.ItemCategories.First(c => c.Name.Equals(item.Category, StringComparison.OrdinalIgnoreCase)).Name };
        }

        var saved = _original is null ? Catalog.Add(item, _openingStock) : Catalog.Replace(_original, item);
        // A clone takes the bill of material with it.
        if (_bomChanged || _original is null && _bom.Lines.Count > 0)
            _context.Store.SaveBom(saved.Code, _bom, _original is null ? "Item - Add" : "Item - Edit");
        Saved.Add(saved);
        return saved;
    }

    private (Product? Item, string? Error, TextBox? Focus) Build()
    {
        var name = NameBox.Text.Trim();
        if (name.Length == 0) return (null, "Name cannot be empty.", NameBox);
        var barcode = BarcodeBox.Text.Trim();
        if (barcode.Length == 0) return (null, "Barcode cannot be empty.", BarcodeBox);
        var category = CategoryBox.Text.Trim();
        if (category.Length == 0) return (null, "Pick a category (\"...\" opens the Category Manager).", CategoryBox);

        if (!TryTax(SalesTaxBox.Text, out var salesTax)) return (null, $"Tax \"{SalesTaxBox.Text.Trim()}\" is not in the Tax Manager.", SalesTaxBox);
        if (!TryTax(PurchaseTaxBox.Text, out var purchaseTax)) return (null, $"Tax \"{PurchaseTaxBox.Text.Trim()}\" is not in the Tax Manager.", PurchaseTaxBox);

        var salesUnit = Catalog.Units.FirstOrDefault(u => u.Name.Equals(SalesUnitBox.Text.Trim(), StringComparison.OrdinalIgnoreCase));
        if (salesUnit is null) return (null, $"Sales Measuring Unit \"{SalesUnitBox.Text.Trim()}\" is not a measuring unit.", SalesUnitBox);
        var purchaseUnit = Catalog.Units.FirstOrDefault(u => u.Name.Equals(PurchaseUnitBox.Text.Trim(), StringComparison.OrdinalIgnoreCase));
        if (purchaseUnit is null) return (null, $"Purchase Measuring Unit \"{PurchaseUnitBox.Text.Trim()}\" is not a measuring unit.", PurchaseUnitBox);
        if (!TryParseAmount(UnitsPerBox.Text, out var unitsPer) || unitsPer <= 0)
            return (null, "Enter how many sales units make 1 purchase unit (more than 0).", UnitsPerBox);

        if (!TryParseAmount(PurchasePriceBox.Text, out var purchasePrice)) return (null, "Enter the Last Purchase Unit Price.", PurchasePriceBox);
        if (!TryParseAmount(SalesPriceBox.Text, out var salesPrice)) return (null, "Enter the Sales Price.", SalesPriceBox);
        if (!TryParseAmount(MrpBox.Text, out var mrp)) return (null, "Enter the MRP.", MrpBox);
        if (mrp == 0 && !_context.Store.Settings.AllowZeroMrp) return (null, "MRP cannot be zero.", MrpBox);

        var displayIndex = 0;
        if (DisplayIndexBox.Text.Trim().Length > 0 && !int.TryParse(DisplayIndexBox.Text.Trim(), out displayIndex))
            return (null, "Display Index must be a whole number.", DisplayIndexBox);
        decimal maxEshop = 0;
        if (MaxEshopBox.Text.Trim().Length > 0 && !TryParseAmount(MaxEshopBox.Text, out maxEshop))
            return (null, "Maximum Sales Qty In Eshop Invoice must be a number.", MaxEshopBox);

        var supplier = SupplierBox.Text.Trim();
        if (supplier.Length > 0)
        {
            var match = _context.Store.Suppliers.FirstOrDefault(s => s.Name.Equals(supplier, StringComparison.OrdinalIgnoreCase));
            if (match is null) return (null, $"Supplier \"{supplier}\" is not in Supplier Management.", SupplierBox);
            supplier = match.Name;
        }

        var flags = ItemFlags.None;
        foreach (var (flag, box) in _flagBoxes) if (box.IsChecked == true) flags |= flag;

        var basis = _original ?? new Product(Catalog.NextCode(), barcode, name, salesUnit.Name, salesPrice, purchasePrice, salesTax.Rate, 0);
        var item = basis with
        {
            Barcode = barcode,
            Name = UniqueName(name),
            BaseName = name,
            Unit = salesUnit.Name,
            Price = salesPrice,
            Mrp = mrp,
            TaxRate = salesTax.Rate,
            SalesTaxLabel = salesTax.Label,
            PurchaseTaxRate = purchaseTax.Rate,
            PurchaseTaxLabel = purchaseTax.Label,
            PriceIncludesTax = IncludesTaxCheck.IsChecked == true,
            PurchaseUnit = purchaseUnit.Name,
            SalesUnitsPerPurchaseUnit = unitsPer,
            LastPurchasePrice = purchasePrice,
            Cost = purchasePrice,
            Category = category,
            SearchCode = SearchCodeBox.Text.Trim(),
            GroupName = _groupName.Trim().Length > 0 ? _groupName.Trim() : name,
            RegionalName = RegionalBox.Text.Trim(),
            Hsn = HsnBox.Text.Trim(),
            Keywords = KeywordsBox.Text.Trim(),
            AccessoriesKeywords = AccessoriesBox.Text.Trim(),
            Description = _description.Trim(),
            WebsiteDescription = _websiteDescription.Trim(),
            PreferredSupplier = supplier,
            DisplayIndex = displayIndex,
            MaxEshopQty = maxEshop,
            Brand = BrandBox.Text.Trim(),
            ItemType = TypeBox.Text.Trim(),
            Flags = flags,
            HasPicture = _hasPicture,
            PictureFile = _pictureFile,
            BatchNo = _original?.BatchNo ?? "",
        };
        return (item, null, null);
    }

    /// <summary>Reads a tax box: empty means Exempt. A GST structure keeps no label (the rate names it); any other tax keeps its name.</summary>
    private static bool TryTax(string text, out (decimal Rate, string? Label) tax)
    {
        var name = text.Trim();
        if (name.Length == 0) name = "Exempt";
        if (TaxCatalog.Find(name) is not { } found)
        {
            tax = (0, null);
            return false;
        }
        tax = (found.Percent, TaxCatalog.NameOf(found.Percent) == found.Name ? null : found.Name);
        return true;
    }

    // ================= Keys =================

    private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (Keyboard.Modifiers != ModifierKeys.None || _mode != ItemFormMode.Add) return;
        if (e.Key == Key.F6)
        {
            SaveAndClone();
            e.Handled = true;
        }
        else if (e.Key == Key.F7)
        {
            SaveAndContinue();
            e.Handled = true;
        }
    }

    private void Cancel_Click(object sender, RoutedEventArgs e) => Close();

    private void Help_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(this, "Shortcut keys", "F6 : Create & Clone\nF7 : Create & Continue\nF8 : Create\nEsc : Cancel");

    private void NotBuilt_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(this, Title, $"{(sender as Button)?.Tag} is not built yet.");
}

/// <summary>A row of a one-column name list (brands, types).</summary>
public sealed record NameRow(string Name);
