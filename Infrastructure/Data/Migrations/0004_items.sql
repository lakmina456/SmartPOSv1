-- SmartPOS migration 0004 — catalogue (Phase 3 slice 4)
-- Categories, measuring units, taxes, items, item batches. SQL Server 2012 safe.

IF OBJECT_ID(N'dbo.Categories', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Categories
    (
        Id               uniqueidentifier NOT NULL CONSTRAINT DF_Categories_Id DEFAULT (NEWSEQUENTIALID()),
        Name             nvarchar(300)    NOT NULL,
        Description      nvarchar(500)    NOT NULL CONSTRAINT DF_Categories_Description DEFAULT (N''),
        BarcodePrefix    nvarchar(50)     NOT NULL CONSTRAINT DF_Categories_BarcodePrefix DEFAULT (N''),
        NotForPortal     bit              NOT NULL CONSTRAINT DF_Categories_NotForPortal DEFAULT (0),
        DisplayIndex     int              NOT NULL CONSTRAINT DF_Categories_DisplayIndex DEFAULT (0),
        CreationDate     datetime2(3)     NOT NULL CONSTRAINT DF_Categories_CreationDate DEFAULT (SYSUTCDATETIME()),
        ModificationDate datetime2(3)     NOT NULL CONSTRAINT DF_Categories_ModificationDate DEFAULT (SYSUTCDATETIME()),
        UserLoginId      nvarchar(100)    NULL,
        RowVersion       rowversion       NOT NULL,
        CONSTRAINT PK_Categories PRIMARY KEY CLUSTERED (Id)
    );
    CREATE UNIQUE NONCLUSTERED INDEX UX_Categories_Name ON dbo.Categories (Name);
END
GO

IF OBJECT_ID(N'dbo.MeasuringUnits', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.MeasuringUnits
    (
        Id               uniqueidentifier NOT NULL CONSTRAINT DF_MeasuringUnits_Id DEFAULT (NEWSEQUENTIALID()),
        Name             nvarchar(100)    NOT NULL,
        Description      nvarchar(300)    NOT NULL CONSTRAINT DF_MeasuringUnits_Description DEFAULT (N''),
        DecimalPlaces    int              NOT NULL CONSTRAINT DF_MeasuringUnits_DecimalPlaces DEFAULT (0),
        CreationDate     datetime2(3)     NOT NULL CONSTRAINT DF_MeasuringUnits_CreationDate DEFAULT (SYSUTCDATETIME()),
        ModificationDate datetime2(3)     NOT NULL CONSTRAINT DF_MeasuringUnits_ModificationDate DEFAULT (SYSUTCDATETIME()),
        UserLoginId      nvarchar(100)    NULL,
        RowVersion       rowversion       NOT NULL,
        CONSTRAINT PK_MeasuringUnits PRIMARY KEY CLUSTERED (Id)
    );
    CREATE UNIQUE NONCLUSTERED INDEX UX_MeasuringUnits_Name ON dbo.MeasuringUnits (Name);
END
GO

IF OBJECT_ID(N'dbo.TaxDefinitions', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TaxDefinitions
    (
        Id               uniqueidentifier NOT NULL CONSTRAINT DF_TaxDefinitions_Id DEFAULT (NEWSEQUENTIALID()),
        Name             nvarchar(300)    NOT NULL,
        [Percent]        decimal(9,4)     NOT NULL CONSTRAINT DF_TaxDefinitions_Percent DEFAULT (0),
        IsStructure      bit              NOT NULL CONSTRAINT DF_TaxDefinitions_IsStructure DEFAULT (0),
        InState          int              NOT NULL CONSTRAINT DF_TaxDefinitions_InState DEFAULT (1),
        CreationDate     datetime2(3)     NOT NULL CONSTRAINT DF_TaxDefinitions_CreationDate DEFAULT (SYSUTCDATETIME()),
        ModificationDate datetime2(3)     NOT NULL CONSTRAINT DF_TaxDefinitions_ModificationDate DEFAULT (SYSUTCDATETIME()),
        UserLoginId      nvarchar(100)    NULL,
        RowVersion       rowversion       NOT NULL,
        CONSTRAINT PK_TaxDefinitions PRIMARY KEY CLUSTERED (Id)
    );
    CREATE UNIQUE NONCLUSTERED INDEX UX_TaxDefinitions_Name ON dbo.TaxDefinitions (Name);
END
GO

IF OBJECT_ID(N'dbo.TaxStructureElements', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TaxStructureElements
    (
        StructureName nvarchar(150) NOT NULL,
        PartName      nvarchar(150) NOT NULL,
        SortOrder     int           NOT NULL CONSTRAINT DF_TaxStructureElements_SortOrder DEFAULT (0),
        CONSTRAINT PK_TaxStructureElements PRIMARY KEY CLUSTERED (StructureName, PartName)
    );
END
GO

IF OBJECT_ID(N'dbo.Items', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Items
    (
        Id                       uniqueidentifier NOT NULL CONSTRAINT DF_Items_Id DEFAULT (NEWSEQUENTIALID()),
        ItemCode                 nvarchar(100)    NOT NULL,
        Barcode                  nvarchar(300)    NOT NULL,
        Name                     nvarchar(300)    NOT NULL,
        SearchCode               nvarchar(300)    NOT NULL CONSTRAINT DF_Items_SearchCode DEFAULT (N''),
        SalesMeasuringUnit       nvarchar(100)    NOT NULL CONSTRAINT DF_Items_SalesMeasuringUnit DEFAULT (N'Qty'),
        PurchaseMeasuringUnit    nvarchar(100)    NOT NULL CONSTRAINT DF_Items_PurchaseMeasuringUnit DEFAULT (N'Qty'),
        ConversionFactor         decimal(18,4)    NOT NULL CONSTRAINT DF_Items_ConversionFactor DEFAULT (1),
        CategoryName             nvarchar(300)    NOT NULL CONSTRAINT DF_Items_CategoryName DEFAULT (N'General'),
        Brand                    nvarchar(300)    NOT NULL CONSTRAINT DF_Items_Brand DEFAULT (N''),
        ItemType                 nvarchar(300)    NOT NULL CONSTRAINT DF_Items_ItemType DEFAULT (N''),
        ItemGroupName            nvarchar(300)    NOT NULL CONSTRAINT DF_Items_ItemGroupName DEFAULT (N''),
        NameInRegionalLanguage   nvarchar(300)    NOT NULL CONSTRAINT DF_Items_NameInRegionalLanguage DEFAULT (N''),
        HSNSAC                   nvarchar(100)    NOT NULL CONSTRAINT DF_Items_HSNSAC DEFAULT (N''),
        KeyWords                 nvarchar(max)    NULL,
        AccessoriesKeyword       nvarchar(max)    NULL,
        Description              nvarchar(max)    NULL,
        DescriptionHTML          nvarchar(max)    NULL,
        PreferredSupplierName    nvarchar(300)    NOT NULL CONSTRAINT DF_Items_PreferredSupplierName DEFAULT (N''),
        DisplayIndex             int              NOT NULL CONSTRAINT DF_Items_DisplayIndex DEFAULT (0),
        CreatedOrder             int              NOT NULL CONSTRAINT DF_Items_CreatedOrder DEFAULT (0),
        SalesPrice               decimal(18,4)    NOT NULL CONSTRAINT DF_Items_SalesPrice DEFAULT (0),
        MRP                      decimal(18,4)    NOT NULL CONSTRAINT DF_Items_MRP DEFAULT (0),
        PurchasePrice            decimal(18,4)    NOT NULL CONSTRAINT DF_Items_PurchasePrice DEFAULT (0),
        LastPurchasePrice        decimal(18,4)    NOT NULL CONSTRAINT DF_Items_LastPurchasePrice DEFAULT (0),
        Stock                    decimal(18,4)    NOT NULL CONSTRAINT DF_Items_Stock DEFAULT (0),
        LowWaterMark             decimal(18,4)    NOT NULL CONSTRAINT DF_Items_LowWaterMark DEFAULT (0),
        MaxQtyInEshop            decimal(18,4)    NOT NULL CONSTRAINT DF_Items_MaxQtyInEshop DEFAULT (0),
        SalesTaxRate             decimal(9,4)     NOT NULL CONSTRAINT DF_Items_SalesTaxRate DEFAULT (0),
        PurchaseTaxRate          decimal(9,4)     NOT NULL CONSTRAINT DF_Items_PurchaseTaxRate DEFAULT (0),
        SalesTaxName             nvarchar(300)    NULL,
        PurchaseTaxName          nvarchar(300)    NULL,
        IsPriceIncludesTax       bit              NOT NULL CONSTRAINT DF_Items_IsPriceIncludesTax DEFAULT (1),
        BatchNumber              nvarchar(300)    NOT NULL CONSTRAINT DF_Items_BatchNumber DEFAULT (N''),
        ExpiryDate               datetime2(3)     NULL,
        HasPicture               bit              NOT NULL CONSTRAINT DF_Items_HasPicture DEFAULT (1),
        PictureFile              nvarchar(1000)   NULL,
        ItemFlags                int              NOT NULL CONSTRAINT DF_Items_ItemFlags DEFAULT (0),
        HasManualBatch           bit              NOT NULL CONSTRAINT DF_Items_HasManualBatch DEFAULT (0),
        CreationDate             datetime2(3)     NOT NULL CONSTRAINT DF_Items_CreationDate DEFAULT (SYSUTCDATETIME()),
        ModificationDate         datetime2(3)     NOT NULL CONSTRAINT DF_Items_ModificationDate DEFAULT (SYSUTCDATETIME()),
        UserLoginId              nvarchar(100)    NULL,
        RowVersion               rowversion       NOT NULL,
        CONSTRAINT PK_Items PRIMARY KEY CLUSTERED (Id)
    );
    CREATE UNIQUE NONCLUSTERED INDEX UX_Items_ItemCode ON dbo.Items (ItemCode);
    CREATE UNIQUE NONCLUSTERED INDEX UX_Items_Barcode ON dbo.Items (Barcode);
    CREATE NONCLUSTERED INDEX IX_Items_Name ON dbo.Items (Name);
    CREATE NONCLUSTERED INDEX IX_Items_SearchCode ON dbo.Items (SearchCode);
END
GO

IF OBJECT_ID(N'dbo.ItemBatchs', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ItemBatchs
    (
        Id               uniqueidentifier NOT NULL CONSTRAINT DF_ItemBatchs_Id DEFAULT (NEWSEQUENTIALID()),
        ItemCode         nvarchar(100)    NOT NULL,
        BatchNumber      nvarchar(300)    NOT NULL,
        ExpiryDate       datetime2(3)     NULL,
        SalesPrice       decimal(18,4)    NOT NULL CONSTRAINT DF_ItemBatchs_SalesPrice DEFAULT (0),
        MRP              decimal(18,4)    NOT NULL CONSTRAINT DF_ItemBatchs_MRP DEFAULT (0),
        Stock            decimal(18,4)    NOT NULL CONSTRAINT DF_ItemBatchs_Stock DEFAULT (0),
        PurchasePrice    decimal(18,4)    NOT NULL CONSTRAINT DF_ItemBatchs_PurchasePrice DEFAULT (0),
        CreationDate     datetime2(3)     NOT NULL CONSTRAINT DF_ItemBatchs_CreationDate DEFAULT (SYSUTCDATETIME()),
        ModificationDate datetime2(3)     NOT NULL CONSTRAINT DF_ItemBatchs_ModificationDate DEFAULT (SYSUTCDATETIME()),
        UserLoginId      nvarchar(100)    NULL,
        RowVersion       rowversion       NOT NULL,
        CONSTRAINT PK_ItemBatchs PRIMARY KEY CLUSTERED (Id)
    );
    CREATE UNIQUE NONCLUSTERED INDEX UX_ItemBatchs_Item_Batch ON dbo.ItemBatchs (ItemCode, BatchNumber);
    CREATE NONCLUSTERED INDEX IX_ItemBatchs_ItemCode ON dbo.ItemBatchs (ItemCode);
END
GO
