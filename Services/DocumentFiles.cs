using System.Globalization;
using System.IO;
using System.Windows;
using System.Xml;
using System.Xml.Linq;
using SmartPOSv1.Models;
using SmartPOSv1.Views;

namespace SmartPOSv1.Services;

/// <summary>
/// Business Location > File Setting (tutorial D366): a saved sales invoice or sales return is also written to a file, a PDF
/// unless the File Path Template ends in ".xml". [InvNumber] (or [Number]) in the template is the document number.
/// A file that cannot be written gives the reason back; the document stays saved.
/// </summary>
public static class DocumentFiles
{
    public static readonly string[] NumberTokens = ["[InvNumber]", "[Number]"];

    public static string? SaveInvoice(StoreData store, SavedInvoice invoice)
    {
        var location = store.LocationNamed(invoice.BusinessLocation);
        if (!location.SaveInvoiceAsFile) return null;
        return Write(location.InvoiceFilePathTemplate, invoice.Number, path =>
        {
            if (IsXml(path))
            {
                Xml("SalesInvoice", ReportQueries.InvoiceRecords(store, invoice)).Save(path);
                return;
            }
            var report = store.Reports.Find(location.InvoiceReportFormat) is { HasLayout: true, IsText: false, Source: "invoice" } chosen
                ? chosen : ReportRunner.InvoiceReport(store, invoice.BusinessLocation)
                    ?? throw new InvalidOperationException("There is no active sales invoice report with a layout.");
            var records = ReportQueries.InvoiceRecords(store, invoice);
            PdfFile.Write(path, ReportRunner.Render(store, report, records, null));
        });
    }

    public static string? SaveReturn(StoreData store, SalesReturnRecord record, BusinessLocation location, ReturnSlip slip)
    {
        if (!location.SaveSalesReturnAsFile) return null;
        return Write(location.SalesReturnFilePathTemplate, record.Number, path =>
        {
            if (IsXml(path))
            {
                var rows = slip.Table.Rows.Select(row => (IReadOnlyDictionary<string, object?>)slip.Table.Headers
                    .Select((h, i) => Field(h.TrimStart('>'), row[i]))
                    .Concat([Field("Number", record.Number), Field("Date", record.Date)])
                    .Concat(slip.Fields.Concat(slip.Totals).Select(p => Field(p.Label, p.Value)))
                    .ToDictionary(p => p.Name, p => p.Value)).ToList();
                Xml("SalesReturn", rows).Save(path);
                return;
            }
            PdfFile.Write(path, [DocumentPrint.Slip("SALES RETURN", record.Number, record.Date, slip.Fields, slip.Table, slip.Totals, slip.Footer)]);
        });
    }

    private static (string Name, object? Value) Field(string name, object value) => (name, value);

    private static bool IsXml(string path) => Path.GetExtension(path).Equals(".xml", StringComparison.OrdinalIgnoreCase);

    private static string? Write(string template, string number, Action<string> write)
    {
        var safe = string.Join("_", number.Split(Path.GetInvalidFileNameChars()));
        var path = NumberTokens.Aggregate(template.Trim(), (p, token) => p.Replace(token, safe, StringComparison.OrdinalIgnoreCase));
        try
        {
            if (!Path.IsPathFullyQualified(path)) return $"File Path Template \"{template}\" is not a full path, for example C:\\Invoices\\Invoice[InvNumber].";
            if (!IsXml(path) && !Path.GetExtension(path).Equals(".pdf", StringComparison.OrdinalIgnoreCase)) path += ".pdf";
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            write(path);
            return null;
        }
        catch (Exception ex)
        {
            return $"{path}\n{ex.Message}";
        }
    }

    private static XDocument Xml(string root, IReadOnlyList<IReadOnlyDictionary<string, object?>> records) =>
        new(new XElement(root, records.Select(r => new XElement("Record",
            r.Select(f => new XElement(XmlConvert.EncodeLocalName(f.Key), Convert.ToString(f.Value, CultureInfo.InvariantCulture)))))));
}

/// <summary>The parts of a sales return slip, printed and saved as a file from the same data.</summary>
public sealed record ReturnSlip(IReadOnlyList<(string Label, string Value)> Fields, DocumentPrint.SlipTable Table,
    IReadOnlyList<(string Label, string Value)> Totals, string? Footer);
