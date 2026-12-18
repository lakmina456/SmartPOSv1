-- SmartPOS migration 0009 — suppliers, GRNs, supplier payments (Phase 3 slice 9)
-- SQL Server 2012 safe.

IF OBJECT_ID(N'dbo.Suppliers', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Suppliers
    (
        Id                 uniqueidentifier NOT NULL CONSTRAINT DF_Suppliers_Id DEFAULT (NEWSEQUENTIALID()),
        SupplierCode       nvarchar(100)    NOT NULL,
        Name               nvarchar(300)    NOT NULL,
        SearchCode         nvarchar(300)    NOT NULL CONSTRAINT DF_Suppliers_SearchCode DEFAULT (N''),
        DisplayName        nvarchar(300)    NOT NULL CONSTRAINT DF_Suppliers_DisplayName DEFAULT (N''),
        FirstName          nvarchar(150)    NOT NULL CONSTRAINT DF_Suppliers_FirstName DEFAULT (N''),
        LastName           nvarchar(150)    NOT NULL CONSTRAINT DF_Suppliers_LastName DEFAULT (N''),
        VatNo              nvarchar(100)    NOT NULL CONSTRAINT DF_Suppliers_VatNo DEFAULT (N''),
        CstNo              nvarchar(100)    NOT NULL CONSTRAINT DF_Suppliers_CstNo DEFAULT (N''),
        TinNo              nvarchar(100)    NOT NULL CONSTRAINT DF_Suppliers_TinNo DEFAULT (N''),
        PanNo              nvarchar(100)    NOT NULL CONSTRAINT DF_Suppliers_PanNo DEFAULT (N''),
        GstNo              nvarchar(100)    NOT NULL CONSTRAINT DF_Suppliers_GstNo DEFAULT (N''),
        Mobile             nvarchar(100)    NOT NULL CONSTRAINT DF_Suppliers_Mobile DEFAULT (N''),
        Telephone          nvarchar(100)    NOT NULL CONSTRAINT DF_Suppliers_Telephone DEFAULT (N''),
        Fax                nvarchar(100)    NOT NULL CONSTRAINT DF_Suppliers_Fax DEFAULT (N''),
        Email              nvarchar(300)    NOT NULL CONSTRAINT DF_Suppliers_Email DEFAULT (N''),
        Website            nvarchar(300)    NOT NULL CONSTRAINT DF_Suppliers_Website DEFAULT (N''),
        Address1           nvarchar(300)    NOT NULL CONSTRAINT DF_Suppliers_Address1 DEFAULT (N''),
        Address2           nvarchar(300)    NOT NULL CONSTRAINT DF_Suppliers_Address2 DEFAULT (N''),
        City               nvarchar(300)    NOT NULL CONSTRAINT DF_Suppliers_City DEFAULT (N''),
        State              nvarchar(300)    NOT NULL CONSTRAINT DF_Suppliers_State DEFAULT (N''),
        Country            nvarchar(300)    NOT NULL CONSTRAINT DF_Suppliers_Country DEFAULT (N''),
        Zip                nvarchar(100)    NOT NULL CONSTRAINT DF_Suppliers_Zip DEFAULT (N''),
        PaymentTermsDays   int              NOT NULL CONSTRAINT DF_Suppliers_PaymentTermsDays DEFAULT (0),
        IsActive           bit              NOT NULL CONSTRAINT DF_Suppliers_IsActive DEFAULT (1),
        IsPreferred        bit              NOT NULL CONSTRAINT DF_Suppliers_IsPreferred DEFAULT (0),
        AdvanceAmount      decimal(18,4)    NOT NULL CONSTRAINT DF_Suppliers_AdvanceAmount DEFAULT (0),
        OpeningBalance     decimal(18,4)    NOT NULL CONSTRAINT DF_Suppliers_OpeningBalance DEFAULT (0),
        OtherPendingAmount decimal(18,4)    NOT NULL CONSTRAINT DF_Suppliers_OtherPendingAmount DEFAULT (0),
        CreationDate       datetime2(3)     NOT NULL CONSTRAINT DF_Suppliers_CreationDate DEFAULT (SYSUTCDATETIME()),
        ModificationDate   datetime2(3)     NOT NULL CONSTRAINT DF_Suppliers_ModificationDate DEFAULT (SYSUTCDATETIME()),
        UserLoginId        nvarchar(100)    NULL,
        RowVersion         rowversion       NOT NULL,
        CONSTRAINT PK_Suppliers PRIMARY KEY CLUSTERED (Id)
    );
    CREATE UNIQUE NONCLUSTERED INDEX UX_Suppliers_SupplierCode ON dbo.Suppliers (SupplierCode);
    CREATE UNIQUE NONCLUSTERED INDEX UX_Suppliers_Name ON dbo.Suppliers (Name);
END
GO

IF OBJECT_ID(N'dbo.Grns', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Grns
    (
        Id                    uniqueidentifier NOT NULL CONSTRAINT DF_Grns_Id DEFAULT (NEWSEQUENTIALID()),
        GrnNumber             nvarchar(100)    NOT NULL,
        GrnDate               datetime2(3)     NOT NULL,
        ReceivedOn            datetime2(3)     NOT NULL,
        BusinessLocationName  nvarchar(300)    NOT NULL CONSTRAINT DF_Grns_BusinessLocationName DEFAULT (N''),
        WarehouseName         nvarchar(300)    NOT NULL CONSTRAINT DF_Grns_WarehouseName DEFAULT (N''),
        SupplierCode          nvarchar(100)    NULL,
        SupplierInvoiceNumber nvarchar(300)    NOT NULL CONSTRAINT DF_Grns_SupplierInvoiceNumber DEFAULT (N''),
        SupplierInvoiceDate   datetime2(3)     NULL,
        PaymentTermsDays      int              NOT NULL CONSTRAINT DF_Grns_PaymentTermsDays DEFAULT (0),
        ReceivingEmployee     nvarchar(300)    NOT NULL CONSTRAINT DF_Grns_ReceivingEmployee DEFAULT (N''),
        Note                  nvarchar(max)    NULL,
        InvoiceDiscountAmount decimal(18,4)    NOT NULL CONSTRAINT DF_Grns_InvoiceDiscountAmount DEFAULT (0),
        AdditionalCharges     decimal(18,4)    NOT NULL CONSTRAINT DF_Grns_AdditionalCharges DEFAULT (0),
        RoundOff              decimal(18,4)    NOT NULL CONSTRAINT DF_Grns_RoundOff DEFAULT (0),
        SupplierAdvanceUsed   decimal(18,4)    NOT NULL CONSTRAINT DF_Grns_SupplierAdvanceUsed DEFAULT (0),
        IsPaymentByCash       bit              NOT NULL CONSTRAINT DF_Grns_IsPaymentByCash DEFAULT (0),
        CashRegisterName      nvarchar(300)    NOT NULL CONSTRAINT DF_Grns_CashRegisterName DEFAULT (N''),
        Status                nvarchar(20)     NOT NULL CONSTRAINT DF_Grns_Status DEFAULT (N'Saved'),
        PaidAmount            decimal(18,4)    NOT NULL CONSTRAINT DF_Grns_PaidAmount DEFAULT (0),
        CreationDate          datetime2(3)     NOT NULL CONSTRAINT DF_Grns_CreationDate DEFAULT (SYSUTCDATETIME()),
        ModificationDate      datetime2(3)     NOT NULL CONSTRAINT DF_Grns_ModificationDate DEFAULT (SYSUTCDATETIME()),
        UserLoginId           nvarchar(100)    NULL,
        RowVersion            rowversion       NOT NULL,
        CONSTRAINT PK_Grns PRIMARY KEY CLUSTERED (Id)
    );
    CREATE UNIQUE NONCLUSTERED INDEX UX_Grns_GrnNumber ON dbo.Grns (GrnNumber);
    CREATE NONCLUSTERED INDEX IX_Grns_SupplierCode ON dbo.Grns (SupplierCode);
    CREATE NONCLUSTERED INDEX IX_Grns_Status ON dbo.Grns (Status, GrnDate);
END
GO

IF OBJECT_ID(N'dbo.GrnItems', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.GrnItems
    (
        Id                     uniqueidentifier NOT NULL CONSTRAINT DF_GrnItems_Id DEFAULT (NEWSEQUENTIALID()),
        GrnNumber              nvarchar(100)    NOT NULL,
        LineIndex              int              NOT NULL,
        ItemCode               nvarchar(100)    NOT NULL,
        Quantity               decimal(18,4)    NOT NULL CONSTRAINT DF_GrnItems_Quantity DEFAULT (0),
        UnitPriceBeforeTax     decimal(18,4)    NOT NULL CONSTRAINT DF_GrnItems_UnitPriceBeforeTax DEFAULT (0),
        ItemDiscountPercent    decimal(9,4)     NOT NULL CONSTRAINT DF_GrnItems_ItemDiscountPercent DEFAULT (0),
        InvoiceDiscountPercent decimal(9,4)     NOT NULL CONSTRAINT DF_GrnItems_InvoiceDiscountPercent DEFAULT (0),
        ChargesSharePerUnit    decimal(18,4)    NOT NULL CONSTRAINT DF_GrnItems_ChargesSharePerUnit DEFAULT (0),
        SalesPrice             decimal(18,4)    NOT NULL CONSTRAINT DF_GrnItems_SalesPrice DEFAULT (0),
        MRP                    decimal(18,4)    NOT NULL CONSTRAINT DF_GrnItems_MRP DEFAULT (0),
        TaxRate                decimal(9,4)     NOT NULL CONSTRAINT DF_GrnItems_TaxRate DEFAULT (0),
        TaxLabel               nvarchar(300)    NULL,
        CONSTRAINT PK_GrnItems PRIMARY KEY CLUSTERED (Id)
    );
    CREATE UNIQUE NONCLUSTERED INDEX UX_GrnItems_Grn_Line ON dbo.GrnItems (GrnNumber, LineIndex);
    CREATE NONCLUSTERED INDEX IX_GrnItems_ItemCode ON dbo.GrnItems (ItemCode);
END
GO

IF OBJECT_ID(N'dbo.SupplierPayments', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SupplierPayments
    (
        Id                   uniqueidentifier NOT NULL CONSTRAINT DF_SupplierPayments_Id DEFAULT (NEWSEQUENTIALID()),
        PaymentNumber        nvarchar(100)    NOT NULL,
        PaymentDate          datetime2(3)     NOT NULL,
        SupplierCode         nvarchar(100)    NOT NULL,
        Amount               decimal(18,4)    NOT NULL,
        Mode                 nvarchar(100)    NOT NULL,
        CashRegisterName     nvarchar(300)    NOT NULL CONSTRAINT DF_SupplierPayments_CashRegisterName DEFAULT (N''),
        Narration            nvarchar(500)    NOT NULL CONSTRAINT DF_SupplierPayments_Narration DEFAULT (N''),
        AdvanceAmount        decimal(18,4)    NOT NULL CONSTRAINT DF_SupplierPayments_AdvanceAmount DEFAULT (0),
        OtherPendingCleared  decimal(18,4)    NOT NULL CONSTRAINT DF_SupplierPayments_OtherPendingCleared DEFAULT (0),
        Creator              nvarchar(100)    NOT NULL CONSTRAINT DF_SupplierPayments_Creator DEFAULT (N'Admin'),
        BusinessLocationName nvarchar(300)    NOT NULL CONSTRAINT DF_SupplierPayments_BusinessLocationName DEFAULT (N''),
        ChequeNumber         nvarchar(100)    NOT NULL CONSTRAINT DF_SupplierPayments_ChequeNumber DEFAULT (N''),
        BankName             nvarchar(300)    NOT NULL CONSTRAINT DF_SupplierPayments_BankName DEFAULT (N''),
        CreationDate         datetime2(3)     NOT NULL CONSTRAINT DF_SupplierPayments_CreationDate DEFAULT (SYSUTCDATETIME()),
        ModificationDate     datetime2(3)     NOT NULL CONSTRAINT DF_SupplierPayments_ModificationDate DEFAULT (SYSUTCDATETIME()),
        UserLoginId          nvarchar(100)    NULL,
        RowVersion           rowversion       NOT NULL,
        CONSTRAINT PK_SupplierPayments PRIMARY KEY CLUSTERED (Id)
    );
    CREATE UNIQUE NONCLUSTERED INDEX UX_SupplierPayments_PaymentNumber ON dbo.SupplierPayments (PaymentNumber);
    CREATE NONCLUSTERED INDEX IX_SupplierPayments_SupplierCode ON dbo.SupplierPayments (SupplierCode);
END
GO

IF OBJECT_ID(N'dbo.SupplierPaymentAllocations', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SupplierPaymentAllocations
    (
        PaymentNumber nvarchar(100) NOT NULL,
        GrnNumber     nvarchar(100) NOT NULL,
        Amount        decimal(18,4) NOT NULL,
        CONSTRAINT PK_SupplierPaymentAllocations PRIMARY KEY CLUSTERED (PaymentNumber, GrnNumber)
    );
END
GO
