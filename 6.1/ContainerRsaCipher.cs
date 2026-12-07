using System.Security.Cryptography;

namespace LAB6_OIB_
{
    public class ContainerRsaCipher
    {
        private readonly string _cspContainerName;

        public ContainerRsaCipher(
            string containerName = "RsaContainer_MIT21")
        {
            _cspContainerName = containerName;
        }

        private CspParameters GetCspParameters()
        {
            return new CspParameters(1)
            {
                KeyContainerName = _cspContainerName,
                ProviderName =
                    "Microsoft Strong Cryptographic Provider"
            };
        }

        // Генерація ключів у контейнері
        public void AssignNewKeyInContainer()
        {
            var cspParams = GetCspParameters();

            using (var rsa =
                new RSACryptoServiceProvider(2048, cspParams))
            {
                rsa.PersistKeyInCsp = true;
            }
        }

        // Шифрування
        public byte[] EncryptWithContainerKey(byte[] dataToEncrypt)
        {
            var cspParams = GetCspParameters();

            using (var rsa =
                new RSACryptoServiceProvider(cspParams))
            {
                rsa.PersistKeyInCsp = true;

                return rsa.Encrypt(dataToEncrypt, true);
            }
        }

        // Розшифрування
        public byte[] DecryptWithContainerKey(byte[] dataToDecrypt)
        {
            var cspParams = GetCspParameters();

            using (var rsa =
                new RSACryptoServiceProvider(cspParams))
            {
                rsa.PersistKeyInCsp = true;

                return rsa.Decrypt(dataToDecrypt, true);
            }
        }

        // Експорт відкритого ключа в XML
        public void GenerateOwnKeysAndExportPublic(
            string publicKeyXmlPath)
        {
            var cspParams = GetCspParameters();

            using (var rsa =
                new RSACryptoServiceProvider(2048, cspParams))
            {
                rsa.PersistKeyInCsp = true;

                File.WriteAllText(
                    publicKeyXmlPath,
                    rsa.ToXmlString(false));
            }
        }

        // Шифрування чужим відкритим ключем
        public static void EncryptToFileWithXmlPublicKey(
            string publicKeyXmlPath,
            byte[] dataToEncrypt,
            string cipherTextPath)
        {
            using (var rsa = new RSACryptoServiceProvider(2048))
            {
                rsa.PersistKeyInCsp = false;

                rsa.FromXmlString(
                    File.ReadAllText(publicKeyXmlPath));

                byte[] cipherBytes =
                    rsa.Encrypt(dataToEncrypt, true);

                File.WriteAllBytes(cipherTextPath, cipherBytes);
            }
        }

        // Розшифрування отриманого файлу
        public byte[] DecryptFromFileWithContainerKey(
            string cipherTextPath)
        {
            byte[] cipherBytes =
                File.ReadAllBytes(cipherTextPath);

            var cspParams = GetCspParameters();

            using (var rsa =
                new RSACryptoServiceProvider(2048, cspParams))
            {
                rsa.PersistKeyInCsp = true;

                return rsa.Decrypt(cipherBytes, true);
            }
        }

        // Видалення ключів із контейнера
        public void DeleteKeyInCsp()
        {
            var cspParams = GetCspParameters();

            using (var rsa =
                new RSACryptoServiceProvider(cspParams))
            {
                rsa.PersistKeyInCsp = false;
                rsa.Clear();
            }
        }
    }
}