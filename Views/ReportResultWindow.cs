using System.Data;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;

namespace SmartPOSv1.Views;

/// <summary>
/// Report Result (14_Reports/0133): the rows of a report without a layout in a plain grid, with a "Save" menu that
/// writes them to a file Excel opens. The title bar shows the report's name. Esc closes.
/// Built in code, so it has no XAML file.
/// </summary>
public sealed class ReportResultWindow : Window
{
    private readonly DataTable _table;

    public ReportResultWindow(string title, DataTable table)
    {
        _table = table;
        Title = title;
        Width = 760;
        Height = 480;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        FontFamily = (FontFamily)FindResource("UiFont");
        FontSize = 12;

        var menu = new Menu();
        var save = new MenuItem { Header = "_Save" };
        save.Click += (_, _) => SaveCsv(this, Title, _table);
        menu.Items.Add(save);

        var grid = new DataGrid
        {
            ItemsSource = table.DefaultView,
            AutoGenerateColumns = true,
            IsReadOnly = true,
            CanUserAddRows = false,
            HeadersVisibility = DataGridHeadersVisibility.All,
            GridLinesVisibility = DataGridGridLinesVisibility.All,
            SelectionUnit = DataGridSelectionUnit.CellOrRowHeader,
            Background = SystemColors.AppWorkspaceBrush,
            RowHeaderWidth = 18,
        };
        grid.AutoGeneratingColumn += (_, e) =>
        {
            if (e.PropertyType == typeof(decimal) && e.Column is DataGridTextColumn text && text.Binding is System.Windows.Data.Binding binding)
            {
                binding.StringFormat = "0.00";
                text.ElementStyle = new Style(typeof(TextBlock)) { Setters = { new Setter(TextBlock.TextAlignmentProperty, TextAlignment.Right) } };
            }
            else if (e.PropertyType == typeof(DateTime) && e.Column is DataGridTextColumn date && date.Binding is System.Windows.Data.Binding dateBinding)
            {
                dateBinding.StringFormat = "dd/MM/yyyy";
            }
        };

        var root = new DockPanel();
        DockPanel.SetDock(menu, Dock.Top);
        root.Children.Add(menu);
        root.Children.Add(grid);
        Content = root;
        PreviewKeyDown += (_, e) =>
        {
            if (e.Key != System.Windows.Input.Key.Escape) return;
            Close();
            e.Handled = true;
        };
    }

    /// <summary>Writes the table as a CSV file (opens in Excel).</summary>
    public static void SaveCsv(Window owner, string title, DataTable table)
    {
        if (table.Rows.Count == 0)
        {
            MessageWindow.ShowInfo(owner, title, "There is nothing to save.");
            return;
        }
        var dialog = new SaveFileDialog { Title = title, FileName = $"{title}.csv", Filter = "CSV file (*.csv)|*.csv" };
        if (dialog.ShowDialog(owner) != true) return;
        var sb = new StringBuilder();
        var columns = table.Columns.Cast<DataColumn>().ToList();
        sb.AppendLine(string.Join(",", columns.Select(c => Csv(c.ColumnName))));
        foreach (DataRow row in table.Rows)
            sb.AppendLine(string.Join(",", columns.Select(c => Csv(row[c] switch
            {
                DBNull => "",
                decimal d => d.ToString("0.00", CultureInfo.InvariantCulture),
                DateTime t => t.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
                var v => Convert.ToString(v, CultureInfo.InvariantCulture) ?? "",
            }))));
        try
        {
            File.WriteAllText(dialog.FileName, sb.ToString(), Encoding.UTF8);
            MessageWindow.ShowInfo(owner, title, $"{table.Rows.Count} row(s) written to {dialog.FileName}.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageWindow.ShowWarning(owner, title, $"The file could not be written: {ex.Message}");
        }
    }

    private static string Csv(string value) =>
        value.IndexOfAny([',', '"', '\n']) >= 0 ? $"\"{value.Replace("\"", "\"\"")}\"" : value;
}
