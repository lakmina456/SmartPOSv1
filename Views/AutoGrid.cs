using System.Collections;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <param name="Path">Row property shown in the column.</param>
/// <param name="Format">.NET format of the value ("N2", "0.###", a date pattern), or null for its text.</param>
/// <param name="Number">Right-aligned amount.</param>
/// <param name="HeaderOnly">Width from the header only; the cell text wraps down (the original's Item Name).</param>
/// <param name="FixedWidth">Width the original gives the column instead of auto-sizing it.</param>
public sealed record AutoColumn(string Header, string Path, string? Format = null, bool Number = false, bool HeaderOnly = false, int? FixedWidth = null);

/// <summary>
/// Fills a WPF DataGrid with columns and rows sized as the original's auto-size WinForms grid would size them
/// (<see cref="GridAutoSize"/>): column widths, each row's height and, when asked, the header height.
/// </summary>
public sealed class AutoGrid
{
    private readonly DataGrid _grid;
    private readonly Dictionary<object, double> _heights = new(ReferenceEqualityComparer.Instance);

    public AutoGrid(DataGrid grid)
    {
        _grid = grid;
        grid.ColumnHeaderStyle = (Style)grid.FindResource("AutoGridHeader");
        grid.FontSize = GridAutoSize.CellFontPixels; // the size GridAutoSize measures with
        // GDI-compatible glyph widths, so text fits the widths the WinForms grid measured (ideal widths run wider).
        System.Windows.Media.TextOptions.SetTextFormattingMode(grid, System.Windows.Media.TextFormattingMode.Display);
        grid.RowHeight = double.NaN;
        grid.FocusVisualStyle = null; // the original shows no dotted focus frame round the grid
        grid.LoadingRow += (_, e) =>
        {
            if (_heights.TryGetValue(e.Row.Item, out var height)) e.Row.Height = height;
        };
    }

    /// <param name="fixedHeaderHeight">Header height, or null to size it to the wrapped header text.</param>
    /// <param name="keepWidths">Earlier widths by header; a column is never made narrower than its earlier width
    /// (the original's Category column keeps its category-level width in the items list).</param>
    public void Show(IReadOnlyList<AutoColumn> columns, IList rows, int? fixedHeaderHeight = 42, IDictionary<string, double>? keepWidths = null)
    {
        var texts = rows.Cast<object>().Select(row => columns.Select(c => Text(row, c)).ToArray()).ToList();
        var size = GridAutoSize.Measure(columns.Select(c => new GridAutoSize.Column(c.Header, c.HeaderOnly, c.FixedWidth)).ToList(), texts,
            fixedHeaderHeight: fixedHeaderHeight);
        _grid.Columns.Clear();
        for (var i = 0; i < columns.Count; i++)
        {
            var column = columns[i];
            var width = size.Widths[i];
            if (keepWidths is not null)
            {
                if (keepWidths.TryGetValue(column.Header, out var kept)) width = Math.Max(width, kept);
                keepWidths[column.Header] = width;
            }
            _grid.Columns.Add(new DataGridTextColumn
            {
                Header = column.Header,
                Width = width,
                SortMemberPath = column.Path,
                Binding = new Binding(column.Path) { Converter = CellText.Instance, ConverterParameter = column.Format },
                ElementStyle = (Style)_grid.FindResource(column.Number ? "AutoGridNumberCell" : "AutoGridCell"),
            });
        }
        // The WinForms header height counts the 2 px top border and the grey and white lines under it (GridFrame).
        _grid.ColumnHeaderHeight = size.HeaderHeight - 3;
        _heights.Clear();
        var index = 0;
        foreach (var row in rows) _heights[row] = size.RowHeights[index++];
        _grid.ItemsSource = rows;
    }

    private static string Text(object row, AutoColumn column) => Format(row.GetType().GetProperty(column.Path)?.GetValue(row), column.Format);

    private static string Format(object? value, string? format) => value switch
    {
        null => "",
        IFormattable f when format is not null => f.ToString(format, CultureInfo.CurrentCulture),
        _ => value.ToString() ?? "",
    };

    /// <summary>Formats a cell like <see cref="Text"/> and glues '-' and '/' to the next character: the original's GDI
    /// text breaks lines only at spaces, WPF would also break after them ("SP-" / "I00004").</summary>
    private sealed class CellText : IValueConverter
    {
        public static readonly CellText Instance = new();

        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
            Format(value, parameter as string).Replace("-", "-\u2060").Replace("/", "/\u2060");

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => Binding.DoNothing;
    }
}
