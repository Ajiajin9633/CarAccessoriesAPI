using CarAccessoriesAPI.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CarAccessoriesAPI.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        await context.Database.EnsureCreatedAsync();

        // Ensure missing SQLite columns exist for existing databases
        if (context.Database.IsSqlite())
        {
            await EnsureColumnsExistAsync(context);
        }

        // 1. Seed Roles
        string[] roles = ["Admin", "Manager", "Staff"];
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        // 2. Seed Default Staff Accounts
        // Format requested: username is phone number, password is the staff name
        var seedUsers = new[]
        {
            new { Phone = "9876543210", Name = "Ajin", Role = "Admin" },
            new { Phone = "9876543211", Name = "Ramesh", Role = "Manager" },
            new { Phone = "9876543212", Name = "Kiran", Role = "Staff" }
        };

        foreach (var u in seedUsers)
        {
            var existingUser = await userManager.FindByNameAsync(u.Phone);
            if (existingUser == null)
            {
                var user = new ApplicationUser
                {
                    UserName = u.Phone,
                    PhoneNumber = u.Phone,
                    FullName = u.Name,
                    Role = u.Role,
                    Email = $"{u.Phone}@caraccessories.local",
                    EmailConfirmed = true,
                    PhoneNumberConfirmed = true,
                    IsActive = true
                };

                // Create with user's name as password (passwords in ASP.NET Identity typically require uppercase, lowercase, number/symbol unless relaxed)
                var result = await userManager.CreateAsync(user, u.Name);
                if (!result.Succeeded)
                {
                    // If relaxed password policy allows it, it succeeds.
                    Console.WriteLine($"Error creating {u.Phone}: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                }
                else
                {
                    await userManager.AddToRoleAsync(user, u.Role);
                }
            }
        }

        // 3. Seed Products (Car Accessories)
        if (!await context.Products.AnyAsync())
        {
            var products = new List<Product>
            {
                new() { Name = "Car Phone Holder", Category = "Interior", ItemType = "Accessory", Price = 799, CostPrice = 450, StockQuantity = 35, MinStockAlert = 5, Brand = "AutoGrip", Description = "Universal dashboard & vent magnetic phone holder" },
                new() { Name = "Car Charger", Category = "Electronics", ItemType = "Accessory", Price = 499, CostPrice = 280, StockQuantity = 50, MinStockAlert = 8, Brand = "VoltSpeed", Description = "Dual port 38W QuickCharge 3.0 & Type-C PD metal car charger" },
                new() { Name = "Steering Cover", Category = "Interior", ItemType = "Accessory", Price = 899, CostPrice = 520, StockQuantity = 22, MinStockAlert = 4, Brand = "AutoComfort", Description = "Anti-slip breathable microfiber leather steering wheel grip" },
                new() { Name = "LED Headlight Bulb", Category = "Lighting", ItemType = "Accessory", Price = 1299, CostPrice = 750, StockQuantity = 18, MinStockAlert = 4, Brand = "BrightBeam", Description = "Ultra-bright 6500K 72W CSP chip white LED conversion kit" },
                new() { Name = "Car Perfume", Category = "Interior", ItemType = "Accessory", Price = 399, CostPrice = 190, StockQuantity = 60, MinStockAlert = 10, Brand = "CarFresh", Description = "Organic amber & oceanic aroma gel air freshener" },
                new() { Name = "Floor Mat", Category = "Interior", ItemType = "Accessory", Price = 1199, CostPrice = 700, StockQuantity = 25, MinStockAlert = 5, Brand = "ArmorTread", Description = "All-weather heavy duty 7D waterproof rubber floor mats" },
                new() { Name = "Dash Cam", Category = "Electronics", ItemType = "Accessory", Price = 3499, CostPrice = 2100, StockQuantity = 14, MinStockAlert = 3, Brand = "SafeView", Description = "1080P Full HD night vision dash camera with G-Sensor & WiFi" },
                new() { Name = "Seat Cover", Category = "Interior", ItemType = "Accessory", Price = 2499, CostPrice = 1500, StockQuantity = 12, MinStockAlert = 2, Brand = "LuxCraft", Description = "Premium stitched bucket cushion breathable seat covers" },
                new() { Name = "Mud Flap Set", Category = "Exterior", ItemType = "Accessory", Price = 599, CostPrice = 320, StockQuantity = 30, MinStockAlert = 5, Brand = "DuraShield", Description = "Custom fit flexible thermoplastic rubber splash guards (4-pack)" },
                new() { Name = "Microfiber Cleaning Cloth Set", Category = "Others", ItemType = "Accessory", Price = 299, CostPrice = 140, StockQuantity = 80, MinStockAlert = 15, Brand = "ShinePro", Description = "800 GSM plush lint-free drying and polishing towels (Pack of 3)" },
                new() { Name = "Car Body Cover (All Weather)", Category = "Exterior", ItemType = "Accessory", Price = 1899, CostPrice = 1100, StockQuantity = 16, MinStockAlert = 3, Brand = "StormShield", Description = "Silver waterproof UV-proof dust cover with mirror pockets" },
                new() { Name = "Reverse Parking Sensor Kit", Category = "Safety", ItemType = "Accessory", Price = 1599, CostPrice = 900, StockQuantity = 20, MinStockAlert = 4, Brand = "ParkAssist", Description = "4-ultrasonic sensor kit with LED buzzer distance display" },

                // Used Cars
                new() { Name = "Maruti Suzuki Swift VXi 2021", Category = "Used Cars", ItemType = "UsedCar", Price = 540000, CostPrice = 500000, StockQuantity = 1, MinStockAlert = 1, Brand = "Maruti Suzuki", Description = "Single owner, 32,000 km, Petrol, Manual, Full Service Records, Insurance valid" },
                new() { Name = "Hyundai i20 Asta (O) 2020", Category = "Used Cars", ItemType = "UsedCar", Price = 620000, CostPrice = 580000, StockQuantity = 1, MinStockAlert = 1, Brand = "Hyundai", Description = "Sunroof, Petrol Manual, 28,500 km, Starry Night, Pristine Condition" },
                new() { Name = "Tata Nexon XZ+ 2022", Category = "Used Cars", ItemType = "UsedCar", Price = 950000, CostPrice = 890000, StockQuantity = 1, MinStockAlert = 1, Brand = "Tata Motors", Description = "Diesel Manual, 22,000 km, 5-Star Safety, Dual Tone Foliage Green" },
                new() { Name = "Honda City VX 2019", Category = "Used Cars", ItemType = "UsedCar", Price = 780000, CostPrice = 720000, StockQuantity = 1, MinStockAlert = 1, Brand = "Honda", Description = "i-VTEC Petrol Automatic CVT, 44,000 km, Golden Brown, Leather seats" }
            };

            await context.Products.AddRangeAsync(products);
            await context.SaveChangesAsync();
        }

        // 4. Seed Car Wash Services (Based on realistic Indian automotive service pricing)
        if (!await context.CarWashServices.AnyAsync())
        {
            var washServices = new List<CarWashService>
            {
                // Hatchback
                new() { Name = "Express Foam Exterior Wash", VehicleType = "Hatchback", Price = 299, EstimatedDurationMinutes = 25, Description = "High pressure snow foam wash, tyre dressing & rim cleaning, glass wipedown" },
                new() { Name = "Premium Foam Wash + Interior Vacuum", VehicleType = "Hatchback", Price = 499, EstimatedDurationMinutes = 45, Description = "Exterior snow foam wash, underbody rinse, cabin interior vacuuming, dashboard polish" },
                new() { Name = "Deep Interior Steam Sanitization", VehicleType = "Hatchback", Price = 1399, EstimatedDurationMinutes = 90, Description = "Upholstery shampooing, roof fabric cleaning, steam disinfectant AC vents & seat restoration" },
                new() { Name = "Teflon Exterior Polish & Shine", VehicleType = "Hatchback", Price = 1199, EstimatedDurationMinutes = 75, Description = "Machine buffer applied polymer teflon sealant for long-lasting gloss & water beading" },

                // Sedan
                new() { Name = "Express Foam Exterior Wash", VehicleType = "Sedan", Price = 399, EstimatedDurationMinutes = 30, Description = "High pressure snow foam wash, tyre dressing & rim cleaning, glass wipedown" },
                new() { Name = "Premium Foam Wash + Interior Vacuum", VehicleType = "Sedan", Price = 649, EstimatedDurationMinutes = 50, Description = "Exterior snow foam wash, underbody wash, boot & cabin vacuum, dashboard & trim UV conditioning" },
                new() { Name = "Deep Interior Steam Sanitization", VehicleType = "Sedan", Price = 1699, EstimatedDurationMinutes = 100, Description = "Leather / fabric conditioning, 5-seater steam extraction, roof & floor mat extraction" },
                new() { Name = "Teflon Exterior Polish & Shine", VehicleType = "Sedan", Price = 1499, EstimatedDurationMinutes = 90, Description = "Machine buffing polish removing swirls, hydrophobic protective layer" },

                // SUV / MUV
                new() { Name = "Express Foam Exterior Wash", VehicleType = "SUV/MUV", Price = 499, EstimatedDurationMinutes = 35, Description = "Heavy vehicle snow foam wash, wheel arch de-mudding, tyre polish" },
                new() { Name = "Premium Foam Wash + Interior Vacuum", VehicleType = "SUV/MUV", Price = 799, EstimatedDurationMinutes = 60, Description = "Full SUV foam bath, underbody jet blast, 7-seater vacuuming, interior trim dressings" },
                new() { Name = "Deep Interior Steam Sanitization", VehicleType = "SUV/MUV", Price = 2099, EstimatedDurationMinutes = 120, Description = "Heavy duty 7-seater steam cleaning, boot spa, AC duct sanitization, door panel rejuvenation" },
                new() { Name = "Teflon Exterior Polish & Shine", VehicleType = "SUV/MUV", Price = 1899, EstimatedDurationMinutes = 110, Description = "SUV body 3-step high-gloss sealant, micro-scratch fill, glass water repellent coating" },

                // Luxury
                new() { Name = "Complete Detailing & Ceramic Spa", VehicleType = "Luxury", Price = 4999, EstimatedDurationMinutes = 180, Description = "Ultimate 360 care: Clay bar decontamination, 2-stage paint correction, ceramic sealant, leather spa" }
            };

            await context.CarWashServices.AddRangeAsync(washServices);
            await context.SaveChangesAsync();
        }

        // 5. Seed Initial Customer
        if (!await context.Customers.AnyAsync())
        {
            context.Customers.Add(new Customer
            {
                Name = "Walk-in Customer",
                PhoneNumber = "9999999999",
                VehicleNumber = "DL 01 AB 1234",
                VehicleModel = "Hyundai Creta",
                Address = "New Delhi, India"
            });
            await context.SaveChangesAsync();
        }

        // 6. Seed Default Service Slots (Bays & Capacity)
        if (!await context.ServiceSlots.AnyAsync())
        {
            var defaultSlots = new List<ServiceSlot>
            {
                new() { SlotName = "09:00 AM - 10:00 AM", StartTime = "09:00", EndTime = "10:00", Capacity = 3, IsActive = true },
                new() { SlotName = "10:00 AM - 11:00 AM", StartTime = "10:00", EndTime = "11:00", Capacity = 3, IsActive = true },
                new() { SlotName = "11:00 AM - 12:00 PM", StartTime = "11:00", EndTime = "12:00", Capacity = 3, IsActive = true },
                new() { SlotName = "12:00 PM - 01:00 PM", StartTime = "12:00", EndTime = "13:00", Capacity = 2, IsActive = true },
                new() { SlotName = "02:00 PM - 03:00 PM", StartTime = "14:00", EndTime = "15:00", Capacity = 3, IsActive = true },
                new() { SlotName = "03:00 PM - 04:00 PM", StartTime = "15:00", EndTime = "16:00", Capacity = 3, IsActive = true },
                new() { SlotName = "04:00 PM - 05:00 PM", StartTime = "16:00", EndTime = "17:00", Capacity = 3, IsActive = true },
                new() { SlotName = "05:00 PM - 06:00 PM", StartTime = "17:00", EndTime = "18:00", Capacity = 2, IsActive = true },
            };
            await context.ServiceSlots.AddRangeAsync(defaultSlots);
            await context.SaveChangesAsync();
        }

        // 6. Seed Default Vendors / Suppliers
        if (!await context.Vendors.AnyAsync())
        {
            var defaultVendors = new List<Vendor>
            {
                new()
                {
                    Name = "Bosch Automotive Wholesale India",
                    ContactPerson = "Rajesh Nair",
                    PhoneNumber = "9845012345",
                    Email = "orders@boschauto-supply.in",
                    Address = "Industrial Area, Peenya, Bengaluru",
                    GstNumber = "29AABCB1234A1Z5",
                    IsActive = true
                },
                new()
                {
                    Name = "AutoGrip Accessories & Styling Hub",
                    ContactPerson = "Vikram Sharma",
                    PhoneNumber = "9820054321",
                    Email = "supplies@autogrip-parts.com",
                    Address = "Automotive Mall, Andheri East, Mumbai",
                    GstNumber = "27AAACA5678B1Z2",
                    IsActive = true
                },
                new()
                {
                    Name = "Royal Pre-Owned Cars Wholesale Network",
                    ContactPerson = "Mohammad Farhan",
                    PhoneNumber = "9711098765",
                    Email = "inventory@royalpreownedcars.com",
                    Address = "Ring Road Automotive Hub, New Delhi",
                    GstNumber = "07AAACR9988C1Z8",
                    IsActive = true
                }
            };
            await context.Vendors.AddRangeAsync(defaultVendors);
            await context.SaveChangesAsync();
        }
    }

    private static async Task EnsureColumnsExistAsync(ApplicationDbContext context)
    {
        try
        {
            var connection = context.Database.GetDbConnection();
            await connection.OpenAsync();
            using var cmd = connection.CreateCommand();

            // Check Products table columns
            cmd.CommandText = "PRAGMA table_info(Products);";
            var existingProdCols = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (var reader = await cmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    existingProdCols.Add(reader.GetString(1));
                }
            }

            if (!existingProdCols.Contains("ImageUrlsJson"))
            {
                using var alterCmd = connection.CreateCommand();
                alterCmd.CommandText = "ALTER TABLE Products ADD COLUMN ImageUrlsJson TEXT NULL;";
                await alterCmd.ExecuteNonQueryAsync();
            }

            // Check Customers table columns
            cmd.CommandText = "PRAGMA table_info(Customers);";
            var existingCustCols = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (var reader = await cmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    existingCustCols.Add(reader.GetString(1));
                }
            }

            if (!existingCustCols.Contains("Address"))
            {
                using var alterCmd = connection.CreateCommand();
                alterCmd.CommandText = "ALTER TABLE Customers ADD COLUMN Address TEXT NULL;";
                await alterCmd.ExecuteNonQueryAsync();
            }
            if (!existingCustCols.Contains("TotalVisits"))
            {
                using var alterCmd = connection.CreateCommand();
                alterCmd.CommandText = "ALTER TABLE Customers ADD COLUMN TotalVisits INTEGER NOT NULL DEFAULT 1;";
                await alterCmd.ExecuteNonQueryAsync();
            }
            if (!existingCustCols.Contains("TotalSpent"))
            {
                using var alterCmd = connection.CreateCommand();
                alterCmd.CommandText = "ALTER TABLE Customers ADD COLUMN TotalSpent TEXT NOT NULL DEFAULT '0.0';";
                await alterCmd.ExecuteNonQueryAsync();
            }
            if (!existingCustCols.Contains("LastVisitAt"))
            {
                using var alterCmd = connection.CreateCommand();
                alterCmd.CommandText = "ALTER TABLE Customers ADD COLUMN LastVisitAt TEXT NOT NULL DEFAULT '2026-11-26 00:00:00';";
                await alterCmd.ExecuteNonQueryAsync();
            }

            // Check Bills table columns
            cmd.CommandText = "PRAGMA table_info(Bills);";
            var existingBillCols = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (var reader = await cmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    existingBillCols.Add(reader.GetString(1));
                }
            }

            if (!existingBillCols.Contains("CustomerAddress"))
            {
                using var alterCmd = connection.CreateCommand();
                alterCmd.CommandText = "ALTER TABLE Bills ADD COLUMN CustomerAddress TEXT NULL;";
                await alterCmd.ExecuteNonQueryAsync();
            }
            if (!existingBillCols.Contains("StaffName"))
            {
                using var alterCmd = connection.CreateCommand();
                alterCmd.CommandText = "ALTER TABLE Bills ADD COLUMN StaffName TEXT NOT NULL DEFAULT 'Admin';";
                await alterCmd.ExecuteNonQueryAsync();
            }
            if (!existingBillCols.Contains("StaffId"))
            {
                using var alterCmd = connection.CreateCommand();
                alterCmd.CommandText = "ALTER TABLE Bills ADD COLUMN StaffId TEXT NULL;";
                await alterCmd.ExecuteNonQueryAsync();
            }
            if (!existingBillCols.Contains("ServiceSlotId"))
            {
                using var alterCmd = connection.CreateCommand();
                alterCmd.CommandText = "ALTER TABLE Bills ADD COLUMN ServiceSlotId INTEGER NULL;";
                await alterCmd.ExecuteNonQueryAsync();
            }
            if (!existingBillCols.Contains("ServiceSlotName"))
            {
                using var alterCmd = connection.CreateCommand();
                alterCmd.CommandText = "ALTER TABLE Bills ADD COLUMN ServiceSlotName TEXT NULL;";
                await alterCmd.ExecuteNonQueryAsync();
            }
            if (!existingBillCols.Contains("ServiceBookingDate"))
            {
                using var alterCmd = connection.CreateCommand();
                alterCmd.CommandText = "ALTER TABLE Bills ADD COLUMN ServiceBookingDate TEXT NULL;";
                await alterCmd.ExecuteNonQueryAsync();
            }

            // Ensure Vendors & Purchase Orders SQLite tables exist
            using (var createTableCmd = connection.CreateCommand())
            {
                createTableCmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Vendors (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        ContactPerson TEXT NULL,
                        PhoneNumber TEXT NOT NULL,
                        Email TEXT NULL,
                        Address TEXT NULL,
                        GstNumber TEXT NULL,
                        IsActive INTEGER NOT NULL DEFAULT 1,
                        CreatedAt TEXT NOT NULL
                    );

                    CREATE TABLE IF NOT EXISTS PurchaseOrders (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        PoNumber TEXT NOT NULL,
                        VendorId INTEGER NOT NULL,
                        VendorName TEXT NOT NULL,
                        OrderDate TEXT NOT NULL,
                        ReceivedDate TEXT NULL,
                        Status TEXT NOT NULL DEFAULT 'Received',
                        Subtotal TEXT NOT NULL DEFAULT '0.0',
                        ShippingCharges TEXT NOT NULL DEFAULT '0.0',
                        OtherCharges TEXT NOT NULL DEFAULT '0.0',
                        DiscountAmount TEXT NOT NULL DEFAULT '0.0',
                        TotalAmount TEXT NOT NULL DEFAULT '0.0',
                        Notes TEXT NULL,
                        CreatedByStaff TEXT NOT NULL DEFAULT 'Admin',
                        StockAdded INTEGER NOT NULL DEFAULT 0,
                        CreatedAt TEXT NOT NULL,
                        FOREIGN KEY (VendorId) REFERENCES Vendors(Id) ON DELETE RESTRICT
                    );

                    CREATE TABLE IF NOT EXISTS PurchaseOrderItems (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        PurchaseOrderId INTEGER NOT NULL,
                        ProductId INTEGER NULL,
                        ItemName TEXT NOT NULL,
                        ItemType TEXT NOT NULL DEFAULT 'Accessory',
                        Quantity INTEGER NOT NULL DEFAULT 1,
                        UnitCostPrice TEXT NOT NULL DEFAULT '0.0',
                        NewSellingPrice TEXT NULL,
                        TotalCost TEXT NOT NULL DEFAULT '0.0',
                        FOREIGN KEY (PurchaseOrderId) REFERENCES PurchaseOrders(Id) ON DELETE CASCADE,
                        FOREIGN KEY (ProductId) REFERENCES Products(Id) ON DELETE SET NULL
                    );
                ";
                await createTableCmd.ExecuteNonQueryAsync();
            }

            // Check PurchaseOrders columns
            cmd.CommandText = "PRAGMA table_info(PurchaseOrders);";
            var existingPoCols = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (var reader = await cmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    existingPoCols.Add(reader.GetString(1));
                }
            }

            if (!existingPoCols.Contains("Subtotal"))
            {
                using var alterCmd = connection.CreateCommand();
                alterCmd.CommandText = "ALTER TABLE PurchaseOrders ADD COLUMN Subtotal TEXT NOT NULL DEFAULT '0.0';";
                await alterCmd.ExecuteNonQueryAsync();
            }
            if (!existingPoCols.Contains("ShippingCharges"))
            {
                using var alterCmd = connection.CreateCommand();
                alterCmd.CommandText = "ALTER TABLE PurchaseOrders ADD COLUMN ShippingCharges TEXT NOT NULL DEFAULT '0.0';";
                await alterCmd.ExecuteNonQueryAsync();
            }
            if (!existingPoCols.Contains("OtherCharges"))
            {
                using var alterCmd = connection.CreateCommand();
                alterCmd.CommandText = "ALTER TABLE PurchaseOrders ADD COLUMN OtherCharges TEXT NOT NULL DEFAULT '0.0';";
                await alterCmd.ExecuteNonQueryAsync();
            }
            if (!existingPoCols.Contains("DiscountAmount"))
            {
                using var alterCmd = connection.CreateCommand();
                alterCmd.CommandText = "ALTER TABLE PurchaseOrders ADD COLUMN DiscountAmount TEXT NOT NULL DEFAULT '0.0';";
                await alterCmd.ExecuteNonQueryAsync();
            }

            // Check PurchaseOrderItems columns
            cmd.CommandText = "PRAGMA table_info(PurchaseOrderItems);";
            var existingPoItemCols = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (var reader = await cmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    existingPoItemCols.Add(reader.GetString(1));
                }
            }

            if (!existingPoItemCols.Contains("NewSellingPrice"))
            {
                using var alterCmd = connection.CreateCommand();
                alterCmd.CommandText = "ALTER TABLE PurchaseOrderItems ADD COLUMN NewSellingPrice TEXT NULL;";
                await alterCmd.ExecuteNonQueryAsync();
            }

            await connection.CloseAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Schema check note: {ex.Message}");
        }
    }
}
