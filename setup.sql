IF DB_ID('ShopDb') IS NULL CREATE DATABASE ShopDb;
GO
USE ShopDb;
GO
CREATE TABLE Products (
    Id    INT IDENTITY PRIMARY KEY,
    Name  NVARCHAR(100) NOT NULL,
    Price DECIMAL(10,2) NOT NULL CHECK (Price > 0),
    Stock INT NOT NULL CHECK (Stock >= 0)
);
CREATE TABLE Orders (
    Id        INT IDENTITY PRIMARY KEY,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);
CREATE TABLE OrderItems (
    Id        INT IDENTITY PRIMARY KEY,
    OrderId   INT NOT NULL REFERENCES Orders(Id),
    ProductId INT NOT NULL REFERENCES Products(Id),
    Quantity  INT NOT NULL CHECK (Quantity > 0),
    UnitPrice DECIMAL(10,2) NOT NULL
);
INSERT INTO Products (Name, Price, Stock) VALUES
    (N'Notebook', 60, 100), (N'Pen', 10, 500), (N'Backpack', 899, 25);
GO
