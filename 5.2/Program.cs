using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Lab5
{
    class Task2
    {
        static void Main(string[] args)
        {
            string originalText = "Секретна інформація";
            string password = "Secret";

            // Генерація солі
            byte[] salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            int iterations = 120000;

            Console.WriteLine($"Пароль: {password}");
            Console.WriteLine($"Сiль: {Convert.ToBase64String(salt)}");
            Console.WriteLine($"Iтерацiй: {iterations}\n");

            // Виклик для кожного алгоритму
            using (Aes aes = Aes.Create()) { TestAlgorithmWithPassword(aes, "AES", originalText, password, salt, iterations); }
            using (DES des = DES.Create()) { TestAlgorithmWithPassword(des, "DES", originalText, password, salt, iterations); }
            using (TripleDES tdes = TripleDES.Create()) { TestAlgorithmWithPassword(tdes, "Triple DES", originalText, password, salt, iterations); }
        }

        static void TestAlgorithmWithPassword(SymmetricAlgorithm alg, string algName, string text, string password, byte[] salt, int iterations)
        {
            Console.WriteLine($"Алгоритм: {algName}");

            byte[] manualKey;
            byte[] manualIv;

            using (var deriveBytes = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256))
            {
                // Беремо розмір ключа та блоку в бітах алгоритму, ділимо на 8, щоб отримати байти
                manualKey = deriveBytes.GetBytes(alg.KeySize / 8);
                manualIv = deriveBytes.GetBytes(alg.BlockSize / 8);
            }

            Console.WriteLine($"Згенеровано ключ ({manualKey.Length} байт) та IV ({manualIv.Length} байт) з пароля");

            // Шифрування
            byte[] encrypted = Encrypt(text, manualKey, manualIv, alg);
            Console.WriteLine($"Зашифровано: {Convert.ToBase64String(encrypted)}");

            // Розшифрування
            string decrypted = Decrypt(encrypted, manualKey, manualIv, alg);
            Console.WriteLine($"Розшифровано: {decrypted}\n");
        }

        static byte[] Encrypt(string plainText, byte[] key, byte[] iv, SymmetricAlgorithm alg)
        {
            alg.Key = key;
            alg.IV = iv;
            ICryptoTransform encryptor = alg.CreateEncryptor(alg.Key, alg.IV);

            using (MemoryStream msEncrypt = new MemoryStream())
            using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
            {
                byte[] data = Encoding.UTF8.GetBytes(plainText);
                csEncrypt.Write(data, 0, data.Length);
                csEncrypt.FlushFinalBlock();
                return msEncrypt.ToArray();
            }
        }

        static string Decrypt(byte[] cipherText, byte[] key, byte[] iv, SymmetricAlgorithm alg)
        {
            alg.Key = key;
            alg.IV = iv;
            ICryptoTransform decryptor = alg.CreateDecryptor(alg.Key, alg.IV);

            using (MemoryStream msDecrypt = new MemoryStream(cipherText))
            using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
            using (MemoryStream msPlain = new MemoryStream())
            {
                csDecrypt.CopyTo(msPlain);
                return Encoding.UTF8.GetString(msPlain.ToArray());
            }
        }
    }
}