using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace SmartPOSv1.Views;

/// <summary>
/// Advanced Search ("!") on Sales Invoice Manager / Sales Return Manager (behaviour_map 13/14).
/// Comparison radios and column ticks mirror the original; Phase B applies the search text only
/// (column narrowing is recorded for a later pass).
/// </summary>
public sealed class AdvancedSearchWindow : DialogBase
{
    private readonly TextBox _search;
    private readonly CheckBox _orComma;
    private readonly CheckBox _noNumberFormat;
    private readonly RadioButton _and;
    private readonly RadioButton _or;
    private readonly ListBox _columns;
    private readonly string[] _allColumns;

    public AdvancedSearchWindow(string title, IReadOnlyList<string> columns, string? currentSearch = null)
    {
        Title = title;
        Width = 520;
        Height = 420;
        SizeToContent = SizeToContent.Manual;
        _allColumns = columns.ToArray();

        _search = new TextBox
        {
            Height = 22,
            VerticalContentAlignment = VerticalAlignment.Center,
            Text = currentSearch ?? "",
        };
        _orComma = new CheckBox { Content = "OR Comma separated values in search box", Margin = new Thickness(0, 6, 0, 2) };
        _noNumberFormat = new CheckBox { Content = "Do Not Apply Number Formatting", Margin = new Thickness(0, 2, 0, 6) };
        _and = new RadioButton { Content = "AND", GroupName = "cmp", IsChecked = true, Margin = new Thickness(0, 0, 16, 0) };
        _or = new RadioButton { Content = "OR", GroupName = "cmp" };

        _columns = new ListBox { Height = 160, SelectionMode = SelectionMode.Multiple };
        foreach (var c in _allColumns)
            _columns.Items.Add(new ListBoxItem { Content = c, IsSelected = true });

        var selectAll = new Button { Content = "Select All", MinWidth = 72, Margin = new Thickness(0, 0, 4, 0) };
        selectAll.SetResourceReference(StyleProperty, "DialogButton");
        selectAll.Click += (_, _) => SetAllColumns(true);
        var clearAll = new Button { Content = "Clear All", MinWidth = 72 };
        clearAll.SetResourceReference(StyleProperty, "DialogButton");
        clearAll.Click += (_, _) => SetAllColumns(false);

        var ok = new Button { Content = "OK (F8)", MinWidth = 76, Margin = new Thickness(0, 0, 4, 0) };
        ok.SetResourceReference(StyleProperty, "DialogButton");
        ok.Click += Accept_Click;
        var clearSearch = new Button { Content = "Clear Search", MinWidth = 88, Margin = new Thickness(0, 0, 4, 0) };
        clearSearch.SetResourceReference(StyleProperty, "DialogButton");
        clearSearch.Click += (_, _) =>
        {
            Cleared = true;
            SearchText = "";
            DialogResult = true;
        };
        var cancel = new Button { Content = "Cancel", MinWidth = 72, IsCancel = true };
        cancel.SetResourceReference(StyleProperty, "DialogButton");

        var root = new DockPanel { Margin = new Thickness(10) };
        var footer = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Right,
            Margin = new Thickness(0, 10, 0, 0),
        };
        footer.Children.Add(ok);
        footer.Children.Add(clearSearch);
        footer.Children.Add(cancel);
        DockPanel.SetDock(footer, Dock.Bottom);
        root.Children.Add(footer);

        var body = new StackPanel();
        body.Children.Add(new TextBlock
        {
            Text = "( Any of the comma separated text may be present in the row )",
            FontStyle = FontStyles.Italic,
            Margin = new Thickness(0, 0, 0, 2),
        });
        body.Children.Add(new TextBlock
        {
            Text = "( Search text MUST be present in ALL selected columns )",
            FontStyle = FontStyles.Italic,
            Margin = new Thickness(0, 0, 0, 2),
        });
        body.Children.Add(new TextBlock
        {
            Text = "( Search text could be present in ANY of the selected columns )",
            FontStyle = FontStyles.Italic,
            Margin = new Thickness(0, 0, 0, 8),
        });
        body.Children.Add(new TextBlock { Text = "Search text :", FontWeight = FontWeights.Bold, Margin = new Thickness(0, 0, 0, 2) });
        body.Children.Add(_search);
        body.Children.Add(_orComma);
        body.Children.Add(_noNumberFormat);
        body.Children.Add(new TextBlock { Text = "Comparison Operator :", FontWeight = FontWeights.Bold, Margin = new Thickness(0, 6, 0, 4) });
        var cmp = new StackPanel { Orientation = Orientation.Horizontal };
        cmp.Children.Add(_and);
        cmp.Children.Add(_or);
        body.Children.Add(cmp);
        body.Children.Add(new TextBlock { Text = "Columns to Search :", FontWeight = FontWeights.Bold, Margin = new Thickness(0, 8, 0, 4) });
        var colButtons = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 4) };
        colButtons.Children.Add(selectAll);
        colButtons.Children.Add(clearAll);
        body.Children.Add(colButtons);
        body.Children.Add(_columns);
        root.Children.Add(body);
        Content = root;

        Loaded += (_, _) => { _search.Focus(); _search.SelectAll(); };
    }

    /// <summary>Text to apply when OK / Clear Search closes the dialog.</summary>
    public string SearchText { get; private set; } = "";

    /// <summary>True when Clear Search was chosen (caller should also reset filters).</summary>
    public bool Cleared { get; private set; }

    /// <summary>Selected column headers (Phase B: callers may ignore and search all fields).</summary>
    public IReadOnlyList<string> SelectedColumns { get; private set; } = Array.Empty<string>();

    protected override void Accept()
    {
        Cleared = false;
        SearchText = _search.Text.Trim();
        SelectedColumns = _columns.Items.OfType<ListBoxItem>()
            .Where(i => i.IsSelected)
            .Select(i => i.Content?.ToString() ?? "")
            .Where(s => s.Length > 0)
            .ToList();
        DialogResult = true;
    }

    private void SetAllColumns(bool selected)
    {
        foreach (var item in _columns.Items.OfType<ListBoxItem>())
            item.IsSelected = selected;
    }
}
