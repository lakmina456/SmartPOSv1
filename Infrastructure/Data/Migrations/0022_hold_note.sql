-- SmartPOS migration 0022 — the hold note of a bill (tutorial D661; original table tbl_DYN_SalesInvoices, column HoldNote).
-- It stays with the bill when it is picked up again and saved as an invoice or an estimate.
-- SQL Server 2012 safe.

IF COL_LENGTH(N'dbo.SalesInvoices', N'HoldNote') IS NULL
BEGIN
    ALTER TABLE dbo.SalesInvoices ADD HoldNote nvarchar(3000) NOT NULL CONSTRAINT DF_SalesInvoices_HoldNote DEFAULT (N'');
END
GO
