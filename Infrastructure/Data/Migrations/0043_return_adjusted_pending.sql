-- SmartPOS migration 0043 - S5: the part of a cash sales return that paid off the customer's pending invoices (guide D124).
-- SQL Server 2012 safe.
IF COL_LENGTH(N'dbo.SalesReturns', N'PendingAdjusted') IS NULL
    ALTER TABLE dbo.SalesReturns ADD PendingAdjusted decimal(18,2) NOT NULL CONSTRAINT DF_SalesReturns_PendingAdjusted DEFAULT (0);
