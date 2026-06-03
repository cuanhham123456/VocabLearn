using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020641.DataLayers.Interfaces;
using SV22T1020641.Models.Learning;
using System.Data;

namespace SV22T1020641.DataLayers.SQLServer
{
    /// <summary>
    /// Xử lý dữ liệu thống kê
    /// </summary>
    public class StatisticsRepository : IStatisticsRepository
    {
        private readonly string _connectionString;

        public StatisticsRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        private IDbConnection OpenConnection()
        {
            return new SqlConnection(_connectionString);
        }

        /// <summary>
        /// Kiểm tra xem cột có tồn tại trong bảng không
        /// </summary>
        private async Task<bool> ColumnExistsAsync(IDbConnection connection, string schema, string tableName, string columnName)
        {
            const string sql = @"
                SELECT COUNT(*)
                FROM INFORMATION_SCHEMA.COLUMNS
                WHERE TABLE_SCHEMA = @schema
                  AND TABLE_NAME = @table
                  AND COLUMN_NAME = @column
            ";
            var count = await connection.ExecuteScalarAsync<int>(sql, new { schema, table = tableName, column = columnName });
            return count > 0;
        }

        /// <summary>
        /// Thống kê học tập của người học
        /// </summary>
        public async Task<Statistics> GetCustomerStatisticsAsync(int customerId)
        {
            using var connection = OpenConnection();

            var stats = new Statistics { CustomerID = customerId };

            // Tổng số từ đã học
            string sqlLearned = @"
                SELECT COUNT(*)
                FROM LearningProgress
                WHERE CustomerID = @customerId
            ";
            stats.TotalWordsLearned = await connection.ExecuteScalarAsync<int>(sqlLearned, new { customerId });

            // Tổng số từ đã thuộc
            string sqlMastered = @"
                SELECT COUNT(*)
                FROM LearningProgress
                WHERE CustomerID = @customerId AND IsMastered = 1
            ";
            stats.TotalWordsMastered = await connection.ExecuteScalarAsync<int>(sqlMastered, new { customerId });

            // Tổng số câu hỏi đã làm
            string sqlQuizTotal = @"
                SELECT COUNT(*)
                FROM QuizResults
                WHERE CustomerID = @customerId
            ";
            stats.TotalQuizQuestions = await connection.ExecuteScalarAsync<int>(sqlQuizTotal, new { customerId });

            // Số câu đúng
            string sqlCorrect = @"
                SELECT COUNT(*)
                FROM QuizResults
                WHERE CustomerID = @customerId AND IsCorrect = 1
            ";
            stats.CorrectAnswers = await connection.ExecuteScalarAsync<int>(sqlCorrect, new { customerId });

            // Số câu sai
            stats.WrongAnswers = stats.TotalQuizQuestions - stats.CorrectAnswers;

            // Số lần ôn tập flashcard
            string sqlFlashcard = @"
                SELECT COUNT(*)
                FROM LearningHistory
                WHERE CustomerID = @customerId AND ActivityType = 'flashcard'
            ";
            stats.FlashcardReviewCount = await connection.ExecuteScalarAsync<int>(sqlFlashcard, new { customerId });

            // Ngày học gần nhất - có thể cột tên khác nhau trong DB, kiểm tra tồn tại cột
            string dateColumn = null;
            if (await ColumnExistsAsync(connection, "dbo", "LearningHistory", "CreatedAt"))
                dateColumn = "CreatedAt";
            else if (await ColumnExistsAsync(connection, "dbo", "LearningHistory", "CreatedDate"))
                dateColumn = "CreatedDate";
            else if (await ColumnExistsAsync(connection, "dbo", "LearningHistory", "CreatedOn"))
                dateColumn = "CreatedOn";

            if (dateColumn != null)
            {
                string sqlLastStudy = $@"
                    SELECT MAX({dateColumn})
                    FROM LearningHistory
                    WHERE CustomerID = @customerId
                ";
                stats.LastStudyDate = await connection.ExecuteScalarAsync<DateTime?>(sqlLastStudy, new { customerId });
            }
            else
            {
                // Nếu không có cột ngày, trả về null thay vì ném lỗi SQL
                stats.LastStudyDate = null;
            }

            return stats;
        }

        /// <summary>
        /// Thống kê tổng quan cho Admin
        /// </summary>
        public async Task<AdminDashboardStatistics> GetAdminStatisticsAsync()
        {
            using var connection = OpenConnection();

            var stats = new AdminDashboardStatistics();

            string sqlCustomers = @"SELECT COUNT(*) FROM Customers WHERE IsLocked = 0";
            stats.TotalCustomers = await connection.ExecuteScalarAsync<int>(sqlCustomers);

            string sqlCategories = @"SELECT COUNT(*) FROM VocabularyCategories";
            stats.TotalCategories = await connection.ExecuteScalarAsync<int>(sqlCategories);

            string sqlVocabularies = @"SELECT COUNT(*) FROM Vocabularies";
            stats.TotalVocabularies = await connection.ExecuteScalarAsync<int>(sqlVocabularies);

            string sqlQuizzes = @"SELECT COUNT(*) FROM Quizzes";
            stats.TotalQuizzes = await connection.ExecuteScalarAsync<int>(sqlQuizzes);

            string sqlFlashcards = @"SELECT COUNT(*) FROM Flashcards";
            stats.TotalFlashcards = await connection.ExecuteScalarAsync<int>(sqlFlashcards);

            string sqlQuizAttempts = @"SELECT COUNT(*) FROM QuizResults";
            stats.TotalQuizAttempts = await connection.ExecuteScalarAsync<int>(sqlQuizAttempts);

            string sqlWordsLearned = @"SELECT COUNT(*) FROM LearningProgress";
            stats.TotalWordsLearned = await connection.ExecuteScalarAsync<int>(sqlWordsLearned);

            string sqlCorrectRate = @"
                SELECT CASE 
                    WHEN COUNT(*) = 0 THEN 0 
                    ELSE ROUND(CAST(SUM(CASE WHEN IsCorrect = 1 THEN 1 ELSE 0 END) AS FLOAT) / COUNT(*) * 100, 2)
                END
                FROM QuizResults
            ";
            stats.AverageCorrectRate = await connection.ExecuteScalarAsync<double>(sqlCorrectRate);

            // Đếm khách hàng mới trong tháng: kiểm tra tên cột ngày trong Customers
            string dateCol = null;
            if (await ColumnExistsAsync(connection, "dbo", "Customers", "CreatedAt"))
                dateCol = "CreatedAt";
            else if (await ColumnExistsAsync(connection, "dbo", "Customers", "CreatedDate"))
                dateCol = "CreatedDate";
            else if (await ColumnExistsAsync(connection, "dbo", "Customers", "CreatedOn"))
                dateCol = "CreatedOn";

            if (dateCol != null)
            {
                string sqlNewCustomers = $@"
                    SELECT COUNT(*)
                    FROM Customers
                    WHERE MONTH({dateCol}) = MONTH(GETDATE())
                      AND YEAR({dateCol}) = YEAR(GETDATE())
                ";
                stats.NewCustomersThisMonth = await connection.ExecuteScalarAsync<int>(sqlNewCustomers);
            }
            else
            {
                // Nếu không có cột ngày, không lọc theo tháng — tránh lỗi SQL
                stats.NewCustomersThisMonth = await connection.ExecuteScalarAsync<int>(@"SELECT COUNT(*) FROM Customers");
            }

            // Top chủ đề được học nhiều nhất
            string sqlTopCategories = @"
                SELECT TOP 5
                    vc.CategoryID,
                    vc.CategoryName,
                    COUNT(DISTINCT lp.VocabularyID) AS WordsLearned,
                    (SELECT COUNT(*) FROM Vocabularies v2 WHERE v2.CategoryID = vc.CategoryID) AS TotalWords,
                    COUNT(qr.ResultID) AS QuizAttempts,
                    SUM(CASE WHEN qr.IsCorrect = 1 THEN 1 ELSE 0 END) AS CorrectAnswers
                FROM VocabularyCategories vc
                LEFT JOIN Vocabularies v ON vc.CategoryID = v.CategoryID
                LEFT JOIN LearningProgress lp ON v.VocabularyID = lp.VocabularyID
                LEFT JOIN Quizzes q ON vc.CategoryID = q.CategoryID
                LEFT JOIN QuizResults qr ON q.QuizID = qr.QuizID
                GROUP BY vc.CategoryID, vc.CategoryName
                ORDER BY WordsLearned DESC
            ";
            stats.TopCategories = (await connection.QueryAsync<CategoryStatistics>(sqlTopCategories)).ToList();

            return stats;
        }

        /// <summary>
        /// Thống kê theo chủ đề của người học
        /// </summary>
        public async Task<List<CategoryStatistics>> GetCategoryStatisticsAsync(int customerId)
        {
            using var connection = OpenConnection();

            string sql = @"
                SELECT 
                    vc.CategoryID,
                    vc.CategoryName,
                    vc.DisplayOrder,
                    COUNT(DISTINCT lp.VocabularyID) AS WordsLearned,
                    (SELECT COUNT(*) FROM Vocabularies v2 WHERE v2.CategoryID = vc.CategoryID) AS TotalWords,
                    COUNT(qr.ResultID) AS QuizAttempts,
                    SUM(CASE WHEN qr.IsCorrect = 1 THEN 1 ELSE 0 END) AS CorrectAnswers
                FROM VocabularyCategories vc
                LEFT JOIN Vocabularies v ON vc.CategoryID = v.CategoryID
                LEFT JOIN LearningProgress lp ON v.VocabularyID = lp.VocabularyID AND lp.CustomerID = @customerId
                LEFT JOIN Quizzes q ON v.VocabularyID = q.VocabularyID
                LEFT JOIN QuizResults qr ON q.QuizID = qr.QuizID AND qr.CustomerID = @customerId
                GROUP BY vc.CategoryID, vc.CategoryName, vc.DisplayOrder
                ORDER BY vc.DisplayOrder
            ";

            return (await connection.QueryAsync<CategoryStatistics>(sql, new { customerId })).ToList();
        }
    }
}