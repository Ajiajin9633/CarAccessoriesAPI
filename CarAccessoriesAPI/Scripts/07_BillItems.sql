-- =============================================================================
-- 07_BillItems.sql
-- Model  : BillItem           (Models/BillItem.cs)
-- Purpose: Invoice line items. One line = a product, a used car or a wash
--          service. ItemType drives the revenue split in reports.
-- Depends: 02_Products.sql, 03_CarWashServices.sql, 06_Bills.sql
-- =============================================================================
USE [CarAccessories];
GO

IF OBJECT_ID(N'dbo.BillItems', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.BillItems (
        Id               INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_BillItems PRIMARY KEY,
        BillId           INT           NOT NULL,
        ProductId        INT           NULL,
        CarWashServiceId INT           NULL,
        ItemType         NVARCHAR(50)  NOT NULL CONSTRAINT DF_BillItems_ItemType DEFAULT N'Product', -- Product | Accessory | CarWash | UsedCar
        ItemName         NVARCHAR(200) NOT NULL,
        UnitPrice        DECIMAL(18,2) NOT NULL,
        Quantity         INT           NOT NULL CONSTRAINT DF_BillItems_Quantity DEFAULT 1,
        TotalPrice       DECIMAL(18,2) NOT NULL,
        CONSTRAINT FK_BillItems_Bills_BillId                     FOREIGN KEY (BillId)           REFERENCES dbo.Bills (Id)           ON DELETE CASCADE,
        CONSTRAINT FK_BillItems_Products_ProductId               FOREIGN KEY (ProductId)        REFERENCES dbo.Products (Id)        ON DELETE SET NULL,
        CONSTRAINT FK_BillItems_CarWashServices_CarWashServiceId FOREIGN KEY (CarWashServiceId) REFERENCES dbo.CarWashServices (Id) ON DELETE SET NULL
    );
    CREATE INDEX IX_BillItems_BillId           ON dbo.BillItems (BillId);
    CREATE INDEX IX_BillItems_ProductId        ON dbo.BillItems (ProductId);
    CREATE INDEX IX_BillItems_CarWashServiceId ON dbo.BillItems (CarWashServiceId);
END
GO
