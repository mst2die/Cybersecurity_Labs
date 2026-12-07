namespace Lab8_OIB
{
    public class UserAccount
    {
        public string Login { get; }
        public byte[] PasswordHash { get; }
        public byte[] Salt { get; }
        public string[] Roles { get; }

        public UserAccount(string login, byte[] passwordHash, byte[] salt, string[] roles)
        {
            Login = login;
            PasswordHash = passwordHash;
            Salt = salt;
            Roles = roles;
        }
    }
}