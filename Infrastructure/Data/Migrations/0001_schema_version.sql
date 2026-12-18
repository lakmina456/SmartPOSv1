-- SmartPOS migration 0001 — SchemaVersion + ConfigSettings
-- SQL Server 2012 (compat 110) safe: no DROP IF EXISTS / CREATE OR ALTER / JSON / STRING_AGG.

IF OBJECT_ID(N'dbo.SchemaVersion', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SchemaVersion
    (
        Version     int            NOT NULL,
        Name        nvarchar(200)  NOT NULL,
        AppliedOn   datetime2(3)   NOT NULL CONSTRAINT DF_SchemaVersion_AppliedOn DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT PK_SchemaVersion PRIMARY KEY CLUSTERED (Version)
    );
END
GO

IF OBJECT_ID(N'dbo.ConfigSettings', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ConfigSettings
    (
        Id               uniqueidentifier NOT NULL CONSTRAINT DF_ConfigSettings_Id DEFAULT (NEWSEQUENTIALID()),
        SettingName      nvarchar(300)    NOT NULL,
        SettingValue     nvarchar(max)    NULL,
        CreationDate     datetime2(3)     NOT NULL CONSTRAINT DF_ConfigSettings_CreationDate DEFAULT (SYSUTCDATETIME()),
        ModificationDate datetime2(3)     NOT NULL CONSTRAINT DF_ConfigSettings_ModificationDate DEFAULT (SYSUTCDATETIME()),
        UserLoginId      nvarchar(100)    NULL,
        RowVersion       rowversion       NOT NULL,
        CONSTRAINT PK_ConfigSettings PRIMARY KEY CLUSTERED (Id)
    );

    CREATE UNIQUE NONCLUSTERED INDEX UX_ConfigSettings_SettingName
        ON dbo.ConfigSettings (SettingName);
END
GO
