using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Shapes;
using SmartPOSv1.Models;
using SmartPOSv1.Services;
using SmartPOSv1.ViewModels;

namespace SmartPOSv1.Views;

/// <summary>A customer's birthday or anniversary in the coming 30 days (Customers > Birthdays And Anniversaries).</summary>
public sealed record CustomerEventRow(string Code, string Name, string Mobile, string Event, DateTime Date, int DaysLeft);

/// <summary>One customer's sales (Customers > Customer Sales Summary).</summary>
public sealed record CustomerSalesRow(string Code, string Name, string Group, int Invoices, decimal SalesTotal, decimal Pending, DateTime? LastInvoice);

/// <summary>An item's price for a customer group (Customers > Customer Price List).</summary>
public sealed record GroupPriceRow(string Code, string Name, decimal SalesPrice, decimal GroupPrice);

/// <summary>
/// Customers (11_Customers/0084, 0086): the Set-Up page "Customers" and the customer picker of the billing screen
/// (05_Test_Sale_Workflow/0032). The Customer Group pane at the left (Show All, search, Name / Description) narrows the
/// list to the selected group when Show All is not ticked; the orange arrow above the list hides or shows the pane.
/// Filters: Show Images, Show Only Customer With Pending Payment [n] Days (an invoice still unpaid n days after it was
/// billed), Show Active / Show Inactive / Also Show InActive. The list is sorted by Name, as the arrow on the Name
/// header shows. Rows are tall enough for the picture.
/// Tile groups, measured on 0084 (5 | 2 | 3 | 3 | 8 | 4 | 1): the third group's first tile and the loyalty group are
/// greyed out in 0084 (selected customer not enrolled) and the loyalty group is live in 0086 (enrolled customer
/// selected), so the loyalty tiles follow the selected customer. The reference has no tooltips for this screen; all
/// tile tooltips are guesses from their icons, listed in reports/customers-gap-list.md.
/// </summary>
public sealed class CustomerManagerView : RecordManagerView
{
    private const double PaneWidth = 268;
    private readonly CheckBox _showAll = null!, _showImages, _pendingOnly;
    private readonly TextBox _days, _groupSearch;
    private readonly RadioButton _active, _inactive, _alsoInactive;
    private readonly DataGrid _groupGrid;
    private readonly AutoGrid _groupAuto;
    private readonly TextBlock _groupCount;
    private string _groupSearchText = "";

    public CustomerManagerView(StoreData store, bool isPicker = false) : base(store, isPicker)
    {
        static bool Enrolled(object? row) => row is Customer { IsLoyaltyEnrolled: true };

        // ----- main tool strip -----
        UseRights(add: "Customer - Add", delete: "Customer - Delete");
        AddTile("im_add", "Add Customer (Insert)", (_, _) => Add(), right: "Customer - Add");
        AddTile("sim_edit", "Edit Customer", (_, _) => { if (SelectedCustomer is { } c) ShowForm(c, readOnly: false); }, needsRow: true, right: "Customer - Edit");
        AddTile("sim_view", "View Customer (Enter)", (_, _) => { if (Selected is { } r) Open(r); }, needsRow: true);
        AddTile("sim_delete", "Delete Customer (Delete)", (_, _) => { if (Selected is { } r) Delete(r); }, needsRow: true, right: "Customer - Delete");
        AddTile("cm_person_edit", "Change Customer Group", (_, _) => ChangeGroup(), needsRow: true, right: "Customer - Edit");
        AddGap();
        AddTile("cm_card_add", "Enroll For Loyalty Points", (_, _) => Enroll(), enabled: row => row is Customer { IsLoyaltyEnrolled: false }, right: "Customer - Edit");
        AddTile("cm_card_view", "View Loyalty Card", (_, _) => ViewLoyaltyCard(), enabled: Enrolled);
        AddGap();
        AddTile("cm_doc", "Customer Documents", null, enabled: _ => false);
        AddTile("sim_receive", "Receive Payment", (_, _) => ReceivePayment(), needsRow: true, right: "Receive Payment - Add");
        AddTile("cm_people_s", "Sales Executive", null);
        AddGap();
        AddTile("cu_loyalty", "Loyalty Transaction Details", (_, _) => LoyaltyDetails(), enabled: Enrolled);
        AddTile("cu_redeem", "Redeem Loyalty Points", (_, _) => RedeemPoints(), enabled: Enrolled, right: "Customer - Edit");
        AddTile("cu_redeem", "Convert Store Credit To Cash", (_, _) => ConvertStoreCredit(), needsRow: true, right: "Customer - Edit");
        AddTile("cu_loyalty_check", "Adjust Loyalty Points", (_, _) => AdjustPoints(), enabled: Enrolled, right: "Customer - Edit");
        AddGap();
        AddTile("sim_export_grn", "Export Customers", (_, _) => Export());
        AddTile("cu_import", "Import Customers", (_, _) => Import(), right: "Customer - Add");
        AddTile("sid_add_label", "Print Customer Labels", null);
        AddTile("cm_card_rs", "Customer Price List", (_, _) => PriceList(), needsRow: true);
        AddTile("cu_mail_check", "Send Email To Selected Customer", null);
        AddTile("cu_mail", "Send Email To All Customers", null);
        AddTile("cu_mail_red", "Send SMS To Selected Customer", null);
        AddTile("cu_mail_blue", "Send SMS To All Customers", null);
        AddGap();
        AddTile("cu_birthday", "Birthdays And Anniversaries", (_, _) => Birthdays());
        AddTile("cu_sales_chart", "Customer Sales Summary", (_, _) => SalesSummary());
        AddTile("cu_cart", "Customer Sales Invoices", (_, _) => SalesInvoices(), needsRow: true);
        AddTile("cu_ledger", "View Customer Ledger", (_, _) => Ledger(), needsRow: true);
        AddGap();
        AddTile("cu_offer", "Customer Offers", null);

        // ----- second strip: the group pane's tiles, then the arrow that hides the pane -----
        AddTile("cm_list", "Customer Group Manager", (_, _) => ManageGroups(), strip: 2);
        AddTile("cm_filter", "Show Customers Of Selected Group", (_, _) => { _showAll.IsChecked = false; Reload(Selected); }, strip: 2);
        AddTile("cm_tree", "Customer Group Tree", null, strip: 2);
        AddTile("cm_filters", "Advanced Filter", null, strip: 2);
        AddTile("cm_collapse", "Show Customers Of All Groups", (_, _) => { _showAll.IsChecked = true; Reload(Selected); }, strip: 2);
        ToolRow2.Children.Add(new Rectangle { Width = PaneWidth + 6 - 5 * 44 });
        AddTile("cm_back", "Hide / Show Customer Group", (_, _) => LeftPane.Visibility =
            LeftPane.Visibility == Visibility.Visible ? Visibility.Collapsed : Visibility.Visible, strip: 2);

        // ----- Customer Group pane -----
        var pane = new DockPanel();
        var header = new TextBlock { Text = "Customer Group", FontWeight = FontWeights.Bold, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 3, 0, 2) };
        _showAll = new CheckBox { Content = "Show All", IsChecked = true, Margin = new Thickness(4, 2, 0, 4) };
        _showAll.Click += (_, _) => Reload(Selected);
        _groupSearch = new TextBox { Width = 136, Height = 18 };
        _groupSearch.SetResourceReference(StyleProperty, "FormBox");
        _groupSearch.KeyDown += (_, e) => { if (e.Key == Key.Enter) { e.Handled = true; SearchGroups(_groupSearch.Text.Trim()); } };
        var groupSearchRow = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 0, 4, 4) };
        groupSearchRow.Children.Add(_groupSearch);
        groupSearchRow.Children.Add(PaneButton("Search", 50, "Search groups", () => SearchGroups(_groupSearch.Text.Trim())));
        groupSearchRow.Children.Add(PaneButton("!", 16, "Show all groups", () => { _groupSearch.Text = ""; SearchGroups(""); }));
        groupSearchRow.Children.Add(PaneButton("->", 18, "Next group", NextGroup));
        _groupGrid = new DataGrid { HeadersVisibility = DataGridHeadersVisibility.Column };
        _groupGrid.SetResourceReference(StyleProperty, "HdListGrid");
        _groupAuto = new AutoGrid(_groupGrid);
        _groupGrid.SelectionChanged += (_, _) => { if (_showAll.IsChecked != true) Reload(Selected); };
        _groupCount = new TextBlock { HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 4, 0, 6) };
        foreach (var top in new FrameworkElement[] { header, _showAll, groupSearchRow })
        {
            DockPanel.SetDock(top, Dock.Top);
            pane.Children.Add(top);
        }
        DockPanel.SetDock(_groupCount, Dock.Bottom);
        pane.Children.Add(_groupCount);
        pane.Children.Add(_groupGrid);
        LeftPane.Width = PaneWidth;
        LeftPane.Child = pane;
        LeftPane.Visibility = Visibility.Visible;
        SearchGroups("");

        // ----- filters -----
        var row1 = AddFilterRow();
        _showImages = AddCheck(row1, "Show Images", isChecked: true, left: 4);
        _showImages.Click += (_, _) => ShowImages(_showImages.IsChecked == true);
        var row2 = AddFilterRow();
        _pendingOnly = AddCheck(row2, "Show Only Customer With Pending Payment", left: 4);
        _days = AddNumberBox(row2, "0", 66, "Days");
        var row3 = AddFilterRow();
        _active = AddRadio(row3, "show", "Show Active", isChecked: true, left: 4);
        _inactive = AddRadio(row3, "show", "Show Inactive");
        _alsoInactive = AddRadio(row3, "show", "Also Show InActive");

        // ----- list (0084 widths); columns after Telephone Number are past the right edge of 0084 (guesses) -----
        AddImageColumn("PicturePath", 100);
        AddColumn("Customer Code", "Code");
        AddColumn("Name", "Name", sorted: System.ComponentModel.ListSortDirection.Ascending);
        AddColumn("Search Code", "SearchCode");
        AddColumn("Customer Group Name", "Group");
        AddColumn("Is Enrolled For Loyalty Points", "IsLoyaltyEnrolledText");
        AddColumn("Loyalty Number", "LoyaltyNumber");
        AddColumn("Current Store Credit", "StoreCredit", CellKind.Number, "N2");
        AddColumn("Mobile Number", "Mobile");
        AddColumn("Telephone Number", "Telephone");
        AddColumn("Loyalty Points", "LoyaltyPoints", CellKind.Number, "N2");
        AddColumn("E Mail", "Email");
        AddColumn("Address 1", "Address1");
        AddColumn("City", "City");

        Store.RefreshLoyaltyPoints();
        Reload();
    }

    /// <summary>Set-Up passes its context so Receive Payment and Sales Invoices use the billing screen's services.</summary>
    public SetUpContext? Context { get; set; }

    protected override string Title => "Customers";
    public Customer? SelectedCustomer => Selected as Customer;
    private CustomerGroup? SelectedGroup => _groupGrid.SelectedItem as CustomerGroup;

    protected override string HelpText => base.HelpText + "\nThe arrow above the list hides or shows the Customer Group pane.";

    protected override IEnumerable<object> LoadRows()
    {
        IEnumerable<Customer> rows = Store.Customers;
        if (_showAll.IsChecked != true && SelectedGroup is { } group) rows = rows.Where(c => c.Group == group.Name);
        if (_active.IsChecked == true) rows = rows.Where(c => c.IsActive);
        else if (_inactive.IsChecked == true) rows = rows.Where(c => !c.IsActive);
        if (_pendingOnly.IsChecked == true)
        {
            var days = int.TryParse(_days.Text, out var d) && d > 0 ? d : 0;
            var before = DateTime.Now.AddDays(-days);
            rows = rows.Where(c => Store.PendingInvoicesOf(c).Any(i => i.SavedAt <= before));
        }
        return rows.OrderBy(c => c.Name, StringComparer.OrdinalIgnoreCase);
    }

    protected override string SearchTextOf(object row)
    {
        var c = (Customer)row;
        return $"{c.Code} {c.Name} {c.SearchCode} {c.Mobile} {c.Telephone} {c.LoyaltyNumber} {c.Email}";
    }

    protected override void ResetFilters()
    {
        _active.IsChecked = true;
        _pendingOnly.IsChecked = false;
        _days.Text = "0";
        _showAll.IsChecked = true;
    }

    protected override string? CannotPick(object row) =>
        ((Customer)row).IsActive ? null : $"{((Customer)row).Name} is inactive, so the customer cannot be picked.";

    public override void Refresh()
    {
        Store.RefreshLoyaltyPoints();
        SearchGroups(_groupSearchText);
        base.Refresh();
    }

    // ================= Group pane =================

    private void SearchGroups(string text)
    {
        _groupSearchText = text;
        var keep = SelectedGroup?.Name;
        var groups = Store.CustomerGroups.Where(g => text.Length == 0 || g.Name.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                                                      g.Description.Contains(text, StringComparison.OrdinalIgnoreCase)).ToList();
        _groupAuto.Show([new("Name", "Name"), new("Description", "Description", Fill: true)], groups, null);
        _groupGrid.SelectedItem = groups.FirstOrDefault(g => g.Name == keep) ?? groups.FirstOrDefault();
        _groupCount.Text = $"Total Records : {groups.Count}";
    }

    private void NextGroup()
    {
        if (_groupGrid.Items.Count == 0) return;
        _groupGrid.SelectedIndex = (_groupGrid.SelectedIndex + 1) % _groupGrid.Items.Count;
        _groupGrid.ScrollIntoView(_groupGrid.SelectedItem);
    }

    private void ManageGroups()
    {
        new CustomerGroupManagerWindow(Store) { Owner = Owner }.ShowDialog();
        SearchGroups(_groupSearchText);
        Reload(Selected);
    }

    private static Button PaneButton(string text, double width, string toolTip, Action click)
    {
        var button = new Button { Content = text, Width = width, Height = 18, Margin = new Thickness(3, 0, 0, 0), ToolTip = toolTip };
        button.SetResourceReference(StyleProperty, "WinButton");
        button.Click += (_, _) => click();
        return button;
    }

    // ================= Add / Edit / View / Delete =================

    protected override void Add() => ShowForm(null, readOnly: false);
    protected override void Open(object row) => ShowForm((Customer)row, readOnly: true);

    /// <summary>
    /// Add New Customer (0085), also Edit and View. Three columns as in the reference: Customer Details and Customer
    /// Loyalty; the Shipping / Billing Address tabs and Credit Limit / FA; the picture, Business Location, Created By,
    /// Customer Since Date, Customer Group and Financial Account. Customer Display Name sits under the first column.
    /// </summary>
    private void ShowForm(Customer? customer, bool readOnly) => ShowForm(customer, readOnly, Owner);

    /// <summary>
    /// Add New Customer from the billing screen's Customer box (tutorial D063), the mobile number filled in. The saved
    /// customer, or null when the window was cancelled or the save refused.
    /// </summary>
    public static Customer? AddWithMobile(StoreData store, string mobile, Window owner) =>
        new CustomerManagerView(store, isPicker: true).ShowForm(null, readOnly: false, owner, mobile,
            store.Settings.Flag("gen.focus_mobile") ? "mobile" : null);

    private Customer? ShowForm(Customer? customer, bool readOnly, Window owner, string mobile = "", string? focus = null)
    {
        var c = customer;
        var title = c is null ? "Add New Customer" : readOnly ? "View Customer" : "Edit Customer";
        var code = c?.Code ?? Store.NextCustomerCode();
        var pending = c is null ? 0 : Store.PendingFromCustomer(c);
        string D(DateTime? d) => DetailField.DateText(d);
        Func<string, string?> PickFrom(string pickerTitle, IEnumerable<string> names, string header) => current =>
        {
            var picker = new PickerWindow(pickerTitle, [new ReportColumn(header, "Name", 260)], names.Select(n => new NameRow(n)).ToList(),
                o => ((NameRow)o).Name, current) { Owner = owner };
            return picker.ShowDialog() == true ? picker.SelectedName : null;
        };
        Action<DetailFormWindow> ClearDate(string key) => f => f.SetValue(key, "");

        var sections = new List<DetailSection>
        {
            new(null, 0,
                new DetailField("code", "Customer Code", code)
                {
                    ReadOnly = true, BoxWidth = 160,
                    ToolTip = "Codes are given in order. Define my own Code lets you type one for a new customer.",
                }),
            new("Customer Details", 0,
                new DetailField("first", "First Name", c?.FirstName ?? ""),
                new DetailField("last", "Last Name", c?.LastName ?? ""),
                new DetailField("active", "Is Active", (c?.IsActive ?? true).ToString(), DetailKind.Check),
                new DetailField("search", "Search Code", c?.SearchCode ?? "") { BoxWidth = 86 },
                new DetailField("birth", "Birth Date", D(c?.BirthDate), DetailKind.Date) { BoxWidth = 92, ButtonText = "Clear", ButtonAction = ClearDate("birth") },
                new DetailField("anniversary", "Anniversary Date", D(c?.AnniversaryDate), DetailKind.Date) { BoxWidth = 92, ButtonText = "Clear", ButtonAction = ClearDate("anniversary") },
                new DetailField("vat", "VAT No", c?.VatNo ?? "") { BoxWidth = 64 },
                new DetailField("cst", "CST No", c?.CstNo ?? "") { BoxWidth = 64 },
                new DetailField("tin", "TIN No", c?.TinNo ?? "") { BoxWidth = 64 },
                new DetailField("pan", "PAN No", c?.PanNo ?? "") { BoxWidth = 64 },
                new DetailField("gst", "GST No", c?.GstNo ?? "") { BoxWidth = 142 }),
            new("Customer Loyalty", 0,
                new DetailField("enrolled", "Is Enrolled For Loyalty Points", (c?.IsLoyaltyEnrolled ?? false).ToString(), DetailKind.Check),
                new DetailField("loyaltyNo", "Loyalty Number", c?.LoyaltyNumber ?? "")
                {
                    BoxWidth = 140, EnabledBy = "enrolled", ButtonText = "Auto-Generate Number",
                    ButtonAction = f => f.SetValue("loyaltyNo", Store.NextLoyaltyNumber()),
                },
                new DetailField("enrolledOn", "Enrollment Date", c?.EnrollmentDate?.ToString("dd/MM/yyyy") ?? "...", DetailKind.Label),
                new DetailField("points", "Loyalty Points", (c?.LoyaltyPoints ?? 0).ToString("N2"), DetailKind.Label),
                new DetailField("referrer", "Referred By (For Loyalty Points)", c?.ReferredBy ?? "", DetailKind.Lookup)
                {
                    BoxWidth = 112, EnabledBy = "enrolled",
                    Pick = PickFrom("Select Customer", Store.Customers.Where(x => x != c).Select(x => x.Name), "Customer"),
                },
                new DetailField("toReferrer", "Is Loyalty Points to Referrer on Every Invoice", (c?.LoyaltyToReferrerOnEveryInvoice ?? false).ToString(), DetailKind.Check)
                    { EnabledBy = "enrolled" }),
            new("Customer Display Name", 0,
                new DetailField("display", "Customer Name For Display", c?.DisplayName ?? "")
                {
                    BoxWidth = 160, ButtonText = "Name by Template",
                    ButtonAction = f => f.SetValue("display", $"{f.Current("first")} {f.Current("last")}".Trim()),
                }),
        };
        foreach (var (tab, billing) in new[] { ("Shipping Address", false), ("Billing Address", true) })
        {
            string P(string key) => billing ? "b" + key : key;
            sections.Add(new DetailSection(null, 1,
                new DetailField(P("addr1"), "Address Line 1", (billing ? c?.BillingAddress1 : c?.Address1) ?? "") { BoxWidth = 158 },
                new DetailField(P("addr2"), "Address Line 2", (billing ? c?.BillingAddress2 : c?.Address2) ?? "") { BoxWidth = 158 },
                new DetailField(P("city"), "City", (billing ? c?.BillingCity : c?.City) ?? "") { BoxWidth = 158 },
                new DetailField(P("state"), "State", (billing ? c?.BillingState : c?.State) ?? "") { BoxWidth = 137 },
                new DetailField(P("zip"), "Zip Code", (billing ? c?.BillingZip : c?.Zip) ?? "") { BoxWidth = 72 },
                new DetailField(P("country"), "Country", (billing ? c?.BillingCountry : c?.Country) ?? "Sri Lanka") { BoxWidth = 144 },
                new DetailField(P("phone"), "Telephone Number", (billing ? c?.BillingTelephone : c?.Telephone) ?? "") { BoxWidth = 100 },
                new DetailField(P("mobile"), "Mobile Number", (billing ? c?.BillingMobile : c?.Mobile ?? mobile) ?? "") { BoxWidth = 100 },
                new DetailField(P("email"), "E Mail", (billing ? c?.BillingEmail : c?.Email) ?? "") { BoxWidth = 158 },
                new DetailField(P("gstAddr"), "GST No", (billing ? c?.BillingGstNo : c?.GstNo) ?? "") { BoxWidth = 155 }) { Tab = tab });
        }
        sections.Add(new DetailSection("Credit Limit / FA", 1,
            new DetailField("defaultLimit", "Use System Default Credit Limit", (c?.UseSystemDefaultCreditLimit ?? true).ToString(), DetailKind.Check),
            new DetailField("limit", "Credit Limit", (c?.CreditLimit ?? 0).ToString("N2"), DetailKind.Number) { BoxWidth = 90, EnabledBy = "!defaultLimit" },
            new DetailField("fa", "FA Balance", pending.ToString("N2"), DetailKind.Label) { ToolTip = "What the customer still owes on invoices" }));
        sections.Add(new DetailSection(null, 2,
            new DetailField("picture", "", c?.PicturePath ?? "/Assets/Customers/person.png", DetailKind.Picture),
            new DetailField("camera", "", "", DetailKind.Label) { ButtonText = "Take Picture with Attached Camera", ButtonAction = f => NotBuilt(f, "Take Picture with Attached Camera") },
            new DetailField("location", "Business Location", c?.BusinessLocation ?? CurrentLocation.ShopName, DetailKind.Lookup)
            {
                BoxWidth = 140,
                Pick = current =>
                {
                    var picker = new BusinessLocationManagerWindow(Store, isPicker: true, current) { Owner = owner };
                    return picker.ShowDialog() == true ? picker.SelectedLocation?.ShopName : null;
                },
            },
            new DetailField("createdBy", "Created By", c?.CreatedBy ?? "Admin", DetailKind.Lookup)
                { BoxWidth = 140, Pick = PickFrom("Select Employee", new[] { "Admin" }.Concat(Store.EmployeeNames), "Name") },
            new DetailField("since", "Customer Since Date", D(c?.CustomerSince ?? DateTime.Today), DetailKind.Date) { BoxWidth = 140 }));
        sections.Add(new DetailSection("Customer Group", 2,
            new DetailField("group", "Customer Group", c?.Group ?? SelectedGroup?.Name ?? Store.CustomerGroups[0].Name, DetailKind.Lookup)
                { BoxWidth = 140, Required = true, Pick = PickFrom("Select Customer Group", Store.CustomerGroups.Select(g => g.Name), "Customer Group") }));
        sections.Add(new DetailSection("Financial Account", 2,
            new DetailField("opening", "Opening Balance", (c?.OpeningBalance ?? 0).ToString("N2"), DetailKind.Number)
            {
                BoxWidth = 60, ReadOnly = true, Suffix = "Cr", ButtonText = "Change",
                ButtonAction = f =>
                {
                    var prompt = new TextPromptWindow("Opening Balance", "Opening balance of the customer's account (Cr):", f.Current("opening"), numeric: true) { Owner = f };
                    if (prompt.ShowDialog() == true && decimal.TryParse(prompt.Value, out var amount)) f.SetValue("opening", amount.ToString("N2"));
                },
            }));

        var form = new DetailFormWindow(title, sections, readOnly, validate: f =>
        {
            // As the original: a new customer saved with a mobile number only takes it as the first name.
            if (c is null && f.Text("first").Length == 0 && f.Text("mobile").Length > 0 &&
                MessageWindow.Confirm(f, "Information", "Do you want to keep first name as 'Mobile number' ?"))
                f.SetValue("first", f.Text("mobile"));
            if (f.Text("first").Length == 0) return "First Name cannot be empty.";
            if (f.Checked("enrolled") && f.Text("loyaltyNo").Length > 0 &&
                Store.Customers.Any(x => x != c && x.LoyaltyNumber.Equals(f.Text("loyaltyNo"), StringComparison.OrdinalIgnoreCase)))
                return $"The loyalty number {f.Text("loyaltyNo")} is already used by another customer.";
            if (!f.Checked("defaultLimit") && f["limit"].Number < 0) return "Credit Limit cannot be negative.";
            if (Store.CustomerGroups.All(g => g.Name != f.Text("group"))) return "Select the customer group from the list.";
            if (f.Text("code").Length == 0) return "Customer Code cannot be empty.";
            if (c is null && Store.Customers.Any(x => x.Code.Equals(f.Text("code"), StringComparison.OrdinalIgnoreCase)))
                return $"Customer code {f.Text("code")} is already used.";
            return null;
        }, width: 958, height: 713, extraButtons:
        [
            ("Define my own Code", f =>
            {
                if (c is not null) { MessageWindow.ShowInfo(f, title, "The code of a saved customer cannot be changed."); return; }
                var prompt = new TextPromptWindow("Define my own Code", "Customer Code:", f.Current("code")) { Owner = f };
                if (prompt.ShowDialog() == true && prompt.Value.Length > 0) f.SetValue("code", prompt.Value);
            }),
            ("Attachments", f => NotBuilt(f, "Attachments")),
            ("Customer Fields", f => NotBuilt(f, "Customer Fields")),
        ]) { Owner = owner, FocusKey = focus };
        if (form.ShowDialog() != true || readOnly) return null;

        var target = c ?? new Customer { Code = form.Text("code"), Name = "" };
        var backup = Snapshot(target);
        target.FirstName = form.Text("first");
        target.LastName = form.Text("last");
        target.Name = $"{target.FirstName} {target.LastName}".Trim();
        target.IsActive = form.Checked("active");
        target.SearchCode = form.Text("search");
        target.BirthDate = form["birth"].Date;
        target.AnniversaryDate = form["anniversary"].Date;
        target.VatNo = form.Text("vat");
        target.CstNo = form.Text("cst");
        target.TinNo = form.Text("tin");
        target.PanNo = form.Text("pan");
        target.GstNo = form.Text("gst");
        var wasEnrolled = target.IsLoyaltyEnrolled;
        target.IsLoyaltyEnrolled = form.Checked("enrolled");
        target.LoyaltyNumber = target.IsLoyaltyEnrolled ? form.Text("loyaltyNo") : "";
        if (!target.IsLoyaltyEnrolled) target.EnrollmentDate = null;
        else if (!wasEnrolled) target.EnrollmentDate = DateTime.Today;
        target.ReferredBy = target.IsLoyaltyEnrolled ? form.Text("referrer") : "";
        target.LoyaltyToReferrerOnEveryInvoice = target.IsLoyaltyEnrolled && form.Checked("toReferrer");
        target.DisplayName = form.Text("display");
        target.Address1 = form.Text("addr1");
        target.Address2 = form.Text("addr2");
        target.City = form.Text("city");
        target.State = form.Text("state");
        target.Zip = form.Text("zip");
        target.Country = form.Text("country");
        target.Telephone = form.Text("phone");
        target.Mobile = form.Text("mobile");
        target.Email = form.Text("email");
        target.BillingAddress1 = form.Text("baddr1");
        target.BillingAddress2 = form.Text("baddr2");
        target.BillingCity = form.Text("bcity");
        target.BillingState = form.Text("bstate");
        target.BillingZip = form.Text("bzip");
        target.BillingCountry = form.Text("bcountry");
        target.BillingTelephone = form.Text("bphone");
        target.BillingMobile = form.Text("bmobile");
        target.BillingEmail = form.Text("bemail");
        target.BillingGstNo = form.Text("bgstAddr");
        target.UseSystemDefaultCreditLimit = form.Checked("defaultLimit");
        if (!target.UseSystemDefaultCreditLimit) target.CreditLimit = form["limit"].Number;
        target.BusinessLocation = form.Text("location");
        target.CreatedBy = form.Text("createdBy");
        target.CustomerSince = form["since"].Date ?? DateTime.Today;
        target.Group = form.Text("group");
        target.OpeningBalance = form["opening"].Number;
        try { Store.SaveCustomer(target, isNew: c is null); }
        catch (InvalidOperationException ex)
        {
            if (c is not null) Restore(c, backup);
            MessageWindow.ShowWarning(owner, title, ex.Message);
            return null;
        }
        if (!LoadRows().Contains(target)) { _showAll.IsChecked = true; _alsoInactive.IsChecked = true; _pendingOnly.IsChecked = false; }
        Reload(target);
        return target;
    }

    /// <summary>The values an edit can change, so a refused save puts the customer back as it was.</summary>
    private static Dictionary<string, object?> Snapshot(Customer c) =>
        typeof(Customer).GetProperties().Where(p => p.CanWrite && p.SetMethod!.IsPublic && !p.SetMethod.ReturnParameter.GetRequiredCustomModifiers()
                .Any(m => m.Name == "IsExternalInit"))
            .ToDictionary(p => p.Name, p => p.GetValue(c));

    private static void Restore(Customer c, Dictionary<string, object?> values)
    {
        foreach (var (name, value) in values) typeof(Customer).GetProperty(name)!.SetValue(c, value);
    }

    private static void NotBuilt(Window owner, string what) => MessageWindow.ShowInfo(owner, what, $"{what} is not built yet.");

    protected override void Delete(object row)
    {
        var c = (Customer)row;
        if (!MessageWindow.Confirm(Owner, "Delete Customer", $"Delete customer {c.Name} ({c.Code})?")) return;
        try { Store.DeleteCustomer(c); }
        catch (InvalidOperationException ex)
        {
            MessageWindow.ShowWarning(Owner, "Delete Customer", ex.Message);
            return;
        }
        Reload();
    }

    // ================= Other tiles =================

    private void ChangeGroup()
    {
        if (SelectedCustomer is not { } c) return;
        var picker = new PickerWindow("Select Customer Group", [new ReportColumn("Name", "Name", 140), new ReportColumn("Description", "Description", 180)],
            Store.CustomerGroups, o => ((CustomerGroup)o).Name, c.Group) { Owner = Owner };
        if (picker.ShowDialog() != true || picker.SelectedName is not { } name || name == c.Group) return;
        c.Group = name;
        if (!LoadRows().Contains(c)) _showAll.IsChecked = true;
        Reload(c);
    }

    private void Enroll()
    {
        if (SelectedCustomer is not { IsLoyaltyEnrolled: false } c) return;
        if (!MessageWindow.Confirm(Owner, "Enroll For Loyalty Points", $"Enroll {c.Name} for loyalty points?")) return;
        c.IsLoyaltyEnrolled = true;
        c.LoyaltyNumber = "";
        c.EnrollmentDate = DateTime.Today;
        Store.SaveCustomer(c, isNew: false, checkMobile: false);
        Reload(c);
        MessageWindow.ShowInfo(Owner, "Enroll For Loyalty Points", $"{c.Name} is enrolled with loyalty number {c.LoyaltyNumber}.");
    }

    private void ViewLoyaltyCard()
    {
        if (SelectedCustomer is not { IsLoyaltyEnrolled: true } c) return;
        Store.RefreshLoyaltyPoints(c);
        MessageWindow.ShowInfo(Owner, "Loyalty Card",
            $"{c.Name}\nLoyalty Number : {c.LoyaltyNumber}\nEnrolled On : {c.EnrollmentDate:dd/MM/yyyy}\nLoyalty Points : {c.LoyaltyPoints:N2}");
    }

    private void LoyaltyDetails()
    {
        if (SelectedCustomer is not { IsLoyaltyEnrolled: true } c) return;
        new LoyaltyTransactionWindow(Store, c) { Owner = Owner }.ShowDialog();
    }

    /// <summary>
    /// Redeem Loyalty Points: points to store credit at Set-Up > Loyalty Points' redemption rate. The reference
    /// screenshots do not open this tile, so the form follows the other small SmartPOS forms.
    /// </summary>
    /// <summary>Convert Store Credit In Cash (guide D235): the cash comes from this computer's drawer.</summary>
    private void ConvertStoreCredit()
    {
        if (SelectedCustomer is not { } c) return;
        var register = Context?.Register ?? Register ?? CurrentLocation.Registers[0];
        if (c.StoreCredit <= 0) { MessageWindow.ShowInfo(Owner, "Information", $"{c.Name} has no store credit."); return; }
        var amount = new FormField("Convert Store Credit", c.StoreCredit.ToString("0.00"), FieldKind.Number, required: true);
        var form = new FieldFormWindow("Convert Store Credit In Cash",
        [
            new FormField("Name", c.Name) { ReadOnly = true },
            new FormField("Available Store Credit", c.StoreCredit.ToString("N2")) { ReadOnly = true },
            amount,
            new FormField("Cash Register", register.Name) { ReadOnly = true },
        ], validate: _ => amount.Number <= 0 || amount.Number > c.StoreCredit ? $"Enter an amount from 0.01 to {c.StoreCredit:N2}." : null) { Owner = Owner };
        if (form.ShowDialog() != true) return;
        try
        {
            var number = Store.ConvertStoreCredit(c, amount.Number, register, DateTime.Now);
            MessageWindow.ShowInfo(Owner, "Information", $"{amount.Number:N2} paid in cash from {register.Name} ({number}).");
        }
        catch (InvalidOperationException ex) { MessageWindow.ShowWarning(Owner, "Convert Store Credit", ex.Message); }
        Reload(c);
    }

    private void RedeemPoints()
    {
        if (SelectedCustomer is not { IsLoyaltyEnrolled: true } c) return;
        var reason = c.LoyaltyPoints <= 0 ? $"{c.Name} has no loyalty points to redeem." : Store.CannotRedeemLoyalty(c, c.LoyaltyPoints);
        if (reason is not null)
        {
            MessageWindow.ShowWarning(Owner, "Redeem Loyalty Points", reason);
            return;
        }
        var fields = new List<FormField>
        {
            new("Customer", c.Name) { ReadOnly = true }, new("Current Loyalty Points", c.LoyaltyPoints.ToString("0.##")) { ReadOnly = true },
            new("Points To Redeem", c.LoyaltyPoints.ToString("0.##"), FieldKind.Number, required: true),
        };
        var form = new FieldFormWindow("Redeem Loyalty Points", fields,
            validate: f => Store.CannotRedeemLoyalty(c, f[2].Number) ?? (Store.StoreCreditForPoints(f[2].Number) <= 0 ? "These points are worth no store credit." : null))
            { Owner = Owner };
        if (form.ShowDialog() != true) return;
        try
        {
            var points = fields[2].Number;
            var credit = Store.RedeemLoyaltyPoints(c, points, DateTime.Now);
            var message = $"{points:0.##} loyalty points of {c.Name} redeemed for {credit:N2} store credit.";
            Context?.Messages.Add(message);
            MessageWindow.ShowInfo(Owner, "Redeem Loyalty Points", message);
        }
        catch (InvalidOperationException ex) { MessageWindow.ShowWarning(Owner, "Redeem Loyalty Points", ex.Message); }
        Reload(c);
    }

    /// <summary>Adjust Loyalty Points: plus adds points, minus takes them away; the reason shows in the transaction details.</summary>
    private void AdjustPoints()
    {
        if (SelectedCustomer is not { IsLoyaltyEnrolled: true } c) return;
        var fields = new List<FormField>
        {
            new("Customer", c.Name) { ReadOnly = true }, new("Current Loyalty Points", c.LoyaltyPoints.ToString("0.##")) { ReadOnly = true },
            new("Points (+ add, - take away)", "", FieldKind.Number, required: true), new("Reason", ""),
        };
        var form = new FieldFormWindow("Adjust Loyalty Points", fields,
            validate: f => f[2].Number == 0 ? "Enter the points to add (plus) or take away (minus)."
                : f[2].Number < 0 && -f[2].Number > c.LoyaltyPoints ? $"{c.Name} has only {c.LoyaltyPoints:0.##} points." : null)
            { Owner = Owner };
        if (form.ShowDialog() != true) return;
        try
        {
            Store.AdjustLoyaltyPoints(c, fields[2].Number, fields[3].Value, DateTime.Now);
            Context?.Messages.Add($"Loyalty points of {c.Name} adjusted by {fields[2].Number:+0.##;-0.##}.");
        }
        catch (InvalidOperationException ex) { MessageWindow.ShowWarning(Owner, "Adjust Loyalty Points", ex.Message); }
        Reload(c);
    }

    private void ReceivePayment()
    {
        if (SelectedCustomer is not { } c) return;
        var dialogs = Context?.Dialogs ?? new DialogService();
        var vm = new ReceivePaymentViewModel(Store, dialogs, Context?.Register ?? Register ?? CurrentLocation.Registers[0]);
        vm.StartWith(c);
        if (dialogs.ReceivePayment(vm) && vm.SavedMessage is { } message)
        {
            Context?.Messages.Add(message);
            MessageWindow.ShowInfo(Owner, "Receive Payment", message);
        }
        Reload(c);
    }

    private void Export()
    {
        var save = new Microsoft.Win32.SaveFileDialog { Title = "Export Customers", FileName = "Customer List.xlsx", Filter = "Excel Workbook (*.xlsx)|*.xlsx" };
        if (save.ShowDialog(Owner) != true) return;
        try { ItemImport.WriteCustomerList(save.FileName, Rows.Cast<Customer>()); }
        catch (Exception ex) when (ex is System.IO.IOException or UnauthorizedAccessException)
        {
            MessageWindow.ShowWarning(Owner, "Export Customers", ex.Message);
            return;
        }
        MessageWindow.ShowInfo(Owner, "Information", $"\"Customer List\" was saved successfully as \"{save.FileName}\".");
    }

    /// <summary>Upload Customers: the backup question first, then the file (guide D085).</summary>
    private void Import()
    {
        if (!MessageWindow.ConfirmBulkChange(Owner, Store)) return;
        var open = new Microsoft.Win32.OpenFileDialog { Title = "Import Data for Customers", Filter = "Excel or text files (*.xlsx;*.xlsm;*.csv;*.txt)|*.xlsx;*.xlsm;*.csv;*.txt" };
        if (open.ShowDialog(Owner) != true) return;
        var log = new List<string>();
        var errors = new List<string>();
        try
        {
            var (added, updated) = Store.ImportCustomers(ItemImport.Read(open.FileName, out _), log.Add, errors.Add);
            var report = $"Import of \"{open.FileName}\" is completed.\n{added} added, {updated} updated.";
            if (errors.Count > 0) report += $"\n{errors.Count} row(s) refused:\n" + string.Join("\n", errors.Take(10));
            MessageWindow.ShowInfo(Owner, "Import", report);
        }
        catch (Exception ex) when (ex is System.IO.IOException or System.IO.InvalidDataException or UnauthorizedAccessException or InvalidOperationException)
        {
            MessageWindow.ShowWarning(Owner, "Import Customers", ex.Message);
        }
        Reload();
    }

    /// <summary>Selling prices for the selected customer's group (the group's price list discount on every item).</summary>
    private void PriceList()
    {
        if (SelectedCustomer is not { } c) return;
        var group = Store.CustomerGroups.FirstOrDefault(g => g.Name == c.Group) ?? Store.CustomerGroups[0];
        var rows = Catalog.ForSale().Select(p => new GroupPriceRow(p.Code, p.Name, p.Price, group.PriceFor(p.Price))).ToList();
        ShowList("Customer Price List", $"{c.Name} buys at {group.Name} prices ({group.PriceDiscountPercent:0.##}% off the sales price)",
        [
            new ReportColumn("Item Code", "Code", 90), new ReportColumn("Item Name", "Name", 220),
            new ReportColumn("Sales Price", "SalesPrice", 100, true, "N2"), new ReportColumn($"{group.Name} Price", "GroupPrice", 110, true, "N2"),
        ], rows);
    }

    private void Birthdays()
    {
        var today = DateTime.Today;
        var rows = new List<CustomerEventRow>();
        foreach (var c in Store.Customers.Where(c => c.IsActive))
            foreach (var (name, date) in new[] { ("Birthday", c.BirthDate), ("Anniversary", c.AnniversaryDate) })
            {
                if (date is not { } d) continue;
                var next = new DateTime(today.Year, d.Month, Math.Min(d.Day, DateTime.DaysInMonth(today.Year, d.Month)));
                if (next < today) next = next.AddYears(1);
                var left = (next - today).Days;
                if (left <= 30) rows.Add(new CustomerEventRow(c.Code, c.Name, c.Mobile, name, next, left));
            }
        ShowList("Birthdays And Anniversaries", "Customers with a birthday or anniversary in the next 30 days",
        [
            new ReportColumn("Customer Code", "Code", 90), new ReportColumn("Name", "Name", 180), new ReportColumn("Mobile Number", "Mobile", 110),
            new ReportColumn("Event", "Event", 90), new ReportColumn("Date", "Date", 90, Format: "dd/MM/yyyy"), new ReportColumn("Days Left", "DaysLeft", 70, true),
        ], rows.OrderBy(r => r.DaysLeft).ToList());
    }

    private void SalesSummary()
    {
        var rows = Rows.Cast<Customer>().Select(c =>
        {
            var invoices = Store.Invoices.Where(i => !i.IsCanceled && (i.CustomerInfo == c || i.Customer == c.Name)).ToList();
            return new CustomerSalesRow(c.Code, c.Name, c.Group, invoices.Count, invoices.Sum(i => i.Total),
                invoices.Sum(i => i.PendingAmount), invoices.Count == 0 ? null : invoices.Max(i => i.SavedAt));
        }).OrderByDescending(r => r.SalesTotal).ToList();
        ShowList("Customer Sales Summary", "Sales of the customers listed (canceled invoices left out)",
        [
            new ReportColumn("Customer Code", "Code", 90), new ReportColumn("Name", "Name", 170), new ReportColumn("Customer Group", "Group", 90),
            new ReportColumn("Invoices", "Invoices", 70, true), new ReportColumn("Sales Total", "SalesTotal", 110, true, "N2"),
            new ReportColumn("Pending Amount", "Pending", 110, true, "N2"), new ReportColumn("Last Invoice", "LastInvoice", 100, Format: "dd/MM/yyyy"),
        ], rows);
    }

    private void SalesInvoices()
    {
        if (SelectedCustomer is not { } c) return;
        var context = new SalesInvoiceManagerContext(Store, [], Context?.Register ?? Register ?? CurrentLocation.Registers[0]) { Customer = c };
        new SalesInvoiceManagerWindow(context, isPicker: false) { Owner = Owner }.ShowDialog();
        Reload(c);
    }

    private void Ledger()
    {
        if (SelectedCustomer is not { } c) return;
        ShowList("Customer Ledger", $"{c.LedgerAccount}: pending {Store.PendingFromCustomer(c):N2}",
        [
            new ReportColumn("Date", "Date", 120, Format: "dd/MM/yyyy hh:mm tt"), new ReportColumn("Credit", "Credit", 100, true, "N2"),
            new ReportColumn("Debit", "Debit", 100, true, "N2"), new ReportColumn("Narration", "Narration", 260),
            new ReportColumn("Document Type", "DocumentType", 130),
        ], Store.CustomerLedger(c).ToList());
    }
}

/// <summary>
/// The customer picker of the billing screen (05_Test_Sale_Workflow/0032): the Customers page with OK / Cancel.
/// Keeps the constructor and Picked of the old XAML window, so DialogService did not change.
/// </summary>
public sealed class CustomerManagerWindow : ManagerHostWindow
{
    private readonly CustomerManagerView _view;

    public CustomerManagerWindow(StoreData store) : this(new CustomerManagerView(store, isPicker: true)) { }

    private CustomerManagerWindow(CustomerManagerView view) : base(view, "Customer Manager", 1000, 600, isPicker: true) => _view = view;

    /// <summary>The customer picked with OK.</summary>
    public Customer? Picked => DialogResult == true ? _view.SelectedCustomer : null;
}

/// <summary>Customer Group Manager (the first tile above the Customer Group pane): add, edit and delete groups.</summary>
public sealed class CustomerGroupManagerView : RecordManagerView
{
    public CustomerGroupManagerView(StoreData store) : base(store, isPicker: false)
    {
        UseRights(add: "Customer - Edit", delete: "Customer - Edit");
        AddTile("im_add", "Add Customer Group (Insert)", (_, _) => Add(), right: "Customer - Edit");
        AddTile("sim_edit", "Edit Customer Group", (_, _) => { if (Selected is CustomerGroup g) ShowForm(g, false); }, needsRow: true, right: "Customer - Edit");
        AddTile("sim_view", "View Customer Group (Enter)", (_, _) => { if (Selected is { } r) Open(r); }, needsRow: true);
        AddTile("sim_delete", "Delete Customer Group (Delete)", (_, _) => { if (Selected is { } r) Delete(r); }, needsRow: true, right: "Customer - Edit");
        AddColumn("Name", "Name");
        AddColumn("Description", "Description");
        AddColumn("Price Discount %", "PriceDiscountPercent", CellKind.Number, "0.##");
        Reload();
    }

    protected override string Title => "Customer Group Manager";
    protected override IEnumerable<object> LoadRows() => Store.CustomerGroups;
    protected override string SearchTextOf(object row) => $"{((CustomerGroup)row).Name} {((CustomerGroup)row).Description}";
    protected override void Add() => ShowForm(null, false);
    protected override void Open(object row) => ShowForm((CustomerGroup)row, true);

    private void ShowForm(CustomerGroup? group, bool readOnly)
    {
        var title = group is null ? "Add Customer Group" : readOnly ? "View Customer Group" : "Edit Customer Group";
        var form = new DetailFormWindow(title,
        [
            new DetailSection(null, 0,
                new DetailField("name", "Name", group?.Name ?? "") { Required = true },
                new DetailField("description", "Description", group?.Description ?? "") { BoxWidth = 240 },
                new DetailField("discount", "Price Discount", (group?.PriceDiscountPercent ?? 0).ToString("0.##"), DetailKind.Number)
                    { BoxWidth = 60, Suffix = "% off the sales price" }),
        ], readOnly, validate: f =>
        {
            if (f.Text("name").Length == 0) return "Name cannot be empty.";
            if (Store.CustomerGroups.Any(g => g != group && g.Name.Equals(f.Text("name"), StringComparison.OrdinalIgnoreCase)))
                return $"A customer group named {f.Text("name")} already exists.";
            if (f["discount"].Number is < 0 or >= 100) return "Price Discount must be from 0 to less than 100.";
            return null;
        }) { Owner = Owner };
        if (form.ShowDialog() != true || readOnly) return;
        var saved = new CustomerGroup(form.Text("name"), form.Text("description"), form["discount"].Number);
        if (group is null) Store.CustomerGroups.Add(saved);
        else
        {
            Store.CustomerGroups[Store.CustomerGroups.IndexOf(group)] = saved;
            // Customers refer to their group by name, so a rename moves them with it.
            foreach (var c in Store.Customers.Where(c => c.Group == group.Name))
            {
                c.Group = saved.Name;
                Store.SaveCustomer(c, isNew: false, checkMobile: false);
            }
        }
        Store.PersistCustomerGroups();
        Reload(saved);
    }

    protected override void Delete(object row)
    {
        var group = (CustomerGroup)row;
        var used = Store.Customers.Count(c => c.Group == group.Name);
        if (used > 0 || Store.CustomerGroups.Count == 1)
        {
            MessageWindow.ShowWarning(Owner, "Delete Customer Group", used > 0
                ? $"{used} customer(s) are in {group.Name}, so it cannot be deleted. Move them to another group first."
                : "The last customer group cannot be deleted.");
            return;
        }
        if (!MessageWindow.Confirm(Owner, "Delete Customer Group", $"Delete customer group {group.Name}?")) return;
        Store.CustomerGroups.Remove(group);
        Store.PersistCustomerGroups();
        Reload();
    }
}

/// <summary>The Customer Group Manager window (Close only).</summary>
public sealed class CustomerGroupManagerWindow : ManagerHostWindow
{
    public CustomerGroupManagerWindow(StoreData store) : base(new CustomerGroupManagerView(store), "Customer Group Manager", 720, 420, isPicker: false) { }
}
