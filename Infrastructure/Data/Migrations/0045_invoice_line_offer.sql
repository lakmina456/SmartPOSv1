-- SmartPOS migration 0045 - S6: the part of an invoice line's discount that an offer gave, and the offer's name.
-- SQL Server 2012 safe.
IF COL_LENGTH(N'dbo.InvoiceItems', N'OfferDiscount') IS NULL
    ALTER TABLE dbo.InvoiceItems ADD
        OfferDiscount decimal(18,2) NOT NULL CONSTRAINT DF_InvoiceItems_OfferDiscount DEFAULT (0),
        OfferName     nvarchar(500) NOT NULL CONSTRAINT DF_InvoiceItems_OfferName DEFAULT (N'');
