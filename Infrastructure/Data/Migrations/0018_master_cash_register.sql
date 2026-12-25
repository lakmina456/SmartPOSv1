-- SmartPOS migration 0018 — master cash register (live original: "Is Master Cash Register" of Edit Cash Register, shown
-- while General Settings > Allow Cash Transfer to Only Master Cash Register is on; ledger D2-020). It is a flag of its
-- own, not the main register, and starts off on every register as in the original.
-- SQL Server 2012 safe.

IF COL_LENGTH(N'dbo.CashRegisters', N'IsMaster') IS NULL
BEGIN
    ALTER TABLE dbo.CashRegisters ADD IsMaster bit NOT NULL CONSTRAINT DF_CashRegisters_IsMaster DEFAULT (0);
END
GO
