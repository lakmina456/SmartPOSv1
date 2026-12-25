-- SmartPOS migration 0017 — GRN free quantity (live original: "Received Free Qty/Weight" column of New GRN and
-- RECEIVEDFREEQTYORWEIGHT of the GRN Excel template; ledger LIVE-G12). Free units add to stock but cost nothing.
-- SQL Server 2012 safe.

IF COL_LENGTH(N'dbo.GrnItems', N'FreeQuantity') IS NULL
BEGIN
    ALTER TABLE dbo.GrnItems ADD FreeQuantity decimal(18,4) NOT NULL CONSTRAINT DF_GrnItems_FreeQuantity DEFAULT (0);
END
GO
