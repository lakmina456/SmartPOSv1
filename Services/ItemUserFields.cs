using System.IO;
using System.Xml;
using System.Xml.Linq;
using SmartPOSv1.Infrastructure.Data.Repositories;
using SmartPOSv1.Models;

namespace SmartPOSv1.Services;

/// <summary>
/// The rows of Manage Item User Field (Settings > Item Fields; live original 26 Dec 2026, live_parity/LIVE-G14). Brand and
/// Type are always there: every SmartPOS item has them. The definitions file is our own XML; the original's was not opened.
/// </summary>
public static class ItemUserFields
{
    public const string TableName = "item_user_fields";
    public const string Lookup = "Lookup Value";
    public const string FileFilter = "User Field Files(*.UserFields)|*.UserFields";
    private const int MaxNameLength = 50;

    public static readonly IReadOnlyList<string> FieldTypes =
        ["Text", "Number", "Fractional Number", "Date Time", Lookup, "Check Box", "Alternate Barcode"];

    /// <summary>Add Suggested Item User Fields: business types and their fields, in the original's order.</summary>
    public static readonly IReadOnlyList<(string BusinessType, string[] Fields)> Suggested =
    [
        ("Garment Store", ["Brand", "Size", "Colour", "Pattern", "Type", "Sub Category", "Fabric"]),
        ("Grocery Store", ["Type", "Sub Category", "Brand"]),
        ("Electronics Store", ["Sub Category", "Model No", "Type", "Brand", "Size", "Colour"]),
        ("Stationery Store", ["Sub Category", "Type", "Author", "Publisher", "Distributor", "Brand", "Colour"]),
        ("Footwear Store", ["Brand", "Size", "Colour", "Article No", "Sub Category", "Type", "Pattern"]),
        ("Sports Store", ["Sub Category", "Type", "Colour", "Brand", "Size", "Model No"]),
        ("Hardware And Trading Store", ["Sub Category", "Type", "Brand", "Size", "Colour", "Length", "Width"]),
    ];

    private static readonly string[] BuiltIn = ["Brand", "Type"];

    public static bool IsBuiltIn(string name) => BuiltIn.Contains(name.Trim(), StringComparer.OrdinalIgnoreCase);

    /// <summary>Puts Brand and Type in the list when they are missing. Called when the store is made or loaded.</summary>
    public static void EnsureBuiltIn(StoreData store)
    {
        var rows = store.Table(TableName);
        for (var i = 0; i < BuiltIn.Length; i++)
        {
            if (Find(store, BuiltIn[i]) is not null) continue;
            var row = NewField(BuiltIn[i], Lookup, i + 1);
            row["IsNewField"] = false;
            row["UseAsFilter"] = 1m;
            row["InHierarchy"] = 1m;
            rows.Insert(Math.Min(i, rows.Count), row);
        }
    }

    public static decimal NextIndex(StoreData store) => store.Table(TableName).Select(r => r.Number("DisplayIndex")).DefaultIfEmpty(0).Max() + 1;

    public static SetUpRecord NewField(string name, string type, decimal index)
    {
        var row = new SetUpRecord(TableName);
        FillDefaults(row);
        row["FieldName"] = name;
        row["FieldType"] = type;
        row["DisplayIndex"] = index;
        return row;
    }

    public static void FillDefaults(SetUpRecord row)
    {
        row["DisplayText"] = "";
        row["IsNewField"] = true;
        row["RenameFieldName"] = "";
        row["CurrentVersion"] = 1m;
        row["CurrentDefinitionDate"] = DateTime.Now;
        row["DisplayOnPage"] = 1m;
        row["UseAsFilter"] = 0m;
        row["SelectForOneUp"] = 0m;
        row["InHierarchy"] = 0m;
        row["NewDefinitionDate"] = DateTime.Now;
    }

    /// <summary>Why a new field cannot have this name, or null.</summary>
    public static string? NameError(StoreData store, string name) =>
        name.Length == 0 ? "Enter the field name."
        : name.Length > MaxNameLength ? $"A field name can have {MaxNameLength} characters at most."
        : name.IndexOfAny(['[', ']']) >= 0 ? "A field name cannot have [ or ]."
        : Find(store, name) is not null ? $"The field {name} exists already."
        : null;

    /// <summary>Adds the fields the list does not have yet, as lookup values, and returns how many.</summary>
    public static int AddSuggested(StoreData store, IEnumerable<string> names) =>
        Add(store, names.Select(n => NewField(n, Lookup, 0)), "Add Suggested Item User Fields");

    public static void Export(StoreData store, string path) =>
        new XDocument(new XElement("UserFields", new XAttribute("For", "Item"),
            store.Table(TableName).Select(r => XElement.Parse(SetupMiscRepository.ToXml(r))))).Save(path);

    /// <summary>
    /// Adds the fields of a definitions file that the list does not have yet, and returns how many. Fields that exist stay as
    /// they are. A file with a wrong field changes nothing.
    /// </summary>
    public static int Import(StoreData store, string path)
    {
        XElement root;
        try
        {
            using var reader = XmlReader.Create(path, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit });
            root = XElement.Load(reader);
        }
        catch (XmlException) { throw new InvalidOperationException("The file is not a user field file."); }
        if (root.Name != "UserFields" || (string?)root.Attribute("For") != "Item")
            throw new InvalidOperationException("The file has no item user fields.");
        var rows = new List<SetUpRecord>();
        foreach (var element in root.Elements("Row"))
        {
            var read = SetupMiscRepository.FromXml(TableName, element.ToString());
            var name = read.Text("FieldName").Trim();
            if (Find(store, name) is not null) continue;
            var type = read.Text("FieldType");
            if (NameError(store, name) is { } error) throw new InvalidOperationException(error);
            if (!FieldTypes.Contains(type)) throw new InvalidOperationException($"The field {name} has an unknown field type.");
            var row = NewField(name, type, 0);
            foreach (var key in new[] { "DisplayOnPage", "UseAsFilter", "SelectForOneUp" }) row[key] = read.Number(key) == 0 ? 0m : 1m;
            rows.Add(row);
        }
        return Add(store, rows, "Import Custom Field Definitions");
    }

    private static int Add(StoreData store, IEnumerable<SetUpRecord> fields, string action)
    {
        var table = store.Table(TableName);
        var before = table.ToList();
        foreach (var field in fields)
        {
            if (Find(store, field.Text("FieldName")) is not null) continue;
            field["DisplayIndex"] = NextIndex(store);
            table.Add(field);
        }
        var added = table.Count - before.Count;
        if (added == 0) return 0;
        try
        {
            store.LogEvent("RECORD_ADD", action, $"Item user fields added: {string.Join(", ", table.Skip(before.Count).Select(r => r.Text("FieldName")))}.");
        }
        catch
        {
            table.Clear();
            table.AddRange(before);
            throw;
        }
        return added;
    }

    private static SetUpRecord? Find(StoreData store, string name) =>
        store.Table(TableName).FirstOrDefault(r => r.Text("FieldName").Trim().Equals(name.Trim(), StringComparison.OrdinalIgnoreCase));
}
