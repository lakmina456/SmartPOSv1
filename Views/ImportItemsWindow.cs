using System.Diagnostics;
using System.IO;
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
/// Import Data for Items (Set-Up > Items > Upload Items; live original and tutorials D652, 025, 150, 190): the two-line
/// banner, the template links (Excel 2007+, older Excel, column help, '|' text file), Select File with "...", Start Import,
/// the four options and two log panes (progress left, errors right). F8 starts the import, Esc closes.
/// </summary>
public sealed class ImportItemsWindow : DialogBase
{
    private readonly ItemImport _import;
    private readonly TextBox _file;
    private readonly CheckBox _noSuppliers, _noWarehouses, _specialChars, _ignoreErrors;
    private readonly TextBox _log, _errors;

    public ImportItemsWindow(ProductCatalog catalog, StoreData store, BusinessLocation location)
    {
        _import = new ItemImport(catalog, store, location);
        Title = "Import Data for Items";
        SizeToContent = SizeToContent.Manual;
        Width = 777;
        Height = 668;
        MinWidth = 640;
        MinHeight = 480;
        ResizeMode = ResizeMode.CanResizeWithGrip;
        SetResourceReference(FontFamilyProperty, "UiFont");
        FontSize = 13;

        var root = new Grid();
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(22) });

        // Banner: white, two centred lines, a line under it.
        var banner = new StackPanel { Background = Brushes.White, Margin = new Thickness(0) };
        banner.Children.Add(Centred("You can create many items in the system by uploading a Microsoft EXCEL file.", new Thickness(0, 8, 0, 0)));
        banner.Children.Add(Centred("If you do not have Excel installed, you can upload a text file with values separated by '|' characters.", new Thickness(0, 10, 0, 8)));
        var bannerBox = new Border { BorderThickness = new Thickness(0, 0, 0, 1), Child = banner };
        bannerBox.SetResourceReference(Border.BorderBrushProperty, "PanelBorderBrush");
        root.Children.Add(bannerBox);

        // Links, file box, options.
        var top = new Grid { Margin = new Thickness(18, 10, 18, 8) };
        top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        for (var i = 0; i < 4; i++) top.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

        Place(top, 0, 0, IconLink("For Excel 2007 and later versions click on:", "up_xlsx", 46, () => MakeTemplate(".xlsx")), HorizontalAlignment.Center);
        Place(top, 0, 1, IconLink("For Older versions of Excel click on :", "up_xls", 30, () => MakeTemplate(".csv")), HorizontalAlignment.Center);
        Place(top, 1, 0, IconLink("For complete help on upload data columns:", "help_tile", 24, ShowHelp), HorizontalAlignment.Center);
        Place(top, 1, 1, IconLink("For '|' separated  values in a text file click on :", "up_txt", 34, () => MakeTemplate(".txt")), HorizontalAlignment.Center);

        var fileRow = new DockPanel { Margin = new Thickness(0, 8, 0, 6), LastChildFill = false };
        fileRow.Children.Add(new TextBlock { Text = "Select File :", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(6, 0, 6, 0) });
        _file = new TextBox { Width = 430, Height = 22, VerticalContentAlignment = VerticalAlignment.Center };
        _file.SetResourceReference(StyleProperty, "EntryTextBox");
        fileRow.Children.Add(_file);
        var browse = new Button { Content = "...", Width = 40, Height = 22, Margin = new Thickness(2, 0, 0, 0) };
        browse.SetResourceReference(StyleProperty, "LookupButton");
        browse.Click += (_, _) => Browse();
        fileRow.Children.Add(browse);
        var start = new Button { Content = "Start Import", Width = 108, Height = 34, FontWeight = FontWeights.Bold, Margin = new Thickness(10, 0, 0, 0) };
        start.SetResourceReference(StyleProperty, "PlainButton");
        start.Click += Accept_Click;
        fileRow.Children.Add(start);
        Grid.SetRow(fileRow, 2);
        Grid.SetColumnSpan(fileRow, 2);
        top.Children.Add(fileRow);

        var options = new Grid { Margin = new Thickness(18, 0, 0, 0) };
        options.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(214) });
        options.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(300) });
        options.RowDefinitions.Add(new RowDefinition { Height = new GridLength(26) });
        options.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        _noSuppliers = Check("Do not Create new Suppliers", true);
        _noWarehouses = Check("Do not Create new Warehouses", true);
        _specialChars = Check("Allow Special Characters in Barcode", false);
        _ignoreErrors = Check("Ignore Errors and Import valid records (In case of errors Stock will not be created.)", false);
        Place(options, 0, 0, _noSuppliers);
        Place(options, 1, 0, _noWarehouses);
        Place(options, 0, 1, _specialChars);
        Place(options, 1, 1, _ignoreErrors);
        Grid.SetRow(options, 3);
        Grid.SetColumnSpan(options, 2);
        top.Children.Add(options);
        Grid.SetRow(top, 1);
        root.Children.Add(top);

        // Two log panes.
        var panes = new Grid();
        panes.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        panes.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        _log = Pane();
        _errors = Pane();
        _errors.Foreground = Brushes.Red;
        _errors.Margin = new Thickness(4, 0, 0, 0);
        Place(panes, 0, 0, _log);
        Place(panes, 0, 1, _errors);
        Grid.SetRow(panes, 2);
        root.Children.Add(panes);

        Content = root;
        PreviewKeyDown += (_, e) =>
        {
            if (e.Key == Key.Escape) { Close(); e.Handled = true; }
        };
        Loaded += (_, _) => _file.Focus();
    }

    /// <summary>True when at least one item was created, so the Item Manager reloads.</summary>
    public bool Imported { get; private set; }

    protected override void Accept()
    {
        var path = _file.Text.Trim().Trim('"');
        _log.Clear();
        _errors.Clear();
        if (path.Length == 0)
        {
            Error("Please select a file to import.");
            return;
        }
        if (!File.Exists(path))
        {
            Error($"File \"{path}\" does not exist.");
            return;
        }

        List<Dictionary<string, string>> rows;
        List<string> unknown;
        try
        {
            rows = ItemImport.Read(path, out unknown);
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException or FormatException)
        {
            Error(ex is IOException and not FileNotFoundException
                ? $"The file cannot be read. Close it in Excel and try again.\n{ex.Message}"
                : ex.Message);
            return;
        }

        Log($"Reading \"{path}\".");
        Log($"{rows.Count} row(s) found.");
        foreach (var column in unknown) Log($"Column {column} is not imported.");
        if (rows.Count == 0)
        {
            Error("There are no items in the file.");
            return;
        }

        var options = new ItemImport.Options(_noSuppliers.IsChecked == true, _noWarehouses.IsChecked == true,
            _specialChars.IsChecked == true, _ignoreErrors.IsChecked == true);
        var checkedRows = _import.Check(rows, options);
        var bad = checkedRows.Where(r => r.Errors.Count > 0).ToList();
        foreach (var row in bad)
            foreach (var error in row.Errors)
                _errors.AppendText($"Row {row.RowNumber}: {error}{Environment.NewLine}");

        if (bad.Count > 0 && !options.IgnoreErrors)
        {
            Log($"{bad.Count} row(s) have errors. No item is created.");
            Error("There are errors in the file. Correct them and import again, or tick Ignore Errors and Import valid records.");
            return;
        }
        if (bad.Count > 0) Log($"{bad.Count} row(s) have errors and are skipped. Stock is not created.");

        var added = _import.Apply(checkedRows, Log);
        Imported |= added.Count > 0;
        Log($"{added.Count} item(s) created.");
        MessageWindow.ShowInfo(this, "Import", $"Import of \"{path}\" is completed successfully.");
    }

    private void Browse()
    {
        var dialog = new OpenFileDialog
        {
            Title = "Select File",
            Filter = "Excel Files (*.xlsx;*.xlsm)|*.xlsx;*.xlsm|CSV Files (*.csv)|*.csv|Text Files (*.txt)|*.txt|All Files (*.*)|*.*",
        };
        if (dialog.ShowDialog(this) == true) _file.Text = dialog.FileName;
        _file.Focus();
    }

    /// <summary>Item Template Wizard: Simple or Standard columns, saved as .xlsx, .csv (older Excel) or '|' text, then opened.</summary>
    private void MakeTemplate(string extension)
    {
        var ask = new MessageWindow("Item Template Wizard",
            "Simple: category, barcode, name, prices and taxes.\nStandard: also search code, regional name, description and measuring units.\n\nWhich template do you want to create?",
            MessageKind.Question, ["Simple", "Standard", "Cancel"], 0) { Owner = this };
        ask.ShowDialog();
        if (ask.Choice is not (0 or 1)) return;
        var columns = ask.Choice == 0 ? ItemImport.SimpleColumns : ItemImport.StandardColumns;
        var save = new SaveFileDialog
        {
            Title = "Save Template",
            FileName = (ask.Choice == 0 ? "Simple Item Template" : "Standard Item Template") + extension,
            Filter = extension switch
            {
                ".txt" => "Text Files (*.txt)|*.txt",
                ".csv" => "CSV Files (*.csv)|*.csv",
                _ => "Excel Files (*.xlsx)|*.xlsx",
            },
        };
        if (save.ShowDialog(this) != true) return;
        try
        {
            ItemImport.WriteTemplate(save.FileName, columns);
        }
        catch (IOException ex)
        {
            Error($"The template cannot be saved.\n{ex.Message}");
            return;
        }
        _file.Text = save.FileName;
        try
        {
            Process.Start(new ProcessStartInfo(save.FileName) { UseShellExecute = true });
        }
        catch (System.ComponentModel.Win32Exception)
        {
            MessageWindow.ShowInfo(this, "Item Template Wizard", $"Template saved to \"{save.FileName}\". Open it, enter the items and save it.");
        }
    }

    private void ShowHelp() => MessageWindow.ShowInfo(this, "Upload Data Columns", ItemImport.ColumnHelp);

    private void Log(string line) => _log.AppendText(line + Environment.NewLine);

    private void Error(string message) =>
        new MessageWindow("Error", message, MessageKind.Error, ["OK"], 0) { Owner = this }.ShowDialog();

    private static TextBlock Centred(string text, Thickness margin) =>
        new() { Text = text, FontSize = 14.5, HorizontalAlignment = HorizontalAlignment.Center, Margin = margin };

    private static StackPanel IconLink(string caption, string icon, double size, Action click)
    {
        var panel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 4, 0, 4), Height = 52 };
        panel.Children.Add(new TextBlock { Text = caption, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 10, 0) });
        var button = new Button
        {
            Width = size + 4, Height = size + 4, Padding = new Thickness(0), Cursor = Cursors.Hand, ToolTip = caption.TrimEnd(':', ' '),
            Background = Brushes.Transparent, BorderThickness = new Thickness(0), VerticalAlignment = VerticalAlignment.Center,
            Content = new Image { Source = new BitmapImage(new Uri($"pack://application:,,,/Assets/Toolbar/{icon}.png")), Width = size, Height = size },
        };
        button.Click += (_, _) => click();
        panel.Children.Add(button);
        return panel;
    }

    private static CheckBox Check(string text, bool on) => new()
    {
        IsChecked = on, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 4, 0, 0),
        Content = new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap },
    };

    private static TextBox Pane()
    {
        var pane = new TextBox
        {
            IsReadOnly = true, AcceptsReturn = true, TextWrapping = TextWrapping.NoWrap, FontSize = 12,
            VerticalScrollBarVisibility = ScrollBarVisibility.Visible, HorizontalScrollBarVisibility = ScrollBarVisibility.Visible,
        };
        pane.SetResourceReference(BackgroundProperty, "ReadOnlyBackBrush");
        pane.SetResourceReference(BorderBrushProperty, "InputBorderBrush");
        return pane;
    }

    private static void Place(Grid grid, int row, int column, UIElement element, HorizontalAlignment? align = null)
    {
        if (align is { } a && element is FrameworkElement fe) fe.HorizontalAlignment = a;
        Grid.SetRow(element, row);
        Grid.SetColumn(element, column);
        grid.Children.Add(element);
    }
}
