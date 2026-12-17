using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>
/// Save &amp; Print for documents that have no report layout of their own yet (sales returns, receive payments, cash
/// transfers, GRNs, stock documents, supplier payments, cash register amount, invoice tokens). It prints a plain
/// receipt-width slip on the default printer, the same printer path invoices use (ReportPrinting), without asking.
/// A report layout for each document can replace it later in Set-Up &gt; Reports.
/// </summary>
public static class DocumentPrint
{
    /// <summary>One table of the slip: column headers (a header starting with ">" is right-aligned) and rows.</summary>
    public sealed record SlipTable(IReadOnlyList<string> Headers, IReadOnlyList<IReadOnlyList<string>> Rows);

    /// <summary>Receipt width in device-independent pixels (80 mm paper less margins).</summary>
    private const double SlipWidth = 280;

    /// <summary>
    /// Prints the slip on the default printer. Gives true when it went to the printer; otherwise the reason is shown in
    /// a Warning box owned by <paramref name="owner"/> and false is returned.
    /// </summary>
    public static bool Print(Window? owner, string title, string number, DateTime at,
        IReadOnlyList<(string Label, string Value)> fields, SlipTable? table = null,
        IReadOnlyList<(string Label, string Value)>? totals = null, string? footer = null, double titleSize = 15)
    {
        var error = ReportPrinting.Print(() => [Slip(title, number, at, fields, table, totals, footer, titleSize)],
            ReportPrinting.DefaultPrinter(), $"{title} {number}".Trim());
        if (error is null) return true;
        if (owner is not null) MessageWindow.ShowWarning(owner, "Print", $"The document could not be printed.\n\n{error}");
        return false;
    }

    /// <summary>Builds the slip page; public so a preview can show the same thing.</summary>
    public static FrameworkElement Slip(string title, string number, DateTime at,
        IReadOnlyList<(string Label, string Value)> fields, SlipTable? table,
        IReadOnlyList<(string Label, string Value)>? totals, string? footer, double titleSize = 15)
    {
        var page = new StackPanel { Width = SlipWidth, Margin = new Thickness(10), Background = Brushes.White };
        TextElement(page, title, titleSize, FontWeights.Bold, TextAlignment.Center);
        if (number.Length > 0) TextElement(page, number, titleSize > 20 ? titleSize : 12, FontWeights.Bold, TextAlignment.Center);
        TextElement(page, at.ToString("dd/MM/yyyy hh:mm tt", CultureInfo.CurrentCulture), 11, FontWeights.Normal, TextAlignment.Center);
        Rule(page);
        foreach (var (label, value) in fields.Where(f => !string.IsNullOrWhiteSpace(f.Value))) Pair(page, label, value, FontWeights.Normal);
        if (table is { Rows.Count: > 0 })
        {
            Rule(page);
            var grid = new Grid();
            for (var c = 0; c < table.Headers.Count; c++)
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = c == 0 ? new GridLength(1, GridUnitType.Star) : GridLength.Auto });
            AddRow(grid, table.Headers.Select(h => h.TrimStart('>')).ToList(), table.Headers, FontWeights.Bold);
            foreach (var row in table.Rows) AddRow(grid, row, table.Headers, FontWeights.Normal);
            page.Children.Add(grid);
        }
        if (totals is { Count: > 0 })
        {
            Rule(page);
            foreach (var (label, value) in totals) Pair(page, label, value, FontWeights.Bold);
        }
        if (!string.IsNullOrWhiteSpace(footer))
        {
            Rule(page);
            TextElement(page, footer, 11, FontWeights.Normal, TextAlignment.Center);
        }
        page.Measure(new Size(SlipWidth + 20, double.PositiveInfinity));
        page.Arrange(new Rect(page.DesiredSize));
        return page;
    }

    private static void AddRow(Grid grid, IReadOnlyList<string> cells, IReadOnlyList<string> headers, FontWeight weight)
    {
        var r = grid.RowDefinitions.Count;
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        for (var c = 0; c < cells.Count && c < headers.Count; c++)
        {
            var cell = new TextBlock
            {
                Text = cells[c], FontSize = 11, FontWeight = weight, TextWrapping = c == 0 ? TextWrapping.Wrap : TextWrapping.NoWrap,
                TextAlignment = headers[c].StartsWith('>') ? TextAlignment.Right : TextAlignment.Left,
                Margin = new Thickness(c == 0 ? 0 : 6, 1, 0, 1),
            };
            Grid.SetRow(cell, r);
            Grid.SetColumn(cell, c);
            grid.Children.Add(cell);
        }
    }

    private static void Pair(Panel page, string label, string value, FontWeight weight)
    {
        var row = new DockPanel { Margin = new Thickness(0, 1, 0, 1) };
        var v = new TextBlock { Text = value, FontSize = 11, FontWeight = weight, TextAlignment = TextAlignment.Right, TextWrapping = TextWrapping.Wrap, MaxWidth = SlipWidth * 0.6 };
        DockPanel.SetDock(v, Dock.Right);
        row.Children.Add(v);
        row.Children.Add(new TextBlock { Text = label, FontSize = 11, FontWeight = weight });
        page.Children.Add(row);
    }

    private static void TextElement(Panel page, string text, double size, FontWeight weight, TextAlignment align) =>
        page.Children.Add(new TextBlock { Text = text, FontSize = size, FontWeight = weight, TextAlignment = align, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 1, 0, 1) });

    private static void Rule(Panel page) =>
        page.Children.Add(new Border { Height = 1, Background = Brushes.Black, Margin = new Thickness(0, 4, 0, 4) });

    public static string Money(decimal value) => value.ToString("N2", CultureInfo.CurrentCulture);
    public static string Qty(decimal value) => value.ToString("0.###", CultureInfo.CurrentCulture);
}
