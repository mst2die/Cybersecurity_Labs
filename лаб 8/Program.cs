using System;
using System.Security;
using System.Text;
using System.Threading;

namespace Lab8_OIB
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            var authService = new AuthService();
            var protectedService = new ProtectedService();

            Console.WriteLine("=== Лабораторна робота №8: Автентифікація та авторизація на основі ролей ===\n");

            // 1. Реєстрація чотирьох користувачів із різною приналежністю ролей
            authService.RegisterUser("admin_ivan", "Admin123!", "Administrator", "Manager", "User");
            authService.RegisterUser("manager_olena", "Manager123!", "Manager", "User");
            authService.RegisterUser("auditor_taras", "Auditor123!", "Auditor", "User");
            authService.RegisterUser("user_petro", "User123!", "User");

            Console.WriteLine("[1] Зареєстровано 4 користувачів з різними ролями:");
            Console.WriteLine("    1) admin_ivan    (пароль: Admin123!)   -> Ролі: Administrator, Manager, User");
            Console.WriteLine("    2) manager_olena (пароль: Manager123!) -> Ролі: Manager, User");
            Console.WriteLine("    3) auditor_taras (пароль: Auditor123!) -> Ролі: Auditor, User");
            Console.WriteLine("    4) user_petro    (пароль: User123!)    -> Ролі: User\n");

            // 2. Перевірка невдалої автентифікації
            Console.WriteLine("[2] Спроба входу з невірним паролем (admin_ivan / WrongPass):");
            bool badLogin = authService.Authenticate("admin_ivan", "WrongPass");
            Console.WriteLine($"    Результат автентифікації: {badLogin}\n");

            // 3. Автоматична перевірка доступу до методів для всіх 4 користувачів
            var testAccounts = new (string Login, string Password)[]
            {
                ("user_petro", "User123!"),
                ("auditor_taras", "Auditor123!"),
                ("manager_olena", "Manager123!"),
                ("admin_ivan", "Admin123!")
            };

            Console.WriteLine("[3] Перевірка розмежування доступу до окремих методів для кожного користувача:");
            foreach (var account in testAccounts)
            {
                Console.WriteLine("\n--------------------------------------------------------------------------");
                bool isAuth = authService.Authenticate(account.Login, account.Password);
                var identity = Thread.CurrentPrincipal?.Identity;

                Console.WriteLine($"Вхід: {identity?.Name} | IsAuthenticated: {isAuth} | Тип: {identity?.AuthenticationType}");

                RunProtectedCall(() => protectedService.ViewGeneralDashboard());
                RunProtectedCall(() => protectedService.ReadSecurityAuditLogs());
                RunProtectedCall(() => protectedService.ApproveFinancialReport());
                RunProtectedCall(() => protectedService.DeleteSystemDatabase());
            }

            // 4. Інтерактивний режим для демонстрації викладачу
            Console.WriteLine("\n==========================================================================");
            while (true)
            {
                Console.Write("\nВведіть логін для перевірки входу (або Enter для виходу): ");
                string loginInput = Console.ReadLine() ?? string.Empty;
                if (string.IsNullOrWhiteSpace(loginInput))
                    break;

                Console.Write("Введіть пароль: ");
                string passwordInput = Console.ReadLine() ?? string.Empty;

                if (authService.Authenticate(loginInput, passwordInput))
                {
                    Console.WriteLine($"\nАвтентифікація успішна! Ви увійшли як '{Thread.CurrentPrincipal?.Identity?.Name}'.");
                    RunProtectedCall(() => protectedService.ViewGeneralDashboard());
                    RunProtectedCall(() => protectedService.ReadSecurityAuditLogs());
                    RunProtectedCall(() => protectedService.ApproveFinancialReport());
                    RunProtectedCall(() => protectedService.DeleteSystemDatabase());
                }
                else
                {
                    Console.WriteLine("\nПомилка автентифікації: невірний логін або пароль!");
                }
            }
        }

        private static void RunProtectedCall(Func<string> protectedMethod)
        {
            try
            {
                Console.WriteLine("   " + protectedMethod());
            }
            catch (SecurityException ex)
            {
                Console.WriteLine("   " + ex.Message);
            }
        }
    }
}