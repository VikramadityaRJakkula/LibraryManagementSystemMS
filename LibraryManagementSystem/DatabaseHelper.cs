using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace LibraryManagementSystem
{
    public static class DatabaseHelper
    {
        public static string ConnectionString
        {
            get
            {
                var setting = ConfigurationManager.ConnectionStrings["LibraryDbConnection"];
                if (setting != null && !string.IsNullOrWhiteSpace(setting.ConnectionString))
                {
                    return setting.ConnectionString;
                }
                return @"Server=localhost\DESKTOP-C7HP5CC;Database=library;Integrated Security=True;TrustServerCertificate=True;";
            }
        }

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        public static DataTable ExecuteQuery(string sql, params SqlParameter[] parameters)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }

                using (var adapter = new SqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
        }

        public static int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static bool TestConnection(out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        public static void AddBook(string title, string author, string isbn, string category, int totalCopies)
        {
            const string sql = @"
                INSERT INTO dbo.Books (Title, Author, ISBN, Category, TotalCopies, AvailableCopies)
                VALUES (@Title, @Author, @ISBN, @Category, @TotalCopies, @TotalCopies);";

            ExecuteNonQuery(
                sql,
                new SqlParameter("@Title", SqlDbType.NVarChar, 200) { Value = title },
                new SqlParameter("@Author", SqlDbType.NVarChar, 150) { Value = author },
                new SqlParameter("@ISBN", SqlDbType.NVarChar, 30) { Value = string.IsNullOrWhiteSpace(isbn) ? (object)DBNull.Value : isbn.Trim() },
                new SqlParameter("@Category", SqlDbType.NVarChar, 80) { Value = string.IsNullOrWhiteSpace(category) ? "General" : category.Trim() },
                new SqlParameter("@TotalCopies", SqlDbType.Int) { Value = totalCopies }
            );
        }

        public static DataTable GetAllBooks(string searchKeyword = "")
        {
            const string sql = @"
                SELECT
                    BookId,
                    Title,
                    Author,
                    ISBN,
                    Category,
                    TotalCopies,
                    AvailableCopies,
                    CreatedAt
                FROM dbo.Books
                WHERE (@Search = N'' OR Title LIKE @Pattern OR Author LIKE @Pattern OR Category LIKE @Pattern)
                ORDER BY BookId;";

            string trimmed = (searchKeyword ?? string.Empty).Trim();
            return ExecuteQuery(
                sql,
                new SqlParameter("@Search", SqlDbType.NVarChar, 200) { Value = trimmed },
                new SqlParameter("@Pattern", SqlDbType.NVarChar, 202) { Value = "%" + trimmed + "%" }
            );
        }

        public static DataTable GetBooksTakenByUser(string userName, bool onlyActiveUnreturned = false)
        {
            string sql = @"
                SELECT
                    bt.TakenId,
                    bt.BookId,
                    b.Title AS BookTitle,
                    b.Author,
                    bt.UserName,
                    bt.UserEmail,
                    bt.TakenDate,
                    bt.DueDate,
                    CASE WHEN bt.IsReturned = 1 THEN N'Returned' ELSE N'Borrowed' END AS Status,
                    bt.IsReturned,
                    bt.Notes
                FROM dbo.BooksTaken bt
                INNER JOIN dbo.Books b ON bt.BookId = b.BookId
                WHERE (@UserName = N'' OR bt.UserName LIKE @UserPattern)
                " + (onlyActiveUnreturned ? "AND bt.IsReturned = 0 " : "") + @"
                ORDER BY bt.IsReturned ASC, bt.TakenDate DESC;";

            string trimmed = (userName ?? string.Empty).Trim();
            return ExecuteQuery(
                sql,
                new SqlParameter("@UserName", SqlDbType.NVarChar, 150) { Value = trimmed },
                new SqlParameter("@UserPattern", SqlDbType.NVarChar, 152) { Value = "%" + trimmed + "%" }
            );
        }

        public static DataTable GetDistinctBorrowers()
        {
            const string sql = @"
                SELECT DISTINCT UserName
                FROM dbo.BooksTaken
                ORDER BY UserName;";
            return ExecuteQuery(sql);
        }

        public static DataTable GetActiveBorrowedBooksForReturn(string userFilter = "")
        {
            const string sql = @"
                SELECT
                    bt.TakenId,
                    bt.BookId,
                    b.Title AS BookTitle,
                    bt.UserName,
                    bt.TakenDate,
                    bt.DueDate,
                    bt.Notes
                FROM dbo.BooksTaken bt
                INNER JOIN dbo.Books b ON bt.BookId = b.BookId
                WHERE bt.IsReturned = 0
                  AND (@Filter = N'' OR bt.UserName LIKE @Pattern OR b.Title LIKE @Pattern)
                ORDER BY bt.DueDate ASC, bt.TakenId ASC;";

            string trimmed = (userFilter ?? string.Empty).Trim();
            return ExecuteQuery(
                sql,
                new SqlParameter("@Filter", SqlDbType.NVarChar, 150) { Value = trimmed },
                new SqlParameter("@Pattern", SqlDbType.NVarChar, 152) { Value = "%" + trimmed + "%" }
            );
        }

        public static DataTable GetReturnedBooksHistory()
        {
            const string sql = @"
                SELECT
                    br.ReturnId,
                    br.TakenId,
                    br.BookId,
                    b.Title AS BookTitle,
                    br.UserName,
                    br.ReturnedDate,
                    br.BookCondition,
                    br.FineAmount,
                    br.Remarks
                FROM dbo.BooksReturned br
                INNER JOIN dbo.Books b ON br.BookId = b.BookId
                ORDER BY br.ReturnedDate DESC, br.ReturnId DESC;";
            return ExecuteQuery(sql);
        }

        public static void IssueBook(int bookId, string userName, string userEmail, DateTime dueDate, string notes)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        const string checkAndDecrementSql = @"
                            UPDATE dbo.Books
                            SET AvailableCopies = AvailableCopies - 1
                            WHERE BookId = @BookId AND AvailableCopies > 0;";

                        int rowsUpdated;
                        using (var cmd = new SqlCommand(checkAndDecrementSql, conn, tx))
                        {
                            cmd.Parameters.Add("@BookId", SqlDbType.Int).Value = bookId;
                            rowsUpdated = cmd.ExecuteNonQuery();
                        }

                        if (rowsUpdated == 0)
                        {
                            throw new InvalidOperationException("No available copies left for the selected book.");
                        }

                        const string insertTakenSql = @"
                            INSERT INTO dbo.BooksTaken (BookId, UserName, UserEmail, TakenDate, DueDate, IsReturned, Notes)
                            VALUES (@BookId, @UserName, @UserEmail, SYSDATETIME(), @DueDate, 0, @Notes);";

                        using (var cmd = new SqlCommand(insertTakenSql, conn, tx))
                        {
                            cmd.Parameters.Add("@BookId", SqlDbType.Int).Value = bookId;
                            cmd.Parameters.Add("@UserName", SqlDbType.NVarChar, 150).Value = userName.Trim();
                            cmd.Parameters.Add("@UserEmail", SqlDbType.NVarChar, 150).Value =
                                string.IsNullOrWhiteSpace(userEmail) ? (object)DBNull.Value : userEmail.Trim();
                            cmd.Parameters.Add("@DueDate", SqlDbType.DateTime2).Value = dueDate;
                            cmd.Parameters.Add("@Notes", SqlDbType.NVarChar, 300).Value =
                                string.IsNullOrWhiteSpace(notes) ? (object)DBNull.Value : notes.Trim();
                            cmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public static void RecordBookReturn(int takenId, DateTime returnedDate, string bookCondition, decimal fineAmount, string remarks)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        int bookId = 0;
                        string userName = string.Empty;
                        bool isReturned = false;

                        const string selectTakenSql = @"
                            SELECT BookId, UserName, IsReturned
                            FROM dbo.BooksTaken WITH (UPDLOCK, ROWLOCK)
                            WHERE TakenId = @TakenId;";

                        using (var cmd = new SqlCommand(selectTakenSql, conn, tx))
                        {
                            cmd.Parameters.Add("@TakenId", SqlDbType.Int).Value = takenId;
                            using (var reader = cmd.ExecuteReader())
                            {
                                if (!reader.Read())
                                {
                                    throw new InvalidOperationException("Selected borrowed record was not found.");
                                }
                                bookId = reader.GetInt32(0);
                                userName = reader.GetString(1);
                                isReturned = reader.GetBoolean(2);
                            }
                        }

                        if (isReturned)
                        {
                            throw new InvalidOperationException("This book has already been marked as returned.");
                        }

                        const string markReturnedSql = @"
                            UPDATE dbo.BooksTaken
                            SET IsReturned = 1
                            WHERE TakenId = @TakenId;";

                        using (var cmd = new SqlCommand(markReturnedSql, conn, tx))
                        {
                            cmd.Parameters.Add("@TakenId", SqlDbType.Int).Value = takenId;
                            cmd.ExecuteNonQuery();
                        }

                        const string insertReturnedSql = @"
                            INSERT INTO dbo.BooksReturned (TakenId, BookId, UserName, ReturnedDate, BookCondition, FineAmount, Remarks)
                            VALUES (@TakenId, @BookId, @UserName, @ReturnedDate, @BookCondition, @FineAmount, @Remarks);";

                        using (var cmd = new SqlCommand(insertReturnedSql, conn, tx))
                        {
                            cmd.Parameters.Add("@TakenId", SqlDbType.Int).Value = takenId;
                            cmd.Parameters.Add("@BookId", SqlDbType.Int).Value = bookId;
                            cmd.Parameters.Add("@UserName", SqlDbType.NVarChar, 150).Value = userName;
                            cmd.Parameters.Add("@ReturnedDate", SqlDbType.DateTime2).Value = returnedDate;
                            cmd.Parameters.Add("@BookCondition", SqlDbType.NVarChar, 60).Value =
                                string.IsNullOrWhiteSpace(bookCondition) ? "Good" : bookCondition.Trim();
                            cmd.Parameters.Add("@FineAmount", SqlDbType.Decimal).Value = fineAmount;
                            cmd.Parameters.Add("@Remarks", SqlDbType.NVarChar, 300).Value =
                                string.IsNullOrWhiteSpace(remarks) ? (object)DBNull.Value : remarks.Trim();
                            cmd.ExecuteNonQuery();
                        }

                        const string restoreCopySql = @"
                            UPDATE dbo.Books
                            SET AvailableCopies = CASE
                                WHEN AvailableCopies + 1 > TotalCopies THEN TotalCopies
                                ELSE AvailableCopies + 1
                            END
                            WHERE BookId = @BookId;";

                        using (var cmd = new SqlCommand(restoreCopySql, conn, tx))
                        {
                            cmd.Parameters.Add("@BookId", SqlDbType.Int).Value = bookId;
                            cmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
