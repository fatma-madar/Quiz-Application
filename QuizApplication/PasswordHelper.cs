using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace QuizApplication
{
    public static class PasswordHelper
    {
        private const int Iterations = 100000;

        public static string HashPassword(string password)
        {
            byte[] salt = new byte[16];

            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(salt);
            }

            byte[] hash;

            using (var pbkdf2 =
                new Rfc2898DeriveBytes(password, salt, Iterations))
            {
                hash = pbkdf2.GetBytes(32);
            }

            return Iterations + "." +
                   Convert.ToBase64String(salt) + "." +
                   Convert.ToBase64String(hash);
        }

        public static bool VerifyPassword(
            string password, string storedHash)
        {
            string[] parts = storedHash.Split('.');

            if (parts.Length != 3)
                return false;

            int iterations;

            if (!int.TryParse(parts[0], out iterations))
                return false;

            byte[] salt = Convert.FromBase64String(parts[1]);
            byte[] expectedHash = Convert.FromBase64String(parts[2]);

            using (var pbkdf2 =
                new Rfc2898DeriveBytes(password, salt, iterations))
            {
                byte[] actualHash =
                    pbkdf2.GetBytes(expectedHash.Length);

                int difference = 0;

                for (int i = 0; i < expectedHash.Length; i++)
                {
                    difference |= actualHash[i] ^ expectedHash[i];
                }

                return difference == 0;
            }
        }
    }
}
