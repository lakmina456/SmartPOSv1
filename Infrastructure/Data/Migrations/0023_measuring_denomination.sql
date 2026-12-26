-- SmartPOS migration 0023 — the measuring denomination of an invoice line (tutorial D659): the pieces and their sizes that
-- add up to the line quantity. Empty for every other line.
-- SQL Server 2012 safe.

IF COL_LENGTH(N'dbo.InvoiceItems', N'Denominations') IS NULL
BEGIN
    ALTER TABLE dbo.InvoiceItems ADD Denominations nvarchar(2000) NOT NULL CONSTRAINT DF_InvoiceItems_Denominations DEFAULT (N'');
END
GO
