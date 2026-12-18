-- SmartPOS migration 0013 — Set-Up misc (cheques, graphs, generic lists, extras) (Phase 3 slice 13)
-- SQL Server 2012 safe. AppSettings already live in dbo.ConfigSettings (0001).

IF OBJECT_ID(N'dbo.Cheques', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Cheques
    (
        Id                 uniqueidentifier NOT NULL CONSTRAINT DF_Cheques_Id DEFAULT (NEWSEQUENTIALID()),
        BusinessLocation   nvarchar(300)    NOT NULL,
        CustomerName       nvarchar(300)    NOT NULL,
        ChequeNumber       nvarchar(100)    NOT NULL,
        ChequeDate         datetime2(3)     NOT NULL,
        ChequeAmount       decimal(18,4)    NOT NULL,
        ReceivedBankName   nvarchar(300)    NOT NULL CONSTRAINT DF_Cheques_ReceivedBankName DEFAULT (N''),
        InvoiceNumber      nvarchar(100)    NOT NULL CONSTRAINT DF_Cheques_InvoiceNumber DEFAULT (N''),
        ChequeStatus       nvarchar(100)    NOT NULL CONSTRAINT DF_Cheques_ChequeStatus DEFAULT (N'Received'),
        DepositedBankName  nvarchar(300)    NOT NULL CONSTRAINT DF_Cheques_DepositedBankName DEFAULT (N''),
        LastUpdatedDate    datetime2(3)     NOT NULL,
        Note               nvarchar(max)    NULL,
        CreationDate       datetime2(3)     NOT NULL CONSTRAINT DF_Cheques_CreationDate DEFAULT (SYSUTCDATETIME()),
        ModificationDate   datetime2(3)     NOT NULL CONSTRAINT DF_Cheques_ModificationDate DEFAULT (SYSUTCDATETIME()),
        UserLoginId        nvarchar(100)    NULL,
        RowVersion         rowversion       NOT NULL,
        CONSTRAINT PK_Cheques PRIMARY KEY CLUSTERED (Id)
    );
    CREATE NONCLUSTERED INDEX IX_Cheques_ChequeNumber ON dbo.Cheques (ChequeNumber);
    CREATE NONCLUSTERED INDEX IX_Cheques_Status ON dbo.Cheques (ChequeStatus, ChequeDate);
END
GO

IF OBJECT_ID(N'dbo.Graphs', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Graphs
    (
        Id               uniqueidentifier NOT NULL CONSTRAINT DF_Graphs_Id DEFAULT (NEWSEQUENTIALID()),
        GraphName        nvarchar(300)    NOT NULL,
        SearchCode       nvarchar(100)    NOT NULL CONSTRAINT DF_Graphs_SearchCode DEFAULT (N''),
        HotKey           nvarchar(100)    NOT NULL CONSTRAINT DF_Graphs_HotKey DEFAULT (N''),
        SourceKey        nvarchar(100)    NOT NULL,
        ChartType        nvarchar(100)    NOT NULL,
        GraphGroup       nvarchar(300)    NOT NULL CONSTRAINT DF_Graphs_GraphGroup DEFAULT (N'All'),
        Description      nvarchar(500)    NOT NULL CONSTRAINT DF_Graphs_Description DEFAULT (N''),
        LastRunDate      datetime2(3)     NULL,
        RunCount         int              NOT NULL CONSTRAINT DF_Graphs_RunCount DEFAULT (0),
        LastUpdateDate   datetime2(3)     NOT NULL CONSTRAINT DF_Graphs_LastUpdateDate DEFAULT (SYSUTCDATETIME()),
        CreationDate     datetime2(3)     NOT NULL CONSTRAINT DF_Graphs_CreationDate DEFAULT (SYSUTCDATETIME()),
        IsActive         bit              NOT NULL CONSTRAINT DF_Graphs_IsActive DEFAULT (1),
        CreatorName      nvarchar(100)    NOT NULL CONSTRAINT DF_Graphs_CreatorName DEFAULT (N'Admin'),
        ModificationDate datetime2(3)     NOT NULL CONSTRAINT DF_Graphs_ModificationDate DEFAULT (SYSUTCDATETIME()),
        UserLoginId      nvarchar(100)    NULL,
        RowVersion       rowversion       NOT NULL,
        CONSTRAINT PK_Graphs PRIMARY KEY CLUSTERED (Id)
    );
    CREATE UNIQUE NONCLUSTERED INDEX UX_Graphs_GraphName ON dbo.Graphs (GraphName);
END
GO

IF OBJECT_ID(N'dbo.SetUpTableRows', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SetUpTableRows
    (
        Id        uniqueidentifier NOT NULL CONSTRAINT DF_SetUpTableRows_Id DEFAULT (NEWSEQUENTIALID()),
        TableName nvarchar(100)    NOT NULL,
        RowIndex  int              NOT NULL,
        RowXml    nvarchar(max)    NOT NULL,
        CONSTRAINT PK_SetUpTableRows PRIMARY KEY CLUSTERED (Id)
    );
    CREATE UNIQUE NONCLUSTERED INDEX UX_SetUpTableRows_Table_Row ON dbo.SetUpTableRows (TableName, RowIndex);
    CREATE NONCLUSTERED INDEX IX_SetUpTableRows_TableName ON dbo.SetUpTableRows (TableName);
END
GO

IF OBJECT_ID(N'dbo.SetUpExtras', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SetUpExtras
    (
        Bucket  nvarchar(50)  NOT NULL,
        EntryKey nvarchar(400) NOT NULL,
        Text1  nvarchar(500) NOT NULL CONSTRAINT DF_SetUpExtras_Text1 DEFAULT (N''),
        Text2  nvarchar(500) NOT NULL CONSTRAINT DF_SetUpExtras_Text2 DEFAULT (N''),
        Number1 decimal(18,4) NOT NULL CONSTRAINT DF_SetUpExtras_Number1 DEFAULT (0),
        Number2 decimal(18,4) NOT NULL CONSTRAINT DF_SetUpExtras_Number2 DEFAULT (0),
        Number3 decimal(18,4) NOT NULL CONSTRAINT DF_SetUpExtras_Number3 DEFAULT (0),
        CONSTRAINT PK_SetUpExtras PRIMARY KEY CLUSTERED (Bucket, EntryKey)
    );
END
GO

IF OBJECT_ID(N'dbo.SetUpNumberSeries', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SetUpNumberSeries
    (
        TableName nvarchar(100) NOT NULL,
        NextValue int           NOT NULL CONSTRAINT DF_SetUpNumberSeries_NextValue DEFAULT (1),
        CONSTRAINT PK_SetUpNumberSeries PRIMARY KEY CLUSTERED (TableName)
    );
END
GO
