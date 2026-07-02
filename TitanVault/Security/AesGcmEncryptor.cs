using System;
using System.Security.Cryptography;
using System.Text;

namespace TitanVault.Core.Security
{
    public static class AesGcmEncryptor
    {
        private const int NonceSize = 12;
        private const int TagSize = 16;

        public static string Encrypt(string plaintext, string masterPassword)
        {
            if (string.IsNullOrEmpty(plaintext)) return string.Empty;
            byte[] key = SHA256.HashData(Encoding.UTF8.GetBytes(masterPassword));
            byte[] nonce = RandomNumberGenerator.GetBytes(NonceSize);
            byte[] plainBytes = Encoding.UTF8.GetBytes(plaintext);
            byte[] ciphertext = new byte[plainBytes.Length];
            byte[] tag = new byte[TagSize];

            using var aes = new AesGcm(key);
            aes.Encrypt(nonce, plainBytes, ciphertext, tag);

            byte[] combined = new byte[NonceSize + TagSize + ciphertext.Length];
            Buffer.BlockCopy(nonce, 0, combined, 0, NonceSize);
            Buffer.BlockCopy(tag, 0, combined, NonceSize, TagSize);
            Buffer.BlockCopy(ciphertext, 0, combined, NonceSize + TagSize, ciphertext.Length);
            return Convert.ToBase64String(combined);
        }

        public static string Decrypt(string ciphertextB64, string masterPassword)
        {
            if (string.IsNullOrEmpty(ciphertextB64)) return string.Empty;
            byte[] combined = Convert.FromBase64String(ciphertextB64);
            byte[] key = SHA256.HashData(Encoding.UTF8.GetBytes(masterPassword));
            byte[] nonce = new byte[NonceSize];
            byte[] tag = new byte[TagSize];
            byte[] ciphertext = new byte[combined.Length - NonceSize - TagSize];

            Buffer.BlockCopy(combined, 0, nonce, 0, NonceSize);
            Buffer.BlockCopy(combined, NonceSize, tag, 0, TagSize);
            Buffer.BlockCopy(combined, NonceSize + TagSize, ciphertext, 0, ciphertext.Length);

            byte[] plainBytes = new byte[ciphertext.Length];
            using var aes = new AesGcm(key);
            aes.Decrypt(nonce, ciphertext, tag, plainBytes);
            return Encoding.UTF8.GetString(plainBytes);
        }
    }
}