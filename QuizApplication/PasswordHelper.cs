using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace QuizApplication
{
    // Provides secure password hashing and verification using the PBKDF2 algorithm
    public static class PasswordHelper
    {
        // Number of iterations for the PBKDF2 algorithm to increase computational cost and security
        private const int Iterations = 100000;

        // Generates a secure hash for the given password using a random salt
        public static string HashPassword(string password)
        {
            byte[] salt = new byte[16];

            // Generates a cryptographically secure random salt
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(salt);
            }

            byte[] hash;

            // Derives a 32-byte hash from the password and salt using the specified number of iterations
            using (var pbkdf2 =
                new Rfc2898DeriveBytes(password, salt, Iterations))
            {
                hash = pbkdf2.GetBytes(32);
            }

            // Combines the iterations, salt, and hash into a single dot-separated string for storage
            return Iterations + "." +
                   Convert.ToBase64String(salt) + "." +
                   Convert.ToBase64String(hash);
        }

        // Checks if the provided password matches the stored hash
        public static bool VerifyPassword(
            string password, string storedHash)
        {
            string[] parts = storedHash.Split('.');

            // Validates that the stored hash contains the expected three parts
            if (parts.Length != 3)
                return false;

            int iterations;

            // Extracts the iteration count used during the original hashing process
            if (!int.TryParse(parts[0], out iterations))
                return false;

            // Decodes the salt and expected hash from the stored string
            byte[] salt = Convert.FromBase64String(parts[1]);
            byte[] expectedHash = Convert.FromBase64String(parts[2]);

            using (var pbkdf2 =
                new Rfc2898DeriveBytes(password, salt, iterations))
            {
                byte[] actualHash =
                    pbkdf2.GetBytes(expectedHash.Length);

                int difference = 0;

                // Performs a constant-time comparison to prevent timing attacks
                for (int i = 0; i < expectedHash.Length; i++)
                {
                    difference |= actualHash[i] ^ expectedHash[i];
                }

                // Returns true only if the computed hash matches the stored hash exactly
                return difference == 0;
            }
        }
    }
}