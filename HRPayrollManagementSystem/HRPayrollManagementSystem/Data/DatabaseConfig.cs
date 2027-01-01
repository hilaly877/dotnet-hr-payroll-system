using System.Text.Json;
using MySql.Data.MySqlClient;

namespace HRPayrollManagementSystem.Data
{
    internal static class DatabaseConfig
    {
        private const string FallbackConnectionString = "server=localhost;database=hrpayrolldb;uid=root;pwd=;";

        public static string ConnectionString { get; } = LoadConnectionString();

        public static MySqlConnection CreateConnection()
        {
            return new MySqlConnection(ConnectionString);
        }

        private static string LoadConnectionString()
        {
            try
            {
                string configPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
                if (!File.Exists(configPath))
                    return FallbackConnectionString;

                using JsonDocument doc = JsonDocument.Parse(File.ReadAllText(configPath));
                if (doc.RootElement.TryGetProperty("ConnectionStrings", out JsonElement connSection) &&
                    connSection.TryGetProperty("HRPayrollDB", out JsonElement dbConn))
                {
                    string? value = dbConn.GetString();
                    if (!string.IsNullOrWhiteSpace(value))
                        return value;
                }
            }
            catch
            {
                // Fall back to default local connection if appsettings.json is malformed
            }

            return FallbackConnectionString;
        }
    }
}
