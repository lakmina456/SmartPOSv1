using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace SmartPOSv1.Views;

/// <summary>One column of a ListReportWindow: header, bound property, width, and whether it is a right-aligned number.</summary>
public sealed record ReportColumn(string Header, string Path, double Width, bool IsNumber = false, string? Format = null)
{
    private string? _format = Format;
    public string? Format { get => Services.DateFormatting.Localise(_format); init => _format = value; }
}

/// <summary>Read-only list used by the Item Manager's history tiles. Esc or F8 closes it.</summary>
public partial class ListReportWindow : DialogBase
{
    public ListReportWindow(string title, string heading, IReadOnlyList<ReportColumn> columns, IList rows)
    {
        InitializeComponent();
        Title = title;
        HeadingText.Text = heading;
        foreach (var c in columns)
        {
            var binding = new Binding(c.Path) { StringFormat = c.Format };
            ReportGrid.Columns.Add(new DataGridTextColumn
            {
                Header = c.Header,
                Width = c.Width,
                Binding = binding,
                ElementStyle = (Style)FindResource(c.IsNumber ? "NumberCell" : "TextCell"),
            });
        }
        ReportGrid.ItemsSource = rows;
        RecordsText.Text = $"Total Records : {rows.Count}";
        if (rows.Count > 0) ReportGrid.SelectedIndex = 0;
        Loaded += (_, _) => FocusGrid(ReportGrid);
    }

    protected override void Accept() => DialogResult = true;
}
