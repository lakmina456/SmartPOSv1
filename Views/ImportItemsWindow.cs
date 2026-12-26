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
        SetResourceReference(FontFamilyProperty, "GridFont"); // the original draws this window in Verdana
        FontSize = 11;
        Background = Brushes.White;
        TextOptions.SetTextFormattingMode(this, TextFormattingMode.Display);

        // Client 761 x 629 laid out at the live original's control positions (D2-005, original_controls.txt):
        // a 295 px top part, the two log panes, a 42 px empty status strip.
        var root = new Grid();
        root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(295) });
        root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(42) });

        var top = new Canvas();
        var bannerLine = new Border { Width = 761, Height = 1, Background = new SolidColorBrush(Color.FromRgb(100, 100, 100)) };
        At(top, bannerLine, 0, 60);
        At(top, Centred("You can create many items in the system by uploading a Microsoft EXCEL file."), -2, 9);
        At(top, Centred("If you do not have Excel installed, you can upload a text file with values separated by '|' characters."), -1, 37);

        At(top, new TextBlock { Text = "For Excel 2007 and later versions click on:" }, 35, 90);
        At(top, IconLink("up_xlsx", 42, 48, () => MakeTemplate(".xlsx")), 288, 72);
        At(top, new TextBlock { Text = "For Older versions of Excel click on :" }, 453, 91);
        At(top, IconLink("up_xls", 27, 32, () => MakeTemplate(".csv")), 673, 82);
        At(top, new TextBlock { Text = "For complete help on upload data columns:" }, 31, 154);
        At(top, IconLink("help_tile", 22, 22, ShowHelp), 293, 149);
        At(top, new TextBlock { Text = "For '|' separated  values in a text file click on :" }, 404, 154);
        At(top, IconLink("up_txt", 19, 32, () => MakeTemplate(".txt")), 681, 142);

        At(top, new TextBlock { Text = "Select File :" }, 16, 200);
        _file = new TextBox { Width = 431, Height = 21, VerticalContentAlignment = VerticalAlignment.Center };
        _file.SetResourceReference(StyleProperty, "EntryTextBox");
        At(top, _file, 87, 196);
        var browse = new Button { Content = "...", Width = 42, Height = 23 };
        browse.SetResourceReference(StyleProperty, "WhiteButton");
        browse.Click += (_, _) => Browse();
        At(top, browse, 519, 195);
        var start = new Button { Content = "Start Import", Width = 111, Height = 36, FontWeight = FontWeights.Bold };
        start.SetResourceReference(StyleProperty, "WhiteButton");
        start.Click += Accept_Click;
        At(top, start, 566, 187);

        _noSuppliers = Check("Do not Create new Suppliers", true, 191);
        _noWarehouses = Check("Do not Create new Warehouses", true, 207);
        _specialChars = Check("Allow Special Characters in Barcode", false, 233);
        _ignoreErrors = Check("Ignore Errors and Import valid records (In case of errors Stock will not be created.)", false, 302);
        At(top, _noSuppliers, 36, 233);
        At(top, _noWarehouses, 36, 260);
        At(top, _specialChars, 250, 233);
        At(top, _ignoreErrors, 250, 249);
        root.Children.Add(top);

        // Two log panes: progress (461 px) and errors, 3 px apart.
        var panes = new Grid();
        panes.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(461) });
        panes.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        _log = Pane();
        _errors = Pane();
        _errors.Foreground = Brushes.Red;
        _errors.Margin = new Thickness(3, 0, 0, 0);
        Place(panes, 0, 0, _log);
        Place(panes, 0, 1, _errors);
        Grid.SetRow(panes, 1);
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

        List<Product> added;
        try { added = _import.Apply(checkedRows, Log); }
        catch (InvalidOperationException ex) { Error(ex.Message); return; }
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

    private static TextBlock Centred(string text) =>
        new() { Text = text, FontSize = 12, Width = 761, TextAlignment = TextAlignment.Center };

    private static void At(Canvas canvas, UIElement element, double x, double y)
    {
        Canvas.SetLeft(element, x);
        Canvas.SetTop(element, y);
        canvas.Children.Add(element);
    }

    private static Button IconLink(string icon, double width, double height, Action click)
    {
        var button = new Button
        {
            Width = width, Height = height, Padding = new Thickness(0), Cursor = Cursors.Hand, Focusable = false,
            Background = Brushes.Transparent, BorderThickness = new Thickness(0),
            Template = new ControlTemplate(typeof(Button)) { VisualTree = new FrameworkElementFactory(typeof(ContentPresenter)) },
            Content = new Image { Source = new BitmapImage(new Uri($"pack://application:,,,/Assets/Toolbar/{icon}.png")), Stretch = Stretch.Fill },
        };
        button.Click += (_, _) => click();
        return button;
    }

    private static CheckBox Check(string text, bool on, double width) => new()
    {
        IsChecked = on, Width = width, VerticalContentAlignment = VerticalAlignment.Top,
        Content = new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap },
    };

    private static TextBox Pane()
    {
        var pane = new TextBox
        {
            IsReadOnly = true, AcceptsReturn = true, TextWrapping = TextWrapping.NoWrap, Background = Brushes.White,
            VerticalScrollBarVisibility = ScrollBarVisibility.Visible, HorizontalScrollBarVisibility = ScrollBarVisibility.Visible,
        };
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
