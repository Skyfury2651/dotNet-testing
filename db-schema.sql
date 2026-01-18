

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Products')
BEGIN
    CREATE TABLE Products (
        Id INT PRIMARY KEY IDENTITY(1,1),
        Name NVARCHAR(MAX) NOT NULL,
        Price DECIMAL(18,2) NOT NULL,
        Stock INT NOT NULL,
        Category NVARCHAR(MAX) NOT NULL
    );

    -- Insert Seed Data
    INSERT INTO Products (Name, Price, Stock, Category) VALUES 
    ('Gaming Laptop', 1500.00, 5, 'Electronics'),
    ('Wireless Mouse', 25.50, 100, 'Electronics'),
    ('Mechanical Keyboard', 85.00, 40, 'Electronics'),
    ('Monitor 4K', 350.00, 20, 'Electronics');
END
GO

-- Stored Procedures

CREATE OR ALTER PROCEDURE sp_GetAllProducts
AS
BEGIN
    SELECT * FROM Products;
END
GO

CREATE OR ALTER PROCEDURE sp_GetProductById
    @Id INT
AS
BEGIN
    SELECT * FROM Products WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE sp_CreateProduct
    @Name NVARCHAR(MAX),
    @Price DECIMAL(18,2),
    @Stock INT,
    @Category NVARCHAR(MAX)
AS
BEGIN
    INSERT INTO Products (Name, Price, Stock, Category)
    VALUES (@Name, @Price, @Stock, @Category);
    SELECT SCOPE_IDENTITY();
END
GO

CREATE OR ALTER PROCEDURE sp_UpdateProduct
    @Id INT,
    @Name NVARCHAR(MAX),
    @Price DECIMAL(18,2),
    @Stock INT,
    @Category NVARCHAR(MAX)
AS
BEGIN
    UPDATE Products
    SET Name = @Name,
        Price = @Price,
        Stock = @Stock,
        Category = @Category
    WHERE Id = @Id;
    
    RETURN @@ROWCOUNT;
END
GO

CREATE OR ALTER PROCEDURE sp_DeleteProduct
    @Id INT
AS
BEGIN
    DELETE FROM Products WHERE Id = @Id;
    RETURN @@ROWCOUNT;
END
GO
