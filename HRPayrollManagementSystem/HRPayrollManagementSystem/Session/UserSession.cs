namespace HRPayrollManagementSystem.Session
{
    internal static class UserSession
    {
        public static int UserId { get; private set; }
        public static int? EmployeeId { get; private set; }
        public static string Username { get; private set; } = string.Empty;
        public static string Role { get; private set; } = string.Empty;

        public static bool IsAuthenticated => UserId > 0;

        public static void Start(int userId, int? employeeId, string username, string role)
        {
            UserId = userId;
            EmployeeId = employeeId;
            Username = username;
            Role = role;
        }

        public static void Clear()
        {
            UserId = 0;
            EmployeeId = null;
            Username = string.Empty;
            Role = string.Empty;
        }
    }
}
