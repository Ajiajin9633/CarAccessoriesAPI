-- =============================================================================
-- 04_Customers.sql
-- Model  : Customer           (Models/Customer.cs)
-- Purpose: Customer registry keyed by phone number. Rows are created/updated
--          automatically by BillingController when a bill is generated
--          (TotalVisits +1, TotalSpent += bill total, LastVisitAt = now).
-- Used by: CustomersController (lookup / list), BillingController.
-- =============================================================================
USE [CarAccessories];
GO

IF OBJECT_ID(N'dbo.Customers', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Customers (
        Id            INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Customers PRIMARY KEY,
        Name          NVARCHAR(150) NOT NULL,
        PhoneNumber   NVARCHAR(20)  NOT NULL,
        Email         NVARCHAR(150) NULL,
        VehicleNumber NVARCHAR(50)  NULL,
        VehicleModel  NVARCHAR(100) NULL,
        Address       NVARCHAR(300) NULL,
        TotalVisits   INT           NOT NULL CONSTRAINT DF_Customers_TotalVisits DEFAULT 1,
        TotalSpent    DECIMAL(18,2) NOT NULL CONSTRAINT DF_Customers_TotalSpent  DEFAULT 0,
        CreatedAt     DATETIME2     NOT NULL CONSTRAINT DF_Customers_CreatedAt   DEFAULT SYSUTCDATETIME(),
        LastVisitAt   DATETIME2     NOT NULL CONSTRAINT DF_Customers_LastVisitAt DEFAULT SYSUTCDATETIME()
    );
END
GO

IF COL_LENGTH(N'dbo.Customers', N'Address')     IS NULL ALTER TABLE dbo.Customers ADD Address     NVARCHAR(300) NULL;
IF COL_LENGTH(N'dbo.Customers', N'TotalVisits') IS NULL ALTER TABLE dbo.Customers ADD TotalVisits INT           NOT NULL CONSTRAINT DF_Customers_TotalVisits DEFAULT 1;
IF COL_LENGTH(N'dbo.Customers', N'TotalSpent')  IS NULL ALTER TABLE dbo.Customers ADD TotalSpent  DECIMAL(18,2) NOT NULL CONSTRAINT DF_Customers_TotalSpent  DEFAULT 0;
IF COL_LENGTH(N'dbo.Customers', N'LastVisitAt') IS NULL ALTER TABLE dbo.Customers ADD LastVisitAt DATETIME2     NOT NULL CONSTRAINT DF_Customers_LastVisitAt DEFAULT SYSUTCDATETIME();
GO

-- Phone lookup is the hot path (GET /api/customers/lookup?phone=...)
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Customers_PhoneNumber' AND object_id = OBJECT_ID(N'dbo.Customers'))
    CREATE INDEX IX_Customers_PhoneNumber ON dbo.Customers (PhoneNumber);
GO
-- RECOMMENDED (run after removing duplicate phone numbers):
-- DROP INDEX IX_Customers_PhoneNumber ON dbo.Customers;
-- CREATE UNIQUE INDEX UX_Customers_PhoneNumber ON dbo.Customers (PhoneNumber);
