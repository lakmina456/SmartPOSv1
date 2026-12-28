using SmartPOSv1.Infrastructure.Data;
using SmartPOSv1.Models;

namespace SmartPOSv1.Services;

/// <summary>
/// Access Rights (13_Business_Location_Employees/0096; tutorials D082, D285, D296, D422, D439): login groups, computers and
/// their groups, functionality groups and the rules. Every change goes through <see cref="ChangeAccess"/>: it is saved whole
/// or not at all, and memory is put back when it cannot be saved.
/// Login groups, logins and rules have their own tables; computers and the other groups are rows of one Set-Up table.
/// </summary>
public sealed partial class StoreData
{
    /// <summary>The login group whose members may do everything (LoginService.IsSuperUser), so it always exists.</summary>
    public const string Administrators = "Administrators";
    private const string AccessTable = "access_groups";

    public List<string> LoginGroups { get; } = [Administrators, "Cashiers", "Store Keepers"];
    public List<LoginAccount> Logins { get; } = [];
    public List<string> ComputerGroups { get; } = ["Counters", "Back Office"];
    public List<AccessComputer> Computers { get; } =
        [new("COUNTER-PC-01", "Counters"), new("COUNTER-PC-02", "Counters"), new("BACKOFFICE-PC", "Back Office")];
    /// <summary>Everything a rule can be about, with the part of the program it belongs to.</summary>
    public List<(string Name, string Group)> Functionalities { get; } = BuildFunctionalities();
    public List<FunctionalityGroup> FunctionalityGroups { get; } =
        BuildFunctionalities().GroupBy(f => f.Group).Select(g => new FunctionalityGroup(g.Key, g.Select(f => f.Name))).ToList();
    public List<AccessRight> AccessRights { get; } = [];

    private static bool SameName(string a, string b) => a.Equals(b, StringComparison.OrdinalIgnoreCase);

    // ================= Saving =================

    private T ChangeAccess<T>(Func<T> work)
    {
        if (_seeding) return work();
        var (loginGroups, computerGroups, computers) = (LoginGroups.ToList(), ComputerGroups.ToList(), Computers.ToList());
        var (functionalityGroups, rules) = (FunctionalityGroups.Select(g => g.Clone()).ToList(), AccessRights.Select(r => r.Clone()).ToList());
        var (logins, employees, rows) = (Logins.ToList(), Employees.ToList(), Table(AccessTable).ToList());
        var session = DatabaseSession.Current;
        try
        {
            using var transaction = session is null ? null : UnitOfWork.BeginShared(session.Factory);
            var result = work();
            WriteAccessRows();
            if (session is not null)
            {
                session.Users.SaveAccessAsync(LoginGroups, Logins, AccessRights).GetAwaiter().GetResult();
                session.SetupMisc.ReplaceTableAsync(AccessTable, Table(AccessTable), null).GetAwaiter().GetResult();
            }
            transaction?.Commit();
            return result;
        }
        catch (Exception ex)
        {
            Restore(LoginGroups, loginGroups);
            Restore(ComputerGroups, computerGroups);
            Restore(Computers, computers);
            Restore(FunctionalityGroups, functionalityGroups);
            Restore(AccessRights, rules);
            Restore(Logins, logins);
            Restore(Employees, employees);
            Restore(Table(AccessTable), rows);
            if (ex is InvalidOperationException) throw;
            throw new InvalidOperationException("Could not save access rights to the database.\n" + ex.Message, ex);
        }
    }

    private void ChangeAccess(Action work) => ChangeAccess(() => { work(); return true; });

    /// <summary>The first row says that the rows are saved ones, so an empty list stays empty after a restart.</summary>
    private void WriteAccessRows()
    {
        var table = Table(AccessTable);
        table.Clear();
        AddRow(AccessTable, ("Kind", "Saved"), ("Members", Functionalities.Select(f => f.Name).ToList()));
        foreach (var g in ComputerGroups) AddRow(AccessTable, ("Kind", "ComputerGroup"), ("Name", g));
        foreach (var c in Computers)
            AddRow(AccessTable, ("Kind", "Computer"), ("Name", c.Name), ("Group", c.Group), ("Description", c.Description), ("IpAddress", c.IpAddress));
        foreach (var g in FunctionalityGroups) AddRow(AccessTable, ("Kind", "FunctionalityGroup"), ("Name", g.Name), ("Members", g.Members.ToList()));
    }

    /// <summary>Takes the computers and groups from the loaded Set-Up rows (nothing saved yet: the sample ones stay).</summary>
    private void LoadAccessRows()
    {
        // Rules of earlier versions also named the group of their functionality.
        foreach (var rule in AccessRights.Where(r => r.FunctionalityName.Length > 0)) rule.FunctionalityGroupName = "";
        var rows = Table(AccessTable);
        if (rows.Count == 0) return;
        Restore(ComputerGroups, rows.Where(r => r.Text("Kind") == "ComputerGroup").Select(r => r.Text("Name")));
        Restore(Computers, rows.Where(r => r.Text("Kind") == "Computer")
            .Select(r => new AccessComputer(r.Text("Name"), r.Text("Group"), r.Text("Description"), r.Text("IpAddress"))));
        Restore(FunctionalityGroups, rows.Where(r => r.Text("Kind") == "FunctionalityGroup")
            .Select(r => new FunctionalityGroup(r.Text("Name"), r.List("Members"))));
        AddNewFunctionalities(rows.FirstOrDefault(r => r.Text("Kind") == "Saved")?.List("Members") ?? []);
    }

    /// <summary>Areas added in E-143. Rows saved before that do not say which functionalities they knew.</summary>
    private static readonly string[] AreasOfE143 = ["Held Invoice", "Estimate", "Category", "Tax", "Settings"];

    /// <summary>
    /// Puts functionalities newer than the saved rows into the group they belong to, so a rule for the group covers them too:
    /// a login kept out of the whole Set-Up group must not get in through a new functionality.
    /// </summary>
    private void AddNewFunctionalities(IReadOnlyCollection<string> known)
    {
        foreach (var (name, group) in Functionalities)
        {
            var isNew = known.Count > 0 ? !known.Contains(name) : AreasOfE143.Contains(name[..name.LastIndexOf(" - ", StringComparison.Ordinal)]);
            if (isNew && FunctionalityGroups.FirstOrDefault(g => SameName(g.Name, group)) is { } home && !home.Members.Contains(name)) home.Members.Add(name);
        }
    }

    // ================= The signed-in login =================

    /// <summary>The login that uses the program now (set by the billing screen). Empty while there is none: start-up, onboarding, tests.</summary>
    public string CurrentLogin { get; set; } = "";
    public bool ActsAsAdministrator => CurrentLogin.Length == 0 || LoginService.IsSuperUser(this, CurrentLogin);
    public bool May(string functionality) => CurrentLogin.Length == 0 || LoginService.CanUse(this, CurrentLogin, functionality);
    public static string NoAccess(string functionality) => $"You do not have access to {functionality}.";

    /// <summary>Every public method that saves or deletes a document or a master asks this first, so no screen can get round a rule.</summary>
    public void Require(string functionality)
    {
        if (!May(functionality)) throw new InvalidOperationException(NoAccess(functionality));
    }

    // ================= Rules =================

    /// <summary>
    /// Sets one rule: a login or login group and / or a computer or computer group may or may not use a functionality or a
    /// functionality group. The exact name wins over its group, so only one of each pair is kept. A rule for the same
    /// who / where / what is replaced.
    /// </summary>
    public AccessRight SetAccessRight(string login, string loginGroup, string computer, string computerGroup, string functionality,
        string functionalityGroup, bool allowed) => ChangeAccess(() => PutRule(new AccessRight
        {
            Login = login, LoginGroup = loginGroup, ComputerName = computer, ComputerGroupName = computerGroup,
            FunctionalityName = functionality, FunctionalityGroupName = functionalityGroup, Allowed = allowed,
        }));

    private AccessRight PutRule(AccessRight rule)
    {
        if (rule.Login.Length > 0) rule.LoginGroup = "";
        if (rule.ComputerName.Length > 0) rule.ComputerGroupName = "";
        if (rule.FunctionalityName.Length > 0) rule.FunctionalityGroupName = "";
        if (rule.FunctionalityName.Length + rule.FunctionalityGroupName.Length == 0)
            throw new InvalidOperationException("Pick a functionality or a functionality group first.");
        if (rule.FunctionalityName.Length > 0 && Functionalities.All(f => f.Name != rule.FunctionalityName))
            throw new InvalidOperationException($"There is no functionality named {rule.FunctionalityName}.");
        if (!rule.Allowed && SameName(rule.Login, "Admin"))
            throw new InvalidOperationException("You cannot restrict the access of the Admin login, as it is a Super User.");
        if (AccessRights.FirstOrDefault(rule.IsSameRule) is { } old)
        {
            old.Allowed = rule.Allowed;
            return old;
        }
        AccessRights.Add(rule);
        return rule;
    }

    public void AllowAccessRight(AccessRight rule, bool allowed) =>
        SetAccessRight(rule.Login, rule.LoginGroup, rule.ComputerName, rule.ComputerGroupName, rule.FunctionalityName, rule.FunctionalityGroupName, allowed);

    public void RemoveAccessRight(AccessRight rule) => ChangeAccess(() => { AccessRights.RemoveAll(rule.IsSameRule); });

    /// <summary>
    /// Whether a login may use a functionality on a computer. The most exact rule wins: the login's own rule before its
    /// group's before one for every login; then a rule for the computer before one for its group before one for every
    /// computer; then the functionality itself before a group that holds it; then Deny. With no rule it is allowed.
    /// </summary>
    public bool IsAllowed(string login, string computer, string functionality)
    {
        var group = Logins.FirstOrDefault(l => SameName(l.Name, login))?.Group ?? "";
        var computerGroup = Computers.FirstOrDefault(c => SameName(c.Name, computer))?.Group ?? "";
        // 2 = the name itself, 1 = its group, 0 = the rule names neither, null = the rule is for another one.
        static int? Fit(string name, string itsGroup, string ruleName, string ruleGroup) =>
            ruleName.Length > 0 ? SameName(ruleName, name) ? 2 : null
            : ruleGroup.Length == 0 ? 0 : SameName(ruleGroup, itsGroup) ? 1 : null;
        return AccessRights
            .Where(a => a.FunctionalityName.Length > 0 ? a.FunctionalityName == functionality
                : FunctionalityGroups.Any(g => SameName(g.Name, a.FunctionalityGroupName) && g.Members.Contains(functionality)))
            .Select(a => (Rule: a, Who: Fit(login, group, a.Login, a.LoginGroup), Where: Fit(computer, computerGroup, a.ComputerName, a.ComputerGroupName)))
            .Where(x => x.Who is not null && x.Where is not null)
            .OrderByDescending(x => x.Who).ThenByDescending(x => x.Where).ThenByDescending(x => x.Rule.FunctionalityName.Length > 0).ThenBy(x => x.Rule.Allowed)
            .Select(x => (bool?)x.Rule.Allowed).FirstOrDefault() ?? true;
    }

    // ================= Groups and computers =================

    /// <summary>Why a name cannot be used, or null.</summary>
    private static string? BadName(string name, IEnumerable<string> taken, string what) =>
        name.Length == 0 ? $"{what} cannot be empty."
        : name.Length > AccessRightsFile.MaxName ? $"{what} cannot be longer than {AccessRightsFile.MaxName} characters."
        : taken.Any(t => SameName(t, name)) ? $"{what} {name} already exists." : null;

    private static void CheckName(string name, IEnumerable<string> taken, string what)
    {
        if (BadName(name, taken, what) is { } why) throw new InvalidOperationException(why);
    }

    public void AddAccessGroup(AccessGroupKind kind, string name) => ChangeAccess(() =>
    {
        name = name.Trim();
        CheckName(name, AccessGroupNames(kind), "Group");
        if (kind == AccessGroupKind.Login) LoginGroups.Add(name);
        else if (kind == AccessGroupKind.Computer) ComputerGroups.Add(name);
        else FunctionalityGroups.Add(new FunctionalityGroup(name));
    });

    public IEnumerable<string> AccessGroupNames(AccessGroupKind kind) =>
        kind == AccessGroupKind.Login ? LoginGroups : kind == AccessGroupKind.Computer ? ComputerGroups : FunctionalityGroups.Select(g => g.Name);

    public void RenameAccessGroup(AccessGroupKind kind, string oldName, string name) => ChangeAccess(() =>
    {
        name = name.Trim();
        RefuseAdministrators(kind, oldName, "renamed");
        CheckName(name, AccessGroupNames(kind).Where(n => n != oldName), "Group");
        if (kind == AccessGroupKind.Login)
        {
            LoginGroups[LoginGroups.IndexOf(oldName)] = name;
            Restore(Logins, Logins.Select(l => l.Group == oldName ? l with { Group = name } : l).ToList());
            foreach (var r in AccessRights.Where(r => r.LoginGroup == oldName)) r.LoginGroup = name;
        }
        else if (kind == AccessGroupKind.Computer)
        {
            ComputerGroups[ComputerGroups.IndexOf(oldName)] = name;
            Restore(Computers, Computers.Select(c => c.Group == oldName ? c with { Group = name } : c).ToList());
            foreach (var r in AccessRights.Where(r => r.ComputerGroupName == oldName)) r.ComputerGroupName = name;
        }
        else
        {
            FunctionalityGroups.First(g => g.Name == oldName).Name = name;
            foreach (var r in AccessRights.Where(r => r.FunctionalityGroupName == oldName)) r.FunctionalityGroupName = name;
        }
    });

    /// <summary>Deletes a group and the rules made for it. Its logins, computers or functionalities stay.</summary>
    public void DeleteAccessGroup(AccessGroupKind kind, string name) => ChangeAccess(() =>
    {
        RefuseAdministrators(kind, name, "deleted");
        if (kind == AccessGroupKind.Login)
        {
            LoginGroups.Remove(name);
            Restore(Logins, Logins.Select(l => l.Group == name ? l with { Group = "" } : l).ToList());
            AccessRights.RemoveAll(r => r.LoginGroup == name);
        }
        else if (kind == AccessGroupKind.Computer)
        {
            ComputerGroups.Remove(name);
            Restore(Computers, Computers.Select(c => c.Group == name ? c with { Group = "" } : c).ToList());
            AccessRights.RemoveAll(r => r.ComputerGroupName == name);
        }
        else
        {
            FunctionalityGroups.RemoveAll(g => g.Name == name);
            AccessRights.RemoveAll(r => r.FunctionalityGroupName == name);
        }
    });

    private static void RefuseAdministrators(AccessGroupKind kind, string name, string what)
    {
        if (kind == AccessGroupKind.Login && SameName(name, Administrators))
            throw new InvalidOperationException($"The login group {Administrators} cannot be {what}: its logins may do everything.");
    }

    /// <summary>Puts a login into a group ("" takes it out). Only a super user may change who the Administrators are.</summary>
    public void SetLoginGroup(string login, string group) => ChangeAccess(() => { MoveLogin(login, group); });

    private void MoveLogin(string login, string group)
    {
        var i = Logins.FindIndex(l => SameName(l.Name, login));
        if (i < 0 || Logins[i].Group == group) return;
        if (SameName(Logins[i].Name, "Admin")) throw new InvalidOperationException($"The Admin login always belongs to {Administrators}.");
        if (!ActsAsAdministrator && (SameName(group, Administrators) || SameName(Logins[i].Group, Administrators)))
            throw new InvalidOperationException($"Only an administrator can change who belongs to {Administrators}.");
        Logins[i] = Logins[i] with { Group = group };
    }

    public void AddComputer(AccessComputer computer) => ChangeAccess(() =>
    {
        CheckName(computer.Name, Computers.Select(c => c.Name), "Computer");
        Computers.Add(computer);
    });

    /// <summary>Deletes a computer and the rules made for it.</summary>
    public void DeleteComputer(string name) => ChangeAccess(() =>
    {
        Computers.RemoveAll(c => c.Name == name);
        AccessRights.RemoveAll(r => r.ComputerName == name);
    });

    public void SetComputerGroup(string computer, string group) => ChangeAccess(() =>
    {
        var i = Computers.FindIndex(c => c.Name == computer);
        if (i >= 0) Computers[i] = Computers[i] with { Group = group };
    });

    /// <summary>Adds functionalities to a group; a functionality can be in more than one. Returns how many were new in it.</summary>
    public int AddToFunctionalityGroup(string group, IEnumerable<string> functionalities) => ChangeAccess(() =>
    {
        var members = FunctionalityGroups.First(g => g.Name == group).Members;
        var added = functionalities.Where(f => Functionalities.Any(x => x.Name == f)).Distinct().Except(members).ToList();
        members.AddRange(added);
        return added.Count;
    });

    public void RemoveFromFunctionalityGroup(string group, string functionality) => ChangeAccess(() =>
    {
        FunctionalityGroups.First(g => g.Name == group).Members.Remove(functionality);
    });

    // ================= Import (D422) =================

    /// <summary>
    /// Adds what the file holds; <paramref name="reset"/> first takes away every rule and group. A template holds the groups
    /// only; data also holds the group of each login, the computers and the rules. Logins must exist here already: a login
    /// that does not, and a rule that names something unknown, is left out. Administrators and its logins survive a reset,
    /// and only a super user can bring in new ones. Returns what was left out.
    /// </summary>
    public IReadOnlyList<string> ImportAccessRights(AccessRightsFile file, bool reset) => ChangeAccess(() =>
    {
        var left = new List<string>();
        if (reset)
        {
            AccessRights.Clear();
            LoginGroups.RemoveAll(g => !SameName(g, Administrators));
            Restore(Logins, Logins.Select(l => SameName(l.Group, Administrators) ? l : l with { Group = "" }).ToList());
            ComputerGroups.Clear();
            Restore(Computers, Computers.Select(c => c with { Group = "" }).ToList());
            FunctionalityGroups.Clear();
        }
        foreach (var name in file.LoginGroups) if (!LoginGroups.Any(g => SameName(g, name))) LoginGroups.Add(name);
        foreach (var name in file.ComputerGroups) if (!ComputerGroups.Any(g => SameName(g, name))) ComputerGroups.Add(name);
        foreach (var entry in file.FunctionalityGroups)
        {
            var group = FunctionalityGroups.FirstOrDefault(g => SameName(g.Name, entry.Name));
            if (group is null) FunctionalityGroups.Add(group = new FunctionalityGroup(entry.Name));
            foreach (var member in entry.Functionalities.Distinct())
                if (Functionalities.All(f => f.Name != member)) left.Add($"functionality {member}");
                else if (!group.Members.Contains(member)) group.Members.Add(member);
        }
        if (reset) AddNewFunctionalities(file.Functionalities);
        if (!file.HasData) return left;

        string? Known(IEnumerable<string> names, string name) => name.Length == 0 ? "" : names.FirstOrDefault(n => SameName(n, name));
        foreach (var entry in file.Logins)
        {
            if (SameName(entry.Name, "Admin")) continue;
            if (Known(Logins.Select(l => l.Name), entry.Name) is not { Length: > 0 } login || Known(LoginGroups, entry.Group) is not { } group)
            {
                left.Add($"login {entry.Name}");
                continue;
            }
            try { MoveLogin(login, group); }
            catch (InvalidOperationException) { left.Add($"login {entry.Name}"); }
        }
        foreach (var entry in file.Computers)
        {
            var computer = new AccessComputer(entry.Name, Known(ComputerGroups, entry.Group) ?? "", entry.Description, entry.IpAddress);
            var i = Computers.FindIndex(c => SameName(c.Name, entry.Name));
            if (i < 0) Computers.Add(computer);
            else Computers[i] = computer with { Name = Computers[i].Name };
        }
        foreach (var entry in file.Rules)
        {
            var (login, loginGroup) = (Known(Logins.Select(l => l.Name), entry.Login), Known(LoginGroups, entry.LoginGroup));
            var (computer, computerGroup) = (Known(Computers.Select(c => c.Name), entry.ComputerName), Known(ComputerGroups, entry.ComputerGroupName));
            var functionalityGroup = Known(FunctionalityGroups.Select(g => g.Name), entry.FunctionalityGroupName);
            // A rule whose login or computer is unknown must not turn into a rule for everyone.
            if (login is null || loginGroup is null || computer is null || computerGroup is null || functionalityGroup is null)
            {
                left.Add($"rule {entry.FunctionalityName}{entry.FunctionalityGroupName}");
                continue;
            }
            try
            {
                PutRule(new AccessRight
                {
                    Login = login, LoginGroup = loginGroup, ComputerName = computer, ComputerGroupName = computerGroup,
                    FunctionalityName = entry.FunctionalityName, FunctionalityGroupName = functionalityGroup, Allowed = entry.Allowed,
                });
            }
            catch (InvalidOperationException) { left.Add($"rule {entry.FunctionalityName}{entry.FunctionalityGroupName}"); }
        }
        return left;
    });

    private static List<(string Name, string Group)> BuildFunctionalities()
    {
        var list = new List<(string, string)>();
        void Area(string group, string area, params string[] actions)
        {
            foreach (var action in actions) list.Add(($"{area} - {action}", group));
        }
        Area("Sales", "Sales Invoice", "Add", "View", "Cancel", "Delete", "Change Price", "Spot Discount");
        Area("Sales", "Sales Return", "Add", "View", "Delete");
        Area("Sales", "Receive Payment", "Add", "View", "Delete");
        Area("Sales", "Held Invoice", "Add", "Pick");
        Area("Sales", "Estimate", "Add", "View", "Delete");
        Area("Sales", "POSMain", "Accept Negative Stock"); // the original's name (tutorial D574)
        Area("Purchases", "GRN", "Add", "View", "Edit", "Delete");
        Area("Purchases", "Purchase Return", "Add", "View", "Delete");
        Area("Purchases", "Make Payment", "Add", "View", "Delete");
        Area("Stock", "Manage Stock", "View", "Stock Correction");
        Area("Stock", "Stock Transfer", "Add", "View", "Delete");
        Area("Cash", "Cash Register", "Add", "Edit", "View Transactions", "Cash Transfer");
        Area("Masters", "Item", "Add", "Edit", "Delete");
        Area("Masters", "Category", "Add", "Edit", "Delete");
        Area("Masters", "Tax", "Add", "Edit", "Delete");
        Area("Masters", "Customer", "Add", "Edit", "Delete");
        Area("Masters", "Supplier", "Add", "Edit", "Delete");
        Area("Masters", "Employee", "Add", "Edit", "Delete");
        Area("Set-Up", "Business Location", "Add", "Edit", "Delete");
        Area("Set-Up", "Access Rights", "Change");
        Area("Set-Up", "Database", "Backup", "Restore");
        Area("Set-Up", "Settings", "Change");
        return list;
    }
}
