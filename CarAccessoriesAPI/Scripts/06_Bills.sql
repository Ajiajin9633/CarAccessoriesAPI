-- =============================================================================
-- 06_Bills.sql
-- Model  : Bill               (Models/Bill.cs)
-- Purpose: Sales invoice header. Customer name/phone/vehicle are copied onto
--          the bill (snapshot) so history stays correct if the customer changes.
-- Depends: 04_Customers.sql
-- Used by: BillingController, ReportsController, ServiceSlotsController.
-- =============================================================================
USE [CarAccessories];
GO

IF OBJECT_ID(N'dbo.Bills', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Bills (
        Id                 INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Bills PRIMARY KEY,
        BillNumber         NVARCHAR(50)  NOT NULL,     -- AG-yyMMdd-0001 (online) / AG-OFF-yyMMdd-0101 (offline)
        CustomerId         INT           NULL,
        CustomerName       NVARCHAR(150) NOT NULL,
        CustomerPhone      NVARCHAR(20)  NOT NULL,
        VehicleNumber      NVARCHAR(50)  NULL,
        CustomerAddress    NVARCHAR(300) NULL,
        ServiceSlotId      INT           NULL,         -- no FK in the EF model (snapshot only)
        ServiceSlotName    NVARCHAR(100) NULL,
        ServiceBookingDate DATETIME2     NULL,
        StaffId            NVARCHAR(MAX) NULL,
        StaffName          NVARCHAR(MAX) NOT NULL CONSTRAINT DF_Bills_StaffName          DEFAULT N'',
        SubTotal           DECIMAL(18,2) NOT NULL,
        DiscountPercentage DECIMAL(5,2)  NOT NULL CONSTRAINT DF_Bills_DiscountPercentage DEFAULT 0,
        DiscountAmount     DECIMAL(18,2) NOT NULL CONSTRAINT DF_Bills_DiscountAmount     DEFAULT 0,
        GstPercentage      DECIMAL(5,2)  NOT NULL CONSTRAINT DF_Bills_GstPercentage      DEFAULT 18,
        GstAmount          DECIMAL(18,2) NOT NULL,
        TotalAmount        DECIMAL(18,2) NOT NULL,
        PaymentMode        NVARCHAR(50)  NOT NULL CONSTRAINT DF_Bills_PaymentMode        DEFAULT N'Cash',  -- Cash | UPI | Card ...
        PaymentStatus      NVARCHAR(50)  NOT NULL CONSTRAINT DF_Bills_PaymentStatus      DEFAULT N'Paid',
        Notes              NVARCHAR(500) NULL,
        CreatedAt          DATETIME2     NOT NULL CONSTRAINT DF_Bills_CreatedAt          DEFAULT SYSUTCDATETIME(),
        CONSTRAINT FK_Bills_Customers_CustomerId FOREIGN KEY (CustomerId) REFERENCES dbo.Customers (Id)
    );
END
GO

-- Upgrade older databases. PaymentStatus was MISSING from the original script:
-- every POST /api/billing fails with "Invalid column name 'PaymentStatus'" without it.
IF COL_LENGTH(N'dbo.Bills', N'PaymentStatus')      IS NULL ALTER TABLE dbo.Bills ADD PaymentStatus      NVARCHAR(50)  NOT NULL CONSTRAINT DF_Bills_PaymentStatus DEFAULT N'Paid';
IF COL_LENGTH(N'dbo.Bills', N'CustomerAddress')    IS NULL ALTER TABLE dbo.Bills ADD CustomerAddress    NVARCHAR(300) NULL;
IF COL_LENGTH(N'dbo.Bills', N'StaffId')            IS NULL ALTER TABLE dbo.Bills ADD StaffId            NVARCHAR(MAX) NULL;
IF COL_LENGTH(N'dbo.Bills', N'StaffName')          IS NULL ALTER TABLE dbo.Bills ADD StaffName          NVARCHAR(MAX) NOT NULL CONSTRAINT DF_Bills_StaffName DEFAULT N'';
IF COL_LENGTH(N'dbo.Bills', N'ServiceSlotId')      IS NULL ALTER TABLE dbo.Bills ADD ServiceSlotId      INT           NULL;
IF COL_LENGTH(N'dbo.Bills', N'ServiceSlotName')    IS NULL ALTER TABLE dbo.Bills ADD ServiceSlotName    NVARCHAR(100) NULL;
IF COL_LENGTH(N'dbo.Bills', N'ServiceBookingDate') IS NULL ALTER TABLE dbo.Bills ADD ServiceBookingDate DATETIME2     NULL;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Bills_CustomerId' AND object_id = OBJECT_ID(N'dbo.Bills'))
    CREATE INDEX IX_Bills_CustomerId ON dbo.Bills (CustomerId);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Bills_BillNumber' AND object_id = OBJECT_ID(N'dbo.Bills'))
    CREATE INDEX IX_Bills_BillNumber ON dbo.Bills (BillNumber);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Bills_CreatedAt' AND object_id = OBJECT_ID(N'dbo.Bills'))
    CREATE INDEX IX_Bills_CreatedAt ON dbo.Bills (CreatedAt DESC);   -- reports date-range filter
GO
-- RECOMMENDED once duplicates are cleaned up (prevents duplicate bill numbers):
-- DROP INDEX IX_Bills_BillNumber ON dbo.Bills;
-- CREATE UNIQUE INDEX UX_Bills_BillNumber ON dbo.Bills (BillNumber);
