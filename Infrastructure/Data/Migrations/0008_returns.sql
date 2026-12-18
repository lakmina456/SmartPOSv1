-- SmartPOS migration 0008 — sales returns (Phase 3 slice 8)
-- Header + line rows (SmartPOS shape; original used InvoiceItem OBJECTs). SQL Server 2012 safe.

IF OBJECT_ID(N'dbo.SalesReturns', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SalesReturns
    (
        Id                   uniqueidentifier NOT NULL CONSTRAINT DF_SalesReturns_Id DEFAULT (NEWSEQUENTIALID()),
        ReturnNumber         nvarchar(100)    NOT NULL,
        ReturnDate           datetime2(3)     NOT NULL,
        InvoiceNumber        nvarchar(100)    NULL,
        CustomerCode         nvarchar(100)    NULL,
        CustomerName         nvarchar(300)    NOT NULL CONSTRAINT DF_SalesReturns_CustomerName DEFAULT (N''),
        CustomerEmail        nvarchar(300)    NOT NULL CONSTRAINT DF_SalesReturns_CustomerEmail DEFAULT (N''),
        CustomerMobile       nvarchar(100)    NOT NULL CONSTRAINT DF_SalesReturns_CustomerMobile DEFAULT (N''),
        CashRegisterName     nvarchar(300)    NOT NULL CONSTRAINT DF_SalesReturns_CashRegisterName DEFAULT (N''),
        BusinessLocationName nvarchar(300)    NOT NULL CONSTRAINT DF_SalesReturns_BusinessLocationName DEFAULT (N''),
        WarehouseName        nvarchar(300)    NOT NULL CONSTRAINT DF_SalesReturns_WarehouseName DEFAULT (N''),
        RefundMode           nvarchar(100)    NOT NULL,
        ReferenceNumber      nvarchar(100)    NOT NULL CONSTRAINT DF_SalesReturns_ReferenceNumber DEFAULT (N''),
        SalesExecutive       nvarchar(300)    NOT NULL CONSTRAINT DF_SalesReturns_SalesExecutive DEFAULT (N''),
        Notes                nvarchar(max)    NULL,
        FreightCharge        decimal(18,4)    NOT NULL CONSTRAINT DF_SalesReturns_FreightCharge DEFAULT (0),
        PackingCharge        decimal(18,4)    NOT NULL CONSTRAINT DF_SalesReturns_PackingCharge DEFAULT (0),
        AdditionalTax        decimal(18,4)    NOT NULL CONSTRAINT DF_SalesReturns_AdditionalTax DEFAULT (0),
        GiftCardNumber       nvarchar(100)    NOT NULL CONSTRAINT DF_SalesReturns_GiftCardNumber DEFAULT (N''),
        ReturnAmount         decimal(18,4)    NOT NULL CONSTRAINT DF_SalesReturns_ReturnAmount DEFAULT (0),
        CreationDate         datetime2(3)     NOT NULL CONSTRAINT DF_SalesReturns_CreationDate DEFAULT (SYSUTCDATETIME()),
        ModificationDate     datetime2(3)     NOT NULL CONSTRAINT DF_SalesReturns_ModificationDate DEFAULT (SYSUTCDATETIME()),
        UserLoginId          nvarchar(100)    NULL,
        RowVersion           rowversion       NOT NULL,
        CONSTRAINT PK_SalesReturns PRIMARY KEY CLUSTERED (Id)
    );
    CREATE UNIQUE NONCLUSTERED INDEX UX_SalesReturns_ReturnNumber ON dbo.SalesReturns (ReturnNumber);
    CREATE NONCLUSTERED INDEX IX_SalesReturns_InvoiceNumber ON dbo.SalesReturns (InvoiceNumber);
    CREATE NONCLUSTERED INDEX IX_SalesReturns_ReturnDate ON dbo.SalesReturns (ReturnDate);
END
GO

IF OBJECT_ID(N'dbo.SalesReturnItems', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SalesReturnItems
    (
        Id               uniqueidentifier NOT NULL CONSTRAINT DF_SalesReturnItems_Id DEFAULT (NEWSEQUENTIALID()),
        ReturnNumber     nvarchar(100)    NOT NULL,
        LineIndex        int              NOT NULL,
        SourceLineIndex  int              NOT NULL CONSTRAINT DF_SalesReturnItems_SourceLineIndex DEFAULT (-1),
        ItemCode         nvarchar(100)    NOT NULL,
        ItemName         nvarchar(300)    NOT NULL CONSTRAINT DF_SalesReturnItems_ItemName DEFAULT (N''),
        Barcode          nvarchar(300)    NOT NULL CONSTRAINT DF_SalesReturnItems_Barcode DEFAULT (N''),
        MeasuringUnit    nvarchar(100)    NOT NULL CONSTRAINT DF_SalesReturnItems_MeasuringUnit DEFAULT (N'Qty'),
        Quantity         decimal(18,4)    NOT NULL CONSTRAINT DF_SalesReturnItems_Quantity DEFAULT (0),
        UnitPrice        decimal(18,4)    NOT NULL CONSTRAINT DF_SalesReturnItems_UnitPrice DEFAULT (0),
        MRP              decimal(18,4)    NOT NULL CONSTRAINT DF_SalesReturnItems_MRP DEFAULT (0),
        CatalogPrice     decimal(18,4)    NOT NULL CONSTRAINT DF_SalesReturnItems_CatalogPrice DEFAULT (0),
        Discount         decimal(18,4)    NOT NULL CONSTRAINT DF_SalesReturnItems_Discount DEFAULT (0),
        TaxRate          decimal(9,4)     NOT NULL CONSTRAINT DF_SalesReturnItems_TaxRate DEFAULT (0),
        TaxRateOverride  decimal(9,4)     NULL,
        BatchNumber      nvarchar(300)    NOT NULL CONSTRAINT DF_SalesReturnItems_BatchNumber DEFAULT (N''),
        ExpiryDate       datetime2(3)     NULL,
        CONSTRAINT PK_SalesReturnItems PRIMARY KEY CLUSTERED (Id)
    );
    CREATE UNIQUE NONCLUSTERED INDEX UX_SalesReturnItems_Return_Line ON dbo.SalesReturnItems (ReturnNumber, LineIndex);
    CREATE NONCLUSTERED INDEX IX_SalesReturnItems_ItemCode ON dbo.SalesReturnItems (ItemCode);
END
GO
