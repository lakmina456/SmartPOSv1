-- GRN "Discount Amount": a discount that does not change the purchase price (tutorial D130).
ALTER TABLE dbo.Grns ADD PaymentDiscount DECIMAL(18,2) NOT NULL CONSTRAINT DF_Grns_PaymentDiscount DEFAULT 0;
