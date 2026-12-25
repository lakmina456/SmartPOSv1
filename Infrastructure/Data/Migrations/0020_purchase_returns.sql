-- SmartPOS migration 0020 — purchase returns (live original: Set-Up > Purchase Returns; log E-109).
-- A return keeps the GRN line it came from (GrnLineIndex, -1 for a return without a GRN), the pending GRNs its amount
-- cleared (SupplierReturnAllocations) and the rest, kept as the supplier's advance (AdvanceAmount).
-- Named SupplierReturns because dbo.PurchaseReturns is an empty table of the original catalog (migration 0014).
-- SQL Server 2012 safe.

IF OBJECT_ID(N'dbo.SupplierReturns', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SupplierReturns
    (
        ReturnNumber          nvarchar(100)  NOT NULL CONSTRAINT PK_SupplierReturns PRIMARY KEY,
        ReturnDate            datetime2(3)   NOT NULL,
        BusinessLocationName  nvarchar(300)  NOT NULL,
        WarehouseName         nvarchar(300)  NOT NULL,
        GrnNumber             nvarchar(100)  NOT NULL,
        SupplierCode          nvarchar(100)  NULL,
        InvoiceDiscountAmount decimal(18,4)  NOT NULL,
        GrnRoundOff           decimal(18,4)  NOT NULL,
        RoundOff              decimal(18,4)  NOT NULL,
        AdjustmentAmount      decimal(18,4)  NOT NULL,
        AdvanceAmount         decimal(18,4)  NOT NULL,
        OtherPendingCleared   decimal(18,4)  NOT NULL,
        CashRegisterName      nvarchar(300)  NOT NULL,
        Status                nvarchar(20)   NOT NULL,
        Creator               nvarchar(100)  NOT NULL,
        Note                  nvarchar(max)  NOT NULL,
        ModificationDate      datetime2(3)   NOT NULL CONSTRAINT DF_PurchaseReturns_ModificationDate DEFAULT (SYSUTCDATETIME())
    );
    CREATE NONCLUSTERED INDEX IX_PurchaseReturns_GrnNumber ON dbo.SupplierReturns (GrnNumber);
END
GO

IF OBJECT_ID(N'dbo.SupplierReturnItems', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SupplierReturnItems
    (
        ReturnNumber           nvarchar(100) NOT NULL,
        LineIndex              int           NOT NULL,
        GrnLineIndex           int           NOT NULL,
        ItemCode               nvarchar(100) NOT NULL,
        Quantity               decimal(18,4) NOT NULL,
        FreeQuantity           decimal(18,4) NOT NULL,
        UnitPriceBeforeTax     decimal(18,4) NOT NULL,
        ItemDiscountPercent    decimal(9,4)  NOT NULL,
        InvoiceDiscountPercent decimal(9,4)  NOT NULL,
        TaxRate                decimal(9,4)  NOT NULL,
        TaxLabel               nvarchar(300) NULL,
        CONSTRAINT PK_SupplierReturnItems PRIMARY KEY (ReturnNumber, LineIndex)
    );
    CREATE NONCLUSTERED INDEX IX_SupplierReturnItems_ItemCode ON dbo.SupplierReturnItems (ItemCode);
END
GO

IF OBJECT_ID(N'dbo.SupplierReturnAllocations', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SupplierReturnAllocations
    (
        ReturnNumber nvarchar(100) NOT NULL,
        GrnNumber    nvarchar(100) NOT NULL,
        Amount       decimal(18,4) NOT NULL,
        CONSTRAINT PK_SupplierReturnAllocations PRIMARY KEY (ReturnNumber, GrnNumber)
    );
END
GO
