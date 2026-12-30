-- SmartPOS migration 0042 - S4: the sales executive of one invoice line and their commission (guide D128).
-- SQL Server 2012 safe.
IF COL_LENGTH(N'dbo.InvoiceItems', N'SalesExecutive') IS NULL
    ALTER TABLE dbo.InvoiceItems ADD
        SalesExecutive  nvarchar(300) NOT NULL CONSTRAINT DF_InvoiceItems_SalesExecutive DEFAULT (N''),
        SalesCommission decimal(18,2) NOT NULL CONSTRAINT DF_InvoiceItems_SalesCommission DEFAULT (0);
