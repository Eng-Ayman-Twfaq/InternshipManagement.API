using System;
using System.Security.Cryptography;
using System.Text;

namespace InternshipManagement.API.Helpers
{
    public static class PasswordHasher
    {
        public static string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var salt = GenerateSalt();
                var passwordWithSalt = password + salt;
                var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(passwordWithSalt));
                return Convert.ToBase64String(bytes) + ":" + salt;
            }
        }

        public static bool VerifyPassword(string password, string hashedPassword)
        {
            if (string.IsNullOrEmpty(hashedPassword)) return false;
            
            var parts = hashedPassword.Split(':');
            if (parts.Length != 2) return false;
            
            var storedHash = parts[0];
            var salt = parts[1];
            
            using (var sha256 = SHA256.Create())
            {
                var passwordWithSalt = password + salt;
                var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(passwordWithSalt));
                var currentHash = Convert.ToBase64String(bytes);
                return currentHash == storedHash;
            }
        }

        private static string GenerateSalt()
        {
            var buffer = new byte[16];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(buffer);
            }
            return Convert.ToBase64String(buffer);
        }
    }
}