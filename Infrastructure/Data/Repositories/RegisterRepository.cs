using Microsoft.Data.SqlClient;
using SmartPOSv1.Models;

namespace SmartPOSv1.Infrastructure.Data.Repositories;

public interface IRegisterRepository
{
    Task<bool> HasAnyLocationsAsync(CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<BusinessLocation> Locations, IReadOnlyList<Warehouse> Warehouses)> LoadAllAsync(
        CancellationToken cancellationToken = default);
    Task ReplaceAllAsync(
        IEnumerable<BusinessLocation> locations,
        IEnumerable<Warehouse> warehouses,
        CancellationToken cancellationToken = default);
}

public sealed class RegisterRepository(IDbConnectionFactory factory) : IRegisterRepository
{
    public async Task<bool> HasAnyLocationsAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await factory.CreateOpenConnectionAsync(cancellationToken).ConfigureAwait(false);
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT CASE WHEN EXISTS (SELECT 1 FROM dbo.BusinessLocations) THEN 1 ELSE 0 END";
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        return Convert.ToInt32(await cmd.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false)) == 1;
    }

    public async Task<(IReadOnlyList<BusinessLocation> Locations, IReadOnlyList<Warehouse> Warehouses)> LoadAllAsync(
        CancellationToken cancellationToken = default)
    {
        await using var connection = await factory.CreateOpenConnectionAsync(cancellationToken).ConfigureAwait(false);

        var locations = new List<BusinessLocation>();
        var locationIds = new Dictionary<Guid, BusinessLocation>();
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = """
                SELECT Id, LocationName, DocumentPrefix, DocumentStartNumber, TinNo, CompanyName, Address1, Address2, City, Phone,
                       State, Country, Pin, Mobile, Email, Website, LocationTinNo, GstNo, DefaultWarehouse, TermsAndConditions,
                       EnableEmail, PrintSecondReceipt, AskToPrintSecondReceipt, SecondReceiptPrinter, SecondReceiptFormat,
                       SecondReceiptCount, MoveStockOfDeletedInvoices, DeletedInvoiceWarehouse,
                       SaveInvoiceAsFile, InvoiceReportFormat, InvoiceFilePathTemplate, SaveSalesReturnAsFile, SalesReturnReportFormat,
                       SalesReturnFilePathTemplate, EsicNo, LbtNo, CstNo, PtRegistrationNo,
                       Fax, ServiceTaxNo, UdyamRegNo, FssaiNo, PrinterSettingId
                FROM dbo.BusinessLocations ORDER BY SortOrder, LocationName
                """;
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                var id = reader.GetGuid(0);
                var loc = new BusinessLocation
                {
                    ShopName = reader.GetString(1),
                    DocumentPrefix = SqlUtil.Str(reader, 2),
                    DocumentStartNumber = SqlUtil.Int(reader, 3),
                    TinNo = SqlUtil.Str(reader, 4),
                    CompanyName = SqlUtil.Str(reader, 5),
                    Address1 = SqlUtil.Str(reader, 6),
                    Address2 = SqlUtil.Str(reader, 7),
                    City = SqlUtil.Str(reader, 8),
                    Phone = SqlUtil.Str(reader, 9),
                    State = SqlUtil.Str(reader, 10),
                    Country = SqlUtil.Str(reader, 11),
                    Pin = SqlUtil.Str(reader, 12),
                    Mobile = SqlUtil.Str(reader, 13),
                    Email = SqlUtil.Str(reader, 14),
                    Website = SqlUtil.Str(reader, 15),
                    LocationTinNo = SqlUtil.Str(reader, 16),
                    GstNo = SqlUtil.Str(reader, 17),
                    DefaultWarehouse = SqlUtil.Str(reader, 18),
                    TermsAndConditions = reader.IsDBNull(19) ? "" : reader.GetString(19),
                    EnableEmail = SqlUtil.Bit(reader, 20),
                    PrintSecondReceipt = SqlUtil.Bit(reader, 21),
                    AskToPrintSecondReceipt = SqlUtil.Bit(reader, 22),
                    SecondReceiptPrinter = SqlUtil.Str(reader, 23),
                    SecondReceiptFormat = SqlUtil.Str(reader, 24),
                    SecondReceiptCount = SqlUtil.Int(reader, 25),
                    MoveStockOfDeletedInvoices = SqlUtil.Bit(reader, 26),
                    DeletedInvoiceWarehouse = SqlUtil.Str(reader, 27),
                    SaveInvoiceAsFile = SqlUtil.Bit(reader, 28),
                    InvoiceReportFormat = SqlUtil.Str(reader, 29),
                    InvoiceFilePathTemplate = SqlUtil.Str(reader, 30),
                    SaveSalesReturnAsFile = SqlUtil.Bit(reader, 31),
                    SalesReturnReportFormat = SqlUtil.Str(reader, 32),
                    SalesReturnFilePathTemplate = SqlUtil.Str(reader, 33),
                    EsicNo = SqlUtil.Str(reader, 34),
                    LbtNo = SqlUtil.Str(reader, 35),
                    CstNo = SqlUtil.Str(reader, 36),
                    PtRegistrationNo = SqlUtil.Str(reader, 37),
                    Fax = SqlUtil.Str(reader, 38),
                    ServiceTaxNo = SqlUtil.Str(reader, 39),
                    UdyamRegNo = SqlUtil.Str(reader, 40),
                    FssaiNo = SqlUtil.Str(reader, 41),
                    PrinterSettingId = reader.IsDBNull(42) ? null : reader.GetGuid(42),
                };
                locations.Add(loc);
                locationIds[id] = loc;
            }
        }

        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = """
                SELECT BusinessLocationId, Name, Prefix, Login, Cash, ChequeCount, ChequeAmount, FoodCouponAmount,
                       IsInUse, IsAdjustment, IsLimitedItem, IsMaster
                FROM dbo.CashRegisters ORDER BY SortOrder, Name
                """;
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                var locId = reader.GetGuid(0);
                if (!locationIds.TryGetValue(locId, out var loc)) continue;
                loc.Registers.Add(new CashRegisterInfo
                {
                    Name = reader.GetString(1),
                    Location = loc,
                    Prefix = SqlUtil.Str(reader, 2),
                    Login = SqlUtil.Str(reader, 3),
                    Cash = SqlUtil.Dec(reader, 4),
                    ChequeCount = SqlUtil.Int(reader, 5),
                    ChequeAmount = SqlUtil.Dec(reader, 6),
                    FoodCouponAmount = SqlUtil.Dec(reader, 7),
                    IsInUse = SqlUtil.Bit(reader, 8),
                    IsAdjustment = SqlUtil.Bit(reader, 9),
                    IsLimitedItem = SqlUtil.Bit(reader, 10),
                    IsMaster = SqlUtil.Bit(reader, 11),
                });
            }
        }

        var warehouses = new List<Warehouse>();
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = """
                SELECT Name, BusinessLocationName, IsDefaultWarehouse, IsUsedForStockCorrection, IsActive, IsTransitWarehouse, CustomerCode
                FROM dbo.Warehouses ORDER BY Name
                """;
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                var locName = SqlUtil.Str(reader, 1);
                var loc = locations.FirstOrDefault(l => l.ShopName.Equals(locName, StringComparison.OrdinalIgnoreCase))
                          ?? locations.FirstOrDefault();
                if (loc is null) continue;
                warehouses.Add(new Warehouse
                {
                    Name = reader.GetString(0),
                    Location = loc,
                    IsDefault = SqlUtil.Bit(reader, 2),
                    IsUsedForStockCorrection = SqlUtil.Bit(reader, 3),
                    IsActive = SqlUtil.Bit(reader, 4),
                    IsTransit = SqlUtil.Bit(reader, 5),
                    CustomerCode = SqlUtil.Str(reader, 6),
                });
            }
        }

        return (locations, warehouses);
    }

    public async Task ReplaceAllAsync(
        IEnumerable<BusinessLocation> locations,
        IEnumerable<Warehouse> warehouses,
        CancellationToken cancellationToken = default)
    {
        var locationList = locations.ToList();
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.CashRegisters", cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.Warehouses", cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.BusinessLocations", cancellationToken).ConfigureAwait(false);

        var order = 0;
        foreach (var loc in locationList)
        {
            Guid id;
            await using (var cmd = uow.Connection.CreateCommand())
            {
                cmd.Transaction = uow.Transaction;
                cmd.CommandText = """
                    INSERT INTO dbo.BusinessLocations
                    (LocationName, DocumentPrefix, DocumentStartNumber, TinNo, CompanyName, Address1, Address2, City, Phone,
                     State, Country, Pin, Mobile, Email, Website, LocationTinNo, GstNo, DefaultWarehouse, TermsAndConditions,
                     EnableEmail, PrintSecondReceipt, AskToPrintSecondReceipt, SecondReceiptPrinter, SecondReceiptFormat,
                     SecondReceiptCount, MoveStockOfDeletedInvoices, DeletedInvoiceWarehouse, SortOrder,
                     SaveInvoiceAsFile, InvoiceReportFormat, InvoiceFilePathTemplate, SaveSalesReturnAsFile, SalesReturnReportFormat,
                     SalesReturnFilePathTemplate, EsicNo, LbtNo, CstNo, PtRegistrationNo,
                     Fax, ServiceTaxNo, UdyamRegNo, FssaiNo, PrinterSettingId)
                    OUTPUT INSERTED.Id
                    VALUES
                    (@name,@pfx,@start,@tin,@co,@a1,@a2,@city,@phone,@state,@country,@pin,@mob,@email,@web,@ltin,@gst,@dw,@terms,
                     @em,@psr,@ask,@sp,@sf,@sc,@move,@diw,@ord,
                     @f0, @f1, @f2, @f3, @f4, @f5, @f6, @f7, @f8, @f9, @f10, @f11, @f12, @f13, @f14)
                    """;
                SqlUtil.Add(cmd, "@name", loc.ShopName);
                SqlUtil.Add(cmd, "@pfx", loc.DocumentPrefix);
                SqlUtil.Add(cmd, "@start", loc.DocumentStartNumber);
                SqlUtil.Add(cmd, "@tin", loc.TinNo);
                SqlUtil.Add(cmd, "@co", loc.CompanyName);
                SqlUtil.Add(cmd, "@a1", loc.Address1);
                SqlUtil.Add(cmd, "@a2", loc.Address2);
                SqlUtil.Add(cmd, "@city", loc.City);
                SqlUtil.Add(cmd, "@phone", loc.Phone);
                SqlUtil.Add(cmd, "@state", loc.State);
                SqlUtil.Add(cmd, "@country", loc.Country);
                SqlUtil.Add(cmd, "@pin", loc.Pin);
                SqlUtil.Add(cmd, "@mob", loc.Mobile);
                SqlUtil.Add(cmd, "@email", loc.Email);
                SqlUtil.Add(cmd, "@web", loc.Website);
                SqlUtil.Add(cmd, "@ltin", loc.LocationTinNo);
                SqlUtil.Add(cmd, "@gst", loc.GstNo);
                SqlUtil.Add(cmd, "@dw", loc.DefaultWarehouse);
                SqlUtil.Add(cmd, "@terms", string.IsNullOrEmpty(loc.TermsAndConditions) ? null : loc.TermsAndConditions);
                SqlUtil.Add(cmd, "@em", loc.EnableEmail);
                SqlUtil.Add(cmd, "@psr", loc.PrintSecondReceipt);
                SqlUtil.Add(cmd, "@ask", loc.AskToPrintSecondReceipt);
                SqlUtil.Add(cmd, "@sp", loc.SecondReceiptPrinter);
                SqlUtil.Add(cmd, "@sf", loc.SecondReceiptFormat);
                SqlUtil.Add(cmd, "@sc", loc.SecondReceiptCount);
                SqlUtil.Add(cmd, "@move", loc.MoveStockOfDeletedInvoices);
                SqlUtil.Add(cmd, "@diw", loc.DeletedInvoiceWarehouse);
                SqlUtil.Add(cmd, "@ord", order++);
                SqlUtil.Add(cmd, "@f0", loc.SaveInvoiceAsFile);
                SqlUtil.Add(cmd, "@f1", loc.InvoiceReportFormat);
                SqlUtil.Add(cmd, "@f2", loc.InvoiceFilePathTemplate);
                SqlUtil.Add(cmd, "@f3", loc.SaveSalesReturnAsFile);
                SqlUtil.Add(cmd, "@f4", loc.SalesReturnReportFormat);
                SqlUtil.Add(cmd, "@f5", loc.SalesReturnFilePathTemplate);
                SqlUtil.Add(cmd, "@f6", loc.EsicNo);
                SqlUtil.Add(cmd, "@f7", loc.LbtNo);
                SqlUtil.Add(cmd, "@f8", loc.CstNo);
                SqlUtil.Add(cmd, "@f9", loc.PtRegistrationNo);
                SqlUtil.Add(cmd, "@f10", loc.Fax);
                SqlUtil.Add(cmd, "@f11", loc.ServiceTaxNo);
                SqlUtil.Add(cmd, "@f12", loc.UdyamRegNo);
                SqlUtil.Add(cmd, "@f13", loc.FssaiNo);
                SqlUtil.Add(cmd, "@f14", loc.PrinterSettingId);
                cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
                id = (Guid)(await cmd.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false))!;
            }

            var regOrder = 0;
            foreach (var reg in loc.Registers)
            {
                await using var cmd = uow.Connection.CreateCommand();
                cmd.Transaction = uow.Transaction;
                cmd.CommandText = """
                    INSERT INTO dbo.CashRegisters
                    (BusinessLocationId, Name, Prefix, Login, Cash, ChequeCount, ChequeAmount, FoodCouponAmount,
                     IsInUse, IsAdjustment, IsLimitedItem, IsMaster, SortOrder)
                    VALUES (@lid,@name,@pfx,@login,@cash,@cc,@ca,@fc,@use,@adj,@lim,@mas,@ord)
                    """;
                SqlUtil.Add(cmd, "@lid", id);
                SqlUtil.Add(cmd, "@name", reg.Name);
                SqlUtil.Add(cmd, "@pfx", reg.Prefix);
                SqlUtil.Add(cmd, "@login", reg.Login);
                SqlUtil.Add(cmd, "@cash", reg.Cash);
                SqlUtil.Add(cmd, "@cc", reg.ChequeCount);
                SqlUtil.Add(cmd, "@ca", reg.ChequeAmount);
                SqlUtil.Add(cmd, "@fc", reg.FoodCouponAmount);
                SqlUtil.Add(cmd, "@use", reg.IsInUse);
                SqlUtil.Add(cmd, "@adj", reg.IsAdjustment);
                SqlUtil.Add(cmd, "@lim", reg.IsLimitedItem);
                SqlUtil.Add(cmd, "@mas", reg.IsMaster);
                SqlUtil.Add(cmd, "@ord", regOrder++);
                cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
                await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
            }
        }

        foreach (var wh in warehouses)
        {
            await using var cmd = uow.Connection.CreateCommand();
            cmd.Transaction = uow.Transaction;
            cmd.CommandText = """
                INSERT INTO dbo.Warehouses
                (Name, BusinessLocationName, IsDefaultWarehouse, IsUsedForStockCorrection, IsActive, IsTransitWarehouse, CustomerCode)
                VALUES (@name,@loc,@def,@corr,@act,@tr,@cust)
                """;
            SqlUtil.Add(cmd, "@name", wh.Name);
            SqlUtil.Add(cmd, "@loc", wh.LocationName);
            SqlUtil.Add(cmd, "@def", wh.IsDefault);
            SqlUtil.Add(cmd, "@corr", wh.IsUsedForStockCorrection);
            SqlUtil.Add(cmd, "@act", wh.IsActive);
            SqlUtil.Add(cmd, "@tr", wh.IsTransit);
            SqlUtil.Add(cmd, "@cust", wh.CustomerCode);
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }

        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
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
