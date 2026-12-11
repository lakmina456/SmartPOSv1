using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SmartPOSv1.Models;

namespace SmartPOSv1.Views;

/// <summary>Business Location Manager, opened as a picker from Change Business Location.</summary>
public partial class BusinessLocationManagerWindow : DialogBase
{
    private readonly IReadOnlyList<BusinessLocation> _locations;

    public BusinessLocationManagerWindow(IReadOnlyList<BusinessLocation> locations)
    {
        InitializeComponent();
        _locations = locations;
        Show(locations);
        Loaded += (_, _) => FocusGrid(LocationGrid);
    }

    public BusinessLocation? SelectedLocation => LocationGrid.SelectedItem as BusinessLocation;

    protected override void Accept()
    {
        if (SelectedLocation is not null) DialogResult = true;
    }

    private void Show(IReadOnlyList<BusinessLocation> rows)
    {
        LocationGrid.ItemsSource = rows;
        LocationGrid.SelectedIndex = rows.Count > 0 ? 0 : -1;
        RecordsText.Text = $"Total Records : {rows.Count}";
        OkButton.IsEnabled = rows.Count > 0;
    }

    private void Search_Click(object sender, RoutedEventArgs e) => Search();

    private void SearchBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        e.Handled = true;
        Search();
    }

    private void Search()
    {
        var q = SearchBox.Text.Trim();
        Show(_locations.Where(l => q.Length == 0 ||
                                   l.ShopName.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                                   l.City.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList());
    }

    private void LocationGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e) => Accept();

    private void NotBuilt_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(this, Title, $"{(sender as Button)?.Tag} is not built yet.");
}
