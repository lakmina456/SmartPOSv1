-- Cash Transfer to a bank account (tutorial D636): the account, the card money sent with it, and each slip's date so
-- that deleting the transfer can give the slips back.
IF COL_LENGTH(N'dbo.CashTransfers', N'ToBankAccount') IS NULL
    ALTER TABLE dbo.CashTransfers ADD ToBankAccount nvarchar(200) NOT NULL CONSTRAINT DF_CashTransfers_ToBankAccount DEFAULT (N'');
IF COL_LENGTH(N'dbo.CashTransfers', N'CardAmount') IS NULL
    ALTER TABLE dbo.CashTransfers ADD CardAmount decimal(19,4) NOT NULL CONSTRAINT DF_CashTransfers_CardAmount DEFAULT (0);
IF COL_LENGTH(N'dbo.CashTransferSlips', N'SlipDate') IS NULL
    ALTER TABLE dbo.CashTransferSlips ADD SlipDate datetime2 NULL;
