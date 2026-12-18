-- Run this once in SSMS (New Query) before starting the apps.
IF DB_ID('PrintingShopDB') IS NULL
    CREATE DATABASE PrintingShopDB;
GO
USE PrintingShopDB;
GO

IF OBJECT_ID('dbo.Customers') IS NULL
CREATE TABLE dbo.Customers (
    CustomerId INT IDENTITY(1,1) PRIMARY KEY,
    Name       NVARCHAR(100) NOT NULL UNIQUE
);
GO

IF OBJECT_ID('dbo.Orders') IS NULL
CREATE TABLE dbo.Orders (
    OrderId       INT IDENTITY(1,1) PRIMARY KEY,
    CustomerId    INT NOT NULL REFERENCES dbo.Customers(CustomerId),
    PaperSize     NVARCHAR(20) NOT NULL
                  CHECK (PaperSize IN ('Short','Long/Legal','A4')),
    Copies        INT NOT NULL CHECK (Copies BETWEEN 1 AND 50),
    TotalPrice    INT NOT NULL,
    Status        NVARCHAR(20) NOT NULL DEFAULT 'Pending'
                  CHECK (Status IN ('Pending','Printing','Done')),
    StatusUpdated BIT NOT NULL DEFAULT 0,
    CreatedAt     DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    IsPaid        BIT NOT NULL DEFAULT 0,
    AmountPaid    INT NOT NULL DEFAULT 0,
    ChangeGiven   INT NOT NULL DEFAULT 0,
    PaidAt        DATETIME2 NULL
);
GO
