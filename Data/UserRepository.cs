using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;

namespace Cinema.Data
{
    public static class UserRepository
    {
        public static string GetUserRole(string login)
        {
            using (var connection = new SQLiteConnection(Database.ConnectionString))
            {
                connection.Open();
                string sql = "SELECT Role FROM Users WHERE Login = @login";
                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@login", login);
                    object result = command.ExecuteScalar();
                    return result?.ToString() ?? "user";
                }
            }
        }
        // Добавление нового пользователя
        public static bool AddUser(string login, string password)
        {
            // Проверяем, существует ли уже такой логин
            if (UserExists(login))
                return false;

            // Хэшируем пароль
            var (salt, hash) = Services.PasswordHasher.CreateHash(password);

            using (var connection = new SQLiteConnection(Database.ConnectionString))
            {
                connection.Open();
                string sql = @"
                    INSERT INTO Users (Login, PasswordHash, PasswordSalt, CreatedAt)
                    VALUES (@login, @hash, @salt, @createdAt)";

                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@login", login);
                    command.Parameters.AddWithValue("@hash", hash);
                    command.Parameters.AddWithValue("@salt", salt);
                    command.Parameters.AddWithValue("@createdAt", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        // Проверка существования пользователя
        public static bool UserExists(string login)
        {
            using (var connection = new SQLiteConnection(Database.ConnectionString))
            {
                connection.Open();
                string sql = "SELECT COUNT(*) FROM Users WHERE Login = @login";

                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@login", login);
                    return Convert.ToInt32(command.ExecuteScalar()) > 0;
                }
            }
        }

        // Проверка логина и пароля
        public static bool CheckUser(string login, string password)
        {
            using (var connection = new SQLiteConnection(Database.ConnectionString))
            {
                connection.Open();
                string sql = "SELECT PasswordHash, PasswordSalt FROM Users WHERE Login = @login";

                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@login", login);

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string hash = reader["PasswordHash"].ToString();
                            string salt = reader["PasswordSalt"].ToString();
                            return Services.PasswordHasher.VerifyPassword(password, salt, hash);
                        }
                        return false;
                    }
                }
            }
        }

    }
}
