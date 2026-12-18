-- SmartPOS migration 0003 — business locations, cash registers, warehouses (Phase 3 slice 3)
-- SQL Server 2012 safe.

IF OBJECT_ID(N'dbo.BusinessLocations', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.BusinessLocations
    (
        Id                          uniqueidentifier NOT NULL CONSTRAINT DF_BusinessLocations_Id DEFAULT (NEWSEQUENTIALID()),
        LocationName                nvarchar(300)    NOT NULL,
        DocumentPrefix              nvarchar(100)    NOT NULL CONSTRAINT DF_BusinessLocations_DocumentPrefix DEFAULT (N''),
        DocumentStartNumber         int              NOT NULL CONSTRAINT DF_BusinessLocations_DocumentStartNumber DEFAULT (1),
        TinNo                       nvarchar(100)    NOT NULL CONSTRAINT DF_BusinessLocations_TinNo DEFAULT (N''),
        CompanyName                 nvarchar(300)    NOT NULL CONSTRAINT DF_BusinessLocations_CompanyName DEFAULT (N''),
        Address1                    nvarchar(300)    NOT NULL CONSTRAINT DF_BusinessLocations_Address1 DEFAULT (N''),
        Address2                    nvarchar(300)    NOT NULL CONSTRAINT DF_BusinessLocations_Address2 DEFAULT (N''),
        City                        nvarchar(300)    NOT NULL CONSTRAINT DF_BusinessLocations_City DEFAULT (N''),
        Phone                       nvarchar(100)    NOT NULL CONSTRAINT DF_BusinessLocations_Phone DEFAULT (N''),
        State                       nvarchar(300)    NOT NULL CONSTRAINT DF_BusinessLocations_State DEFAULT (N''),
        Country                     nvarchar(300)    NOT NULL CONSTRAINT DF_BusinessLocations_Country DEFAULT (N''),
        Pin                         nvarchar(100)    NOT NULL CONSTRAINT DF_BusinessLocations_Pin DEFAULT (N''),
        Mobile                      nvarchar(100)    NOT NULL CONSTRAINT DF_BusinessLocations_Mobile DEFAULT (N''),
        Email                       nvarchar(300)    NOT NULL CONSTRAINT DF_BusinessLocations_Email DEFAULT (N''),
        Website                     nvarchar(300)    NOT NULL CONSTRAINT DF_BusinessLocations_Website DEFAULT (N''),
        LocationTinNo               nvarchar(100)    NOT NULL CONSTRAINT DF_BusinessLocations_LocationTinNo DEFAULT (N''),
        GstNo                       nvarchar(100)    NOT NULL CONSTRAINT DF_BusinessLocations_GstNo DEFAULT (N''),
        DefaultWarehouse            nvarchar(300)    NOT NULL CONSTRAINT DF_BusinessLocations_DefaultWarehouse DEFAULT (N''),
        TermsAndConditions          nvarchar(max)    NULL,
        EnableEmail                 bit              NOT NULL CONSTRAINT DF_BusinessLocations_EnableEmail DEFAULT (0),
        PrintSecondReceipt          bit              NOT NULL CONSTRAINT DF_BusinessLocations_PrintSecondReceipt DEFAULT (0),
        AskToPrintSecondReceipt     bit              NOT NULL CONSTRAINT DF_BusinessLocations_AskToPrintSecondReceipt DEFAULT (0),
        SecondReceiptPrinter        nvarchar(300)    NOT NULL CONSTRAINT DF_BusinessLocations_SecondReceiptPrinter DEFAULT (N''),
        SecondReceiptFormat         nvarchar(300)    NOT NULL CONSTRAINT DF_BusinessLocations_SecondReceiptFormat DEFAULT (N''),
        SecondReceiptCount          int              NOT NULL CONSTRAINT DF_BusinessLocations_SecondReceiptCount DEFAULT (1),
        MoveStockOfDeletedInvoices  bit              NOT NULL CONSTRAINT DF_BusinessLocations_MoveStockOfDeletedInvoices DEFAULT (0),
        DeletedInvoiceWarehouse     nvarchar(300)    NOT NULL CONSTRAINT DF_BusinessLocations_DeletedInvoiceWarehouse DEFAULT (N''),
        SortOrder                   int              NOT NULL CONSTRAINT DF_BusinessLocations_SortOrder DEFAULT (0),
        CreationDate                datetime2(3)     NOT NULL CONSTRAINT DF_BusinessLocations_CreationDate DEFAULT (SYSUTCDATETIME()),
        ModificationDate            datetime2(3)     NOT NULL CONSTRAINT DF_BusinessLocations_ModificationDate DEFAULT (SYSUTCDATETIME()),
        UserLoginId                 nvarchar(100)    NULL,
        RowVersion                  rowversion       NOT NULL,
        CONSTRAINT PK_BusinessLocations PRIMARY KEY CLUSTERED (Id)
    );
    CREATE UNIQUE NONCLUSTERED INDEX UX_BusinessLocations_LocationName ON dbo.BusinessLocations (LocationName);
    CREATE UNIQUE NONCLUSTERED INDEX UX_BusinessLocations_DocumentPrefix ON dbo.BusinessLocations (DocumentPrefix);
END
GO

IF OBJECT_ID(N'dbo.CashRegisters', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CashRegisters
    (
        Id                   uniqueidentifier NOT NULL CONSTRAINT DF_CashRegisters_Id DEFAULT (NEWSEQUENTIALID()),
        BusinessLocationId   uniqueidentifier NOT NULL,
        Name                 nvarchar(300)    NOT NULL,
        Prefix               nvarchar(50)     NOT NULL CONSTRAINT DF_CashRegisters_Prefix DEFAULT (N''),
        Login                nvarchar(300)    NOT NULL CONSTRAINT DF_CashRegisters_Login DEFAULT (N''),
        Cash                 decimal(18,4)    NOT NULL CONSTRAINT DF_CashRegisters_Cash DEFAULT (0),
        ChequeCount          int              NOT NULL CONSTRAINT DF_CashRegisters_ChequeCount DEFAULT (0),
        ChequeAmount         decimal(18,4)    NOT NULL CONSTRAINT DF_CashRegisters_ChequeAmount DEFAULT (0),
        FoodCouponAmount     decimal(18,4)    NOT NULL CONSTRAINT DF_CashRegisters_FoodCouponAmount DEFAULT (0),
        IsInUse              bit              NOT NULL CONSTRAINT DF_CashRegisters_IsInUse DEFAULT (1),
        IsAdjustment         bit              NOT NULL CONSTRAINT DF_CashRegisters_IsAdjustment DEFAULT (0),
        IsLimitedItem        bit              NOT NULL CONSTRAINT DF_CashRegisters_IsLimitedItem DEFAULT (0),
        SortOrder            int              NOT NULL CONSTRAINT DF_CashRegisters_SortOrder DEFAULT (0),
        CreationDate         datetime2(3)     NOT NULL CONSTRAINT DF_CashRegisters_CreationDate DEFAULT (SYSUTCDATETIME()),
        ModificationDate     datetime2(3)     NOT NULL CONSTRAINT DF_CashRegisters_ModificationDate DEFAULT (SYSUTCDATETIME()),
        UserLoginId          nvarchar(100)    NULL,
        RowVersion           rowversion       NOT NULL,
        CONSTRAINT PK_CashRegisters PRIMARY KEY CLUSTERED (Id),
        CONSTRAINT FK_CashRegisters_BusinessLocations
            FOREIGN KEY (BusinessLocationId) REFERENCES dbo.BusinessLocations (Id)
    );
    CREATE UNIQUE NONCLUSTERED INDEX UX_CashRegisters_Location_Name
        ON dbo.CashRegisters (BusinessLocationId, Name);
END
GO

IF OBJECT_ID(N'dbo.Warehouses', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Warehouses
    (
        Id                       uniqueidentifier NOT NULL CONSTRAINT DF_Warehouses_Id DEFAULT (NEWSEQUENTIALID()),
        Name                     nvarchar(300)    NOT NULL,
        BusinessLocationName     nvarchar(300)    NOT NULL CONSTRAINT DF_Warehouses_BusinessLocationName DEFAULT (N''),
        IsDefaultWarehouse       bit              NOT NULL CONSTRAINT DF_Warehouses_IsDefaultWarehouse DEFAULT (0),
        IsUsedForStockCorrection bit              NOT NULL CONSTRAINT DF_Warehouses_IsUsedForStockCorrection DEFAULT (0),
        IsActive                 bit              NOT NULL CONSTRAINT DF_Warehouses_IsActive DEFAULT (1),
        IsTransitWarehouse       bit              NOT NULL CONSTRAINT DF_Warehouses_IsTransitWarehouse DEFAULT (0),
        CreationDate             datetime2(3)     NOT NULL CONSTRAINT DF_Warehouses_CreationDate DEFAULT (SYSUTCDATETIME()),
        ModificationDate         datetime2(3)     NOT NULL CONSTRAINT DF_Warehouses_ModificationDate DEFAULT (SYSUTCDATETIME()),
        UserLoginId              nvarchar(100)    NULL,
        RowVersion               rowversion       NOT NULL,
        CONSTRAINT PK_Warehouses PRIMARY KEY CLUSTERED (Id)
    );
    CREATE UNIQUE NONCLUSTERED INDEX UX_Warehouses_Name ON dbo.Warehouses (Name);
END
GO

IF OBJECT_ID(N'dbo.DocumentNumberSeries', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DocumentNumberSeries
    (
        Series           nvarchar(50)  NOT NULL,
        Prefix           nvarchar(50)  NOT NULL,
        NextValue        bigint        NOT NULL CONSTRAINT DF_DocumentNumberSeries_NextValue DEFAULT (1),
        ModificationDate datetime2(3)  NOT NULL CONSTRAINT DF_DocumentNumberSeries_ModificationDate DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT PK_DocumentNumberSeries PRIMARY KEY CLUSTERED (Series, Prefix)
    );
END
GO
