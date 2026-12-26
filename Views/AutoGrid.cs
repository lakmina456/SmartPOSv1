using System.Collections;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <param name="Path">Row property shown in the column.</param>
/// <param name="Format">.NET format of the value ("N2", "0.###", a date pattern), or null for its text.</param>
/// <param name="Number">Right-aligned amount.</param>
/// <param name="HeaderOnly">Width from the header only; the cell text wraps down (the original's Item Name).</param>
/// <param name="FixedWidth">Width the original gives the column instead of auto-sizing it.</param>
/// <param name="Fill">Takes the width the other columns leave; the list is sized again when its room changes.</param>
/// <param name="Sortable">False for a column the original does not sort.</param>
/// <param name="Sorted">Direction of the sort arrow the list opens with, or null.</param>
public sealed record AutoColumn(string Header, string Path, string? Format = null, bool Number = false, bool HeaderOnly = false, int? FixedWidth = null,
    bool Fill = false, bool Sortable = true, System.ComponentModel.ListSortDirection? Sorted = null)
{
    private string? _format = Format;
    public string? Format { get => Services.DateFormatting.Localise(_format); init => _format = value; }
    /// <summary>Works the value out from the row, for a column without a property. Such a column must not be sortable.</summary>
    public Func<object, object?>? Value { get; init; }
    /// <summary>Path gives a picture; it is drawn in a square cell of <see cref="FixedWidth"/>.</summary>
    public bool IsImage { get; init; }
}

/// <summary>
/// Fills a WPF DataGrid with columns and rows sized as the original's auto-size WinForms grid would size them
/// (<see cref="GridAutoSize"/>): column widths, each row's height and, when asked, the header height.
/// </summary>
public sealed class AutoGrid
{
    private readonly DataGrid _grid;
    private readonly Dictionary<object, double> _heights = new(ReferenceEqualityComparer.Instance);
    private Action? _sizeAgain;

    private readonly float _cellPoints;
    private readonly Style _cell, _numberCell;

    /// <param name="cellPoints">Cell font; the original uses 15.75 pt instead of 18 pt in its small list windows.</param>
    public AutoGrid(DataGrid grid, float cellPoints = GridAutoSize.CellPoints)
    {
        _grid = grid;
        _cellPoints = cellPoints;
        _cell = CellStyle("AutoGridCell");
        _numberCell = CellStyle("AutoGridNumberCell");
        grid.ColumnHeaderStyle = (Style)grid.FindResource("AutoGridHeader");
        grid.FontSize = cellPoints * 96 / 72; // the size GridAutoSize measures with
        // GDI-compatible glyph widths, so text fits the widths the WinForms grid measured (ideal widths run wider).
        System.Windows.Media.TextOptions.SetTextFormattingMode(grid, System.Windows.Media.TextFormattingMode.Display);
        grid.RowHeight = double.NaN;
        grid.FocusVisualStyle = null; // the original shows no dotted focus frame round the grid
        grid.LoadingRow += (_, e) =>
        {
            if (_heights.TryGetValue(e.Row.Item, out var height)) e.Row.Height = height;
        };
        grid.SizeChanged += (_, _) => _sizeAgain?.Invoke();
    }

    /// <param name="fixedHeaderHeight">Header height, or null to size it to the wrapped header text.</param>
    /// <param name="keepWidths">Earlier widths by header; a column is never made narrower than its earlier width
    /// (the original's Category column keeps its category-level width in the items list).</param>
    public void Show(IReadOnlyList<AutoColumn> columns, IList rows, int? fixedHeaderHeight = 42, IDictionary<string, double>? keepWidths = null)
    {
        var texts = rows.Cast<object>().Select(row => columns.Select(c => c.IsImage ? "" : Text(row, c)).ToArray()).ToList();
        var sizing = columns.Select(c => new GridAutoSize.Column(c.Header, c.HeaderOnly, c.FixedWidth, c.Fill, c.Sortable)).ToList();
        var fills = columns.Any(c => c.Fill);
        GridAutoSize.Result Measure() => GridAutoSize.Measure(sizing, texts, _cellPoints, fixedHeaderHeight: fixedHeaderHeight,
            area: fills && _grid.ActualWidth > 0 ? _grid.RenderSize : null);
        var size = Measure();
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
            _grid.Columns.Add(column.IsImage ? ImageColumn(column) : new DataGridTextColumn
            {
                Header = column.Header,
                Width = width,
                SortMemberPath = column.Path,
                CanUserSort = column.Sortable,
                Binding = new Binding(column.Value is null ? column.Path : "") { Converter = CellText.Instance, ConverterParameter = column },
                ElementStyle = column.Number ? _numberCell : _cell,
            });
            // Set only here: a null HeaderStyle on a column would hide the grid's own header style.
            if (!column.Sortable) _grid.Columns[i].HeaderStyle = (Style)_grid.FindResource("AutoGridUnsortedHeader");
        }
        SetHeights(rows, size, columns);
        _grid.ItemsSource = rows;
        // After the rows: WPF clears the arrows when the list changes.
        for (var i = 0; i < columns.Count; i++) _grid.Columns[i].SortDirection = columns[i].Sorted;
        _sizeAgain = !fills ? null : () =>
        {
            var again = Measure();
            for (var i = 0; i < columns.Count; i++) _grid.Columns[i].Width = again.Widths[i];
            SetHeights(rows, again, columns);
            foreach (var row in rows)
                if (_grid.ItemContainerGenerator.ContainerFromItem(row) is DataGridRow shown) shown.Height = _heights[row];
        };
    }

    /// <summary>Show / Hide Columns: a tick per column. True when the user pressed OK; <paramref name="hidden"/> then holds the headers left out.</summary>
    public static bool PickColumns(Window owner, IEnumerable<AutoColumn> columns, ISet<string> hidden)
    {
        var fields = columns.Select(c => new FormField(c.Header, (!hidden.Contains(c.Header)).ToString(), FieldKind.Check)).ToList();
        var form = new FieldFormWindow("Show / Hide Columns", fields, validate: f => f.Any(x => x.IsChecked) ? null : "Keep at least one column.") { Owner = owner };
        if (form.ShowDialog() != true) return false;
        hidden.Clear();
        foreach (var field in form.Fields.Where(f => !f.IsChecked)) hidden.Add(field.Label);
        return true;
    }

    private void SetHeights(IList rows, GridAutoSize.Result size, IReadOnlyList<AutoColumn> columns)
    {
        // The WinForms header height counts the 2 px top border and the grey and white lines under it (GridFrame).
        _grid.ColumnHeaderHeight = size.HeaderHeight - 3;
        _heights.Clear();
        var index = 0;
        double least = columns.FirstOrDefault(c => c.IsImage)?.FixedWidth ?? 0;
        foreach (var row in rows) _heights[row] = Math.Max(least, size.RowHeights[index++]);
    }

    private static DataGridTemplateColumn ImageColumn(AutoColumn column)
    {
        var image = new FrameworkElementFactory(typeof(Image));
        image.SetBinding(Image.SourceProperty, new Binding(column.Path));
        image.SetValue(Image.StretchProperty, System.Windows.Media.Stretch.Uniform);
        image.SetValue(FrameworkElement.HeightProperty, column.FixedWidth!.Value - 2.0);
        image.SetValue(System.Windows.Media.RenderOptions.BitmapScalingModeProperty, System.Windows.Media.BitmapScalingMode.HighQuality);
        return new() { Header = column.Header, Width = column.FixedWidth.Value, CanUserSort = false, CellTemplate = new DataTemplate { VisualTree = image } };
    }

    /// <summary>The theme's cell style with the line height of the cell font: 29 px at 18 pt, 25 px at 15.75 pt.</summary>
    private Style CellStyle(string key)
    {
        var style = new Style(typeof(TextBlock), (Style)_grid.FindResource(key));
        style.Setters.Add(new Setter(TextBlock.LineHeightProperty, Math.Floor(_cellPoints * 29 / 18.0)));
        return style;
    }

    private static string Text(object row, AutoColumn column) => Format(column.Value is { } value ? value(row)
        : row is SetUpRecord record ? record[column.Path.Trim('[', ']')] : row.GetType().GetProperty(column.Path)?.GetValue(row), column.Format);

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
            Format(parameter is AutoColumn { Value: { } of } && value is not null ? of(value) : value, (parameter as AutoColumn)?.Format).Replace("-", "-\u2060").Replace("/", "/\u2060");

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => Binding.DoNothing;
    }
}
