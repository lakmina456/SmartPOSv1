using System.Windows;
using SmartPOSv1.Infrastructure.Data;
using SmartPOSv1.Models;
using SmartPOSv1.Views;

namespace SmartPOSv1.Services;

/// <summary>Password, session, register and access-right checks for the Login window.</summary>
public sealed class LoginService(StoreData store)
{
    public StoreData Store { get; } = store;
    private int _adminFails;

    /// <summary>Wrong-password text, from the reference tutorial (D702): "Invalid Password. Password is case sensitive ...".</summary>
    public const string InvalidPassword =
        "Invalid Password. Password is case sensitive please check upper/lower casing of your password while typing.";

    public string? SignedInLogin { get; private set; }

    public LoginAttempt TryLogin(string userName, string password)
    {
        userName = userName.Trim();
        if (userName.Length == 0)
            return LoginAttempt.Fail("Enter a user name.");

        var login = Store.Logins.FirstOrDefault(l => l.Name.Equals(userName, StringComparison.OrdinalIgnoreCase));
        var employee = login is null
            ? null
            : Store.Employees.FirstOrDefault(e => e.Code == login.EmployeeCode)
              ?? Store.Employees.FirstOrDefault(e => e.UserName.Equals(login.Name, StringComparison.OrdinalIgnoreCase));

        var passwordRequired = Store.Settings.Flag("gen.login_password");
        var invalid = LoginAttempt.Fail(InvalidPassword);

        if (login is null || employee is null)
        {
            CountAdminFail(userName);
            return invalid;
        }

        if (!login.IsActive || !employee.IsActive)
            return LoginAttempt.Fail("This login is inactive.");

        if (passwordRequired && password.Length == 0)
            return LoginAttempt.Fail("Enter the password.");

        if (employee.HasPassword)
        {
            if (!PasswordHasher.Verify(password, employee.PasswordHash))
            {
                CountAdminFail(login.Name);
                var offer = IsAdminLogin(login.Name) && _adminFails >= 2;
                return LoginAttempt.Fail(InvalidPassword, offer);
            }

            if (!PasswordHasher.IsPbkdf2(employee.PasswordHash))
            {
                employee.SetPassword(password);
                Store.PersistEmployee(employee);
            }
        }
        else if (password.Length > 0)
        {
            CountAdminFail(login.Name);
            var offer = IsAdminLogin(login.Name) && _adminFails >= 2;
            return LoginAttempt.Fail(InvalidPassword, offer);
        }

        if (employee.NeedsAdministratorPermission && !HasOpenSession())
            return LoginAttempt.Fail("This login can be used only after a cash register session is started.");

        _adminFails = 0;
        SignedInLogin = login.Name;
        return LoginAttempt.Ok(login.Name);
    }

    public void AfterSuccessfulLogin(Window? owner, string loginName)
    {
        if (!IsAdminLogin(loginName)) return;
        if (!Store.Settings.Flag("gen.warn_admin_password")) return;
        var question = new MessageWindow("Password change",
            $"We suggest you to change the password for {loginName}.\n\nDo you want to change it now?", MessageKind.Info, ["Yes", "No"], 0);
        if (owner is { IsVisible: true }) question.Owner = owner;
        question.ShowDialog();
        if (question.Choice != 0) return;
        var form = new ChangeAdminPasswordWindow(this, loginName);
        if (owner is { IsVisible: true }) form.Owner = owner;
        form.ShowDialog();
    }

    public bool ResetAdminPassword(Window owner, string recoveryCode, string newPassword, string confirm)
    {
        if (!OnboardService.VerifyRecovery(Store, recoveryCode))
        {
            MessageWindow.ShowInfo(owner, "Error", "The recovery code is not correct.");
            return false;
        }
        return SetAdminPassword(owner, newPassword, confirm);
    }

    /// <summary>Validates and stores a new Admin password. Shared by the recovery-code reset and the Password Change prompt.</summary>
    public bool SetAdminPassword(Window owner, string newPassword, string confirm)
    {
        if (newPassword.Length < 4)
        {
            MessageWindow.ShowInfo(owner, "Error", "The Admin password must have at least 4 characters.");
            return false;
        }
        if (newPassword != confirm)
        {
            MessageWindow.ShowInfo(owner, "Error", "The two passwords are not the same.");
            return false;
        }
        var admin = Store.Employees.FirstOrDefault(e => e.UserName.Equals("Admin", StringComparison.OrdinalIgnoreCase));
        if (admin is null)
        {
            MessageWindow.ShowInfo(owner, "Error", "The Admin login is missing.");
            return false;
        }
        admin.SetPassword(newPassword);
        Store.PersistEmployee(admin);
        _adminFails = 0;
        MessageWindow.ShowInfo(owner, "Information", "The Admin password is changed.");
        return true;
    }

    /// <summary>Maximum spot discount percentage for this login ("Has Limited Spot Discount Authority"), or null when not limited.</summary>
    public static decimal? SpotDiscountLimit(StoreData store, string loginName)
    {
        var login = store.Logins.FirstOrDefault(l => l.Name.Equals(loginName, StringComparison.OrdinalIgnoreCase));
        if (login is null) return null;
        var employee = store.Employees.FirstOrDefault(e => e.Code == login.EmployeeCode)
                       ?? store.Employees.FirstOrDefault(e => e.UserName.Equals(login.Name, StringComparison.OrdinalIgnoreCase));
        return employee is { HasLimitedSpotDiscount: true } ? employee.MaximumSpotDiscountPercent : null;
    }

    public static bool IsSuperUser(StoreData store, string loginName)
    {
        var login = store.Logins.FirstOrDefault(l => l.Name.Equals(loginName, StringComparison.OrdinalIgnoreCase));
        if (login is null) return false;
        return login.IsSuperUser
               || login.Name.Equals("Admin", StringComparison.OrdinalIgnoreCase)
               || login.Group.Equals("Administrators", StringComparison.OrdinalIgnoreCase);
    }

    public static bool CanUse(StoreData store, string loginName, string functionality)
    {
        if (IsSuperUser(store, loginName)) return true;
        return store.IsAllowed(loginName, Environment.MachineName, functionality);
    }

    /// <summary>
    /// Any Set-Up functionality opens Set-Up. "Settings - Change" does not count: it is newer than the others (E-143), so a login
    /// kept out by a rule for each of them would get in again.
    /// </summary>
    public static bool CanOpenSetUp(StoreData store, string loginName)
    {
        if (IsSuperUser(store, loginName)) return true;
        return store.Functionalities.Where(f => f.Group == "Set-Up" && f.Name != "Settings - Change")
            .Any(f => store.IsAllowed(loginName, Environment.MachineName, f.Name));
    }

    public static CashRegisterInfo? AssociatedRegister(StoreData store, string loginName) =>
        store.Locations.SelectMany(l => l.Registers)
            .FirstOrDefault(r => r.Login.Equals(loginName, StringComparison.OrdinalIgnoreCase));

    public static bool LoginTiedToRegister(StoreData store, string loginName) =>
        AssociatedRegister(store, loginName) is not null && !IsSuperUser(store, loginName);

    private bool HasOpenSession() =>
        Store.HiddenTable(StoreData.HiddenTables.CrSessions)
            .Any(s => s.Text("Status") is "Open" or "Active");

    private void CountAdminFail(string userName)
    {
        if (IsAdminLogin(userName)) _adminFails++;
    }

    private static bool IsAdminLogin(string userName) =>
        userName.Equals("Admin", StringComparison.OrdinalIgnoreCase);
}

public sealed record LoginAttempt(bool Success, string? LoginName, string? Error, bool OfferRecovery)
{
    public static LoginAttempt Ok(string login) => new(true, login, null, false);
    public static LoginAttempt Fail(string error, bool offerRecovery = false) => new(false, null, error, offerRecovery);
}
