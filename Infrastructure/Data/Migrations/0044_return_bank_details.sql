-- SmartPOS migration 0044 - S5: the bank account and cheque a sales return was refunded with (guides D485, D509).
-- SQL Server 2012 safe.
IF COL_LENGTH(N'dbo.SalesReturns', N'BankAccountNumber') IS NULL
    ALTER TABLE dbo.SalesReturns ADD
        BankAccountNumber nvarchar(100) NOT NULL CONSTRAINT DF_SalesReturns_BankAccountNumber DEFAULT (N''),
        ChequeNumber      nvarchar(100) NOT NULL CONSTRAINT DF_SalesReturns_ChequeNumber DEFAULT (N''),
        ChequeDate        datetime NULL;
