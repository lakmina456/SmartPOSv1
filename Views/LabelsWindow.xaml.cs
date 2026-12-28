using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SmartPOSv1.Infrastructure;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>
/// Add Labels (tutorial D144): one label number per piece of a bill line. Scan into Select Label or a grid row; a
/// number that is not in the system asks before it is taken.
/// </summary>
public partial class LabelsWindow : DialogBase
{
    private readonly StoreData _store;
    private readonly InvoiceLine _line;
    private readonly IReadOnlyList<InvoiceLine> _bill;
    private readonly string _warehouse;
    private readonly List<Row> _rows;

    public LabelsWindow(StoreData store, InvoiceLine line, IReadOnlyList<InvoiceLine> bill, string warehouse)
    {
        InitializeComponent();
        _store = store;
        _line = line;
        _bill = bill;
        _warehouse = warehouse;
        var current = line.LabelList;
        var count = Math.Max((int)Math.Ceiling(line.Quantity), current.Count);
        _rows = Enumerable.Range(0, count).Select(i => new Row(i + 1, i < current.Count ? current[i] : "")).ToList();
        foreach (var row in _rows) row.PropertyChanged += (_, _) => ShowCount();
        ItemText.Text = line.Product.Name;
        QuantityText.Text = line.Quantity.ToString("0.###");
        LabelGrid.ItemsSource = _rows;
        LabelGrid.PreviewKeyDown += (_, e) =>
        {
            if (e.Key != Key.Delete || e.OriginalSource is TextBox) return;
            RemoveSelected();
            e.Handled = true;
        };
        Loaded += (_, _) => SelectBox.Focus();
        ShowCount();
    }

    /// <summary>The line's label numbers after OK, one per text line.</summary>
    public string Labels { get; private set; } = "";

    private void ShowCount() => CountText.Text = _rows.Count(r => r.Number.Trim().Length > 0).ToString();

    private void Put(string number)
    {
        number = number.Trim();
        if (number.Length == 0) return;
        if (_rows.Any(r => r.Number.Equals(number, StringComparison.OrdinalIgnoreCase)))
            MessageWindow.ShowWarning(this, Title, $"Label {number} is already on this item.");
        else if (_rows.FirstOrDefault(r => r.Number.Trim().Length == 0) is { } row)
        {
            row.Number = number;
            LabelGrid.SelectedItem = row;
        }
        else MessageWindow.ShowWarning(this, Title, "Every piece of this item has a label.");
        SelectBox.Text = "";
    }

    private void Select_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        e.Handled = true;
        Put(SelectBox.Text);
    }

    private void Lookup_Click(object sender, RoutedEventArgs e)
    {
        var free = _store.LabelsInStock(_line.Product.Name, _warehouse)
            .Where(n => !_rows.Any(r => r.Number.Equals(n, StringComparison.OrdinalIgnoreCase))).ToList();
        var picker = new PickerWindow("Select Label", [new ReportColumn("Label Number", nameof(LabelChoice.Number), 260)],
            free.Select(n => new LabelChoice(n)).ToList(), o => ((LabelChoice)o).Number, null) { Owner = this };
        if (picker.ShowDialog() == true && picker.SelectedName is { } picked) Put(picked);
    }

    private void RemoveSelected()
    {
        if (LabelGrid.SelectedItem is Row row) row.Number = "";
    }

    private void Remove_Click(object sender, RoutedEventArgs e) => RemoveSelected();

    protected override void Accept()
    {
        if (!LabelGrid.CommitEdit(DataGridEditingUnit.Row, true)) return;
        var numbers = _rows.Select(r => r.Number.Trim()).Where(n => n.Length > 0).ToList();
        if (numbers.GroupBy(n => n, StringComparer.OrdinalIgnoreCase).FirstOrDefault(g => g.Count() > 1) is { } twice)
        {
            MessageWindow.ShowWarning(this, Title, $"Label {twice.Key} is entered twice.");
            return;
        }
        foreach (var number in numbers)
        {
            if (_bill.Any(l => !ReferenceEquals(l, _line) && l.LabelList.Contains(number, StringComparer.OrdinalIgnoreCase)))
            {
                MessageWindow.ShowWarning(this, Title, $"Label {number} is already on another line of this invoice.");
                return;
            }
            var known = _store.FindLabel(number);
            if (known?.Text("LabelStatus") == "Sold" && !_line.LabelList.Contains(number))
            {
                MessageWindow.ShowWarning(this, Title, $"Label {number} is already sold.");
                return;
            }
            if (known is not null && !_line.LabelList.Contains(number) && _store.LabelElsewhere(known, _warehouse) is { } own)
            {
                MessageWindow.ShowWarning(this, Title, $"Label {number} is in {own}, not in {_warehouse}.");
                return;
            }
            if (known is null && !_line.LabelList.Contains(number) && !MessageWindow.Confirm(this, "Validate Label Number",
                    $"Label:\"{number}\" does not exist in system.\n\nDo you want to Continue ?")) return;
        }
        Labels = string.Join("\n", numbers);
        DialogResult = true;
    }

    private sealed record LabelChoice(string Number);

    private sealed class Row(int serialNo, string number) : ObservableObject
    {
        private string _number = number;

        public int SerialNo { get; } = serialNo;

        public string Number
        {
            get => _number;
            set => SetProperty(ref _number, value ?? "");
        }
    }
}
