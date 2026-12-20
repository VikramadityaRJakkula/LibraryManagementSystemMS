-- ============================================================================
-- Library Management System - Microsoft SQL Server Database Script
-- Database: library
-- Tables: Books, BooksTaken, BooksReturned
-- ============================================================================

IF DB_ID(N'library') IS NULL
BEGIN
    CREATE DATABASE [library];
END
GO

USE [library];
GO

-- Drop tables in dependency order if re-running script
IF OBJECT_ID(N'dbo.BooksReturned', N'U') IS NOT NULL
    DROP TABLE dbo.BooksReturned;
IF OBJECT_ID(N'dbo.BooksTaken', N'U') IS NOT NULL
    DROP TABLE dbo.BooksTaken;
IF OBJECT_ID(N'dbo.Books', N'U') IS NOT NULL
    DROP TABLE dbo.Books;
GO

-- 1. Books Table
CREATE TABLE dbo.Books (
    BookId INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(200) NOT NULL,
    Author NVARCHAR(150) NOT NULL,
    ISBN NVARCHAR(30) NULL,
    Category NVARCHAR(80) NOT NULL DEFAULT N'General',
    TotalCopies INT NOT NULL CONSTRAINT CK_Books_TotalCopies CHECK (TotalCopies >= 0),
    AvailableCopies INT NOT NULL CONSTRAINT CK_Books_AvailableCopies CHECK (AvailableCopies >= 0),
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    CONSTRAINT CK_Books_AvailableVsTotal CHECK (AvailableCopies <= TotalCopies)
);
GO

-- 2. BooksTaken Table (Tracks issued/borrowed books; IsReturned indicates if returned)
CREATE TABLE dbo.BooksTaken (
    TakenId INT IDENTITY(1,1) PRIMARY KEY,
    BookId INT NOT NULL,
    UserName NVARCHAR(150) NOT NULL,
    UserEmail NVARCHAR(150) NULL,
    TakenDate DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    DueDate DATETIME2 NOT NULL,
    IsReturned BIT NOT NULL DEFAULT 0,
    Notes NVARCHAR(300) NULL,
    CONSTRAINT FK_BooksTaken_Books FOREIGN KEY (BookId) REFERENCES dbo.Books(BookId)
);
GO

-- 3. BooksReturned Table (Records return transactions linked to BooksTaken)
CREATE TABLE dbo.BooksReturned (
    ReturnId INT IDENTITY(1,1) PRIMARY KEY,
    TakenId INT NOT NULL UNIQUE,
    BookId INT NOT NULL,
    UserName NVARCHAR(150) NOT NULL,
    ReturnedDate DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    BookCondition NVARCHAR(60) NOT NULL DEFAULT N'Good',
    FineAmount DECIMAL(10, 2) NOT NULL DEFAULT 0.00,
    Remarks NVARCHAR(300) NULL,
    CONSTRAINT FK_BooksReturned_BooksTaken FOREIGN KEY (TakenId) REFERENCES dbo.BooksTaken(TakenId),
    CONSTRAINT FK_BooksReturned_Books FOREIGN KEY (BookId) REFERENCES dbo.Books(BookId)
);
GO

-- Indexes for common lookups
CREATE INDEX IX_Books_Title ON dbo.Books(Title);
CREATE INDEX IX_BooksTaken_UserName_IsReturned ON dbo.BooksTaken(UserName, IsReturned);
CREATE INDEX IX_BooksReturned_UserName ON dbo.BooksReturned(UserName);
GO

-- ============================================================================
-- Sample Data
-- ============================================================================

INSERT INTO dbo.Books (Title, Author, ISBN, Category, TotalCopies, AvailableCopies)
VALUES
    (N'Clean Code: A Handbook of Agile Software Craftsmanship', N'Robert C. Martin', N'978-0132350884', N'Software Engineering', 5, 3),
    (N'The Pragmatic Programmer', N'Andrew Hunt, David Thomas', N'978-0135957059', N'Software Engineering', 4, 3),
    (N'Database System Concepts', N'Abraham Silberschatz, Henry F. Korth, S. Sudarshan', N'978-0078022159', N'Databases', 6, 5),
    (N'Introduction to Algorithms', N'Thomas H. Cormen', N'978-0262033848', N'Algorithms', 3, 2),
    (N'Design Patterns: Elements of Reusable Object-Oriented Software', N'Erich Gamma, Richard Helm, Ralph Johnson, John Vlissides', N'978-0201633610', N'Architecture', 4, 4),
    (N'Artificial Intelligence: A Modern Approach', N'Stuart Russell, Peter Norvig', N'978-0134610993', N'Artificial Intelligence', 5, 4),
    (N'Dune', N'Frank Herbert', N'978-0441172719', N'Fiction', 3, 2),
    (N'Atomic Habits', N'James Clear', N'978-0735211292', N'Productivity', 4, 3);
GO

-- Sample BooksTaken records:
-- TakenId 1: Returned
-- TakenId 2: Currently borrowed by Aarav Sharma (Not returned)
-- TakenId 3: Currently borrowed by Priya Nair (Not returned)
-- TakenId 4: Returned
-- TakenId 5: Currently borrowed by Rohan Verma (Not returned)
-- TakenId 6: Currently borrowed by Ananya Rao (Not returned)
-- TakenId 7: Currently borrowed by Vikram Patel (Not returned)
INSERT INTO dbo.BooksTaken (BookId, UserName, UserEmail, TakenDate, DueDate, IsReturned, Notes)
VALUES
    (1, N'Aarav Sharma', N'aarav.sharma@example.com', DATEADD(DAY, -20, SYSDATETIME()), DATEADD(DAY, -6, SYSDATETIME()), 1, N'Completed reading'),
    (1, N'Aarav Sharma', N'aarav.sharma@example.com', DATEADD(DAY, -5, SYSDATETIME()), DATEADD(DAY, 9, SYSDATETIME()), 0, N'Reference for refactoring'),
    (2, N'Priya Nair', N'priya.nair@example.com', DATEADD(DAY, -7, SYSDATETIME()), DATEADD(DAY, 7, SYSDATETIME()), 0, N'Team reading group'),
    (3, N'Rohan Verma', N'rohan.verma@example.com', DATEADD(DAY, -18, SYSDATETIME()), DATEADD(DAY, -4, SYSDATETIME()), 1, N'Exam prep'),
    (3, N'Rohan Verma', N'rohan.verma@example.com', DATEADD(DAY, -3, SYSDATETIME()), DATEADD(DAY, 11, SYSDATETIME()), 0, N'SQL indexing chapter'),
    (4, N'Ananya Rao', N'ananya.rao@example.com', DATEADD(DAY, -4, SYSDATETIME()), DATEADD(DAY, 10, SYSDATETIME()), 0, N'Graph algorithms'),
    (6, N'Vikram Patel', N'vikram.patel@example.com', DATEADD(DAY, -6, SYSDATETIME()), DATEADD(DAY, 8, SYSDATETIME()), 0, N'Search & ML chapters'),
    (7, N'Meera Krishnan', N'meera.k@example.com', DATEADD(DAY, -15, SYSDATETIME()), DATEADD(DAY, -1, SYSDATETIME()), 1, N'Fiction pick'),
    (8, N'Karthik Reddy', N'karthik.reddy@example.com', DATEADD(DAY, -2, SYSDATETIME()), DATEADD(DAY, 12, SYSDATETIME()), 0, N'Habit loop notes');
GO

-- Sample BooksReturned records matching TakenId 1, 4, and 8
INSERT INTO dbo.BooksReturned (TakenId, BookId, UserName, ReturnedDate, BookCondition, FineAmount, Remarks)
VALUES
    (1, 1, N'Aarav Sharma', DATEADD(DAY, -7, SYSDATETIME()), N'Good', 0.00, N'Returned on time'),
    (4, 3, N'Rohan Verma', DATEADD(DAY, -3, SYSDATETIME()), N'Good', 0.00, N'Pages intact'),
    (8, 7, N'Meera Krishnan', DATEADD(DAY, -2, SYSDATETIME()), N'Fair', 0.00, N'Minor cover crease');
GO

-- Quick verification queries
SELECT * FROM dbo.Books;
SELECT * FROM dbo.BooksTaken;
SELECT * FROM dbo.BooksReturned;
GO
