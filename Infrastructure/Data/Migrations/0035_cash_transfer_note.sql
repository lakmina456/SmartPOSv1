-- SmartPOS migration 0035 — the Note of a cash transfer (Add New Cash Transfer, End Cash Register; tutorial D408: "A Cash
-- Transfer document will be created with both the description you entered and the total amount submitted"). Transfer Cash
-- shows it in its Note column. Empty for older transfers.
-- SQL Server 2012 safe.

IF COL_LENGTH(N'dbo.CashTransfers', N'Note') IS NULL
BEGIN
    ALTER TABLE dbo.CashTransfers ADD Note nvarchar(1000) NOT NULL CONSTRAINT DF_CashTransfers_Note DEFAULT (N'');
END
GO
