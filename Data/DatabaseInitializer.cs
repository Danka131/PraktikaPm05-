using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cinema.Data
{
    public static class DatabaseInitializer
    {
        public static void Initialize()
        {
            using (SQLiteConnection connection = new SQLiteConnection(Database.ConnectionString))
            {

                connection.Open();

                string sql = @"
                CREATE TABLE IF NOT EXISTS Users (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Login TEXT NOT NULL UNIQUE,
                PasswordHash TEXT NOT NULL,
                PasswordSalt TEXT NOT NULL,
                CreatedAt TEXT NOT NULL,
                Role TEXT NOT NULL DEFAULT 'user'
                )";

                using (SQLiteCommand command = new SQLiteCommand(sql, connection))
                {
                    command.ExecuteNonQuery();
                }

            }
            using (SQLiteConnection connection = new SQLiteConnection(Database.ConnectionString))
            {
                connection.Open();

                // Таблица Users
                string usersSql = @"
                    CREATE TABLE IF NOT EXISTS Users (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Login TEXT NOT NULL UNIQUE,
                        PasswordHash TEXT NOT NULL,
                        PasswordSalt TEXT NOT NULL,
                        CreatedAt TEXT NOT NULL,
                        Role TEXT NOT NULL DEFAULT 'user'
                    )";

                using (SQLiteCommand cmd = new SQLiteCommand(usersSql, connection))
                {
                    cmd.ExecuteNonQuery();
                }

                // Таблица Films
                string filmsSql = @"
                    CREATE TABLE IF NOT EXISTS Films (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Title TEXT NOT NULL,
                        Genre TEXT,
                        Duration INTEGER,
                        AgeRestriction TEXT,
                        Description TEXT
                    )";

                using (SQLiteCommand cmd = new SQLiteCommand(filmsSql, connection))
                {
                    cmd.ExecuteNonQuery();
                }

                AddAdminIfNotExists(connection);
            }

        }

        // ДОБАВЬТЕ ЭТОТ МЕТОД
        private static void AddAdminIfNotExists(SQLiteConnection connection)
        {
            string checkSql = "SELECT COUNT(*) FROM Users WHERE Login = 'admin'";
            using (SQLiteCommand checkCmd = new SQLiteCommand(checkSql, connection))
            {
                if (Convert.ToInt32(checkCmd.ExecuteScalar()) == 0)
                {
                    // Временный пароль для админа (потом смените)
                    string salt = "admin_salt_temp";
                    string hash = "admin_hash_temp";

                    string insertSql = @"
                        INSERT INTO Users (Login, PasswordHash, PasswordSalt, CreatedAt, Role)
                        VALUES ('admin', @hash, @salt, datetime('now'), 'admin')";

                    using (SQLiteCommand insertCmd = new SQLiteCommand(insertSql, connection))
                    {
                        insertCmd.Parameters.AddWithValue("@hash", hash);
                        insertCmd.Parameters.AddWithValue("@salt", salt);
                        insertCmd.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}
