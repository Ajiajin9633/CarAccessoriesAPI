-- =============================================================================
-- 12_PurchaseOrderItems.sql
-- Model  : PurchaseOrderItem  (Models/PurchaseOrderItem.cs)
-- Purpose: PO line items. On save, for each line with a ProductId the API does:
--            Products.StockQuantity += Quantity
--            Products.CostPrice      = UnitCostPrice
--            Products.Price          = NewSellingPrice (if > 0)
--            + one StockMovements row (MovementType = 'PurchaseOrder')
-- Depends: 02_Products.sql, 11_PurchaseOrders.sql
-- NOTE   : MISSING from the original CarAccessoriesDB_Schema.sql.
-- =============================================================================
USE [CarAccessories];
GO

IF OBJECT_ID(N'dbo.PurchaseOrderItems', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PurchaseOrderItems (
        Id              INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_PurchaseOrderItems PRIMARY KEY,
        PurchaseOrderId INT           NOT NULL,
        ProductId       INT           NULL,
        ItemName        NVARCHAR(200) NOT NULL,
        ItemType        NVARCHAR(50)  NOT NULL CONSTRAINT DF_PurchaseOrderItems_ItemType DEFAULT N'Accessory', -- Accessory | UsedCar
        Quantity        INT           NOT NULL CONSTRAINT DF_PurchaseOrderItems_Quantity DEFAULT 1,
        UnitCostPrice   DECIMAL(18,2) NOT NULL,
        NewSellingPrice DECIMAL(18,2) NULL,
        TotalCost       DECIMAL(18,2) NOT NULL,
        CONSTRAINT FK_PurchaseOrderItems_PurchaseOrders_PurchaseOrderId FOREIGN KEY (PurchaseOrderId) REFERENCES dbo.PurchaseOrders (Id) ON DELETE CASCADE,
        CONSTRAINT FK_PurchaseOrderItems_Products_ProductId             FOREIGN KEY (ProductId)       REFERENCES dbo.Products (Id)       ON DELETE SET NULL
    );
    CREATE INDEX IX_PurchaseOrderItems_PurchaseOrderId ON dbo.PurchaseOrderItems (PurchaseOrderId);
    CREATE INDEX IX_PurchaseOrderItems_ProductId       ON dbo.PurchaseOrderItems (ProductId);
END
GO

IF COL_LENGTH(N'dbo.PurchaseOrderItems', N'NewSellingPrice') IS NULL
    ALTER TABLE dbo.PurchaseOrderItems ADD NewSellingPrice DECIMAL(18,2) NULL;
GO
