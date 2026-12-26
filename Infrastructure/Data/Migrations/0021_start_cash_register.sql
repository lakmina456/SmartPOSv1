-- SmartPOS migration 0021 — what a cash transfer was made by (live original: the "Start /End Cash Register" column of
-- Transfer Cash reads "Started CashRegister" for a transfer made by Start Cash Register; ledger D2-020). Empty for an
-- ordinary transfer.
-- SQL Server 2012 safe.

IF COL_LENGTH(N'dbo.CashTransfers', N'StartEndRegister') IS NULL
BEGIN
    ALTER TABLE dbo.CashTransfers ADD StartEndRegister nvarchar(50) NOT NULL CONSTRAINT DF_CashTransfers_StartEndRegister DEFAULT (N'');
END
GO
