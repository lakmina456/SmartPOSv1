-- "Invoice Sales Commission Amount" of a sales invoice (tutorial D442).
ALTER TABLE dbo.SalesInvoices ADD SalesCommission DECIMAL(18,2) NOT NULL CONSTRAINT DF_SalesInvoices_SalesCommission DEFAULT 0;
