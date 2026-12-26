-- The reason typed for a manual discount on a bill line (tutorial D005), kept with the line.
IF COL_LENGTH(N'dbo.InvoiceItems', N'DiscountNote') IS NULL
    ALTER TABLE dbo.InvoiceItems ADD DiscountNote nvarchar(500) NOT NULL CONSTRAINT DF_InvoiceItems_DiscountNote DEFAULT (N'');
