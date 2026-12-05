-- =============================================================================
-- RunAll.sql  -  creates or upgrades the whole CarAccessories database.
-- Requires SQLCMD mode (SSMS: Query menu > SQLCMD Mode) or the sqlcmd CLI:
--   sqlcmd -S "<server>\SQLEXPRESS" -U <user> -P <password> -i RunAll.sql
-- Run it from this Scripts folder so the :r relative paths resolve.
-- Every script is idempotent (IF NOT EXISTS / COL_LENGTH checks), so it is
-- safe on a new database AND on an existing one that is missing columns/tables.
-- =============================================================================
:on error exit
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

:r .\00_CreateDatabase.sql
:r .\01_Identity_Tables.sql
:r .\02_Products.sql
:r .\03_CarWashServices.sql
:r .\04_Customers.sql
:r .\05_ServiceSlots.sql
:r .\06_Bills.sql
:r .\07_BillItems.sql
:r .\08_StockMovements.sql
:r .\09_ServiceSlotBookings.sql
:r .\10_Vendors.sql
:r .\11_PurchaseOrders.sql
:r .\12_PurchaseOrderItems.sql
:r .\90_SeedData.sql

PRINT N'CarAccessories database is up to date.';
