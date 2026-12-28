-- SmartPOS migration 0037 - P1b printing: Printer Settings (the report format of each document type, one setting per business
-- location) and Additional Receipt Printers (extra copies of a bill on their own printer). Empty at first: the application
-- writes the two system settings (Default_Laser, Default_Text) and one setting for each location when it finds none.
-- The empty mirror tables of the original (PrinterSettings, AdditionalReceiptses, from migration 0014) are not used: these are SmartPOS's own.
-- SQL Server 2012 safe.

IF OBJECT_ID(N'dbo.PrinterSetting', N'U') IS NULL
    CREATE TABLE dbo.PrinterSetting
    (
        Id          uniqueidentifier NOT NULL CONSTRAINT PK_PrinterSetting PRIMARY KEY,
        Name        nvarchar(200)    NOT NULL,
        IsSystem    bit              NOT NULL CONSTRAINT DF_PrinterSetting_IsSystem DEFAULT (0),
        SortOrder   int              NOT NULL CONSTRAINT DF_PrinterSetting_SortOrder DEFAULT (0)
    );

IF OBJECT_ID(N'dbo.PrinterSettingFormat', N'U') IS NULL
    CREATE TABLE dbo.PrinterSettingFormat
    (
        PrinterSettingId uniqueidentifier NOT NULL,
        DocumentType     nvarchar(200)    NOT NULL,
        ReportFormat     nvarchar(400)    NOT NULL CONSTRAINT DF_PrinterSettingFormat_ReportFormat DEFAULT (N''),
        CONSTRAINT PK_PrinterSettingFormat PRIMARY KEY (PrinterSettingId, DocumentType),
        CONSTRAINT FK_PrinterSettingFormat_Setting FOREIGN KEY (PrinterSettingId) REFERENCES dbo.PrinterSetting (Id) ON DELETE CASCADE
    );

IF OBJECT_ID(N'dbo.AdditionalReceiptPrinter', N'U') IS NULL
    CREATE TABLE dbo.AdditionalReceiptPrinter
    (
        Id                          uniqueidentifier NOT NULL CONSTRAINT PK_AdditionalReceiptPrinter PRIMARY KEY,
        Name                        nvarchar(200)    NOT NULL,
        IsActive                    bit              NOT NULL CONSTRAINT DF_AdditionalReceiptPrinter_IsActive DEFAULT (1),
        PrinterName                 nvarchar(400)    NOT NULL CONSTRAINT DF_AdditionalReceiptPrinter_Printer DEFAULT (N''),
        PrintFormat                 nvarchar(400)    NOT NULL CONSTRAINT DF_AdditionalReceiptPrinter_Format DEFAULT (N''),
        PrintCount                  int              NOT NULL CONSTRAINT DF_AdditionalReceiptPrinter_Count DEFAULT (1),
        IsPrintAsToken              bit              NOT NULL CONSTRAINT DF_AdditionalReceiptPrinter_Token DEFAULT (0),
        IsPrintedWithInvoice        bit              NOT NULL CONSTRAINT DF_AdditionalReceiptPrinter_Invoice DEFAULT (0),
        IsPrintedWithEstimate       bit              NOT NULL CONSTRAINT DF_AdditionalReceiptPrinter_Estimate DEFAULT (0),
        IsPrintedWithAdvanceBooking bit              NOT NULL CONSTRAINT DF_AdditionalReceiptPrinter_Booking DEFAULT (0),
        SortOrder                   int              NOT NULL CONSTRAINT DF_AdditionalReceiptPrinter_SortOrder DEFAULT (0)
    );

-- No foreign key: the locations are rewritten as a whole, and a setting is deleted only after the check in the application.
IF COL_LENGTH(N'dbo.BusinessLocations', N'PrinterSettingId') IS NULL
    ALTER TABLE dbo.BusinessLocations ADD PrinterSettingId uniqueidentifier NULL;
