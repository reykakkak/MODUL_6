using System;
using System.Data;
using System.Data.SQLite;
using System.IO;

namespace LibraryApp
{
    public class LibraryDB
    {
        private const string DbFile = "library.db";
        private const string ConnectionString = "Data Source=" + DbFile + ";Version=3;";

        public LibraryDB()
        {
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            if (!File.Exists(DbFile))
            {
                SQLiteConnection.CreateFile(DbFile);

                using (var connection = new SQLiteConnection(ConnectionString))
                {
                    connection.Open();

                    string createTableQuery = @"
                    CREATE TABLE Books (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Title TEXT NOT NULL,
                        Author TEXT NOT NULL,
                        Year INTEGER,
                        IsRented INTEGER DEFAULT 0
                    );";

                    using (var command = new SQLiteCommand(createTableQuery, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    string insertDataQuery = @"
                    INSERT INTO Books (Title, Author, Year, IsRented) VALUES
                        ('Король в желтом', 'Роберт Уильям Чембер', 1895, 0),
                        ('Никогде', 'Нил Гейман', 1996, 0),
                        ('Зов Ктулху', 'Гвард Филлипс Лавкрафт', 1928, 0),
                        ('Кладбище домашних животных', 'Стивен Кинг', 1983, 1);";

                    using (var command = new SQLiteCommand(insertDataQuery, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }
            }
        }

        // Получение всех книг с русскими заголовками и переводом статуса
        public DataTable GetAllBooks()
        {
            using (var connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();

                string query = @"
                    SELECT 
                        Id AS 'Id',
                        Title AS 'Название',
                        Author AS 'Автор',
                        Year AS 'Год',
                        CASE WHEN IsRented = 1 THEN 'Арендована' ELSE 'Доступна' END AS 'Статус'
                    FROM Books;";

                using (var adapter = new SQLiteDataAdapter(query, connection))
                {
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    return table;
                }
            }
        }

        // Поиск книг с русскими заголовками и переводом статуса
        public DataTable SearchBooks(string keyword)
        {
            using (var connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();

                string query = @"
                    SELECT 
                        Id AS 'Id',
                        Title AS 'Название',
                        Author AS 'Автор',
                        Year AS 'Год',
                        CASE WHEN IsRented = 1 THEN 'Арендована' ELSE 'Доступна' END AS 'Статус'
                    FROM Books
                    WHERE Title LIKE @kw OR Author LIKE @kw;";

                using (var adapter = new SQLiteDataAdapter(query, connection))
                {
                    adapter.SelectCommand.Parameters.AddWithValue("@kw", "%" + keyword + "%");
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    return table;
                }
            }
        }

        public void RentBook(int bookId)
        {
            ExecuteNonQuery("UPDATE Books SET IsRented = 1 WHERE Id = @id;", bookId);
        }

        public void ReturnBook(int bookId)
        {
            ExecuteNonQuery("UPDATE Books SET IsRented = 0 WHERE Id = @id;", bookId);
        }

        private void ExecuteNonQuery(string query, int id)
        {
            using (var connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}