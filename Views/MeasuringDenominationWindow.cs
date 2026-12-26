using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using SmartPOSv1.Models;

namespace SmartPOSv1.Views;

/// <summary>Measuring Denomination (tutorial D659): the sizes and pieces of a measured item. With readOnly it only shows them.</summary>
public sealed class MeasuringDenominationWindow : DialogBase
{
    private sealed class Row
    {
        public int No { get; set; }
        public string Qty { get; set; } = "0.00";
        public string Pieces { get; set; } = "0.00";
    }

    private readonly ObservableCollection<Row> _rows = [];
    private readonly CheckBox _piecesOnly = new() { Content = "Consider Only Number of Pieces" };
    private readonly DataGrid _grid = new() { AutoGenerateColumns = false, CanUserDeleteRows = true, CanUserAddRows = false, HeadersVisibility = DataGridHeadersVisibility.Column };
    private readonly bool _readOnly;

    public MeasuringDenominationWindow(string itemName, MeasuringDenomination current, bool readOnly = false)
    {
        _readOnly = readOnly;
        Title = "Measuring Denomination";
        SizeToContent = SizeToContent.Manual;
        Width = 560;
        Height = 420;

        foreach (var r in current.Rows) Add(Sized(r.Qty), Sized(r.Pieces));
        if (!readOnly) Add("0.00", "0.00");
        _piecesOnly.IsChecked = current.PiecesOnly;
        _piecesOnly.IsEnabled = !readOnly;

        _grid.SetResourceReference(StyleProperty, "HdGrid");
        _grid.IsReadOnly = readOnly;
        _grid.Columns.Add(Column("S No.", nameof(Row.No), 70, readOnly: true));
        _grid.Columns.Add(Column("Qty", nameof(Row.Qty), new DataGridLength(1, DataGridLengthUnitType.Star), readOnly));
        _grid.Columns.Add(Column("No of Pieces", nameof(Row.Pieces), new DataGridLength(1, DataGridLengthUnitType.Star), readOnly));
        _grid.ItemsSource = _rows;
        // Typing in the last row opens the next one, as in the original.
        _grid.CellEditEnding += (_, e) =>
        {
            if (e.Row.Item == _rows[^1] && e.EditingElement is TextBox { Text: var text } && Number(text) > 0)
                Dispatcher.BeginInvoke(() => { if (Number(_rows[^1].Qty) > 0 || Number(_rows[^1].Pieces) > 0) Add("0.00", "0.00"); });
        };

        // Enter and Tab go from Qty to No of Pieces and on to the next row, so the sizes can be typed one after the other.
        _grid.PreviewKeyDown += (_, e) =>
        {
            if (readOnly || e.Key is not (Key.Enter or Key.Tab) || Keyboard.Modifiers != ModifierKeys.None || _grid.CurrentCell.Item is not Row row) return;
            var column = _grid.Columns.IndexOf(_grid.CurrentCell.Column);
            _grid.CommitEdit(DataGridEditingUnit.Row, true);
            var at = _rows.IndexOf(row);
            if (column == 2)
            {
                if (at == _rows.Count - 1)
                {
                    if (Number(row.Qty) == 0 && Number(row.Pieces) == 0) return; // an empty last row: Tab leaves the grid
                    Add("0.00", "0.00");
                }
                (at, column) = (at + 1, 1);
            }
            else column = 2;
            Edit(at, column);
            e.Handled = true;
        };

        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 8, 0, 0) };
        if (!readOnly) buttons.Children.Add(Button("OK (F8)", Accept, isCancel: false));
        buttons.Children.Add(Button("Close", Close, isCancel: true));

        var root = new DockPanel { Margin = new Thickness(10) };
        var head = new StackPanel { Margin = new Thickness(0, 0, 0, 6) };
        head.Children.Add(new TextBlock { Text = itemName, FontWeight = FontWeights.Bold, Margin = new Thickness(0, 0, 0, 4) });
        head.Children.Add(_piecesOnly);
        DockPanel.SetDock(head, Dock.Top);
        DockPanel.SetDock(buttons, Dock.Bottom);
        root.Children.Add(head);
        root.Children.Add(buttons);
        root.Children.Add(_grid);
        Content = root;

        Loaded += (_, _) =>
        {
            FocusGrid(_grid);
            if (!readOnly && _rows.Count > 0) Edit(_rows.Count - 1, 1);
        };
    }

    private void Edit(int row, int column)
    {
        _grid.SelectedItem = _rows[row];
        _grid.ScrollIntoView(_rows[row]);
        _grid.UpdateLayout();
        _grid.CurrentCell = new DataGridCellInfo(_rows[row], _grid.Columns[column]);
        _grid.BeginEdit();
    }

    public MeasuringDenomination Result { get; private set; } = new(false, []);

    private void Add(string qty, string pieces) => _rows.Add(new Row { No = _rows.Count + 1, Qty = qty, Pieces = pieces });

    private static string Sized(decimal value) => value.ToString("0.00#", CultureInfo.CurrentCulture);

    private static decimal Number(string text) => decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out var value) ? value : 0;

    private static DataGridTextColumn Column(string header, string property, DataGridLength width, bool readOnly) =>
        new() { Header = header, Width = width, IsReadOnly = readOnly, Binding = new Binding(property) { Mode = readOnly ? BindingMode.OneWay : BindingMode.TwoWay } };

    private static Button Button(string caption, Action run, bool isCancel)
    {
        var button = new Button { Content = caption, MinWidth = 80, IsCancel = isCancel, Margin = new Thickness(6, 0, 0, 0) };
        button.SetResourceReference(StyleProperty, "DialogButton");
        button.Click += (_, _) => run();
        return button;
    }

    protected override void Accept()
    {
        if (_readOnly) { Close(); return; }
        _grid.CommitEdit(DataGridEditingUnit.Row, true);
        var piecesOnly = _piecesOnly.IsChecked == true;
        var rows = new List<MeasuringRow>();
        foreach (var row in _rows)
        {
            var (qty, pieces) = (Number(row.Qty), Number(row.Pieces));
            if (qty == 0 && pieces == 0) continue;
            if (qty < 0 || pieces <= 0 || (!piecesOnly && qty == 0))
            {
                MessageWindow.ShowInfo(this, "Information", $"Enter a quantity and a number of pieces above 0 in row {row.No}.");
                return;
            }
            rows.Add(new MeasuringRow(qty, pieces));
        }
        var result = new MeasuringDenomination(piecesOnly, rows);
        if (result.Total <= 0)
        {
            MessageWindow.ShowInfo(this, "Information", "Enter the pieces being sold.");
            return;
        }
        Result = result;
        DialogResult = true;
    }
}
