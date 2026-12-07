using System;
using System.Text;
using System.Security.Cryptography;

namespace CryptographyLab
{
    class Program
    {
        public static byte[] ComputeHmacsha1(byte[] toBeHashed, byte[] key)
        {
            using (var hmac = new HMACSHA1(key))
            {
                return hmac.ComputeHash(toBeHashed);
            }
        }

        static void Main()        {
            byte[] secretKey = new byte[32];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(secretKey);
            }

            string originalMessage = "Секретна інформація";
            byte[] messageBytes = Encoding.UTF8.GetBytes(originalMessage);

            // Обчислення HMAC-коду для відправки
            byte[] originalHmac = ComputeHmacsha1(messageBytes, secretKey);
            string hmacBase64 = Convert.ToBase64String(originalHmac);

            Console.WriteLine("Відправник");
            Console.WriteLine($"Повідомлення: \"{originalMessage}\"");
            Console.WriteLine($"Згенерований HMAC: {hmacBase64}\n");

            // Перевірка Отримувачем (дані не змінилися)
            Console.WriteLine("Отримувач");
            string receivedMessage = "Секретна інформація";
            byte[] receivedBytes = Encoding.UTF8.GetBytes(receivedMessage);

            // Отримувач обчислює HMAC отриманих даних зі своїм екземпляром секретного ключа
            byte[] receivedHmac = ComputeHmacsha1(receivedBytes, secretKey);

            // Звірка хешів
            bool isValid = hmacBase64 == Convert.ToBase64String(receivedHmac);
            Console.WriteLine($"Отримане повідомлення: \"{receivedMessage}\"");
            Console.WriteLine($"Автентичність підтверджено: {isValid}\n");

            // Перевірка Отримувачем (дані підроблено/пошкоджено)
            Console.WriteLine("Отримувач");
            string tamperedMessage = "Несекретна інформація";
            byte[] tamperedBytes = Encoding.UTF8.GetBytes(tamperedMessage);

            byte[] tamperedHmac = ComputeHmacsha1(tamperedBytes, secretKey);

            bool isTamperedValid = hmacBase64 == Convert.ToBase64String(tamperedHmac);
            Console.WriteLine($"Отримане повідомлення: \"{tamperedMessage}\"");
            Console.WriteLine($"Автентичність підтверджено: {isTamperedValid}");
        }
    }
}