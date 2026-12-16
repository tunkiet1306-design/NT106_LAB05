using Microsoft.Data.Sqlite;

namespace LAB05.Bai05
{
    /// <summary>
    /// Quản lý lưu trữ và truy vấn món ăn trong cơ sở dữ liệu SQLite cục bộ.
    /// Tự động khởi tạo bảng và chống trùng lặp khi thêm món ăn từ email.
    /// </summary>
    public class FoodDatabase
    {
        private readonly string _connectionString;
        private readonly Random _random = new();

        public FoodDatabase(string? dbFilePath = null)
        {
            string path = string.IsNullOrWhiteSpace(dbFilePath)
                ? Path.Combine(AppContext.BaseDirectory, "foods.db")
                : dbFilePath;
            _connectionString = $"Data Source={path}";
        }

        /// <summary>
        /// Tạo bảng Foods nếu chưa tồn tại trong cơ sở dữ liệu.
        /// </summary>
        public void EnsureCreated()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = """
                CREATE TABLE IF NOT EXISTS Foods (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    ImageSource TEXT NOT NULL,
                    ImageData BLOB NULL,
                    Contributor TEXT NOT NULL,
                    MessageId TEXT NOT NULL DEFAULT '',
                    CreatedAt TEXT NOT NULL
                );
                CREATE UNIQUE INDEX IF NOT EXISTS IX_Foods_Name_Contributor
                ON Foods (Name COLLATE NOCASE, Contributor COLLATE NOCASE);
                """;
            command.ExecuteNonQuery();
        }

        /// <summary>
        /// Thêm món ăn vào cơ sở dữ liệu nếu chưa tồn tại (trùng tên món và người đóng góp).
        /// </summary>
        public bool InsertIfNotExists(FoodItem item)
        {
            EnsureCreated();

            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = """
                INSERT OR IGNORE INTO Foods (Name, ImageSource, ImageData, Contributor, MessageId, CreatedAt)
                VALUES ($name, $imageSource, $imageData, $contributor, $messageId, $createdAt);
                """;
            command.Parameters.AddWithValue("$name", item.Name.Trim());
            command.Parameters.AddWithValue("$imageSource", item.ImageSource.Trim());
            command.Parameters.Add("$imageData", SqliteType.Blob).Value = (object?)item.ImageData ?? DBNull.Value;
            command.Parameters.AddWithValue("$contributor", item.Contributor.Trim());
            command.Parameters.AddWithValue("$messageId", item.MessageId ?? string.Empty);
            command.Parameters.AddWithValue("$createdAt", DateTime.UtcNow.ToString("O"));

            return command.ExecuteNonQuery() > 0;
        }

        /// <summary>
        /// Lấy toàn bộ danh sách món ăn hiện có trong cơ sở dữ liệu.
        /// </summary>
        public List<FoodItem> GetAllFoods()
        {
            EnsureCreated();
            var list = new List<FoodItem>();

            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = """
                SELECT Id, Name, ImageSource, ImageData, Contributor, MessageId
                FROM Foods
                ORDER BY Id DESC;
                """;

            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new FoodItem
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    ImageSource = reader.GetString(2),
                    ImageData = reader.IsDBNull(3) ? null : (byte[])reader[3],
                    Contributor = reader.GetString(4),
                    MessageId = reader.GetString(5)
                });
            }

            return list;
        }

        /// <summary>
        /// Chọn ngẫu nhiên một món ăn từ cơ sở dữ liệu; trả về null nếu chưa có dữ liệu.
        /// </summary>
        public FoodItem? GetRandomFood()
        {
            List<FoodItem> foods = GetAllFoods();
            if (foods.Count == 0)
            {
                return null;
            }

            return foods[_random.Next(foods.Count)];
        }
    }
}
