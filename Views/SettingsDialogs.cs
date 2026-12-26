using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Shapes;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

// The Settings dialogs of Set-Up > Settings (19_Settings/0168-0204), described as data and drawn by SettingsWindow.
// Each item names the AppSettings key it reads and writes; Apply (F8) saves them all at once.

/// <summary>An item of a settings group. <see cref="On"/>: key of a check that enables it ("!key": while unticked).</summary>
public abstract record SItem
{
    public string? On { get; init; }
    public double Indent { get; init; }
}
/// <summary>A check box.</summary>
public sealed record SCheck(string Key, string Text) : SItem;
/// <summary>"Label : [box] suffix" for a number or text.</summary>
public sealed record SBox(string Key, string Label, double Width = 60, string Suffix = "", double LabelWidth = 0, bool Dots = false, bool ReadOnly = false) : SItem;
/// <summary>"Label : [combo]".</summary>
public sealed record SCombo(string Key, string Label, string[] Options, double Width = 120, double LabelWidth = 0) : SItem;
/// <summary>Radio buttons for one key: (value, text).</summary>
public sealed record SRadios(string Key, (string Value, string Text)[] Options, bool Vertical = false, string Label = "") : SItem;
/// <summary>Plain text (a note, a heading, an example).</summary>
public sealed record SNote(string Text, string Color = "", bool Bold = false) : SItem;
/// <summary>A plain button. A null action says the function is not built yet.</summary>
public sealed record SButton(string Text, double Width = 0, Action<SettingsWindow>? Run = null) : SItem;
/// <summary>A blue underlined link.</summary>
public sealed record SLink(string Text, Action<SettingsWindow>? Run = null) : SItem;
/// <summary>Items side by side.</summary>
public sealed record SRow(params SItem[] Items) : SItem;
/// <summary>A worked-out text ("Sample : 12,34,56,789.00") redrawn when any value changes.</summary>
public sealed record SSample(string Label, Func<Func<string, string>, string> Text, double LabelWidth = 0, bool Bold = true) : SItem;
/// <summary>A colour box with its name (User Interface Setting 0198).</summary>
public sealed record SColor(string Key, string Label, double LabelWidth = 150) : SItem;
/// <summary>A titled box of items. Colours are hex ("#B22222").</summary>
public sealed record SGroup(string Header, string HeaderColor, string TextColor, params SItem[] Items)
{
    public string? On { get; init; }
}
/// <summary>A tab: its columns, each a stack of groups.</summary>
public sealed record STab(string Name, params SGroup[][] Columns);
public sealed record SDialog(string Title, double Width, double Height, params STab[] Tabs)
{
    /// <summary>Text over the tabs (Printer Setting's "Select printing formats ...").</summary>
    public string Intro { get; init; } = "";
    /// <summary>Close only (Cloud Settings): nothing to save.</summary>
    public bool CloseOnly { get; init; }
    public string AcceptText { get; init; } = "Apply (F8)";
}

/// <summary>Draws an <see cref="SDialog"/> and saves its values to the store's <see cref="AppSettings"/>.</summary>
public sealed class SettingsWindow : DialogBase
{
    private readonly StoreData _store;
    private readonly Dictionary<string, string> _values = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<(SItem Item, FrameworkElement Element)> _gated = [];
    private readonly List<(SGroup Group, FrameworkElement Element)> _gatedGroups = [];
    private readonly List<(SSample Sample, TextBlock Text)> _samples = [];
    private readonly Dictionary<string, Action<string>> _setters = new(StringComparer.OrdinalIgnoreCase);
    private readonly string _title;

    public SettingsWindow(StoreData store, SDialog dialog)
    {
        _store = store;
        _title = dialog.Title;
        Title = dialog.Title;
        Width = dialog.Width; Height = dialog.Height;
        SizeToContent = SizeToContent.Manual;
        ResizeMode = ResizeMode.NoResize;
        FontSize = 11;

        var root = new DockPanel { Margin = new Thickness(6) };
        var help = new Button { Content = "?", Width = 20, Height = 20, HorizontalAlignment = HorizontalAlignment.Right, ToolTip = "Help" };
        help.SetResourceReference(StyleProperty, "HelpTile");
        help.Click += (_, _) => MessageWindow.ShowInfo(this, "Information", dialog.CloseOnly ? "Esc : Close" : "F8 : Apply\nEsc : Cancel");
        DockPanel.SetDock(help, Dock.Top);
        root.Children.Add(help);
        if (dialog.Intro.Length > 0)
        {
            var intro = new TextBlock { Text = dialog.Intro, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(4, 0, 4, 6) };
            DockPanel.SetDock(intro, Dock.Top);
            root.Children.Add(intro);
        }
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 6, 0, 0) };
        if (!dialog.CloseOnly) buttons.Children.Add(FormBits.Green(dialog.AcceptText, 84, (_, _) => Accept()));
        buttons.Children.Add(FormBits.Green(dialog.CloseOnly ? "Close" : "Cancel", 84, (_, _) => Close(), cancel: true));
        DockPanel.SetDock(buttons, Dock.Bottom);
        root.Children.Add(buttons);

        if (dialog.Tabs.Length == 1 && dialog.Tabs[0].Name.Length == 0)
            root.Children.Add(BuildTab(dialog.Tabs[0]));
        else
        {
            var tabs = new TabControl();
            foreach (var tab in dialog.Tabs) tabs.Items.Add(new TabItem { Header = tab.Name, Content = BuildTab(tab) });
            root.Children.Add(tabs);
        }
        Content = root;
        Refresh();
    }

    public string Value(string key) => _values.TryGetValue(key, out var v) ? v : _store.Settings.Get(key);
    public StoreData Store => _store;

    /// <summary>Changes a value (and its control) from code, as a button does (Presets, Change...).</summary>
    public void SetValue(string key, string value)
    {
        _values[key] = value;
        if (_setters.TryGetValue(key, out var set)) set(value);
        Refresh();
    }

    private UIElement BuildTab(STab tab)
    {
        var grid = new Grid { Margin = new Thickness(2) };
        for (var c = 0; c < tab.Columns.Length; c++)
        {
            grid.ColumnDefinitions.Add(new ColumnDefinition());
            var stack = new StackPanel { Margin = new Thickness(4, 0, 4, 0) };
            foreach (var group in tab.Columns[c]) stack.Children.Add(BuildGroup(group));
            Grid.SetColumn(stack, c);
            grid.Children.Add(stack);
        }
        return new ScrollViewer { Content = grid, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
    }

    private static Brush BrushOf(string hex) => hex.Length == 0 ? Brushes.Black : new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));

    private FrameworkElement BuildGroup(SGroup group)
    {
        var stack = new StackPanel { Margin = new Thickness(4, 2, 4, 4) };
        foreach (var item in group.Items) stack.Children.Add(Build(item, BrushOf(group.TextColor)));
        if (group.Header.Length == 0) return stack;
        var box = new GroupBox
        {
            Header = new TextBlock { Text = group.Header, Foreground = BrushOf(group.HeaderColor) },
            Content = stack, Margin = new Thickness(0, 2, 0, 4), BorderBrush = new SolidColorBrush(Color.FromRgb(0xD5, 0xDF, 0xE5)),
        };
        if (group.On is not null) _gatedGroups.Add((group, stack));
        return box;
    }

    private FrameworkElement Label(string text, Brush brush, double width) => new TextBlock
    {
        Text = text.Length == 0 ? "" : text + " :", Foreground = brush, VerticalAlignment = VerticalAlignment.Center,
        TextAlignment = TextAlignment.Right, Width = width > 0 ? width : double.NaN, Margin = new Thickness(0, 0, 5, 0),
    };

    private FrameworkElement Build(SItem item, Brush brush)
    {
        FrameworkElement element;
        switch (item)
        {
            case SCheck c:
            {
                var check = new CheckBox { Content = new TextBlock { Text = c.Text, Foreground = brush, TextWrapping = TextWrapping.Wrap }, IsChecked = Value(c.Key) == bool.TrueString, Margin = new Thickness(0, 3, 0, 3) };
                check.Click += (_, _) => { _values[c.Key] = (check.IsChecked == true).ToString(); Refresh(); };
                _setters[c.Key] = v => check.IsChecked = v == bool.TrueString;
                element = check;
                break;
            }
            case SBox b:
            {
                var row = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 2, 0, 2) };
                if (b.Label.Length > 0) row.Children.Add(Label(b.Label, brush, b.LabelWidth));
                var box = new TextBox { Text = Value(b.Key), Width = b.Width, Height = 20, IsReadOnly = b.ReadOnly };
                box.SetResourceReference(StyleProperty, "FormBox");
                box.TextChanged += (_, _) => { _values[b.Key] = box.Text; RefreshSamples(); };
                _setters[b.Key] = v => box.Text = v;
                row.Children.Add(box);
                if (b.Dots) row.Children.Add(FormBits.Dots((_, _) => MessageWindow.ShowInfo(this, "Information", "Choosing from a list here is not built yet. Type the value.")));
                if (b.Suffix.Length > 0) row.Children.Add(new TextBlock { Text = b.Suffix, Foreground = brush, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(5, 0, 0, 0) });
                element = row;
                break;
            }
            case SCombo cb:
            {
                var row = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 2, 0, 2) };
                if (cb.Label.Length > 0) row.Children.Add(Label(cb.Label, brush, cb.LabelWidth));
                var combo = new ComboBox { ItemsSource = cb.Options, Width = cb.Width, SelectedItem = cb.Options.FirstOrDefault(o => o == Value(cb.Key)) ?? cb.Options.FirstOrDefault() };
                combo.SelectionChanged += (_, _) => { _values[cb.Key] = combo.SelectedItem as string ?? ""; Refresh(); };
                _setters[cb.Key] = v => combo.SelectedItem = cb.Options.FirstOrDefault(o => o == v);
                row.Children.Add(combo);
                element = row;
                break;
            }
            case SRadios r:
            {
                var panel = new StackPanel { Orientation = r.Vertical ? Orientation.Vertical : Orientation.Horizontal, Margin = new Thickness(0, 2, 0, 2) };
                if (r.Label.Length > 0) panel.Children.Add(Label(r.Label, brush, 0));
                var group = $"{_title}.{r.Key}";
                var radios = new List<(RadioButton, string)>();
                foreach (var (value, text) in r.Options)
                {
                    var radio = new RadioButton { Content = new TextBlock { Text = text, Foreground = brush }, GroupName = group, IsChecked = Value(r.Key) == value, Margin = new Thickness(0, 2, 12, 2) };
                    radio.Checked += (_, _) => { _values[r.Key] = value; Refresh(); };
                    radios.Add((radio, value));
                    panel.Children.Add(radio);
                }
                _setters[r.Key] = v => { foreach (var (radio, value) in radios) radio.IsChecked = value == v; };
                element = panel;
                break;
            }
            case SNote n:
                element = new TextBlock { Text = n.Text, Foreground = n.Color.Length > 0 ? BrushOf(n.Color) : brush, TextWrapping = TextWrapping.Wrap, FontWeight = n.Bold ? FontWeights.Bold : FontWeights.Normal, Margin = new Thickness(0, 2, 0, 2) };
                break;
            case SButton btn:
            {
                var button = new Button { Content = btn.Text, Width = btn.Width > 0 ? btn.Width : double.NaN, Padding = new Thickness(8, 1, 8, 1), HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 3, 6, 3) };
                button.SetResourceReference(StyleProperty, "WinButton");
                button.Click += (_, _) => { if (btn.Run is null) MessageWindow.ShowInfo(this, "Information", $"{btn.Text.TrimEnd('.')} is not built yet."); else btn.Run(this); };
                element = button;
                break;
            }
            case SLink l:
            {
                var link = new System.Windows.Documents.Hyperlink(new System.Windows.Documents.Run(l.Text));
                link.Click += (_, _) => { if (l.Run is null) MessageWindow.ShowInfo(this, "Information", $"{l.Text} is not built yet."); else l.Run(this); };
                element = new TextBlock(link) { Margin = new Thickness(0, 3, 0, 3) };
                break;
            }
            case SRow row:
            {
                var panel = new StackPanel { Orientation = Orientation.Horizontal };
                foreach (var child in row.Items)
                {
                    var built = Build(child, brush);
                    built.Margin = new Thickness(built.Margin.Left, built.Margin.Top, 12, built.Margin.Bottom);
                    panel.Children.Add(built);
                }
                element = panel;
                break;
            }
            case SSample s:
            {
                var row = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 2, 0, 2) };
                row.Children.Add(Label(s.Label, brush, s.LabelWidth));
                var text = new TextBlock { FontWeight = s.Bold ? FontWeights.Bold : FontWeights.Normal, VerticalAlignment = VerticalAlignment.Center };
                row.Children.Add(text);
                _samples.Add((s, text));
                element = row;
                break;
            }
            case SColor col:
            {
                var row = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 1, 0, 1) };
                row.Children.Add(Label(col.Label, brush, col.LabelWidth));
                var names = typeof(Colors).GetProperties().Select(p => p.Name).OrderBy(n => n).ToList();
                var swatch = new Rectangle { Width = 14, Height = 14, Stroke = Brushes.Gray, Margin = new Thickness(0, 0, 4, 0) };
                var combo = new ComboBox { ItemsSource = names, Width = 110, SelectedItem = names.FirstOrDefault(n => n == Value(col.Key)) };
                void Paint() => swatch.Fill = combo.SelectedItem is string n ? BrushOf(ColorHex(n)) : Brushes.Transparent;
                combo.SelectionChanged += (_, _) => { _values[col.Key] = combo.SelectedItem as string ?? ""; Paint(); Refresh(); };
                _setters[col.Key] = v => combo.SelectedItem = names.FirstOrDefault(n => n == v);
                Paint();
                row.Children.Add(swatch);
                row.Children.Add(combo);
                element = row;
                break;
            }
            default:
                element = new TextBlock();
                break;
        }
        if (item.Indent > 0) element.Margin = new Thickness(element.Margin.Left + item.Indent * 16, element.Margin.Top, element.Margin.Right, element.Margin.Bottom);
        if (item.On is not null) _gated.Add((item, element));
        return element;
    }

    public static string ColorHex(string name) =>
        typeof(Colors).GetProperty(name)?.GetValue(null) is Color c ? c.ToString(CultureInfo.InvariantCulture) : "#000000";

    private bool IsOn(string key) => key.StartsWith('!') ? Value(key[1..]) != bool.TrueString : Value(key) == bool.TrueString;

    private void Refresh()
    {
        foreach (var (item, element) in _gated) element.IsEnabled = IsOn(item.On!);
        foreach (var (group, element) in _gatedGroups) element.IsEnabled = IsOn(group.On!);
        RefreshSamples();
    }

    private void RefreshSamples()
    {
        foreach (var (sample, text) in _samples)
        {
            try { text.Text = sample.Text(Value); }
            catch (FormatException) { text.Text = "(not valid)"; }
        }
    }

    protected override void Accept()
    {
        if (Validate() is { } error)
        {
            MessageWindow.ShowInfo(this, "Error", error);
            return;
        }
        try { _store.ChangeSettings(_values); }
        catch (InvalidOperationException ex)
        {
            MessageWindow.ShowInfo(this, "Error", ex.Message);
            return;
        }
        _store.LogEvent("SETTINGS", "Change Settings", $"{_title} saved ({_values.Count} value(s) changed).");
        DialogResult = true;
    }

    /// <summary>Numbers that must be numbers.</summary>
    private string? Validate()
    {
        foreach (var (key, value) in _values)
        {
            if (!SettingsDialogs.NumberKeys.Contains(key)) continue;
            if (!decimal.TryParse(value, NumberStyles.Number, CultureInfo.CurrentCulture, out var n) || n < 0)
                return $"\"{value}\" is not a valid number. Enter 0 or more.";
        }
        if (_values.TryGetValue("cur.decimals", out var d) && decimal.TryParse(d, out var places) && places > 6)
            return "Number of Decimal Places can be 0 to 6.";
        return null;
    }
}

/// <summary>The 27 Settings dialogs and managers, opened by id from the Settings hub (0168) and other pages.</summary>
public static class SettingsDialogs
{
    private const string Red = "#C0392B", Maroon = "#A52A2A", Purple = "#9B1FBF", Green = "#2E9E5B", Blue = "#2453D6",
        Orange = "#E0742B", Olive = "#8A7A00", Teal = "#1A8A8A", Grey = "#555555", Navy = "#1F3A93", Brown = "#A0522D";

    /// <summary>Keys whose value must be a number (checked on Apply).</summary>
    public static readonly HashSet<string> NumberKeys = new(StringComparer.OrdinalIgnoreCase)
    {
        "inv.invoices_to_print", "inv.receipts_to_print", "inv.round_off", "inv.card_commission", "inv.mark_down_percent", "inv.max_items_removed",
        "inv.hold_days", "inv.purchase_price_add_percent", "cur.decimals", "cur.price_decimals", "cur.qty_decimals", "tech.cache_size", "tech.cache_days",
        "tech.log_days", "tech.delete_log_days", "gen.idle_minutes", "gen.markup", "gen.phone_length", "gen.credit_limit", "gen.search_delay",
        "gen.doc_round_off", "gen.receipts", "gen.return_days", "bak.keep", "code.min_length", "pd.wait", "ui.tool_size", "shop.start", "sms.check_seconds",
        "sms.mobile_length", "sms.out_days", "sms.retry", "sms.max_english", "sms.max_other", "sms.in_days", "gen.back_days", "gen.back_day_of_month",
    };

    public static void Open(Window owner, StoreData store, string id, Action? rearrange = null)
    {
        if (!Access.Allows(owner, store, "Settings - Change")) return;
        switch (id)
        {
            // Sizes of the manager windows are the captured ones (19_Settings_Deep/*/NOTES.md), frame included.
            case "email": new TablePageWindow(store, SetUpListSpecs.EmailSettings(), 713, 573) { Owner = owner }.ShowDialog(); return;
            case "fa_fields": Fields(owner, store, "fa_user_fields", "Manage FA User Field", width: 904, height: 448); return;
            case "item_fields": new TablePageWindow(store, SetUpListSpecs.ItemFields(), 904, 448) { Owner = owner }.ShowDialog(); return;
            case "customer_fields": Fields(owner, store, "customer_user_fields", "Manage Customer User Field"); return;
            case "supplier_fields": Fields(owner, store, "supplier_user_fields", "Manage Supplier User Field"); return;
            case "customer_item_fields": Fields(owner, store, "customer_item_user_fields", "Manage Customer Item User Field"); return;
            case "appointment_fields": Fields(owner, store, "appointment_user_fields", "Manage Appointment User Field"); return;
            case "employee_fields": Fields(owner, store, "employee_user_fields", "Manage Employee User Field"); return;
            case "time_token_fields": Fields(owner, store, "time_token_user_fields", "Manage TimeToken User Field"); return;
            case "rearrange":
                if (rearrange is null) MessageWindow.ShowInfo(owner, "Information", "Open Rearrange from Set-Up > Settings.");
                else rearrange();
                return;
            case "category_tree": new CategoryTreeWindow(store) { Owner = owner }.ShowDialog(); return;
        }
        // Every other tile is drawn from its 19_Settings_Deep capture (Views/SettingsLayouts.cs, Views/SettingsForms.cs).
        if (SettingsFormWindow.Open(owner, store, id)) return;
        if (Dialog(store, id) is { } dialog) new SettingsWindow(store, dialog) { Owner = owner }.ShowDialog();
        else MessageWindow.ShowInfo(owner, "Information", "This setting is not built yet.");
    }

    private static void Fields(Window owner, StoreData store, string table, string title, double width = 768, double height = 411) =>
        new TablePageWindow(store, SetUpListSpecs.UserFields(table, title), width, height) { Owner = owner }.ShowDialog();

    /// <summary>12,34,56,789.00 with the dialog's current choices (0174).</summary>
    private static string Amount(Func<string, string> v, string decimalsKey, string symbolKey = "", string positionKey = "")
    {
        var places = int.TryParse(v(decimalsKey), out var p) ? Math.Clamp(p, 0, 6) : 2;
        var number = v("cur.grouping") == "indian" ? AppSettings.IndianFormat(123456789m, places) : 123456789m.ToString("N" + places, CultureInfo.InvariantCulture);
        if (symbolKey.Length == 0 || v(symbolKey).Length == 0) return number;
        return v(positionKey) == "left" ? $"{v(symbolKey)} {number}" : $"{number} {v(symbolKey)}";
    }

    private static SDialog? Dialog(StoreData store, string id) => id switch
    {
        "invoice" => Invoice(),
        "printer" => new SDialog("Printer Setting", 470, 250, new STab("", [new SGroup("", "", "",
            new SBox("prn.fa_ledger", "FA Ledger", 240, LabelWidth: 120, Dots: true),
            new SBox("prn.stock_ledger", "Stock Ledger", 240, LabelWidth: 120, Dots: true),
            new SBox("prn.combined_ledger", "Combined Ledger", 240, LabelWidth: 120, Dots: true),
            new SBox("prn.store_credit", "Store Credit Transaction", 240, LabelWidth: 120, Dots: true),
            new SBox("prn.bank_reconciliation", "Bank Reconciliation", 240, LabelWidth: 120, Dots: true))]))
        { Intro = "Select printing formats for the following documents :" },
        "currency" => Currency(),
        "technical" => Technical(),
        "general" => General(store),
        "date" => new SDialog("Date Format Setting", 300, 230, new STab("", [new SGroup("", "", "",
            new SCombo("date.format", "Date Format", ["dd/MM/yyyy", "MM/dd/yyyy", "yyyy/MM/dd", "dd-MM-yyyy", "dd.MM.yyyy", "dd-MMM-yyyy", "yyyy-MM-dd"], 140, 80),
            new SSample("Sample", v => DateTime.Today.ToString(v("date.format"), CultureInfo.InvariantCulture), 80, false),
            new SNote(""),
            new SCombo("date.time", "Time Format", ["hh:mm tt", "HH:mm", "hh:mm:ss tt", "HH:mm:ss"], 140, 80),
            new SSample("Sample", v => DateTime.Now.ToString(v("date.time"), CultureInfo.InvariantCulture), 80, false))])),
        "backup" => new SDialog("Backup Setting", 420, 200, new STab("", [new SGroup("", "", "",
            new SCheck("bak.on_close", "Backup on Application is Close"),
            new SBox("bak.keep", "Number of Backups to Keep", 40),
            new SSample("Backup Folder", v => v("bak.folder"), Bold: false),
            new SButton("Change...", 70, w =>
            {
                var dialog = new Microsoft.Win32.OpenFolderDialog { Title = "Backup Folder", InitialDirectory = w.Value("bak.folder") };
                if (dialog.ShowDialog(w) == true) w.SetValue("bak.folder", dialog.FolderName);
            }))])),
        "scale" => SerialDialog("Weighing Scale Setting", "ws", "Weighing scale used while selling", [
            new SCheck("ws.two_way", "Needs 2 Way Communication to Get Weight") { On = "ws.enabled" }], [new SGroup("", "", "", new SCheck("ws.allow_change", "Allow to Change Weight"))], 300, 330),
        "code_format" => CodeFormat(store),
        "cloud" => new SDialog("Synchronize data with online shop server", 450, 330, new STab("", [
            new SGroup("", "", "", new SSample("Online Shop URL", v => v("shop.url").Length == 0 ? "" : v("shop.url"), Bold: false), new SButton("Change...", 80, w => Open(w, w.Store, "online_shop")),
                new SNote("Internet Connection is : Not checked")),
            new SGroup("Data Sync", "", "", new SRow(new SNote("Last Data Sync was at :  Never"), new SButton("Force Complete Sync Data")), new SButton("Sync Data with Online Shop Server now", 250)),
            new SGroup("Image Sync", "", "", new SRow(new SNote("Last Image Sync was at :  Never"), new SButton("Force Complete Sync Images")),
                new SRow(new SButton("Sync Image to Online Shop Server now", 250), new SButton("Mark As Synced"))),
        ])) { CloseOnly = true },
        "pole" => PoleDisplay(),
        "ui" => UserInterface(),
        "online_shop" => new SDialog("Online Shop Settings", 520, 420, new STab("", [
            new SGroup("", "", "", new SNote("This Setting is applicable for the customers who have subscribed for eShop. If you would like to know more about eShop, please contact our support team."),
                new SBox("shop.location", "eShop Business Location", 180, LabelWidth: 160, Dots: true), new SBox("shop.register", "eShop Cash Register", 180, LabelWidth: 160, Dots: true),
                new SBox("shop.enquiry_email", "eShop Product Enquiry Email", 180, LabelWidth: 160), new SBox("shop.url", "Online Shop URL", 180, LabelWidth: 160)),
            new SGroup("eShop Customer", "", "", new SRow(new SBox("shop.prefix", "eShop Customer Code Prefix", 60), new SBox("shop.start", "eShop Customer Code Start Number", 60))),
            new SGroup("UI Setting", "", "", new SRow(new SCheck("shop.hide_out_of_stock", "Do not show out of stock item on eShop"), new SCheck("shop.search_start", "Allow Item Search From Starting Character of the Field")),
                new SRow(new SCombo("shop.sort", "eShop Item Sort Order", ["Item Index", "Name", "Price"], 110), new SCheck("shop.left_stock", "Show Left Stock")),
                new SRow(new SBox("shop.main_categories", "No. of categories to be displayed in Main Screen", 50), new SBox("shop.menu_categories", "No. of categories to be displayed in top menu", 50)),
                new SRow(new SButton("Manage Category Display Index"), new SButton("Online Shop Logo Setting"), new SButton("Banner/ Advertisement Settings")),
                new SRow(new SButton("Manage Fields For Item Search"), new SButton("Manage Featured Item"))),
        ])),
        "fa_setting" => FaSetting(store),
        "sms" => Sms(),
        _ => null,
    };

    // ---------------------------------------------------------------- Invoice Settings (0169-0172)

    private static SDialog Invoice() => new("Invoice Settings", 820, 800,
        new STab("Page1",
        [
            new SGroup("Warnings", Red, Purple,
                new SCheck("inv.warn_negative_stock", "Show warning for negative stock"),
                new SCheck("inv.warn_price_below_purchase", "Show warning when sales price is less than purchase price"),
                new SCheck("inv.warn_expired", "Show warning when item expiration date is earlier than today")),
            new SGroup("Operations", Red, Orange,
                new SCheck("inv.ask_quantity", "Always ask for quantity once item is added to the invoice"),
                new SCheck("inv.ask_price", "Always ask for price change once item is added to the invoice"),
                new SCheck("inv.mark_down", "Mark price down by % by default") { Indent = 2, On = "inv.ask_price" },
                new SCheck("inv.ask_print_format", "Ask For Print Format And  Printer On Every Print.\nAsk For Email Template On Every Send Email to Customer."),
                new SCheck("inv.ask_hold_note", "Ask For Hold Note"),
                new SCheck("inv.price_on_enter", "Change Price On Enter Key"),
                new SCheck("inv.accept_search_code", "Accept Search Code in Item Name"),
                new SCheck("inv.accept_barcode", "Accept Barcode in Item Name"),
                new SCheck("inv.accept_alt_barcode", "Accept Alternative Barcode in Item Name"),
                new SCheck("inv.warn_not_found", "Warn when item not found on POS Main"),
                new SBox("inv.invoices_to_print", "Number of invoices to print", 40),
                new SRow(new SBox("inv.receipts_to_print", "Number of Customer Receipts to Print", 40), new SLink("Search with Stock Settings"))),
            new SGroup("Customer", Red, Purple,
                new SRow(new SCheck("inv.customer_mandatory", "Is Customer Mandatory"), new SCheck("inv.customer_mandatory_register", "For Selected Cash Register") { On = "inv.customer_mandatory" }),
                new SCheck("inv.use_group_price", "Use Customer Group Price"),
                new SRow(new SCheck("inv.email_customer", "Email Invoice to Customer"), new SCheck("inv.always_email", "Always Send Email") { On = "inv.email_customer" }),
                new SCheck("inv.sms_customer", "SMS Invoice To Customer"),
                new SCheck("inv.card_commission_from_customer", "Collect Credit Card and Food Coupon Commission Expense From Customer"),
                new SBox("inv.card_commission", "Default Credit Card Comission Percent", 50) { Indent = 1, On = "inv.card_commission_from_customer" }),
            new SGroup("Bottom Panels", Blue, Blue,
                new SCheck("inv.offer_details", "Show Offer Details"),
                new SCheck("inv.hold_note_panel", "Show Hold Note Panel"),
                new SCheck("inv.dining_panel", "Show Dining Table Panel"),
                new SCheck("inv.table_available", "Mark Table as Available On Invoice Complete") { Indent = 1, On = "inv.dining_panel" }),
        ],
        [
            new SGroup("Invoice Screen Grid", Purple, Purple,
                new SCheck("inv.show_mu_column", "Show Measuring Unit Column"),
                new SCheck("inv.show_description", "Show Item Description In Column"),
                new SCheck("inv.show_mrp", "Show MRP Column"),
                new SCheck("inv.show_images", "Show Item Images in Main Invoice Screen")),
            new SGroup("Totals", Grey, Purple,
                new SCheck("inv.total_before_discount", "Show Invoice Total Before Discount"),
                new SCheck("inv.basic_amount", "Show Basic Amount While Billing"),
                new SCheck("inv.add_quantity_total", "Add all quantity in invoice for total"),
                new SCheck("inv.zero_total", "Allow Invoice OR Advance Booking with Zero Grand Total"),
                new SCheck("inv.zero_booking", "Allow Advance Booking Document With Zero Booking Amount")),
            new SGroup("Payment Settings", Grey, Purple,
                new SCombo("inv.default_payment_mode", "Default payment mode", ["Cash", "Card", "Cheque", "Credit"], 130),
                new SCheck("inv.show_returnable_popup", "Show Returnable Amount PopUp"),
                new SCheck("inv.close_returnable_after_print", "Close Returnable Amount Popup After Printing Invoice From PayNow"),
                new SBox("inv.round_off", "Round off Invoice amount to nearest", 90),
                new SCheck("inv.additional_tax", "Apply Additional Tax"),
                new SBox("inv.default_additional_tax", "Default Additional Tax", 110, Dots: true) { Indent = 2, On = "inv.additional_tax" },
                new SCheck("inv.additional_charges", "Apply Additional Charges"),
                new SCheck("inv.finance_agency", "Is Use Finance Agency")),
            new SGroup("Invoice Express Pay Settings", Grey, Olive,
                new SCheck("inv.show_express", "Show Express Pay Button"),
                new SCheck("inv.express_warning", "Show Invoice Express Pay Warning"),
                new SCheck("inv.express_print", "Print Invoice In Express Pay"),
                new SCombo("inv.express_mode", "Default payment mode of Express Pay", ["Cash", "Card"], 95),
                new SCheck("inv.express_ask_mode", "Ask for payment mode in Express Pay"),
                new SCheck("inv.express_returnable_popup", "Show Express Pay Returnable Amount PopUp")),
            new SGroup("Attachment", Grey, Grey, new SCheck("inv.attachment", "Use Attachment in Sales Invoice")),
        ]),
        new STab("Page2",
        [
            new SGroup("Sales Executive", Green, Navy,
                new SCheck("inv.exec_mandatory", "Is Sales Executive Mandatory"),
                new SCheck("inv.exec_commission_with_charges", "Calculate Sales Executive Commission on Grand Total with Additional Charges"),
                new SCheck("inv.exec_item_panel", "Show Invoice Item Level Sales Executive Panel"),
                new SCheck("inv.exec_invoice_level", "Show Invoice Level Sales Executive Also") { Indent = 1, On = "inv.exec_item_panel" },
                new SCheck("inv.exec_commission_invoice", "Apply Commission to Sales Invoice") { Indent = 2, On = "inv.exec_invoice_level" },
                new SCheck("inv.exec_commission_items", "Apply Commission only for Items without Item Level Executive") { Indent = 2, On = "inv.exec_invoice_level" }),
            new SGroup("Invoice Delivery", Olive, Olive, new SCheck("inv.ask_delivery", "Ask For Invoice Delivery Information")),
            new SGroup("Label Settings", Purple, Purple, new SCheck("inv.label_compulsory", "Is item label Compulsory at the time of Sales Invoice and Sales Return.")),
            new SGroup("Subsidy", Red, Red, new SCheck("inv.subsidy", "Offer Subsidy")),
            new SGroup("UPI Payment", Green, Green, new SCheck("inv.upi", "Use UPI Payment Mode")),
            new SGroup("Offer Setting", Navy, Navy,
                new SCheck("inv.offers_current_terminal", "Apply All Offers on Invoice Completion on Current Terminal"),
                new SCheck("inv.offers_all_terminals", "Apply All Offers on Invoice Completion on All Terminal")),
            new SGroup("Cash Register", Navy, Navy,
                new SCheck("inv.denomination_detail", "Show Denomination Detail in Cash Register Amount Details Window"),
                new SCheck("inv.register_start_required", "Cash Register Start is required to make Invoice")),
            new SGroup("Tax", Maroon, Maroon, new SCheck("inv.no_tax_abroad", "Do not apply Tax for out of Country")),
            new SGroup("HSN Code Setting", Maroon, Purple, new SCheck("inv.show_hsn", "Show HSN Code While Billing")),
        ],
        [
            new SGroup("Other Settings", Grey, Grey,
                new SBox("inv.max_items_removed", "Max Items can be\nremoved from Sales Invoice", 40),
                new SBox("inv.hold_days", "Number of days to hold invoice", 40, "days"),
                new SBox("inv.purchase_price_add_percent", "While Showing purchase price\nfrom Invoice screen add % Amount", 40)),
            new SGroup("Invoice Token Settings", Orange, Orange,
                new SCheck("inv.token_delete", "Delete Attached Tokens when Invoice is Cancelled"),
                new SCheck("inv.token_hold", "Print Token on Hold  Invoice"),
                new SCheck("inv.token_removed", "Print Token for Removed Items")),
            new SGroup("Pictorial Billing Settings", Grey, Navy, new SCheck("inv.pictorial_scan", "Allow to Scan or Search Item")),
            new SGroup("Manual Discount", Grey, Grey,
                new SCheck("inv.manual_discount", "Use Only Manual Discount"),
                new SCheck("inv.discount_line", "Add Every Invoice Item as a New Line Item") { Indent = 1, On = "inv.manual_discount" }),
            new SGroup("Invoice Screen Settings", Purple, Purple, new SCombo("inv.first_control", "First Control on Billing Window", ["Barcode", "Item Name", "Search Code"], 130)),
            new SGroup("Cash Drawer", Grey, Grey,
                new SCheck("inv.cash_drawer", "Use Cash Register"),
                new SCheck("inv.drawer_on_receipt", "Open Cash Register when Printing Receipts") { Indent = 2, On = "inv.cash_drawer" },
                new SBox("inv.drawer_commands", "Cash register Open Commands", 170) { On = "inv.cash_drawer" },
                new SNote("Example :  27,112,48,55,121") { Indent = 10 }),
            new SGroup("Denomination", Orange, Orange, new SCheck("inv.ask_denomination", "Ask for denomination for cash payment at the time of invoice")),
            new SGroup("MPesa Payment", Green, Green, new SCheck("inv.mpesa", "Use M-Pesa Payment Mode")),
        ]),
        new STab("Page3",
        [
            new SGroup("WhatsApp Setting", Green, Purple, new SCheck("inv.whatsapp", "Use WhatsApp Message")),
            new SGroup("ZATCA E-Invoicing", Green, Purple, new SCheck("inv.zatca", "Enable ZATCA E-Invoice Uploading")),
        ], []),
        new STab("Customer Display Settings",
        [
            new SGroup("", "", "",
                new SCheck("cd.enabled", "Enable Customer Facing Display"),
                new SRow(new SBox("cd.copy_from", "Copy Setting From", 170, Dots: true), new SButton("Apply")),
                new SNote("Idle", Bold: true),
                new SBox("cd.welcome", "Welcome Message", 360) { On = "cd.enabled" },
                new SCheck("cd.show_welcome", "Show Welcome Message") { On = "cd.enabled" },
                new SCheck("cd.show_shop", "Show Shop Information") { On = "cd.enabled" },
                new SRow(new SButton("Change Font"), new SColor("cd.text_color", "Text Color", 0)) { On = "cd.enabled" },
                new SButton("Refresh Preview") { On = "cd.enabled" },
                new SButton("Take Picture with Attached Camera") { On = "cd.enabled" },
                new SNote("The In Progress and Complete screens of the customer display are not built yet.", Grey),
                new SRadios("cd.scope", [("system", "Set As System Default"), ("machine", "Set For Only My Machine")])),
        ]));

    // ---------------------------------------------------------------- Currency (0174)

    private static SDialog Currency() => new("Currency Setting", 520, 470, new STab("",
        [
            new SGroup("Number Format", "", "",
                new SBox("cur.decimals", "Number of Decimal Places", 30),
                new SRadios("cur.grouping", [("indian", "##,##,##,###.00"), ("western", "###,###,###.00")], Vertical: true),
                new SSample("Sample", v => Amount(v, "cur.decimals"))),
        ],
        [
            new SGroup("Unit Price Format", "", "", new SBox("cur.price_decimals", "Number of Decimal Places in Unit Price", 30), new SSample("Sample", v => Amount(v, "cur.price_decimals"))),
            new SGroup("Quantity Format", "", "", new SBox("cur.qty_decimals", "Number of Decimal Places in Quantity", 30), new SSample("Sample", v => Amount(v, "cur.qty_decimals"))),
        ]),
        new STab("Currency",
        [
            new SGroup("Currency", "", "",
                new SBox("cur.symbol", "Currency Symbol  with Normal Font", 70, LabelWidth: 200),
                new SRadios("cur.position", [("left", "Left"), ("right", "Right")], Label: "Symbol Position") { Indent = 6 },
                new SSample("Sample", v => Amount(v, "cur.decimals", "cur.symbol", "cur.position"), 200),
                new SNote(""),
                new SBox("cur.special_symbol", "Currency Symbol with Specialized Font", 70, LabelWidth: 200),
                new SSample("Currency Symbol Font Setting", v => v("cur.font"), 200, false),
                new SButton("Change Font", 80) { Indent = 13 },
                new SRadios("cur.special_position", [("left", "Left"), ("right", "Right")], Label: "Symbol Position") { Indent = 6 },
                new SSample("Sample", v => Amount(v, "cur.decimals", "cur.special_symbol", "cur.special_position"), 200)),
        ]));

    // ---------------------------------------------------------------- Technical (0175, 0176)

    private static SDialog Technical() => new("Technical Settings", 540, 330,
        new STab("Application",
        [
            new SGroup("Pictures Management", "", "",
                new SRadios("tech.pictures", [("database", "Maintain pictures in database"), ("files", "Maintain pictures as files")], Label: "Picture Storage"),
                new SButton("Update all picture location as per current setting", 240),
                new SRadios("tech.quality", [("low", "Low Resolution"), ("medium", "Medium Resolution"), ("high", "High Resolution")], Label: "Picture Quality")),
            new SGroup("Application Performance", "", "",
                new SCheck("tech.stock_thread", "Update stock of invoice in separate thread"),
                new SCheck("tech.stock_by_transactions", "Show stock in stock manager using stock transactions"),
                new SCheck("tech.register_by_transactions", "Show amount in cash register manager using cash register transactions"),
                new SCheck("tech.send_thread", "Send Invoice SMS and Email on Separate Thread"),
                new SCheck("tech.collection_cache", "Use cache for collection offers")),
            new SGroup("Maintain Input Output Tax", "", "", new SButton("Maintain Input Output Tax", 160)),
        ],
        [
            new SGroup("Picture Cache Management", "", "",
                new SRow(new SCheck("tech.cache", "Use Picture Cache ( for better performance )"), new SButton("Delete All Cache")),
                new SBox("tech.cache_folder", "Picture Cache Folder", 120, Dots: true) { On = "tech.cache" },
                new SBox("tech.cache_size", "Max Cache Size", 80, "files. [0 for no limit]") { On = "tech.cache" },
                new SBox("tech.cache_days", "Refresh Cache After", 80, "days [0 for never]") { On = "tech.cache" }),
            new SGroup("Barcode Setting", "", "", new SRadios("tech.barcode", [("code39", "Code 39"), ("code128", "Code 128")])),
        ]),
        new STab("Database",
        [
            new SGroup("Database Log", "", "",
                new SNote("This setting will keep the log of ALL actions performed in the database. Keeping this setting ON will increase the database size significantly.", Blue),
                new SRow(new SCheck("tech.keep_log", "Keep Database Log"), new SBox("tech.log_days", "Keep Database Log For", 40, "days."))),
            new SGroup("Database Delete Action Log", "", "",
                new SNote("This setting will keep the log of only delete actions performed in the database. This setting is needed when two or more database instances are to be kept in sync.", Blue),
                new SRow(new SCheck("tech.keep_delete_log", "Keep Delete Action Log"), new SBox("tech.delete_log_days", "Keep Delete Action Log For", 40, "days."))),
            new SGroup("Database", "", "",
                new SNote("SmartPOS keeps its data in memory for this session; the database tools are not built yet.", Grey),
                new SRow(new SButton("CleanUp Logs"), new SButton("Reduce Database Size"), new SButton("Install Sql Server"), new SButton("Convert Database To SQL"))),
        ]));

    // ---------------------------------------------------------------- General (0177-0184)

    private static SDialog General(StoreData store) => new("General Settings", 680, 520,
        new STab("Application",
        [
            new SGroup("Logo Setting", Grey, Blue,
                new SNote("SmartPOS", Bold: true),
                new SLink("Change Logo"), new SLink("Remove Logo")),
            new SGroup("Back Date", Grey, Purple,
                new SCheck("gen.max_back_date", "Use Max Back Date Period"),
                new SRow(new SRadios("gen.back_mode", [("days", "Number of Days")]), new SBox("gen.back_days", "", 40)) { On = "gen.max_back_date" },
                new SRadios("gen.back_mode", [("month", "Calendar Date of Month")]) { On = "gen.max_back_date" },
                new SBox("gen.back_day_of_month", "Day in Month", 40) { Indent = 1, On = "gen.max_back_date" }),
        ],
        [
            new SGroup("Application", Grey, Purple,
                new SBox("gen.idle_minutes", "Idle Time For Logout", 50, "Minutes"),
                new SCombo("gen.startup", "Startup Windows", ["Billing Window", "Set-Up Window"], 130),
                new SCheck("gen.warn_admin_password", "Warn To Change Admin Password"),
                new SCheck("gen.warn_sqlite", "Warn to change SQLite Database to SQL Server"),
                new SCheck("gen.remind_backup", "Remind Database Backup"),
                new SCheck("gen.login_password", "Login Only With Password")),
            new SGroup("On Screen Numpad Keyboard", Orange, Orange,
                new SRadios("gen.numpad", [("none", "Show When Keyboard is Not Connected"), ("always", "Always Show"), ("never", "Never Show")], Vertical: true)),
        ],
        [
            new SGroup("Financial Year", Grey, Purple,
                new SRow(new SCombo("gen.fy_day", "Day", Enumerable.Range(1, 31).Select(d => d.ToString("00")).ToArray(), 45),
                    new SCombo("gen.fy_month", "Month", Enumerable.Range(1, 12).Select(d => d.ToString("00")).ToArray(), 45)),
                new SButton("Apply date to\nexisting records", 120)),
            new SGroup("Weighing Scale Barcode Sticker Settings", Grey, Grey,
                new SCombo("gen.scale_prefix_len", "Prefix Length", ["0", "1", "2", "3"], 45, 120),
                new SRow(new SBox("gen.scale_prefix", "Barcode Prefix", 30), new SCheck("gen.scale_includes_prefix", "Barcode Includes Prefix")),
                new SCombo("gen.scale_item_len", "Item Barcode Length", ["4", "5", "6", "7"], 45, 120),
                new SCombo("gen.scale_qty_len", "Qty Length in Barcode", ["4", "5", "6"], 45, 120),
                new SCombo("gen.scale_qty_decimals", "Decimal Points in Qty", ["0", "1", "2", "3"], 45, 120),
                new SCombo("gen.scale_checksum", "CheckSum Length", ["0", "1"], 45, 120),
                new SSample("Total Barcode Length", v => (Int(v("gen.scale_prefix_len")) + Int(v("gen.scale_item_len")) + Int(v("gen.scale_qty_len")) + Int(v("gen.scale_checksum"))).ToString(), 120, false),
                new SCombo("gen.scale_preset", "Presets", ["For Phoenix Scales", "For Essae Scales", "Custom"], 140, 120)),
        ]),
        new STab("Advance Functionalities",
        [
            new SGroup("Advance Functionalities", Blue, Blue,
                new SCheck("gen.image_selection_box", "Show Image with Selection Box"),
                new SCheck("gen.advance_tax", "Support Advance Tax Structure"),
                new SCheck("gen.amc", "Enable AMC Management"),
                new SCheck("gen.advance_booking", "Enable Advance booking Management"),
                new SCheck("gen.container_transfer", "Use Container Stock Transfer"),
                new SCheck("gen.card_terminals", "Use Multiple Credit Card Terminals"),
                new SCheck("gen.card_types", "Use Multiple Types of Credit Cards"),
                new SCheck("gen.coupon_types", "Use Multiple Types of Food Coupons"),
                new SCheck("gen.jiomoney", "Enable JioMoney Interface"),
                new SCheck("gen.paytm", "Enable Paytm Interface"),
                new SCheck("gen.india_gst", "Use India GST"),
                new SCheck("gen.loading_document", "Use Loading Document"),
                new SCheck("gen.fa_narration_numbers", "Include Invoice Number and Reference Number\nin Invoice FA Transaction Narration"),
                new SCheck("gen.gstr1", "Generate GSTR1 JSON")),
            new SGroup("Time-In Time-Out", Purple, Purple, new SCheck("gen.emp_autocomplete", "Select Employee By AutoComplete")),
        ],
        [
            new SGroup("Translation Settings", Purple, Purple,
                new SCheck("gen.rtl", "Use Right To Left Layout"),
                new SRow(new SCheck("gen.translate", "Apply Translation"), new SNote("Alt + Mouse Middle Button Click On Any Text", Grey)),
                new SCheck("gen.collect_untranslated", "Collect All Untranslated Text") { Indent = 2, On = "gen.translate" },
                new SCheck("gen.collect_all", "Collect All Application Text") { Indent = 2, On = "gen.translate" },
                new SButton("Manage Translations...", 160) { Indent = 3 }),
            new SGroup("Receive Payment and Invoice Enforce", Navy, Navy, new SCheck("gen.receive_payment_enforce", "Enforce Advance Checkbox while Receiving Advance")),
            new SGroup("Cash Register", Navy, Navy, new SCheck("gen.master_register_only", "Allow Cash Transfer to Only Master Cash Register")),
            new SGroup("Credit Card Devices and Gateway", Red, Red, new SCheck("gen.bolt", "Enable Card Connect Bolt Device"), new SCheck("gen.pine_labs", "Enable Pine Labs Device")),
            new SGroup("WooCommerce", Navy, Navy, new SCheck("gen.woocommerce", "Enable WooCommerce")),
            new SGroup("E-Invoicing", Navy, Navy, new SCheck("gen.e_invoice", "Enable E-Invoice Uploading")),
            new SGroup("QR Code Device", Red, Red, new SCheck("gen.pine_labs_qr", "Enable Pine Labs Device For QR Code and Card")),
            new SGroup("Supplier Invoice Number in GRN", Red, Red, new SCheck("gen.grn_duplicate_supplier_no", "Allow Duplicate Supplier Invoice Number in GRN")),
        ]),
        new STab("Item Definition",
        [
            new SGroup("Item Attribute", Red, Red,
                new SCheck("gen.zero_mrp", "Allow Zero MRP"),
                new SCheck("gen.alt_barcode", "Use Alternate Barcode In Items"),
                new SCheck("gen.category_prefix", "Use Category Barcode Prefix"),
                new SCheck("gen.reset_prefix", "Reset Prefix Number For Category"),
                new SCheck("gen.parent_child", "Allow Parent Child Relationship In Item Fields"),
                new SBox("gen.markup", "Default Sales Price Markup", 40, "%")),
            new SGroup("Defaults", Green, Green,
                new SBox("gen.default_sales_tax", "Default Tax Collected  While Selling", 120, LabelWidth: 190, Dots: true),
                new SBox("gen.default_purchase_tax", "Default Tax Paid While Purchasing", 120, LabelWidth: 190, Dots: true),
                new SBox("gen.default_purchase_unit", "Default Purchase Measuring Unit", 120, LabelWidth: 190, Dots: true),
                new SBox("gen.default_sales_unit", "Default Sales Measuring Unit", 120, LabelWidth: 190, Dots: true)),
            new SGroup("Secondary Measuring Unit", Olive, Olive,
                new SCheck("gen.secondary_unit", "Use Secondary Measuring Unit"),
                new SBox("gen.secondary_purchase_unit", "Secondary Default Purchase Measuring Unit", 90, LabelWidth: 230, Dots: true) { On = "gen.secondary_unit" },
                new SBox("gen.secondary_sales_unit", "Secondary Default Sales Measuring Unit", 90, LabelWidth: 230, Dots: true) { On = "gen.secondary_unit" }),
        ], []),
        new STab("All Documents",
        [
            new SGroup("Validations and Warnings", Red, Red,
                new SCheck("gen.warn_return_supplier", "Show Purchase Return Warning For Wrong Supplier"),
                new SCheck("gen.warn_transfer_negative", "Show Warning of Negative Stock While Doing Stock Transfer"),
                new SCheck("gen.made_by_compulsory", "Made By Is Compulsory In Make & Break"),
                new SCheck("gen.exchange_customer", "Customer Is Compulsory For Exchange")),
            new SGroup("Customer Definition", Green, Green,
                new SRow(new SBox("gen.phone_length", "Phone Number Length", 40), new SButton("Update Existing Customer Database")),
                new SCheck("gen.focus_mobile", "Keep Focus on Mobile Textbox for Customer"),
                new SCheck("gen.customer_warehouse", "Allow To Associate Customer With Warehouse"),
                new SBox("gen.credit_limit", "Default Credit Limit  for Customers", 100),
                new SBox("gen.search_delay", "Delay To Search Customer For Billing and Payment (In Millisecond)", 50),
                new SCheck("gen.remember_group", "Remember Last Selected Customer Group")),
            new SGroup("GRN", Brown, Brown,
                new SCheck("gen.grn_discount_no_effect", "Allow to Add Discount in GRN with No Effect on Purchase Price"),
                new SCheck("gen.grn_charges_supplier", "Allow to Pay Additional Charges in GRN to Supplier")),
            new SGroup("Round off", Orange, Orange,
                new SBox("gen.doc_round_off", "Round off amount to nearest", 60),
                new SCheck("gen.round_off_item_price", "In case of Round off difference, give preference to Item Price Before Tax")),
            new SGroup("", "", "",
                new SSample("Regional Language Font Setting", v => v("gen.regional_font"), Bold: false),
                new SButton("Change Font", 90)),
        ],
        [
            new SGroup("Payment Receipts", Blue, Blue,
                new SBox("gen.receipts", "Number of Receipts Payment to Print", 40),
                new SCheck("gen.receipt_returnable", "Show Returnable Amount PopUp")),
            new SGroup("Sales Return Settings", Maroon, Maroon, new SBox("gen.return_days", "Allow Sales Return from Invoices of last", 40, "days")),
            new SGroup("Purchase Return Settings", Grey, Grey, new SCheck("gen.return_negative_stock", "Allow Negative Stock In Purchase Return")),
            new SGroup("Penalty", Brown, Brown, new SCheck("gen.penalty_credit", "Consider Penalty in Credit Limit"), new SCheck("gen.penalty_fraction", "Consider Fractional Days In Penalty Calculation")),
            new SGroup("Issued Cheque", Brown, Brown, new SCheck("gen.cheque_manual", "Issued Checks are Cleared Manually")),
            new SGroup("Loyalty Point And Store Credit", Blue, Blue,
                new SCheck("gen.loyalty_all", "Show Combined Loyalty Points From All Companies"),
                new SCheck("gen.credit_all", "Show Combined Store Credit From All Companies"),
                new SCheck("gen.loyalty_otp", "Enforce OTP for Loyalty Points Redemption")),
            new SGroup("", "", "", new SLink("Specify Order To Scan From Barcode")),
            new SGroup("Peripheral", Grey, Grey, new SCheck("gen.fiscal_printer", "Using Fiscal Printer"), new SCheck("gen.camera", "Use Attached Camera")),
            new SGroup("ZATCA E-Invoicing", Navy, Navy, new SCheck("gen.zatca", "Enable ZATCA E-Invoice Uploading")),
        ]),
        new STab("Label",
        [
            new SGroup("", "", "", new SLink("Allow Label To Scan From Barcode")),
            new SGroup("Label", Grey, Brown,
                new SCheck("gen.label_transfer", "Ask for Labels in Stock Transfer"),
                new SCheck("gen.label_transfer_compulsory", "Item label is compulsory at the time of Stock Transfer") { Indent = 1, On = "gen.label_transfer" },
                new SCheck("gen.label_current_warehouse", "Scanning with Label Allow only From Current Warehouse"),
                new SCheck("gen.label_invoice", "Item label is compulsory at the time of Sales Invoice and Sales Return."),
                new SCheck("gen.label_partial", "Allow to search label using partial match.")),
        ], []),
        new STab("Stock Transfer",
        [
            new SGroup("", "", Blue,
                new SCheck("gen.transit", "Allow To Keep Stock In Transit"),
                new SCheck("gen.inter_company", "Allow Stock Transactions Between Companies"),
                new SCheck("gen.receive_transit", "Receive Stock in Transit of Current Location") { On = "gen.transit" }),
        ], []),
        new STab("Customer Item", [new SGroup("", "", Blue, new SCheck("gen.customer_item", "New Customer Item must be created on every Customer Receipt"))], []),
        new STab("Employee", [new SGroup("", "", "", new SButton("Commission Script"))], []));

    private static int Int(string text) => int.TryParse(text, out var n) ? n : 0;

    // ---------------------------------------------------------------- Code Format (0189)

    private static SDialog CodeFormat(StoreData store)
    {
        return new SDialog("Code Format", 420, 380, new STab("", [new SGroup("", "", "",
            new SCombo("code.type", "Select Type", ["Advance Booking", "Sales Invoice", "Sales Return", "GRN", "Purchase Order", "Purchase Return", "Estimate", "Stock Transfer", "Receive Payment", "Make Payment"], 160, 150),
            new SSample("Current Code Format", v => Code(store, v), 150, false),
            new SCombo("code.location", "Select Business Location", store.Locations.Select(l => l.ShopName).ToArray(), 200, 150),
            new SSample("Business Location Prefix", v => Prefix(store, v), 150, false),
            new SCombo("code.template", "Select Prefix Template", ["", "[LOC][PREFIX][NUMBER]", "[PREFIX][NUMBER]"], 120, 150),
            new SBox("code.prefix", "Document Prefix", 200, LabelWidth: 150),
            new SBox("code.min_length", "Minimum Code Length", 60, LabelWidth: 150),
            new SBox("code.start", "Code Start Number", 200, LabelWidth: 150),
            new SSample("Sample Code", v => Code(store, v), 150, false),
            new SSample("Sample Barcode Format", v => "||| " + Code(store, v) + " |||", 150, false),
            new SRow(new SButton("Change"), new SSample("Current Fiscal Year", _ => $"{DateTime.Today.Year}", Bold: false)))]))
        { AcceptText = "Apply (F8)" };
    }

    private static string Prefix(StoreData store, Func<string, string> v) =>
        store.Locations.FirstOrDefault(l => l.ShopName == v("code.location"))?.DocumentPrefix ?? store.Locations[0].DocumentPrefix;

    private static string Code(StoreData store, Func<string, string> v)
    {
        var length = Math.Clamp(Int(v("code.min_length")), 1, 12);
        var start = v("code.start").TrimStart('0');
        var number = (start.Length == 0 ? "1" : start).PadLeft(length, '0');
        return v("code.template") == "[PREFIX][NUMBER]" ? v("code.prefix").TrimStart('-') + number : Prefix(store, v) + v("code.prefix") + number;
    }

    // ---------------------------------------------------------------- Serial devices (0188, 0197, 0202)

    private static SGroup PortGroup(string p, string? on) => new("Port Setting", "", "",
        new SCombo($"{p}.baud", "Bits per second", ["110", "300", "1200", "2400", "4800", "9600", "19200", "38400", "57600", "115200"], 110, 100),
        new SCombo($"{p}.data_bits", "Data bits", ["5", "6", "7", "8"], 110, 100),
        new SCombo($"{p}.parity", "Parity", ["None", "Odd", "Even", "Mark", "Space"], 110, 100),
        new SCombo($"{p}.stop_bits", "Stop bits", ["1", "1.5", "2"], 110, 100),
        new SCombo($"{p}.handshake", "Handshake", ["None", "XOnXOff", "RequestToSend", "RequestToSendXOnXOff"], 110, 100)) { On = on };

    private static readonly string[] Ports = ["COM1", "COM2", "COM3", "COM4", "COM5", "COM6"];

    private static SDialog SerialDialog(string title, string p, string enableText, SItem[] portExtras, SGroup[] after, double width, double height)
    {
        var port = PortGroup(p, $"{p}.enabled");
        port = port with { Items = [.. port.Items, .. portExtras] };
        SGroup[] column = [new SGroup("", "", "", new SCheck($"{p}.enabled", enableText), new SCombo($"{p}.port", "Serial Port", Ports, 80) { On = $"{p}.enabled", Indent = 2 }), port, .. after];
        return new SDialog(title, width, height, new STab("", column));
    }

    private static SDialog PoleDisplay() => new("Pole Display Setting", 470, 520, new STab("",
    [
        new SGroup("", "", "", new SCheck("pd.enabled", "VFD used while selling"), new SCombo("pd.port", "Serial Port", Ports, 80) { On = "pd.enabled" }),
        PortGroup("pd", "pd.enabled"),
        new SGroup("", "", "", new SButton("Advance Settings...", 120)),
        new SGroup("Text Setting", "", "",
            new SBox("pd.welcome", "Welcome Text", 170, LabelWidth: 120), new SBox("pd.thanks", "Thank you Text", 170, LabelWidth: 120),
            new SBox("pd.total", "Total Text", 170, LabelWidth: 120), new SBox("pd.balance", "Balance Text", 170, LabelWidth: 120),
            new SBox("pd.wait", "Wait after invoice complete", 40, "Seconds", 120)) { On = "pd.enabled" },
        new SGroup("When Item is Added to the Invoice", "", "",
            new SBox("pd.line1", "Template For First Line", 200, LabelWidth: 130), new SBox("pd.line2", "Template For Second Line", 200, LabelWidth: 130)) { On = "pd.enabled" },
        new SGroup("When Measured Item is Added to the Invoice", "", "",
            new SBox("pd.measured_line1", "Template For First Line", 200, LabelWidth: 130), new SBox("pd.measured_line2", "Template For Second Line", 200, LabelWidth: 130)) { On = "pd.enabled" },
    ]));

    private static SDialog Sms() => new("Send Sms Setting", 640, 540, new STab("",
        [
            new SGroup("SMS device Settings", "", "",
                new SCheck("sms.device", "SMS device is attached to this computer"),
                new SCombo("sms.port", "Serial port", ["No SMS device", .. Ports], 110) { On = "sms.device" }),
            PortGroup("sms", "sms.device"),
            new SGroup("", "", "",
                new SBox("sms.check_seconds", "Check for Sms every", 40, "Seconds", 160),
                new SBox("sms.country_code", "Prefix number with country code", 40, LabelWidth: 160),
                new SBox("sms.mobile_length", "Mobile Number Length", 40, "digits", 160)) { On = "sms.device" },
            new SGroup("Out SMS Queue Settings", "", "",
                new SBox("sms.out_days", "Outgoing SMS will be deleted in", 40, "Day(s)", 190),
                new SBox("sms.retry", "Maximum SMS retry count", 40, LabelWidth: 190),
                new SBox("sms.max_english", "Maximum characters in English SMS", 40, LabelWidth: 190),
                new SBox("sms.max_other", "Maximum characters in Non-English SMS", 40, LabelWidth: 190)),
            new SGroup("In SMS Setting", "", "", new SBox("sms.in_days", "Incoming SMS will be deleted in", 40, "Day(s)", 190)),
        ],
        [
            new SGroup("SMS Gateway Settings  (Transactional Sms)", "", "",
                new SCheck("sms.gateway", "Use SMS gateway for outgoing Transactional SMS"),
                new SNote("Use [TONUMBER] to specify recipient's Number\nUse [MSGTEXT] to specify Text message\nUse [TEXTFORMAT] to specify (Unicode/English)", Blue),
                new SBox("sms.url", "SMS Gateway URL", 300) { On = "sms.gateway" },
                new SCheck("sms.post", "Use http POST call") { On = "sms.gateway" },
                new SBox("sms.post_template", "POST data template", 300) { On = "sms.post" },
                new SBox("sms.content_type", "POST Content Type", 130, LabelWidth: 170) { On = "sms.post" },
                new SBox("sms.gateway_country_code", "Prefix number with country code", 40, LabelWidth: 170) { On = "sms.gateway" },
                new SBox("sms.gateway_mobile_length", "Mobile Number Length", 40, "digits", 170) { On = "sms.gateway" },
                new SBox("sms.unicode_format", "Unicode format", 130, LabelWidth: 170) { On = "sms.gateway" },
                new SBox("sms.english_format", "English format", 130, LabelWidth: 170) { On = "sms.gateway" },
                new SCheck("sms.byte_stream", "Send data as byte stream for unicode") { On = "sms.gateway" },
                new SCheck("sms.break_english", "Logically break long English SMS") { On = "sms.gateway" },
                new SCheck("sms.break_other", "Logically break long non-English SMS") { On = "sms.gateway" },
                new SBox("sms.user", "Gateway User Id", 130, LabelWidth: 170) { On = "sms.gateway" },
                new SNote("Gateway Password : kept by the gateway; enter it in the gateway URL or POST template.", Grey)),
        ]));

    // ---------------------------------------------------------------- User Interface (0198)

    private static SDialog UserInterface() => new("User Interface Setting", 640, 430, new STab("",
        [
            new SGroup("Tabular Setting", "", "",
                new SColor("ui.normal_back", "Normal Row Back Color"), new SColor("ui.normal_text", "Normal Row Text Color"),
                new SColor("ui.alt_back", "Alternate Row Back Color"), new SColor("ui.alt_text", "Alternate Row Text Color"),
                new SColor("ui.sel_back", "Selected Row Back Color"), new SColor("ui.sel_text", "Selected Text Color"),
                new SColor("ui.empty_back", "Background Color For Empty Grid"),
                new SButton("Factory Reset", 90, w =>
                {
                    foreach (var (k, v) in new[] { ("ui.normal_back", "White"), ("ui.normal_text", "Black"), ("ui.alt_back", "SteelBlue"), ("ui.alt_text", "White"),
                                 ("ui.sel_back", "Navy"), ("ui.sel_text", "White"), ("ui.empty_back", "WhiteSmoke"), ("ui.header_text", "Black"), ("ui.header_back", "Gainsboro") })
                        w.SetValue(k, v);
                })),
        ],
        [
            new SGroup("", "", "",
                new SColor("ui.header_text", "Column Header Text Color"), new SColor("ui.header_back", "Column Header Back Color"),
                new SSample("Column Header Font", v => v("ui.header_font")), new SButton("Change Col Header Font"),
                new SSample("Cell Font", v => v("ui.cell_font")), new SButton("Change Cell Font"),
                new SBox("ui.tool_size", "Toolbar Button Size", 50, "( 25 / 50 / 75 )"),
                new SCheck("ui.resize_columns", "Allow To Resize and Reorder Columns in Search Grids"),
                new SCheck("ui.remember_sizes", "Remember Column Sizes and Order After Application Close"),
                new SNote("The new colours and sizes apply to the lists when SmartPOS starts again; that part is not built yet.", Grey)),
        ]));

    // ---------------------------------------------------------------- Financial Account Settings (0200)

    private static SDialog FaSetting(StoreData store)
    {
        SItem Account(string key, string text) => new SRow(new SBox(key, "", 270, ReadOnly: true), new SButton("Change...", 70, w =>
        {
            var rows = store.Table("financial_accounts").Select(r => new NameRow(r.Text("AccountName"))).Where(r => r.Name.Length > 0).ToList();
            var picker = new PickerWindow("Select Financial Account", [new ReportColumn("Account Name", "Name", 260)], rows, r => ((NameRow)r).Name, w.Value(key)) { Owner = w };
            if (picker.ShowDialog() == true && picker.SelectedName is { Length: > 0 } name) w.SetValue(key, name);
        }));
        return new SDialog("Financial Account Settings", 440, 330, new STab("", [new SGroup("", "", "",
            new SNote("All your purchase will be debited under the account selected here :"), Account("fa.purchase", ""),
            new SNote("All your sales will be credited under the account selected here :"), Account("fa.sales", ""),
            new SNote("All your purchase return will be debited under the account selected here :"), Account("fa.purchase_return", ""),
            new SNote("All your sales return will be credited under the account selected here :"), Account("fa.sales_return", ""),
            new SNote("All your Exchange will be debited under the account selected here :"), Account("fa.exchange", ""))]))
        { AcceptText = "OK (F8)" };
    }
}

/// <summary>
/// Category Tree Manager (0201): the trees (Name, Is Used For EShop) with add / edit / delete / set-as-used tiles, the
/// Available Fields, the arrow that adds one, and the Selected Order with up / down / remove and Save.
/// </summary>
public sealed class CategoryTreeWindow : DialogBase
{
    private const string Table = "category_trees";
    private static readonly string[] FieldNames = ["Category", "Brand", "Type", "Unit", "Supplier"];
    private readonly StoreData _store;
    private readonly SidePane _trees = new("", search: true);
    private readonly ListBox _available = new(), _selected = new();
    private List<string> _order = [];

    private readonly bool _isPicker;

    /// <param name="isPicker">Category Tree picker (Pictorial Billing's Category "...", the Item Manager picker's tree
    /// tile): OK (F8) / Cancel at the bottom instead of Close, and OK returns the selected tree.</param>
    public CategoryTreeWindow(StoreData store, bool isPicker = false)
    {
        _store = store;
        _isPicker = isPicker;
        Title = "Category Tree Manager";
        Width = 830; Height = 464;
        SizeToContent = SizeToContent.Manual;
        ResizeMode = ResizeMode.CanResize;
        if (store.Table(Table).Count == 0) store.AddRow(Table, ("Name", "Default"), ("IsUsedForEShop", false), ("Order", store.CategoryTreeOrder("Default").ToList()));

        var tools = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(2) };
        tools.Children.Add(FormBits.Tile("im_add", "Add Category Tree", (_, _) => EditTree(null)));
        tools.Children.Add(FormBits.Tile("sim_edit", "Rename Category Tree", (_, _) => { if (Tree is { } t) EditTree(t); }));
        tools.Children.Add(FormBits.Tile("sim_delete", "Delete Category Tree", (_, _) => DeleteTree()));
        tools.Children.Add(new Rectangle { Width = 23 });
        tools.Children.Add(FormBits.Tile("cm_check", "Use This Tree For EShop", (_, _) => UseForShop()));
        _trees.Column("Name", "[Name]");
        _trees.Column("Is Used For EShop", "[IsUsedForEShop]");
        _trees.Grid.SelectionChanged += (_, _) => ShowTree();

        _available.ItemsSource = FieldNames;
        var add = new Button { Content = ">", Width = 18, Height = 18, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(4) };
        add.SetResourceReference(StyleProperty, "WinButton");
        add.Click += (_, _) => { if (_available.SelectedItem is string f && !_order.Contains(f)) { _order.Add(f); ShowOrder(); } };
        var side = new StackPanel { Margin = new Thickness(4, 14, 4, 0) };
        foreach (var (text, action) in new (string, Action)[] { ("▲", () => Move(-1)), ("▼", () => Move(1)), ("✕", Remove) })
        {
            var b = new Button { Content = text, Width = 22, Height = 22, Margin = new Thickness(0, 0, 0, 6) };
            b.SetResourceReference(StyleProperty, "WinButton");
            b.Click += (_, _) => action();
            side.Children.Add(b);
        }
        side.Children.Add(FormBits.Green("Save", 40, (_, _) => Save()));

        var lists = new Grid();
        foreach (var w in new[] { 1.3, 1.0, 0, 1.0, 0 }) lists.ColumnDefinitions.Add(new ColumnDefinition { Width = w == 0 ? GridLength.Auto : new GridLength(w, GridUnitType.Star) });
        UIElement Titled(string title, UIElement inner) { var d = new DockPanel(); var t = new TextBlock { Text = title }; DockPanel.SetDock(t, Dock.Top); d.Children.Add(t); d.Children.Add(inner); return d; }
        var parts = new UIElement[] { _trees.Root, Titled("Available Fields :", _available), add, Titled("Selected Order :", _selected), side };
        for (var i = 0; i < parts.Length; i++) { Grid.SetColumn(parts[i], i); lists.Children.Add(parts[i]); }

        var close = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(4) };
        if (isPicker) close.Children.Add(FormBits.Green("OK (F8)", 70, (_, _) => Accept()));
        close.Children.Add(FormBits.Green(isPicker ? "Cancel" : "Close", 70, (_, _) => Close(), cancel: true));
        var root = new DockPanel();
        DockPanel.SetDock(tools, Dock.Top);
        DockPanel.SetDock(close, Dock.Bottom);
        root.Children.Add(tools);
        root.Children.Add(close);
        root.Children.Add(lists);
        Content = root;
        _trees.Show(store.Table(Table), r => ((SetUpRecord)r).Text("Name"));
    }

    private SetUpRecord? Tree => _trees.Grid.SelectedItem as SetUpRecord;

    private void ShowTree()
    {
        _order = [.. Tree?.List("Order") ?? []];
        ShowOrder();
    }

    private void ShowOrder()
    {
        _selected.ItemsSource = null;
        _selected.ItemsSource = _order;
    }

    private void Move(int step)
    {
        if (_selected.SelectedItem is not string f) return;
        var i = _order.IndexOf(f);
        var j = i + step;
        if (j < 0 || j >= _order.Count) return;
        (_order[i], _order[j]) = (_order[j], _order[i]);
        ShowOrder();
        _selected.SelectedItem = f;
    }

    private void Remove()
    {
        if (_selected.SelectedItem is string f) { _order.Remove(f); ShowOrder(); }
    }

    private void Save()
    {
        if (Tree is not { } tree) return;
        if (_order.Count == 0) { MessageWindow.ShowInfo(this, "Error", "Select at least one field for the tree."); return; }
        tree["Order"] = new List<string>(_order);
        _store.PersistTables(Table);
        MessageWindow.ShowInfo(this, "Information", "Saved successfully.");
    }

    private void EditTree(SetUpRecord? tree)
    {
        var form = new DetailFormWindow(tree is null ? "Add Category Tree" : "Rename Category Tree",
            [new DetailSection(null, 0, new DetailField("name", "Category Tree Name", tree?.Text("Name") ?? "") { Required = true })],
            validate: f => _store.Table(Table).Any(r => r != tree && string.Equals(r.Text("Name"), f.Text("name"), StringComparison.OrdinalIgnoreCase)) ? "A tree with this name already exists." : null) { Owner = this };
        if (form.ShowDialog() != true) return;
        if (tree is null) tree = _store.AddRow(Table, ("Name", form.Text("name")), ("IsUsedForEShop", false), ("Order", new List<string>()));
        else tree["Name"] = form.Text("name");
        _store.PersistTables(Table);
        _trees.Show(_store.Table(Table), r => ((SetUpRecord)r).Text("Name"));
        _trees.Grid.SelectedItem = tree;
    }

    private void DeleteTree()
    {
        if (Tree is not { } tree) return;
        if (tree.Flag("IsUsedForEShop")) { MessageWindow.ShowInfo(this, "Error", "This tree is used for the eShop. Use another tree for the eShop first."); return; }
        if (!MessageWindow.Confirm(this, "Delete Category Tree", $"Delete the tree \"{tree.Text("Name")}\"?")) return;
        _store.Table(Table).Remove(tree);
        _store.PersistTables(Table);
        _trees.Show(_store.Table(Table), r => ((SetUpRecord)r).Text("Name"));
    }

    private void UseForShop()
    {
        if (Tree is not { } tree) return;
        foreach (var r in _store.Table(Table)) r["IsUsedForEShop"] = r == tree;
        _store.PersistTables(Table);
        _trees.Show(_store.Table(Table), r => ((SetUpRecord)r).Text("Name"));
        _trees.Grid.SelectedItem = tree;
    }

    /// <summary>The "..." beside a Select Category Tree box: the name of the picked tree, or null when cancelled.</summary>
    public static string? Pick(Window? owner, StoreData store)
    {
        var picker = new CategoryTreeWindow(store, isPicker: true) { Owner = owner };
        return picker.ShowDialog() == true ? picker.PickedTree : null;
    }

    /// <summary>Picker mode: the tree picked with OK, and its field order (for example Category > Brand > Type).</summary>
    public string? PickedTree { get; private set; }
    public IReadOnlyList<string> PickedOrder { get; private set; } = [];

    protected override void Accept()
    {
        if (!_isPicker) { Save(); return; }
        if (Tree is not { } tree) { MessageWindow.ShowInfo(this, "Information", "Please select a category tree."); return; }
        PickedTree = tree.Text("Name");
        PickedOrder = _store.CategoryTreeOrder(PickedTree);
        DialogResult = true;
    }
}

/// <summary>Additional Licenses (0203): this computer's id and a key box with Apply for each add-on component.</summary>
public sealed class AdditionalLicensesWindow : DialogBase
{
    public AdditionalLicensesWindow()
    {
        Title = "Additional Licenses";
        Width = 420; Height = 180;
        SizeToContent = SizeToContent.Manual;
        ResizeMode = ResizeMode.NoResize;
        var root = new StackPanel { Margin = new Thickness(6) };
        root.Children.Add(new Border
        {
            BorderBrush = Brushes.Gray, BorderThickness = new Thickness(1), Padding = new Thickness(4), Margin = new Thickness(0, 0, 0, 10),
            Child = new TextBlock { Text = $"Your Computer Id is :    {AboutWindow.ComputerId()}", FontWeight = FontWeights.Bold, FontSize = 12, Foreground = new SolidColorBrush(Color.FromRgb(0x1F, 0x3A, 0x93)), HorizontalAlignment = HorizontalAlignment.Center },
        });
        foreach (var component in new[] { "Payroll Component", "CRM Component" })
        {
            var box = FormBits.Box(170);
            var apply = new Button { Content = "Apply", Width = 50, Margin = new Thickness(6, 0, 0, 0) };
            apply.SetResourceReference(StyleProperty, "WinButton");
            apply.Click += (_, _) => MessageWindow.ShowInfo(this, "Error", box.Text.Trim().Length == 0
                ? $"Enter the license key of the {component}."
                : $"The license key of the {component} is not valid for this computer.");
            root.Children.Add(FormBits.Line(FormBits.Label(component + ":", 140), box, apply));
        }
        var close = FormBits.Green("Close", 70, (_, _) => Close(), cancel: true);
        close.HorizontalAlignment = HorizontalAlignment.Right;
        root.Children.Add(close);
        Content = root;
    }

    protected override void Accept() => Close();
}

/// <summary>
/// Set-Up > Settings (19_Settings/0168): 27 buttons in three columns, each a white box with a blue icon and a bold
/// caption, opening its setting.
/// </summary>
public sealed class SettingsHubView : UserControl
{
    public static readonly (string Id, string Caption, string Icon)[] Buttons =
    [
        ("invoice", "Invoice", "sg_invoice"), ("printer", "Printer", "sg_printer"), ("currency", "Currency", "sg_currency"),
        ("technical", "Technical", "sg_technical"), ("general", "General", "sg_general"), ("date", "Date Settings", "sg_date"),
        ("backup", "Backup", "sg_backup"), ("email", "Email", "sg_email"), ("scale", "Weighing Scale", "sg_scale"),
        ("code_format", "Code Format", "sg_code"), ("fa_fields", "FA Fields", "sg_fa_fields"), ("item_fields", "Item Fields", "sg_item_fields"),
        ("customer_fields", "Customer Fields", "sg_customer_fields"), ("supplier_fields", "Supplier Fields", "sg_supplier_fields"), ("customer_item_fields", "Customer Item Fields", "sg_ci_fields"),
        ("rearrange", "Rearrange", "sg_rearrange"), ("cloud", "Cloud Settings", "sg_cloud"), ("pole", "Pole Display", "sg_pole"),
        ("ui", "User Interface", "sg_ui"), ("online_shop", "Online Shop", "sg_shop"), ("fa_setting", "FA Setting", "sg_fa_setting"),
        ("category_tree", "Category Tree", "sg_category_tree"), ("sms", "SMS Settings", "sg_sms"), ("appointment_fields", "Appointment Fields", "sg_appointment"),
        ("licenses", "Additional Licenses", "sg_licenses"), ("employee_fields", "Employee Fields", "sg_employee_fields"), ("time_token_fields", "Time Token", "sg_time_token"),
    ];

    public SettingsHubView(StoreData store, Action rearrange)
    {
        // 0168 at 1920 px wide: buttons 180 x 36, 29 px between columns and 21 px between rows, starting 111 px in
        // and 38 px down from the page's corner; a 30 px icon square on the left of each.
        var grid = new UniformGrid { Columns = 3, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(111, 38, 0, 0) };
        foreach (var (id, caption, icon) in Buttons)
        {
            var content = new DockPanel();
            var image = new Image { Source = new System.Windows.Media.Imaging.BitmapImage(new Uri($"pack://application:,,,/Assets/Toolbar/{icon}.png")), Width = 30, Height = 30, Margin = new Thickness(2) };
            DockPanel.SetDock(image, Dock.Left);
            content.Children.Add(image);
            content.Children.Add(new TextBlock { Text = caption, FontWeight = FontWeights.Bold, FontSize = 12, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center });
            var button = new Button
            {
                Content = content, Width = 180, Height = 36, Margin = new Thickness(0, 0, 29, 21), Background = Brushes.White,
                BorderBrush = new SolidColorBrush(Color.FromRgb(0x55, 0x55, 0x55)), HorizontalContentAlignment = HorizontalAlignment.Stretch, Padding = new Thickness(0),
                ToolTip = caption, Focusable = true,
            };
            System.Windows.Automation.AutomationProperties.SetName(button, caption);
            button.Click += (_, _) => SettingsDialogs.Open(Window.GetWindow(this)!, store, id, rearrange);
            grid.Children.Add(button);
        }
        var help = new Button { Content = "?", Width = 20, Height = 20, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 6, 8, 0), ToolTip = "Help" };
        help.SetResourceReference(StyleProperty, "HelpTile");
        help.Click += (_, _) => MessageWindow.ShowInfo(Window.GetWindow(this)!, "Information",
            "Click a button to open that setting. In each setting, F8 saves (Apply) and Esc closes without saving.");
        var root = new Grid();
        root.Children.Add(grid);
        root.Children.Add(help);
        Content = root;
    }
}
