using WinForms = System.Windows.Forms;
using Gdi = System.Drawing;

namespace SmartPOSv1.Services;

/// <summary>
/// Sizes grid columns and rows the way the original's WinForms grids do (AutoSizeColumnsMode and AutoSizeRowsMode
/// AllCells, wrapping Verdana cells). Its width rule is an iterative heuristic inside DataGridView, so a hidden
/// DataGridView is run with the same fonts and texts and its sizes are read back (in WPF units). Measured against the
/// live original on 21 Dec 2026 (Daily Sales Drill Down, live_parity/D2-002): every column width equal.
/// </summary>
public static partial class GridAutoSize
{
    /// <param name="Header">Column header text.</param>
    /// <param name="HeaderOnly">Size by the header only (the original's Item Name column; long names wrap down).</param>
    /// <param name="FixedWidth">A column the original does not auto-size (Date in Sales Invoices For Item is 140).</param>
    /// <param name="Fill">Takes the width the other columns leave (the last column of Transfer Cash).</param>
    /// <param name="Sortable">False for a column without sorting: its header keeps no room for the arrow.</param>
    public sealed record Column(string Header, bool HeaderOnly = false, int? FixedWidth = null, bool Fill = false, bool Sortable = true);

    /// <summary>Cell font: Verdana 18 pt bold (24 px), as in the original's list grids.</summary>
    public const float CellPoints = 18;

    /// <summary>
    /// Above this many rows only the rows that can set a column width go through the grid, which needs 2 to 4 ms a row. The
    /// widths stay the same. Every row is then as high as its text needs; in the grid the first rows can stay higher, because
    /// it measured them while the columns were still narrow.
    /// </summary>
    private const int LongList = 60;

    /// <summary>The widest texts of a column that are tried: a wrapped column is not always widest for its longest text.</summary>
    private const int WidestTexts = 40;

    /// <param name="HeaderHeight">Header height; equal to the fixed height when one was given.</param>
    public sealed record Result(double[] Widths, double[] RowHeights, double HeaderHeight);

    /// <param name="fixedHeaderHeight">Header height in pixels, or null to let the header grow to its wrapped text.</param>
    /// <param name="area">Room for the columns and rows in WPF units; it matters only with a <see cref="Column.Fill"/> column.</param>
    public static Result Measure(IReadOnlyList<Column> columns, IReadOnlyList<string[]> rows,
        float cellPoints = CellPoints, float headerPoints = 12, int? fixedHeaderHeight = 42,
        System.Windows.Size? area = null)
    {
        using var form = new WinForms.Form();
        using var cellFont = new Gdi.Font("Verdana", cellPoints, Gdi.FontStyle.Bold);
        using var headerFont = new Gdi.Font("Verdana", headerPoints, Gdi.FontStyle.Bold);
        var grid = new WinForms.DataGridView
        {
            RowHeadersVisible = false,
            AllowUserToAddRows = false,
            Width = 760,
            Height = 400,
        };
        if (area is { } room)
        {
            // The WinForms grid's own border and first line take 3 px of its width.
            grid.Width = (int)(room.Width * grid.DeviceDpi / 96) + 3;
            grid.Height = (int)(room.Height * grid.DeviceDpi / 96);
        }
        form.Controls.Add(grid);
        grid.DefaultCellStyle.Font = cellFont;
        grid.DefaultCellStyle.WrapMode = WinForms.DataGridViewTriState.True;
        grid.ColumnHeadersDefaultCellStyle.Font = headerFont;
        grid.ColumnHeadersDefaultCellStyle.WrapMode = WinForms.DataGridViewTriState.True;
        if (fixedHeaderHeight is { } height)
        {
            grid.ColumnHeadersHeightSizeMode = WinForms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = height;
        }
        else grid.ColumnHeadersHeightSizeMode = WinForms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        foreach (var column in columns) grid.Columns.Add(column.Header, column.Header);
        _ = form.Handle;
        _ = grid.Handle;
        grid.AutoSizeRowsMode = WinForms.DataGridViewAutoSizeRowsMode.AllCells;
        grid.AutoSizeColumnsMode = WinForms.DataGridViewAutoSizeColumnsMode.AllCells;
        for (var i = 0; i < columns.Count; i++)
        {
            if (columns[i].HeaderOnly) grid.Columns[i].AutoSizeMode = WinForms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            if (!columns[i].Sortable) grid.Columns[i].SortMode = WinForms.DataGridViewColumnSortMode.NotSortable;
            if (columns[i].FixedWidth is { } fixedWidth)
            {
                grid.Columns[i].AutoSizeMode = WinForms.DataGridViewAutoSizeColumnMode.None;
                grid.Columns[i].Width = fixedWidth;
            }
        }
        var lineWidths = new Dictionary<string, int>();
        int LineWidth(string text) => lineWidths.TryGetValue(text, out var width) ? width
            : lineWidths[text] = WinForms.TextRenderer.MeasureText(text, cellFont).Width;
        var longList = rows.Count > LongList;
        // Verdana digits are equally wide: numbers and dates that differ only in their digits are measured once.
        if (longList) rows = rows.Select(r => r.Select(t => Digit().Replace(t, "0")).ToArray()).ToList();
        foreach (var row in longList ? WidthRows(rows, columns.Count, LineWidth) : rows) grid.Rows.Add(row.Cast<object>().ToArray());
        // Only now, with its content known: a fill column takes the free width. Its text wraps when there is little room (Note
        // of Cheques, 0142), but the column stays wide enough for its longest word and for a readable line.
        var needed = grid.Columns.Cast<WinForms.DataGridViewColumn>().Select(c => c.Width).ToArray();
        for (var i = 0; i < columns.Count; i++)
        {
            if (!columns[i].Fill) continue;
            var word = rows.SelectMany(r => r[i].Split(' ', '\n')).Distinct().Select(LineWidth).DefaultIfEmpty().Max();
            grid.Columns[i].MinimumWidth = Math.Min(needed[i], Math.Max(word + 6, 240));
            grid.Columns[i].AutoSizeMode = WinForms.DataGridViewAutoSizeColumnMode.Fill;
        }

        var scale = grid.DeviceDpi / 96.0;
        var widths = grid.Columns.Cast<WinForms.DataGridViewColumn>().Select(c => c.Width).ToArray();
        var headerHeight = grid.ColumnHeadersHeight;
        var heights = longList ? LongListHeights(grid, rows, widths, LineWidth) : grid.Rows.Cast<WinForms.DataGridViewRow>().Select(r => r.Height).ToArray();
        return new Result(widths.Select(w => w / scale).ToArray(), heights.Select(h => h / scale).ToArray(),
            // An auto-sized header in the original is 1 px taller than in this hidden grid (24 / 42 against 23 / 41,
            // Sales Returns / Sales Invoices For Item, live 21 Dec 2026).
            (headerHeight + (fixedHeaderHeight is null ? 1 : 0)) / scale);
    }

    [System.Text.RegularExpressions.GeneratedRegex("[1-9]")]
    private static partial System.Text.RegularExpressions.Regex Digit();

    /// <summary>The rows of a long list that hold the widest texts of some column.</summary>
    private static List<string[]> WidthRows(IReadOnlyList<string[]> rows, int columns, Func<string, int> lineWidth) =>
        Enumerable.Range(0, columns)
            .SelectMany(c => rows.DistinctBy(r => r[c]).OrderByDescending(r => lineWidth(r[c])).Take(WidestTexts))
            .Concat(rows.Take(LongList)).Distinct().ToList();

    /// <summary>Row heights of a long list for known widths. Only texts wider than their column can make a row higher, so
    /// rows with the same such texts are measured once.</summary>
    private static int[] LongListHeights(WinForms.DataGridView grid, IReadOnlyList<string[]> rows, int[] widths, Func<string, int> lineWidth)
    {
        grid.Rows.Clear();
        for (var i = 0; i < widths.Length; i++)
        {
            grid.Columns[i].AutoSizeMode = WinForms.DataGridViewAutoSizeColumnMode.None;
            grid.Columns[i].MinimumWidth = 2;
            grid.Columns[i].Width = widths[i];
        }
        var measured = new Dictionary<string, int>();
        return rows.Select(row =>
        {
            var wrapped = row.Select((text, i) => text.Contains('\n') || (text.Contains(' ') && lineWidth(text) > widths[i] - 12) ? text : "").ToArray();
            var key = string.Join('\u001f', wrapped);
            if (!measured.TryGetValue(key, out var height))
            {
                height = grid.Rows[grid.Rows.Add(wrapped.Cast<object>().ToArray())].Height;
                grid.Rows.Clear();
                measured[key] = height;
            }
            return height;
        }).ToArray();
    }

    /// <summary>A WinForms label shows "&amp;x" as an underlined x and "&amp;&amp;" as "&amp;"; the original's
    /// labels keep that, so "Breakfast &amp; Cereals" reads "Breakfast  Cereals".</summary>
    public static string AsLabel(string text) =>
        System.Text.RegularExpressions.Regex.Replace(text, "&(.)|&$", "$1");
}
