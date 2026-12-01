-- ==============================================================================
-- AutoGear Car Accessories POS & Business Management
-- Microsoft SQL Server Complete Database Schema & Seed Data Script
-- Target Database: CarAccessories (or your SQL Server instance)
-- ==============================================================================

-- 1. CREATE DATABASE (Optional - Skip if already created in SSMS)
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'CarAccessories')
BEGIN
    CREATE DATABASE [CarAccessories];
END
GO

USE [CarAccessories];
GO

-- ==============================================================================
-- 2. ASP.NET CORE IDENTITY TABLES (Authentication & Role-Based Access)
-- ==============================================================================

-- AspNetRoles
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AspNetRoles')
BEGIN
    CREATE TABLE [dbo].[AspNetRoles] (
        [Id] NVARCHAR(450) NOT NULL PRIMARY KEY,
        [Name] NVARCHAR(256) NULL,
        [NormalizedName] NVARCHAR(256) NULL,
        [ConcurrencyStamp] NVARCHAR(MAX) NULL
    );
    CREATE UNIQUE INDEX [RoleNameIndex] ON [dbo].[AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL;
END
GO

-- AspNetUsers
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AspNetUsers')
BEGIN
    CREATE TABLE [dbo].[AspNetUsers] (
        [Id] NVARCHAR(450) NOT NULL PRIMARY KEY,
        [UserName] NVARCHAR(256) NULL,
        [NormalizedUserName] NVARCHAR(256) NULL,
        [Email] NVARCHAR(256) NULL,
        [NormalizedEmail] NVARCHAR(256) NULL,
        [EmailConfirmed] BIT NOT NULL DEFAULT 0,
        [PasswordHash] NVARCHAR(MAX) NULL,
        [SecurityStamp] NVARCHAR(MAX) NULL,
        [ConcurrencyStamp] NVARCHAR(MAX) NULL,
        [PhoneNumber] NVARCHAR(MAX) NULL,
        [PhoneNumberConfirmed] BIT NOT NULL DEFAULT 0,
        [TwoFactorEnabled] BIT NOT NULL DEFAULT 0,
        [LockoutEnd] DATETIMEOFFSET NULL,
        [LockoutEnabled] BIT NOT NULL DEFAULT 0,
        [AccessFailedCount] INT NOT NULL DEFAULT 0,
        [FullName] NVARCHAR(MAX) NOT NULL DEFAULT '',
        [Role] NVARCHAR(MAX) NOT NULL DEFAULT 'Staff',
        [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        [IsActive] BIT NOT NULL DEFAULT 1
    );
    CREATE INDEX [EmailIndex] ON [dbo].[AspNetUsers] ([NormalizedEmail]);
    CREATE UNIQUE INDEX [UserNameIndex] ON [dbo].[AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL;
END
GO

-- AspNetRoleClaims
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AspNetRoleClaims')
BEGIN
    CREATE TABLE [dbo].[AspNetRoleClaims] (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [RoleId] NVARCHAR(450) NOT NULL,
        [ClaimType] NVARCHAR(MAX) NULL,
        [ClaimValue] NVARCHAR(MAX) NULL,
        CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [dbo].[AspNetRoles] ([Id]) ON DELETE CASCADE
    );
    CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [dbo].[AspNetRoleClaims] ([RoleId]);
END
GO

-- AspNetUserClaims
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AspNetUserClaims')
BEGIN
    CREATE TABLE [dbo].[AspNetUserClaims] (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [UserId] NVARCHAR(450) NOT NULL,
        [ClaimType] NVARCHAR(MAX) NULL,
        [ClaimValue] NVARCHAR(MAX) NULL,
        CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[AspNetUsers] ([Id]) ON DELETE CASCADE
    );
    CREATE INDEX [IX_AspNetUserClaims_UserId] ON [dbo].[AspNetUserClaims] ([UserId]);
END
GO

-- AspNetUserLogins
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AspNetUserLogins')
BEGIN
    CREATE TABLE [dbo].[AspNetUserLogins] (
        [LoginProvider] NVARCHAR(450) NOT NULL,
        [ProviderKey] NVARCHAR(450) NOT NULL,
        [ProviderDisplayName] NVARCHAR(MAX) NULL,
        [UserId] NVARCHAR(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
        CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[AspNetUsers] ([Id]) ON DELETE CASCADE
    );
    CREATE INDEX [IX_AspNetUserLogins_UserId] ON [dbo].[AspNetUserLogins] ([UserId]);
END
GO

-- AspNetUserRoles
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AspNetUserRoles')
BEGIN
    CREATE TABLE [dbo].[AspNetUserRoles] (
        [UserId] NVARCHAR(450) NOT NULL,
        [RoleId] NVARCHAR(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
        CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [dbo].[AspNetRoles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[AspNetUsers] ([Id]) ON DELETE CASCADE
    );
    CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [dbo].[AspNetUserRoles] ([RoleId]);
END
GO

-- AspNetUserTokens
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AspNetUserTokens')
BEGIN
    CREATE TABLE [dbo].[AspNetUserTokens] (
        [UserId] NVARCHAR(450) NOT NULL,
        [LoginProvider] NVARCHAR(450) NOT NULL,
        [Name] NVARCHAR(450) NOT NULL,
        [Value] NVARCHAR(MAX) NULL,
        CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
        CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END
GO

-- ==============================================================================
-- 3. APPLICATION DOMAIN TABLES
-- ==============================================================================

-- Products (Car Accessories & Used Cars)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Products')
BEGIN
    CREATE TABLE [dbo].[Products] (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [Name] NVARCHAR(200) NOT NULL,
        [Category] NVARCHAR(100) NULL DEFAULT 'Interior',
        [ItemType] NVARCHAR(50) NULL DEFAULT 'Accessory',
        [Price] DECIMAL(18,2) NOT NULL,
        [CostPrice] DECIMAL(18,2) NOT NULL,
        [StockQuantity] INT NOT NULL DEFAULT 0,
        [MinStockAlert] INT NOT NULL DEFAULT 5,
        [ImageUrl] NVARCHAR(500) NULL,
        [Description] NVARCHAR(1000) NULL,
        [Brand] NVARCHAR(100) NULL,
        [IsActive] BIT NOT NULL DEFAULT 1,
        [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE()
    );
END
GO

-- CarWashServices (Wash, Detailing & Spa Packages)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'CarWashServices')
BEGIN
    CREATE TABLE [dbo].[CarWashServices] (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [Name] NVARCHAR(200) NOT NULL,
        [Description] NVARCHAR(1000) NULL,
        [VehicleType] NVARCHAR(50) NOT NULL DEFAULT 'Hatchback',
        [Price] DECIMAL(18,2) NOT NULL,
        [EstimatedDurationMinutes] INT NOT NULL DEFAULT 45,
        [IsActive] BIT NOT NULL DEFAULT 1,
        [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE()
    );
END
GO

-- Customers (Client Registry & Visit Tracking)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Customers')
BEGIN
    CREATE TABLE [dbo].[Customers] (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [Name] NVARCHAR(150) NOT NULL,
        [PhoneNumber] NVARCHAR(20) NOT NULL,
        [Email] NVARCHAR(150) NULL,
        [VehicleNumber] NVARCHAR(50) NULL,
        [VehicleModel] NVARCHAR(100) NULL,
        [Address] NVARCHAR(300) NULL,
        [TotalVisits] INT NOT NULL DEFAULT 1,
        [TotalSpent] DECIMAL(18,2) NOT NULL DEFAULT 0.00,
        [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        [LastVisitAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE()
    );
    CREATE INDEX [IX_Customers_PhoneNumber] ON [dbo].[Customers] ([PhoneNumber]);
END
GO

-- Bills (Sales Invoices Ledger)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Bills')
BEGIN
    CREATE TABLE [dbo].[Bills] (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [BillNumber] NVARCHAR(50) NOT NULL,
        [CustomerId] INT NULL,
        [CustomerName] NVARCHAR(150) NOT NULL,
        [CustomerPhone] NVARCHAR(20) NOT NULL,
        [VehicleNumber] NVARCHAR(50) NULL,
        [CustomerAddress] NVARCHAR(300) NULL,
        [ServiceSlotId] INT NULL,
        [ServiceSlotName] NVARCHAR(100) NULL,
        [ServiceBookingDate] DATETIME2 NULL,
        [StaffId] NVARCHAR(MAX) NULL,
        [StaffName] NVARCHAR(MAX) NOT NULL DEFAULT '',
        [SubTotal] DECIMAL(18,2) NOT NULL,
        [DiscountPercentage] DECIMAL(5,2) NOT NULL DEFAULT 0.00,
        [DiscountAmount] DECIMAL(18,2) NOT NULL DEFAULT 0.00,
        [GstPercentage] DECIMAL(5,2) NOT NULL DEFAULT 18.00,
        [GstAmount] DECIMAL(18,2) NOT NULL,
        [TotalAmount] DECIMAL(18,2) NOT NULL,
        [PaymentMode] NVARCHAR(50) NOT NULL DEFAULT 'Cash',
        [Notes] NVARCHAR(500) NULL,
        [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT [FK_Bills_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [dbo].[Customers] ([Id]) ON DELETE SET NULL
    );
    CREATE INDEX [IX_Bills_BillNumber] ON [dbo].[Bills] ([BillNumber]);
    CREATE INDEX [IX_Bills_CustomerId] ON [dbo].[Bills] ([CustomerId]);
END
GO

-- BillItems (Individual Line Items per Bill)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'BillItems')
BEGIN
    CREATE TABLE [dbo].[BillItems] (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [BillId] INT NOT NULL,
        [ProductId] INT NULL,
        [CarWashServiceId] INT NULL,
        [ItemType] NVARCHAR(50) NULL DEFAULT 'Product',
        [ItemName] NVARCHAR(200) NOT NULL,
        [UnitPrice] DECIMAL(18,2) NOT NULL,
        [Quantity] INT NOT NULL DEFAULT 1,
        [TotalPrice] DECIMAL(18,2) NOT NULL,
        CONSTRAINT [FK_BillItems_Bills_BillId] FOREIGN KEY ([BillId]) REFERENCES [dbo].[Bills] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_BillItems_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Products] ([Id]) ON DELETE SET NULL,
        CONSTRAINT [FK_BillItems_CarWashServices_CarWashServiceId] FOREIGN KEY ([CarWashServiceId]) REFERENCES [dbo].[CarWashServices] ([Id]) ON DELETE SET NULL
    );
    CREATE INDEX [IX_BillItems_BillId] ON [dbo].[BillItems] ([BillId]);
    CREATE INDEX [IX_BillItems_ProductId] ON [dbo].[BillItems] ([ProductId]);
    CREATE INDEX [IX_BillItems_CarWashServiceId] ON [dbo].[BillItems] ([CarWashServiceId]);
END
GO

-- StockMovements (Inventory In/Out Audit Logs)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'StockMovements')
BEGIN
    CREATE TABLE [dbo].[StockMovements] (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [ProductId] INT NOT NULL,
        [QuantityChanged] INT NOT NULL,
        [MovementType] NVARCHAR(50) NULL DEFAULT 'StockIn',
        [Remarks] NVARCHAR(300) NULL,
        [CreatedByStaff] NVARCHAR(100) NULL,
        [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT [FK_StockMovements_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Products] ([Id]) ON DELETE CASCADE
    );
    CREATE INDEX [IX_StockMovements_ProductId] ON [dbo].[StockMovements] ([ProductId]);
END
GO

-- ServiceSlots (Car Wash & Detailing Service Bays & Capacity Master)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ServiceSlots')
BEGIN
    CREATE TABLE [dbo].[ServiceSlots] (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [SlotName] NVARCHAR(100) NOT NULL,
        [StartTime] NVARCHAR(20) NOT NULL,
        [EndTime] NVARCHAR(20) NOT NULL,
        [Capacity] INT NOT NULL DEFAULT 3,
        [IsActive] BIT NOT NULL DEFAULT 1,
        [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE()
    );
END
GO

-- ServiceSlotBookings (Scheduled Wash Bookings & Capacity Audit)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ServiceSlotBookings')
BEGIN
    CREATE TABLE [dbo].[ServiceSlotBookings] (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [ServiceSlotId] INT NOT NULL,
        [BillId] INT NULL,
        [BookingDate] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        [CustomerName] NVARCHAR(150) NOT NULL,
        [CustomerPhone] NVARCHAR(30) NOT NULL,
        [VehicleNumber] NVARCHAR(50) NULL,
        [ServiceName] NVARCHAR(200) NOT NULL,
        [Status] NVARCHAR(50) NOT NULL DEFAULT 'Booked',
        [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT [FK_ServiceSlotBookings_ServiceSlots_ServiceSlotId] FOREIGN KEY ([ServiceSlotId]) REFERENCES [dbo].[ServiceSlots] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_ServiceSlotBookings_Bills_BillId] FOREIGN KEY ([BillId]) REFERENCES [dbo].[Bills] ([Id]) ON DELETE SET NULL
    );
    CREATE INDEX [IX_ServiceSlotBookings_ServiceSlotId] ON [dbo].[ServiceSlotBookings] ([ServiceSlotId]);
    CREATE INDEX [IX_ServiceSlotBookings_BookingDate] ON [dbo].[ServiceSlotBookings] ([BookingDate]);
END
GO

-- ==============================================================================
-- 4. SEED INITIAL DATA (Roles, Staff, Products, Car Wash Packages)
-- ==============================================================================

-- Seed Roles
IF NOT EXISTS (SELECT 1 FROM [dbo].[AspNetRoles] WHERE [NormalizedName] = 'ADMIN')
    INSERT INTO [dbo].[AspNetRoles] ([Id], [Name], [NormalizedName], [ConcurrencyStamp])
    VALUES ('1', 'Admin', 'ADMIN', NEWID());

IF NOT EXISTS (SELECT 1 FROM [dbo].[AspNetRoles] WHERE [NormalizedName] = 'MANAGER')
    INSERT INTO [dbo].[AspNetRoles] ([Id], [Name], [NormalizedName], [ConcurrencyStamp])
    VALUES ('2', 'Manager', 'MANAGER', NEWID());

IF NOT EXISTS (SELECT 1 FROM [dbo].[AspNetRoles] WHERE [NormalizedName] = 'STAFF')
    INSERT INTO [dbo].[AspNetRoles] ([Id], [Name], [NormalizedName], [ConcurrencyStamp])
    VALUES ('3', 'Staff', 'STAFF', NEWID());
GO

-- Seed Default Products Catalog
IF NOT EXISTS (SELECT 1 FROM [dbo].[Products])
BEGIN
    INSERT INTO [dbo].[Products] ([Name], [Category], [ItemType], [Price], [CostPrice], [StockQuantity], [MinStockAlert], [Brand], [Description], [IsActive], [CreatedAt])
    VALUES
    (N'Car Phone Holder', N'Interior', N'Accessory', 799.00, 450.00, 35, 5, N'AutoGrip', N'Universal dashboard & vent magnetic phone holder', 1, GETUTCDATE()),
    (N'Car Charger', N'Electronics', N'Accessory', 499.00, 280.00, 50, 8, N'VoltSpeed', N'Dual port 38W QuickCharge 3.0 & Type-C PD metal car charger', 1, GETUTCDATE()),
    (N'Steering Cover', N'Interior', N'Accessory', 899.00, 520.00, 22, 4, N'AutoComfort', N'Anti-slip breathable microfiber leather steering wheel grip', 1, GETUTCDATE()),
    (N'LED Headlight Bulb', N'Lighting', N'Accessory', 1299.00, 750.00, 18, 4, N'BrightBeam', N'Ultra-bright 6500K 72W CSP chip white LED conversion kit', 1, GETUTCDATE()),
    (N'Car Perfume', N'Interior', N'Accessory', 399.00, 190.00, 60, 10, N'CarFresh', N'Organic amber & oceanic aroma gel air freshener', 1, GETUTCDATE()),
    (N'Floor Mat', N'Interior', N'Accessory', 1199.00, 700.00, 25, 5, N'ArmorTread', N'All-weather heavy duty 7D waterproof rubber floor mats', 1, GETUTCDATE()),
    (N'Dash Cam', N'Electronics', N'Accessory', 3499.00, 2100.00, 14, 3, N'SafeView', N'1080P Full HD night vision dash camera with G-Sensor & WiFi', 1, GETUTCDATE()),
    (N'Seat Cover', N'Interior', N'Accessory', 2499.00, 1500.00, 12, 2, N'LuxCraft', N'Premium stitched bucket cushion breathable seat covers', 1, GETUTCDATE()),
    (N'Mud Flap Set', N'Exterior', N'Accessory', 599.00, 320.00, 30, 5, N'DuraShield', N'Custom fit flexible thermoplastic rubber splash guards (4-pack)', 1, GETUTCDATE()),
    (N'Microfiber Cleaning Cloth Set', N'Others', N'Accessory', 299.00, 140.00, 80, 15, N'ShinePro', N'800 GSM plush lint-free drying and polishing towels (Pack of 3)', 1, GETUTCDATE()),
    (N'Car Body Cover (All Weather)', N'Exterior', N'Accessory', 1899.00, 1100.00, 16, 3, N'StormShield', N'Silver waterproof UV-proof dust cover with mirror pockets', 1, GETUTCDATE()),
    (N'Reverse Parking Sensor Kit', N'Safety', N'Accessory', 1599.00, 900.00, 20, 4, N'ParkAssist', N'4-ultrasonic sensor kit with LED buzzer distance display', 1, GETUTCDATE()),
    -- Used Cars
    (N'Maruti Suzuki Swift VXi 2021', N'Used Cars', N'UsedCar', 540000.00, 500000.00, 1, 1, N'Maruti Suzuki', N'Single owner, 32,000 km, Petrol, Manual, Full Service Records', 1, GETUTCDATE()),
    (N'Hyundai i20 Asta (O) 2020', N'Used Cars', N'UsedCar', 620000.00, 580000.00, 1, 1, N'Hyundai', N'Sunroof, Petrol Manual, 28,500 km, Starry Night, Pristine Condition', 1, GETUTCDATE()),
    (N'Tata Nexon XZ+ 2022', N'Used Cars', N'UsedCar', 950000.00, 890000.00, 1, 1, N'Tata Motors', N'Diesel Manual, 22,000 km, 5-Star Safety, Dual Tone Foliage Green', 1, GETUTCDATE()),
    (N'Honda City VX 2019', N'Used Cars', N'UsedCar', 780000.00, 720000.00, 1, 1, N'Honda', N'i-VTEC Petrol Automatic CVT, 44,000 km, Golden Brown, Leather seats', 1, GETUTCDATE());
END
GO

-- Seed Car Wash Services
IF NOT EXISTS (SELECT 1 FROM [dbo].[CarWashServices])
BEGIN
    INSERT INTO [dbo].[CarWashServices] ([Name], [VehicleType], [Price], [EstimatedDurationMinutes], [Description], [IsActive], [CreatedAt])
    VALUES
    (N'Express Foam Exterior Wash', N'Hatchback', 299.00, 25, N'High pressure snow foam wash, tyre dressing & rim cleaning, glass wipedown', 1, GETUTCDATE()),
    (N'Premium Foam Wash + Interior Vacuum', N'Hatchback', 499.00, 45, N'Exterior snow foam wash, underbody rinse, cabin interior vacuuming, dashboard polish', 1, GETUTCDATE()),
    (N'Deep Interior Steam Sanitization', N'Hatchback', 1399.00, 90, N'Upholstery shampooing, roof fabric cleaning, steam disinfectant AC vents', 1, GETUTCDATE()),
    (N'Teflon Exterior Polish & Shine', N'Hatchback', 1199.00, 75, N'Machine buffer applied polymer teflon sealant for long-lasting gloss', 1, GETUTCDATE()),
    (N'Express Foam Exterior Wash', N'Sedan', 399.00, 30, N'High pressure snow foam wash, tyre dressing & rim cleaning, glass wipedown', 1, GETUTCDATE()),
    (N'Premium Foam Wash + Interior Vacuum', N'Sedan', 649.00, 50, N'Exterior snow foam wash, underbody wash, boot & cabin vacuum, dashboard polish', 1, GETUTCDATE()),
    (N'Deep Interior Steam Sanitization', N'Sedan', 1699.00, 100, N'Leather / fabric conditioning, 5-seater steam extraction, roof & floor mat extraction', 1, GETUTCDATE()),
    (N'Teflon Exterior Polish & Shine', N'Sedan', 1499.00, 90, N'Machine buffing polish removing swirls, hydrophobic protective layer', 1, GETUTCDATE()),
    (N'Express Foam Exterior Wash', N'SUV/MUV', 499.00, 35, N'Heavy vehicle snow foam wash, wheel arch de-mudding, tyre polish', 1, GETUTCDATE()),
    (N'Premium Foam Wash + Interior Vacuum', N'SUV/MUV', 799.00, 60, N'Full SUV foam bath, underbody jet blast, 7-seater vacuuming, interior trim dressings', 1, GETUTCDATE()),
    (N'Deep Interior Steam Sanitization', N'SUV/MUV', 2099.00, 120, N'Heavy duty 7-seater steam cleaning, boot spa, AC duct sanitization', 1, GETUTCDATE()),
    (N'Teflon Exterior Polish & Shine', N'SUV/MUV', 1899.00, 110, N'SUV body 3-step high-gloss sealant, micro-scratch fill, glass water repellent coating', 1, GETUTCDATE()),
    (N'Complete Detailing & Ceramic Spa', N'Luxury', 4999.00, 180, N'Ultimate 360 care: Clay bar decontamination, 2-stage paint correction, ceramic sealant, leather spa', 1, GETUTCDATE());
END
GO

-- Seed Walk-in Customer
IF NOT EXISTS (SELECT 1 FROM [dbo].[Customers])
BEGIN
    INSERT INTO [dbo].[Customers] ([Name], [PhoneNumber], [VehicleNumber], [VehicleModel], [Address], [TotalVisits], [TotalSpent], [CreatedAt], [LastVisitAt])
    VALUES
    (N'Walk-in Customer', N'9999999999', N'DL 01 AB 1234', N'Hyundai Creta', N'New Delhi, India', 1, 0.00, GETUTCDATE(), GETUTCDATE());
END
GO

-- Seed Default Service Slots (Capacity & Bays)
IF NOT EXISTS (SELECT 1 FROM [dbo].[ServiceSlots])
BEGIN
    INSERT INTO [dbo].[ServiceSlots] ([SlotName], [StartTime], [EndTime], [Capacity], [IsActive], [CreatedAt])
    VALUES
    (N'09:00 AM - 10:00 AM', N'09:00', N'10:00', 3, 1, GETUTCDATE()),
    (N'10:00 AM - 11:00 AM', N'10:00', N'11:00', 3, 1, GETUTCDATE()),
    (N'11:00 AM - 12:00 PM', N'11:00', N'12:00', 3, 1, GETUTCDATE()),
    (N'12:00 PM - 01:00 PM', N'12:00', N'13:00', 2, 1, GETUTCDATE()),
    (N'02:00 PM - 03:00 PM', N'14:00', N'15:00', 3, 1, GETUTCDATE()),
    (N'03:00 PM - 04:00 PM', N'15:00', N'16:00', 3, 1, GETUTCDATE()),
    (N'04:00 PM - 05:00 PM', N'16:00', N'17:00', 3, 1, GETUTCDATE()),
    (N'05:00 PM - 06:00 PM', N'17:00', N'18:00', 2, 1, GETUTCDATE());
END
GO

PRINT 'AutoGear Car Accessories SQL Server Database schema and initial data created successfully!';
