-- SmartPOS migration 0036 — fields of Add / Edit Business Location that were shown and edited but never stored, so they were
-- lost at the next start: File Setting (tutorial D366) and the registration numbers. Empty / off for existing locations.
-- SQL Server 2012 safe.

IF COL_LENGTH(N'dbo.BusinessLocations', N'SaveInvoiceAsFile') IS NULL
BEGIN
    ALTER TABLE dbo.BusinessLocations ADD
        SaveInvoiceAsFile           bit            NOT NULL CONSTRAINT DF_BusinessLocations_SaveInvoiceAsFile DEFAULT (0),
        InvoiceReportFormat         nvarchar(200)  NOT NULL CONSTRAINT DF_BusinessLocations_InvoiceReportFormat DEFAULT (N''),
        InvoiceFilePathTemplate     nvarchar(400)  NOT NULL CONSTRAINT DF_BusinessLocations_InvoiceFilePath DEFAULT (N''),
        SaveSalesReturnAsFile       bit            NOT NULL CONSTRAINT DF_BusinessLocations_SaveReturnAsFile DEFAULT (0),
        SalesReturnReportFormat     nvarchar(200)  NOT NULL CONSTRAINT DF_BusinessLocations_ReturnReportFormat DEFAULT (N''),
        SalesReturnFilePathTemplate nvarchar(400)  NOT NULL CONSTRAINT DF_BusinessLocations_ReturnFilePath DEFAULT (N''),
        EsicNo                      nvarchar(100)  NOT NULL CONSTRAINT DF_BusinessLocations_EsicNo DEFAULT (N''),
        LbtNo                       nvarchar(100)  NOT NULL CONSTRAINT DF_BusinessLocations_LbtNo DEFAULT (N''),
        CstNo                       nvarchar(100)  NOT NULL CONSTRAINT DF_BusinessLocations_CstNo DEFAULT (N''),
        PtRegistrationNo            nvarchar(100)  NOT NULL CONSTRAINT DF_BusinessLocations_PtRegistrationNo DEFAULT (N''),
        Fax                         nvarchar(100)  NOT NULL CONSTRAINT DF_BusinessLocations_Fax DEFAULT (N''),
        ServiceTaxNo                nvarchar(100)  NOT NULL CONSTRAINT DF_BusinessLocations_ServiceTaxNo DEFAULT (N''),
        UdyamRegNo                  nvarchar(100)  NOT NULL CONSTRAINT DF_BusinessLocations_UdyamRegNo DEFAULT (N''),
        FssaiNo                     nvarchar(100)  NOT NULL CONSTRAINT DF_BusinessLocations_FssaiNo DEFAULT (N'');
END
GO
