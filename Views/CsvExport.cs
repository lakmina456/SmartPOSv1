using System.Collections;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows;
using Microsoft.Win32;

namespace SmartPOSv1.Views;

/// <summary>
/// "Export to Excel" of the Set-Up managers added for folders 09-13: writes the listed rows as a CSV file (which
/// Excel opens), one column per <see cref="ReportColumn"/>, read by property path.
/// </summary>
public static class CsvExport
{
    public static void Save(Window owner, string title, string fileName, IReadOnlyList<ReportColumn> columns, IEnumerable rows)
    {
        var list = rows.Cast<object>().ToList();
        if (list.Count == 0)
        {
            MessageWindow.ShowInfo(owner, title, "There is nothing to export.");
            return;
        }
        var dialog = new SaveFileDialog { Title = title, FileName = fileName, Filter = "CSV file (*.csv)|*.csv" };
        if (dialog.ShowDialog(owner) != true) return;
        var sb = new StringBuilder();
        sb.AppendLine(string.Join(",", columns.Select(c => Csv(c.Header))));
        foreach (var row in list)
            sb.AppendLine(string.Join(",", columns.Select(c => Csv(ValueOf(row, c)))));
        try
        {
            File.WriteAllText(dialog.FileName, sb.ToString(), Encoding.UTF8);
            MessageWindow.ShowInfo(owner, title, $"{list.Count} row(s) written to {dialog.FileName}.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageWindow.ShowWarning(owner, title, $"The file could not be written: {ex.Message}");
        }
    }

    private static string ValueOf(object row, ReportColumn column)
    {
        object? value = row;
        foreach (var part in column.Path.Split('.'))
            value = value?.GetType().GetProperty(part)?.GetValue(value);
        return value switch
        {
            null => "",
            decimal d => d.ToString(column.Format is { } f && !f.StartsWith('N') ? f : "0.00", CultureInfo.InvariantCulture),
            DateTime t => t.ToString(column.Format ?? "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture),
            bool b => b ? "Yes" : "No",
            _ => value.ToString() ?? "",
        };
    }

    private static string Csv(string value) =>
        value.IndexOfAny([',', '"', '\n']) >= 0 ? $"\"{value.Replace("\"", "\"\"")}\"" : value;
}
