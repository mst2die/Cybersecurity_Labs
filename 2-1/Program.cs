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

        static byte[] ComputeHashSha1(byte[] dataForHash)
        {
            using (var sha1 = SHA1.Create())
            {
                return sha1.ComputeHash(dataForHash);
            }
        }

        public static byte[] ComputeHashSha256(byte[] toBeHashed)
        {
            using (var sha256 = SHA256.Create())
            {
                return sha256.ComputeHash(toBeHashed);
            }
        }

        static byte[] ComputeHashSha384(byte[] dataForHash)
        {
            using (var sha384 = SHA384.Create())
            {
                return sha384.ComputeHash(dataForHash);
            }
        }

        static byte[] ComputeHashSha512(byte[] dataForHash)
        {
            using (var sha512 = SHA512.Create())
            {
                return sha512.ComputeHash(dataForHash);
            }
        }

        static void Main()
        {
            const string strForHash1 = "Qwerty";
            const string strForHash2 = "Qwerty";
            const string strForHash3 = "QwertY";

            PrintHashComparison("MD5", strForHash1, strForHash2, strForHash3, ComputeHashMd5);
            PrintHashComparison("SHA1", strForHash1, strForHash2, strForHash3, ComputeHashSha1);
            PrintHashComparison("SHA256", strForHash1, strForHash2, strForHash3, ComputeHashSha256);
            PrintHashComparison("SHA384", strForHash1, strForHash2, strForHash3, ComputeHashSha384);
            PrintHashComparison("SHA512", strForHash1, strForHash2, strForHash3, ComputeHashSha512);
        }

        static void PrintHashComparison(string algoName, string s1, string s2, string s3, Func<byte[], byte[]> computeHash)
        {
            // Перетворення рядків у масив байтів
            byte[] b1 = Encoding.UTF8.GetBytes(s1);
            byte[] b2 = Encoding.UTF8.GetBytes(s2);
            byte[] b3 = Encoding.UTF8.GetBytes(s3);

            // Обчислення хеш-кодів
            byte[] h1 = computeHash(b1);
            byte[] h2 = computeHash(b2);
            byte[] h3 = computeHash(b3);

            // Виведення результатів
            Console.WriteLine($" Алгоритм {algoName} ");
            Console.WriteLine($"Розмір хешу: {h1.Length} байтів");
            Console.WriteLine($"Str1 (\"{s1}\"): {Convert.ToBase64String(h1)}");
            Console.WriteLine($"Str2 (\"{s2}\"): {Convert.ToBase64String(h2)}");
            Console.WriteLine($"Str3 (\"{s3}\"): {Convert.ToBase64String(h3)}");

            Console.WriteLine();
        }
    }
}