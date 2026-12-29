-- SmartPOS migration 0038 - S2: card and food coupon commission on an invoice payment, and whether the customer paid it.
-- SQL Server 2012 safe.
IF COL_LENGTH(N'dbo.InvoicePayments', N'CommissionAmount') IS NULL
    ALTER TABLE dbo.InvoicePayments ADD
        CommissionAmount    decimal(19,4) NOT NULL CONSTRAINT DF_InvoicePayments_CommissionAmount DEFAULT (0),
        CommissionCollected bit           NOT NULL CONSTRAINT DF_InvoicePayments_CommissionCollected DEFAULT (0);
