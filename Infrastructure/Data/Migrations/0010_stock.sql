-- SmartPOS migration 0010 — stock documents and stock ledger (Phase 3 slice 10)
-- SQL Server 2012 safe. Warehouses already live in 0003_locations.

IF OBJECT_ID(N'dbo.StockDocuments', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.StockDocuments
    (
        Id                   uniqueidentifier NOT NULL CONSTRAINT DF_StockDocuments_Id DEFAULT (NEWSEQUENTIALID()),
        DocumentNumber       nvarchar(100)    NOT NULL,
        DocumentType         nvarchar(40)     NOT NULL,
        DocumentDate         datetime2(3)     NOT NULL,
        BusinessLocationName nvarchar(300)    NOT NULL CONSTRAINT DF_StockDocuments_BusinessLocationName DEFAULT (N''),
        FromWarehouse        nvarchar(300)    NOT NULL CONSTRAINT DF_StockDocuments_FromWarehouse DEFAULT (N''),
        ToWarehouse          nvarchar(300)    NOT NULL CONSTRAINT DF_StockDocuments_ToWarehouse DEFAULT (N''),
        EmployeeName         nvarchar(300)    NOT NULL CONSTRAINT DF_StockDocuments_EmployeeName DEFAULT (N'Admin'),
        Comment              nvarchar(max)    NULL,
        DriverName           nvarchar(300)    NOT NULL CONSTRAINT DF_StockDocuments_DriverName DEFAULT (N''),
        IsContainerTransfer  bit              NOT NULL CONSTRAINT DF_StockDocuments_IsContainerTransfer DEFAULT (0),
        Status               nvarchar(20)     NOT NULL CONSTRAINT DF_StockDocuments_Status DEFAULT (N'Saved'),
        CreationDate         datetime2(3)     NOT NULL CONSTRAINT DF_StockDocuments_CreationDate DEFAULT (SYSUTCDATETIME()),
        ModificationDate     datetime2(3)     NOT NULL CONSTRAINT DF_StockDocuments_ModificationDate DEFAULT (SYSUTCDATETIME()),
        UserLoginId          nvarchar(100)    NULL,
        RowVersion           rowversion       NOT NULL,
        CONSTRAINT PK_StockDocuments PRIMARY KEY CLUSTERED (Id)
    );
    CREATE UNIQUE NONCLUSTERED INDEX UX_StockDocuments_DocumentNumber ON dbo.StockDocuments (DocumentNumber);
    CREATE NONCLUSTERED INDEX IX_StockDocuments_Type_Date ON dbo.StockDocuments (DocumentType, DocumentDate);
END
GO

IF OBJECT_ID(N'dbo.StockDocumentItems', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.StockDocumentItems
    (
        Id             uniqueidentifier NOT NULL CONSTRAINT DF_StockDocumentItems_Id DEFAULT (NEWSEQUENTIALID()),
        DocumentNumber nvarchar(100)    NOT NULL,
        LineIndex      int              NOT NULL,
        ItemCode       nvarchar(100)    NOT NULL,
        Quantity       decimal(18,4)    NOT NULL CONSTRAINT DF_StockDocumentItems_Quantity DEFAULT (0),
        SystemStock    decimal(18,4)    NOT NULL CONSTRAINT DF_StockDocumentItems_SystemStock DEFAULT (0),
        Note           nvarchar(500)    NOT NULL CONSTRAINT DF_StockDocumentItems_Note DEFAULT (N''),
        CONSTRAINT PK_StockDocumentItems PRIMARY KEY CLUSTERED (Id)
    );
    CREATE UNIQUE NONCLUSTERED INDEX UX_StockDocumentItems_Doc_Line ON dbo.StockDocumentItems (DocumentNumber, LineIndex);
    CREATE NONCLUSTERED INDEX IX_StockDocumentItems_ItemCode ON dbo.StockDocumentItems (ItemCode);
END
GO

IF OBJECT_ID(N'dbo.StockTransactions', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.StockTransactions
    (
        Id               uniqueidentifier NOT NULL CONSTRAINT DF_StockTransactions_Id DEFAULT (NEWSEQUENTIALID()),
        MoveDate         datetime2(3)     NOT NULL,
        ItemCode         nvarchar(100)    NOT NULL,
        Quantity         decimal(18,4)    NOT NULL,
        Narration        nvarchar(500)    NOT NULL CONSTRAINT DF_StockTransactions_Narration DEFAULT (N''),
        WarehouseName    nvarchar(300)    NOT NULL CONSTRAINT DF_StockTransactions_WarehouseName DEFAULT (N''),
        DocumentType     nvarchar(100)    NOT NULL CONSTRAINT DF_StockTransactions_DocumentType DEFAULT (N''),
        DocumentNumber   nvarchar(100)    NOT NULL CONSTRAINT DF_StockTransactions_DocumentNumber DEFAULT (N''),
        CreationDate     datetime2(3)     NOT NULL CONSTRAINT DF_StockTransactions_CreationDate DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT PK_StockTransactions PRIMARY KEY CLUSTERED (Id)
    );
    CREATE NONCLUSTERED INDEX IX_StockTransactions_Item_Date ON dbo.StockTransactions (ItemCode, MoveDate);
    CREATE NONCLUSTERED INDEX IX_StockTransactions_Warehouse ON dbo.StockTransactions (WarehouseName, MoveDate);
    CREATE NONCLUSTERED INDEX IX_StockTransactions_Document ON dbo.StockTransactions (DocumentNumber, DocumentType);
END
GO
