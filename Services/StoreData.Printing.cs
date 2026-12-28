using SmartPOSv1.Infrastructure.Data;
using SmartPOSv1.Models;

namespace SmartPOSv1.Services;

/// <summary>
/// Printer Settings (Manage Printer Setting) and Additional Receipt Printers (Business Location, tutorial D114, D565, D377).
/// A setting maps each document type to a report format; a business location points at one setting. Every change is saved at
/// once through <see cref="PersistPrinterSettings"/>, which also writes the setting of each location.
/// </summary>
public sealed partial class StoreData
{
    public List<PrinterSetting> PrinterSettings { get; } = [];
    public List<AdditionalReceiptPrinter> AdditionalReceiptPrinters { get; } = [];

    public static string OwnPrinterSettingName(BusinessLocation location) => $"{location.ShopName}_Printer Setting";

    /// <summary>
    /// Makes sure the two system settings exist and every location has a setting; a location without one gets
    /// "&lt;shop&gt;_Printer Setting", a copy of Default_Laser that prints invoices with the default invoice report.
    /// Gives true when something was added.
    /// </summary>
    public bool EnsurePrinterSettings()
    {
        var changed = false;
        foreach (var system in PrinterSetting.SystemSettings().Reverse())
            if (!PrinterSettings.Any(s => s.IsSystem && s.Name == system.Name))
            {
                PrinterSettings.Insert(0, system);
                changed = true;
            }
        foreach (var location in Locations.Where(l => PrinterSettings.All(s => s.Id != l.PrinterSettingId)))
        {
            var name = OwnPrinterSettingName(location);
            var own = PrinterSettings.FirstOrDefault(s => !s.IsSystem && s.Name == name);
            if (own is null)
            {
                own = PrinterSettings.First(s => s.Name == PrinterSetting.DefaultLaser).CloneAs(name);
                own.Formats[PrinterSetting.SalesInvoice] = ReportCatalog.DefaultInvoiceReport;
                PrinterSettings.Add(own);
            }
            location.PrinterSettingId = own.Id;
            changed = true;
        }
        return changed;
    }

    /// <summary>Replaces the lists with what the database holds.</summary>
    public void ApplyPrinterSettings(IEnumerable<PrinterSetting> settings, IEnumerable<AdditionalReceiptPrinter> additional)
    {
        PrinterSettings.Clear();
        PrinterSettings.AddRange(settings);
        AdditionalReceiptPrinters.Clear();
        AdditionalReceiptPrinters.AddRange(additional);
    }

    public IEnumerable<(string Location, Guid? SettingId)> PrinterAssignments() => Locations.Select(l => (l.ShopName, l.PrinterSettingId));

    public PrinterSetting? PrinterSettingOf(BusinessLocation location) => PrinterSettings.FirstOrDefault(s => s.Id == location.PrinterSettingId);

    public IEnumerable<BusinessLocation> LocationsUsing(PrinterSetting setting) => Locations.Where(l => l.PrinterSettingId == setting.Id);

    /// <summary>The report format a location prints a document type with; empty when its setting has none.</summary>
    public string ReportFormatFor(string locationName, string documentType) =>
        Locations.FirstOrDefault(l => l.ShopName == locationName) is { } location ? PrinterSettingOf(location)?.FormatOf(documentType) ?? "" : "";

    public void PersistPrinterSettings()
    {
        if (_seeding) return;
        var session = DatabaseSession.Current;
        if (session is null) return;
        try { session.PrinterSettings.ReplaceAllAsync(PrinterSettings, AdditionalReceiptPrinters, PrinterAssignments()).GetAwaiter().GetResult(); }
        catch (Exception ex) { throw new InvalidOperationException("Could not save the printer settings to the database.\n" + ex.Message, ex); }
    }

    /// <summary>The Printer Setting a location uses, set to another one (Edit Business Location).</summary>
    public void AssignPrinterSetting(BusinessLocation location, PrinterSetting setting)
    {
        Require("Business Location - Edit");
        var before = location.PrinterSettingId;
        location.PrinterSettingId = setting.Id;
        try { PersistPrinterSettings(); }
        catch { location.PrinterSettingId = before; throw; }
    }

    /// <summary>"Create new setting for current business location": a copy of the location's setting that it can change.</summary>
    public PrinterSetting CreatePrinterSettingFor(BusinessLocation location)
    {
        Require("Business Location - Edit");
        var current = PrinterSettingOf(location) ?? PrinterSettings.First(s => s.Name == PrinterSetting.DefaultLaser);
        var created = current.CloneAs(UniquePrinterSettingName(OwnPrinterSettingName(location)));
        PrinterSettings.Add(created);
        var before = location.PrinterSettingId;
        location.PrinterSettingId = created.Id;
        try { PersistPrinterSettings(); }
        catch { PrinterSettings.Remove(created); location.PrinterSettingId = before; throw; }
        return created;
    }

    private string UniquePrinterSettingName(string wanted)
    {
        var name = wanted;
        for (var n = 2; PrinterSettings.Any(s => string.Equals(s.Name, name, StringComparison.OrdinalIgnoreCase)); n++) name = $"{wanted} ({n})";
        return name;
    }

    /// <summary>Add (a copy of Default_Laser) and Edit (rename) of Manage Printer Setting. Gives the reason when refused.</summary>
    public string? SavePrinterSetting(PrinterSetting? original, string name)
    {
        Require("Business Location - Edit");
        name = name.Trim();
        if (name.Length == 0) return "Enter the Name.";
        if (original is { IsSystem: true }) return "You cannot modify a System Printer Setting.";
        if (PrinterSettings.Any(s => !ReferenceEquals(s, original) && string.Equals(s.Name, name, StringComparison.OrdinalIgnoreCase)))
            return $"A printer setting named \"{name}\" already exists.";
        if (original is null) PrinterSettings.Add(PrinterSettings.First(s => s.Name == PrinterSetting.DefaultLaser).CloneAs(name));
        else original.Name = name;
        PersistPrinterSettings();
        return null;
    }

    public PrinterSetting ClonePrinterSetting(PrinterSetting source)
    {
        Require("Business Location - Edit");
        var copy = source.CloneAs(UniquePrinterSettingName($"Copy of {source.Name}"));
        PrinterSettings.Add(copy);
        PersistPrinterSettings();
        return copy;
    }

    /// <summary>Delete of Manage Printer Setting: not a system setting, and not one a location still uses.</summary>
    public string? DeletePrinterSetting(PrinterSetting setting)
    {
        Require("Business Location - Edit");
        if (setting.IsSystem) return "You cannot delete a System Printer Setting.";
        if (LocationsUsing(setting).Any()) return $"{setting.Name} is used by a business location, so it cannot be deleted.";
        PrinterSettings.Remove(setting);
        PersistPrinterSettings();
        return null;
    }

    /// <summary>The new report format of a document type. A system setting cannot be changed.</summary>
    public void SetReportFormat(PrinterSetting setting, string documentType, string format) =>
        ChangeFormats(setting, [documentType], _ => format.Trim());

    /// <summary>Clear Report Format: the formats of these document types go blank.</summary>
    public void ClearReportFormats(PrinterSetting setting, IEnumerable<string> documentTypes) =>
        ChangeFormats(setting, documentTypes, _ => "");

    /// <summary>Reset Selected / All To Factory: the formats of Default_Laser, as the live original does.</summary>
    public void ResetReportFormats(PrinterSetting setting, IEnumerable<string> documentTypes)
    {
        var factory = PrinterSettings.First(s => s.Name == PrinterSetting.DefaultLaser);
        ChangeFormats(setting, documentTypes, type => factory.FormatOf(type));
    }

    /// <summary>Copy Selected To / Copy All To: the formats of these document types go to another setting, which cannot be a system one.</summary>
    public void CopyReportFormats(PrinterSetting from, IEnumerable<string> documentTypes, PrinterSetting to) =>
        ChangeFormats(to, documentTypes, from.FormatOf);

    private void ChangeFormats(PrinterSetting setting, IEnumerable<string> documentTypes, Func<string, string> newFormat)
    {
        Require("Business Location - Edit");
        if (setting.IsSystem) throw new InvalidOperationException("You cannot modify report format in System Printer Setting.");
        var types = documentTypes.ToList();
        var before = types.ToDictionary(t => t, t => setting.Formats.TryGetValue(t, out var f) ? f : null);
        foreach (var type in types) setting.Formats[type] = newFormat(type);
        try { PersistPrinterSettings(); }
        catch
        {
            foreach (var (type, old) in before) { if (old is null) setting.Formats.Remove(type); else setting.Formats[type] = old; }
            throw;
        }
    }

    /// <summary>Add / Edit of the Additional Receipts Printer Manager. Gives the reason when refused.</summary>
    public string? SaveAdditionalReceiptPrinter(AdditionalReceiptPrinter receipt, AdditionalReceiptPrinter? original)
    {
        Require("Business Location - Edit");
        receipt.Name = receipt.Name.Trim();
        if (receipt.Name.Length == 0) return "Enter the Simple Name.";
        if (receipt.PrinterName.Length == 0) return "Select the Additional Receipt Printer.";
        if (receipt.PrintFormat.Length == 0) return "Select the Additional Receipt Print Format.";
        if (receipt.PrintCount < 1) return "Number of Additional Receipts To Print must be 1 or more.";
        if (receipt.IsPrintAsToken) receipt.IsPrintedWithInvoice = receipt.IsPrintedWithEstimate = receipt.IsPrintedWithAdvanceBooking = false;
        if (AdditionalReceiptPrinters.Any(r => !ReferenceEquals(r, original) && string.Equals(r.Name, receipt.Name, StringComparison.OrdinalIgnoreCase)))
            return $"An additional receipt printer named \"{receipt.Name}\" already exists.";
        var index = original is null ? -1 : AdditionalReceiptPrinters.IndexOf(original);
        if (index >= 0) AdditionalReceiptPrinters[index] = receipt; else AdditionalReceiptPrinters.Add(receipt);
        try { PersistPrinterSettings(); }
        catch { if (index >= 0) AdditionalReceiptPrinters[index] = original!; else AdditionalReceiptPrinters.Remove(receipt); throw; }
        return null;
    }

    public void DeleteAdditionalReceiptPrinter(AdditionalReceiptPrinter receipt)
    {
        Require("Business Location - Edit");
        var index = AdditionalReceiptPrinters.IndexOf(receipt);
        AdditionalReceiptPrinters.Remove(receipt);
        try { PersistPrinterSettings(); }
        catch { AdditionalReceiptPrinters.Insert(index, receipt); throw; }
    }
}
