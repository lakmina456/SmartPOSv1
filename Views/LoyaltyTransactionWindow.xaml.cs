using System.Windows;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>
/// Loyalty Transaction Details (11_Customers/0086), opened from the Customers page for an enrolled customer. Lists the
/// customer's loyalty point movements between From and To (today by default): points earned on each invoice (credit),
/// points taken back when the invoice was cancelled (debit) and points spent (used credit), as worked out by
/// StoreData.LoyaltyTransactions. Company and Business Location narrow the list to the invoices billed there; Customer
/// switches to another enrolled customer. Credit / Debit / Net Total add up the rows shown; Opening and Closing
/// Balance are the customer's points before From and at the end of To.
/// </summary>
public partial class LoyaltyTransactionWindow : DialogBase
{
    private readonly StoreData _store;
    private Customer _customer;
    private string _company = "";
    private BusinessLocation? _location;

    public LoyaltyTransactionWindow(StoreData store, Customer customer)
    {
        InitializeComponent();
        ((System.Windows.Data.Binding)DateColumn.Binding).StringFormat = Services.DateFormatting.Localise("dd/MM/yyyy hh:mm tt");
        _store = store;
        _customer = customer;
        FromDate.SelectedDate = ToDate.SelectedDate = DateTime.Today;
        // The lookup boxes only take a picked value; Delete or Backspace clears Company / Business Location.
        CompanyBox.PreviewKeyDown += (_, e) => Clear(e, () => _company = "");
        LocationBox.PreviewKeyDown += (_, e) => Clear(e, () => _location = null);
        Reload();
        Loaded += (_, _) => FocusGrid(PointsGrid);
    }

    protected override void Accept() => DialogResult = true;

    private void Reload()
    {
        CompanyBox.Text = _company;
        LocationBox.Text = _location?.ShopName ?? "";
        CustomerBox.Text = _customer.Name;
        var from = (FromDate.SelectedDate ?? DateTime.Today).Date;
        var to = (ToDate.SelectedDate ?? DateTime.Today).Date.AddDays(1);
        var all = _store.LoyaltyTransactions(_customer)
            .Where(t => _location is null || t.Location == _location.ShopName)
            .Where(t => _company.Length == 0 || _store.Locations.Any(l => l.ShopName == t.Location && CompanyOf(l) == _company))
            .ToList();
        var shown = all.Where(t => t.Date >= from && t.Date < to).ToList();
        PointsGrid.ItemsSource = shown;
        if (shown.Count > 0) PointsGrid.SelectedIndex = 0;

        static decimal Net(LoyaltyTransaction t) => t.CreditPoints - t.DebitPoints - t.UsedCreditPoints;
        var credit = shown.Sum(t => t.CreditPoints);
        var debit = shown.Sum(t => t.DebitPoints + t.UsedCreditPoints);
        var net = credit - debit;
        CreditText.Text = Format(credit);
        DebitText.Text = Format(debit);
        NetText.Text = Format(Math.Abs(net));
        NetSideText.Text = net >= 0 ? "Cr." : "Db.";
        var opening = all.Where(t => t.Date < from).Sum(Net);
        OpeningText.Text = Format(opening);
        ClosingText.Text = Format(opening + net);
        RecordsText.Text = $"Total Records : {shown.Count}";
    }

    private static string CompanyOf(BusinessLocation l) => l.CompanyName.Length > 0 ? l.CompanyName : l.ShopName;

    private void Clear(System.Windows.Input.KeyEventArgs e, Action clear)
    {
        if (e.Key is not (System.Windows.Input.Key.Delete or System.Windows.Input.Key.Back)) return;
        clear();
        Reload();
        e.Handled = true;
    }

    private void ViewDetails_Click(object sender, RoutedEventArgs e)
    {
        if (FromDate.SelectedDate > ToDate.SelectedDate)
        {
            MessageWindow.ShowWarning(this, Title, "From date cannot be after To date.");
            return;
        }
        Reload();
        FocusGrid(PointsGrid);
    }

    private void Company_Click(object sender, RoutedEventArgs e)
    {
        var names = _store.Locations.Select(CompanyOf).Distinct().Select(n => new NameRow(n)).ToList();
        var picker = new PickerWindow("Select Company", [new ReportColumn("Company Name", "Name", 280)], names, o => ((NameRow)o).Name, _company)
            { Owner = this };
        if (picker.ShowDialog() != true || picker.SelectedName is not { } name) return;
        _company = name;
        if (_location is not null && CompanyOf(_location) != name) _location = null;
        Reload();
    }

    private void Location_Click(object sender, RoutedEventArgs e)
    {
        var picker = new BusinessLocationManagerWindow(_store, isPicker: true, _location?.ShopName) { Owner = this };
        if (picker.ShowDialog() != true || picker.SelectedLocation is not { } location) return;
        _location = location;
        Reload();
    }

    /// <summary>Only customers enrolled for loyalty points have loyalty transactions.</summary>
    private void Customer_Click(object sender, RoutedEventArgs e)
    {
        var enrolled = _store.Customers.Where(c => c.IsLoyaltyEnrolled).ToList();
        var picker = new PickerWindow("Select Customer",
            [new ReportColumn("Customer Code", "Code", 100), new ReportColumn("Name", "Name", 180), new ReportColumn("Loyalty Number", "LoyaltyNumber", 110)],
            enrolled, o => ((Customer)o).Name, _customer.Name) { Owner = this };
        if (picker.ShowDialog() != true || enrolled.FirstOrDefault(c => c.Name == picker.SelectedName) is not { } customer) return;
        _customer = customer;
        Reload();
    }

    private void Help_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(this, "Shortcut keys", "View Details : show the points in the date range\nEsc / F8 : Close");
}
