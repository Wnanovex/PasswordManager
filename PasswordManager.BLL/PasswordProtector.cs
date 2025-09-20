
using System.Security.Cryptography;
using System.Text;

namespace PasswordManager.BLL
{
    public static class PasswordProtector {
        // Derive key from masterKey (this example uses a provided master key string).
        public static byte[] DeriveKey(string masterKey, byte[] salt, int keyBytes = 32, int iterations = 100_000) {
            using var kdf = new Rfc2898DeriveBytes(masterKey, salt, iterations, HashAlgorithmName.SHA256);
            return kdf.GetBytes(keyBytes);
        }

        public static string Encrypt(string plaintext, string masterKey) {
            var salt = RandomNumberGenerator.GetBytes(16);
            var key = DeriveKey(masterKey, salt);

            using var aes = new AesGcm(key);
            var nonce = RandomNumberGenerator.GetBytes(12);
            var plaintextBytes = Encoding.UTF8.GetBytes(plaintext);
            var ciphertext = new byte[plaintextBytes.Length];
            var tag = new byte[16];

            aes.Encrypt(nonce, plaintextBytes, ciphertext, tag);

            // store: salt + nonce + tag + ciphertext (base64)
            var combined = new byte[salt.Length + nonce.Length + tag.Length + ciphertext.Length];
            Buffer.BlockCopy(salt, 0, combined, 0, salt.Length);
            Buffer.BlockCopy(nonce, 0, combined, salt.Length, nonce.Length);
            Buffer.BlockCopy(tag, 0, combined, salt.Length + nonce.Length, tag.Length);
            Buffer.BlockCopy(ciphertext, 0, combined, salt.Length + nonce.Length + tag.Length, ciphertext.Length);

            return Convert.ToBase64String(combined);
        }

        public static string Decrypt(string payloadBase64, string masterKey) {
            var combined = Convert.FromBase64String(payloadBase64);
            var salt = combined[..16];
            var nonce = combined[16..28];
            var tag = combined[28..44];
            var ciphertext = combined[44..];

            var key = DeriveKey(masterKey, salt);

            using var aes = new AesGcm(key);
            var plaintext = new byte[ciphertext.Length];
            aes.Decrypt(nonce, ciphertext, tag, plaintext);

            return Encoding.UTF8.GetString(plaintext);
        }
    }
}
