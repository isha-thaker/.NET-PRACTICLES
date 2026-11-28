-- Run in SSMS (optional - the app also creates this automatically on first run)
IF DB_ID('InventoryDB') IS NULL
    CREATE DATABASE InventoryDB;
GO

USE InventoryDB;
GO

IF OBJECT_ID('dbo.Products', 'U') IS NULL
CREATE TABLE dbo.Products
(
    ProductId   INT IDENTITY(1,1) PRIMARY KEY,
    ProductName NVARCHAR(100) NOT NULL,
    Quantity    INT           NOT NULL DEFAULT 0,
    Price       DECIMAL(18,2) NOT NULL DEFAULT 0
);
GO

-- Optional sample data
-- INSERT INTO Products (ProductName, Quantity, Price) VALUES
-- ('Headphones', 50, 1800), ('Phones', 30, 15000), ('Watches', 60, 5000);
