using System.Security.Cryptography;

namespace LAB6_OIB_;

public class InMemoryRsaCipher
{
    private RSAParameters _publicKey;
    private RSAParameters _privateKey;

    // Генерація пари ключів (2048 біт) в оперативній пам'яті
    public void AssignNewKey()
    {
        using (var rsa = new RSACryptoServiceProvider(2048))
        {
            rsa.PersistKeyInCsp = false;
            _publicKey = rsa.ExportParameters(false); // false = тільки відкритий ключ
            _privateKey = rsa.ExportParameters(true); // true = відкритий + закритий ключі
        }
    }

    // Зашифрування відкритим ключем
    public byte[] EncryptData(byte[] dataToEncrypt)
    {
        using (var rsa = new RSACryptoServiceProvider(2048))
        {
            rsa.PersistKeyInCsp = false;
            rsa.ImportParameters(_publicKey);
            return rsa.Encrypt(dataToEncrypt, true); // true = OAEP padding
        }
    }

    // Розшифрування закритим ключем
    public byte[] DecryptData(byte[] dataToDecrypt)
    {
        using (var rsa = new RSACryptoServiceProvider(2048))
        {
            rsa.PersistKeyInCsp = false;
            rsa.ImportParameters(_privateKey);
            return rsa.Decrypt(dataToDecrypt, true);
        }
    }
}