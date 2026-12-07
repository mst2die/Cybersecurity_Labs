using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Lab4
{
    class Program
    {
        static void Main(string[] args)
        {

            // Шляхи до файлів
            string originalFile = "secret_message.txt";
            string encryptedFile = Path.ChangeExtension(originalFile, ".dat");
            string decryptedFile = "decrypted_message.txt";

            // Створюємо файл, якщо його не існує
            if (!File.Exists(originalFile))
            {
                string text = "Секретне повідомлення";
                File.WriteAllBytes(originalFile, Encoding.UTF8.GetBytes(text));
                Console.WriteLine($"Створено файл: {originalFile}");
            }

            // Зчитуємо дані з відкритого файлу
            byte[] originalData = File.ReadAllBytes(originalFile);

            // Генеруємо випадковий ключ, розмір якого збігається з розміром тексту
            byte[] key = new byte[originalData.Length];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(key);
            }
            Console.WriteLine("\nСекретний ключ згенеровано.");

            byte[] encryptedData = new byte[originalData.Length];

            for (int i = 0; i < originalData.Length; i++)
            {
                // Операція XOR для кожного байта
                encryptedData[i] = (byte)(originalData[i] ^ key[i]);
            }

            // Зберігаємо у файл з розширенням .dat
            File.WriteAllBytes(encryptedFile, encryptedData);
            Console.WriteLine($"Файл зашифровано та збережено як: {encryptedFile}");

            // Зчитуємо зашифровані дані з .dat файлу
            byte[] dataToDecrypt = File.ReadAllBytes(encryptedFile);
            byte[] decryptedData = new byte[dataToDecrypt.Length];

            for (int i = 0; i < dataToDecrypt.Length; i++)
            {
                // Повторна операція XOR з тим самим ключем повертає оригінал
                decryptedData[i] = (byte)(dataToDecrypt[i] ^ key[i]);
            }

            // Зберігаємо розшифрований результат
            File.WriteAllBytes(decryptedFile, decryptedData);
            Console.WriteLine($"Файл розшифровано та збережено як: {decryptedFile}");

            // Перевірка результату виводом у консоль
            string decryptedText = Encoding.UTF8.GetString(decryptedData);
            Console.WriteLine($"\nРозшифрований текст: {decryptedText}");
        }
    }
}