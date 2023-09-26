using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Security.Cryptography;
using System.IO;

namespace AKCS_LangUpdate.DataContext
{

    public static class DAL
    {
        private const string EncryptionKey = "encryptionloxtop";

        public static string ConnectionString = DecryptConnectionString("6rnMbzZo8s2dsiDZxlxF6SsQqa01gx/XKm3Gs5dlZFXCJdRwIxS5oip3aavutaBsWucZC4/f0a1e/KqlXUqNA4ACL8U3nP41SDY14i5rAGI=", EncryptionKey);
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

        public static string DecryptConnectionString(string encryptedConnectionString, string encryptionKey)
        {
            return DecryptAes(encryptedConnectionString, encryptionKey);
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
    }
}
