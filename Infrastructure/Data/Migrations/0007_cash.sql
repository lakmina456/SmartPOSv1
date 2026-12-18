-- SmartPOS migration 0007 — cash transfers and card slips (Phase 3 slice 7)
-- Register money fields already live on dbo.CashRegisters (0003). SQL Server 2012 safe.

IF OBJECT_ID(N'dbo.CreditCardSlips', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CreditCardSlips
    (
        Id               uniqueidentifier NOT NULL CONSTRAINT DF_CreditCardSlips_Id DEFAULT (NEWSEQUENTIALID()),
        CashRegisterName nvarchar(300)    NOT NULL,
        ApprovalNumber   nvarchar(100)    NOT NULL,
        SlipDate         datetime2(3)     NOT NULL,
        Amount           decimal(18,4)    NOT NULL,
        CreationDate     datetime2(3)     NOT NULL CONSTRAINT DF_CreditCardSlips_CreationDate DEFAULT (SYSUTCDATETIME()),
        ModificationDate datetime2(3)     NOT NULL CONSTRAINT DF_CreditCardSlips_ModificationDate DEFAULT (SYSUTCDATETIME()),
        UserLoginId      nvarchar(100)    NULL,
        RowVersion       rowversion       NOT NULL,
        CONSTRAINT PK_CreditCardSlips PRIMARY KEY CLUSTERED (Id)
    );
    CREATE UNIQUE NONCLUSTERED INDEX UX_CreditCardSlips_Register_Approval
        ON dbo.CreditCardSlips (CashRegisterName, ApprovalNumber);
    CREATE NONCLUSTERED INDEX IX_CreditCardSlips_Register ON dbo.CreditCardSlips (CashRegisterName);
END
GO

IF OBJECT_ID(N'dbo.CashTransfers', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CashTransfers
    (
        Id               uniqueidentifier NOT NULL CONSTRAINT DF_CashTransfers_Id DEFAULT (NEWSEQUENTIALID()),
        TransferNumber   nvarchar(100)    NOT NULL,
        TransferDate     datetime2(3)     NOT NULL,
        FromRegisterName nvarchar(300)    NOT NULL,
        ToRegisterName   nvarchar(300)    NOT NULL,
        CashAmount       decimal(18,4)    NOT NULL CONSTRAINT DF_CashTransfers_CashAmount DEFAULT (0),
        CreationDate     datetime2(3)     NOT NULL CONSTRAINT DF_CashTransfers_CreationDate DEFAULT (SYSUTCDATETIME()),
        ModificationDate datetime2(3)     NOT NULL CONSTRAINT DF_CashTransfers_ModificationDate DEFAULT (SYSUTCDATETIME()),
        UserLoginId      nvarchar(100)    NULL,
        RowVersion       rowversion       NOT NULL,
        CONSTRAINT PK_CashTransfers PRIMARY KEY CLUSTERED (Id)
    );
    CREATE UNIQUE NONCLUSTERED INDEX UX_CashTransfers_TransferNumber ON dbo.CashTransfers (TransferNumber);
    CREATE NONCLUSTERED INDEX IX_CashTransfers_Date ON dbo.CashTransfers (TransferDate);
END
GO

IF OBJECT_ID(N'dbo.CashTransferSlips', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CashTransferSlips
    (
        TransferNumber nvarchar(100) NOT NULL,
        ApprovalNumber nvarchar(100) NOT NULL,
        Amount         decimal(18,4) NOT NULL CONSTRAINT DF_CashTransferSlips_Amount DEFAULT (0),
        CONSTRAINT PK_CashTransferSlips PRIMARY KEY CLUSTERED (TransferNumber, ApprovalNumber)
    );
END
GO
