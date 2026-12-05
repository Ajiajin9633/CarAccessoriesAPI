-- =============================================================================
-- 11_PurchaseOrders.sql
-- Model  : PurchaseOrder      (Models/PurchaseOrder.cs)
-- Purpose: Purchase order / goods-received header. Today every PO is created
--          with Status='Received' and stock is added immediately.
--          TotalAmount = Subtotal + ShippingCharges + OtherCharges - DiscountAmount
-- Depends: 10_Vendors.sql
-- NOTE   : MISSING from the original CarAccessoriesDB_Schema.sql.
-- =============================================================================
USE [CarAccessories];
GO

IF OBJECT_ID(N'dbo.PurchaseOrders', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PurchaseOrders (
        Id              INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_PurchaseOrders PRIMARY KEY,
        PoNumber        NVARCHAR(50)  NOT NULL,     -- PO-yyyyMMdd-0001
        VendorId        INT           NOT NULL,
        VendorName      NVARCHAR(200) NOT NULL,     -- snapshot of vendor name
        OrderDate       DATETIME2     NOT NULL,
        ReceivedDate    DATETIME2     NULL,
        Status          NVARCHAR(50)  NOT NULL CONSTRAINT DF_PurchaseOrders_Status          DEFAULT N'Received', -- Received | Pending | Cancelled
        Subtotal        DECIMAL(18,2) NOT NULL CONSTRAINT DF_PurchaseOrders_Subtotal        DEFAULT 0,
        ShippingCharges DECIMAL(18,2) NOT NULL CONSTRAINT DF_PurchaseOrders_ShippingCharges DEFAULT 0,
        OtherCharges    DECIMAL(18,2) NOT NULL CONSTRAINT DF_PurchaseOrders_OtherCharges    DEFAULT 0,
        DiscountAmount  DECIMAL(18,2) NOT NULL CONSTRAINT DF_PurchaseOrders_DiscountAmount  DEFAULT 0,
        TotalAmount     DECIMAL(18,2) NOT NULL CONSTRAINT DF_PurchaseOrders_TotalAmount     DEFAULT 0,
        Notes           NVARCHAR(500) NULL,
        CreatedByStaff  NVARCHAR(100) NOT NULL CONSTRAINT DF_PurchaseOrders_CreatedByStaff  DEFAULT N'Admin',
        StockAdded      BIT           NOT NULL CONSTRAINT DF_PurchaseOrders_StockAdded      DEFAULT 0,
        CreatedAt       DATETIME2     NOT NULL CONSTRAINT DF_PurchaseOrders_CreatedAt       DEFAULT SYSUTCDATETIME(),
        -- NO ACTION (= EF Restrict): a vendor with POs cannot be hard-deleted; the API deactivates it instead
        CONSTRAINT FK_PurchaseOrders_Vendors_VendorId FOREIGN KEY (VendorId) REFERENCES dbo.Vendors (Id)
    );
    CREATE INDEX IX_PurchaseOrders_VendorId ON dbo.PurchaseOrders (VendorId);
END
GO

IF COL_LENGTH(N'dbo.PurchaseOrders', N'Subtotal')        IS NULL ALTER TABLE dbo.PurchaseOrders ADD Subtotal        DECIMAL(18,2) NOT NULL CONSTRAINT DF_PurchaseOrders_Subtotal        DEFAULT 0;
IF COL_LENGTH(N'dbo.PurchaseOrders', N'ShippingCharges') IS NULL ALTER TABLE dbo.PurchaseOrders ADD ShippingCharges DECIMAL(18,2) NOT NULL CONSTRAINT DF_PurchaseOrders_ShippingCharges DEFAULT 0;
IF COL_LENGTH(N'dbo.PurchaseOrders', N'OtherCharges')    IS NULL ALTER TABLE dbo.PurchaseOrders ADD OtherCharges    DECIMAL(18,2) NOT NULL CONSTRAINT DF_PurchaseOrders_OtherCharges    DEFAULT 0;
IF COL_LENGTH(N'dbo.PurchaseOrders', N'DiscountAmount')  IS NULL ALTER TABLE dbo.PurchaseOrders ADD DiscountAmount  DECIMAL(18,2) NOT NULL CONSTRAINT DF_PurchaseOrders_DiscountAmount  DEFAULT 0;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_PurchaseOrders_PoNumber' AND object_id = OBJECT_ID(N'dbo.PurchaseOrders'))
    CREATE INDEX IX_PurchaseOrders_PoNumber ON dbo.PurchaseOrders (PoNumber);
GO
