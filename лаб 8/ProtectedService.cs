using System.Security;
using System.Security.Principal;
using System.Threading;

namespace Lab8_OIB
{
    public class ProtectedService
    {
        /// <summary>
        /// Метод 1: Доступний будь-якому автентифікованому користувачу (роль User).
        /// </summary>
        public string ViewGeneralDashboard()
        {
            EnsureRole("User", "Auditor", "Manager", "Administrator");
            return $"[ДОЗВОЛЕНО] Користувач '{GetCurrentUserName()}' відкрив загальну панель користувача.";
        }

        /// <summary>
        /// Метод 2: Доступний лише Аудитору або Адміністратору.
        /// </summary>
        public string ReadSecurityAuditLogs()
        {
            EnsureRole("Auditor", "Administrator");
            return $"[ДОЗВОЛЕНО] Користувач '{GetCurrentUserName()}' отримав доступ до журналу аудиту безпеки.";
        }

        /// <summary>
        /// Метод 3: Доступний лише Менеджеру або Адміністратору.
        /// </summary>
        public string ApproveFinancialReport()
        {
            EnsureRole("Manager", "Administrator");
            return $"[ДОЗВОЛЕНО] Користувач '{GetCurrentUserName()}' затвердив фінансовий звіт.";
        }

        /// <summary>
        /// Метод 4: Критичний метод — доступний ВИКЛЮЧНО Адміністратору.
        /// </summary>
        public string DeleteSystemDatabase()
        {
            EnsureRole("Administrator");
            return $"[ДОЗВОЛЕНО] Користувач '{GetCurrentUserName()}' виконав адміністративне очищення системи.";
        }

        private static void EnsureRole(params string[] allowedRoles)
        {
            IPrincipal? principal = Thread.CurrentPrincipal;

            if (principal?.Identity == null || !principal.Identity.IsAuthenticated)
            {
                throw new SecurityException("[ВІДХИЛЕНО] Доступ заборонено: користувач не автентифікований.");
            }

            foreach (string role in allowedRoles)
            {
                if (principal.IsInRole(role))
                {
                    return; // Доступ дозволено
                }
            }

            throw new SecurityException(
                $"[ВІДХИЛЕНО] Користувачу '{principal.Identity.Name}' заборонено доступ до методу " +
                $"(потрібна роль: {string.Join(" або ", allowedRoles)})."
            );
        }

        private static string GetCurrentUserName()
        {
            return Thread.CurrentPrincipal?.Identity?.Name ?? "Anonymous";
        }
    }
}