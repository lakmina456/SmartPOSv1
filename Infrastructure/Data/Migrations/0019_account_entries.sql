-- SmartPOS migration 0019 — account entries (live original: Set-Up > Financial Transactions; log E-108).
-- The double-entry lines of every document, written in the same transaction as the document itself.
-- AdvanceUsed is the part of a supplier payment that came out of the supplier's advance, so no money moved for it.
-- SQL Server 2012 safe.

IF OBJECT_ID(N'dbo.AccountEntries', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.AccountEntries
    (
        Id                   bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_AccountEntries PRIMARY KEY,
        DocumentNumber       nvarchar(100)  NOT NULL,
        TransactionDate      datetime2(3)   NOT NULL,
        TransactionType      nvarchar(50)   NOT NULL,
        BusinessLocationName nvarchar(200)  NOT NULL,
        AccountName          nvarchar(300)  NOT NULL,
        CreditAmount         decimal(18,2)  NOT NULL,
        DebitAmount          decimal(18,2)  NOT NULL,
        NarrationText        nvarchar(1000) NOT NULL,
        ChequeDate           nvarchar(20)   NOT NULL,
        ChequeNumber         nvarchar(100)  NOT NULL,
        BankName             nvarchar(200)  NOT NULL,
        CashRegisterName     nvarchar(200)  NOT NULL
    );
    CREATE NONCLUSTERED INDEX IX_AccountEntries_DocumentNumber ON dbo.AccountEntries (DocumentNumber);
END
GO

IF COL_LENGTH(N'dbo.SupplierPayments', N'AdvanceUsed') IS NULL
BEGIN
    ALTER TABLE dbo.SupplierPayments ADD AdvanceUsed decimal(18,2) NOT NULL CONSTRAINT DF_SupplierPayments_AdvanceUsed DEFAULT (0);
END
GO

-- A payment of mode "Advance" was always paid from the advance in full.
UPDATE dbo.SupplierPayments SET AdvanceUsed = Amount WHERE Mode = N'Advance' AND AdvanceUsed = 0;
GO
