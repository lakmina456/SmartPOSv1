-- The unsaved bill on each computer's billing screen, brought back after a restart or a crash.
IF OBJECT_ID(N'dbo.OpenBills', N'U') IS NULL
    CREATE TABLE dbo.OpenBills
    (
        ComputerName nvarchar(100) NOT NULL CONSTRAINT PK_OpenBills PRIMARY KEY,
        Bill         nvarchar(max) NOT NULL,
        SavedAt      datetime2(3)  NOT NULL CONSTRAINT DF_OpenBills_SavedAt DEFAULT (SYSUTCDATETIME())
    );
