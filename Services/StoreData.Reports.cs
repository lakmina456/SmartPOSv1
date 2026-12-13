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
        if (index >= 0) StickerSheets[index] = setting;
        else StickerSheets.Add(setting);
        return null;
    }
}
