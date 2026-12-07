using System;
using System.IO;
using System.Security.Cryptography;

namespace Lab7_OIB
{
    public class RsaDigitalSignatureService
    {
        private readonly string _containerName;

        public RsaDigitalSignatureService(string containerName)
        {
            _containerName = containerName;
        }

        /// <summary>
        /// Ініціалізує пару ключів RSA (2048 біт) у контейнері CSP Windows
        /// та експортує ТІЛЬКИ відкритий ключ у XML-файл.
        /// </summary>
        public void InitializeContainerAndExportPublicKey(string publicKeyXmlPath)
        {
            var cspParams = new CspParameters
            {
                KeyContainerName = _containerName
            };

            using (var rsa = new RSACryptoServiceProvider(2048, cspParams))
            {
                // Зберігаємо пару ключів (включно із секретним) у системному контейнері CSP
                rsa.PersistKeyInCsp = true;

                // false = експортуємо ЛИШЕ відкритий ключ (Modulus та Exponent)
                string publicKeyXml = rsa.ToXmlString(false);
                File.WriteAllText(publicKeyXmlPath, publicKeyXml);
            }
        }

        /// <summary>
        /// Накладає ЕЦП на повідомлення.
        /// Секретний ключ береться безпосередньо із контейнера CSP.
        /// </summary>
        public byte[] SignData(byte[] dataToSign)
        {
            var cspParams = new CspParameters
            {
                KeyContainerName = _containerName
            };

            using (var rsa = new RSACryptoServiceProvider(2048, cspParams))
            {
                rsa.PersistKeyInCsp = true;

                // SignData обчислює SHA-256 хеш повідомлення і підписує його секретним ключем
                return rsa.SignData(
                    dataToSign,
                    HashAlgorithmName.SHA256,
                    RSASignaturePadding.Pkcs1
                );
            }
        }

        /// <summary>
        /// Перевіряє ЕЦП повідомлення.
        /// Відкритий ключ імпортується виключно із XML-файлу (без доступу до контейнера).
        /// </summary>
        public bool VerifySignature(byte[] dataToVerify, byte[] signature, string publicKeyXmlPath)
        {
            if (!File.Exists(publicKeyXmlPath))
            {
                throw new FileNotFoundException("XML-файл відкритого ключа не знайдено.", publicKeyXmlPath);
            }

            string publicKeyXml = File.ReadAllText(publicKeyXmlPath);

            using (var rsaVerifier = new RSACryptoServiceProvider())
            {
                // Не створюємо контейнер — працюємо тільки з імпортованим відкритим ключем
                rsaVerifier.PersistKeyInCsp = false;
                rsaVerifier.FromXmlString(publicKeyXml);

                return rsaVerifier.VerifyData(
                    dataToVerify,
                    signature,
                    HashAlgorithmName.SHA256,
                    RSASignaturePadding.Pkcs1
                );
            }
        }
    }
}