-- Pay Now: Additional Charges (Freight, Packing) and Additional Tax of a sales invoice (tutorials D090, D004).
ALTER TABLE dbo.SalesInvoices ADD
    Freight DECIMAL(18,2) NOT NULL CONSTRAINT DF_SalesInvoices_Freight DEFAULT 0,
    Packing DECIMAL(18,2) NOT NULL CONSTRAINT DF_SalesInvoices_Packing DEFAULT 0,
    AdditionalTaxName NVARCHAR(100) NOT NULL CONSTRAINT DF_SalesInvoices_AdditionalTaxName DEFAULT N'',
    AdditionalTax DECIMAL(18,2) NOT NULL CONSTRAINT DF_SalesInvoices_AdditionalTax DEFAULT 0;
