using Microsoft.Data.SqlClient;
using SmartPOSv1.Models;

namespace SmartPOSv1.Infrastructure.Data.Repositories;

public interface ICustomerRepository
{
    Task<bool> HasAnyCustomersAsync(CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<CustomerGroup> Groups, IReadOnlyList<Customer> Customers)> LoadAllAsync(
        CancellationToken cancellationToken = default);
    Task ReplaceAllAsync(
        IEnumerable<CustomerGroup> groups,
        IEnumerable<Customer> customers,
        CancellationToken cancellationToken = default);
    Task UpsertCustomerAsync(Customer customer, CancellationToken cancellationToken = default);
    Task DeleteCustomerAsync(string customerCode, CancellationToken cancellationToken = default);
    Task ReplaceGroupsAsync(IEnumerable<CustomerGroup> groups, CancellationToken cancellationToken = default);
}

public sealed class CustomerRepository(IDbConnectionFactory factory) : ICustomerRepository
{
    public async Task<bool> HasAnyCustomersAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await factory.CreateOpenConnectionAsync(cancellationToken).ConfigureAwait(false);
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT CASE WHEN EXISTS (SELECT 1 FROM dbo.Customers) THEN 1 ELSE 0 END";
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        return Convert.ToInt32(await cmd.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false)) == 1;
    }

    public async Task<(IReadOnlyList<CustomerGroup> Groups, IReadOnlyList<Customer> Customers)> LoadAllAsync(
        CancellationToken cancellationToken = default)
    {
        await using var connection = await factory.CreateOpenConnectionAsync(cancellationToken).ConfigureAwait(false);

        var groups = new List<CustomerGroup>();
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = "SELECT Name, Description, PriceDiscountPercent FROM dbo.CustomerGroups ORDER BY Name";
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                groups.Add(new CustomerGroup(reader.GetString(0), SqlUtil.Str(reader, 1), SqlUtil.Dec(reader, 2)));
        }

        var customers = new List<Customer>();
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = """
                SELECT CustomerCode, Name, FirstName, LastName, DisplayName, SearchCode, GroupName, Mobile, Telephone, Email,
                       IsActive, CreditLimit, UseSystemDefaultCreditLimit, StoreCredit, AdvanceAmount, OpeningBalance,
                       BirthDate, AnniversaryDate, VatNo, CstNo, TinNo, PanNo, GstNo,
                       IsLoyaltyEnrolled, LoyaltyNumber, EnrollmentDate, ReferredBy, LoyaltyToReferrerOnEveryInvoice,
                       Address1, Address2, City, State, Zip, Country,
                       BillingAddress1, BillingAddress2, BillingCity, BillingState, BillingZip, BillingCountry,
                       BillingTelephone, BillingMobile, BillingEmail, BillingGstNo,
                       BusinessLocationName, CreatedBy, CustomerSince
                FROM dbo.Customers ORDER BY CustomerCode
                """;
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                customers.Add(new Customer
                {
                    Code = SqlUtil.Str(reader, 0),
                    Name = SqlUtil.Str(reader, 1),
                    FirstName = SqlUtil.Str(reader, 2),
                    LastName = SqlUtil.Str(reader, 3),
                    DisplayName = SqlUtil.Str(reader, 4),
                    SearchCode = SqlUtil.Str(reader, 5),
                    Group = SqlUtil.Str(reader, 6),
                    Mobile = SqlUtil.Str(reader, 7),
                    Telephone = SqlUtil.Str(reader, 8),
                    Email = SqlUtil.Str(reader, 9),
                    IsActive = SqlUtil.Bit(reader, 10),
                    CreditLimit = SqlUtil.Dec(reader, 11),
                    UseSystemDefaultCreditLimit = SqlUtil.Bit(reader, 12),
                    StoreCredit = SqlUtil.Dec(reader, 13),
                    AdvanceAmount = SqlUtil.Dec(reader, 14),
                    OpeningBalance = SqlUtil.Dec(reader, 15),
                    BirthDate = SqlUtil.Date(reader, 16),
                    AnniversaryDate = SqlUtil.Date(reader, 17),
                    VatNo = SqlUtil.Str(reader, 18),
                    CstNo = SqlUtil.Str(reader, 19),
                    TinNo = SqlUtil.Str(reader, 20),
                    PanNo = SqlUtil.Str(reader, 21),
                    GstNo = SqlUtil.Str(reader, 22),
                    IsLoyaltyEnrolled = SqlUtil.Bit(reader, 23),
                    LoyaltyNumber = SqlUtil.Str(reader, 24),
                    EnrollmentDate = SqlUtil.Date(reader, 25),
                    ReferredBy = SqlUtil.Str(reader, 26),
                    LoyaltyToReferrerOnEveryInvoice = SqlUtil.Bit(reader, 27),
                    Address1 = SqlUtil.Str(reader, 28),
                    Address2 = SqlUtil.Str(reader, 29),
                    City = SqlUtil.Str(reader, 30),
                    State = SqlUtil.Str(reader, 31),
                    Zip = SqlUtil.Str(reader, 32),
                    Country = SqlUtil.Str(reader, 33),
                    BillingAddress1 = SqlUtil.Str(reader, 34),
                    BillingAddress2 = SqlUtil.Str(reader, 35),
                    BillingCity = SqlUtil.Str(reader, 36),
                    BillingState = SqlUtil.Str(reader, 37),
                    BillingZip = SqlUtil.Str(reader, 38),
                    BillingCountry = SqlUtil.Str(reader, 39),
                    BillingTelephone = SqlUtil.Str(reader, 40),
                    BillingMobile = SqlUtil.Str(reader, 41),
                    BillingEmail = SqlUtil.Str(reader, 42),
                    BillingGstNo = SqlUtil.Str(reader, 43),
                    BusinessLocation = SqlUtil.Str(reader, 44),
                    CreatedBy = SqlUtil.Str(reader, 45),
                    CustomerSince = reader.IsDBNull(46) ? DateTime.Today : reader.GetDateTime(46),
                });
            }
        }

        return (groups, customers);
    }

    public async Task ReplaceAllAsync(
        IEnumerable<CustomerGroup> groups,
        IEnumerable<Customer> customers,
        CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.Customers", cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.CustomerGroups", cancellationToken).ConfigureAwait(false);

        foreach (var g in groups)
            await InsertGroupAsync(uow, g, cancellationToken).ConfigureAwait(false);
        foreach (var c in customers)
            await InsertCustomerAsync(uow, c, cancellationToken).ConfigureAwait(false);

        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task ReplaceGroupsAsync(IEnumerable<CustomerGroup> groups, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        // Keep customer rows; only refresh group master. GroupName on customers is free text.
        await ExecAsync(uow, "DELETE FROM dbo.CustomerGroups", cancellationToken).ConfigureAwait(false);
        foreach (var g in groups)
            await InsertGroupAsync(uow, g, cancellationToken).ConfigureAwait(false);
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task UpsertCustomerAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await using (var del = uow.Connection.CreateCommand())
        {
            del.Transaction = uow.Transaction;
            del.CommandText = "DELETE FROM dbo.Customers WHERE CustomerCode = @c";
            SqlUtil.Add(del, "@c", customer.Code);
            del.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await del.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }
        await InsertCustomerAsync(uow, customer, cancellationToken).ConfigureAwait(false);
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task DeleteCustomerAsync(string customerCode, CancellationToken cancellationToken = default)
    {
        await using var connection = await factory.CreateOpenConnectionAsync(cancellationToken).ConfigureAwait(false);
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = "DELETE FROM dbo.Customers WHERE CustomerCode = @c";
        SqlUtil.Add(cmd, "@c", customerCode);
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task InsertGroupAsync(UnitOfWork uow, CustomerGroup g, CancellationToken cancellationToken)
    {
        await using var cmd = uow.Connection.CreateCommand();
        cmd.Transaction = uow.Transaction;
        cmd.CommandText = """
            INSERT INTO dbo.CustomerGroups (Name, Description, PriceDiscountPercent)
            VALUES (@n,@d,@p)
            """;
        SqlUtil.Add(cmd, "@n", g.Name);
        SqlUtil.Add(cmd, "@d", g.Description);
        SqlUtil.Add(cmd, "@p", g.PriceDiscountPercent);
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task InsertCustomerAsync(UnitOfWork uow, Customer c, CancellationToken cancellationToken)
    {
        await using var cmd = uow.Connection.CreateCommand();
        cmd.Transaction = uow.Transaction;
        cmd.CommandText = """
            INSERT INTO dbo.Customers
            (CustomerCode, Name, FirstName, LastName, DisplayName, SearchCode, GroupName, Mobile, Telephone, Email,
             IsActive, CreditLimit, UseSystemDefaultCreditLimit, StoreCredit, AdvanceAmount, OpeningBalance,
             BirthDate, AnniversaryDate, VatNo, CstNo, TinNo, PanNo, GstNo,
             IsLoyaltyEnrolled, LoyaltyNumber, EnrollmentDate, ReferredBy, LoyaltyToReferrerOnEveryInvoice,
             Address1, Address2, City, State, Zip, Country,
             BillingAddress1, BillingAddress2, BillingCity, BillingState, BillingZip, BillingCountry,
             BillingTelephone, BillingMobile, BillingEmail, BillingGstNo,
             BusinessLocationName, CreatedBy, CustomerSince)
            VALUES
            (@code,@name,@fn,@ln,@dn,@sc,@grp,@mob,@tel,@em,
             @act,@cl,@usc,@store,@adv,@ob,
             @bd,@ad,@vat,@cst,@tin,@pan,@gst,
             @loy,@loyn,@enr,@ref,@loyref,
             @a1,@a2,@city,@state,@zip,@country,
             @ba1,@ba2,@bcity,@bstate,@bzip,@bcountry,
             @btel,@bmob,@bem,@bgst,
             @loc,@by,@since)
            """;
        SqlUtil.Add(cmd, "@code", c.Code);
        SqlUtil.Add(cmd, "@name", c.Name);
        SqlUtil.Add(cmd, "@fn", c.FirstName);
        SqlUtil.Add(cmd, "@ln", c.LastName);
        SqlUtil.Add(cmd, "@dn", c.DisplayName);
        SqlUtil.Add(cmd, "@sc", c.SearchCode);
        SqlUtil.Add(cmd, "@grp", c.Group);
        SqlUtil.Add(cmd, "@mob", c.Mobile);
        SqlUtil.Add(cmd, "@tel", c.Telephone);
        SqlUtil.Add(cmd, "@em", c.Email);
        SqlUtil.Add(cmd, "@act", c.IsActive);
        SqlUtil.Add(cmd, "@cl", c.CreditLimit);
        SqlUtil.Add(cmd, "@usc", c.UseSystemDefaultCreditLimit);
        SqlUtil.Add(cmd, "@store", c.StoreCredit);
        SqlUtil.Add(cmd, "@adv", c.AdvanceAmount);
        SqlUtil.Add(cmd, "@ob", c.OpeningBalance);
        SqlUtil.Add(cmd, "@bd", c.BirthDate);
        SqlUtil.Add(cmd, "@ad", c.AnniversaryDate);
        SqlUtil.Add(cmd, "@vat", c.VatNo);
        SqlUtil.Add(cmd, "@cst", c.CstNo);
        SqlUtil.Add(cmd, "@tin", c.TinNo);
        SqlUtil.Add(cmd, "@pan", c.PanNo);
        SqlUtil.Add(cmd, "@gst", c.GstNo);
        SqlUtil.Add(cmd, "@loy", c.IsLoyaltyEnrolled);
        SqlUtil.Add(cmd, "@loyn", c.LoyaltyNumber);
        SqlUtil.Add(cmd, "@enr", c.EnrollmentDate);
        SqlUtil.Add(cmd, "@ref", c.ReferredBy);
        SqlUtil.Add(cmd, "@loyref", c.LoyaltyToReferrerOnEveryInvoice);
        SqlUtil.Add(cmd, "@a1", c.Address1);
        SqlUtil.Add(cmd, "@a2", c.Address2);
        SqlUtil.Add(cmd, "@city", c.City);
        SqlUtil.Add(cmd, "@state", c.State);
        SqlUtil.Add(cmd, "@zip", c.Zip);
        SqlUtil.Add(cmd, "@country", c.Country);
        SqlUtil.Add(cmd, "@ba1", c.BillingAddress1);
        SqlUtil.Add(cmd, "@ba2", c.BillingAddress2);
        SqlUtil.Add(cmd, "@bcity", c.BillingCity);
        SqlUtil.Add(cmd, "@bstate", c.BillingState);
        SqlUtil.Add(cmd, "@bzip", c.BillingZip);
        SqlUtil.Add(cmd, "@bcountry", c.BillingCountry);
        SqlUtil.Add(cmd, "@btel", c.BillingTelephone);
        SqlUtil.Add(cmd, "@bmob", c.BillingMobile);
        SqlUtil.Add(cmd, "@bem", c.BillingEmail);
        SqlUtil.Add(cmd, "@bgst", c.BillingGstNo);
        SqlUtil.Add(cmd, "@loc", c.BusinessLocation);
        SqlUtil.Add(cmd, "@by", c.CreatedBy);
        SqlUtil.Add(cmd, "@since", c.CustomerSince);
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
