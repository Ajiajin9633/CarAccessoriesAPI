-- =============================================================================
-- 03_CarWashServices.sql
-- Model  : CarWashService     (Models/CarWashService.cs)
-- Purpose: Wash / detailing package rate card, priced per vehicle type.
-- Used by: CarWashServicesController, BillingController (price lookup).
-- =============================================================================
USE [CarAccessories];
GO

IF OBJECT_ID(N'dbo.CarWashServices', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CarWashServices (
        Id                       INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CarWashServices PRIMARY KEY,
        Name                     NVARCHAR(200)  NOT NULL,
        Description              NVARCHAR(1000) NULL,
        VehicleType              NVARCHAR(50)   NOT NULL CONSTRAINT DF_CarWashServices_VehicleType DEFAULT N'Hatchback', -- Hatchback | Sedan | SUV/MUV | Luxury
        Price                    DECIMAL(18,2)  NOT NULL,
        EstimatedDurationMinutes INT            NOT NULL CONSTRAINT DF_CarWashServices_Duration    DEFAULT 45,
        IsActive                 BIT            NOT NULL CONSTRAINT DF_CarWashServices_IsActive    DEFAULT 1,
        CreatedAt                DATETIME2      NOT NULL CONSTRAINT DF_CarWashServices_CreatedAt   DEFAULT SYSUTCDATETIME()
    );
END
GO
