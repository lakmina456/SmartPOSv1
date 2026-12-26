using System.Windows;
using System.Windows.Controls;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>
/// Employees (13_Business_Location_Employees/0094). The tool strip is the same as on Suppliers (0087): Add / Edit /
/// View / Delete | Employee List, Upload Employees, Export to Excel | the two mail tiles, and the purple arrow alone
/// on the second row. The reference shows no tooltips, so the names after Delete are guesses. Filters: Show Active
/// Employees only / Show Inactive Employees only / Show All, and Show Images. The list is sorted on Name (the arrow
/// in 0094). Add / Edit / View open Add New Employee (0095).
/// </summary>
public sealed class EmployeeManagerView : RecordManagerView
{
    /// <summary>The login the app runs as (the billing screen shows it); that employee cannot be deleted or made inactive.</summary>
    private string SignedInLogin => Store.CurrentLogin;

    private readonly RadioButton _active, _inactive;

    public EmployeeManagerView(StoreData store, bool isPicker = false) : base(store, isPicker)
    {
        UseRights(add: "Employee - Add", delete: "Employee - Delete");
        AddTile("im_add", "Add Employee (Insert)", (_, _) => Add(), right: "Employee - Add");
        AddTile("sim_edit", "Edit Employee", (_, _) => { if (SelectedEmployee is { } e) ShowForm(e, readOnly: false); }, needsRow: true, right: "Employee - Edit");
        AddTile("sim_view", "View Employee (Enter)", (_, _) => { if (Selected is { } r) Open(r); }, needsRow: true);
        AddTile("sim_delete", "Delete Employee (Delete)", (_, _) => { if (Selected is { } r) Delete(r); }, needsRow: true, right: "Employee - Delete");
        AddGap();
        AddTile("pk_doc", "Employee List", (_, _) => EmployeeList());
        AddTile("im_upload", "Upload Employees", null);
        AddTile("pk_export", "Export to Excel", (_, _) => Export());
        AddGap();
        AddTile("pk_ledger", "Send Email To Selected Employee", null);
        AddTile("pk_mail", "Send Email To All Employees", null);
        AddTile("pk_supplier_merge", "Merge Employees", null, strip: 2);

        // 0094: the radio buttons sit in two rows, Show Images under Show Inactive Employees only.
        var row1 = AddFilterRow();
        _active = AddRadio(row1, "employees", "Show Active Employees only", isChecked: true, left: 4, width: 172);
        _inactive = AddRadio(row1, "employees", "Show Inactive Employees only");
        var row2 = AddFilterRow();
        AddRadio(row2, "employees", "Show All", left: 4, width: 172);
        var images = AddCheck(row2, "Show Images", isChecked: true);
        images.Click += (_, _) => ShowImages(images.IsChecked == true);

        // 0094 widths.
        AddImageColumn("PicturePath", 100);
        AddColumn("Employee Code", "Code");
        AddColumn("Name", "Name", sorted: System.ComponentModel.ListSortDirection.Ascending);
        AddColumn("Search Code", "SearchCode");
        AddColumn("Joining Date", "JoiningDate", format: "dd/MM/yyyy hh:mm tt");
        AddColumn("Department", "Department");
        AddColumn("Designation", "Designation");
        AddColumn("Is Active", "IsActiveText");
        AddColumn("Can Have Appointment", "CanHaveAppointmentText");
        AddColumn("Work Shift Name", "WorkShift");
        Reload();
    }

    protected override string Title => "Employees";
    public Employee? SelectedEmployee => Selected as Employee;

    protected override IEnumerable<object> LoadRows()
    {
        IEnumerable<Employee> rows = Store.Employees;
        if (_active.IsChecked == true) rows = rows.Where(e => e.IsActive);
        else if (_inactive.IsChecked == true) rows = rows.Where(e => !e.IsActive);
        return rows.OrderBy(e => e.Name);
    }

    protected override string SearchTextOf(object row)
    {
        var e = (Employee)row;
        return $"{e.Code} {e.Name} {e.SearchCode} {e.Department} {e.Designation} {e.UserName} {e.Mobile} {e.City}";
    }

    protected override void ResetFilters() => _active.IsChecked = true;

    protected override string? CannotPick(object row) =>
        ((Employee)row).IsActive ? null : $"{((Employee)row).Name} is inactive, so the employee cannot be picked.";

    // ================= Add New Employee (0095) =================

    protected override void Add() => ShowForm(null, readOnly: false);
    protected override void Open(object row) => ShowForm((Employee)row, readOnly: true);

    private Window Front => Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive) ?? Owner;

    /// <summary>Picks a name from a list; a name typed in the box that is not in the list is added to it on save.</summary>
    private string? PickName(string title, IEnumerable<string> names, string current)
    {
        var rows = names.Select(n => new NameRow(n)).ToList();
        var picker = new PickerWindow(title, [new ReportColumn(title, "Name", 260)], rows, o => ((NameRow)o).Name, current) { Owner = Front };
        return picker.ShowDialog() == true ? picker.SelectedName : null;
    }

    /// <summary>
    /// Add New Employee (0095). Column 1: Employee Code with Define my own Code, Employee Details (names, search code,
    /// date of birth with Clear, marital status, gender, date of joining, business location, department, designation
    /// and the five permission boxes) and Login Details (user name with Check ID, password, Is Active, Cannot Login
    /// without Administrator Permission). Column 2: Address, Contact Info, Working Shift and Hour Rate. Column 3: the
    /// picture with Take Picture with Attached Camera, Sales Commission Details and Spot Discount at Invoice. The
    /// window's User Fields / Qualification / Attachments tabs are buttons here (the form has no window-wide tabs).
    /// </summary>
    private void ShowForm(Employee? employee, bool readOnly)
    {
        var e = employee;
        var isNew = e is null;
        var title = isNew ? "Add New Employee" : readOnly ? "View Employee" : "Edit Employee";
        string D(DateTime? d) => DetailField.DateText(d);
        Action<DetailFormWindow> ClearDate(string key) => f => f.SetValue(key, "");
        void NotBuilt(Window owner, string what) => MessageWindow.ShowInfo(owner, what, $"{what} is not built yet.");
        var qualification = e?.Qualification ?? "";

        var sections = new List<DetailSection>
        {
            new(null, 0,
                new DetailField("code", "Employee Code", e?.Code ?? Store.NextEmployeeCode())
                {
                    ReadOnly = true, BoxWidth = 120, ButtonText = "Define my own Code",
                    ToolTip = "Codes are given in order. Define my own Code lets you type one for a new employee.",
                    ButtonAction = f =>
                    {
                        if (!isNew) { MessageWindow.ShowInfo(f, title, "The code of a saved employee cannot be changed."); return; }
                        var prompt = new TextPromptWindow("Define my own Code", "Employee Code:", f.Current("code")) { Owner = f };
                        if (prompt.ShowDialog() == true && prompt.Value.Trim().Length > 0) f.SetValue("code", prompt.Value.Trim());
                    },
                }),
            new("Employee Details", 0,
                new DetailField("first", "First Name", e?.FirstName ?? "") { BoxWidth = 116 },
                new DetailField("middle", "Middle Name", e?.MiddleName ?? "") { BoxWidth = 116 },
                new DetailField("last", "Last Name", e?.LastName ?? "") { BoxWidth = 116 },
                new DetailField("search", "Search Code", e?.SearchCode ?? "") { BoxWidth = 116 },
                new DetailField("birth", "Date of Birth", D(e?.DateOfBirth), DetailKind.Date)
                    { BoxWidth = 80, ButtonText = "Clear", ButtonAction = ClearDate("birth") },
                new DetailField("marital", "Marital Status", e?.MaritalStatus ?? "", DetailKind.Combo)
                    { BoxWidth = 116, Options = ["Single", "Married", "Divorced", "Widowed"] },
                new DetailField("gender", "Gender", e?.Gender ?? "", DetailKind.Combo) { BoxWidth = 116, Options = ["Male", "Female", "Other"] },
                new DetailField("joining", "Date Of Joining", D(e?.JoiningDate ?? DateTime.Today), DetailKind.Date) { BoxWidth = 116 },
                new DetailField("location", "Business Location", e?.BusinessLocation ?? CurrentLocation.ShopName, DetailKind.Lookup)
                {
                    BoxWidth = 104,
                    Pick = current =>
                    {
                        var picker = new BusinessLocationManagerWindow(Store, isPicker: true, current) { Owner = Front };
                        return picker.ShowDialog() == true ? picker.SelectedLocation?.ShopName : null;
                    },
                },
                new DetailField("department", "Department", e?.Department ?? "", DetailKind.Lookup)
                    { BoxWidth = 104, Pick = c => PickName("Department", Store.Departments, c) },
                new DetailField("designation", "Employee Designation", e?.Designation ?? "", DetailKind.Lookup)
                    { BoxWidth = 104, Pick = c => PickName("Employee Designation", Store.Designations, c) },
                new DetailField("smsReports", "Can request reports via SMS", (e?.CanRequestReportsBySms ?? false).ToString(), DetailKind.Check),
                new DetailField("smsAccess", "Can approve access request via SMS", (e?.CanApproveAccessBySms ?? false).ToString(), DetailKind.Check),
                new DetailField("notEmployee", "Not an Employee", (e?.NotAnEmployee ?? false).ToString(), DetailKind.Check),
                new DetailField("appointment", "Can have appointment", (e?.CanHaveAppointment ?? false).ToString(), DetailKind.Check),
                new DetailField("attached", "Can be attached to invoice appointment", (e?.CanBeAttachedToAppointment ?? true).ToString(), DetailKind.Check)),
            new("Login Details", 0,
                new DetailField("user", "User Name", e?.UserName ?? "")
                {
                    BoxWidth = 104, ButtonText = "Check ID",
                    ButtonAction = f =>
                    {
                        var name = f.Current("user");
                        var taken = name.Length > 0 && Store.Logins.Any(l => l.Name.Equals(name, StringComparison.OrdinalIgnoreCase) && l.EmployeeCode != e?.Code);
                        MessageWindow.ShowInfo(f, "Check ID",
                            name.Length == 0 ? "Type a user name first." : taken ? $"{name} is already used. Type another user name." : $"{name} is free to use.");
                    },
                },
                new DetailField("password", "Password", "", DetailKind.Password)
                {
                    BoxWidth = 104,
                    ToolTip = e?.HasPassword == true ? "A password is set. Leave this empty to keep it." : "No password is set yet.",
                },
                new DetailField("active", "Is Active", (e?.IsActive ?? true).ToString(), DetailKind.Check),
                new DetailField("needsAdmin", "Cannot Login without Administrator Permission (Need Active Session)",
                    (e?.NeedsAdministratorPermission ?? false).ToString(), DetailKind.Check)),
            new("Address", 1,
                new DetailField("addr1", "Address Line 1", e?.Address1 ?? "") { BoxWidth = 150 },
                new DetailField("addr2", "Address Line 2", e?.Address2 ?? "") { BoxWidth = 150 },
                new DetailField("city", "City", e?.City ?? "") { BoxWidth = 90 },
                new DetailField("state", "State", e?.State ?? "") { BoxWidth = 90 },
                new DetailField("country", "Country", e?.Country ?? "Sri Lanka") { BoxWidth = 90 },
                new DetailField("zip", "Zip Code", e?.Zip ?? "") { BoxWidth = 90 }),
            new("Contact Info", 1,
                new DetailField("phone", "Telephone Number", e?.Telephone ?? "") { BoxWidth = 90 },
                new DetailField("fax", "Fax Number", e?.Fax ?? "") { BoxWidth = 90 },
                new DetailField("mobile", "Mobile Number", e?.Mobile ?? "") { BoxWidth = 90 },
                new DetailField("email", "E Mail", e?.Email ?? "") { BoxWidth = 150 },
                new DetailField("website", "Website", e?.Website ?? "") { BoxWidth = 150 }),
            new(null, 1,
                new DetailField("shift", "Working Shift", e?.WorkShift ?? "", DetailKind.Lookup)
                    { BoxWidth = 120, Pick = c => PickName("Working Shift", Store.WorkShifts, c) },
                new DetailField("rate", "Hour Rate", (e?.HourRate ?? 0).ToString("N2"), DetailKind.Number) { BoxWidth = 120 }),
            new(null, 2,
                new DetailField("picture", "", e?.PicturePath ?? "/Assets/Customers/person.png", DetailKind.Picture)
                {
                    ButtonText = "Take Picture with Attached Camera",
                    ButtonAction = f => NotBuilt(f, "Take Picture with Attached Camera"),
                }),
            new("Sales Commission Details", 2,
                new DetailField("commission", "Sales Commission Percent", (e?.SalesCommissionPercent ?? 0).ToString("0.##"), DetailKind.Number)
                    { BoxWidth = 36, Suffix = "%" },
                new DetailField("quick", "Commission Quick Position", e?.CommissionQuickPosition is { Length: > 0 } q ? q : "0") { BoxWidth = 36 },
                new DetailField("byCalculation", "Apply Commission based on Calculation", (e?.ApplyCommissionByCalculation ?? false).ToString(), DetailKind.Check)),
            new("Spot Discount at Invoice", 2,
                new DetailField("limited", "Has Limited Spot Discount Authority", (e?.HasLimitedSpotDiscount ?? false).ToString(), DetailKind.Check),
                new DetailField("maxSpot", "Maximum Spot Discount", (e?.MaximumSpotDiscountPercent ?? 0).ToString("0.##"), DetailKind.Number)
                    { BoxWidth = 36, Suffix = "%", EnabledBy = "limited" }),
        };

        var form = new DetailFormWindow(title, sections, readOnly, validate: f =>
        {
            var code = f.Text("code");
            if (f.Text("first").Length == 0) return "First Name cannot be empty.";
            if (Store.Employees.Any(x => x != e && x.Code.Equals(code, StringComparison.OrdinalIgnoreCase)))
                return $"Employee code {code} is already used.";
            if (f["joining"].Date is null) return "Pick the Date Of Joining.";
            if (f["birth"].Date is { } birth && birth >= f["joining"].Date) return "Date of Birth must be before the Date Of Joining.";
            if (f.Text("location").Length > 0 && !Store.Locations.Any(l => l.ShopName.Equals(f.Text("location"), StringComparison.OrdinalIgnoreCase)))
                return $"There is no business location named {f.Text("location")}.";
            var user = f.Text("user");
            if (Store.AdministratorProblem(e, user, f.Text("designation"), e?.Designation) is { } why) return why;
            if (user.Length > 0 && Store.Logins.Any(l => l.Name.Equals(user, StringComparison.OrdinalIgnoreCase) && l.EmployeeCode != e?.Code))
                return $"User name {user} is already used.";
            if (e is not null && SignedInLogin.Length > 0 && e.UserName == SignedInLogin && (user != SignedInLogin || !f.Checked("active")))
                return $"{e.Name} is the signed-in login {SignedInLogin}, so the user name must stay and the employee must stay active.";
            if (f["password"].Value.Length > 0 && user.Length == 0) return "Type a User Name for the password.";
            if (f["password"].Value.Length is > 0 and < 4) return "The password must have at least 4 characters.";
            if (f["rate"].Number < 0) return "Hour Rate cannot be below 0.";
            if (f["commission"].Number is < 0 or > 100) return "Sales Commission Percent must be from 0 to 100.";
            if (f.Checked("limited") && f["maxSpot"].Number is < 0 or > 100) return "Maximum Spot Discount must be from 0 to 100 percent.";
            return null;
        }, width: 920, height: 694, extraButtons:
        [
            ("User Fields", f => NotBuilt(f, "User Fields")),
            ("Qualification", f =>
            {
                if (readOnly)
                {
                    MessageWindow.ShowInfo(f, "Qualification", qualification.Length > 0 ? qualification : "No qualification is recorded.");
                    return;
                }
                var prompt = new TextPromptWindow("Qualification", "Qualification:", qualification) { Owner = f };
                if (prompt.ShowDialog() == true) qualification = prompt.Value.Trim();
            }),
            ("Attachments", f => NotBuilt(f, "Attachments")),
        ]) { Owner = Owner };
        if (form.ShowDialog() != true || readOnly) return;

        var (oldName, oldDesignation) = (e?.Name ?? "", e?.Designation);
        var target = e ?? new Employee { Code = form.Text("code") };
        target.FirstName = form.Text("first");
        target.MiddleName = form.Text("middle");
        target.LastName = form.Text("last");
        target.SearchCode = form.Text("search");
        target.DateOfBirth = form["birth"].Date;
        target.MaritalStatus = form.Text("marital");
        target.Gender = form.Text("gender");
        target.JoiningDate = form["joining"].Date ?? DateTime.Today;
        target.BusinessLocation = Store.Locations.First(l => form.Text("location").Length == 0 || l.ShopName.Equals(form.Text("location"), StringComparison.OrdinalIgnoreCase)).ShopName;
        target.Department = AddName(Store.Departments, form.Text("department"));
        target.Designation = AddName(Store.Designations, form.Text("designation"));
        target.CanRequestReportsBySms = form.Checked("smsReports");
        target.CanApproveAccessBySms = form.Checked("smsAccess");
        target.NotAnEmployee = form.Checked("notEmployee");
        target.CanHaveAppointment = form.Checked("appointment");
        target.CanBeAttachedToAppointment = form.Checked("attached");
        target.UserName = form.Text("user");
        if (form["password"].Value.Length > 0) target.SetPassword(form["password"].Value);
        target.IsActive = form.Checked("active");
        target.NeedsAdministratorPermission = form.Checked("needsAdmin");
        target.Address1 = form.Text("addr1");
        target.Address2 = form.Text("addr2");
        target.City = form.Text("city");
        target.State = form.Text("state");
        target.Country = form.Text("country");
        target.Zip = form.Text("zip");
        target.Telephone = form.Text("phone");
        target.Fax = form.Text("fax");
        target.Mobile = form.Text("mobile");
        target.Email = form.Text("email");
        target.Website = form.Text("website");
        target.WorkShift = AddName(Store.WorkShifts, form.Text("shift"));
        target.HourRate = form["rate"].Number;
        target.SalesCommissionPercent = form["commission"].Number;
        target.CommissionQuickPosition = form.Text("quick");
        target.ApplyCommissionByCalculation = form.Checked("byCalculation");
        target.HasLimitedSpotDiscount = form.Checked("limited");
        target.MaximumSpotDiscountPercent = target.HasLimitedSpotDiscount ? form["maxSpot"].Number : 0;
        target.Qualification = qualification;
        // The form has already checked the code, the first name and the user name, so SaveEmployee does not refuse here.
        Store.SaveEmployee(target, isNew, oldName, oldDesignation);
        if (!LoadRows().Contains(target)) ResetFilters();
        if (!target.IsActive && _active.IsChecked == true) _inactive.IsChecked = true;
        Reload(target);
    }

    /// <summary>A department, designation or shift typed into its box joins the list offered next time.</summary>
    private static string AddName(List<string> names, string name)
    {
        if (name.Length == 0) return "";
        if (names.FirstOrDefault(n => n.Equals(name, StringComparison.OrdinalIgnoreCase)) is { } known) return known;
        names.Add(name);
        return name;
    }

    protected override void Delete(object row)
    {
        var e = (Employee)row;
        if (SignedInLogin.Length > 0 && e.UserName == SignedInLogin)
        {
            MessageWindow.ShowWarning(Owner, "Delete Employee", $"{e.Name} is the signed-in login {SignedInLogin}, so the employee cannot be deleted.");
            return;
        }
        if (!MessageWindow.Confirm(Owner, "Delete Employee", $"Delete employee {e.Name}" + (e.UserName.Length > 0 ? $" and the login {e.UserName}?" : "?"))) return;
        try
        {
            Store.DeleteEmployee(e);
        }
        catch (InvalidOperationException ex)
        {
            MessageWindow.ShowWarning(Owner, "Delete Employee", ex.Message);
            return;
        }
        Reload();
    }

    // ================= Other tiles =================

    private void EmployeeList() =>
        ShowList("Employee List", $"{Rows.Count} employees",
        [
            new ReportColumn("Employee Code", "Code", 100), new ReportColumn("Name", "Name", 180),
            new ReportColumn("Department", "Department", 110), new ReportColumn("Designation", "Designation", 110),
            new ReportColumn("Business Location", "BusinessLocation", 180), new ReportColumn("User Name", "UserName", 90),
            new ReportColumn("Mobile Number", "Mobile", 110), new ReportColumn("Is Active", "IsActiveText", 70),
        ], Rows.ToList());

    private void Export() =>
        CsvExport.Save(Owner, "Export Employees", "Employees.csv",
        [
            new ReportColumn("Employee Code", "Code", 0), new ReportColumn("Name", "Name", 0), new ReportColumn("Search Code", "SearchCode", 0),
            new ReportColumn("Joining Date", "JoiningDate", 0, Format: "dd/MM/yyyy"), new ReportColumn("Department", "Department", 0),
            new ReportColumn("Designation", "Designation", 0), new ReportColumn("Is Active", "IsActiveText", 0),
            new ReportColumn("Can Have Appointment", "CanHaveAppointmentText", 0), new ReportColumn("Work Shift Name", "WorkShift", 0),
            new ReportColumn("Business Location", "BusinessLocation", 0), new ReportColumn("User Name", "UserName", 0),
            new ReportColumn("Mobile Number", "Mobile", 0), new ReportColumn("E Mail", "Email", 0),
        ], Rows);
}

/// <summary>
/// Employee Manager as a picker (button_audit 01/034, behaviour_map/23): the "..." beside Sales Executive on the
/// billing screen, Pay Now, Pictorial Billing and the sales return screens. OK (F8) / Cancel; inactive employees
/// cannot be picked.
/// </summary>
public sealed class EmployeeManagerWindow : ManagerHostWindow
{
    private readonly EmployeeManagerView _view;

    public EmployeeManagerWindow(StoreData store) : this(new EmployeeManagerView(store, isPicker: true)) { }

    private EmployeeManagerWindow(EmployeeManagerView view) : base(view, "Employee Manager", 1000, 600, isPicker: true) => _view = view;

    /// <summary>The employee picked with OK.</summary>
    public Employee? Picked => DialogResult == true ? _view.SelectedEmployee : null;
}
