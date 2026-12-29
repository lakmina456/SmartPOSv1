-- SmartPOS migration 0040 - S2: the card terminal and the food coupon kind of an invoice payment.
-- SQL Server 2012 safe.
IF COL_LENGTH(N'dbo.InvoicePayments', N'Terminal') IS NULL
    ALTER TABLE dbo.InvoicePayments ADD
        Terminal   nvarchar(200) NOT NULL CONSTRAINT DF_InvoicePayments_Terminal DEFAULT (N''),
        CouponName nvarchar(200) NOT NULL CONSTRAINT DF_InvoicePayments_CouponName DEFAULT (N'');
