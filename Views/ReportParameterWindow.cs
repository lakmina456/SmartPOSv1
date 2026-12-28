using System.Data;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>
/// Running a report, from the Report Manager's Run tile (14_Reports/0101, 0132) or from the invoice screens' Print
/// tiles. A report with a layout previews in the Print Preview (0102) and prints on the chosen printer; a report without
/// one previews in the Report Result grid (0133) and prints on the A4 grid layout.
/// </summary>
public static class ReportRunner
{
    /// <summary>Opens Set Parameter Values (or Choose Report Action when the report asks for nothing).</summary>
    public static void Run(Window owner, StoreData store, ReportDefinition report, CashRegisterInfo? register, string? invoiceNumber = null) =>
        new ReportParameterWindow(store, report, register, invoiceNumber) { Owner = owner }.ShowDialog();

    /// <summary>
    /// The report the invoice screens print a bill with: the Sales Invoice format of the location's Printer Setting when it
    /// names an active invoice report with a layout, else the default invoice report.
    /// </summary>
    public static ReportDefinition? InvoiceReport(StoreData store, string? location = null) =>
        location is not null && store.Reports.Find(store.ReportFormatFor(location, PrinterSetting.SalesInvoice))
            is { IsActive: true, HasLayout: true, Source: "invoice", IsText: false } own ? own
        : store.Reports.Find(ReportCatalog.DefaultInvoiceReport) is { IsActive: true, HasLayout: true } report ? report
        : store.Reports.Reports.FirstOrDefault(r => r is { IsActive: true, HasLayout: true, Source: "invoice", IsText: false });

    /// <summary>
    /// Print Original Invoice (F8 of the invoice details, the Print tile of Sales Invoices).
    /// The reprint goes straight to the default printer, as the sale does (live original, 28 Dec 2026, question Q5).
    /// </summary>
    public static void PrintInvoice(Window owner, StoreData store, SavedInvoice invoice)
    {
        if (InvoiceReport(store, invoice.BusinessLocation) is not { } report)
        {
            MessageWindow.ShowWarning(owner, "Print", "There is no active sales invoice report with a layout. Activate one in Set-Up > Reports.");
            return;
        }
        Print(owner, store, report, invoice.Number, ReportPrinting.DefaultPrinter());
    }

    /// <summary>Opens the invoice straight in the Print Preview with the default invoice report (billing's Print option).</summary>
    public static void PreviewInvoice(Window owner, StoreData store, SavedInvoice invoice)
    {
        if (InvoiceReport(store, invoice.BusinessLocation) is not { } report) return;
        string printer = ReportPrinting.DefaultPrinter();
        Preview(owner, store, report, invoice.Number, printer);
    }

    /// <summary>Download Pdf of Sales Invoices: the default invoice report printed to "Microsoft Print to PDF".</summary>
    public static void PdfInvoice(Window owner, StoreData store, SavedInvoice invoice)
    {
        if (InvoiceReport(store, invoice.BusinessLocation) is not { } report)
        {
            MessageWindow.ShowWarning(owner, "Download Pdf", "There is no active sales invoice report with a layout. Activate one in Set-Up > Reports.");
            return;
        }
        if (!ReportPrinting.Printers().Contains(ReportPrinting.PdfPrinter))
        {
            MessageWindow.ShowWarning(owner, "Download Pdf", $"\"{ReportPrinting.PdfPrinter}\" is not installed, so the invoice cannot be saved as a PDF file.");
            return;
        }
        Print(owner, store, report, invoice.Number, ReportPrinting.PdfPrinter);
    }

    /// <summary>The report's records for the given parameter value, or null with the reason.</summary>
    public static (IReadOnlyList<IReadOnlyDictionary<string, object?>>? Records, DataTable? Table, string? Error) Data(
        StoreData store, ReportDefinition report, string parameter)
    {
        if (report.Kind == ReportKind.Sticker)
        {
            // Run on its own, a sticker design shows one sticker of each item for sale (the reference never shows this).
            var sample = new StickerSheetSetting { Name = report.Name, DesignName = report.Name };
            var n = 1;
            foreach (var item in store.Catalog.ForSale().Take(12)) sample.Lines.Add(new StickerLine { SNo = n++, Item = item });
            return (ReportQueries.StickerRecords(sample), null, null);
        }
        if (report.Source == "invoice")
        {
            if (parameter.Trim().Length == 0) return (null, null, $"Enter the {report.Parameters.FirstOrDefault()?.Name ?? "Sales Invoice Number"}.");
            if (store.FindInvoice(parameter.Trim()) is not { } invoice) return (null, null, $"The sales invoice \"{parameter.Trim()}\" was not found.");
            return (ReportQueries.InvoiceRecords(store, invoice), null, null);
        }
        var table = ReportQueries.Table(store, report);
        return (ReportQueries.Records(table), table, null);
    }

    /// <summary>Pages of the report: its own layout, or the A4 grid layout for a grid report.</summary>
    public static IReadOnlyList<FrameworkElement> Render(StoreData store, ReportDefinition report, IReadOnlyList<IReadOnlyDictionary<string, object?>> records, DataTable? table)
    {
        if (report.Kind == ReportKind.Sticker)
        {
            var setting = new StickerSheetSetting { Name = report.Name, DesignName = report.Name };
            return ReportRenderer.RenderStickers(LayoutDocument.Parse(report.LayoutXml), setting, records);
        }
        var xml = report.HasLayout ? report.LayoutXml
            : ReportLayouts.Grid(table?.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToList() ?? ReportQueries.ColumnsOf(store, report));
        return ReportRenderer.Render(LayoutDocument.Parse(xml), records, report.Name);
    }

    /// <summary>Preview Report: the Print Preview for a report with a layout, the Report Result grid otherwise. Returns false when it could not run.</summary>
    public static bool Preview(Window owner, StoreData store, ReportDefinition report, string parameter, string printer)
    {
        var (records, table, error) = Data(store, report, parameter);
        if (records is null)
        {
            MessageWindow.ShowWarning(owner, report.Name, error ?? "The report could not run.");
            return false;
        }
        report.LastRunDate = DateTime.Now;
        store.PersistReport(report);
        if (!report.HasLayout && table is not null)
        {
            new ReportResultWindow(report.Name, table) { Owner = owner }.ShowDialog();
            return true;
        }
        try
        {
            Render(store, report, records, table); // fails here, not inside the preview, when the layout is broken
        }
        catch (LayoutException ex)
        {
            MessageWindow.ShowWarning(owner, report.Name, ex.Message);
            return false;
        }
        new PrintPreviewWindow(report.Name, () => Render(store, report, records, table), printer) { Owner = owner }.ShowDialog();
        return true;
    }

    /// <summary>Print Report: straight to the chosen printer.</summary>
    public static bool Print(Window owner, StoreData store, ReportDefinition report, string parameter, string printer)
    {
        var (records, table, error) = Data(store, report, parameter);
        if (records is null)
        {
            MessageWindow.ShowWarning(owner, report.Name, error ?? "The report could not run.");
            return false;
        }
        report.LastRunDate = DateTime.Now;
        store.PersistReport(report);
        string? failed;
        try
        {
            failed = ReportPrinting.Print(() => Render(store, report, records, table), printer, report.Name);
        }
        catch (LayoutException ex)
        {
            failed = ex.Message;
        }
        if (failed is not null)
        {
            MessageWindow.ShowWarning(owner, report.Name, $"The report was not printed. {failed}");
            return false;
        }
        return true;
    }
}

/// <summary>
/// Set Parameter Values (14_Reports/0101, 15_XML4_Invoice_Format_Test/0128) and, for a report without parameters,
/// Choose Report Action (14_Reports/0132): five small tiles (PDF, Excel, e-mail PDF, TXT, SMS), one row per parameter
/// with its "..." picker, the Printer combo and Preview Report / Print Report / Cancel. Enter previews, F8 prints.
/// Built in code, so it has no XAML file.
/// </summary>
public sealed class ReportParameterWindow : DialogBase
{
    private readonly StoreData _store;
    private readonly ReportDefinition _report;
    private readonly CashRegisterInfo? _register;
    private readonly TextBox? _parameter;
    private readonly ComboBox _printer;

    public ReportParameterWindow(StoreData store, ReportDefinition report, CashRegisterInfo? register, string? value = null)
    {
        _store = store;
        _report = report;
        _register = register;
        Title = report.Parameters.Count > 0 ? "Set Parameter Values" : "Choose Report Action";

        var tiles = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 6) };
        tiles.Children.Add(SmallTile("rp_pdf", "Export To Pdf", (_, _) => ExportPdf(), true));
        tiles.Children.Add(SmallTile("rp_excel", "Export To Excel", (_, _) => ExportExcel(), true));
        tiles.Children.Add(SmallTile("rp_mail_pdf", "Email Pdf", (_, _) => MessageWindow.ShowInfo(this, Title, "Sending a report by e-mail is not built yet."), true));
        tiles.Children.Add(SmallTile("rp_txt", "Export To Text File", (_, _) => ExportText(), report.IsText));
        tiles.Children.Add(SmallTile("rp_sms", "Send SMS", null, false));

        var fields = new Grid();
        fields.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        fields.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        fields.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var row = 0;
        foreach (var parameter in report.Parameters.Take(1))
        {
            fields.RowDefinitions.Add(new RowDefinition { Height = new GridLength(24) });
            AddAt(fields, new TextBlock { Text = $"{parameter.Name} :", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 6, 0) }, row, 0);
            _parameter = new TextBox { Text = value ?? "", Width = 150, VerticalContentAlignment = VerticalAlignment.Center };
            _parameter.SetResourceReference(StyleProperty, "FormBox");
            AddAt(fields, _parameter, row, 1);
            var browse = new Button { Content = "...", Width = 24, Margin = new Thickness(3, 0, 0, 0), ToolTip = $"Pick the {parameter.Name}" };
            browse.SetResourceReference(StyleProperty, "WinButton");
            browse.Click += (_, _) => Browse();
            AddAt(fields, browse, row, 2);
            row++;
        }
        fields.RowDefinitions.Add(new RowDefinition { Height = new GridLength(26) });
        AddAt(fields, new TextBlock { Text = "Printer :", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 6, 0) }, row, 0);
        _printer = new ComboBox { Height = 21, MinWidth = 180, VerticalContentAlignment = VerticalAlignment.Center };
        var printers = ReportPrinting.Printers();
        foreach (var name in printers) _printer.Items.Add(name);
        var preferred = ReportPrinting.DefaultPrinter();
        _printer.SelectedItem = printers.Contains(preferred) ? preferred : printers.FirstOrDefault();
        AddAt(fields, _printer, row, 1);
        Grid.SetColumnSpan(_printer, 2);

        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 8, 0, 0) };
        buttons.Children.Add(Plain("Preview Report", (_, _) => PreviewReport(), isDefault: true));
        buttons.Children.Add(Plain("Print Report", (_, _) => Accept()));
        var cancel = Plain("Cancel", null);
        cancel.IsCancel = true;
        buttons.Children.Add(cancel);

        var root = new StackPanel { Margin = new Thickness(8), MinWidth = 330 };
        root.Children.Add(tiles);
        root.Children.Add(fields);
        root.Children.Add(buttons);
        Content = root;
        Loaded += (_, _) =>
        {
            if (_parameter is not null)
            {
                _parameter.Focus();
                _parameter.SelectAll();
            }
        };
    }

    private string Parameter => _parameter?.Text ?? "";
    private string Printer => _printer.SelectedItem as string ?? "";

    /// <summary>F8 / Print Report.</summary>
    protected override void Accept()
    {
        if (ReportRunner.Print(this, _store, _report, Parameter, Printer)) DialogResult = true;
    }

    private void PreviewReport() => ReportRunner.Preview(this, _store, _report, Parameter, Printer);

    private void Browse()
    {
        if (_report.Source != "invoice")
        {
            MessageWindow.ShowInfo(this, Title, "This parameter has no list to pick from. Type its value.");
            return;
        }
        var register = _register ?? _store.Locations.SelectMany(l => l.Registers).FirstOrDefault();
        if (register is null) return;
        var picker = new SalesInvoiceManagerWindow(new SalesInvoiceManagerContext(_store, [], register), isPicker: true) { Owner = this };
        if (picker.ShowDialog() == true && picker.SelectedInvoice is { } invoice && _parameter is not null) _parameter.Text = invoice.Number;
    }

    private void ExportPdf()
    {
        if (!ReportPrinting.Printers().Contains(ReportPrinting.PdfPrinter))
        {
            MessageWindow.ShowWarning(this, Title, $"\"{ReportPrinting.PdfPrinter}\" is not installed, so the report cannot be saved as a PDF file.");
            return;
        }
        ReportRunner.Print(this, _store, _report, Parameter, ReportPrinting.PdfPrinter);
    }

    private void ExportExcel()
    {
        var (records, table, error) = ReportRunner.Data(_store, _report, Parameter);
        if (records is null)
        {
            MessageWindow.ShowWarning(this, Title, error ?? "The report could not run.");
            return;
        }
        ReportResultWindow.SaveCsv(this, _report.Name, table ?? ToTable(records));
    }

    private void ExportText()
    {
        var (records, table, error) = ReportRunner.Data(_store, _report, Parameter);
        if (records is null)
        {
            MessageWindow.ShowWarning(this, Title, error ?? "The report could not run.");
            return;
        }
        var dialog = new SaveFileDialog { Title = Title, FileName = $"{_report.Name}.txt", Filter = "Text file (*.txt)|*.txt" };
        if (dialog.ShowDialog(this) != true) return;
        try
        {
            File.WriteAllText(dialog.FileName, ReportPrinting.PlainText(ReportRunner.Render(_store, _report, records, table)), Encoding.UTF8);
            _report.LastRunDate = DateTime.Now;
            _store.PersistReport(_report);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or LayoutException)
        {
            MessageWindow.ShowWarning(this, Title, $"The file could not be written: {ex.Message}");
        }
    }

    /// <summary>Records of a layout report as a table (one column per field), for Export To Excel.</summary>
    private static DataTable ToTable(IReadOnlyList<IReadOnlyDictionary<string, object?>> records)
    {
        var table = new DataTable();
        foreach (var key in records.SelectMany(r => r.Keys).Distinct(StringComparer.OrdinalIgnoreCase))
            table.Columns.Add(key, typeof(string));
        foreach (var record in records)
            table.Rows.Add(table.Columns.Cast<DataColumn>().Select(c => (object)(record.TryGetValue(c.ColumnName, out var v) ? Convert.ToString(v, System.Globalization.CultureInfo.CurrentCulture) ?? "" : "")).ToArray());
        return table;
    }

    private static void AddAt(Grid grid, UIElement element, int row, int column)
    {
        Grid.SetRow(element, row);
        Grid.SetColumn(element, column);
        grid.Children.Add(element);
    }

    private static Button Plain(string text, RoutedEventHandler? click, bool isDefault = false)
    {
        var button = new Button { Content = text, IsDefault = isDefault };
        button.SetResourceReference(StyleProperty, "PlainButton");
        if (click is not null) button.Click += click;
        return button;
    }

    /// <summary>A 26 px tile with its picture greyed out when disabled.</summary>
    internal static Button SmallTile(string icon, string toolTip, RoutedEventHandler? click, bool enabled, double size = 26)
    {
        var on = new BitmapImage(new Uri($"pack://application:,,,/Assets/Toolbar/{icon}.png"));
        var off = new BitmapImage(new Uri($"pack://application:,,,/Assets/Toolbar/{icon}_off.png"));
        var image = new Image { Source = enabled ? on : off, Stretch = Stretch.Uniform };
        RenderOptions.SetBitmapScalingMode(image, BitmapScalingMode.HighQuality);
        var tile = new Button
        {
            Content = image, Width = size, Height = size, Padding = new Thickness(0), Margin = new Thickness(0, 0, 3, 0),
            BorderThickness = new Thickness(0), Background = Brushes.Transparent, ToolTip = toolTip, IsEnabled = enabled,
            Cursor = Cursors.Hand, Focusable = false,
        };
        ToolTipService.SetShowOnDisabled(tile, true);
        tile.IsEnabledChanged += (_, e) => image.Source = (bool)e.NewValue ? on : off;
        if (click is not null) tile.Click += click;
        return tile;
    }
}
