# LibraryManagementSystemMS

Library Management System for Marina Skies by Vikramaditya Jakkula


# Library Management System (SQL Server + C# Windows Forms)

## Step 1: SQL Server Database Setup
1. Open **SQL Server Management Studio (SSMS)** (or `sqlcmd`) and connect to your local SQL Server instance.
2. Open and execute `create_library_database.sql` (included in the SQL download and also inside the `SQL` folder of the C# solution ZIP).
3. This creates the `library` database, the `Books`, `BooksTaken`, and `BooksReturned` tables with foreign keys and constraints, and populates sample data.

## Step 2: C# Windows Forms Application Setup
1. Extract `LibraryManagementSystem.zip`.
2. Open `LibraryManagementSystem.sln` in **Visual Studio**.
3. Check `LibraryManagementSystem\App.config` and update `LibraryDbConnection` if your SQL Server instance name differs from `localhost\SQLEXPRESS` (for example, `(localdb)\MSSQLLocalDB` or `localhost`).
4. Build and run (`F5` / Start).

### Included Windows Forms
- **MainForm**: Displays the `Books` catalog from SQL Server, supports live keyword filtering, and opens the management forms.
- **EnterBookForm**: Adds new books into `dbo.Books` and previews the updated catalog.
- **BooksTakenForm**: Queries borrowed books by user name (with an option for active unreturned books only) and issues new books into `dbo.BooksTaken` while decrementing `AvailableCopies` inside a SQL transaction.
- **ReturnBookForm**: Selects an active borrowed record from `dbo.BooksTaken`, sets `IsReturned = 1`, inserts a row into `dbo.BooksReturned`, and increments `AvailableCopies` in `dbo.Books` inside a SQL transaction.


Other Links:

[Vikramaditya Jakkula Youtube](https://www.youtube.com/@VikramadityaJakkula)

[Vikramaditya Jakkula Credly](https://www.credly.com/users/vikramaditya-jakkula/badges/credly)

[Vikramaditya Jakkula Google Books](https://www.google.com/search?udm=36&q=inauthor%3Avikramaditya+jakkula)
