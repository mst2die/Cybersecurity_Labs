using System;
using System.IO;
using System.Text;

namespace Lab7_OIB
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            const string containerName = "Vinnichenko7_SignContainer";
            const string publicKeyXmlFile = "Vinnichenko_PublicKey.xml";
            const string messageFile = "document.txt";
            const string signatureFile = "document.sig";

            var signatureService = new RsaDigitalSignatureService(containerName);

            Console.WriteLine("=== Лабораторна робота №7: Електронний цифровий підпис (RSA) ===\n");

            // Крок 1. Контейнер CSP (секретний ключ) + експорт відкритого ключа в XML
            signatureService.InitializeContainerAndExportPublicKey(publicKeyXmlFile);
            Console.WriteLine($"[1] Контейнер CSP '{containerName}' ініціалізовано (секретний ключ у контейнері).");
            Console.WriteLine($"    Відкритий ключ експортовано у XML: {Path.GetFullPath(publicKeyXmlFile)}\n");

            // Крок 2. Підписування повідомлення секретним ключем із контейнера
            string originalMessage = "Студент групи МІТ-21 ВВінніченко Іван підтверджує виконання лабораторної роботи №7.";
            byte[] messageBytes = Encoding.UTF8.GetBytes(originalMessage);
            File.WriteAllBytes(messageFile, messageBytes);
            byte[] signature = signatureService.SignData(messageBytes);
            File.WriteAllBytes(signatureFile, signature);

            Console.WriteLine("[2] Повідомлення підписано секретним ключем із контейнера:");
            Console.WriteLine($"    Текст: \"{originalMessage}\"");
            Console.WriteLine($"    ЕЦП (Base64, перші 64 символи): {Convert.ToBase64String(signature)[..64]}...");
            Console.WriteLine($"    Підпис збережено у файл: {signatureFile}\n");

            // Крок 3. Перевірка ЕЦП за допомогою відкритого ключа з XML-файлу (оригінал)
            byte[] loadedMessageBytes = File.ReadAllBytes(messageFile);
            byte[] loadedSignature = File.ReadAllBytes(signatureFile);

            bool isValidOriginal = signatureService.VerifySignature(
                loadedMessageBytes,
                loadedSignature,
                publicKeyXmlFile
            );

            Console.WriteLine("[3] Перевірка ЕЦП для НЕЗМІНЕНОГО повідомлення (відкритий ключ із XML):");
            Console.WriteLine($"    Результат перевірки: {(isValidOriginal ? "ПІДПИС ДІЙСНИЙ (True)" : "ПІДПИС НЕДІЙСНИЙ (False)")}\n");

            // Крок 4. Демонстрація модифікації документа після підписання
            string tamperedMessage = originalMessage.Replace("№7", "№8");
            byte[] tamperedBytes = Encoding.UTF8.GetBytes(tamperedMessage);

            bool isValidTampered = signatureService.VerifySignature(
                tamperedBytes,
                loadedSignature,
                publicKeyXmlFile
            );

            Console.WriteLine("[4] Перевірка ЕЦП після МОДИФІКАЦІЇ повідомлення (змінено '№7' на '№8'):");
            Console.WriteLine($"    Змінений текст: \"{tamperedMessage}\"");
            Console.WriteLine($"    Результат перевірки: {(isValidTampered ? "ПІДПИС ДІЙСНИЙ (True)" : "ПІДПИС НЕДІЙСНИЙ (False) — виявлено підміну!")}\n");

            // Додатково: інтерактивний тест під час захисту
            Console.WriteLine("------------------------------------------------------------------");
            Console.Write("Введіть довільний текст для перевірки ЕЦП (або натисніть Enter для виходу): ");
            string? customInput = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(customInput))
            {
                byte[] customBytes = Encoding.UTF8.GetBytes(customInput);
                byte[] customSig = signatureService.SignData(customBytes);
                bool customCheck = signatureService.VerifySignature(customBytes, customSig, publicKeyXmlFile);

                Console.WriteLine($"ЕЦП (Base64): {Convert.ToBase64String(customSig)[..64]}...");
                Console.WriteLine($"Перевірка за XML-ключем: {(customCheck ? "ПІДПИС ДІЙСНИЙ (True)" : "ПОМИЛКА")}");
            }
        }
    }
}