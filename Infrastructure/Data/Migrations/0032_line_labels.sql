-- Add Labels (tutorial D144): the label numbers of one bill line, one per text line.
IF COL_LENGTH(N'dbo.InvoiceItems', N'LabelNumbers') IS NULL
    ALTER TABLE dbo.InvoiceItems ADD LabelNumbers nvarchar(max) NOT NULL CONSTRAINT DF_InvoiceItems_LabelNumbers DEFAULT (N'');
