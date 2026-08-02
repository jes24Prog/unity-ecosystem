using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace UnityEcosystem.Core.Save
{
    /// <summary>
    /// AES-128 Encryption utilities for securing save data files.
    /// </summary>
    public static class EncryptionUtils
    {
        private static readonly byte[] DefaultKey = Encoding.UTF8.GetBytes("EcoSystemGameKitKey123"); // 22 bytes, AES needs 16, 24 or 32 bytes
        private static readonly byte[] DefaultIV = Encoding.UTF8.GetBytes("IVValueEcoSystem1"); // 16 bytes

        private static byte[] GetValidatedKey()
        {
            // Enforce exact 16-byte key length for AES-128
            byte[] key = new byte[16];
            Array.Copy(DefaultKey, key, Math.Min(DefaultKey.Length, 16));
            return key;
        }

        private static byte[] GetValidatedIV()
        {
            byte[] iv = new byte[16];
            Array.Copy(DefaultIV, iv, Math.Min(DefaultIV.Length, 16));
            return iv;
        }

        public static string Encrypt(string plainText)
        {
            if (string.IsNullOrEmpty(plainText)) return plainText;

            using Aes aes = Aes.Create();
            aes.Key = GetValidatedKey();
            aes.IV = GetValidatedIV();

            ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
            using MemoryStream ms = new();
            using (CryptoStream cs = new(ms, encryptor, CryptoStreamMode.Write))
            {
                using StreamWriter sw = new(cs);
                sw.Write(plainText);
            }
            return Convert.ToBase64String(ms.ToArray());
        }

        public static string Decrypt(string cipherText)
        {
            if (string.IsNullOrEmpty(cipherText)) return cipherText;

            byte[] buffer = Convert.FromBase64String(cipherText);
            using Aes aes = Aes.Create();
            aes.Key = GetValidatedKey();
            aes.IV = GetValidatedIV();

            ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
            using MemoryStream ms = new(buffer);
            using CryptoStream cs = new(ms, decryptor, CryptoStreamMode.Read);
            using StreamReader sr = new(cs);
            return sr.ReadToEnd();
        }
    }
}
