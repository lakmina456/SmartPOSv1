using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace SmartPOSv1.Views;

/// <summary>
/// Show Invoice KOTs / Show All KOTs shell (Sales Invoice Manager).
/// Original with no selection: Information "Please Select Invoice to Clone".
/// With a selection and no KOT module data: empty grid, Total Records : 0.
/// Layout mirrors other small list dialogs (search row + HdListGrid + Close).
/// </summary>
public sealed class KotListWindow : DialogBase
{
    public KotListWindow(string title, string? invoiceNumber)
    {
        Title = title;
        Width = 720;
        Height = 420;
        SizeToContent = SizeToContent.Manual;

        var hint = new TextBlock
        {
            Text = invoiceNumber is { Length: > 0 }
                ? $"KOTs for invoice {invoiceNumber}"
                : "All KOTs",
            Margin = new Thickness(0, 0, 0, 6),
        };

        var grid = new DataGrid
        {
            FontSize = 13,
            RowHeight = 28,
            ColumnHeaderHeight = 32,
            IsReadOnly = true,
            CanUserAddRows = false,
            AutoGenerateColumns = false,
        };
        grid.SetResourceReference(StyleProperty, "HdListGrid");
        grid.Columns.Add(new DataGridTextColumn { Header = "KOT Number", Width = 140, Binding = new Binding("Number") });
        grid.Columns.Add(new DataGridTextColumn { Header = "KOT Date", Width = 140, Binding = new Binding("DateText") });
        grid.Columns.Add(new DataGridTextColumn { Header = "Invoice Number", Width = 160, Binding = new Binding("InvoiceNumber") });
        grid.Columns.Add(new DataGridTextColumn { Header = "Status", Width = 120, Binding = new Binding("Status") });
        grid.Columns.Add(new DataGridTextColumn { Header = "Items", Width = 80, Binding = new Binding("ItemCount") });
        grid.ItemsSource = Array.Empty<object>();

        var records = new TextBlock
        {
            Text = "Total Records : 0",
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
        };
        var close = new Button { Content = "Close", MinWidth = 72, IsCancel = true };
        close.SetResourceReference(StyleProperty, "DialogButton");
        close.Click += (_, _) => DialogResult = false;
        var footer = new Grid { Margin = new Thickness(0, 8, 0, 0) };
        footer.Children.Add(records);
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        buttons.Children.Add(close);
        footer.Children.Add(buttons);

        var root = new DockPanel { Margin = new Thickness(8) };
        DockPanel.SetDock(hint, Dock.Top);
        DockPanel.SetDock(footer, Dock.Bottom);
        root.Children.Add(hint);
        root.Children.Add(footer);
        root.Children.Add(grid);
        Content = root;
    }

    protected override void Accept() => DialogResult = false;
}
