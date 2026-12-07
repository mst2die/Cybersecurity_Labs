using System;
using System.Security.Cryptography;
using System.Text;

namespace Lab3
{
    public class SaltedHash
    {
        // Метод для генерації випадкової солі заданої довжини
        public static string GenerateSalt(int length = 32)
        {
            byte[] salt = new byte[length];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }
            return Convert.ToBase64String(salt);
        }

        // Метод для обчислення хешу з додаванням солі
        public static string ComputeHash(string password, string salt)
        {
            using (var sha256 = SHA256.Create())
            {
                // Додаємо сіль до пароля
                string saltedPassword = password + salt;
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(saltedPassword));

                return Convert.ToBase64String(bytes);
            }
        }
    }

    class ProgramTask1
    {
        static void Main(string[] args)
        {
            string password = "Password";

            // Генерація солі та хешу
            string salt = SaltedHash.GenerateSalt();
            string hash = SaltedHash.ComputeHash(password, salt);

            Console.WriteLine($"Оригiнальний пароль: {password}");
            Console.WriteLine($"Згенерована сiль:    {salt}");
            Console.WriteLine($"Хеш (SHA256 + Сiль): {hash}");
            Console.WriteLine();
        }
    }
}