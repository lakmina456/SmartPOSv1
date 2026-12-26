namespace SmartPOSv1.Models;

/// <summary>
/// One access right (Access Rights, 13_Business_Location_Employees/0096): who (a login or a login group) and where (a
/// computer or a computer group) may or may not use what (a functionality or a functionality group). An empty who or
/// where means every one.
/// </summary>
public sealed class AccessRight
{
    public string Login { get; set; } = "";
    public string LoginGroup { get; set; } = "";
    public string ComputerName { get; set; } = "";
    public string ComputerGroupName { get; set; } = "";
    public string FunctionalityName { get; set; } = "";
    public string FunctionalityGroupName { get; set; } = "";
    public bool Allowed { get; set; } = true;
    /// <summary>As the original's list shows it: 1 allowed, 0 not allowed (D285, D439).</summary>
    public string Access => Allowed ? "1" : "0";

    public AccessRight Clone() => (AccessRight)MemberwiseClone();

    /// <summary>The same who, where and what (the access itself may differ).</summary>
    public bool IsSameRule(AccessRight other) =>
        Same(Login, other.Login) && Same(LoginGroup, other.LoginGroup) && Same(ComputerName, other.ComputerName)
        && Same(ComputerGroupName, other.ComputerGroupName) && Same(FunctionalityName, other.FunctionalityName)
        && Same(FunctionalityGroupName, other.FunctionalityGroupName);

    private static bool Same(string a, string b) => a.Equals(b, StringComparison.OrdinalIgnoreCase);
}

/// <summary>A login of the app (Access Rights > Logins). An employee with a user name has one.</summary>
public sealed record LoginAccount(string Name, string Group, string EmployeeCode, bool IsActive = true, bool IsSuperUser = false);

/// <summary>A computer that rules can name (Create Computer, D082).</summary>
public sealed record AccessComputer(string Name, string Group, string Description = "", string IpAddress = "");

/// <summary>A named set of functionalities (Create Functionality Group, D285).</summary>
public sealed class FunctionalityGroup(string name, IEnumerable<string>? members = null)
{
    public string Name { get; set; } = name;
    public List<string> Members { get; } = members?.ToList() ?? [];
    public FunctionalityGroup Clone() => new(Name, Members);
}

public enum AccessGroupKind { Login, Computer, Functionality }
