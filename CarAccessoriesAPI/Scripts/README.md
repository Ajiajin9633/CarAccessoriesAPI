# Database scripts (SQL Server)

One script per EF Core model, numbered in foreign-key dependency order.
Every script is **idempotent**: it creates the table if it is missing and adds any
missing columns or indexes if the table already exists. That makes these scripts
the way to bring an older database up to date with the current models.

| # | Script | Model(s) | Table(s) |
|---|--------|----------|----------|
| 00 | `00_CreateDatabase.sql` | – | database `CarAccessories` |
| 01 | `01_Identity_Tables.sql` | `ApplicationUser`, `IdentityRole` | `AspNet*` (7 tables) |
| 02 | `02_Products.sql` | `Product` | `Products` |
| 03 | `03_CarWashServices.sql` | `CarWashService` | `CarWashServices` |
| 04 | `04_Customers.sql` | `Customer` | `Customers` |
| 05 | `05_ServiceSlots.sql` | `ServiceSlot` | `ServiceSlots` |
| 06 | `06_Bills.sql` | `Bill` | `Bills` |
| 07 | `07_BillItems.sql` | `BillItem` | `BillItems` |
| 08 | `08_StockMovements.sql` | `StockMovement` | `StockMovements` |
| 09 | `09_ServiceSlotBookings.sql` | `ServiceSlotBooking` | `ServiceSlotBookings` |
| 10 | `10_Vendors.sql` | `Vendor` | `Vendors` |
| 11 | `11_PurchaseOrders.sql` | `PurchaseOrder` | `PurchaseOrders` |
| 12 | `12_PurchaseOrderItems.sql` | `PurchaseOrderItem` | `PurchaseOrderItems` |
| 90 | `90_SeedData.sql` | – | roles, products, wash packages, slots, vendors, walk-in customer |

## How to run

**All at once (sqlcmd):**

```
cd CarAccessoriesAPI\Scripts
sqlcmd -S "YOURSERVER\SQLEXPRESS" -U <user> -P <password> -i RunAll.sql
```

**SSMS:** open `RunAll.sql`, turn on *Query > SQLCMD Mode*, and run it. You can also
open the numbered files one at a time and run them in order.

Staff logins are **not** seeded by SQL, because ASP.NET Identity has to hash the passwords.
Start the API once and `DbInitializer` creates the default Admin, Manager and Staff accounts.

## What these scripts fix compared with `CarAccessoriesDB_Schema.sql`

The old single-file script no longer matches the C# models:

- **Missing tables:** `Vendors`, `PurchaseOrders`, `PurchaseOrderItems`. Without them the Purchases screen fails.
- **Missing column:** `Bills.PaymentStatus`. Without it, saving any bill fails with *Invalid column name*.
- **Missing column:** `Products.ImageUrlsJson`, which holds the multi-image gallery.
- `Products.ImageUrl` was `NVARCHAR(500)`; the model allows unlimited length.
- `Category` and `ItemType` were nullable; the model requires them.

`EnsureCreated()` in `DbInitializer` does **not** add new tables or columns to a
SQL Server database that already exists. The SQLite-only `EnsureColumnsExistAsync`
also never runs on SQL Server. Until the project moves to EF Core Migrations,
re-run these scripts after every model change.

## When you change a model

1. Edit `Models/<Model>.cs`.
2. In the matching `NN_<Table>.sql`, add the column to `CREATE TABLE`.
3. In the same file, add an upgrade line:
   `IF COL_LENGTH(N'dbo.<Table>', N'<Column>') IS NULL ALTER TABLE dbo.<Table> ADD ...;`
4. Run the script against every environment's database.
