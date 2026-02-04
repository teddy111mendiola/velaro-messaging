using System;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using Velaro.Shared;

namespace Velaro.Messaging.Services
{
    public class EncryptionService
    {
        public static string Encrypt(string plainText)
        {
            var cipher = CreateCipher();
            var cryptTransform = cipher.CreateEncryptor();
            var plainTextBytes = Encoding.UTF8.GetBytes(plainText);
            var cipherTextBytes = cryptTransform.TransformFinalBlock(plainTextBytes, 0, plainTextBytes.Length);
            var cipherText = Convert.ToBase64String(cipherTextBytes);

            return cipherText;
        }

        public static string Decrypt(string cipherText)
        {
            if (string.IsNullOrEmpty(cipherText))
            {
                return cipherText;
            }

            var paddingModes = new[] { PaddingMode.ISO10126, PaddingMode.PKCS7, PaddingMode.Zeros, PaddingMode.ANSIX923 };

            foreach (var paddingMode in paddingModes)
            {
                try
                {
                    return DecryptWithPadding(cipherText, paddingMode);
                }
                catch (CryptographicException)
                {
                }
            }

            throw new CryptographicException($"Decryption failed with all padding modes. Key length: {AppSettings.EncryptionKey?.Length ?? 0}. Input length: {cipherText?.Length ?? 0}. Input (first 50 chars): {cipherText?.Substring(0, Math.Min(50, cipherText?.Length ?? 0))}. This usually means the encryption key is different from the one used to encrypt the data.");
        }

        private static string DecryptWithPadding(string cipherText, PaddingMode paddingMode)
        {
            var cipher = CreateCipher(paddingMode);
            var cryptTransform = cipher.CreateDecryptor();
            var cipherTextBytes = Convert.FromBase64String(cipherText);
            var plainTextBytes = cryptTransform.TransformFinalBlock(cipherTextBytes, 0, cipherTextBytes.Length);
            var plainText = Encoding.UTF8.GetString(plainTextBytes);
            return plainText;
        }

        private static Aes CreateCipher(PaddingMode? paddingMode = null)
        {
            // Defaults - Keysize 256, Mode CBC, Padding PKC27

            var cipher = Aes.Create();

            if (cipher == null)
            {
                throw new NoNullAllowedException("cipher is null");
            }

            cipher.Key = Encoding.UTF8.GetBytes(AppSettings.EncryptionKey);
            cipher.IV = new byte[16];
            cipher.Padding = paddingMode ?? PaddingMode.PKCS7;

            return cipher;
        }
    }
}