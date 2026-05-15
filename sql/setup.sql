IF DB_ID('BookstoreDb') IS NULL
BEGIN
    CREATE DATABASE BookstoreDb;
END
GO

USE BookstoreDb;
GO

IF OBJECT_ID('dbo.Books', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Books
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Title NVARCHAR(200) NOT NULL,
        Author NVARCHAR(150) NOT NULL,
        Price DECIMAL(10,2) NOT NULL CHECK (Price > 0),
        Stock INT NOT NULL CHECK (Stock >= 0),
        CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
    );
END
GO

IF OBJECT_ID('dbo.sp_AddBook', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_AddBook;
GO
CREATE PROCEDURE dbo.sp_AddBook
    @Title NVARCHAR(200),
    @Author NVARCHAR(150),
    @Price DECIMAL(10,2),
    @Stock INT,
    @NewBookId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Books (Title, Author, Price, Stock)
    VALUES (@Title, @Author, @Price, @Stock);

    SET @NewBookId = SCOPE_IDENTITY();
END
GO

IF OBJECT_ID('dbo.sp_UpdateBook', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_UpdateBook;
GO
CREATE PROCEDURE dbo.sp_UpdateBook
    @Id INT,
    @Title NVARCHAR(200),
    @Author NVARCHAR(150),
    @Price DECIMAL(10,2),
    @Stock INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Books
    SET Title = @Title,
        Author = @Author,
        Price = @Price,
        Stock = @Stock
    WHERE Id = @Id;
END
GO

IF OBJECT_ID('dbo.sp_DeleteBook', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_DeleteBook;
GO
CREATE PROCEDURE dbo.sp_DeleteBook
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Books WHERE Id = @Id;
END
GO
