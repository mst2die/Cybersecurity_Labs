using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Threading;

namespace Lab8_OIB
{
    public class AuthService
    {
        private readonly Dictionary<string, UserAccount> _users = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// Реєструє нового користувача із сіллю, хешем пароля та набором ролей.
        /// </summary>
        public void RegisterUser(string login, string password, params string[] roles)
        {
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Логін і пароль не можуть бути порожніми.");

            if (_users.ContainsKey(login))
                throw new InvalidOperationException($"Користувач '{login}' уже існує.");

            byte[] salt = RandomNumberGenerator.GetBytes(16);
            byte[] hash = HashPassword(password, salt);

            _users[login] = new UserAccount(login, hash, salt, roles);
        }

        /// <summary>
        /// Перевіряє логін і пароль. У разі успіху створює GenericIdentity та GenericPrincipal
        /// і зберігає їх у поточному потоці виконання (Thread.CurrentPrincipal).
        /// </summary>
        public bool Authenticate(string login, string password)
        {
            if (!_users.TryGetValue(login, out UserAccount? user))
            {
                Thread.CurrentPrincipal = null;
                return false;
            }

            byte[] candidateHash = HashPassword(password, user.Salt);
            bool isPasswordValid = CryptographicOperations.FixedTimeEquals(candidateHash, user.PasswordHash);

            if (!isPasswordValid)
            {
                Thread.CurrentPrincipal = null;
                return false;
            }

            // Створюємо посвідчення особи (IIdentity) та суб'єкт безпеки з ролями (IPrincipal)
            var identity = new GenericIdentity(user.Login, "CustomPasswordAuth");
            var principal = new GenericPrincipal(identity, user.Roles);

            // Зберігаємо автентифікованого користувача у потоці виконання
            Thread.CurrentPrincipal = principal;
            return true;
        }

        public void Logout()
        {
            Thread.CurrentPrincipal = null;
        }

        private static byte[] HashPassword(string password, byte[] salt)
        {
            return Rfc2898DeriveBytes.Pbkdf2(
                Encoding.UTF8.GetBytes(password),
                salt,
                iterations: 100_000,
                HashAlgorithmName.SHA256,
                outputLength: 32
            );
        }
    }
}