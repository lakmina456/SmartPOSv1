-- Add Invoice Item Note (tutorial D074): the note of one bill line.
IF COL_LENGTH(N'dbo.InvoiceItems', N'ItemNote') IS NULL
    ALTER TABLE dbo.InvoiceItems ADD ItemNote nvarchar(1000) NOT NULL CONSTRAINT DF_InvoiceItems_ItemNote DEFAULT (N'');
