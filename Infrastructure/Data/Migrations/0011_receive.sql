-- SmartPOS migration 0011 — customer receive payments (Phase 3 slice 11)
-- SQL Server 2012 safe. Invoice-side payments already live on dbo.InvoicePayments (ReceiptNumber).

IF OBJECT_ID(N'dbo.ReceivedPayments', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ReceivedPayments
    (
        Id                   uniqueidentifier NOT NULL CONSTRAINT DF_ReceivedPayments_Id DEFAULT (NEWSEQUENTIALID()),
        ReceiptNumber        nvarchar(100)    NOT NULL,
        ReceiptDate          datetime2(3)     NOT NULL,
        CustomerCode         nvarchar(100)    NOT NULL,
        CashRegisterName     nvarchar(300)    NOT NULL,
        BusinessLocationName nvarchar(300)    NOT NULL CONSTRAINT DF_ReceivedPayments_BusinessLocationName DEFAULT (N''),
        Returnable           decimal(18,4)    NOT NULL CONSTRAINT DF_ReceivedPayments_Returnable DEFAULT (0),
        ReturnableAsAdvance  bit              NOT NULL CONSTRAINT DF_ReceivedPayments_ReturnableAsAdvance DEFAULT (0),
        Note                 nvarchar(max)    NULL,
        CanceledAt           datetime2(3)     NULL,
        CreationDate         datetime2(3)     NOT NULL CONSTRAINT DF_ReceivedPayments_CreationDate DEFAULT (SYSUTCDATETIME()),
        ModificationDate     datetime2(3)     NOT NULL CONSTRAINT DF_ReceivedPayments_ModificationDate DEFAULT (SYSUTCDATETIME()),
        UserLoginId          nvarchar(100)    NULL,
        RowVersion           rowversion       NOT NULL,
        CONSTRAINT PK_ReceivedPayments PRIMARY KEY CLUSTERED (Id)
    );
    CREATE UNIQUE NONCLUSTERED INDEX UX_ReceivedPayments_ReceiptNumber ON dbo.ReceivedPayments (ReceiptNumber);
    CREATE NONCLUSTERED INDEX IX_ReceivedPayments_CustomerCode ON dbo.ReceivedPayments (CustomerCode);
    CREATE NONCLUSTERED INDEX IX_ReceivedPayments_ReceiptDate ON dbo.ReceivedPayments (ReceiptDate);
END
GO

IF OBJECT_ID(N'dbo.ReceivedPaymentTenders', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ReceivedPaymentTenders
    (
        Id               uniqueidentifier NOT NULL CONSTRAINT DF_ReceivedPaymentTenders_Id DEFAULT (NEWSEQUENTIALID()),
        ReceiptNumber    nvarchar(100)    NOT NULL,
        TenderIndex      int              NOT NULL,
        PaidAt           datetime2(3)     NOT NULL,
        Amount           decimal(18,4)    NOT NULL,
        Mode             nvarchar(100)    NOT NULL,
        BankName         nvarchar(300)    NOT NULL CONSTRAINT DF_ReceivedPaymentTenders_BankName DEFAULT (N''),
        ChequeNumber     nvarchar(100)    NOT NULL CONSTRAINT DF_ReceivedPaymentTenders_ChequeNumber DEFAULT (N''),
        GiftCardNumber   nvarchar(100)    NOT NULL CONSTRAINT DF_ReceivedPaymentTenders_GiftCardNumber DEFAULT (N''),
        Narration        nvarchar(500)    NOT NULL CONSTRAINT DF_ReceivedPaymentTenders_Narration DEFAULT (N''),
        CardHolderName   nvarchar(300)    NOT NULL CONSTRAINT DF_ReceivedPaymentTenders_CardHolderName DEFAULT (N''),
        ApprovalNumber   nvarchar(100)    NOT NULL CONSTRAINT DF_ReceivedPaymentTenders_ApprovalNumber DEFAULT (N''),
        InRegister       bit              NOT NULL CONSTRAINT DF_ReceivedPaymentTenders_InRegister DEFAULT (0),
        CONSTRAINT PK_ReceivedPaymentTenders PRIMARY KEY CLUSTERED (Id)
    );
    CREATE UNIQUE NONCLUSTERED INDEX UX_ReceivedPaymentTenders_Receipt_Index
        ON dbo.ReceivedPaymentTenders (ReceiptNumber, TenderIndex);
END
GO

IF OBJECT_ID(N'dbo.ReceivedPaymentAllocations', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ReceivedPaymentAllocations
    (
        ReceiptNumber nvarchar(100) NOT NULL,
        InvoiceNumber nvarchar(100) NOT NULL,
        Amount        decimal(18,4) NOT NULL,
        CONSTRAINT PK_ReceivedPaymentAllocations PRIMARY KEY CLUSTERED (ReceiptNumber, InvoiceNumber)
    );
END
GO
