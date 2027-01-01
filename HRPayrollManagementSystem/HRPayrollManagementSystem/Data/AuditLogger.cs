using HRPayrollManagementSystem.Session;
using MySql.Data.MySqlClient;

namespace HRPayrollManagementSystem.Data
{
    internal static class AuditLogger
    {
        public static void Log(string action, string entityName, int? entityId, string details)
        {
            try
            {
                using MySqlConnection conn = DatabaseConfig.CreateConnection();
                conn.Open();
                const string query = @"INSERT INTO AuditLogs (UserID, Action, EntityName, EntityID, Details)
                                       VALUES (@userId, @action, @entity, @entityId, @details)";
                using MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@userId", UserSession.UserId > 0 ? UserSession.UserId : DBNull.Value);
                cmd.Parameters.AddWithValue("@action", action);
                cmd.Parameters.AddWithValue("@entity", entityName);
                cmd.Parameters.AddWithValue("@entityId", entityId.HasValue ? entityId.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@details", details);
                cmd.ExecuteNonQuery();
            }
            catch
            {
                // Audit logging should not block primary user workflows
            }
        }
    }
}
