using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Lab5
{
    class Task1
    {
        static void Main(string[] args)
        {
            string originalText = "Секретна інформація";
            Console.WriteLine($"Оригiнальний текст: {originalText}\n");

            using (Aes aes = Aes.Create()) { TestAlgorithmWithRandomGen(aes, "AES", originalText); }
            using (DES des = DES.Create()) { TestAlgorithmWithRandomGen(des, "DES", originalText); }
            using (TripleDES tdes = TripleDES.Create()) { TestAlgorithmWithRandomGen(tdes, "Triple DES", originalText); }
        }

        static byte[] GenerateRandomBytes(int length)
        {
            byte[] randomBytes = new byte[length];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomBytes);
            }
            return randomBytes;
        }

        static void TestAlgorithmWithRandomGen(SymmetricAlgorithm alg, string algName, string text)
        {
            Console.WriteLine($"Алгоритм: {algName}");

            byte[] manualKey = GenerateRandomBytes(alg.KeySize / 8);
            byte[] manualIv = GenerateRandomBytes(alg.BlockSize / 8);

            Console.WriteLine($"Згенеровано ключ ({manualKey.Length} байт) та IV ({manualIv.Length} байт)");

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