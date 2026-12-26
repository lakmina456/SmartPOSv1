using System.Globalization;

namespace SmartPOSv1.Models;

/// <summary>One row of the Measuring Denomination window: a size and how many pieces of it are sold.</summary>
public sealed record MeasuringRow(decimal Qty, decimal Pieces);

/// <summary>
/// How a line quantity is made up (tutorial D659): 1 piece of 1.2 and 2 of 1.3 are 3.8. With "Consider Only Number of Pieces"
/// the quantity is the number of pieces. A line keeps it as text, e.g. "1.2x1;1.3x2", with a leading "#;" for pieces only.
/// </summary>
public sealed record MeasuringDenomination(bool PiecesOnly, IReadOnlyList<MeasuringRow> Rows)
{
    public decimal Total => Rows.Sum(r => PiecesOnly ? r.Pieces : r.Qty * r.Pieces);

    public string ToText() => (PiecesOnly ? "#;" : "") +
        string.Join(";", Rows.Select(r => string.Create(CultureInfo.InvariantCulture, $"{r.Qty}x{r.Pieces}")));

    /// <summary>Reads <see cref="ToText"/>; a part that is not a row is left out.</summary>
    public static MeasuringDenomination Parse(string text)
    {
        var parts = text.Split(';', StringSplitOptions.RemoveEmptyEntries);
        var rows = new List<MeasuringRow>();
        foreach (var part in parts)
        {
            var numbers = part.Split('x');
            if (numbers.Length == 2 && decimal.TryParse(numbers[0], NumberStyles.Number, CultureInfo.InvariantCulture, out var qty) &&
                decimal.TryParse(numbers[1], NumberStyles.Number, CultureInfo.InvariantCulture, out var pieces))
                rows.Add(new MeasuringRow(qty, pieces));
        }
        return new MeasuringDenomination(parts.FirstOrDefault() == "#", rows);
    }
}
