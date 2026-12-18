-- SmartPOS migration 0005 — customers (Phase 3 slice 5)
-- CustomerGroups + Customers. SQL Server 2012 safe.

IF OBJECT_ID(N'dbo.CustomerGroups', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CustomerGroups
    (
        Id                   uniqueidentifier NOT NULL CONSTRAINT DF_CustomerGroups_Id DEFAULT (NEWSEQUENTIALID()),
        Name                 nvarchar(300)    NOT NULL,
        Description          nvarchar(500)    NOT NULL CONSTRAINT DF_CustomerGroups_Description DEFAULT (N''),
        PriceDiscountPercent decimal(9,4)     NOT NULL CONSTRAINT DF_CustomerGroups_PriceDiscountPercent DEFAULT (0),
        CreationDate         datetime2(3)     NOT NULL CONSTRAINT DF_CustomerGroups_CreationDate DEFAULT (SYSUTCDATETIME()),
        ModificationDate     datetime2(3)     NOT NULL CONSTRAINT DF_CustomerGroups_ModificationDate DEFAULT (SYSUTCDATETIME()),
        UserLoginId          nvarchar(100)    NULL,
        RowVersion           rowversion       NOT NULL,
        CONSTRAINT PK_CustomerGroups PRIMARY KEY CLUSTERED (Id)
    );
    CREATE UNIQUE NONCLUSTERED INDEX UX_CustomerGroups_Name ON dbo.CustomerGroups (Name);
END
GO

IF OBJECT_ID(N'dbo.Customers', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Customers
    (
        Id                              uniqueidentifier NOT NULL CONSTRAINT DF_Customers_Id DEFAULT (NEWSEQUENTIALID()),
        CustomerCode                    nvarchar(100)    NOT NULL,
        Name                            nvarchar(300)    NOT NULL,
        FirstName                       nvarchar(150)    NOT NULL CONSTRAINT DF_Customers_FirstName DEFAULT (N''),
        LastName                        nvarchar(150)    NOT NULL CONSTRAINT DF_Customers_LastName DEFAULT (N''),
        DisplayName                     nvarchar(300)    NOT NULL CONSTRAINT DF_Customers_DisplayName DEFAULT (N''),
        SearchCode                      nvarchar(300)    NOT NULL CONSTRAINT DF_Customers_SearchCode DEFAULT (N''),
        GroupName                       nvarchar(300)    NOT NULL CONSTRAINT DF_Customers_GroupName DEFAULT (N'Retail'),
        Mobile                          nvarchar(100)    NOT NULL CONSTRAINT DF_Customers_Mobile DEFAULT (N''),
        Telephone                       nvarchar(100)    NOT NULL CONSTRAINT DF_Customers_Telephone DEFAULT (N''),
        Email                           nvarchar(300)    NOT NULL CONSTRAINT DF_Customers_Email DEFAULT (N''),
        IsActive                        bit              NOT NULL CONSTRAINT DF_Customers_IsActive DEFAULT (1),
        CreditLimit                     decimal(18,4)    NOT NULL CONSTRAINT DF_Customers_CreditLimit DEFAULT (0),
        UseSystemDefaultCreditLimit     bit              NOT NULL CONSTRAINT DF_Customers_UseSystemDefaultCreditLimit DEFAULT (1),
        StoreCredit                     decimal(18,4)    NOT NULL CONSTRAINT DF_Customers_StoreCredit DEFAULT (0),
        AdvanceAmount                   decimal(18,4)    NOT NULL CONSTRAINT DF_Customers_AdvanceAmount DEFAULT (0),
        OpeningBalance                  decimal(18,4)    NOT NULL CONSTRAINT DF_Customers_OpeningBalance DEFAULT (0),
        BirthDate                       datetime2(3)     NULL,
        AnniversaryDate                 datetime2(3)     NULL,
        VatNo                           nvarchar(100)    NOT NULL CONSTRAINT DF_Customers_VatNo DEFAULT (N''),
        CstNo                           nvarchar(100)    NOT NULL CONSTRAINT DF_Customers_CstNo DEFAULT (N''),
        TinNo                           nvarchar(100)    NOT NULL CONSTRAINT DF_Customers_TinNo DEFAULT (N''),
        PanNo                           nvarchar(100)    NOT NULL CONSTRAINT DF_Customers_PanNo DEFAULT (N''),
        GstNo                           nvarchar(100)    NOT NULL CONSTRAINT DF_Customers_GstNo DEFAULT (N''),
        IsLoyaltyEnrolled               bit              NOT NULL CONSTRAINT DF_Customers_IsLoyaltyEnrolled DEFAULT (0),
        LoyaltyNumber                   nvarchar(100)    NOT NULL CONSTRAINT DF_Customers_LoyaltyNumber DEFAULT (N''),
        EnrollmentDate                  datetime2(3)     NULL,
        ReferredBy                      nvarchar(300)    NOT NULL CONSTRAINT DF_Customers_ReferredBy DEFAULT (N''),
        LoyaltyToReferrerOnEveryInvoice bit              NOT NULL CONSTRAINT DF_Customers_LoyaltyToReferrerOnEveryInvoice DEFAULT (0),
        Address1                        nvarchar(300)    NOT NULL CONSTRAINT DF_Customers_Address1 DEFAULT (N''),
        Address2                        nvarchar(300)    NOT NULL CONSTRAINT DF_Customers_Address2 DEFAULT (N''),
        City                            nvarchar(300)    NOT NULL CONSTRAINT DF_Customers_City DEFAULT (N''),
        State                           nvarchar(300)    NOT NULL CONSTRAINT DF_Customers_State DEFAULT (N''),
        Zip                             nvarchar(100)    NOT NULL CONSTRAINT DF_Customers_Zip DEFAULT (N''),
        Country                         nvarchar(300)    NOT NULL CONSTRAINT DF_Customers_Country DEFAULT (N''),
        BillingAddress1                 nvarchar(300)    NOT NULL CONSTRAINT DF_Customers_BillingAddress1 DEFAULT (N''),
        BillingAddress2                 nvarchar(300)    NOT NULL CONSTRAINT DF_Customers_BillingAddress2 DEFAULT (N''),
        BillingCity                     nvarchar(300)    NOT NULL CONSTRAINT DF_Customers_BillingCity DEFAULT (N''),
        BillingState                    nvarchar(300)    NOT NULL CONSTRAINT DF_Customers_BillingState DEFAULT (N''),
        BillingZip                      nvarchar(100)    NOT NULL CONSTRAINT DF_Customers_BillingZip DEFAULT (N''),
        BillingCountry                  nvarchar(300)    NOT NULL CONSTRAINT DF_Customers_BillingCountry DEFAULT (N''),
        BillingTelephone                nvarchar(100)    NOT NULL CONSTRAINT DF_Customers_BillingTelephone DEFAULT (N''),
        BillingMobile                   nvarchar(100)    NOT NULL CONSTRAINT DF_Customers_BillingMobile DEFAULT (N''),
        BillingEmail                    nvarchar(300)    NOT NULL CONSTRAINT DF_Customers_BillingEmail DEFAULT (N''),
        BillingGstNo                    nvarchar(100)    NOT NULL CONSTRAINT DF_Customers_BillingGstNo DEFAULT (N''),
        BusinessLocationName            nvarchar(300)    NOT NULL CONSTRAINT DF_Customers_BusinessLocationName DEFAULT (N''),
        CreatedBy                       nvarchar(100)    NOT NULL CONSTRAINT DF_Customers_CreatedBy DEFAULT (N''),
        CustomerSince                   datetime2(3)     NOT NULL CONSTRAINT DF_Customers_CustomerSince DEFAULT (SYSUTCDATETIME()),
        CreationDate                    datetime2(3)     NOT NULL CONSTRAINT DF_Customers_CreationDate DEFAULT (SYSUTCDATETIME()),
        ModificationDate                datetime2(3)     NOT NULL CONSTRAINT DF_Customers_ModificationDate DEFAULT (SYSUTCDATETIME()),
        UserLoginId                     nvarchar(100)    NULL,
        RowVersion                      rowversion       NOT NULL,
        CONSTRAINT PK_Customers PRIMARY KEY CLUSTERED (Id)
    );
    CREATE UNIQUE NONCLUSTERED INDEX UX_Customers_CustomerCode ON dbo.Customers (CustomerCode);
    CREATE UNIQUE NONCLUSTERED INDEX UX_Customers_Name ON dbo.Customers (Name);
    CREATE NONCLUSTERED INDEX IX_Customers_Mobile ON dbo.Customers (Mobile);
    CREATE NONCLUSTERED INDEX IX_Customers_LoyaltyNumber ON dbo.Customers (LoyaltyNumber);
END
GO
