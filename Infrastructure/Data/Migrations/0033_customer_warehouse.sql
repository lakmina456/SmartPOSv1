-- Allow To Associate Customer With Warehouse (tutorial D139): the customer's code on a warehouse.
IF COL_LENGTH(N'dbo.Warehouses', N'CustomerCode') IS NULL
    ALTER TABLE dbo.Warehouses ADD CustomerCode nvarchar(50) NOT NULL CONSTRAINT DF_Warehouses_CustomerCode DEFAULT (N'');
