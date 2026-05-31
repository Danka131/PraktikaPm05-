using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Cinema.Services
{
    public static class PasswordHasher
    {
        // Создаёт соль и хэш пароля
        public static (string salt, string hash) CreateHash(string password)
        {
            // Генерируем случайную соль (16 байт = 128 бит)
            byte[] saltBytes = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(saltBytes);
            }
            string salt = Convert.ToBase64String(saltBytes);

            // Вычисляем хэш (пароль + соль)
            string hash = ComputeHash(password, salt);

            return (salt, hash);
        }

        // Проверяет пароль
        public static bool VerifyPassword(string password, string salt, string hash)
        {
            string computedHash = ComputeHash(password, salt);
            return computedHash == hash;
        }

        // Вычисляет хэш SHA256 от пароля + соль
        private static string ComputeHash(string password, string salt)
        {
            string combined = password + salt;
            byte[] bytes = Encoding.UTF8.GetBytes(combined);

            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hashBytes);
            }
        }
    }
}
