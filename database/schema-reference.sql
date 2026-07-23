-- =====================================================================
-- Este script é apenas uma REFERÊNCIA do schema gerado pelo Entity
-- Framework Core. Você NÃO precisa executá-lo manualmente: rode
-- "dotnet ef database update" (veja o README) e o EF Core cria todas
-- as tabelas abaixo (mais as tabelas do ASP.NET Identity: AspNetUsers,
-- AspNetRoles, AspNetUserRoles, etc.) automaticamente.
--
-- Use este arquivo apenas para consulta rápida da modelagem ou caso
-- precise recriar o banco manualmente em um ambiente sem o SDK do .NET.
-- =====================================================================

CREATE TABLE Brands (
    Id INT IDENTITY PRIMARY KEY,
    Name NVARCHAR(150) NOT NULL,
    Slug NVARCHAR(180) NOT NULL UNIQUE,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL,
    UpdatedAt DATETIME2 NULL
);

CREATE TABLE Categories (
    Id INT IDENTITY PRIMARY KEY,
    Name NVARCHAR(150) NOT NULL,
    Slug NVARCHAR(180) NOT NULL UNIQUE,
    ParentCategoryId INT NULL REFERENCES Categories(Id),
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL,
    UpdatedAt DATETIME2 NULL
);

CREATE TABLE Products (
    Id INT IDENTITY PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL,
    Slug NVARCHAR(220) NOT NULL UNIQUE,
    Description NVARCHAR(MAX) NOT NULL,
    ShortDescription NVARCHAR(500) NOT NULL,
    Price DECIMAL(10,2) NOT NULL,
    Sku NVARCHAR(80) NOT NULL,
    BrandId INT NOT NULL REFERENCES Brands(Id),
    CategoryId INT NOT NULL REFERENCES Categories(Id),
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL,
    UpdatedAt DATETIME2 NULL
);

CREATE TABLE ProductVariants (
    Id INT IDENTITY PRIMARY KEY,
    ProductId INT NOT NULL REFERENCES Products(Id),
    Size NVARCHAR(20) NOT NULL,
    Color NVARCHAR(60) NOT NULL,
    Model NVARCHAR(100) NULL,
    Sku NVARCHAR(80) NOT NULL UNIQUE,
    StockQuantity INT NOT NULL DEFAULT 0,
    PriceOverride DECIMAL(10,2) NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL,
    UpdatedAt DATETIME2 NULL
);

CREATE TABLE ProductImages (
    Id INT IDENTITY PRIMARY KEY,
    ProductId INT NOT NULL REFERENCES Products(Id),
    Url NVARCHAR(500) NOT NULL,
    AltText NVARCHAR(200) NULL,
    IsMain BIT NOT NULL DEFAULT 0,
    SortOrder INT NOT NULL DEFAULT 0,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL,
    UpdatedAt DATETIME2 NULL
);

CREATE TABLE Addresses (
    Id INT IDENTITY PRIMARY KEY,
    CustomerId NVARCHAR(450) NOT NULL,
    Label NVARCHAR(50) NOT NULL,
    ZipCode NVARCHAR(15) NOT NULL,
    Street NVARCHAR(200) NOT NULL,
    Number NVARCHAR(20) NOT NULL,
    Complement NVARCHAR(100) NULL,
    District NVARCHAR(100) NOT NULL,
    City NVARCHAR(100) NOT NULL,
    State NVARCHAR(2) NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL,
    UpdatedAt DATETIME2 NULL
);

CREATE TABLE Carts (
    Id INT IDENTITY PRIMARY KEY,
    CustomerId NVARCHAR(450) NULL,
    AnonymousId NVARCHAR(64) NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL,
    UpdatedAt DATETIME2 NULL
);

CREATE TABLE CartItems (
    Id INT IDENTITY PRIMARY KEY,
    CartId INT NOT NULL REFERENCES Carts(Id),
    ProductVariantId INT NOT NULL REFERENCES ProductVariants(Id),
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(10,2) NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL,
    UpdatedAt DATETIME2 NULL
);

CREATE TABLE Orders (
    Id INT IDENTITY PRIMARY KEY,
    OrderNumber NVARCHAR(40) NOT NULL UNIQUE,
    CustomerId NVARCHAR(450) NOT NULL,
    ShippingAddressId INT NOT NULL REFERENCES Addresses(Id),
    Status INT NOT NULL,
    PaymentStatus INT NOT NULL,
    PaymentMethod NVARCHAR(40) NOT NULL,
    PaymentTransactionId NVARCHAR(100) NULL,
    ShippingMethod NVARCHAR(60) NOT NULL,
    ShippingCost DECIMAL(10,2) NOT NULL,
    EstimatedShippingDays INT NOT NULL,
    Subtotal DECIMAL(10,2) NOT NULL,
    Total DECIMAL(10,2) NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL,
    UpdatedAt DATETIME2 NULL
);

CREATE TABLE OrderItems (
    Id INT IDENTITY PRIMARY KEY,
    OrderId INT NOT NULL REFERENCES Orders(Id),
    ProductVariantId INT NOT NULL REFERENCES ProductVariants(Id),
    ProductNameSnapshot NVARCHAR(200) NOT NULL,
    SizeSnapshot NVARCHAR(20) NOT NULL,
    ColorSnapshot NVARCHAR(60) NOT NULL,
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(10,2) NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL,
    UpdatedAt DATETIME2 NULL
);

CREATE TABLE ContactMessages (
    Id INT IDENTITY PRIMARY KEY,
    Name NVARCHAR(150) NOT NULL,
    Email NVARCHAR(200) NOT NULL,
    Phone NVARCHAR(30) NULL,
    Subject NVARCHAR(200) NOT NULL,
    Message NVARCHAR(2000) NOT NULL,
    Answered BIT NOT NULL DEFAULT 0,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL,
    UpdatedAt DATETIME2 NULL
);
