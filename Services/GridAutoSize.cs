using WinForms = System.Windows.Forms;
using Gdi = System.Drawing;

namespace SmartPOSv1.Services;

/// <summary>
/// Sizes grid columns and rows the way the original's WinForms grids do (AutoSizeColumnsMode and AutoSizeRowsMode
/// AllCells, wrapping Verdana cells). Its width rule is an iterative heuristic inside DataGridView, so a hidden
/// DataGridView is run with the same fonts and texts and its sizes are read back (in WPF units). Measured against the
/// live original on 21 Dec 2026 (Daily Sales Drill Down, live_parity/D2-002): every column width equal.
/// </summary>
public static class GridAutoSize
{
    /// <param name="Header">Column header text.</param>
    /// <param name="HeaderOnly">Size by the header only (the original's Item Name column; long names wrap down).</param>
    /// <param name="FixedWidth">A column the original does not auto-size (Date in Sales Invoices For Item is 140).</param>
    /// <param name="Fill">Takes the width the other columns leave (the last column of Transfer Cash).</param>
    /// <param name="Sortable">False for a column without sorting: its header keeps no room for the arrow.</param>
    public sealed record Column(string Header, bool HeaderOnly = false, int? FixedWidth = null, bool Fill = false, bool Sortable = true);

    /// <summary>Cell font: Verdana 18 pt bold (24 px), as in the original's list grids.</summary>
    public const float CellPoints = 18;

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
        foreach (var row in rows) grid.Rows.Add(row.Cast<object>().ToArray());
        // Only now, with its content known: a fill column takes the free width. Its text wraps when there is little room (Note
        // of Cheques, 0142), but the column stays wide enough for its longest word and for a readable line.
        var needed = grid.Columns.Cast<WinForms.DataGridViewColumn>().Select(c => c.Width).ToArray();
        for (var i = 0; i < columns.Count; i++)
        {
            if (!columns[i].Fill) continue;
            var word = rows.SelectMany(r => r[i].Split(' ', '\n')).Distinct().Select(w => WinForms.TextRenderer.MeasureText(w, cellFont).Width).DefaultIfEmpty().Max();
            grid.Columns[i].MinimumWidth = Math.Min(needed[i], Math.Max(word + 6, 240));
            grid.Columns[i].AutoSizeMode = WinForms.DataGridViewAutoSizeColumnMode.Fill;
        }

        var scale = grid.DeviceDpi / 96.0;
        return new Result(
            grid.Columns.Cast<WinForms.DataGridViewColumn>().Select(c => c.Width / scale).ToArray(),
            grid.Rows.Cast<WinForms.DataGridViewRow>().Select(r => r.Height / scale).ToArray(),
            // An auto-sized header in the original is 1 px taller than in this hidden grid (24 / 42 against 23 / 41,
            // Sales Returns / Sales Invoices For Item, live 21 Dec 2026).
            (grid.ColumnHeadersHeight + (fixedHeaderHeight is null ? 1 : 0)) / scale);
    }

    /// <summary>A WinForms label shows "&amp;x" as an underlined x and "&amp;&amp;" as "&amp;"; the original's
    /// labels keep that, so "Breakfast &amp; Cereals" reads "Breakfast  Cereals".</summary>
    public static string AsLabel(string text) =>
        System.Text.RegularExpressions.Regex.Replace(text, "&(.)|&$", "$1");
}
