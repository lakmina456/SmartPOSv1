using SmartPOSv1.Models;

namespace SmartPOSv1.Services;

/// <summary>Label numbers (serial / IMEI) sold on invoices (Add Labels, tutorial D144).</summary>
public sealed partial class StoreData
{
    public SetUpRecord? FindLabel(string number) =>
        HiddenTable(HiddenTables.Labels).FirstOrDefault(r => r.Text("LabelNumber").Equals(number, StringComparison.OrdinalIgnoreCase));

    /// <summary>The item's labels that can still be sold.</summary>
    public IReadOnlyList<string> LabelsInStock(string itemName) =>
        HiddenTable(HiddenTables.Labels).Where(r => r.Text("ItemName") == itemName && r.Text("LabelStatus") != "Sold")
            .Select(r => r.Text("LabelNumber")).ToList();

    /// <summary>
    /// A sale marks its labels Sold, adding the ones typed at the invoice; cancelling or deleting it puts them back In
    /// Stock. Part of the invoice's own Post.
    /// </summary>
    private void MoveInvoiceLabels(SavedInvoice invoice, string warehouse, bool sold, DateTime at)
    {
        var labelled = invoice.Lines.Where(l => l.Labels.Length > 0).ToList();
        if (labelled.Count == 0) return;
        foreach (var line in labelled)
        {
            var numbers = line.LabelList;
            if (sold && numbers.Count > Math.Ceiling(line.Quantity))
                throw new InvalidOperationException($"{line.Product.Name} has {numbers.Count} label numbers for a quantity of {line.Quantity:0.###}.");
            foreach (var number in numbers)
            {
                var row = FindLabel(number);
                if (sold && row?.Text("LabelStatus") == "Sold") throw new InvalidOperationException($"Label {number} is already sold.");
                if (row is not null)
                {
                    ChangeRow(row, "LabelStatus", sold ? "Sold" : "In Stock");
                    continue;
                }
                if (!sold) continue;
                var added = AddRow(HiddenTables.Labels, ("LabelNumber", number), ("ItemName", line.Product.Name), ("Warehouse", warehouse),
                    ("LabelStatus", "Sold"), ("LabelCreationDate", at), ("IsCreatedManually", false), ("IsCreatedAtTheTimeOfInvoice", true));
                if (_posting) _undoSteps.Add(() => Table(HiddenTables.Labels).Remove(added));
            }
        }
        PersistTables(HiddenTables.Labels);
    }
}
