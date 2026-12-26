using Microsoft.Data.SqlClient;
using SmartPOSv1.Models;

namespace SmartPOSv1.Infrastructure.Data.Repositories;

public interface IUserRepository
{
    Task<bool> HasAnyEmployeesAsync(CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<string> Groups, IReadOnlyList<Employee> Employees, IReadOnlyList<LoginAccount> Logins, IReadOnlyList<AccessRight> Rights)>
        LoadAllAsync(CancellationToken cancellationToken = default);
    Task ReplaceAllAsync(
        IEnumerable<string> loginGroups,
        IEnumerable<Employee> employees,
        IEnumerable<LoginAccount> logins,
        IEnumerable<AccessRight> rights,
        CancellationToken cancellationToken = default);
    Task UpsertEmployeeAsync(Employee employee, string loginGroup, CancellationToken cancellationToken = default);
    Task DeleteEmployeeAsync(string employeeCode, CancellationToken cancellationToken = default);
    /// <summary>Rewrites the login groups and the rules, and the group of each login.</summary>
    Task SaveAccessAsync(IEnumerable<string> loginGroups, IEnumerable<LoginAccount> logins, IEnumerable<AccessRight> rights,
        CancellationToken cancellationToken = default);
}

public sealed class UserRepository(IDbConnectionFactory factory) : IUserRepository
{
    public async Task<bool> HasAnyEmployeesAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await factory.CreateOpenConnectionAsync(cancellationToken).ConfigureAwait(false);
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT CASE WHEN EXISTS (SELECT 1 FROM dbo.Employees) THEN 1 ELSE 0 END";
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        return Convert.ToInt32(await cmd.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false)) == 1;
    }

    public async Task<(IReadOnlyList<string> Groups, IReadOnlyList<Employee> Employees, IReadOnlyList<LoginAccount> Logins, IReadOnlyList<AccessRight> Rights)>
        LoadAllAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await factory.CreateOpenConnectionAsync(cancellationToken).ConfigureAwait(false);
        var groups = new List<string>();
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = "SELECT Name FROM dbo.LoginGroups ORDER BY Name";
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                groups.Add(reader.GetString(0));
        }

        var employees = new List<Employee>();
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = """
                SELECT EmployeeCode, FirstName, MiddleName, LastName, SearchCode, DateOfBirth, MaritalStatus, Gender,
                       DateOfJoining, BusinessLocationName, Department, Designation, CanRequestReportsBySms, CanApproveAccessBySms,
                       NotAnEmployee, CanHaveAppointment, CanBeAttachedToAppointment, UserName, PasswordHash, IsActive,
                       NeedsAdministratorPermission, Address1, Address2, City, State, Country, Zip, Telephone, Fax, Mobile,
                       Email, Website, WorkShift, HourRate, SalesCommissionPercent, CommissionQuickPosition,
                       ApplyCommissionByCalculation, HasLimitedSpotDiscount, MaximumSpotDiscountPercent, Qualification
                FROM dbo.Employees ORDER BY EmployeeCode
                """;
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                var e = new Employee
                {
                    Code = SqlUtil.Str(reader, 0),
                    FirstName = SqlUtil.Str(reader, 1),
                    MiddleName = SqlUtil.Str(reader, 2),
                    LastName = SqlUtil.Str(reader, 3),
                    SearchCode = SqlUtil.Str(reader, 4),
                    DateOfBirth = SqlUtil.Date(reader, 5),
                    MaritalStatus = SqlUtil.Str(reader, 6),
                    Gender = SqlUtil.Str(reader, 7),
                    JoiningDate = reader.GetDateTime(8),
                    BusinessLocation = SqlUtil.Str(reader, 9),
                    Department = SqlUtil.Str(reader, 10),
                    Designation = SqlUtil.Str(reader, 11),
                    CanRequestReportsBySms = SqlUtil.Bit(reader, 12),
                    CanApproveAccessBySms = SqlUtil.Bit(reader, 13),
                    NotAnEmployee = SqlUtil.Bit(reader, 14),
                    CanHaveAppointment = SqlUtil.Bit(reader, 15),
                    CanBeAttachedToAppointment = SqlUtil.Bit(reader, 16),
                    UserName = SqlUtil.Str(reader, 17),
                    IsActive = SqlUtil.Bit(reader, 19),
                    NeedsAdministratorPermission = SqlUtil.Bit(reader, 20),
                    Address1 = SqlUtil.Str(reader, 21),
                    Address2 = SqlUtil.Str(reader, 22),
                    City = SqlUtil.Str(reader, 23),
                    State = SqlUtil.Str(reader, 24),
                    Country = SqlUtil.Str(reader, 25),
                    Zip = SqlUtil.Str(reader, 26),
                    Telephone = SqlUtil.Str(reader, 27),
                    Fax = SqlUtil.Str(reader, 28),
                    Mobile = SqlUtil.Str(reader, 29),
                    Email = SqlUtil.Str(reader, 30),
                    Website = SqlUtil.Str(reader, 31),
                    WorkShift = SqlUtil.Str(reader, 32),
                    HourRate = SqlUtil.Dec(reader, 33),
                    SalesCommissionPercent = SqlUtil.Dec(reader, 34),
                    CommissionQuickPosition = SqlUtil.Str(reader, 35),
                    ApplyCommissionByCalculation = SqlUtil.Bit(reader, 36),
                    HasLimitedSpotDiscount = SqlUtil.Bit(reader, 37),
                    MaximumSpotDiscountPercent = SqlUtil.Dec(reader, 38),
                    Qualification = SqlUtil.Str(reader, 39),
                };
                var hash = SqlUtil.Str(reader, 18);
                if (hash.Length > 0) e.RestorePasswordHash(hash);
                employees.Add(e);
            }
        }

        var logins = new List<LoginAccount>();
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = "SELECT Login, LoginGroupName, EmployeeCode, IsActive, IsSuperUser FROM dbo.Logins ORDER BY Login";
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                logins.Add(new LoginAccount(reader.GetString(0), SqlUtil.Str(reader, 1), SqlUtil.Str(reader, 2),
                    SqlUtil.Bit(reader, 3), SqlUtil.Bit(reader, 4)));
        }

        var rights = new List<AccessRight>();
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = """
                SELECT Login, LoginGroup, ComputerName, ComputerGroupName, FunctionalityName, FunctionalityGroupName, Allowed
                FROM dbo.AccessRights ORDER BY FunctionalityName, Login, LoginGroup
                """;
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                rights.Add(new AccessRight
                {
                    Login = SqlUtil.Str(reader, 0),
                    LoginGroup = SqlUtil.Str(reader, 1),
                    ComputerName = SqlUtil.Str(reader, 2),
                    ComputerGroupName = SqlUtil.Str(reader, 3),
                    FunctionalityName = SqlUtil.Str(reader, 4),
                    FunctionalityGroupName = SqlUtil.Str(reader, 5),
                    Allowed = SqlUtil.Bit(reader, 6),
                });
            }
        }

        return (groups, employees, logins, rights);
    }

    public async Task ReplaceAllAsync(
        IEnumerable<string> loginGroups,
        IEnumerable<Employee> employees,
        IEnumerable<LoginAccount> logins,
        IEnumerable<AccessRight> rights,
        CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.AccessRights", cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.Logins", cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.Employees", cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.LoginGroups", cancellationToken).ConfigureAwait(false);

        await InsertLoginGroupsAsync(uow, loginGroups, cancellationToken).ConfigureAwait(false);

        foreach (var e in employees)
            await InsertEmployeeAsync(uow, e, cancellationToken).ConfigureAwait(false);

        foreach (var l in logins)
        {
            await using var cmd = uow.Connection.CreateCommand();
            cmd.Transaction = uow.Transaction;
            cmd.CommandText = """
                INSERT INTO dbo.Logins (Login, PasswordHash, IsActive, IsSuperUser, LoginGroupName, EmployeeCode)
                VALUES (@login, N'', 1, @super, @group, @code)
                """;
            SqlUtil.Add(cmd, "@login", l.Name);
            SqlUtil.Add(cmd, "@super", l.IsSuperUser || string.Equals(l.Name, "Admin", StringComparison.OrdinalIgnoreCase));
            SqlUtil.Add(cmd, "@group", l.Group);
            SqlUtil.Add(cmd, "@code", l.EmployeeCode);
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }

        foreach (var a in rights)
            await InsertAccessRightAsync(uow, a, cancellationToken).ConfigureAwait(false);

        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task UpsertEmployeeAsync(Employee employee, string loginGroup, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await using (var del = uow.Connection.CreateCommand())
        {
            del.Transaction = uow.Transaction;
            del.CommandText = "DELETE FROM dbo.Logins WHERE EmployeeCode = @code; DELETE FROM dbo.Employees WHERE EmployeeCode = @code";
            SqlUtil.Add(del, "@code", employee.Code);
            del.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await del.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }
        await InsertEmployeeAsync(uow, employee, cancellationToken).ConfigureAwait(false);
        if (employee.UserName.Length > 0)
        {
            await using var cmd = uow.Connection.CreateCommand();
            cmd.Transaction = uow.Transaction;
            cmd.CommandText = """
                INSERT INTO dbo.Logins (Login, PasswordHash, IsActive, IsSuperUser, LoginGroupName, EmployeeCode)
                VALUES (@login, @hash, 1, @super, @group, @code)
                """;
            SqlUtil.Add(cmd, "@login", employee.UserName);
            SqlUtil.Add(cmd, "@hash", employee.PasswordHash);
            SqlUtil.Add(cmd, "@super", string.Equals(employee.UserName, "Admin", StringComparison.OrdinalIgnoreCase));
            SqlUtil.Add(cmd, "@group", loginGroup);
            SqlUtil.Add(cmd, "@code", employee.Code);
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task DeleteEmployeeAsync(string employeeCode, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await using (var cmd = uow.Connection.CreateCommand())
        {
            cmd.Transaction = uow.Transaction;
            cmd.CommandText = "DELETE FROM dbo.Logins WHERE EmployeeCode = @code; DELETE FROM dbo.Employees WHERE EmployeeCode = @code";
            SqlUtil.Add(cmd, "@code", employeeCode);
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task SaveAccessAsync(IEnumerable<string> loginGroups, IEnumerable<LoginAccount> logins, IEnumerable<AccessRight> rights,
        CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.AccessRights", cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.LoginGroups", cancellationToken).ConfigureAwait(false);
        await InsertLoginGroupsAsync(uow, loginGroups, cancellationToken).ConfigureAwait(false);
        foreach (var login in logins)
        {
            await using var cmd = uow.Connection.CreateCommand();
            cmd.Transaction = uow.Transaction;
            cmd.CommandText = "UPDATE dbo.Logins SET LoginGroupName = @group WHERE Login = @login AND LoginGroupName <> @group";
            SqlUtil.Add(cmd, "@login", login.Name);
            SqlUtil.Add(cmd, "@group", login.Group);
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }
        foreach (var a in rights)
            await InsertAccessRightAsync(uow, a, cancellationToken).ConfigureAwait(false);
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task InsertLoginGroupsAsync(UnitOfWork uow, IEnumerable<string> loginGroups, CancellationToken cancellationToken)
    {
        foreach (var name in loginGroups.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            await using var cmd = uow.Connection.CreateCommand();
            cmd.Transaction = uow.Transaction;
            cmd.CommandText = "INSERT INTO dbo.LoginGroups (Name) VALUES (@n)";
            SqlUtil.Add(cmd, "@n", name);
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task InsertEmployeeAsync(UnitOfWork uow, Employee e, CancellationToken cancellationToken)
    {
        await using var cmd = uow.Connection.CreateCommand();
        cmd.Transaction = uow.Transaction;
        cmd.CommandText = """
            INSERT INTO dbo.Employees
            (EmployeeCode, FirstName, MiddleName, LastName, SearchCode, DateOfBirth, MaritalStatus, Gender, DateOfJoining,
             BusinessLocationName, Department, Designation, CanRequestReportsBySms, CanApproveAccessBySms, NotAnEmployee,
             CanHaveAppointment, CanBeAttachedToAppointment, UserName, PasswordHash, IsActive, NeedsAdministratorPermission,
             Address1, Address2, City, State, Country, Zip, Telephone, Fax, Mobile, Email, Website, WorkShift, HourRate,
             SalesCommissionPercent, CommissionQuickPosition, ApplyCommissionByCalculation, HasLimitedSpotDiscount,
             MaximumSpotDiscountPercent, Qualification)
            VALUES
            (@code,@fn,@mn,@ln,@sc,@dob,@ms,@g,@dj,@bl,@dep,@des,@crr,@caa,@nae,@cha,@cba,@un,@ph,@ia,@nap,
             @a1,@a2,@city,@state,@country,@zip,@tel,@fax,@mob,@email,@web,@ws,@hr,@scp,@cqp,@ac,@hls,@msp,@qual)
            """;
        SqlUtil.Add(cmd, "@code", e.Code);
        SqlUtil.Add(cmd, "@fn", e.FirstName);
        SqlUtil.Add(cmd, "@mn", e.MiddleName);
        SqlUtil.Add(cmd, "@ln", e.LastName);
        SqlUtil.Add(cmd, "@sc", e.SearchCode);
        SqlUtil.Add(cmd, "@dob", e.DateOfBirth);
        SqlUtil.Add(cmd, "@ms", e.MaritalStatus);
        SqlUtil.Add(cmd, "@g", e.Gender);
        SqlUtil.Add(cmd, "@dj", e.JoiningDate);
        SqlUtil.Add(cmd, "@bl", e.BusinessLocation);
        SqlUtil.Add(cmd, "@dep", e.Department);
        SqlUtil.Add(cmd, "@des", e.Designation);
        SqlUtil.Add(cmd, "@crr", e.CanRequestReportsBySms);
        SqlUtil.Add(cmd, "@caa", e.CanApproveAccessBySms);
        SqlUtil.Add(cmd, "@nae", e.NotAnEmployee);
        SqlUtil.Add(cmd, "@cha", e.CanHaveAppointment);
        SqlUtil.Add(cmd, "@cba", e.CanBeAttachedToAppointment);
        SqlUtil.Add(cmd, "@un", e.UserName);
        SqlUtil.Add(cmd, "@ph", e.PasswordHash);
        SqlUtil.Add(cmd, "@ia", e.IsActive);
        SqlUtil.Add(cmd, "@nap", e.NeedsAdministratorPermission);
        SqlUtil.Add(cmd, "@a1", e.Address1);
        SqlUtil.Add(cmd, "@a2", e.Address2);
        SqlUtil.Add(cmd, "@city", e.City);
        SqlUtil.Add(cmd, "@state", e.State);
        SqlUtil.Add(cmd, "@country", e.Country);
        SqlUtil.Add(cmd, "@zip", e.Zip);
        SqlUtil.Add(cmd, "@tel", e.Telephone);
        SqlUtil.Add(cmd, "@fax", e.Fax);
        SqlUtil.Add(cmd, "@mob", e.Mobile);
        SqlUtil.Add(cmd, "@email", e.Email);
        SqlUtil.Add(cmd, "@web", e.Website);
        SqlUtil.Add(cmd, "@ws", e.WorkShift);
        SqlUtil.Add(cmd, "@hr", e.HourRate);
        SqlUtil.Add(cmd, "@scp", e.SalesCommissionPercent);
        SqlUtil.Add(cmd, "@cqp", e.CommissionQuickPosition);
        SqlUtil.Add(cmd, "@ac", e.ApplyCommissionByCalculation);
        SqlUtil.Add(cmd, "@hls", e.HasLimitedSpotDiscount);
        SqlUtil.Add(cmd, "@msp", e.MaximumSpotDiscountPercent);
        SqlUtil.Add(cmd, "@qual", e.Qualification);
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task InsertAccessRightAsync(UnitOfWork uow, AccessRight a, CancellationToken cancellationToken)
    {
        await using var cmd = uow.Connection.CreateCommand();
        cmd.Transaction = uow.Transaction;
        cmd.CommandText = """
            INSERT INTO dbo.AccessRights
            (Login, LoginGroup, ComputerName, ComputerGroupName, FunctionalityName, FunctionalityGroupName, Allowed)
            VALUES (@l,@lg,@c,@cg,@f,@fg,@all)
            """;
        SqlUtil.Add(cmd, "@l", a.Login);
        SqlUtil.Add(cmd, "@lg", a.LoginGroup);
        SqlUtil.Add(cmd, "@c", a.ComputerName);
        SqlUtil.Add(cmd, "@cg", a.ComputerGroupName);
        SqlUtil.Add(cmd, "@f", a.FunctionalityName);
        SqlUtil.Add(cmd, "@fg", a.FunctionalityGroupName);
        SqlUtil.Add(cmd, "@all", a.Allowed);
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task ExecAsync(UnitOfWork uow, string sql, CancellationToken cancellationToken)
    {
        await using var cmd = uow.Connection.CreateCommand();
        cmd.Transaction = uow.Transaction;
        cmd.CommandText = sql;
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }
}
