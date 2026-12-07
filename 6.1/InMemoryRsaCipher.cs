using System.Security.Cryptography;

namespace LAB6_OIB_
{
    public class InMemoryRsaCipher
    {
        private RSAParameters _publicKey;
        private RSAParameters _privateKey;

        // Генерація пари ключів
        public void AssignNewKey()
        {
            using (var rsa = new RSACryptoServiceProvider(2048))
            {
                rsa.PersistKeyInCsp = false;

                _publicKey = rsa.ExportParameters(false);
                _privateKey = rsa.ExportParameters(true);
            }
        }

        // Шифрування відкритим ключем
        public byte[] EncryptData(byte[] dataToEncrypt)
        {
            using (var rsa = new RSACryptoServiceProvider(2048))
            {
                rsa.PersistKeyInCsp = false;
                rsa.ImportParameters(_publicKey);

                return rsa.Encrypt(dataToEncrypt, true);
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
}