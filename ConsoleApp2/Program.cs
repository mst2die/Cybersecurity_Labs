using System.Security.Cryptography;

namespace LAB6_OIB_;

public class ContainerRsaCipher
{
    private readonly string _cspContainerName;

    public ContainerRsaCipher(string containerName = "RsaContainer_MIT21")
    {
        _cspContainerName = containerName;
    }

    private CspParameters GetCspParameters()
    {
        return new CspParameters(1)
        {
            KeyContainerName = _cspContainerName,
            // Flags = CspProviderFlags.UseMachineKeyStore,
            ProviderName = "Microsoft Strong Cryptographic Provider"
        };
    }

    // Завдання 2: Генерація пари ключів у контейнері CSP
    public void AssignNewKeyInContainer()
    {
        var cspParams = GetCspParameters();
        using (var rsa = new RSACryptoServiceProvider(2048, cspParams))
        {
            rsa.PersistKeyInCsp = true;
        }
    }

    // Завдання 2: Зашифрування ключем із контейнера
    public byte[] EncryptWithContainerKey(byte[] dataToEncrypt)
    {
        var cspParams = GetCspParameters();
        using (var rsa = new RSACryptoServiceProvider(cspParams))
        {
            rsa.PersistKeyInCsp = true;
            return rsa.Encrypt(dataToEncrypt, true);
        }
    }

    // Завдання 2: Розшифрування закритим ключем із контейнера
    public byte[] DecryptWithContainerKey(byte[] dataToDecrypt)
    {
        var cspParams = GetCspParameters();
        using (var rsa = new RSACryptoServiceProvider(cspParams))
        {
            rsa.PersistKeyInCsp = true;
            return rsa.Decrypt(dataToDecrypt, true);
        }
    }

    // Завдання 3 і 4: Генерація ключів у контейнері + збереження ВІДКРИТОГО ключа у .xml
    public void GenerateOwnKeysAndExportPublic(string publicKeyXmlPath)
    {
        var cspParams = GetCspParameters();
        using (var rsa = new RSACryptoServiceProvider(2048, cspParams))
        {
            rsa.PersistKeyInCsp = true;
            File.WriteAllText(publicKeyXmlPath, rsa.ToXmlString(false)); // false = лише відкритий ключ
        }
    }

    // Завдання 3 і 4: Шифрування повідомлення відкритим ключем іншого студента (з XML) у файл
    public static void EncryptToFileWithXmlPublicKey(string publicKeyXmlPath, byte[] dataToEncrypt, string cipherTextPath)
    {
        using (var rsa = new RSACryptoServiceProvider(2048))
        {
            rsa.PersistKeyInCsp = false;
            rsa.FromXmlString(File.ReadAllText(publicKeyXmlPath));
            byte[] cipherBytes = rsa.Encrypt(dataToEncrypt, true);
            File.WriteAllBytes(cipherTextPath, cipherBytes);
        }
    }

    // Завдання 3 і 4: Розшифрування отриманого файлу своїм закритим ключем із контейнера
    public byte[] DecryptFromFileWithContainerKey(string cipherTextPath)
    {
        byte[] cipherBytes = File.ReadAllBytes(cipherTextPath);
        var cspParams = GetCspParameters();
        using (var rsa = new RSACryptoServiceProvider(2048, cspParams))
        {
            rsa.PersistKeyInCsp = true;
            return rsa.Decrypt(cipherBytes, true);
        }
    }

    // Очищення контейнера ключів за потреби
    public void DeleteKeyInCsp()
    {
        var cspParams = GetCspParameters();
        using (var rsa = new RSACryptoServiceProvider(cspParams))
        {
            rsa.PersistKeyInCsp = false;
            rsa.Clear();
        }
    }
}