-- SmartPOS migration 0002 — users / employees / access (Phase 3 slice 2)
-- SQL Server 2012 safe. Slim columns matching SmartPOS models (original names where kept).

IF OBJECT_ID(N'dbo.LoginGroups', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.LoginGroups
    (
        Id               uniqueidentifier NOT NULL CONSTRAINT DF_LoginGroups_Id DEFAULT (NEWSEQUENTIALID()),
        Name             nvarchar(300)    NOT NULL,
        CreationDate     datetime2(3)     NOT NULL CONSTRAINT DF_LoginGroups_CreationDate DEFAULT (SYSUTCDATETIME()),
        ModificationDate datetime2(3)     NOT NULL CONSTRAINT DF_LoginGroups_ModificationDate DEFAULT (SYSUTCDATETIME()),
        UserLoginId      nvarchar(100)    NULL,
        RowVersion       rowversion       NOT NULL,
        CONSTRAINT PK_LoginGroups PRIMARY KEY CLUSTERED (Id)
    );
    CREATE UNIQUE NONCLUSTERED INDEX UX_LoginGroups_Name ON dbo.LoginGroups (Name);
END
GO

IF OBJECT_ID(N'dbo.Employees', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Employees
    (
        Id                          uniqueidentifier NOT NULL CONSTRAINT DF_Employees_Id DEFAULT (NEWSEQUENTIALID()),
        EmployeeCode                nvarchar(100)    NOT NULL,
        FirstName                   nvarchar(300)    NOT NULL CONSTRAINT DF_Employees_FirstName DEFAULT (N''),
        MiddleName                  nvarchar(300)    NOT NULL CONSTRAINT DF_Employees_MiddleName DEFAULT (N''),
        LastName                    nvarchar(300)    NOT NULL CONSTRAINT DF_Employees_LastName DEFAULT (N''),
        SearchCode                  nvarchar(300)    NOT NULL CONSTRAINT DF_Employees_SearchCode DEFAULT (N''),
        DateOfBirth                 datetime2(3)     NULL,
        MaritalStatus               nvarchar(100)    NOT NULL CONSTRAINT DF_Employees_MaritalStatus DEFAULT (N''),
        Gender                      nvarchar(50)     NOT NULL CONSTRAINT DF_Employees_Gender DEFAULT (N''),
        DateOfJoining               datetime2(3)     NOT NULL CONSTRAINT DF_Employees_DateOfJoining DEFAULT (SYSUTCDATETIME()),
        BusinessLocationName        nvarchar(300)    NOT NULL CONSTRAINT DF_Employees_BusinessLocationName DEFAULT (N''),
        Department                  nvarchar(300)    NOT NULL CONSTRAINT DF_Employees_Department DEFAULT (N''),
        Designation                 nvarchar(300)    NOT NULL CONSTRAINT DF_Employees_Designation DEFAULT (N''),
        CanRequestReportsBySms      bit              NOT NULL CONSTRAINT DF_Employees_CanRequestReportsBySms DEFAULT (0),
        CanApproveAccessBySms       bit              NOT NULL CONSTRAINT DF_Employees_CanApproveAccessBySms DEFAULT (0),
        NotAnEmployee               bit              NOT NULL CONSTRAINT DF_Employees_NotAnEmployee DEFAULT (0),
        CanHaveAppointment          bit              NOT NULL CONSTRAINT DF_Employees_CanHaveAppointment DEFAULT (0),
        CanBeAttachedToAppointment  bit              NOT NULL CONSTRAINT DF_Employees_CanBeAttachedToAppointment DEFAULT (1),
        UserName                    nvarchar(300)    NOT NULL CONSTRAINT DF_Employees_UserName DEFAULT (N''),
        PasswordHash                nvarchar(500)    NOT NULL CONSTRAINT DF_Employees_PasswordHash DEFAULT (N''),
        IsActive                    bit              NOT NULL CONSTRAINT DF_Employees_IsActive DEFAULT (1),
        NeedsAdministratorPermission bit             NOT NULL CONSTRAINT DF_Employees_NeedsAdministratorPermission DEFAULT (0),
        Address1                    nvarchar(300)    NOT NULL CONSTRAINT DF_Employees_Address1 DEFAULT (N''),
        Address2                    nvarchar(300)    NOT NULL CONSTRAINT DF_Employees_Address2 DEFAULT (N''),
        City                        nvarchar(300)    NOT NULL CONSTRAINT DF_Employees_City DEFAULT (N''),
        State                       nvarchar(300)    NOT NULL CONSTRAINT DF_Employees_State DEFAULT (N''),
        Country                     nvarchar(300)    NOT NULL CONSTRAINT DF_Employees_Country DEFAULT (N''),
        Zip                         nvarchar(100)    NOT NULL CONSTRAINT DF_Employees_Zip DEFAULT (N''),
        Telephone                   nvarchar(100)    NOT NULL CONSTRAINT DF_Employees_Telephone DEFAULT (N''),
        Fax                         nvarchar(100)    NOT NULL CONSTRAINT DF_Employees_Fax DEFAULT (N''),
        Mobile                      nvarchar(100)    NOT NULL CONSTRAINT DF_Employees_Mobile DEFAULT (N''),
        Email                       nvarchar(300)    NOT NULL CONSTRAINT DF_Employees_Email DEFAULT (N''),
        Website                     nvarchar(300)    NOT NULL CONSTRAINT DF_Employees_Website DEFAULT (N''),
        WorkShift                   nvarchar(300)    NOT NULL CONSTRAINT DF_Employees_WorkShift DEFAULT (N''),
        HourRate                    decimal(18,4)    NOT NULL CONSTRAINT DF_Employees_HourRate DEFAULT (0),
        SalesCommissionPercent      decimal(9,4)     NOT NULL CONSTRAINT DF_Employees_SalesCommissionPercent DEFAULT (0),
        CommissionQuickPosition     nvarchar(100)    NOT NULL CONSTRAINT DF_Employees_CommissionQuickPosition DEFAULT (N''),
        ApplyCommissionByCalculation bit             NOT NULL CONSTRAINT DF_Employees_ApplyCommissionByCalculation DEFAULT (0),
        HasLimitedSpotDiscount      bit              NOT NULL CONSTRAINT DF_Employees_HasLimitedSpotDiscount DEFAULT (0),
        MaximumSpotDiscountPercent  decimal(9,4)     NOT NULL CONSTRAINT DF_Employees_MaximumSpotDiscountPercent DEFAULT (0),
        Qualification               nvarchar(500)    NOT NULL CONSTRAINT DF_Employees_Qualification DEFAULT (N''),
        CreationDate                datetime2(3)     NOT NULL CONSTRAINT DF_Employees_CreationDate DEFAULT (SYSUTCDATETIME()),
        ModificationDate            datetime2(3)     NOT NULL CONSTRAINT DF_Employees_ModificationDate DEFAULT (SYSUTCDATETIME()),
        UserLoginId                 nvarchar(100)    NULL,
        RowVersion                  rowversion       NOT NULL,
        CONSTRAINT PK_Employees PRIMARY KEY CLUSTERED (Id)
    );
    CREATE UNIQUE NONCLUSTERED INDEX UX_Employees_EmployeeCode ON dbo.Employees (EmployeeCode);
    CREATE NONCLUSTERED INDEX IX_Employees_UserName ON dbo.Employees (UserName);
END
GO

IF OBJECT_ID(N'dbo.Logins', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Logins
    (
        Id               uniqueidentifier NOT NULL CONSTRAINT DF_Logins_Id DEFAULT (NEWSEQUENTIALID()),
        Login            nvarchar(300)    NOT NULL,
        PasswordHash     nvarchar(500)    NOT NULL CONSTRAINT DF_Logins_PasswordHash DEFAULT (N''),
        IsActive         bit              NOT NULL CONSTRAINT DF_Logins_IsActive DEFAULT (1),
        IsSuperUser      bit              NOT NULL CONSTRAINT DF_Logins_IsSuperUser DEFAULT (0),
        LoginGroupName   nvarchar(300)    NOT NULL CONSTRAINT DF_Logins_LoginGroupName DEFAULT (N''),
        EmployeeCode     nvarchar(100)    NOT NULL CONSTRAINT DF_Logins_EmployeeCode DEFAULT (N''),
        CreationDate     datetime2(3)     NOT NULL CONSTRAINT DF_Logins_CreationDate DEFAULT (SYSUTCDATETIME()),
        ModificationDate datetime2(3)     NOT NULL CONSTRAINT DF_Logins_ModificationDate DEFAULT (SYSUTCDATETIME()),
        UserLoginId      nvarchar(100)    NULL,
        RowVersion       rowversion       NOT NULL,
        CONSTRAINT PK_Logins PRIMARY KEY CLUSTERED (Id)
    );
    CREATE UNIQUE NONCLUSTERED INDEX UX_Logins_Login ON dbo.Logins (Login);
    CREATE NONCLUSTERED INDEX IX_Logins_EmployeeCode ON dbo.Logins (EmployeeCode);
END
GO

IF OBJECT_ID(N'dbo.AccessRights', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.AccessRights
    (
        Id                     uniqueidentifier NOT NULL CONSTRAINT DF_AccessRights_Id DEFAULT (NEWSEQUENTIALID()),
        Login                  nvarchar(300)    NOT NULL CONSTRAINT DF_AccessRights_Login DEFAULT (N''),
        LoginGroup             nvarchar(300)    NOT NULL CONSTRAINT DF_AccessRights_LoginGroup DEFAULT (N''),
        ComputerName           nvarchar(300)    NOT NULL CONSTRAINT DF_AccessRights_ComputerName DEFAULT (N''),
        ComputerGroupName      nvarchar(300)    NOT NULL CONSTRAINT DF_AccessRights_ComputerGroupName DEFAULT (N''),
        FunctionalityName      nvarchar(300)    NOT NULL,
        FunctionalityGroupName nvarchar(300)    NOT NULL CONSTRAINT DF_AccessRights_FunctionalityGroupName DEFAULT (N''),
        Allowed                bit              NOT NULL CONSTRAINT DF_AccessRights_Allowed DEFAULT (1),
        CreationDate           datetime2(3)     NOT NULL CONSTRAINT DF_AccessRights_CreationDate DEFAULT (SYSUTCDATETIME()),
        ModificationDate       datetime2(3)     NOT NULL CONSTRAINT DF_AccessRights_ModificationDate DEFAULT (SYSUTCDATETIME()),
        UserLoginId            nvarchar(100)    NULL,
        RowVersion             rowversion       NOT NULL,
        CONSTRAINT PK_AccessRights PRIMARY KEY CLUSTERED (Id)
    );
    -- SQL Server index key limit is 900 bytes; nvarchar(300) alone is 600 bytes.
    CREATE NONCLUSTERED INDEX IX_AccessRights_Functionality
        ON dbo.AccessRights (FunctionalityName);
END
GO
