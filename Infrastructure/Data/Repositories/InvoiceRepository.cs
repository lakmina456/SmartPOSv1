using System.Text.Json;
using Microsoft.Data.SqlClient;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Infrastructure.Data.Repositories;

public interface IInvoiceRepository
{
    Task<bool> HasAnyDocumentsAsync(CancellationToken cancellationToken = default);
    Task<SalesDocumentSnapshot> LoadAllAsync(ProductCatalog catalog, CancellationToken cancellationToken = default);
    Task ReplaceAllAsync(
        IEnumerable<SavedInvoice> invoices,
        IEnumerable<SavedEstimate> estimates,
        IEnumerable<HeldInvoice> held,
        CancellationToken cancellationToken = default);
    Task UpsertSalesInvoiceAsync(SavedInvoice invoice, CancellationToken cancellationToken = default);
    Task UpsertEstimateAsync(SavedEstimate estimate, CancellationToken cancellationToken = default);
    Task UpsertHeldAsync(HeldInvoice held, CancellationToken cancellationToken = default);
    Task<string?> LoadOpenBillAsync(string computer, CancellationToken cancellationToken = default);
    Task SaveOpenBillAsync(string computer, string? json, CancellationToken cancellationToken = default);
    Task DeleteDocumentAsync(string invoiceNumber, CancellationToken cancellationToken = default);
    Task RenumberAsync(IReadOnlyList<(string Old, string New)> changes, bool restartSeries, CancellationToken cancellationToken = default);
    Task SyncDocumentSeriesAsync(string prefix, int nextInvoice, int nextEstimate, CancellationToken cancellationToken = default);
    Task ResetInvoiceSeriesAsync(int next, CancellationToken cancellationToken = default);
}

public sealed record SalesDocumentSnapshot(
    IReadOnlyList<SavedInvoice> Invoices,
    IReadOnlyList<SavedEstimate> Estimates,
    IReadOnlyList<HeldInvoice> Held,
    int NextInvoiceNumber,
    int NextEstimateNumber);

public sealed class InvoiceRepository(IDbConnectionFactory factory) : IInvoiceRepository
{
    public async Task<bool> HasAnyDocumentsAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await factory.CreateOpenConnectionAsync(cancellationToken).ConfigureAwait(false);
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT CASE WHEN EXISTS (SELECT 1 FROM dbo.SalesInvoices) THEN 1 ELSE 0 END";
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        return Convert.ToInt32(await cmd.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false)) == 1;
    }

    public async Task<SalesDocumentSnapshot> LoadAllAsync(ProductCatalog catalog, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        await using var connection = await factory.CreateOpenConnectionAsync(cancellationToken).ConfigureAwait(false);

        var headers = new List<HeaderRow>();
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = """
                SELECT InvoiceNumber, DocumentType, SavedAt, CustomerCode, CustomerName, CashRegisterName, BusinessLocationName,
                       SalesExecutive, CreatorName, PaymentMode, InvoiceDiscount, SpotDiscountPercent, SpotDiscountAmount, SpotDiscountReason,
                       Total, TaxTotal, QuantityTotal, RoundOff, TenderedAmount, ChangeDue, Note, IsCanceled, CanceledAt, IsDelivered, HoldNote,
                       Freight, Packing, AdditionalTaxName, AdditionalTax, SalesCommission, ReferenceNumber
                FROM dbo.SalesInvoices ORDER BY SavedAt, InvoiceNumber
                """;
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                headers.Add(new HeaderRow(
                    SqlUtil.Str(reader, 0), SqlUtil.Str(reader, 1), reader.GetDateTime(2),
                    reader.IsDBNull(3) ? null : reader.GetString(3), SqlUtil.Str(reader, 4),
                    SqlUtil.Str(reader, 5), SqlUtil.Str(reader, 6), SqlUtil.Str(reader, 7), SqlUtil.Str(reader, 8),
                    SqlUtil.Str(reader, 9), SqlUtil.Dec(reader, 10),
                    reader.IsDBNull(11) ? null : reader.GetDecimal(11),
                    reader.IsDBNull(12) ? null : reader.GetDecimal(12),
                    SqlUtil.Str(reader, 13),
                    SqlUtil.Dec(reader, 14), SqlUtil.Dec(reader, 15), SqlUtil.Dec(reader, 16), SqlUtil.Dec(reader, 17),
                    SqlUtil.Dec(reader, 18), SqlUtil.Dec(reader, 19),
                    reader.IsDBNull(20) ? "" : reader.GetString(20),
                    SqlUtil.Bit(reader, 21), SqlUtil.Date(reader, 22), SqlUtil.Bit(reader, 23), SqlUtil.Str(reader, 24),
                    new SalesCharges(SqlUtil.Dec(reader, 25), SqlUtil.Dec(reader, 26), SqlUtil.Str(reader, 27), SqlUtil.Dec(reader, 28)), SqlUtil.Dec(reader, 29),
                    reader.IsDBNull(30) ? null : reader.GetString(30)));
            }
        }

        var linesByInvoice = new Dictionary<string, List<LineRow>>(StringComparer.OrdinalIgnoreCase);
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = """
                SELECT InvoiceNumber, LineIndex, ItemCode, ItemName, Barcode, MeasuringUnit, Quantity, UnitPrice, MRP,
                       CatalogPrice, Discount, TaxRate, TaxRateOverride, BatchNumber, ExpiryDate, ReturnedQuantity,
                       Denominations, DiscountNote, TaxName, ItemNote, LabelNumbers, SalesExecutive, SalesCommission, OfferDiscount, OfferName
                FROM dbo.InvoiceItems ORDER BY InvoiceNumber, LineIndex
                """;
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                var number = reader.GetString(0);
                if (!linesByInvoice.TryGetValue(number, out var list))
                    linesByInvoice[number] = list = [];
                list.Add(new LineRow(
                    SqlUtil.Int(reader, 1), SqlUtil.Str(reader, 2), SqlUtil.Str(reader, 3), SqlUtil.Str(reader, 4),
                    SqlUtil.Str(reader, 5), SqlUtil.Dec(reader, 6), SqlUtil.Dec(reader, 7), SqlUtil.Dec(reader, 8),
                    SqlUtil.Dec(reader, 9), SqlUtil.Dec(reader, 10), SqlUtil.Dec(reader, 11),
                    reader.IsDBNull(12) ? null : reader.GetDecimal(12),
                    SqlUtil.Str(reader, 13), SqlUtil.Date(reader, 14), SqlUtil.Dec(reader, 15), SqlUtil.Str(reader, 16), SqlUtil.Str(reader, 17), SqlUtil.Str(reader, 18),
                    SqlUtil.Str(reader, 19), SqlUtil.Str(reader, 20), SqlUtil.Str(reader, 21), SqlUtil.Dec(reader, 22), SqlUtil.Dec(reader, 23), SqlUtil.Str(reader, 24)));
            }
        }

        var paymentsByInvoice = new Dictionary<string, List<PaymentRow>>(StringComparer.OrdinalIgnoreCase);
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = """
                SELECT InvoiceNumber, PaymentIndex, PaidAt, Amount, Mode, BankName, ChequeNumber, GiftCardNumber,
                       Narration, CardHolderName, ApprovalNumber, ReceiptNumber, InRegister, CommissionAmount, CommissionCollected, FinanceAgency, Terminal, CouponName
                FROM dbo.InvoicePayments ORDER BY InvoiceNumber, PaymentIndex
                """;
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                var number = reader.GetString(0);
                if (!paymentsByInvoice.TryGetValue(number, out var list))
                    paymentsByInvoice[number] = list = [];
                list.Add(new PaymentRow(
                    SqlUtil.Int(reader, 1), reader.GetDateTime(2), SqlUtil.Dec(reader, 3), SqlUtil.Str(reader, 4),
                    SqlUtil.Str(reader, 5), SqlUtil.Str(reader, 6), SqlUtil.Str(reader, 7), SqlUtil.Str(reader, 8),
                    SqlUtil.Str(reader, 9), SqlUtil.Str(reader, 10), SqlUtil.Str(reader, 11), SqlUtil.Bit(reader, 12),
                    SqlUtil.Dec(reader, 13), SqlUtil.Bit(reader, 14), SqlUtil.Str(reader, 15),
                    SqlUtil.Str(reader, 16), SqlUtil.Str(reader, 17)));
            }
        }

        var invoices = new List<SavedInvoice>();
        var estimates = new List<SavedEstimate>();
        var held = new List<HeldInvoice>();

        foreach (var header in headers)
        {
            var lineRows = linesByInvoice.GetValueOrDefault(header.Number) ?? [];
            var lines = lineRows.OrderBy(l => l.LineIndex).Select(l => ToLine(catalog, l)).ToList();
            if (header.DocumentType.Equals("Held", StringComparison.OrdinalIgnoreCase))
            {
                SpotDiscount? spot = null;
                if (header.SpotPercent is not null || header.SpotAmount is not null)
                    spot = new SpotDiscount(header.SpotPercent, header.SpotAmount ?? 0, header.SpotReason);
                held.Add(new HeldInvoice(lines, header.CustomerName, header.SalesExecutive, header.CashRegister, spot,
                    header.Number, header.SavedAt, header.HoldNote));
                continue;
            }

            if (header.DocumentType.Equals("Estimate", StringComparison.OrdinalIgnoreCase))
            {
                estimates.Add(new SavedEstimate(header.Number, header.SavedAt, lines, header.InvoiceDiscount,
                    header.CustomerName, header.CashRegister, header.BusinessLocation, header.SalesExecutive, header.Note)
                {
                    HoldNote = header.HoldNote,
                });
                continue;
            }

            var invoice = new SavedInvoice(header.Number, header.SavedAt, lines, header.InvoiceDiscount,
                header.CustomerName, header.CashRegister, header.PaymentMode)
            {
                BusinessLocation = header.BusinessLocation,
                SalesExecutive = header.SalesExecutive,
                CreatorName = header.CreatorName,
                Note = header.Note,
                HoldNote = header.HoldNote,
            };
            invoice.ApplyCharges(header.Charges);
            if (header.RoundOff != 0) invoice.ApplyRoundOff(header.RoundOff);
            invoice.TenderedAmount = header.TenderedAmount;
            invoice.SalesCommission = header.SalesCommission;
            invoice.KeptNumber = header.ReferenceNumber;
            invoice.ChangeDue = header.ChangeDue;
            if (!header.IsDelivered) invoice.SetDelivered(false);
            if (paymentsByInvoice.TryGetValue(header.Number, out var pays))
            {
                foreach (var p in pays.OrderBy(x => x.PaymentIndex))
                {
                    invoice.AddPayment(new InvoicePayment(p.PaidAt, p.Amount, p.Mode)
                    {
                        BankName = p.BankName,
                        ChequeNumber = p.ChequeNumber,
                        GiftCardNumber = p.GiftCardNumber,
                        Narration = p.Narration,
                        CardHolderName = p.CardHolderName,
                        ApprovalNumber = p.ApprovalNumber,
                        ReceiptNumber = p.ReceiptNumber,
                        InRegister = p.InRegister,
                        CommissionAmount = p.CommissionAmount,
                        CommissionCollected = p.CommissionCollected,
                        FinanceAgency = p.FinanceAgency,
                        Terminal = p.Terminal,
                        CouponName = p.CouponName,
                    });
                }
            }
            // Payments before cancel: AddPayment refuses canceled invoices.
            if (header.IsCanceled) invoice.Cancel(header.CanceledAt);
            invoice.RestoreReturnedQuantities(lineRows.OrderBy(l => l.LineIndex).Select(l => l.ReturnedQuantity).ToList());
            invoices.Add(invoice);
        }

        var nextInvoice = await ReadSeriesAsync(connection, "SalesInvoice", cancellationToken).ConfigureAwait(false);
        var nextEstimate = await ReadSeriesAsync(connection, "Estimate", cancellationToken).ConfigureAwait(false);
        // Never at or below a number in use under the invoice prefix (Code Format; numbers of an earlier prefix do not count).
        string letters;
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = "SELECT SettingValue FROM dbo.ConfigSettings WHERE SettingName = N'code.prefix.invoice'";
            letters = await cmd.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false) as string ?? "I";
        }
        var ours = invoices.Where(i => i.Number.TrimEnd("0123456789".ToCharArray()).EndsWith("-" + letters, StringComparison.OrdinalIgnoreCase));
        nextInvoice = Math.Max(nextInvoice, ours.Select(ParseTrailingNumber).DefaultIfEmpty(0).Max() + 1);
        nextEstimate = Math.Max(nextEstimate, estimates.Select(e => ParseTrailingNumber(e.Number)).DefaultIfEmpty(0).Max() + 1);

        return new SalesDocumentSnapshot(invoices, estimates, held, (int)Math.Min(int.MaxValue, nextInvoice),
            (int)Math.Min(int.MaxValue, nextEstimate));
    }

    public async Task ReplaceAllAsync(
        IEnumerable<SavedInvoice> invoices,
        IEnumerable<SavedEstimate> estimates,
        IEnumerable<HeldInvoice> held,
        CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.InvoicePayments", cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.InvoiceItems", cancellationToken).ConfigureAwait(false);
        await ExecAsync(uow, "DELETE FROM dbo.SalesInvoices", cancellationToken).ConfigureAwait(false);

        foreach (var invoice in invoices)
            await InsertSalesAsync(uow, invoice, cancellationToken).ConfigureAwait(false);
        foreach (var estimate in estimates)
            await InsertEstimateAsync(uow, estimate, cancellationToken).ConfigureAwait(false);
        foreach (var h in held)
            await InsertHeldAsync(uow, h, cancellationToken).ConfigureAwait(false);

        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task UpsertSalesInvoiceAsync(SavedInvoice invoice, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await DeleteDocumentCoreAsync(uow, invoice.Number, cancellationToken).ConfigureAwait(false);
        await InsertSalesAsync(uow, invoice, cancellationToken).ConfigureAwait(false);
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task UpsertEstimateAsync(SavedEstimate estimate, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await DeleteDocumentCoreAsync(uow, estimate.Number, cancellationToken).ConfigureAwait(false);
        await InsertEstimateAsync(uow, estimate, cancellationToken).ConfigureAwait(false);
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task UpsertHeldAsync(HeldInvoice held, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await DeleteDocumentCoreAsync(uow, held.HoldKey, cancellationToken).ConfigureAwait(false);
        await InsertHeldAsync(uow, held, cancellationToken).ConfigureAwait(false);
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task DeleteDocumentAsync(string invoiceNumber, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await DeleteDocumentCoreAsync(uow, invoiceNumber, cancellationToken).ConfigureAwait(false);
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task SyncDocumentSeriesAsync(string prefix, int nextInvoice, int nextEstimate, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await DocumentNumberAllocator.SetNextAsync(uow, "SalesInvoice", prefix, nextInvoice, factory.Options.CommandTimeoutSeconds, cancellationToken)
            .ConfigureAwait(false);
        await DocumentNumberAllocator.SetNextAsync(uow, "Estimate", prefix, nextEstimate, factory.Options.CommandTimeoutSeconds, cancellationToken)
            .ConfigureAwait(false);
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Starts the invoice series again (a new Document Prefix), in every location's row.</summary>
    public async Task ResetInvoiceSeriesAsync(int next, CancellationToken cancellationToken = default)
    {
        await using var connection = await factory.CreateOpenConnectionAsync(cancellationToken).ConfigureAwait(false);
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = "UPDATE dbo.DocumentNumberSeries SET NextValue = @n, ModificationDate = SYSUTCDATETIME() WHERE Series = N'SalesInvoice'";
        SqlUtil.Add(cmd, "@n", next);
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task InsertSalesAsync(UnitOfWork uow, SavedInvoice invoice, CancellationToken cancellationToken)
    {
        await InsertHeaderAsync(uow, invoice.Number, "Sales", invoice.SavedAt, invoice.CustomerInfo?.Code, invoice.Customer,
            invoice.CashRegister, invoice.BusinessLocation, invoice.SalesExecutive, invoice.CreatorName, invoice.PaymentMode,
            invoice.InvoiceDiscount, null, null, "", invoice.Total, invoice.TaxTotal, invoice.QuantityTotal, invoice.RoundOff,
            invoice.TenderedAmount, invoice.ChangeDue, invoice.Note, invoice.IsCanceled, invoice.CanceledAt, invoice.IsDelivered,
            invoice.HoldNote, cancellationToken).ConfigureAwait(false);
        if (invoice.Charges != SalesCharges.None || invoice.SalesCommission != 0) await SaveChargesAsync(uow, invoice, cancellationToken).ConfigureAwait(false);
        if (invoice.KeptNumber is { } kept) await SaveKeptNumberAsync(uow, invoice.Number, kept, cancellationToken).ConfigureAwait(false);

        for (var i = 0; i < invoice.Lines.Count; i++)
            await InsertLineAsync(uow, invoice.Number, i, invoice.Lines[i], invoice.ReturnedQuantity(i), cancellationToken)
                .ConfigureAwait(false);

        for (var i = 0; i < invoice.Payments.Count; i++)
            await InsertPaymentAsync(uow, invoice.Number, i, invoice.Payments[i], cancellationToken).ConfigureAwait(false);
    }

    private async Task InsertEstimateAsync(UnitOfWork uow, SavedEstimate estimate, CancellationToken cancellationToken)
    {
        await InsertHeaderAsync(uow, estimate.Number, "Estimate", estimate.SavedAt, estimate.CustomerInfo?.Code, estimate.Customer,
            estimate.CashRegister, estimate.BusinessLocation, estimate.SalesExecutive, "Admin", "",
            estimate.InvoiceDiscount, null, null, "", estimate.Total, estimate.TaxTotal, estimate.QuantityTotal, 0,
            0, 0, estimate.Note, false, null, true, estimate.HoldNote, cancellationToken).ConfigureAwait(false);
        for (var i = 0; i < estimate.Lines.Count; i++)
            await InsertLineAsync(uow, estimate.Number, i, estimate.Lines[i], 0, cancellationToken).ConfigureAwait(false);
    }

    private async Task InsertHeldAsync(UnitOfWork uow, HeldInvoice held, CancellationToken cancellationToken)
    {
        var linesTotal = held.Lines.Sum(l => l.LineTotal);
        var discount = held.InvoiceDiscount?.AmountFor(linesTotal) ?? 0;
        await InsertHeaderAsync(uow, held.HoldKey, "Held", held.HeldAt, null, held.Customer,
            held.CashRegister, "", held.SalesExecutive, "Admin", "",
            discount, held.InvoiceDiscount?.Percent, held.InvoiceDiscount?.Amount, held.InvoiceDiscount?.Reason ?? "",
            held.Total, 0, held.QuantityTotal, 0, 0, 0, "", false, null, true, held.HoldNote, cancellationToken).ConfigureAwait(false);
        for (var i = 0; i < held.Lines.Count; i++)
            await InsertLineAsync(uow, held.HoldKey, i, held.Lines[i], 0, cancellationToken).ConfigureAwait(false);
    }

    private async Task InsertHeaderAsync(
        UnitOfWork uow, string number, string documentType, DateTime savedAt, string? customerCode, string customerName,
        string cashRegister, string businessLocation, string salesExecutive, string creator, string paymentMode,
        decimal invoiceDiscount, decimal? spotPercent, decimal? spotAmount, string spotReason,
        decimal total, decimal taxTotal, decimal quantityTotal, decimal roundOff, decimal tendered, decimal changeDue,
        string note, bool isCanceled, DateTime? canceledAt, bool isDelivered, string holdNote, CancellationToken cancellationToken)
    {
        await using var cmd = uow.Connection.CreateCommand();
        cmd.Transaction = uow.Transaction;
        cmd.CommandText = """
            INSERT INTO dbo.SalesInvoices
            (InvoiceNumber, DocumentType, SavedAt, CustomerCode, CustomerName, CashRegisterName, BusinessLocationName,
             SalesExecutive, CreatorName, PaymentMode, InvoiceDiscount, SpotDiscountPercent, SpotDiscountAmount, SpotDiscountReason,
             Total, TaxTotal, QuantityTotal, RoundOff, TenderedAmount, ChangeDue, Note, IsCanceled, CanceledAt, IsDelivered, HoldNote)
            VALUES
            (@n,@t,@at,@cc,@cn,@cr,@bl,@se,@crtr,@pm,@id,@sp,@sa,@sr,@tot,@tax,@qty,@ro,@tend,@chg,@note,@can,@cat,@del,@hold)
            """;
        SqlUtil.Add(cmd, "@n", number);
        SqlUtil.Add(cmd, "@t", documentType);
        SqlUtil.Add(cmd, "@at", savedAt);
        SqlUtil.Add(cmd, "@cc", customerCode);
        SqlUtil.Add(cmd, "@cn", customerName);
        SqlUtil.Add(cmd, "@cr", cashRegister);
        SqlUtil.Add(cmd, "@bl", businessLocation);
        SqlUtil.Add(cmd, "@se", salesExecutive);
        SqlUtil.Add(cmd, "@crtr", creator);
        SqlUtil.Add(cmd, "@pm", paymentMode);
        SqlUtil.Add(cmd, "@id", invoiceDiscount);
        SqlUtil.Add(cmd, "@sp", spotPercent);
        SqlUtil.Add(cmd, "@sa", spotAmount);
        SqlUtil.Add(cmd, "@sr", spotReason);
        SqlUtil.Add(cmd, "@tot", total);
        SqlUtil.Add(cmd, "@tax", taxTotal);
        SqlUtil.Add(cmd, "@qty", quantityTotal);
        SqlUtil.Add(cmd, "@ro", roundOff);
        SqlUtil.Add(cmd, "@tend", tendered);
        SqlUtil.Add(cmd, "@chg", changeDue);
        SqlUtil.Add(cmd, "@note", string.IsNullOrEmpty(note) ? null : note);
        SqlUtil.Add(cmd, "@can", isCanceled);
        SqlUtil.Add(cmd, "@cat", canceledAt);
        SqlUtil.Add(cmd, "@del", isDelivered);
        SqlUtil.Add(cmd, "@hold", holdNote);
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task InsertLineAsync(UnitOfWork uow, string invoiceNumber, int index, InvoiceLine line, decimal returned,
        CancellationToken cancellationToken)
    {
        await using var cmd = uow.Connection.CreateCommand();
        cmd.Transaction = uow.Transaction;
        cmd.CommandText = """
            INSERT INTO dbo.InvoiceItems
            (InvoiceNumber, LineIndex, ItemCode, ItemName, Barcode, MeasuringUnit, Quantity, UnitPrice, MRP, CatalogPrice,
             Discount, TaxRate, TaxRateOverride, BatchNumber, ExpiryDate, ReturnedQuantity, Denominations, DiscountNote, TaxName, ItemNote, LabelNumbers, SalesExecutive, SalesCommission, OfferDiscount, OfferName)
            VALUES
            (@n,@i,@code,@name,@bc,@u,@qty,@up,@mrp,@cp,@d,@tr,@tro,@batch,@exp,@ret,@den,@note,@taxName,@itemNote,@labels,@se,@sc,@od,@on)
            """;
        SqlUtil.Add(cmd, "@n", invoiceNumber);
        SqlUtil.Add(cmd, "@i", index);
        SqlUtil.Add(cmd, "@code", line.Product.Code);
        SqlUtil.Add(cmd, "@name", line.Product.Name);
        SqlUtil.Add(cmd, "@bc", line.Product.Barcode);
        SqlUtil.Add(cmd, "@u", line.Product.Unit);
        SqlUtil.Add(cmd, "@qty", line.Quantity);
        SqlUtil.Add(cmd, "@up", line.UnitPrice);
        SqlUtil.Add(cmd, "@mrp", line.Mrp);
        SqlUtil.Add(cmd, "@cp", line.CatalogPrice);
        SqlUtil.Add(cmd, "@d", line.Discount);
        SqlUtil.Add(cmd, "@tr", line.Product.TaxRate);
        SqlUtil.Add(cmd, "@tro", line.TaxRateOverride);
        SqlUtil.Add(cmd, "@batch", line.BatchNo);
        SqlUtil.Add(cmd, "@exp", line.ExpiryDate);
        SqlUtil.Add(cmd, "@ret", returned);
        SqlUtil.Add(cmd, "@den", line.Denominations);
        SqlUtil.Add(cmd, "@note", line.DiscountNote);
        SqlUtil.Add(cmd, "@taxName", line.TaxNameOverride ?? "");
        SqlUtil.Add(cmd, "@itemNote", line.Note);
        SqlUtil.Add(cmd, "@labels", line.Labels);
        SqlUtil.Add(cmd, "@se", line.SalesExecutive);
        SqlUtil.Add(cmd, "@sc", line.SalesCommission);
        SqlUtil.Add(cmd, "@od", line.OfferDiscount);
        SqlUtil.Add(cmd, "@on", line.OfferName);
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task InsertPaymentAsync(UnitOfWork uow, string invoiceNumber, int index, InvoicePayment payment,
        CancellationToken cancellationToken)
    {
        await using var cmd = uow.Connection.CreateCommand();
        cmd.Transaction = uow.Transaction;
        cmd.CommandText = """
            INSERT INTO dbo.InvoicePayments
            (InvoiceNumber, PaymentIndex, PaidAt, Amount, Mode, BankName, ChequeNumber, GiftCardNumber, Narration,
             CardHolderName, ApprovalNumber, ReceiptNumber, InRegister, CommissionAmount, CommissionCollected, FinanceAgency, Terminal, CouponName)
            VALUES
            (@n,@i,@at,@amt,@mode,@bank,@chq,@gc,@nar,@card,@appr,@rcpt,@reg,@com,@comc,@fa,@term,@coup)
            """;
        SqlUtil.Add(cmd, "@n", invoiceNumber);
        SqlUtil.Add(cmd, "@i", index);
        SqlUtil.Add(cmd, "@at", payment.Date);
        SqlUtil.Add(cmd, "@amt", payment.Amount);
        SqlUtil.Add(cmd, "@mode", payment.Mode);
        SqlUtil.Add(cmd, "@bank", payment.BankName);
        SqlUtil.Add(cmd, "@chq", payment.ChequeNumber);
        SqlUtil.Add(cmd, "@gc", payment.GiftCardNumber);
        SqlUtil.Add(cmd, "@nar", payment.Narration);
        SqlUtil.Add(cmd, "@card", payment.CardHolderName);
        SqlUtil.Add(cmd, "@appr", payment.ApprovalNumber);
        SqlUtil.Add(cmd, "@rcpt", payment.ReceiptNumber);
        SqlUtil.Add(cmd, "@reg", payment.InRegister);
        SqlUtil.Add(cmd, "@com", payment.CommissionAmount);
        SqlUtil.Add(cmd, "@comc", payment.CommissionCollected);
        SqlUtil.Add(cmd, "@fa", payment.FinanceAgency);
        SqlUtil.Add(cmd, "@term", payment.Terminal);
        SqlUtil.Add(cmd, "@coup", payment.CouponName);
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task DeleteDocumentCoreAsync(UnitOfWork uow, string invoiceNumber, CancellationToken cancellationToken)
    {
        await using var cmd = uow.Connection.CreateCommand();
        cmd.Transaction = uow.Transaction;
        cmd.CommandText = """
            DELETE FROM dbo.InvoicePayments WHERE InvoiceNumber = @n;
            DELETE FROM dbo.InvoiceItems WHERE InvoiceNumber = @n;
            DELETE FROM dbo.SalesInvoices WHERE InvoiceNumber = @n;
            """;
        SqlUtil.Add(cmd, "@n", invoiceNumber);
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <summary>The unsaved bill as stored: its lines have the columns of a saved line.</summary>
    private sealed record StoredBill(List<LineRow> Lines, string Customer, string CustomerCode, string SalesExecutive,
        SpotDiscount? InvoiceDiscount, string? Coupon, string HoldNote, int RemovedItems, string? Number, DateTime? Date, string? Editing, string? Booking, bool BookingEdit);

    public static string WriteOpenBill(OpenBill bill) => JsonSerializer.Serialize(new StoredBill(
        bill.Lines.Select((l, i) => new LineRow(i, l.Product.Code, l.Product.Name, l.Product.Barcode, l.Product.Unit, l.Quantity,
            l.UnitPrice, l.Mrp, l.CatalogPrice, l.Discount, l.TaxRate, l.TaxRateOverride, l.BatchNo, l.ExpiryDate, 0, l.Denominations, l.DiscountNote, l.TaxNameOverride, l.Note, l.Labels, l.SalesExecutive, l.SalesCommission, l.OfferDiscount, l.OfferName)).ToList(),
        bill.Customer, bill.CustomerCode, bill.SalesExecutive, bill.InvoiceDiscount, bill.Coupon, bill.HoldNote, bill.RemovedItems,
        bill.Number, bill.Date, bill.Editing, bill.Booking, bill.BookingEdit));

    public static OpenBill ReadOpenBill(ProductCatalog catalog, string json)
    {
        var stored = JsonSerializer.Deserialize<StoredBill>(json)!;
        return new OpenBill(stored.Lines.Select(l => ToLine(catalog, l)).ToList(), stored.Customer, stored.CustomerCode,
            stored.SalesExecutive, stored.InvoiceDiscount, stored.Coupon, stored.HoldNote, stored.RemovedItems, stored.Number, stored.Date, stored.Editing,
            stored.Booking, stored.BookingEdit);
    }

    public async Task<string?> LoadOpenBillAsync(string computer, CancellationToken cancellationToken = default)
    {
        await using var connection = await factory.CreateOpenConnectionAsync(cancellationToken).ConfigureAwait(false);
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT Bill FROM dbo.OpenBills WHERE ComputerName = @c";
        SqlUtil.Add(cmd, "@c", computer);
        return await cmd.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false) as string;
    }

    /// <summary>Writes this computer's unsaved bill, or removes it (null). Joins the shared transaction of a posting.</summary>
    public async Task SaveOpenBillAsync(string computer, string? json, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        await using var cmd = uow.Connection.CreateCommand();
        cmd.Transaction = uow.Transaction;
        cmd.CommandText = json is null
            ? "DELETE FROM dbo.OpenBills WHERE ComputerName = @c"
            : """
              UPDATE dbo.OpenBills SET Bill = @b, SavedAt = SYSUTCDATETIME() WHERE ComputerName = @c;
              IF @@ROWCOUNT = 0 INSERT dbo.OpenBills (ComputerName, Bill) VALUES (@c, @b);
              """;
        SqlUtil.Add(cmd, "@c", computer);
        if (json is not null) SqlUtil.Add(cmd, "@b", json);
        await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    private static InvoiceLine ToLine(ProductCatalog catalog, LineRow row)
    {
        var product = catalog.FindByCode(row.ItemCode)
                      ?? new Product(row.ItemCode, row.Barcode, row.ItemName, row.Unit, row.UnitPrice, 0, row.TaxRate, 0)
                      {
                          Mrp = row.Mrp,
                          BatchNo = row.BatchNumber,
                          ExpiryDate = row.ExpiryDate ?? DateTime.Today,
                      };
        return new InvoiceLine(product, row.Quantity)
        {
            UnitPrice = row.UnitPrice,
            Mrp = row.Mrp,
            Discount = row.Discount - row.OfferDiscount,
            OfferDiscount = row.OfferDiscount,
            OfferName = row.OfferName ?? "",
            CatalogPrice = row.CatalogPrice,
            TaxRateOverride = row.TaxRateOverride,
            TaxNameOverride = string.IsNullOrEmpty(row.TaxName) ? null : row.TaxName,
            BatchNo = row.BatchNumber,
            ExpiryDate = row.ExpiryDate,
            Denominations = row.Denominations,
            DiscountNote = row.DiscountNote ?? "",   // null in a bill stored before the column existed
            Note = row.ItemNote ?? "",
            Labels = row.LabelNumbers ?? "",
            SalesExecutive = row.SalesExecutive ?? "",
            SalesCommission = row.SalesCommission,
        };
    }

    private static async Task<long> ReadSeriesAsync(SqlConnection connection, string series, CancellationToken cancellationToken)
    {
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT MAX(NextValue) FROM dbo.DocumentNumberSeries WHERE Series = @s";
        SqlUtil.Add(cmd, "@s", series);
        cmd.CommandTimeout = 60;
        var value = await cmd.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false);
        return value is null or DBNull ? 0 : Convert.ToInt64(value);
    }

    /// <summary>
    /// Gives invoices new numbers everywhere a number is stored, in one transaction. The list must be in an order where
    /// each new number is free when its turn comes. The caller must restart the app: nothing in memory is changed.
    /// </summary>
    public async Task RenumberAsync(IReadOnlyList<(string Old, string New)> changes, bool restartSeries, CancellationToken cancellationToken = default)
    {
        await using var uow = await UnitOfWork.BeginAsync(factory, cancellationToken).ConfigureAwait(false);
        foreach (var (old, number) in changes)
        {
            await using var cmd = uow.Connection.CreateCommand();
            cmd.Transaction = uow.Transaction;
            cmd.CommandText = """
                UPDATE dbo.SalesInvoices SET ReferenceNumber = ISNULL(ReferenceNumber, InvoiceNumber), InvoiceNumber = @new WHERE InvoiceNumber = @old;
                UPDATE dbo.InvoiceItems SET InvoiceNumber = @new WHERE InvoiceNumber = @old;
                UPDATE dbo.InvoicePayments SET InvoiceNumber = @new WHERE InvoiceNumber = @old;
                UPDATE dbo.ReceivedPaymentAllocations SET InvoiceNumber = @new WHERE InvoiceNumber = @old;
                UPDATE dbo.SalesReturns SET InvoiceNumber = @new WHERE InvoiceNumber = @old;
                UPDATE dbo.Cheques SET InvoiceNumber = @new WHERE InvoiceNumber = @old;
                UPDATE dbo.Cheques SET Note = REPLACE(Note, @old, @new) WHERE Note LIKE N'%' + @old + N'%';
                UPDATE dbo.AccountEntries SET DocumentNumber = @new WHERE DocumentNumber = @old;
                UPDATE dbo.AccountEntries SET NarrationText = REPLACE(NarrationText, @old, @new) WHERE NarrationText LIKE N'%' + @old + N'%';
                UPDATE dbo.StockTransactions SET DocumentNumber = @new WHERE DocumentNumber = @old;
                UPDATE dbo.StockTransactions SET Narration = REPLACE(Narration, @old, @new) WHERE Narration LIKE N'%' + @old + N'%';
                UPDATE dbo.SetUpTableRows SET RowXml = CAST(REPLACE(CAST(RowXml AS nvarchar(max)), N'>' + @old + N'<', N'>' + @new + N'<') AS nvarchar(max))
                    WHERE CAST(RowXml AS nvarchar(max)) LIKE N'%>' + @old + N'<%';
                """;
            SqlUtil.Add(cmd, "@old", old);
            SqlUtil.Add(cmd, "@new", number);
            cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
            await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }
        // The next load takes the highest number in use + 1, so the numbers freed at the end are given out again.
        if (restartSeries) await ExecAsync(uow, "UPDATE dbo.DocumentNumberSeries SET NextValue = 1 WHERE Series = N'SalesInvoice'", cancellationToken).ConfigureAwait(false);
        await uow.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task SaveKeptNumberAsync(UnitOfWork uow, string number, string kept, CancellationToken cancellationToken)
    {
        await using var cmd = uow.Connection.CreateCommand();
        cmd.Transaction = uow.Transaction;
        cmd.CommandText = "UPDATE dbo.SalesInvoices SET ReferenceNumber = @r WHERE InvoiceNumber = @n";
        SqlUtil.Add(cmd, "@n", number);
        SqlUtil.Add(cmd, "@r", kept);
        cmd.CommandTimeout = factory.Options.CommandTimeoutSeconds;
        await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task SaveChargesAsync(UnitOfWork uow, SavedInvoice invoice, CancellationToken cancellationToken)
    {
        await using var cmd = uow.Connection.CreateCommand();
        cmd.Transaction = uow.Transaction;
        cmd.CommandText = """
            UPDATE dbo.SalesInvoices SET Freight = @f, Packing = @p, AdditionalTaxName = @tn, AdditionalTax = @t, SalesCommission = @sc
            WHERE InvoiceNumber = @n
            """;
        SqlUtil.Add(cmd, "@n", invoice.Number);
        SqlUtil.Add(cmd, "@f", invoice.Charges.Freight);
        SqlUtil.Add(cmd, "@p", invoice.Charges.Packing);
        SqlUtil.Add(cmd, "@tn", invoice.Charges.AdditionalTaxName);
        SqlUtil.Add(cmd, "@t", invoice.Charges.AdditionalTax);
        SqlUtil.Add(cmd, "@sc", invoice.SalesCommission);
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

    private static int ParseTrailingNumber(SavedInvoice invoice) => ParseTrailingNumber(invoice.Number);

    private static int ParseTrailingNumber(string number)
    {
        var digits = new string(number.Reverse().TakeWhile(char.IsDigit).Reverse().ToArray());
        return int.TryParse(digits, out var n) ? n : 0;
    }

    private sealed record HeaderRow(
        string Number, string DocumentType, DateTime SavedAt, string? CustomerCode, string CustomerName,
        string CashRegister, string BusinessLocation, string SalesExecutive, string CreatorName, string PaymentMode,
        decimal InvoiceDiscount, decimal? SpotPercent, decimal? SpotAmount, string SpotReason,
        decimal Total, decimal TaxTotal, decimal QuantityTotal, decimal RoundOff, decimal TenderedAmount, decimal ChangeDue,
        string Note, bool IsCanceled, DateTime? CanceledAt, bool IsDelivered, string HoldNote,
        SalesCharges Charges, decimal SalesCommission, string? ReferenceNumber);

    private sealed record LineRow(
        int LineIndex, string ItemCode, string ItemName, string Barcode, string Unit, decimal Quantity, decimal UnitPrice,
        decimal Mrp, decimal CatalogPrice, decimal Discount, decimal TaxRate, decimal? TaxRateOverride,
        string BatchNumber, DateTime? ExpiryDate, decimal ReturnedQuantity, string Denominations, string? DiscountNote, string? TaxName, string? ItemNote, string? LabelNumbers,
        string? SalesExecutive = null, decimal SalesCommission = 0,
        decimal OfferDiscount = 0, string? OfferName = null);

    private sealed record PaymentRow(
        int PaymentIndex, DateTime PaidAt, decimal Amount, string Mode, string BankName, string ChequeNumber,
        string GiftCardNumber, string Narration, string CardHolderName, string ApprovalNumber, string ReceiptNumber,
        bool InRegister, decimal CommissionAmount, bool CommissionCollected,
        string FinanceAgency, string Terminal, string CouponName);
}
