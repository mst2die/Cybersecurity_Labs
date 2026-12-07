using System.Text;
using LAB6_OIB_;

Console.OutputEncoding = Encoding.UTF8;

// ЗАВДАННЯ 1
Console.WriteLine("=== ЗАВДАННЯ 1: Ключі в пам'яті ===");

var inMemoryRsa = new InMemoryRsaCipher();
inMemoryRsa.AssignNewKey();

string message1 = "Привіт! Це перевірка RSA у пам'яті.";

byte[] encrypted1 =
    inMemoryRsa.EncryptData(Encoding.UTF8.GetBytes(message1));

byte[] decrypted1 =
    inMemoryRsa.DecryptData(encrypted1);

Console.WriteLine($"Оригінал: {message1}");

Console.WriteLine(
    $"Зашифровано: {Convert.ToBase64String(encrypted1)[..40]}...");

Console.WriteLine(
    $"Розшифровано: {Encoding.UTF8.GetString(decrypted1)}\n");


// ЗАВДАННЯ 2
Console.WriteLine("=== ЗАВДАННЯ 2: Ключі у контейнері CSP ===");

var containerRsa = new ContainerRsaCipher("RsaContainer_Lab6");

containerRsa.AssignNewKeyInContainer();

string message2 =
    "Секретне повідомлення для контейнера ключів CSP.";

byte[] encrypted2 =
    containerRsa.EncryptWithContainerKey(
        Encoding.UTF8.GetBytes(message2));

byte[] decrypted2 =
    containerRsa.DecryptWithContainerKey(encrypted2);

Console.WriteLine($"Оригінал: {message2}");

Console.WriteLine(
    $"Зашифровано: {Convert.ToBase64String(encrypted2)[..40]}...");

Console.WriteLine(
    $"Розшифровано: {Encoding.UTF8.GetString(decrypted2)}\n");


// ЗАВДАННЯ 3 І 4
Console.WriteLine("=== ЗАВДАННЯ 3 і 4: Робота з XML ===");

// Збереження власного відкритого ключа
string myPublicKeyFile = "Vinnichenko.xml";

containerRsa.GenerateOwnKeysAndExportPublic(myPublicKeyFile);

Console.WriteLine(
    $"Мій відкритий ключ збережено у файл:\n" +
    $"{Path.GetFullPath(myPublicKeyFile)}\n");

// Відкриті ключі інших студентів
string student1Xml = "Student1_Public.xml";
string student2Xml = "Student2_Public.xml";

// Тестові копії ключів
if (!File.Exists(student1Xml))
    File.Copy(myPublicKeyFile, student1Xml, true);

if (!File.Exists(student2Xml))
    File.Copy(myPublicKeyFile, student2Xml, true);

string greeting1 =
    "Привіт, колего №1! Вітаю з виконанням 6-ї лаби з ОІБ!";

string greeting2 =
    "Привіт, колего №2! Успішного захисту лабораторної з RSA!";

ContainerRsaCipher.EncryptToFileWithXmlPublicKey(
    student1Xml,
    Encoding.UTF8.GetBytes(greeting1),
    "for_student1.enc");

ContainerRsaCipher.EncryptToFileWithXmlPublicKey(
    student2Xml,
    Encoding.UTF8.GetBytes(greeting2),
    "for_student2.enc");

Console.WriteLine(
    "Зашифровані вітання збережено у файли " +
    "for_student1.enc та for_student2.enc.");

// Розшифрування повідомлення
string incomingEncryptedFile = "for_student1.enc";

byte[] decryptedGreetingBytes =
    containerRsa.DecryptFromFileWithContainerKey(
        incomingEncryptedFile);

Console.WriteLine(
    $"Розшифроване вхідне вітання: " +
    $"{Encoding.UTF8.GetString(decryptedGreetingBytes)}");

Console.ReadKey();