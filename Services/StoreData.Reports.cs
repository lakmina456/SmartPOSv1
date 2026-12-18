using SmartPOSv1.Infrastructure.Data;
using SmartPOSv1.Models;

namespace SmartPOSv1.Services;

/// <summary>Reports and barcode sticker sheets (Set-Up > Reports 14_Reports, Set-Up > Barcode Printing 16_Barcode_Printing).</summary>
public sealed partial class StoreData
{
    /// <summary>The Report Manager's reports and groups, sticker designs included.</summary>
    public ReportCatalog Reports { get; } = new();

    /// <summary>Saved Sticker Sheet Settings. The reference opens with none ("Total Records : 0", 16/0134).</summary>
    public List<StickerSheetSetting> StickerSheets { get; } = [];

    /// <summary>Adds or replaces a sticker sheet setting. original is the setting being edited, or null for a new one.</summary>
    public string? SaveStickerSheet(StickerSheetSetting setting, StickerSheetSetting? original)
    {
        var name = setting.Name.Trim();
        if (name.Length == 0) return "Enter the Name.";
        if (StickerSheets.Any(s => !ReferenceEquals(s, original) && string.Equals(s.Name, name, StringComparison.OrdinalIgnoreCase)))
            return $"A sticker sheet setting named \"{name}\" already exists.";
        if (setting.DesignName.Length == 0) return "You need to select a 'Sticker Layout'.";
        setting.Name = name;
        var index = original is null ? -1 : StickerSheets.IndexOf(original);
        if (index >= 0)
        {
            var oldName = original!.Name;
            StickerSheets[index] = setting;
            if (!string.Equals(oldName, setting.Name, StringComparison.OrdinalIgnoreCase))
                PersistDeleteSticker(oldName);
        }
        else StickerSheets.Add(setting);
        PersistSticker(setting);
        return null;
    }

    /// <summary>Removes a sticker sheet setting and deletes it from the database when attached.</summary>
    public void DeleteStickerSheet(StickerSheetSetting setting)
    {
        StickerSheets.Remove(setting);
        PersistDeleteSticker(setting.Name);
    }

    /// <summary>Rewrites every report, group and sticker sheet to the database (manager mutations).</summary>
    public void PersistReportCatalog()
    {
        if (_seeding) return;
        var session = DatabaseSession.Current;
        if (session is null) return;
        try
        {
            session.Reports.ReplaceAllAsync(Reports.Groups, Reports.Reports, StickerSheets).GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Could not save reports to the database.\n" + ex.Message, ex);
        }
    }

    /// <summary>Upserts one report definition (modify / last-run / layout save).</summary>
    public void PersistReport(ReportDefinition report)
    {
        if (_seeding) return;
        var session = DatabaseSession.Current;
        if (session is null) return;
        try { session.Reports.UpsertReportAsync(report).GetAwaiter().GetResult(); }
        catch (Exception ex) { throw new InvalidOperationException("Could not save the report to the database.\n" + ex.Message, ex); }
    }

    /// <summary>Deletes one report definition from the database.</summary>
    public void PersistDeleteReport(string reportName)
    {
        if (_seeding) return;
        var session = DatabaseSession.Current;
        if (session is null) return;
        try { session.Reports.DeleteReportAsync(reportName).GetAwaiter().GetResult(); }
        catch (Exception ex) { throw new InvalidOperationException("Could not delete the report from the database.\n" + ex.Message, ex); }
    }

    private void PersistSticker(StickerSheetSetting setting)
    {
        if (_seeding) return;
        var session = DatabaseSession.Current;
        if (session is null) return;
        try { session.Reports.UpsertStickerAsync(setting).GetAwaiter().GetResult(); }
        catch (Exception ex) { throw new InvalidOperationException("Could not save the sticker sheet to the database.\n" + ex.Message, ex); }
    }

    private void PersistDeleteSticker(string settingName)
    {
        if (_seeding) return;
        var session = DatabaseSession.Current;
        if (session is null) return;
        try { session.Reports.DeleteStickerAsync(settingName).GetAwaiter().GetResult(); }
        catch (Exception ex) { throw new InvalidOperationException("Could not delete the sticker sheet from the database.\n" + ex.Message, ex); }
    }
}
