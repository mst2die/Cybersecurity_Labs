using System;
using System.Text;
using System.Security.Cryptography;

namespace Lab2
{
    class Program
    {
        static byte[] ComputeHashMd5(byte[] dataForHash)
        {
            using (var md5 = MD5.Create())
            {
                return md5.ComputeHash(dataForHash);
            }
        }

        static void Main()
        {
            string targetGuidStr = "41664ae3-8eeb-be01-f730-cdb5e6f6ce4e";
            Guid targetGuid = new Guid(targetGuidStr);

            Console.WriteLine("Перебір можливих варіантів (00000000 - 99999999)\n");

            bool found = false;

            // Перебираємо всі можливі 8-значні числові комбінації
            for (int i = 0; i <= 99999999; i++)
            {
                string passwordCandidate = i.ToString("D8");

                // Конвертуємо рядок у байти
                byte[] data = Encoding.UTF8.GetBytes(passwordCandidate);

                // Обчислюємо хеш
                byte[] hashBytes = ComputeHashMd5(data);

                // Перетворюємо 16-байтний масив MD5 на GUID для порівняння
                Guid candidateGuid = new Guid(hashBytes);

                // Порівнюємо результат із цільовим
                if (candidateGuid == targetGuid)
                {
                    Console.WriteLine($"Пароль знайдено: {passwordCandidate}");
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                Console.WriteLine("Пароль не знайдено.");
            }
        }
    }
}