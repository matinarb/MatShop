using System.Security.Cryptography;
using System.Text;
using BCrypt.Net;

namespace MatShop.Application.Utilities
{
    public static class Encoder
    {
        /// <summary>
        /// Hash a plain text password using BCrypt.
        /// </summary>
        public static string HashPassword(this string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        /// <summary>
        /// Verify a plain text password against a BCrypt hash.
        /// </summary>
        public static bool VerifyPassword(this string password, string hash)
        {
            if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(hash))
                return false;

            return BCrypt.Net.BCrypt.Verify(password, hash);
        }

        /// <summary>
        /// Check whether a string appears to be a BCrypt hash.
        /// </summary>
        public static bool IsBCryptHash(string hash)
        {
            if (string.IsNullOrWhiteSpace(hash))
                return false;

            return hash.StartsWith("$2a$") ||
                   hash.StartsWith("$2b$") ||
                   hash.StartsWith("$2y$");
        }

        public static string HashRefreshToken(this string token)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));
            return Convert.ToHexString(bytes);
        }
    }
}