-- SmartPOS migration 0039 - S2: the finance agency that owes a part of an invoice (payment mode "Finance Agency").
-- SQL Server 2012 safe.
IF COL_LENGTH(N'dbo.InvoicePayments', N'FinanceAgency') IS NULL
    ALTER TABLE dbo.InvoicePayments ADD FinanceAgency nvarchar(200) NOT NULL CONSTRAINT DF_InvoicePayments_FinanceAgency DEFAULT (N'');
