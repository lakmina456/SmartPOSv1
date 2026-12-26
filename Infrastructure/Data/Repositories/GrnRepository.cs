using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Infrastructure.Data.Repositories;

public interface IGrnRepository
{
    Task<bool> HasAnyPurchaseDataAsync(CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<Supplier> Suppliers, IReadOnlyList<Grn> Grns, IReadOnlyList<SupplierPayment> Payments,
        int NextGrn, int NextPayment)> LoadAllAsync(
        ProductCatalog catalog,
        CancellationToken cancellationToken = default);

    Task ReplaceAllAsync(
        IEnumerable<Supplier> suppliers,
        IEnumerable<Grn> grns,
        IEnumerable<SupplierPayment> payments,
        CancellationToken cancellationToken = default);

    Task UpsertSupplierAsync(Supplier supplier, CancellationToken cancellationToken = default);
    Task DeleteSupplierAsync(string supplierCode, CancellationToken cancellationToken = default);

    /// <summary>Gives every GRN, payment and purchase return of one supplier to another and deletes the first.</summary>
    Task MergeSupplierAsync(string fromCode, string intoCode, CancellationToken cancellationToken = default);

    Task UpsertGrnAsync(Grn grn, CancellationToken cancellationToken = default);
    Task DeleteGrnAsync(string grnNumber, CancellationToken cancellationToken = default);

    Task UpsertPaymentAsync(SupplierPayment payment, CancellationToken cancellationToken = default);
    Task DeletePaymentAsync(string paymentNumber, CancellationToken cancellationToken = default);

    Task SyncPurchaseSeriesAsync(string prefix, int nextGrn, int nextPayment, CancellationToken cancellationToken = default);
}

public sealed class GrnRepository(IDbConnectionFactory factory) : IGrnRepository
{
    public async Task<bool> HasAnyPurchaseDataAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await factory.CreateOpenConnectionAsync(cancellationToken).ConfigureAwait(false);
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = """
            SELECT CASE WHEN EXISTS (
                SELECT 1 FROM dbo.Suppliers
                UNION ALL SELECT 1 FROM dbo.Grns
                UNION ALL SELECT 1 FROM dbo.SupplierPayments) THEN 1 ELSE 0 END
            """;
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        return Convert.ToInt32(await cmd.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false)) == 1;
    }

    public async Task<(IReadOnlyList<Supplier> Suppliers, IReadOnlyList<Grn> Grns, IReadOnlyList<SupplierPayment> Payments,
        int NextGrn, int NextPayment)> LoadAllAsync(
        ProductCatalog catalog,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        await using var connection = await factory.CreateOpenConnectionAsync(cancellationToken).ConfigureAwait(false);

        var suppliers = new List<Supplier>();
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = """
                SELECT SupplierCode, Name, SearchCode, DisplayName, FirstName, LastName, VatNo, CstNo, TinNo, PanNo, GstNo,
                       Mobile, Telephone, Fax, Email, Website, Address1, Address2, City, State, Country, Zip,
                       PaymentTermsDays, IsActive, IsPreferred, AdvanceAmount, OpeningBalance, OtherPendingAmount
                FROM dbo.Suppliers ORDER BY SupplierCode
                """;
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                suppliers.Add(new Supplier
                {
                    Code = SqlUtil.Str(reader, 0),
                    Name = SqlUtil.Str(reader, 1),
                    SearchCode = SqlUtil.Str(reader, 2),
                    DisplayName = SqlUtil.Str(reader, 3),
                    FirstName = SqlUtil.Str(reader, 4),
                    LastName = SqlUtil.Str(reader, 5),
                    VatNo = SqlUtil.Str(reader, 6),
                    CstNo = SqlUtil.Str(reader, 7),
                    TinNo = SqlUtil.Str(reader, 8),
                    PanNo = SqlUtil.Str(reader, 9),
                    GstNo = SqlUtil.Str(reader, 10),
                    Mobile = SqlUtil.Str(reader, 11),
                    Telephone = SqlUtil.Str(reader, 12),
                    Fax = SqlUtil.Str(reader, 13),
                    Email = SqlUtil.Str(reader, 14),
                    Website = SqlUtil.Str(reader, 15),
                    Address1 = SqlUtil.Str(reader, 16),
                    Address2 = SqlUtil.Str(reader, 17),
                    City = SqlUtil.Str(reader, 18),
                    State = SqlUtil.Str(reader, 19),
                    Country = SqlUtil.Str(reader, 20),
                    Zip = SqlUtil.Str(reader, 21),
                    PaymentTermsDays = SqlUtil.Int(reader, 22),
                    IsActive = SqlUtil.Bit(reader, 23),
                    IsPreferred = SqlUtil.Bit(reader, 24),
                    AdvanceAmount = SqlUtil.Dec(reader, 25),
                    OpeningBalance = SqlUtil.Dec(reader, 26),
                    OtherPendingAmount = SqlUtil.Dec(reader, 27),
                });
            }
        }

        var byCode = suppliers.ToDictionary(s => s.Code, StringComparer.OrdinalIgnoreCase);

        var headers = new List<GrnHeader>();
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = """
                SELECT GrnNumber, GrnDate, ReceivedOn, BusinessLocationName, WarehouseName, SupplierCode,
                       SupplierInvoiceNumber, SupplierInvoiceDate, PaymentTermsDays, ReceivingEmployee, Note,
                       InvoiceDiscountAmount, AdditionalCharges, RoundOff, SupplierAdvanceUsed, IsPaymentByCash,
                       CashRegisterName, Status, PaidAmount, PaymentDiscount, ChargesSeparate, ChargesToSupplier
                FROM dbo.Grns ORDER BY GrnDate, GrnNumber
                """;
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                headers.Add(new GrnHeader(
                    SqlUtil.Str(reader, 0), reader.GetDateTime(1), reader.GetDateTime(2),
                    SqlUtil.Str(reader, 3), SqlUtil.Str(reader, 4),
                    reader.IsDBNull(5) ? null : reader.GetString(5),
                    SqlUtil.Str(reader, 6), SqlUtil.Date(reader, 7), SqlUtil.Int(reader, 8),
                    SqlUtil.Str(reader, 9), reader.IsDBNull(10) ? "" : reader.GetString(10),
                    SqlUtil.Dec(reader, 11), SqlUtil.Dec(reader, 12), SqlUtil.Dec(reader, 13),
                    SqlUtil.Dec(reader, 14), SqlUtil.Bit(reader, 15), SqlUtil.Str(reader, 16),
                    SqlUtil.Str(reader, 17), SqlUtil.Dec(reader, 18), SqlUtil.Dec(reader, 19),
                    SqlUtil.Bit(reader, 20), SqlUtil.Bit(reader, 21)));
            }
        }

        var linesByGrn = new Dictionary<string, List<GrnLineRow>>(StringComparer.OrdinalIgnoreCase);
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = """
                SELECT GrnNumber, LineIndex, ItemCode, Quantity, UnitPriceBeforeTax, ItemDiscountPercent,
                       InvoiceDiscountPercent, ChargesSharePerUnit, SalesPrice, MRP, TaxRate, TaxLabel, FreeQuantity
                FROM dbo.GrnItems ORDER BY GrnNumber, LineIndex
                """;
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                var number = reader.GetString(0);
                if (!linesByGrn.TryGetValue(number, out var list))
                    linesByGrn[number] = list = [];
                list.Add(new GrnLineRow(
                    SqlUtil.Int(reader, 1), SqlUtil.Str(reader, 2), SqlUtil.Dec(reader, 3),
                    SqlUtil.Dec(reader, 4), SqlUtil.Dec(reader, 5), SqlUtil.Dec(reader, 6),
                    SqlUtil.Dec(reader, 7), SqlUtil.Dec(reader, 8), SqlUtil.Dec(reader, 9),
                    SqlUtil.Dec(reader, 10), reader.IsDBNull(11) ? null : reader.GetString(11), SqlUtil.Dec(reader, 12)));
            }
        }

        var grns = new List<Grn>();
        foreach (var header in headers)
        {
            Supplier? supplier = null;
            if (header.SupplierCode is { Length: > 0 } code)
                byCode.TryGetValue(code, out supplier);

            var lineRows = (linesByGrn.GetValueOrDefault(header.Number) ?? [])
                .OrderBy(l => l.LineIndex).ToList();
            var lines = new List<GrnLine>();
            for (var i = 0; i < lineRows.Count; i++)
            {
                var row = lineRows[i];
                var product = catalog.FindByCode(row.ItemCode)
                              ?? new Product(row.ItemCode, row.ItemCode, row.ItemCode, "Nos", row.SalesPrice, 0, row.TaxRate, 0)
                              {
                                  Mrp = row.Mrp,
                                  LastPurchasePrice = row.UnitPriceBeforeTax,
                              };
                var line = new GrnLine(product, row.Quantity)
                {
                    TaxRate = row.TaxRate,
                    TaxLabel = row.TaxLabel,
                    UnitPriceBeforeTax = row.UnitPriceBeforeTax,
                    ItemDiscountPercent = row.ItemDiscountPercent,
                    InvoiceDiscountPercent = row.InvoiceDiscountPercent,
                    ChargesSharePerUnit = row.ChargesSharePerUnit,
                    SalesPrice = row.SalesPrice,
                    Mrp = row.Mrp,
                    FreeQuantity = row.FreeQuantity,
                    SerialNo = i + 1,
                };
                lines.Add(line);
            }

            if (!Enum.TryParse<GrnStatus>(header.Status, ignoreCase: true, out var status))
                status = GrnStatus.Saved;

            grns.Add(new Grn
            {
                Number = header.Number,
                Date = header.GrnDate,
                ReceivedOn = header.ReceivedOn,
                BusinessLocation = header.BusinessLocation,
                Warehouse = header.Warehouse,
                Supplier = supplier,
                SupplierInvoiceNumber = header.SupplierInvoiceNumber,
                SupplierInvoiceDate = header.SupplierInvoiceDate,
                PaymentTermsDays = header.PaymentTermsDays,
                ReceivingEmployee = header.ReceivingEmployee,
                Note = header.Note,
                Lines = lines,
                InvoiceDiscountAmount = header.InvoiceDiscountAmount,
                AdditionalCharges = header.AdditionalCharges,
                RoundOff = header.RoundOff,
                SupplierAdvanceUsed = header.SupplierAdvanceUsed,
                IsPaymentByCash = header.IsPaymentByCash,
                CashRegister = header.CashRegister,
                Status = status,
                PaidAmount = header.PaidAmount,
                PaymentDiscount = header.PaymentDiscount,
                ChargesSeparate = header.ChargesSeparate,
                ChargesToSupplier = header.ChargesToSupplier,
            });
        }

        var paymentHeaders = new List<PaymentHeader>();
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = """
                SELECT PaymentNumber, PaymentDate, SupplierCode, Amount, Mode, CashRegisterName, Narration,
                       AdvanceAmount, OtherPendingCleared, Creator, BusinessLocationName, ChequeNumber, BankName, AdvanceUsed
                FROM dbo.SupplierPayments ORDER BY PaymentDate, PaymentNumber
                """;
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                paymentHeaders.Add(new PaymentHeader(
                    SqlUtil.Str(reader, 0), reader.GetDateTime(1), SqlUtil.Str(reader, 2),
                    SqlUtil.Dec(reader, 3), SqlUtil.Str(reader, 4), SqlUtil.Str(reader, 5),
                    SqlUtil.Str(reader, 6), SqlUtil.Dec(reader, 7), SqlUtil.Dec(reader, 8),
                    SqlUtil.Str(reader, 9), SqlUtil.Str(reader, 10), SqlUtil.Str(reader, 11),
                    SqlUtil.Str(reader, 12), SqlUtil.Dec(reader, 13)));
            }
        }

        var allocByPayment = new Dictionary<string, List<(string Grn, decimal Amount)>>(StringComparer.OrdinalIgnoreCase);
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = """
                SELECT PaymentNumber, GrnNumber, Amount
                FROM dbo.SupplierPaymentAllocations ORDER BY PaymentNumber, GrnNumber
                """;
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                var number = reader.GetString(0);
                if (!allocByPayment.TryGetValue(number, out var list))
                    allocByPayment[number] = list = [];
                list.Add((reader.GetString(1), reader.GetDecimal(2)));
            }
        }

        var payments = new List<SupplierPayment>();
        foreach (var header in paymentHeaders)
        {
            if (!byCode.TryGetValue(header.SupplierCode, out var supplier))
            {
                supplier = new Supplier { Code = header.SupplierCode, Name = header.SupplierCode };
                byCode[header.SupplierCode] = supplier;
                suppliers.Add(supplier);
            }

            payments.Add(new SupplierPayment(
                header.Number, header.PaymentDate, supplier, header.Amount, header.Mode,
                header.CashRegister, header.Narration)
            {
                Allocations = allocByPayment.GetValueOrDefault(header.Number) ?? [],
                AdvanceAmount = header.AdvanceAmount,
                AdvanceUsed = header.AdvanceUsed,
                OtherPendingCleared = header.OtherPendingCleared,
                Creator = header.Creator,
                BusinessLocation = header.BusinessLocation,
                ChequeNumber = header.ChequeNumber,
                BankName = header.BankName,
            });
        }

        var nextGrn = await ReadSeriesAsync(connection, "Grn", cancellationToken).ConfigureAwait(false);
        var nextPay = await ReadSeriesAsync(connection, "SupplierPayment", cancellationToken).ConfigureAwait(false);
        // Databases written before the series was kept with each save hold a number that is already used.
        nextGrn = Math.Max(nextGrn, grns.Select(ParseTrailing).DefaultIfEmpty(0).Max() + 1);
        nextPay = Math.Max(nextPay, payments.Select(p => ParseTrailing(p.Number)).DefaultIfEmpty(0).Max() + 1);

        return (suppliers, grns, payments,
            (int)Math.Min(int.MaxValue, nextGrn),
            (int)Math.Min(int.MaxValue, nextPay));
    }

    public async Task ReplaceAllAsync(
        IEnumerable<Supplier> suppliers,
        IEnumerable<Grn> grns,
        IEnumerable<SupplierPayment> payments,
        CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.SupplierPaymentAllocations", cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.SupplierPayments", cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.GrnItems", cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.Grns", cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.Suppliers", cancellationToken).ConfigureAwait(false);
        foreach (var supplier in suppliers)
            await InsertSupplierAsync(uow, supplier, cancellationToken).ConfigureAwait(false);
        foreach (var grn in grns)
            await InsertGrnAsync(uow, grn, cancellationToken).ConfigureAwait(false);
        foreach (var payment in payments)
            await InsertPaymentAsync(uow, payment, cancellationToken).ConfigureAwait(false);
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task UpsertSupplierAsync(Supplier supplier, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await DeleteSupplierCoreAsync(uow, supplier.Code, cancellationToken).ConfigureAwait(false);
        await InsertSupplierAsync(uow, supplier, cancellationToken).ConfigureAwait(false);
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task DeleteSupplierAsync(string supplierCode, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await DeleteSupplierCoreAsync(uow, supplierCode, cancellationToken).ConfigureAwait(false);
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task MergeSupplierAsync(string fromCode, string intoCode, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await using (var cmd = uow.Connection.CreateCommand())
        {
            cmd.Transaction = uow.Transaction;
            cmd.CommandText = """
                UPDATE dbo.Grns SET SupplierCode = @into, ModificationDate = SYSUTCDATETIME() WHERE SupplierCode = @from;
                UPDATE dbo.SupplierPayments SET SupplierCode = @into, ModificationDate = SYSUTCDATETIME() WHERE SupplierCode = @from;
                UPDATE dbo.SupplierReturns SET SupplierCode = @into, ModificationDate = SYSUTCDATETIME() WHERE SupplierCode = @from;
                """;
            SqlUtil.Add(cmd, "@from", fromCode);
            SqlUtil.Add(cmd, "@into", intoCode);
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }
        await DeleteSupplierCoreAsync(uow, fromCode, cancellationToken).ConfigureAwait(false);
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task UpsertGrnAsync(Grn grn, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await DeleteGrnCoreAsync(uow, grn.Number, cancellationToken).ConfigureAwait(false);
        await InsertGrnAsync(uow, grn, cancellationToken).ConfigureAwait(false);
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task DeleteGrnAsync(string grnNumber, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await DeleteGrnCoreAsync(uow, grnNumber, cancellationToken).ConfigureAwait(false);
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task UpsertPaymentAsync(SupplierPayment payment, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await DeletePaymentCoreAsync(uow, payment.Number, cancellationToken).ConfigureAwait(false);
        await InsertPaymentAsync(uow, payment, cancellationToken).ConfigureAwait(false);
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task DeletePaymentAsync(string paymentNumber, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await DeletePaymentCoreAsync(uow, paymentNumber, cancellationToken).ConfigureAwait(false);
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task SyncPurchaseSeriesAsync(string prefix, int nextGrn, int nextPayment, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await DocumentNumberAllocator.SetNextAsync(uow, "Grn", prefix, nextGrn, factory.Options.CommandTimeoutSeconds, cancellationToken)
            .ConfigureAwait(false);
        await DocumentNumberAllocator.SetNextAsync(uow, "SupplierPayment", prefix, nextPayment, factory.Options.CommandTimeoutSeconds, cancellationToken)
            .ConfigureAwait(false);
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task InsertSupplierAsync(UnitOfWork uow, Supplier supplier, CancellationToken cancellationToken)
    {
        await using var cmd = uow.Connection.CreateCommand();
        cmd.Transaction = uow.Transaction;
        cmd.CommandText = """
            INSERT INTO dbo.Suppliers
            (SupplierCode, Name, SearchCode, DisplayName, FirstName, LastName, VatNo, CstNo, TinNo, PanNo, GstNo,
             Mobile, Telephone, Fax, Email, Website, Address1, Address2, City, State, Country, Zip,
             PaymentTermsDays, IsActive, IsPreferred, AdvanceAmount, OpeningBalance, OtherPendingAmount)
            VALUES
            (@code,@name,@search,@display,@first,@last,@vat,@cst,@tin,@pan,@gst,
             @mob,@tel,@fax,@email,@web,@a1,@a2,@city,@state,@country,@zip,
             @terms,@active,@pref,@adv,@open,@other)
            """;
        SqlUtil.Add(cmd, "@code", supplier.Code);
        SqlUtil.Add(cmd, "@name", supplier.Name);
        SqlUtil.Add(cmd, "@search", supplier.SearchCode);
        SqlUtil.Add(cmd, "@display", supplier.DisplayName);
        SqlUtil.Add(cmd, "@first", supplier.FirstName);
        SqlUtil.Add(cmd, "@last", supplier.LastName);
        SqlUtil.Add(cmd, "@vat", supplier.VatNo);
        SqlUtil.Add(cmd, "@cst", supplier.CstNo);
        SqlUtil.Add(cmd, "@tin", supplier.TinNo);
        SqlUtil.Add(cmd, "@pan", supplier.PanNo);
        SqlUtil.Add(cmd, "@gst", supplier.GstNo);
        SqlUtil.Add(cmd, "@mob", supplier.Mobile);
        SqlUtil.Add(cmd, "@tel", supplier.Telephone);
        SqlUtil.Add(cmd, "@fax", supplier.Fax);
        SqlUtil.Add(cmd, "@email", supplier.Email);
        SqlUtil.Add(cmd, "@web", supplier.Website);
        SqlUtil.Add(cmd, "@a1", supplier.Address1);
        SqlUtil.Add(cmd, "@a2", supplier.Address2);
        SqlUtil.Add(cmd, "@city", supplier.City);
        SqlUtil.Add(cmd, "@state", supplier.State);
        SqlUtil.Add(cmd, "@country", supplier.Country);
        SqlUtil.Add(cmd, "@zip", supplier.Zip);
        SqlUtil.Add(cmd, "@terms", supplier.PaymentTermsDays);
        SqlUtil.Add(cmd, "@active", supplier.IsActive);
        SqlUtil.Add(cmd, "@pref", supplier.IsPreferred);
        SqlUtil.Add(cmd, "@adv", supplier.AdvanceAmount);
        SqlUtil.Add(cmd, "@open", supplier.OpeningBalance);
        SqlUtil.Add(cmd, "@other", supplier.OtherPendingAmount);
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task InsertGrnAsync(UnitOfWork uow, Grn grn, CancellationToken cancellationToken)
    {
        await using (var cmd = uow.Connection.CreateCommand())
        {
            cmd.Transaction = uow.Transaction;
            cmd.CommandText = """
                INSERT INTO dbo.Grns
                (GrnNumber, GrnDate, ReceivedOn, BusinessLocationName, WarehouseName, SupplierCode,
                 SupplierInvoiceNumber, SupplierInvoiceDate, PaymentTermsDays, ReceivingEmployee, Note,
                 InvoiceDiscountAmount, AdditionalCharges, RoundOff, SupplierAdvanceUsed, IsPaymentByCash,
                 CashRegisterName, Status, PaidAmount, PaymentDiscount, ChargesSeparate, ChargesToSupplier)
                VALUES
                (@n,@d,@recv,@bl,@wh,@sc,@sinv,@sid,@terms,@emp,@note,
                 @idisc,@chg,@roff,@adv,@cash,@cr,@status,@paid,@pdisc,@csep,@csup)
                """;
            SqlUtil.Add(cmd, "@n", grn.Number);
            SqlUtil.Add(cmd, "@d", grn.Date);
            SqlUtil.Add(cmd, "@recv", grn.ReceivedOn);
            SqlUtil.Add(cmd, "@bl", grn.BusinessLocation);
            SqlUtil.Add(cmd, "@wh", grn.Warehouse);
            SqlUtil.Add(cmd, "@sc", grn.Supplier?.Code);
            SqlUtil.Add(cmd, "@sinv", grn.SupplierInvoiceNumber);
            SqlUtil.Add(cmd, "@sid", grn.SupplierInvoiceDate);
            SqlUtil.Add(cmd, "@terms", grn.PaymentTermsDays);
            SqlUtil.Add(cmd, "@emp", grn.ReceivingEmployee);
            SqlUtil.Add(cmd, "@note", string.IsNullOrEmpty(grn.Note) ? null : grn.Note);
            SqlUtil.Add(cmd, "@idisc", grn.InvoiceDiscountAmount);
            SqlUtil.Add(cmd, "@chg", grn.AdditionalCharges);
            SqlUtil.Add(cmd, "@roff", grn.RoundOff);
            SqlUtil.Add(cmd, "@adv", grn.SupplierAdvanceUsed);
            SqlUtil.Add(cmd, "@cash", grn.IsPaymentByCash);
            SqlUtil.Add(cmd, "@cr", grn.CashRegister);
            SqlUtil.Add(cmd, "@status", grn.Status.ToString());
            SqlUtil.Add(cmd, "@paid", grn.PaidAmount);
            SqlUtil.Add(cmd, "@pdisc", grn.PaymentDiscount);
            SqlUtil.Add(cmd, "@csep", grn.ChargesSeparate);
            SqlUtil.Add(cmd, "@csup", grn.ChargesToSupplier);
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }

        for (var i = 0; i < grn.Lines.Count; i++)
        {
            var line = grn.Lines[i];
            await using var cmd = uow.Connection.CreateCommand();
            cmd.Transaction = uow.Transaction;
            cmd.CommandText = """
                INSERT INTO dbo.GrnItems
                (GrnNumber, LineIndex, ItemCode, Quantity, UnitPriceBeforeTax, ItemDiscountPercent,
                 InvoiceDiscountPercent, ChargesSharePerUnit, SalesPrice, MRP, TaxRate, TaxLabel, FreeQuantity)
                VALUES
                (@n,@i,@code,@qty,@up,@idisc,@invdisc,@chg,@sp,@mrp,@tr,@tl,@free)
                """;
            SqlUtil.Add(cmd, "@n", grn.Number);
            SqlUtil.Add(cmd, "@i", i);
            SqlUtil.Add(cmd, "@code", line.Product.Code);
            SqlUtil.Add(cmd, "@qty", line.Quantity);
            SqlUtil.Add(cmd, "@up", line.UnitPriceBeforeTax);
            SqlUtil.Add(cmd, "@idisc", line.ItemDiscountPercent);
            SqlUtil.Add(cmd, "@invdisc", line.InvoiceDiscountPercent);
            SqlUtil.Add(cmd, "@chg", line.ChargesSharePerUnit);
            SqlUtil.Add(cmd, "@sp", line.SalesPrice);
            SqlUtil.Add(cmd, "@mrp", line.Mrp);
            SqlUtil.Add(cmd, "@tr", line.TaxRate);
            SqlUtil.Add(cmd, "@tl", line.TaxLabel);
            SqlUtil.Add(cmd, "@free", line.FreeQuantity);
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task InsertPaymentAsync(UnitOfWork uow, SupplierPayment payment, CancellationToken cancellationToken)
    {
        await using (var cmd = uow.Connection.CreateCommand())
        {
            cmd.Transaction = uow.Transaction;
            cmd.CommandText = """
                INSERT INTO dbo.SupplierPayments
                (PaymentNumber, PaymentDate, SupplierCode, Amount, Mode, CashRegisterName, Narration,
                 AdvanceAmount, OtherPendingCleared, Creator, BusinessLocationName, ChequeNumber, BankName, AdvanceUsed)
                VALUES
                (@n,@d,@sc,@amt,@mode,@cr,@nar,@adv,@other,@creator,@bl,@chq,@bank,@used)
                """;
            SqlUtil.Add(cmd, "@n", payment.Number);
            SqlUtil.Add(cmd, "@d", payment.Date);
            SqlUtil.Add(cmd, "@sc", payment.Supplier.Code);
            SqlUtil.Add(cmd, "@amt", payment.Amount);
            SqlUtil.Add(cmd, "@mode", payment.Mode);
            SqlUtil.Add(cmd, "@cr", payment.CashRegister);
            SqlUtil.Add(cmd, "@nar", payment.Narration);
            SqlUtil.Add(cmd, "@adv", payment.AdvanceAmount);
            SqlUtil.Add(cmd, "@other", payment.OtherPendingCleared);
            SqlUtil.Add(cmd, "@creator", payment.Creator);
            SqlUtil.Add(cmd, "@bl", payment.BusinessLocation);
            SqlUtil.Add(cmd, "@chq", payment.ChequeNumber);
            SqlUtil.Add(cmd, "@bank", payment.BankName);
            SqlUtil.Add(cmd, "@used", payment.AdvanceUsed);
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }

        foreach (var (grnNumber, amount) in payment.Allocations)
        {
            await using var cmd = uow.Connection.CreateCommand();
            cmd.Transaction = uow.Transaction;
            cmd.CommandText = """
                INSERT INTO dbo.SupplierPaymentAllocations (PaymentNumber, GrnNumber, Amount)
                VALUES (@p, @g, @a)
                """;
            SqlUtil.Add(cmd, "@p", payment.Number);
            SqlUtil.Add(cmd, "@g", grnNumber);
            SqlUtil.Add(cmd, "@a", amount);
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task DeleteSupplierCoreAsync(UnitOfWork uow, string supplierCode, CancellationToken cancellationToken)
    {
        await using var cmd = uow.Connection.CreateCommand();
        cmd.Transaction = uow.Transaction;
        cmd.CommandText = "DELETE FROM dbo.Suppliers WHERE SupplierCode = @c";
        SqlUtil.Add(cmd, "@c", supplierCode);
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task DeleteGrnCoreAsync(UnitOfWork uow, string grnNumber, CancellationToken cancellationToken)
    {
        await using var cmd = uow.Connection.CreateCommand();
        cmd.Transaction = uow.Transaction;
        cmd.CommandText = """
            DELETE FROM dbo.GrnItems WHERE GrnNumber = @n;
            DELETE FROM dbo.Grns WHERE GrnNumber = @n;
            """;
        SqlUtil.Add(cmd, "@n", grnNumber);
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task DeletePaymentCoreAsync(UnitOfWork uow, string paymentNumber, CancellationToken cancellationToken)
    {
        await using var cmd = uow.Connection.CreateCommand();
        cmd.Transaction = uow.Transaction;
        cmd.CommandText = """
            DELETE FROM dbo.SupplierPaymentAllocations WHERE PaymentNumber = @n;
            DELETE FROM dbo.SupplierPayments WHERE PaymentNumber = @n;
            """;
        SqlUtil.Add(cmd, "@n", paymentNumber);
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private static async Task<long> ReadSeriesAsync(
        Microsoft.Data.SqlClient.SqlConnection connection, string series, CancellationToken cancellationToken)
    {
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT MAX(NextValue) FROM dbo.DocumentNumberSeries WHERE Series = @s";
        SqlUtil.Add(cmd, "@s", series);
        cmd.CommandTimeout = 60;
        var value = await cmd.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false);
        return value is null or DBNull ? 0 : Convert.ToInt64(value);
    }

    private async Task ExecAsync(UnitOfWork uow, string sql, CancellationToken cancellationToken)
    {
        await using var cmd = uow.Connection.CreateCommand();
        cmd.Transaction = uow.Transaction;
        cmd.CommandText = sql;
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private static int ParseTrailing(Grn grn) => ParseTrailing(grn.Number);

    private static int ParseTrailing(string number)
    {
        var digits = new string(number.Reverse().TakeWhile(char.IsDigit).Reverse().ToArray());
        return int.TryParse(digits, out var n) ? n : 0;
    }

    private sealed record GrnHeader(
        string Number, DateTime GrnDate, DateTime ReceivedOn, string BusinessLocation, string Warehouse,
        string? SupplierCode, string SupplierInvoiceNumber, DateTime? SupplierInvoiceDate, int PaymentTermsDays,
        string ReceivingEmployee, string Note, decimal InvoiceDiscountAmount, decimal AdditionalCharges,
        decimal RoundOff, decimal SupplierAdvanceUsed, bool IsPaymentByCash, string CashRegister, string Status,
        decimal PaidAmount, decimal PaymentDiscount, bool ChargesSeparate, bool ChargesToSupplier);

    private sealed record GrnLineRow(
        int LineIndex, string ItemCode, decimal Quantity, decimal UnitPriceBeforeTax, decimal ItemDiscountPercent,
        decimal InvoiceDiscountPercent, decimal ChargesSharePerUnit, decimal SalesPrice, decimal Mrp, decimal TaxRate,
        string? TaxLabel, decimal FreeQuantity);

    private sealed record PaymentHeader(
        string Number, DateTime PaymentDate, string SupplierCode, decimal Amount, string Mode, string CashRegister,
        string Narration, decimal AdvanceAmount, decimal OtherPendingCleared, string Creator, string BusinessLocation,
        string ChequeNumber, string BankName, decimal AdvanceUsed);
}
