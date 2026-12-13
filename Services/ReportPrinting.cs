using System.Printing;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace SmartPOSv1.Services;

/// <summary>
/// Sends rendered report pages to a Windows printer: the Printer combo of Set Parameter Values (14_Reports/0101) and of
/// the Sticker Sheet Setting (16_Barcode_Printing/0135) lists the printers Windows has, "Microsoft Print to PDF"
/// included, which is also how the PDF tile makes a PDF file.
/// </summary>
public static class ReportPrinting
{
    public const string PdfPrinter = "Microsoft Print to PDF";

    /// <summary>The printers Windows has, local and connected. Empty when the print spooler cannot be reached.</summary>
    public static IReadOnlyList<string> Printers()
    {
        try
        {
            using var server = new LocalPrintServer();
            return server.GetPrintQueues([EnumeratedPrintQueueTypes.Local, EnumeratedPrintQueueTypes.Connections])
                .Select(q => q.FullName).OrderBy(n => n, StringComparer.OrdinalIgnoreCase).ToList();
        }
        catch (Exception ex) when (ex is PrintSystemException or InvalidOperationException or UnauthorizedAccessException)
        {
            return [];
        }
    }

    public static string DefaultPrinter()
    {
        try
        {
            return LocalPrintServer.GetDefaultPrintQueue().FullName;
        }
        catch (Exception ex) when (ex is PrintSystemException or InvalidOperationException or UnauthorizedAccessException)
        {
            return "";
        }
    }

    /// <summary>
    /// Prints the pages on the named printer (the default printer when the name is empty). separateJobs prints each page
    /// as a job of its own ("Print each page as a separate Print Job", 16/0135). Returns null, or why it failed.
    /// </summary>
    public static string? Print(Func<IReadOnlyList<FrameworkElement>> render, string printer, string jobName, bool separateJobs = false)
    {
        try
        {
            using var server = new LocalPrintServer();
            var queue = printer.Length == 0
                ? LocalPrintServer.GetDefaultPrintQueue()
                : server.GetPrintQueues([EnumeratedPrintQueueTypes.Local, EnumeratedPrintQueueTypes.Connections])
                    .FirstOrDefault(q => string.Equals(q.FullName, printer, StringComparison.OrdinalIgnoreCase));
            if (queue is null) return $"The printer \"{printer}\" was not found.";
            var pages = render();
            if (pages.Count == 0) return "There is nothing to print.";
            var dialog = new PrintDialog { PrintQueue = queue };
            if (separateJobs)
            {
                for (var i = 0; i < pages.Count; i++)
                    dialog.PrintDocument(Document([pages[i]]).DocumentPaginator, $"{jobName} ({i + 1})");
            }
            else
            {
                dialog.PrintDocument(Document(pages).DocumentPaginator, jobName);
            }
            return null;
        }
        catch (Exception ex) when (ex is PrintSystemException or InvalidOperationException or UnauthorizedAccessException)
        {
            return ex.Message;
        }
    }

    /// <summary>The pages as one fixed document, each page its own size.</summary>
    public static FixedDocument Document(IReadOnlyList<FrameworkElement> pages)
    {
        var document = new FixedDocument();
        foreach (var page in pages)
        {
            var width = double.IsNaN(page.Width) ? 794 : page.Width;
            var height = double.IsNaN(page.Height) ? 1123 : page.Height;
            var fixedPage = new FixedPage { Width = width, Height = height, Background = Brushes.White };
            fixedPage.Children.Add(page);
            fixedPage.Measure(new Size(width, height));
            fixedPage.Arrange(new Rect(0, 0, width, height));
            document.Pages.Add(new PageContent { Child = fixedPage });
        }
        if (pages.Count > 0)
            document.DocumentPaginator.PageSize = new Size(((FixedPage)document.Pages[0].Child).Width, ((FixedPage)document.Pages[0].Child).Height);
        return document;
    }

    /// <summary>
    /// The text on the pages, line by line from top to bottom (the TXT tile of a text report, 14_Reports/0101): the
    /// texts that share a line are joined left to right.
    /// </summary>
    public static string PlainText(IReadOnlyList<FrameworkElement> pages)
    {
        var sb = new StringBuilder();
        foreach (var page in pages)
        {
            var items = new List<(double Y, double X, string Text)>();
            var size = new Size(double.IsNaN(page.Width) ? 794 : page.Width, double.IsNaN(page.Height) ? 1123 : page.Height);
            page.Measure(size);
            page.Arrange(new Rect(size));
            page.UpdateLayout();
            Collect(page, page, items);
            foreach (var line in items.GroupBy(i => Math.Round(i.Y / 6)).OrderBy(g => g.Key))
                sb.AppendLine(string.Join("  ", line.OrderBy(i => i.X).Select(i => i.Text)).TrimEnd());
            sb.AppendLine();
        }
        return sb.ToString().TrimEnd() + Environment.NewLine;
    }

    private static void Collect(FrameworkElement page, DependencyObject node, List<(double, double, string)> items)
    {
        if (node is TextBlock { Text.Length: > 0 } text)
        {
            var at = text.TranslatePoint(new Point(0, 0), page);
            items.Add((at.Y, at.X, text.Text));
            return;
        }
        foreach (var child in LogicalTreeHelper.GetChildren(node).OfType<DependencyObject>())
            Collect(page, child, items);
    }
}
