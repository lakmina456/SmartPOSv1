using System.Text.RegularExpressions;
using SmartPOSv1.Models;

namespace SmartPOSv1.Services;

/// <summary>
/// Item Unique name Template (tutorial D675; 19_Settings_Deep/12_Item_Fields child dialog). The template is text with
/// field names in square brackets, e.g. "[Name] - [ufBrand]". Each item's unique name (Product.Name, the name shown
/// everywhere) is the template with the item's values filled in; [Name] is the name typed in the item form
/// (Product.TypedName), so applying a template again never stacks. A field the item has no value for becomes empty,
/// which is why the original shows blank item names when the template uses only an empty field.
/// </summary>
public static partial class ItemNameTemplate
{
    /// <summary>The setting the template is saved in (Settings > Item Fields > Item Unique name Template).</summary>
    public const string SettingKey = "item.name_template";

    public const string DefaultTemplate = "[Name]";

    /// <summary>The saved template, or [Name] when none is saved.</summary>
    public static string Current(StoreData store)
    {
        var template = store.Settings.Get(SettingKey).Trim();
        return template.Length == 0 ? DefaultTemplate : template;
    }

    /// <summary>
    /// Field names offered in the dialog's list: the four item fields, then one [uf...] per item user field
    /// (Settings > Item Fields). Brand and Type are the user fields every SmartPOS item has.
    /// </summary>
    public static IReadOnlyList<string> Fields(StoreData store)
    {
        var fields = new List<string> { "[Name]", "[Category]", "[Barcode]", "[SearchCode]" };
        var userFields = store.Table(ItemUserFields.TableName)
            .OrderBy(r => r.Number("DisplayIndex"))
            .Select(r => r.Text("FieldName").Trim())
            .Where(f => f.Length > 0)
            .ToList();
        foreach (var name in new[] { "Brand", "Type" }.Concat(userFields))
        {
            var token = $"[uf{name}]";
            if (!fields.Contains(token, StringComparer.OrdinalIgnoreCase)) fields.Add(token);
        }
        return fields;
    }

    /// <summary>The unique name of an item under a template. Unknown [uf...] fields are empty; other text stays as typed.</summary>
    public static string Build(string template, Product item) =>
        Token().Replace(template, m => m.Groups[1].Value.ToLowerInvariant() switch
        {
            "name" => item.TypedName,
            "category" => item.Category,
            "barcode" => item.Barcode,
            "searchcode" => item.SearchCode,
            "ufbrand" => item.Brand,
            "uftype" => item.ItemType,
            var other when other.StartsWith("uf", StringComparison.Ordinal) => "",
            _ => m.Value,
        }).Trim();

    /// <summary>
    /// Gives one item its unique name under the template and saves it. Returns the error when the new name is
    /// empty or already used by another item; the item is then left as it was.
    /// </summary>
    public static (Product Item, string? Error) Rename(ProductCatalog catalog, Product item, string template)
    {
        var name = Build(template, item);
        var renamed = item with { Name = name, BaseName = item.TypedName };
        if (name.Length == 0) return (item, "The template gives an empty item name.");
        if (name == item.Name && renamed.BaseName == item.BaseName) return (item, null);
        var error = catalog.Validate(renamed, item);
        if (error is not null) return (item, error);
        return (catalog.Replace(item, renamed), null);
    }

    [GeneratedRegex(@"\[([A-Za-z][A-Za-z0-9_ ]*)\]")]
    private static partial Regex Token();
}
