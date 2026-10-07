using System;
using System.Security.Cryptography;
using System.Text;

namespace pg_findar.Helpers
{
    public static class PasswordHelper
    {
        // Passwords are never stored in plain text - only a SHA-256 hash is kept in the database.
        public static string Hash(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password ?? string.Empty));
                var sb = new StringBuilder(bytes.Length * 2);
                foreach (byte b in bytes) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        public static bool Verify(string password, string hash)
        {
            return string.Equals(Hash(password), hash, StringComparison.OrdinalIgnoreCase);
        }
    }
}
