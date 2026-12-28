using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>
/// "Format And Printer Setting" (live original, live_parity/STEP0/Q2_15_paynow_print_1.png): shown by Pay Now > Save &amp;
/// Print when "Ask For Print Format And Printer On Every Print" is on. Three rows of report format and printer, or "Do not
/// print"; Apply (F8) / Cancel. Built in code.
/// </summary>
public sealed class FormatPrinterWindow : DialogBase
{
    private readonly List<(RadioButton Pick, TextBox Format, ComboBox Printer)> _rows = [];
    private readonly RadioButton _none = new() { Content = "Do not print", GroupName = "format" };

    public FormatPrinterWindow(StoreData store, string format, string printer)
    {
        Title = "Format And Printer Setting";
        FontSize = 11;
        Background = Brushes.White;
        var formats = store.Reports.Reports.Where(r => r is { IsActive: true, HasLayout: true, Source: "invoice", IsText: false })
            .Select(r => new FormatRow(r.Name)).OrderBy(r => r.Name).ToList();
        var printers = ReportPrinting.Printers();

        var grid = new Grid { Margin = new Thickness(12, 8, 12, 8) };
        foreach (var width in new[] { 34.0, 250, 16, 330 }) grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(width) });
        for (var r = 0; r < 5; r++) grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(32) });
        At(grid, new TextBlock { Text = "Select Format :" }, 0, 1);
        At(grid, new TextBlock { Text = "Select Printer :" }, 0, 3);
        for (var r = 0; r < 3; r++)
        {
            var pick = new RadioButton { GroupName = "format", IsChecked = r == 0 };
            var box = new TextBox { Text = format, IsReadOnly = true, Width = 210, Height = 20, VerticalContentAlignment = VerticalAlignment.Center };
            var browse = new Button { Content = "...", Width = 26, Height = 20, Margin = new Thickness(4, 0, 0, 0) };
            browse.SetResourceReference(StyleProperty, "WinButton");
            browse.Click += (_, _) =>
            {
                var picker = new PickerWindow("Select Format", [new ReportColumn("Name", "Name", 330)], formats,
                    o => ((FormatRow)o).Name, box.Text) { Owner = this };
                if (picker.ShowDialog() == true && picker.SelectedName is { } name) box.Text = name;
            };
            var printerBox = new ComboBox { ItemsSource = printers, SelectedItem = printer, Height = 22 };
            var formatCell = new StackPanel { Orientation = Orientation.Horizontal };
            formatCell.Children.Add(box);
            formatCell.Children.Add(browse);
            At(grid, pick, r + 1, 0);
            At(grid, formatCell, r + 1, 1);
            At(grid, printerBox, r + 1, 3);
            _rows.Add((pick, box, printerBox));
        }
        At(grid, _none, 4, 0);
        Grid.SetColumnSpan(_none, 2);

        var apply = new Button { Content = "Apply (F8)", Width = 75, Height = 23 };
        apply.SetResourceReference(StyleProperty, "GreenBevelButton");
        apply.Click += Accept_Click;
        var cancel = new Button { Content = "Cancel", Width = 75, Height = 23, Margin = new Thickness(10, 0, 0, 0), IsCancel = true };
        cancel.SetResourceReference(StyleProperty, "GreenBevelButton");
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 8, 0, 0) };
        buttons.Children.Add(apply);
        buttons.Children.Add(cancel);

        var content = new StackPanel { Margin = new Thickness(8) };
        content.Children.Add(new GroupBox { Header = "Printing Format", Content = grid });
        content.Children.Add(buttons);
        SizeToContent = SizeToContent.WidthAndHeight;
        Content = content;
    }

    /// <summary>The report and printer to use; null when "Do not print" was chosen.</summary>
    public (string Format, string Printer)? Choice { get; private set; }

    protected override void Accept()
    {
        var row = _rows.FirstOrDefault(r => r.Pick.IsChecked == true);
        Choice = row.Pick is null ? null : (row.Format.Text, row.Printer.SelectedItem as string ?? "");
        DialogResult = true;
    }

    private static void At(Grid grid, FrameworkElement element, int row, int column)
    {
        element.VerticalAlignment = VerticalAlignment.Center;
        Grid.SetRow(element, row);
        Grid.SetColumn(element, column);
        grid.Children.Add(element);
    }

    private sealed record FormatRow(string Name);
}
