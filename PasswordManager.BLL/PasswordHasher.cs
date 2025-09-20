using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace PasswordManager.BLL
{
    public class PasswordHasher {

        private const int SaltSize = 16; // 128 bits
        private const int HashSize = 32; // 256 bits
        private const int Iterations = 100_000;

        // Hash password with a random salt, and return Base64(salt + hash)
        public static string HashPassword(string password)  {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] hash = Hash(password, salt);

            // Combine salt + hash
            byte[] hashBytes = new byte[SaltSize + HashSize];
            Buffer.BlockCopy(salt, 0, hashBytes, 0, SaltSize);
            Buffer.BlockCopy(hash, 0, hashBytes, SaltSize, HashSize);

            return Convert.ToBase64String(hashBytes);
        }

        // Verify a password against the stored Base64(salt + hash)
        public static bool VerifyPassword(string password, string storedHash) {
            byte[] hashBytes = Convert.FromBase64String(storedHash);

            if (hashBytes.Length != SaltSize + HashSize)
                return false;

            byte[] salt = new byte[SaltSize];
            byte[] storedPasswordHash = new byte[HashSize];

            Buffer.BlockCopy(hashBytes, 0, salt, 0, SaltSize);
            Buffer.BlockCopy(hashBytes, SaltSize, storedPasswordHash, 0, HashSize);

            byte[] computedHash = Hash(password, salt);

            // Use constant-time comparison
            return CryptographicOperations.FixedTimeEquals(computedHash, storedPasswordHash);
        }

        private static byte[] Hash(string password, byte[] salt) {
            using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256);
            return pbkdf2.GetBytes(HashSize);
        }

    }
}
