-- SmartPOS migration 0006 — sales invoices, lines, payments (Phase 3 slice 6)
-- Held and Estimate share SalesInvoices (DocumentType). SQL Server 2012 safe.

IF OBJECT_ID(N'dbo.SalesInvoices', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SalesInvoices
    (
        Id                   uniqueidentifier NOT NULL CONSTRAINT DF_SalesInvoices_Id DEFAULT (NEWSEQUENTIALID()),
        InvoiceNumber        nvarchar(100)    NOT NULL,
        DocumentType         nvarchar(20)     NOT NULL CONSTRAINT DF_SalesInvoices_DocumentType DEFAULT (N'Sales'),
        -- Sales | Held | Estimate
        SavedAt              datetime2(3)     NOT NULL,
        CustomerCode         nvarchar(100)    NULL,
        CustomerName         nvarchar(300)    NOT NULL CONSTRAINT DF_SalesInvoices_CustomerName DEFAULT (N''),
        CashRegisterName     nvarchar(300)    NOT NULL CONSTRAINT DF_SalesInvoices_CashRegisterName DEFAULT (N''),
        BusinessLocationName nvarchar(300)    NOT NULL CONSTRAINT DF_SalesInvoices_BusinessLocationName DEFAULT (N''),
        SalesExecutive       nvarchar(300)    NOT NULL CONSTRAINT DF_SalesInvoices_SalesExecutive DEFAULT (N''),
        CreatorName          nvarchar(100)    NOT NULL CONSTRAINT DF_SalesInvoices_CreatorName DEFAULT (N'Admin'),
        PaymentMode          nvarchar(100)    NOT NULL CONSTRAINT DF_SalesInvoices_PaymentMode DEFAULT (N''),
        InvoiceDiscount      decimal(18,4)    NOT NULL CONSTRAINT DF_SalesInvoices_InvoiceDiscount DEFAULT (0),
        SpotDiscountPercent  decimal(9,4)     NULL,
        SpotDiscountAmount   decimal(18,4)    NULL,
        SpotDiscountReason   nvarchar(300)    NOT NULL CONSTRAINT DF_SalesInvoices_SpotDiscountReason DEFAULT (N''),
        Total                decimal(18,4)    NOT NULL CONSTRAINT DF_SalesInvoices_Total DEFAULT (0),
        TaxTotal             decimal(18,4)    NOT NULL CONSTRAINT DF_SalesInvoices_TaxTotal DEFAULT (0),
        QuantityTotal        decimal(18,4)    NOT NULL CONSTRAINT DF_SalesInvoices_QuantityTotal DEFAULT (0),
        RoundOff             decimal(18,4)    NOT NULL CONSTRAINT DF_SalesInvoices_RoundOff DEFAULT (0),
        TenderedAmount       decimal(18,4)    NOT NULL CONSTRAINT DF_SalesInvoices_TenderedAmount DEFAULT (0),
        ChangeDue            decimal(18,4)    NOT NULL CONSTRAINT DF_SalesInvoices_ChangeDue DEFAULT (0),
        Note                 nvarchar(max)    NULL,
        IsCanceled           bit              NOT NULL CONSTRAINT DF_SalesInvoices_IsCanceled DEFAULT (0),
        CanceledAt           datetime2(3)     NULL,
        IsDelivered          bit              NOT NULL CONSTRAINT DF_SalesInvoices_IsDelivered DEFAULT (1),
        CreationDate         datetime2(3)     NOT NULL CONSTRAINT DF_SalesInvoices_CreationDate DEFAULT (SYSUTCDATETIME()),
        ModificationDate     datetime2(3)     NOT NULL CONSTRAINT DF_SalesInvoices_ModificationDate DEFAULT (SYSUTCDATETIME()),
        UserLoginId          nvarchar(100)    NULL,
        RowVersion           rowversion       NOT NULL,
        CONSTRAINT PK_SalesInvoices PRIMARY KEY CLUSTERED (Id)
    );
    CREATE UNIQUE NONCLUSTERED INDEX UX_SalesInvoices_InvoiceNumber ON dbo.SalesInvoices (InvoiceNumber);
    CREATE NONCLUSTERED INDEX IX_SalesInvoices_DocumentType ON dbo.SalesInvoices (DocumentType, SavedAt);
    CREATE NONCLUSTERED INDEX IX_SalesInvoices_CustomerCode ON dbo.SalesInvoices (CustomerCode);
END
GO

IF OBJECT_ID(N'dbo.InvoiceItems', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.InvoiceItems
    (
        Id               uniqueidentifier NOT NULL CONSTRAINT DF_InvoiceItems_Id DEFAULT (NEWSEQUENTIALID()),
        InvoiceNumber    nvarchar(100)    NOT NULL,
        LineIndex        int              NOT NULL,
        ItemCode         nvarchar(100)    NOT NULL,
        ItemName         nvarchar(300)    NOT NULL CONSTRAINT DF_InvoiceItems_ItemName DEFAULT (N''),
        Barcode          nvarchar(300)    NOT NULL CONSTRAINT DF_InvoiceItems_Barcode DEFAULT (N''),
        MeasuringUnit    nvarchar(100)    NOT NULL CONSTRAINT DF_InvoiceItems_MeasuringUnit DEFAULT (N'Qty'),
        Quantity         decimal(18,4)    NOT NULL CONSTRAINT DF_InvoiceItems_Quantity DEFAULT (0),
        UnitPrice        decimal(18,4)    NOT NULL CONSTRAINT DF_InvoiceItems_UnitPrice DEFAULT (0),
        MRP              decimal(18,4)    NOT NULL CONSTRAINT DF_InvoiceItems_MRP DEFAULT (0),
        CatalogPrice     decimal(18,4)    NOT NULL CONSTRAINT DF_InvoiceItems_CatalogPrice DEFAULT (0),
        Discount         decimal(18,4)    NOT NULL CONSTRAINT DF_InvoiceItems_Discount DEFAULT (0),
        TaxRate          decimal(9,4)     NOT NULL CONSTRAINT DF_InvoiceItems_TaxRate DEFAULT (0),
        TaxRateOverride  decimal(9,4)     NULL,
        BatchNumber      nvarchar(300)    NOT NULL CONSTRAINT DF_InvoiceItems_BatchNumber DEFAULT (N''),
        ExpiryDate       datetime2(3)     NULL,
        ReturnedQuantity decimal(18,4)    NOT NULL CONSTRAINT DF_InvoiceItems_ReturnedQuantity DEFAULT (0),
        CONSTRAINT PK_InvoiceItems PRIMARY KEY CLUSTERED (Id)
    );
    CREATE UNIQUE NONCLUSTERED INDEX UX_InvoiceItems_Invoice_Line ON dbo.InvoiceItems (InvoiceNumber, LineIndex);
    CREATE NONCLUSTERED INDEX IX_InvoiceItems_ItemCode ON dbo.InvoiceItems (ItemCode);
END
GO

IF OBJECT_ID(N'dbo.InvoicePayments', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.InvoicePayments
    (
        Id               uniqueidentifier NOT NULL CONSTRAINT DF_InvoicePayments_Id DEFAULT (NEWSEQUENTIALID()),
        InvoiceNumber    nvarchar(100)    NOT NULL,
        PaymentIndex     int              NOT NULL,
        PaidAt           datetime2(3)     NOT NULL,
        Amount           decimal(18,4)    NOT NULL,
        Mode             nvarchar(100)    NOT NULL,
        BankName         nvarchar(300)    NOT NULL CONSTRAINT DF_InvoicePayments_BankName DEFAULT (N''),
        ChequeNumber     nvarchar(100)    NOT NULL CONSTRAINT DF_InvoicePayments_ChequeNumber DEFAULT (N''),
        GiftCardNumber   nvarchar(100)    NOT NULL CONSTRAINT DF_InvoicePayments_GiftCardNumber DEFAULT (N''),
        Narration        nvarchar(500)    NOT NULL CONSTRAINT DF_InvoicePayments_Narration DEFAULT (N''),
        CardHolderName   nvarchar(300)    NOT NULL CONSTRAINT DF_InvoicePayments_CardHolderName DEFAULT (N''),
        ApprovalNumber   nvarchar(100)    NOT NULL CONSTRAINT DF_InvoicePayments_ApprovalNumber DEFAULT (N''),
        ReceiptNumber    nvarchar(100)    NOT NULL CONSTRAINT DF_InvoicePayments_ReceiptNumber DEFAULT (N''),
        InRegister       bit              NOT NULL CONSTRAINT DF_InvoicePayments_InRegister DEFAULT (0),
        CONSTRAINT PK_InvoicePayments PRIMARY KEY CLUSTERED (Id)
    );
    CREATE UNIQUE NONCLUSTERED INDEX UX_InvoicePayments_Invoice_Index ON dbo.InvoicePayments (InvoiceNumber, PaymentIndex);
END
GO
