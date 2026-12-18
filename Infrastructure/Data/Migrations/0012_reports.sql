-- SmartPOS migration 0012 — report definitions, groups, sticker sheets (Phase 3 slice 12)
-- SQL Server 2012 safe. Layout / query detail stored as SmartPOSReport XML (same shape as file export).

IF OBJECT_ID(N'dbo.ReportGroups', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ReportGroups
    (
        Id               uniqueidentifier NOT NULL CONSTRAINT DF_ReportGroups_Id DEFAULT (NEWSEQUENTIALID()),
        GroupName        nvarchar(300)    NOT NULL,
        Description      nvarchar(500)    NOT NULL CONSTRAINT DF_ReportGroups_Description DEFAULT (N''),
        IsSystem         bit              NOT NULL CONSTRAINT DF_ReportGroups_IsSystem DEFAULT (0),
        SortOrder        int              NOT NULL CONSTRAINT DF_ReportGroups_SortOrder DEFAULT (0),
        CreationDate     datetime2(3)     NOT NULL CONSTRAINT DF_ReportGroups_CreationDate DEFAULT (SYSUTCDATETIME()),
        ModificationDate datetime2(3)     NOT NULL CONSTRAINT DF_ReportGroups_ModificationDate DEFAULT (SYSUTCDATETIME()),
        UserLoginId      nvarchar(100)    NULL,
        RowVersion       rowversion       NOT NULL,
        CONSTRAINT PK_ReportGroups PRIMARY KEY CLUSTERED (Id)
    );
    CREATE UNIQUE NONCLUSTERED INDEX UX_ReportGroups_GroupName ON dbo.ReportGroups (GroupName);
END
GO

IF OBJECT_ID(N'dbo.ReportDefinitions', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ReportDefinitions
    (
        Id               uniqueidentifier NOT NULL CONSTRAINT DF_ReportDefinitions_Id DEFAULT (NEWSEQUENTIALID()),
        ReportName       nvarchar(300)    NOT NULL,
        Description      nvarchar(500)    NOT NULL CONSTRAINT DF_ReportDefinitions_Description DEFAULT (N''),
        SearchCode       nvarchar(100)    NOT NULL CONSTRAINT DF_ReportDefinitions_SearchCode DEFAULT (N''),
        HotKey           nvarchar(100)    NOT NULL CONSTRAINT DF_ReportDefinitions_HotKey DEFAULT (N''),
        Kind             nvarchar(40)     NOT NULL CONSTRAINT DF_ReportDefinitions_Kind DEFAULT (N'Table'),
        SourceKey        nvarchar(100)    NOT NULL CONSTRAINT DF_ReportDefinitions_SourceKey DEFAULT (N''),
        IsActive         bit              NOT NULL CONSTRAINT DF_ReportDefinitions_IsActive DEFAULT (1),
        IsSystem         bit              NOT NULL CONSTRAINT DF_ReportDefinitions_IsSystem DEFAULT (0),
        IsText           bit              NOT NULL CONSTRAINT DF_ReportDefinitions_IsText DEFAULT (0),
        IsLaser          bit              NOT NULL CONSTRAINT DF_ReportDefinitions_IsLaser DEFAULT (0),
        LastRunDate      datetime2(3)     NULL,
        ReportXml        nvarchar(max)    NOT NULL,
        CreationDate     datetime2(3)     NOT NULL CONSTRAINT DF_ReportDefinitions_CreationDate DEFAULT (SYSUTCDATETIME()),
        ModificationDate datetime2(3)     NOT NULL CONSTRAINT DF_ReportDefinitions_ModificationDate DEFAULT (SYSUTCDATETIME()),
        UserLoginId      nvarchar(100)    NULL,
        RowVersion       rowversion       NOT NULL,
        CONSTRAINT PK_ReportDefinitions PRIMARY KEY CLUSTERED (Id)
    );
    CREATE UNIQUE NONCLUSTERED INDEX UX_ReportDefinitions_ReportName ON dbo.ReportDefinitions (ReportName);
    CREATE NONCLUSTERED INDEX IX_ReportDefinitions_Kind ON dbo.ReportDefinitions (Kind, IsActive);
END
GO

IF OBJECT_ID(N'dbo.StickerSheetSettings', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.StickerSheetSettings
    (
        Id                uniqueidentifier NOT NULL CONSTRAINT DF_StickerSheetSettings_Id DEFAULT (NEWSEQUENTIALID()),
        SettingName       nvarchar(300)    NOT NULL,
        Description       nvarchar(500)    NOT NULL CONSTRAINT DF_StickerSheetSettings_Description DEFAULT (N''),
        DesignName        nvarchar(300)    NOT NULL CONSTRAINT DF_StickerSheetSettings_DesignName DEFAULT (N''),
        TopMargin         decimal(18,4)    NOT NULL CONSTRAINT DF_StickerSheetSettings_TopMargin DEFAULT (0),
        LeftMargin        decimal(18,4)    NOT NULL CONSTRAINT DF_StickerSheetSettings_LeftMargin DEFAULT (0),
        RowGap            decimal(18,4)    NOT NULL CONSTRAINT DF_StickerSheetSettings_RowGap DEFAULT (0),
        ColumnGap         decimal(18,4)    NOT NULL CONSTRAINT DF_StickerSheetSettings_ColumnGap DEFAULT (0),
        BlankStickers     int              NOT NULL CONSTRAINT DF_StickerSheetSettings_BlankStickers DEFAULT (0),
        StickersInOneRow  int              NOT NULL CONSTRAINT DF_StickerSheetSettings_StickersInOneRow DEFAULT (4),
        SeparatePrintJobs bit              NOT NULL CONSTRAINT DF_StickerSheetSettings_SeparatePrintJobs DEFAULT (0),
        AskForBatch       bit              NOT NULL CONSTRAINT DF_StickerSheetSettings_AskForBatch DEFAULT (0),
        PrinterName       nvarchar(300)    NOT NULL CONSTRAINT DF_StickerSheetSettings_PrinterName DEFAULT (N''),
        CreationDate      datetime2(3)     NOT NULL CONSTRAINT DF_StickerSheetSettings_CreationDate DEFAULT (SYSUTCDATETIME()),
        ModificationDate  datetime2(3)     NOT NULL CONSTRAINT DF_StickerSheetSettings_ModificationDate DEFAULT (SYSUTCDATETIME()),
        UserLoginId       nvarchar(100)    NULL,
        RowVersion        rowversion       NOT NULL,
        CONSTRAINT PK_StickerSheetSettings PRIMARY KEY CLUSTERED (Id)
    );
    CREATE UNIQUE NONCLUSTERED INDEX UX_StickerSheetSettings_SettingName ON dbo.StickerSheetSettings (SettingName);
END
GO

IF OBJECT_ID(N'dbo.StickerSheetLines', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.StickerSheetLines
    (
        Id             uniqueidentifier NOT NULL CONSTRAINT DF_StickerSheetLines_Id DEFAULT (NEWSEQUENTIALID()),
        SettingName    nvarchar(300)    NOT NULL,
        LineIndex      int              NOT NULL,
        ItemCode       nvarchar(100)    NOT NULL,
        Quantity       int              NOT NULL CONSTRAINT DF_StickerSheetLines_Quantity DEFAULT (1),
        PackagingDate  datetime2(3)     NULL,
        BatchNumber    nvarchar(100)    NOT NULL CONSTRAINT DF_StickerSheetLines_BatchNumber DEFAULT (N''),
        ExpiryDate     datetime2(3)     NULL,
        StickerField1  nvarchar(300)    NOT NULL CONSTRAINT DF_StickerSheetLines_StickerField1 DEFAULT (N''),
        StickerField2  nvarchar(300)    NOT NULL CONSTRAINT DF_StickerSheetLines_StickerField2 DEFAULT (N''),
        CONSTRAINT PK_StickerSheetLines PRIMARY KEY CLUSTERED (Id)
    );
    CREATE UNIQUE NONCLUSTERED INDEX UX_StickerSheetLines_Setting_Line ON dbo.StickerSheetLines (SettingName, LineIndex);
    CREATE NONCLUSTERED INDEX IX_StickerSheetLines_ItemCode ON dbo.StickerSheetLines (ItemCode);
END
GO
