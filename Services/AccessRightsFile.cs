using System.IO;
using System.Text.Json;
using SmartPOSv1.Models;

namespace SmartPOSv1.Services;

/// <summary>
/// The file of Export / Import Access Rights (D422). A template holds the login, computer and functionality groups; data
/// also holds the group of each login, the computers and the rules. Passwords are never written to it.
/// </summary>
public sealed class AccessRightsFile
{
    public const int MaxName = 300;
    private const long MaxBytes = 5 * 1024 * 1024;
    private const string TemplateKind = "SmartPOS Access Rights Template", DataKind = "SmartPOS Access Rights Data";
    private static readonly JsonSerializerOptions Json = new() { WriteIndented = true };

    public string Kind { get; set; } = "";
    public int Version { get; set; } = 1;
    public List<string> LoginGroups { get; set; } = [];
    public List<string> ComputerGroups { get; set; } = [];
    public List<GroupEntry> FunctionalityGroups { get; set; } = [];
    /// <summary>The functionalities the program had when the file was made. Empty in files from before E-143.</summary>
    public List<string> Functionalities { get; set; } = [];
    public List<LoginEntry> Logins { get; set; } = [];
    public List<AccessComputer> Computers { get; set; } = [];
    public List<RuleEntry> Rules { get; set; } = [];

    public sealed record GroupEntry(string Name, List<string> Functionalities);
    public sealed record LoginEntry(string Name, string Group);
    public sealed record RuleEntry(string Login, string LoginGroup, string ComputerName, string ComputerGroupName, string FunctionalityName,
        string FunctionalityGroupName, bool Allowed);

    [System.Text.Json.Serialization.JsonIgnore]
    public bool HasData => Kind == DataKind;

    public static void Save(StoreData store, string path, bool withData)
    {
        var file = new AccessRightsFile
        {
            Kind = withData ? DataKind : TemplateKind,
            LoginGroups = store.LoginGroups.ToList(),
            ComputerGroups = store.ComputerGroups.ToList(),
            FunctionalityGroups = store.FunctionalityGroups.Select(g => new GroupEntry(g.Name, g.Members.ToList())).ToList(),
            Functionalities = store.Functionalities.Select(f => f.Name).ToList(),
        };
        if (withData)
        {
            file.Logins = store.Logins.Select(l => new LoginEntry(l.Name, l.Group)).ToList();
            file.Computers = store.Computers.ToList();
            file.Rules = store.AccessRights.Select(r => new RuleEntry(r.Login, r.LoginGroup, r.ComputerName, r.ComputerGroupName,
                r.FunctionalityName, r.FunctionalityGroupName, r.Allowed)).ToList();
        }
        File.WriteAllText(path, JsonSerializer.Serialize(file, Json));
    }

    /// <summary>Reads and checks a whole file before anything is changed. Throws an InvalidOperationException that says what is wrong.</summary>
    public static AccessRightsFile Load(string path, bool withData)
    {
        var what = withData ? "Access Rights Data" : "Access Rights Template";
        AccessRightsFile? file;
        try
        {
            if (new FileInfo(path).Length > MaxBytes) throw new InvalidOperationException($"The file is too large to be an {what} file.");
            file = JsonSerializer.Deserialize<AccessRightsFile>(File.ReadAllText(path));
        }
        catch (JsonException) { file = null; }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new InvalidOperationException($"The file could not be read: {ex.Message}", ex);
        }
        if (file is null || file.Kind != (withData ? DataKind : TemplateKind) || !file.IsWhole())
            throw new InvalidOperationException($"This is not an {what} file, or it is damaged. Nothing is changed.");
        if (file.Version != 1) throw new InvalidOperationException("The file was made by a newer version of SmartPOS. Nothing is changed.");
        return file;
    }

    private bool IsWhole()
    {
        static bool Named(string? name) => name is { Length: > 0 and <= MaxName } && name.Trim() == name;
        static bool Text(string? text) => text is { Length: <= MaxName };
        return LoginGroups is not null && ComputerGroups is not null && FunctionalityGroups is not null && Logins is not null && Computers is not null && Rules is not null && Functionalities is not null
            && LoginGroups.All(Named) && ComputerGroups.All(Named)
            && FunctionalityGroups.All(g => g is not null && Named(g.Name) && g.Functionalities is not null && g.Functionalities.All(Named))
            && Logins.All(l => l is not null && Named(l.Name) && Text(l.Group))
            && Computers.All(c => c is not null && Named(c.Name) && Text(c.Group) && Text(c.Description) && Text(c.IpAddress))
            && Rules.All(r => r is not null && Text(r.Login) && Text(r.LoginGroup) && Text(r.ComputerName) && Text(r.ComputerGroupName)
                && Text(r.FunctionalityName) && Text(r.FunctionalityGroupName));
    }
}
