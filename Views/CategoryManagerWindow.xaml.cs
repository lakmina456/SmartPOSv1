using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>
/// Category Manager (07_Items/0055). As a picker (the item form's "..." button) OK returns the selected category;
/// opened from Set-Up it manages the list and OK is hidden. Add / Edit / View use a small field form (no screenshot
/// shows it); Delete is refused while an item uses the category.
/// </summary>
public partial class CategoryManagerWindow : DialogBase
{
    private readonly StoreData _store;
    private readonly ProductCatalog _catalog;
    private readonly bool _isPicker;
    private readonly AutoGrid _auto;

    /// <summary>Sized to their content (0055).</summary>
    private static readonly AutoColumn[] Columns =
    [
        new("Image", "PicturePath", FixedWidth: 100, Sortable: false) { IsImage = true },
        new("Name", "Name", Sorted: System.ComponentModel.ListSortDirection.Ascending), new("Description", "Description"),
        new("Barcode Prefix", "BarcodePrefix"), new("Not For Portal", "NotForPortalText"), new("Display Index", "DisplayIndex"),
    ];

    public CategoryManagerWindow(StoreData store, bool isPicker, string? current = null)
    {
        InitializeComponent();
        _auto = new AutoGrid(CategoryGrid);
        _store = store;
        _catalog = store.Catalog;
        Access.HideDenied(this, store);
        _isPicker = isPicker;
        if (!isPicker)
        {
            OkButton.Visibility = Visibility.Collapsed;
            CancelButton.Content = "Close";
        }
        Reload(current);
        Loaded += (_, _) => FocusGrid(CategoryGrid);
    }

    public ItemCategory? SelectedCategory => CategoryGrid.SelectedItem as ItemCategory;

    protected override void Accept()
    {
        if (!_isPicker) { DialogResult = true; return; }
        if (SelectedCategory is not null) DialogResult = true;
    }

    private void Reload(string? select = null)
    {
        var q = SearchBox.Text.Trim();
        var rows = _catalog.ItemCategories
            .Where(c => q.Length == 0 || c.Name.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                        c.Description.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                        c.BarcodePrefix.Contains(q, StringComparison.OrdinalIgnoreCase))
            .OrderBy(c => c.DisplayIndex).ThenBy(c => c.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
        _auto.Show(Columns.Where(c => !c.IsImage || ImagesCheck.IsChecked == true).ToList(), rows, null);
        CategoryGrid.SelectedItem = rows.FirstOrDefault(c => select is not null && c.Name.Equals(select.Trim(), StringComparison.OrdinalIgnoreCase))
                                    ?? rows.FirstOrDefault();
        RecordsText.Text = $"Total Records : {rows.Count}";
        EditTile.IsEnabled = ViewTile.IsEnabled = DeleteTile.IsEnabled = OkButton.IsEnabled = rows.Count > 0;
    }

    private static List<FormField> FieldsOf(ItemCategory? c) =>
    [
        new("Name", c?.Name ?? "", required: true),
        new("Description", c?.Description ?? ""),
        new("Barcode Prefix", c?.BarcodePrefix ?? ""),
        new("Not For Portal", (c?.NotForPortal ?? false).ToString(), FieldKind.Check),
        new("Display Index", (c?.DisplayIndex ?? 0).ToString(CultureInfo.CurrentCulture), FieldKind.Number),
    ];

    private string? Check(IReadOnlyList<FormField> f, ItemCategory? original) =>
        _catalog.ItemCategories.Any(c => !ReferenceEquals(c, original) && c.Name.Equals(f[0].Value, StringComparison.OrdinalIgnoreCase))
            ? $"A category named {f[0].Value} already exists."
            : null;

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        if (!Access.Allows(this, _store, "Category - Add")) return;
        var form = new FieldFormWindow("Add Category", FieldsOf(null), validate: f => Check(f, null)) { Owner = this };
        if (form.ShowDialog() != true) return;
        var f = form.Fields;
        _catalog.AddCategory(new ItemCategory
        {
            Name = f[0].Value, Description = f[1].Value, BarcodePrefix = f[2].Value, NotForPortal = f[3].IsChecked, DisplayIndex = (int)f[4].Number,
        });
        SearchBox.Text = "";
        Reload(f[0].Value);
    }

    private void Edit_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedCategory is not { } category || !Access.Allows(this, _store, "Category - Edit")) return;
        var form = new FieldFormWindow("Edit Category", FieldsOf(category), validate: f => Check(f, category)) { Owner = this };
        if (form.ShowDialog() != true) return;
        var f = form.Fields;
        var oldName = category.Name;
        category.Name = f[0].Value;
        category.Description = f[1].Value;
        category.BarcodePrefix = f[2].Value;
        category.NotForPortal = f[3].IsChecked;
        category.DisplayIndex = (int)f[4].Number;
        _catalog.RenameCategory(category, oldName);
        Reload(category.Name);
    }

    private void View_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedCategory is not { } category) return;
        new FieldFormWindow("View Category", FieldsOf(category), readOnly: true) { Owner = this }.ShowDialog();
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedCategory is not { } category || !Access.Allows(this, _store, "Category - Delete")) return;
        if (!MessageWindow.Confirm(this, "Delete Category", $"Delete category {category.Name}?")) return;
        try
        {
            _catalog.RemoveCategory(category);
            Reload();
        }
        catch (InvalidOperationException ex)
        {
            MessageWindow.ShowWarning(this, "Delete Category", ex.Message);
        }
    }

    private void ImagesCheck_Click(object sender, RoutedEventArgs e) =>
        Reload(SelectedCategory?.Name);

    private void Search_Click(object sender, RoutedEventArgs e) => Reload();

    private void ClearSearch_Click(object sender, RoutedEventArgs e)
    {
        SearchBox.Text = "";
        Reload();
    }

    /// <summary>The list holds only matches, so the next match is the next row.</summary>
    private void Next_Click(object sender, RoutedEventArgs e)
    {
        if (CategoryGrid.Items.Count == 0) return;
        CategoryGrid.SelectedIndex = (CategoryGrid.SelectedIndex + 1) % CategoryGrid.Items.Count;
        CategoryGrid.ScrollIntoView(CategoryGrid.SelectedItem);
    }

    private void SearchBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        e.Handled = true;
        Reload();
    }

    private void CategoryGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (_isPicker) Accept();
        else Edit_Click(sender, e);
    }

    private void CategoryGrid_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter) { e.Handled = true; Accept(); }
        else if (e.Key == Key.Insert) { e.Handled = true; Add_Click(sender, e); }
        else if (e.Key == Key.Delete) { e.Handled = true; Delete_Click(sender, e); }
    }

    private void Help_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(this, "Shortcut keys", "Insert : Add Category\nEnter / F8 : OK\nDelete : Delete Category\nEsc : Cancel");
}
