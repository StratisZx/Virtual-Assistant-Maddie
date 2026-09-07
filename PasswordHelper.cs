using System;
using System.Security.Cryptography;

namespace Mady
{
    public static class PasswordHelper
    {
        public static string CreateSalt()
        {
            byte[] salt = new byte[16];

            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            return Convert.ToBase64String(salt);
        }

        public static string HashPassword(string password, string salt)
        {
            byte[] saltBytes =
                Convert.FromBase64String(salt);

            using (var pbkdf2 =
                new Rfc2898DeriveBytes(
                    password,
                    saltBytes,
                    100000))
            {
                byte[] hash = pbkdf2.GetBytes(32);

                return Convert.ToBase64String(hash);
            }
        }

        public static bool VerifyPassword(
            string password,
            string storedHash,
            string storedSalt)
        {
            string hash =
                HashPassword(password, storedSalt);

            return hash == storedHash;
        }
    }
}