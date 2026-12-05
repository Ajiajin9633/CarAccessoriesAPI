-- =============================================================================
-- 05_ServiceSlots.sql
-- Model  : ServiceSlot        (Models/ServiceSlot.cs)
-- Purpose: Car-wash time slots and bay capacity (max vehicles per slot per day).
-- Used by: ServiceSlotsController, BillingController (capacity check).
-- =============================================================================
USE [CarAccessories];
GO

IF OBJECT_ID(N'dbo.ServiceSlots', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ServiceSlots (
        Id        INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ServiceSlots PRIMARY KEY,
        SlotName  NVARCHAR(100) NOT NULL,                                              -- "09:00 AM - 10:00 AM"
        StartTime NVARCHAR(20)  NOT NULL,                                              -- "09:00" (24h text, sorted as text)
        EndTime   NVARCHAR(20)  NOT NULL,                                              -- "10:00"
        Capacity  INT           NOT NULL CONSTRAINT DF_ServiceSlots_Capacity  DEFAULT 3,
        IsActive  BIT           NOT NULL CONSTRAINT DF_ServiceSlots_IsActive  DEFAULT 1,
        CreatedAt DATETIME2     NOT NULL CONSTRAINT DF_ServiceSlots_CreatedAt DEFAULT SYSUTCDATETIME()
    );
END
GO
