using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace ContactReportsApp
{
    class Program
    {
        private static readonly string DbPath = Path.Combine(AppContext.BaseDirectory, "contacts.db");
        private static readonly string ConnectionString = $"Data Source={DbPath};";

        static void Main(string[] args)
        {
            Console.WriteLine("=== Приложение «Мини-отчёт по контактам» ===\n");
            Console.WriteLine($"Полный путь к файлу базы данных: {DbPath}");
            Console.WriteLine(new string('-', 60));

            try
            {
                InitializeDatabase();
                SeedDataIfEmpty();
                RenderReports();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Ошибка выполнения]: {ex.Message}");
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        private static void InitializeDatabase()
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            string createTableQuery = @"
                CREATE TABLE IF NOT EXISTS Contacts (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    FullName TEXT NOT NULL,
                    Phone TEXT NULL,
                    Email TEXT NULL,
                    Department TEXT NULL
                );";

            using var command = new SqliteCommand(createTableQuery, connection);
            command.ExecuteNonQuery();
        }

        private static void SeedDataIfEmpty()
        {
            long currentRowsCount = ExecuteScalarLong("SELECT COUNT(*) FROM Contacts;");
            if (currentRowsCount > 0) return;

            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            string insertQuery = @"
                INSERT INTO Contacts (FullName, Phone, Email, Department) VALUES 
                ('Иванов Иван Иванович', '+7 (999) 111-22-33', 'ivanov@company.com', 'IT'),
                ('Анна Соколова', NULL, 'sokolova@company.com', 'HR'),
                ('Сидоров Алексей Владимирович', '+7 (999) 333-44-55', NULL, 'IT'),
                ('Кузнецова Елена Николаевна', '+7 (999) 444-55-66', 'kuznecova@company.com', 'Sales'),
                ('Смирнов Игорь Олегович', '+7 (999) 555-66-77', 'smirnov@company.com', 'IT'),
                ('Попова Ольга Васильевна', '+7 (999) 666-77-88', 'popova@company.com', 'Sales');";

            using var command = new SqliteCommand(insertQuery, connection);
            command.ExecuteNonQuery();
            Console.WriteLine("База данных была пуста. Загружено 6 тестовых контактов.\n");
        }

        private static void RenderReports()
        {
            Console.WriteLine("Результаты работы:");

            long total = ExecuteScalarLong("SELECT COUNT(*) FROM Contacts;");
            Console.WriteLine($"«Всего контактов: {total}»");

            long withEmail = ExecuteScalarLong("SELECT COUNT(*) FROM Contacts WHERE Email IS NOT NULL;");
            Console.WriteLine($"«Контактов с заполненным e-mail: {withEmail}»");

            long noPhone = ExecuteScalarLong("SELECT COUNT(*) FROM Contacts WHERE Phone IS NULL;");
            Console.WriteLine($"«Контактов без телефона: {noPhone}»");

            long itCount = ExecuteScalarLong("SELECT COUNT(*) FROM Contacts WHERE Department = 'IT';");
            Console.WriteLine($"«Контактов отдела IT: {itCount}»");

            long uniqueDepts = ExecuteScalarLong("SELECT COUNT(DISTINCT Department) FROM Contacts WHERE Department IS NOT NULL;");
            Console.WriteLine($"«Количество различных отделов: {uniqueDepts}»");

            long maxId = ExecuteScalarLong("SELECT IFNULL(MAX(Id), 0) FROM Contacts;");
            Console.WriteLine($"«Максимальный Id в таблице: {maxId}»");

            string firstAlpha = ExecuteScalarString("SELECT MIN(FullName) FROM Contacts;");
            Console.WriteLine($"«Первый по алфавиту: {firstAlpha}»");

            Console.WriteLine(new string('-', 60));
        }

        private static long ExecuteScalarLong(string sqlQuery)
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            using var command = new SqliteCommand(sqlQuery, connection);
            object? result = command.ExecuteScalar();

            if (result == null || result == DBNull.Value)
                return 0;

            return (long)result;
        }

        private static string ExecuteScalarString(string sqlQuery)
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            using var command = new SqliteCommand(sqlQuery, connection);
            object? result = command.ExecuteScalar();

            if (result == null || result == DBNull.Value)
                return "Нет данных";

            return result.ToString() ?? "Нет данных";
        }
    }
}
