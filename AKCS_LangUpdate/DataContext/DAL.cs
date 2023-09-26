using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Configuration;
using System.Security.Cryptography;
using System.IO;

namespace AKCS_LangUpdate.DataContext
{

    public static class DAL
    {
        public static string ConnectionString = DecryptConnectionString("6rnMbzZo8s2dsiDZxlxF6SsQqa01gx/XKm3Gs5dlZFXCJdRwIxS5oip3aavutaBsWucZC4/f0a1e/KqlXUqNA4ACL8U3nP41SDY14i5rAGI=", "encryptionloxtop");
        // WEB OWNER GETALL
        public static List<P_TBL_STR_RESOURCE_GETALL_BYTYPEResult> P_TBL_STR_RESOURCE_GETALL_BYTYPE(string type)
        {
            using (DataClasses1DataContext DC = new DataClasses1DataContext(ConnectionString))
            {
                return DC.P_TBL_STR_RESOURCE_GETALL_BYTYPE(type).ToList();
            }
        }

        public static List<P_TBL_STR_RESOURCE_GETResult> P_TBL_STR_RESOURCE_GET(string resid, string type)
        {
            using (DataClasses1DataContext DC = new DataClasses1DataContext(ConnectionString))
            {
                return DC.P_TBL_STR_RESOURCE_GET(resid, type).ToList();
            }
        }

        public static string EncryptConnectionString(string connectionString, string encryptionKey)
        {
            return EncryptAes(connectionString, encryptionKey);
        }

        public static string DecryptConnectionString(string encryptedConnectionString, string encryptionKey)
        {
            return DecryptAes(encryptedConnectionString, encryptionKey);
        }

        public static string EncryptAes(string plainText, string key)
        {
            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = Encoding.UTF8.GetBytes(key);
                aesAlg.IV = new byte[16]; // IV (Initialization Vector) should be secure and unique.

                ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);

                using (MemoryStream msEncrypt = new MemoryStream())
                {
                    using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter swEncrypt = new StreamWriter(csEncrypt))
                        {
                            // Write all data to the stream.
                            swEncrypt.Write(plainText);
                        }
                    }
                    // Return the encrypted bytes from the memory stream.
                    return Convert.ToBase64String(msEncrypt.ToArray());
                }
            }
        }

        public static string DecryptAes(string cipherText, string key)
        {
            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = Encoding.UTF8.GetBytes(key);
                aesAlg.IV = new byte[16]; // IV (Initialization Vector) should match the one used for encryption.

                ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

                using (MemoryStream msDecrypt = new MemoryStream(Convert.FromBase64String(cipherText)))
                {
                    using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                        {
                            // Read the decrypted bytes from the decrypting stream and return them as a string.
                            return srDecrypt.ReadToEnd();
                        }
                    }
                }
            }
        }

        public static string WrapKey(string keyToWrap, string wrappingKey)
        {
            // Generate a random Initialization Vector (IV).
            byte[] iv = new byte[16];
            RandomNumberGenerator rng = RandomNumberGenerator.Create();
            {
                rng.GetBytes(iv);
            }

            // Convert the keys and IV to bytes.
            byte[] keyBytes = Encoding.UTF8.GetBytes(keyToWrap);
            byte[] wrappingKeyBytes = Encoding.UTF8.GetBytes(wrappingKey);

            // Create AES encryptor using the wrapping key.
            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = wrappingKeyBytes;
                aesAlg.IV = iv;

                // Create a MemoryStream to write the wrapped key.
                using (MemoryStream msEncrypt = new MemoryStream())
                {
                    // Write the IV to the MemoryStream.
                    msEncrypt.Write(iv, 0, iv.Length);

                    // Create a CryptoStream to perform AES encryption.
                    using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, aesAlg.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        // Write the key to the CryptoStream.
                        csEncrypt.Write(keyBytes, 0, keyBytes.Length);
                    }

                    // Return the wrapped key as a Base64-encoded string.
                    return Convert.ToBase64String(msEncrypt.ToArray());
                }
            }
        }

        public static string UnwrapKey(string wrappedKey, string wrappingKey)
        {
            // Convert the keys to bytes.
            byte[] wrappingKeyBytes = Encoding.UTF8.GetBytes(wrappingKey);
            byte[] wrappedKeyBytes = Convert.FromBase64String(wrappedKey);

            // Extract the IV from the wrapped key.
            byte[] iv = new byte[16];
            Array.Copy(wrappedKeyBytes, 0, iv, 0, 16);

            // Create AES decryptor using the wrapping key.
            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = wrappingKeyBytes;
                aesAlg.IV = iv;

                // Create a MemoryStream to write the unwrapped key.
                using (MemoryStream msDecrypt = new MemoryStream())
                {
                    // Create a CryptoStream to perform AES decryption.
                    using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, aesAlg.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        // Write the wrapped key (excluding the IV) to the CryptoStream.
                        csDecrypt.Write(wrappedKeyBytes, 16, wrappedKeyBytes.Length - 16);
                    }

                    // Return the unwrapped key as a UTF-8 encoded string.
                    return Encoding.UTF8.GetString(msDecrypt.ToArray());
                }
            }
        }
    }
}
