-- =============================================================================
-- 09_ServiceSlotBookings.sql
-- Model  : ServiceSlotBooking (Models/ServiceSlotBooking.cs)
-- Purpose: One row per vehicle booked into a slot on a date. Created by
--          BillingController when a bill carries a ServiceSlotId. Capacity check
--          = COUNT(bookings for slot+date where Status <> 'Cancelled').
-- Depends: 05_ServiceSlots.sql, 06_Bills.sql
-- =============================================================================
USE [CarAccessories];
GO

IF OBJECT_ID(N'dbo.ServiceSlotBookings', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ServiceSlotBookings (
        Id            INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ServiceSlotBookings PRIMARY KEY,
        ServiceSlotId INT           NOT NULL,
        BillId        INT           NULL,
        BookingDate   DATETIME2     NOT NULL,     -- date part only (00:00)
        CustomerName  NVARCHAR(150) NOT NULL,
        CustomerPhone NVARCHAR(30)  NOT NULL,
        VehicleNumber NVARCHAR(50)  NULL,
        ServiceName   NVARCHAR(200) NOT NULL,
        Status        NVARCHAR(50)  NOT NULL CONSTRAINT DF_ServiceSlotBookings_Status    DEFAULT N'Booked', -- Booked | InProgress | Completed | Cancelled
        CreatedAt     DATETIME2     NOT NULL CONSTRAINT DF_ServiceSlotBookings_CreatedAt DEFAULT SYSUTCDATETIME(),
        CONSTRAINT FK_ServiceSlotBookings_ServiceSlots_ServiceSlotId FOREIGN KEY (ServiceSlotId) REFERENCES dbo.ServiceSlots (Id) ON DELETE CASCADE,
        CONSTRAINT FK_ServiceSlotBookings_Bills_BillId               FOREIGN KEY (BillId)        REFERENCES dbo.Bills (Id)
    );
    CREATE INDEX IX_ServiceSlotBookings_ServiceSlotId ON dbo.ServiceSlotBookings (ServiceSlotId);
    CREATE INDEX IX_ServiceSlotBookings_BillId        ON dbo.ServiceSlotBookings (BillId);
END
GO
-- Capacity / availability queries filter by date + slot
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_ServiceSlotBookings_BookingDate_Slot' AND object_id = OBJECT_ID(N'dbo.ServiceSlotBookings'))
    CREATE INDEX IX_ServiceSlotBookings_BookingDate_Slot ON dbo.ServiceSlotBookings (BookingDate, ServiceSlotId) INCLUDE (Status);
GO
