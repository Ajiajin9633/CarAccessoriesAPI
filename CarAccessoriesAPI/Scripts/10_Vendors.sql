-- =============================================================================
-- 10_Vendors.sql
-- Model  : Vendor             (Models/Vendor.cs)
-- Purpose: Supplier master for purchase orders.
-- NOTE   : This table was MISSING from the original CarAccessoriesDB_Schema.sql.
--          On SQL Server, EnsureCreated() does not add tables to an existing DB,
--          so the Purchases module fails until this script is run.
-- =============================================================================
USE [CarAccessories];
GO

IF OBJECT_ID(N'dbo.Vendors', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Vendors (
        Id            INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Vendors PRIMARY KEY,
        Name          NVARCHAR(200) NOT NULL,
        ContactPerson NVARCHAR(150) NULL,
        PhoneNumber   NVARCHAR(50)  NOT NULL,
        Email         NVARCHAR(150) NULL,
        Address       NVARCHAR(300) NULL,
        GstNumber     NVARCHAR(50)  NULL,
        IsActive      BIT           NOT NULL CONSTRAINT DF_Vendors_IsActive  DEFAULT 1,
        CreatedAt     DATETIME2     NOT NULL CONSTRAINT DF_Vendors_CreatedAt DEFAULT SYSUTCDATETIME()
    );
END
GO
