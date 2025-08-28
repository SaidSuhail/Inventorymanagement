using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Inventorymanagement.Helper
{
    public class PasswordHelper
    {
        public static string HashPassword(string password)
        {
            // Simple SHA256. Prefer PBKDF2/BCrypt in production.
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            return System.Convert.ToBase64String(bytes);
        }
        public static bool VerifyPassword(string enteredPassword, string storedHash)
        {
            var hashOfInput = HashPassword(enteredPassword);
            return string.Equals(hashOfInput, storedHash);
        }
    }
}
