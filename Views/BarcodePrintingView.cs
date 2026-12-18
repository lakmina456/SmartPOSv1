using System.Windows;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>
/// Set-Up > Barcode Printing, the list of sticker sheet settings (16_Barcode_Printing/0134).
/// Tiles as measured on 0134: New (Insert), Modify, View, Delete (Delete) | Design Sticker Layout; "?" at the right.
/// The list has two columns, Sticker Sheet Setting Name and Sticker Sheet Setting Description, and starts empty
/// ("Total Records : 0"). New, Modify and View open the sticker sheet form (0135); Enter or double-click opens Modify.
/// The design tile opens the layout designer on the selected setting's sticker design (Report Manager's Stickers group).
/// Built in code, so it has no XAML file.
/// </summary>
public sealed class BarcodePrintingView : RecordManagerView
{
    private readonly SetUpContext? _context;

    public BarcodePrintingView(SetUpContext context) : this(context.Store, context) { Register = context.Register; }

    public BarcodePrintingView(StoreData store, SetUpContext? context = null) : base(store, isPicker: false, lines: 1)
    {
        _context = context;
        AddTile("im_add", "New Sticker Sheet Setting (Insert)", (_, _) => Add());
        AddTile("sim_edit", "Modify Sticker Sheet Setting (Enter)", (_, _) => { if (Selected is StickerSheetSetting s) Show(s, StickerSheetMode.Edit); }, needsRow: true);
        AddTile("sim_view", "View Sticker Sheet Setting", (_, _) => { if (Selected is StickerSheetSetting s) Show(s, StickerSheetMode.View); }, needsRow: true);
        AddTile("sim_delete", "Delete Sticker Sheet Setting (Delete)", (_, _) => { if (Selected is { } s) Delete(s); }, needsRow: true);
        AddGap();
        AddTile("bp_designer", "Design Sticker Layout", (_, _) => Design(), needsRow: true);

        AddColumn("Sticker Sheet Setting Name", nameof(StickerSheetSetting.Name), 456);
        AddColumn("Sticker Sheet Setting Description", nameof(StickerSheetSetting.Description), 600);
        Reload();
    }

    protected override string Title => "Barcode Printing";

    protected override string HelpText => base.HelpText +
        "\nIn the sticker sheet form: F5 Print Preview, F8 Save, Delete removes the selected item, Enter in Barcode adds the item.";

    protected override IEnumerable<object> LoadRows() => Store.StickerSheets;

    protected override string SearchTextOf(object row) =>
        row is StickerSheetSetting s ? $"{s.Name} {s.Description} {s.DesignName}" : "";

    protected override void Add() => Show(null, StickerSheetMode.Add);

    protected override void Open(object row)
    {
        if (row is StickerSheetSetting s) Show(s, StickerSheetMode.Edit);
    }

    protected override void Delete(object row)
    {
        if (row is not StickerSheetSetting s) return;
        if (!MessageWindow.Confirm(Owner, Title, $"Delete the sticker sheet setting \"{s.Name}\"?")) return;
        Store.DeleteStickerSheet(s);
        Reload();
    }

    private void Show(StickerSheetSetting? setting, StickerSheetMode mode)
    {
        var form = new StickerSheetWindow(Store, setting, mode, Register ?? _context?.Register) { Owner = Owner };
        if (form.ShowDialog() == true && form.Saved is { } saved)
        {
            _context?.Messages.Add($"Sticker sheet setting \"{saved.Name}\" saved.");
            Reload(saved);
        }
    }

    /// <summary>Opens the layout designer on the selected setting's sticker design; saving changes that design for every setting that uses it.</summary>
    private void Design()
    {
        if (Selected is not StickerSheetSetting s) return;
        if (Store.Reports.Find(s.DesignName) is not { } design)
        {
            MessageWindow.ShowWarning(Owner, Title, "You need to select a 'Sticker Layout'.");
            return;
        }
        StickerSheetWindow.EditDesign(Owner, Store, design);
    }
}
