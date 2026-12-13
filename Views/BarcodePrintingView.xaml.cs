using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>One barcode label layout row (empty until label designs are stored).</summary>
public sealed record BarcodeLabelRow(string Name, string Description, string Width, string Height);

/// <summary>
/// Set-Up &gt; Barcode Printing (p1_15): empty label list + Rate Card Mapping shell.
/// </summary>
public partial class BarcodePrintingView : UserControl, ISetUpPage
{
    private readonly SetUpContext _context;
    private readonly List<BarcodeLabelRow> _all = [];
    private string _searchText = "";

    public BarcodePrintingView(SetUpContext context)
    {
        InitializeComponent();
        _context = context;
        PreviewKeyDown += View_PreviewKeyDown;
        Loaded += (_, _) => Reload();
    }

    private Window Owner => Window.GetWindow(this)!;

    public void Refresh() => Reload();

    private void Reload()
    {
        IEnumerable<BarcodeLabelRow> list = _all;
        if (_searchText.Length > 0)
            list = list.Where(r => r.Name.Contains(_searchText, StringComparison.OrdinalIgnoreCase) ||
                                   r.Description.Contains(_searchText, StringComparison.OrdinalIgnoreCase));
        var rows = list.ToList();
        LabelGrid.ItemsSource = rows;
        RecordsText.Text = $"Total Records : {rows.Count}";
    }

    private void Search_Click(object sender, RoutedEventArgs e)
    {
        _searchText = SearchBox.Text.Trim();
        Reload();
    }

    private void SearchBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        Search_Click(sender, e);
        e.Handled = true;
    }

    private void Reset_Click(object sender, RoutedEventArgs e)
    {
        SearchBox.Text = _searchText = "";
        Reload();
    }

    private void Next_Click(object sender, RoutedEventArgs e)
    {
        if (_all.Count == 0)
            MessageWindow.ShowInfo(Owner, "Barcode Printing", "There are no barcode label layouts yet.");
    }

    private void RateCard_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(Owner, "Rate Card Mapping",
            "Rate card mapping opens when barcode rate cards are built.");

    private void View_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.F && Keyboard.Modifiers == ModifierKeys.Control)
        {
            SearchBox.Focus();
            SearchBox.SelectAll();
            e.Handled = true;
        }
        else if (e.Key == Key.F3)
        {
            Next_Click(sender, e);
            e.Handled = true;
        }
    }

    private void Help_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(Owner, "Shortcut keys",
            "Ctrl+F : Search\nF3 : Next\nCtrl+PageUp / Ctrl+PageDown : Set-Up pages");
}
