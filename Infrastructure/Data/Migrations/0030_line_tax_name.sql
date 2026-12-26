-- The tax picked for one bill line by Change Sales Tax (tutorial D171), when it is not the item's own.
IF COL_LENGTH(N'dbo.InvoiceItems', N'TaxName') IS NULL
    ALTER TABLE dbo.InvoiceItems ADD TaxName nvarchar(100) NOT NULL CONSTRAINT DF_InvoiceItems_TaxName DEFAULT (N'');
IF COL_LENGTH(N'dbo.SalesReturnItems', N'TaxName') IS NULL
    ALTER TABLE dbo.SalesReturnItems ADD TaxName nvarchar(100) NOT NULL CONSTRAINT DF_SalesReturnItems_TaxName DEFAULT (N'');
