-- =============================================================================
-- 02_Products.sql
-- Model  : Product            (Models/Product.cs)
-- Purpose: Rate master for car accessories AND used cars (ItemType decides).
-- Used by: ProductsController, InventoryController, BillingController (stock
--          decrement), PurchaseOrdersController (stock + cost/price update).
-- =============================================================================
USE [CarAccessories];
GO

IF OBJECT_ID(N'dbo.Products', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Products (
        Id            INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Products PRIMARY KEY,
        Name          NVARCHAR(200)  NOT NULL,
        Category      NVARCHAR(100)  NOT NULL CONSTRAINT DF_Products_Category      DEFAULT N'Interior',  -- Interior | Exterior | Electronics | Lighting | Safety | Used Cars | Others
        ItemType      NVARCHAR(50)   NOT NULL CONSTRAINT DF_Products_ItemType      DEFAULT N'Accessory', -- Accessory | UsedCar
        Price         DECIMAL(18,2)  NOT NULL,                                                           -- selling price (INR)
        CostPrice     DECIMAL(18,2)  NOT NULL,                                                           -- last purchase cost
        StockQuantity INT            NOT NULL CONSTRAINT DF_Products_StockQuantity DEFAULT 0,
        MinStockAlert INT            NOT NULL CONSTRAINT DF_Products_MinStockAlert DEFAULT 5,
        ImageUrl      NVARCHAR(MAX)  NULL,                                                               -- primary image (/uploads/...)
        ImageUrlsJson NVARCHAR(MAX)  NULL,                                                               -- JSON array of image URLs (gallery)
        Description   NVARCHAR(1000) NULL,
        Brand         NVARCHAR(100)  NULL,
        IsActive      BIT            NOT NULL CONSTRAINT DF_Products_IsActive      DEFAULT 1,
        CreatedAt     DATETIME2      NOT NULL CONSTRAINT DF_Products_CreatedAt     DEFAULT SYSUTCDATETIME()
    );
END
GO

-- Upgrade older databases (created from the original CarAccessoriesDB_Schema.sql)
IF COL_LENGTH(N'dbo.Products', N'ImageUrlsJson') IS NULL
    ALTER TABLE dbo.Products ADD ImageUrlsJson NVARCHAR(MAX) NULL;
GO
-- Original script used NVARCHAR(500); the model is unbounded (gallery / data URLs can be long)
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Products') AND name = N'ImageUrl' AND max_length <> -1)
    ALTER TABLE dbo.Products ALTER COLUMN ImageUrl NVARCHAR(MAX) NULL;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Products_Category_ItemType' AND object_id = OBJECT_ID(N'dbo.Products'))
    CREATE INDEX IX_Products_Category_ItemType ON dbo.Products (Category, ItemType);
GO
