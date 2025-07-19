CREATE DATABASE EcommerceDb;
GO

USE EcommerceDb;
GO

CREATE TABLE Customers (
    Id INT PRIMARY KEY IDENTITY,
    Name NVARCHAR(100),
    Username NVARCHAR(50),
    Email NVARCHAR(100)
);
GO

CREATE TABLE Products (
    Id INT PRIMARY KEY IDENTITY,
    Name NVARCHAR(100),
    Price DECIMAL(18, 2),
    Stock INT,
    Category NVARCHAR(50)
);
GO

CREATE TABLE CustomerOrders (
    Id INT PRIMARY KEY IDENTITY,
    CustomerId INT,
    OrderDate DATETIME,
    FOREIGN KEY (CustomerId) REFERENCES Customers(Id)
);
GO

CREATE TABLE OrderDetails (
    Id INT PRIMARY KEY IDENTITY,
    CustomerOrderId INT,
    ProductId INT,
    Quantity INT,
    UnitPrice DECIMAL(18, 2),
    FOREIGN KEY (CustomerOrderId) REFERENCES CustomerOrders(Id),
    FOREIGN KEY (ProductId) REFERENCES Products(Id)
);
GO
