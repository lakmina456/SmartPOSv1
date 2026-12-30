-- SmartPOS migration 0041 - S4: the number an invoice had before the missing numbers were filled (guide D520).
-- SQL Server 2012 safe.
IF COL_LENGTH(N'dbo.SalesInvoices', N'ReferenceNumber') IS NULL
    ALTER TABLE dbo.SalesInvoices ADD ReferenceNumber nvarchar(100) NULL;
