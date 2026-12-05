-- =============================================================================
-- 08_StockMovements.sql
-- Model  : StockMovement      (Models/StockMovement.cs)
-- Purpose: Inventory audit log. Every stock change should write one row.
--          MovementType values written by the code today:
--            InitialStock  (ProductsController.Create)
--            StockIn       (InventoryController.AddStock)
--            Sale          (BillingController.CreateBill, negative qty)
--            PurchaseOrder (PurchaseOrdersController.Create)
-- Depends: 02_Products.sql
-- =============================================================================
USE [CarAccessories];
GO

IF OBJECT_ID(N'dbo.StockMovements', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.StockMovements (
        Id              INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_StockMovements PRIMARY KEY,
        ProductId       INT           NOT NULL,
        QuantityChanged INT           NOT NULL,     -- +10 stock in, -1 sale
        MovementType    NVARCHAR(50)  NOT NULL CONSTRAINT DF_StockMovements_MovementType DEFAULT N'StockIn',
        Remarks         NVARCHAR(300) NULL,
        CreatedByStaff  NVARCHAR(100) NULL,
        CreatedAt       DATETIME2     NOT NULL CONSTRAINT DF_StockMovements_CreatedAt    DEFAULT SYSUTCDATETIME(),
        -- NOTE: CASCADE (matches the EF model) means deleting a product deletes its audit history.
        CONSTRAINT FK_StockMovements_Products_ProductId FOREIGN KEY (ProductId) REFERENCES dbo.Products (Id) ON DELETE CASCADE
    );
    CREATE INDEX IX_StockMovements_ProductId ON dbo.StockMovements (ProductId);
END
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_StockMovements_CreatedAt' AND object_id = OBJECT_ID(N'dbo.StockMovements'))
    CREATE INDEX IX_StockMovements_CreatedAt ON dbo.StockMovements (CreatedAt DESC);
GO
