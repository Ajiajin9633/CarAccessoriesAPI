-- =============================================================================
-- 00_CreateDatabase.sql
-- Creates the CarAccessories database if it does not exist.
-- Database name must match "Database=" in appsettings.json -> SqlServerConnection.
-- =============================================================================
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'CarAccessories')
BEGIN
    CREATE DATABASE [CarAccessories];
END
GO
USE [CarAccessories];
GO
