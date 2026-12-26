-- GRN additional charges kept out of the totals, and "Apply To Supplier Payment" (tutorial D068). Old GRNs keep them in the total.
ALTER TABLE dbo.Grns ADD
    ChargesSeparate BIT NOT NULL CONSTRAINT DF_Grns_ChargesSeparate DEFAULT 0,
    ChargesToSupplier BIT NOT NULL CONSTRAINT DF_Grns_ChargesToSupplier DEFAULT 0;
