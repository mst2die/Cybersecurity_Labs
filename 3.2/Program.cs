using System;
using System.Diagnostics;
using System.Security.Cryptography;

namespace PasswordSecurityLab
{
    public class PBKDF2
    {
        // Генерація солі
        public static byte[] GenerateSalt(int length = 32)
        {
            byte[] salt = new byte[length];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }
            return salt;
        }

        // Метод обчислення хешу з вибором алгоритму та кількості ітерацій
        public static byte[] ComputeHash(string password, byte[] salt, int iterations, HashAlgorithmName hashAlgorithm, int outputBytes = 32)
        {
            // Rfc2898DeriveBytes реалізує стандарт PBKDF2
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, hashAlgorithm))
            {
                return pbkdf2.GetBytes(outputBytes);
            }
        }
    }

    class ProgramTask2
    {
        static void Main(string[] args)
        {
            int initialIterations = 120000;
            int step = 50000;
            int stepsCount = 10;

            string testPassword = "TestPassword!";
            byte[] salt = PBKDF2.GenerateSalt();

            // Вибір базового алгоритму хешування
            HashAlgorithmName algorithm = HashAlgorithmName.SHA256;
            Console.WriteLine($"Використовується алгоритм: {algorithm.Name}");
            Console.WriteLine("Iтерацiї\tЧас (мс)");

            for (int i = 0; i < stepsCount; i++)
            {
                int currentIterations = initialIterations + (i * step);

                Stopwatch sw = new Stopwatch();
                sw.Start();

                PBKDF2.ComputeHash(testPassword, salt, currentIterations, algorithm);

                sw.Stop();

                // Середній час на одне обчислення
                double Time = sw.ElapsedMilliseconds;

                Console.WriteLine($"{currentIterations}\t\t{Time:F2}");
            }
        }
    }
}