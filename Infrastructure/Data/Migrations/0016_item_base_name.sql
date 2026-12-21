-- SmartPOS migration 0016 — Item Unique name Template (tutorial D675, doc2 backlog D2-016)
-- Items.Name holds the unique name the template builds; BaseName keeps the Name typed in the item form,
-- so applying a template again starts from the typed name and never stacks. Empty = Name was typed as is.
-- SQL Server 2012 safe.

IF COL_LENGTH(N'dbo.Items', N'BaseName') IS NULL
BEGIN
    ALTER TABLE dbo.Items ADD BaseName nvarchar(300) NOT NULL CONSTRAINT DF_Items_BaseName DEFAULT (N'');
END
GO
