-- =============================================================================
-- 90_SeedData.sql
-- Master / sample data. Mirrors Data/DbInitializer.cs. Each block only runs when
-- its table is empty, so the script is safe to re-run.
-- NOT seeded here: staff users (Identity must hash the passwords). The API seeds
-- them on first start; change those default passwords immediately.
-- =============================================================================
USE [CarAccessories];
GO

-- Roles ----------------------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM dbo.AspNetRoles WHERE NormalizedName = N'ADMIN')
    INSERT INTO dbo.AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp) VALUES (CONVERT(NVARCHAR(450), NEWID()), N'Admin', N'ADMIN', CONVERT(NVARCHAR(36), NEWID()));
IF NOT EXISTS (SELECT 1 FROM dbo.AspNetRoles WHERE NormalizedName = N'MANAGER')
    INSERT INTO dbo.AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp) VALUES (CONVERT(NVARCHAR(450), NEWID()), N'Manager', N'MANAGER', CONVERT(NVARCHAR(36), NEWID()));
IF NOT EXISTS (SELECT 1 FROM dbo.AspNetRoles WHERE NormalizedName = N'STAFF')
    INSERT INTO dbo.AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp) VALUES (CONVERT(NVARCHAR(450), NEWID()), N'Staff', N'STAFF', CONVERT(NVARCHAR(36), NEWID()));
GO

-- Products (accessories + used cars) -----------------------------------------
IF NOT EXISTS (SELECT 1 FROM dbo.Products)
BEGIN
    INSERT INTO dbo.Products (Name, Category, ItemType, Price, CostPrice, StockQuantity, MinStockAlert, Brand, Description, IsActive, CreatedAt) VALUES
    (N'Car Phone Holder',              N'Interior',    N'Accessory',    799.00,    450.00, 35,  5, N'AutoGrip',      N'Universal dashboard & vent magnetic phone holder', 1, SYSUTCDATETIME()),
    (N'Car Charger',                   N'Electronics', N'Accessory',    499.00,    280.00, 50,  8, N'VoltSpeed',     N'Dual port 38W QuickCharge 3.0 & Type-C PD metal car charger', 1, SYSUTCDATETIME()),
    (N'Steering Cover',                N'Interior',    N'Accessory',    899.00,    520.00, 22,  4, N'AutoComfort',   N'Anti-slip breathable microfiber leather steering wheel grip', 1, SYSUTCDATETIME()),
    (N'LED Headlight Bulb',            N'Lighting',    N'Accessory',   1299.00,    750.00, 18,  4, N'BrightBeam',    N'Ultra-bright 6500K 72W CSP chip white LED conversion kit', 1, SYSUTCDATETIME()),
    (N'Car Perfume',                   N'Interior',    N'Accessory',    399.00,    190.00, 60, 10, N'CarFresh',      N'Organic amber & oceanic aroma gel air freshener', 1, SYSUTCDATETIME()),
    (N'Floor Mat',                     N'Interior',    N'Accessory',   1199.00,    700.00, 25,  5, N'ArmorTread',    N'All-weather heavy duty 7D waterproof rubber floor mats', 1, SYSUTCDATETIME()),
    (N'Dash Cam',                      N'Electronics', N'Accessory',   3499.00,   2100.00, 14,  3, N'SafeView',      N'1080P Full HD night vision dash camera with G-Sensor & WiFi', 1, SYSUTCDATETIME()),
    (N'Seat Cover',                    N'Interior',    N'Accessory',   2499.00,   1500.00, 12,  2, N'LuxCraft',      N'Premium stitched bucket cushion breathable seat covers', 1, SYSUTCDATETIME()),
    (N'Mud Flap Set',                  N'Exterior',    N'Accessory',    599.00,    320.00, 30,  5, N'DuraShield',    N'Custom fit flexible thermoplastic rubber splash guards (4-pack)', 1, SYSUTCDATETIME()),
    (N'Microfiber Cleaning Cloth Set', N'Others',      N'Accessory',    299.00,    140.00, 80, 15, N'ShinePro',      N'800 GSM plush lint-free drying and polishing towels (Pack of 3)', 1, SYSUTCDATETIME()),
    (N'Car Body Cover (All Weather)',  N'Exterior',    N'Accessory',   1899.00,   1100.00, 16,  3, N'StormShield',   N'Silver waterproof UV-proof dust cover with mirror pockets', 1, SYSUTCDATETIME()),
    (N'Reverse Parking Sensor Kit',    N'Safety',      N'Accessory',   1599.00,    900.00, 20,  4, N'ParkAssist',    N'4-ultrasonic sensor kit with LED buzzer distance display', 1, SYSUTCDATETIME()),
    (N'Maruti Suzuki Swift VXi 2021',  N'Used Cars',   N'UsedCar',   540000.00, 500000.00,  1,  1, N'Maruti Suzuki', N'Single owner, 32,000 km, Petrol, Manual, Full Service Records, Insurance valid', 1, SYSUTCDATETIME()),
    (N'Hyundai i20 Asta (O) 2020',     N'Used Cars',   N'UsedCar',   620000.00, 580000.00,  1,  1, N'Hyundai',       N'Sunroof, Petrol Manual, 28,500 km, Starry Night, Pristine Condition', 1, SYSUTCDATETIME()),
    (N'Tata Nexon XZ+ 2022',           N'Used Cars',   N'UsedCar',   950000.00, 890000.00,  1,  1, N'Tata Motors',   N'Diesel Manual, 22,000 km, 5-Star Safety, Dual Tone Foliage Green', 1, SYSUTCDATETIME()),
    (N'Honda City VX 2019',            N'Used Cars',   N'UsedCar',   780000.00, 720000.00,  1,  1, N'Honda',         N'i-VTEC Petrol Automatic CVT, 44,000 km, Golden Brown, Leather seats', 1, SYSUTCDATETIME());
END
GO

-- Car wash packages ------------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM dbo.CarWashServices)
BEGIN
    INSERT INTO dbo.CarWashServices (Name, VehicleType, Price, EstimatedDurationMinutes, Description, IsActive, CreatedAt) VALUES
    (N'Express Foam Exterior Wash',          N'Hatchback',  299.00,  25, N'High pressure snow foam wash, tyre dressing & rim cleaning, glass wipedown', 1, SYSUTCDATETIME()),
    (N'Premium Foam Wash + Interior Vacuum', N'Hatchback',  499.00,  45, N'Exterior snow foam wash, underbody rinse, cabin interior vacuuming, dashboard polish', 1, SYSUTCDATETIME()),
    (N'Deep Interior Steam Sanitization',    N'Hatchback', 1399.00,  90, N'Upholstery shampooing, roof fabric cleaning, steam disinfectant AC vents & seat restoration', 1, SYSUTCDATETIME()),
    (N'Teflon Exterior Polish & Shine',      N'Hatchback', 1199.00,  75, N'Machine buffer applied polymer teflon sealant for long-lasting gloss & water beading', 1, SYSUTCDATETIME()),
    (N'Express Foam Exterior Wash',          N'Sedan',      399.00,  30, N'High pressure snow foam wash, tyre dressing & rim cleaning, glass wipedown', 1, SYSUTCDATETIME()),
    (N'Premium Foam Wash + Interior Vacuum', N'Sedan',      649.00,  50, N'Exterior snow foam wash, underbody wash, boot & cabin vacuum, dashboard & trim UV conditioning', 1, SYSUTCDATETIME()),
    (N'Deep Interior Steam Sanitization',    N'Sedan',     1699.00, 100, N'Leather / fabric conditioning, 5-seater steam extraction, roof & floor mat extraction', 1, SYSUTCDATETIME()),
    (N'Teflon Exterior Polish & Shine',      N'Sedan',     1499.00,  90, N'Machine buffing polish removing swirls, hydrophobic protective layer', 1, SYSUTCDATETIME()),
    (N'Express Foam Exterior Wash',          N'SUV/MUV',    499.00,  35, N'Heavy vehicle snow foam wash, wheel arch de-mudding, tyre polish', 1, SYSUTCDATETIME()),
    (N'Premium Foam Wash + Interior Vacuum', N'SUV/MUV',    799.00,  60, N'Full SUV foam bath, underbody jet blast, 7-seater vacuuming, interior trim dressings', 1, SYSUTCDATETIME()),
    (N'Deep Interior Steam Sanitization',    N'SUV/MUV',   2099.00, 120, N'Heavy duty 7-seater steam cleaning, boot spa, AC duct sanitization, door panel rejuvenation', 1, SYSUTCDATETIME()),
    (N'Teflon Exterior Polish & Shine',      N'SUV/MUV',   1899.00, 110, N'SUV body 3-step high-gloss sealant, micro-scratch fill, glass water repellent coating', 1, SYSUTCDATETIME()),
    (N'Complete Detailing & Ceramic Spa',    N'Luxury',    4999.00, 180, N'Ultimate 360 care: Clay bar decontamination, 2-stage paint correction, ceramic sealant, leather spa', 1, SYSUTCDATETIME());
END
GO

-- Walk-in customer ---------------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM dbo.Customers)
    INSERT INTO dbo.Customers (Name, PhoneNumber, VehicleNumber, VehicleModel, Address, TotalVisits, TotalSpent, CreatedAt, LastVisitAt)
    VALUES (N'Walk-in Customer', N'9999999999', N'DL 01 AB 1234', N'Hyundai Creta', N'New Delhi, India', 1, 0, SYSUTCDATETIME(), SYSUTCDATETIME());
GO

-- Service slots (bays / capacity) -----------------------------------------------
IF NOT EXISTS (SELECT 1 FROM dbo.ServiceSlots)
BEGIN
    INSERT INTO dbo.ServiceSlots (SlotName, StartTime, EndTime, Capacity, IsActive, CreatedAt) VALUES
    (N'09:00 AM - 10:00 AM', N'09:00', N'10:00', 3, 1, SYSUTCDATETIME()),
    (N'10:00 AM - 11:00 AM', N'10:00', N'11:00', 3, 1, SYSUTCDATETIME()),
    (N'11:00 AM - 12:00 PM', N'11:00', N'12:00', 3, 1, SYSUTCDATETIME()),
    (N'12:00 PM - 01:00 PM', N'12:00', N'13:00', 2, 1, SYSUTCDATETIME()),
    (N'02:00 PM - 03:00 PM', N'14:00', N'15:00', 3, 1, SYSUTCDATETIME()),
    (N'03:00 PM - 04:00 PM', N'15:00', N'16:00', 3, 1, SYSUTCDATETIME()),
    (N'04:00 PM - 05:00 PM', N'16:00', N'17:00', 3, 1, SYSUTCDATETIME()),
    (N'05:00 PM - 06:00 PM', N'17:00', N'18:00', 2, 1, SYSUTCDATETIME());
END
GO

-- Vendors ------------------------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM dbo.Vendors)
BEGIN
    INSERT INTO dbo.Vendors (Name, ContactPerson, PhoneNumber, Email, Address, GstNumber, IsActive, CreatedAt) VALUES
    (N'Bosch Automotive Wholesale India',        N'Rajesh Nair',      N'9845012345', N'orders@boschauto-supply.in',      N'Industrial Area, Peenya, Bengaluru',    N'29AABCB1234A1Z5', 1, SYSUTCDATETIME()),
    (N'AutoGrip Accessories & Styling Hub',      N'Vikram Sharma',    N'9820054321', N'supplies@autogrip-parts.com',     N'Automotive Mall, Andheri East, Mumbai', N'27AAACA5678B1Z2', 1, SYSUTCDATETIME()),
    (N'Royal Pre-Owned Cars Wholesale Network',  N'Mohammad Farhan',  N'9711098765', N'inventory@royalpreownedcars.com', N'Ring Road Automotive Hub, New Delhi',   N'07AAACR9988C1Z8', 1, SYSUTCDATETIME());
END
GO

PRINT N'CarAccessories seed data applied.';
