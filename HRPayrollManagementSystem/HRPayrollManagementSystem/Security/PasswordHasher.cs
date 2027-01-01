using System.Security.Cryptography;
using System.Text;

namespace HRPayrollManagementSystem.Security
{
    internal static class PasswordHasher
    {
        /// <summary>
        /// Computes a lowercase SHA-256 hex digest matching MySQL's SHA2(password, 256).
        /// For production deployments, prefer a salted adaptive hash such as PBKDF2 or BCrypt.
        /// </summary>
        public static string Hash(string password)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes).ToLowerInvariant();
        }

        public static bool Verify(string password, string storedHash)
        {
            if (string.IsNullOrWhiteSpace(storedHash))
                return false;

            string computed = Hash(password);
            return CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(computed),
                Encoding.UTF8.GetBytes(storedHash.Trim().ToLowerInvariant()));
        }
    }
}
