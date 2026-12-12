using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>
/// Customer Manager opened as a picker (05_Test_Sale_Workflow/0032): customer groups on the left, customers on the
/// right. OK, Enter or a double-click picks the selected customer. Add/edit and the other tiles are not built yet.
/// </summary>
public partial class CustomerManagerWindow : DialogBase
{
    private readonly StoreData _store;

    public CustomerManagerWindow(StoreData store)
    {
        InitializeComponent();
        _store = store;
        PreviewKeyDown += Window_PreviewKeyDown;
        Loaded += (_, _) =>
        {
            SetTileToolTips(this);
            GroupGrid.ItemsSource = _store.CustomerGroups;
            GroupCountText.Text = $"Total Records : {_store.CustomerGroups.Count}";
            GroupGrid.SelectedIndex = 0;
            Refresh();
            FocusGrid(CustomerGrid);
        };
    }

    /// <summary>The customer picked with OK.</summary>
    public Customer? Picked { get; private set; }

    protected override void Accept()
    {
        if (CustomerGrid.SelectedItem is not Customer customer)
        {
            MessageWindow.ShowInfo(this, "Customer Manager", "Select a customer first.");
            return;
        }
        Picked = customer;
        DialogResult = true;
    }

    private void Refresh()
    {
        IEnumerable<Customer> rows = _store.Customers;
        if (ShowAllCheck.IsChecked != true && GroupGrid.SelectedItem is CustomerGroup group)
            rows = rows.Where(c => c.Group == group.Name);
        if (ActiveRadio.IsChecked == true) rows = rows.Where(c => c.IsActive);
        else if (InactiveRadio.IsChecked == true) rows = rows.Where(c => !c.IsActive);
        if (PendingOnlyCheck.IsChecked == true)
        {
            var days = int.TryParse(DaysBox.Text, out var d) && d > 0 ? d : 0;
            var before = DateTime.Now.AddDays(-days);
            rows = rows.Where(c => _store.PendingInvoicesOf(c).Any(i => i.SavedAt <= before));
        }
        var text = SearchBox.Text.Trim();
        if (text.Length > 0)
            rows = rows.Where(c => c.Code.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                                   c.Name.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                                   c.SearchCode.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                                   c.Mobile.Contains(text, StringComparison.OrdinalIgnoreCase));
        var list = rows.ToList();
        var keep = CustomerGrid.SelectedItem as Customer;
        CustomerGrid.ItemsSource = list;
        CustomerGrid.SelectedItem = keep is not null && list.Contains(keep) ? keep : list.FirstOrDefault();
        CountText.Text = $"Showing \"{list.Count}\" Records";
    }

    private void Filter_Changed(object sender, RoutedEventArgs e) => Refresh();
    private void Days_Changed(object sender, TextChangedEventArgs e)
    {
        if (IsLoaded && PendingOnlyCheck.IsChecked == true) Refresh();
    }

    private void GroupGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (IsLoaded) Refresh();
    }

    private void ShowImages_Click(object sender, RoutedEventArgs e)
    {
        var show = ShowImagesCheck.IsChecked == true;
        ImageColumn.Visibility = show ? Visibility.Visible : Visibility.Collapsed;
        CustomerGrid.RowHeight = show ? 66 : 30;
    }

    private void Search_Click(object sender, RoutedEventArgs e) => Refresh();

    private void Search_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        Refresh();
        FocusGrid(CustomerGrid);
        e.Handled = true;
    }

    private void Reset_Click(object sender, RoutedEventArgs e)
    {
        SearchBox.Text = "";
        Refresh();
    }

    /// <summary>→ moves to the next customer in the list.</summary>
    private void Next_Click(object sender, RoutedEventArgs e)
    {
        if (CustomerGrid.Items.Count == 0) return;
        CustomerGrid.SelectedIndex = (CustomerGrid.SelectedIndex + 1) % CustomerGrid.Items.Count;
        CustomerGrid.ScrollIntoView(CustomerGrid.SelectedItem);
    }

    /// <summary>All customers fit on one page in this sample data, so Next Page has nothing more to show.</summary>
    private void NextPage_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(this, "Customer Manager", "All customers are already shown.");

    private void GroupSearch_Click(object sender, RoutedEventArgs e) => SearchGroups();

    private void GroupSearch_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        SearchGroups();
        e.Handled = true;
    }

    private void SearchGroups()
    {
        var text = GroupSearchBox.Text.Trim();
        var groups = _store.CustomerGroups.Where(g => text.Length == 0 ||
                                                       g.Name.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                                                       g.Description.Contains(text, StringComparison.OrdinalIgnoreCase)).ToList();
        GroupGrid.ItemsSource = groups;
        GroupGrid.SelectedItem = groups.FirstOrDefault();
        GroupCountText.Text = $"Total Records : {groups.Count}";
    }

    private void GroupReset_Click(object sender, RoutedEventArgs e)
    {
        GroupSearchBox.Text = "";
        SearchGroups();
    }

    private void GroupNext_Click(object sender, RoutedEventArgs e)
    {
        if (GroupGrid.Items.Count == 0) return;
        GroupGrid.SelectedIndex = (GroupGrid.SelectedIndex + 1) % GroupGrid.Items.Count;
    }

    private void CustomerGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (CustomerGrid.SelectedItem is not null) Accept();
    }

    private void CustomerGrid_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        Accept();
        e.Handled = true;
    }

    private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.F && Keyboard.Modifiers == ModifierKeys.Control)
        {
            SearchBox.Focus();
            e.Handled = true;
        }
    }

    private void Tile_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: string caption } && !caption.StartsWith('/'))
            MessageWindow.ShowInfo(this, "Customer Manager", $"{caption} is not built yet.");
    }

    /// <summary>Enabled tiles carry their caption in Tag; show it as the tool tip.</summary>
    private static void SetTileToolTips(DependencyObject parent)
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is Button { Tag: string caption } button && !caption.StartsWith('/') && button.ToolTip is null)
                button.ToolTip = caption;
            SetTileToolTips(child);
        }
    }

    private void Help_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(this, "Customer Manager Shortcut Keys",
            "Enter / F8 / double-click : pick the selected customer\nCtrl+F : search\nEsc : Cancel");
}
