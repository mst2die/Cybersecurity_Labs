using System;
using System.Security.Cryptography;

namespace SecureRandomApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(" Криптографічно стійка генерація");

            for (int attempt = 1; attempt <= 3; attempt++)
            {
                var rnd = RandomNumberGenerator.Create();

                // Створення масиву для випадкових байтів
                byte[] randomBytes = new byte[32];

                // Отримання послідовності випадкових значень
                rnd.GetBytes(randomBytes);

                // Перетворення у текстове представлення
                string randomNumber = Convert.ToBase64String(randomBytes);

                Console.WriteLine($"Спроба {attempt}: {randomNumber}");
            }
        }
    }
}