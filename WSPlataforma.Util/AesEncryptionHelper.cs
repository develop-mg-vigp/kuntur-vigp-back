using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace WSPlataforma.Util
{
    // Clase con los metodos de encriptacion
    public static class AesEncryptionHelper
    {
        public static string nKey = AppConfigHelper.GetAppSetting("AesKey");
        public static string nIV = AppConfigHelper.GetAppSetting("AesIV");
        private static readonly byte[] TariffKey = Encoding.UTF8.GetBytes("getyouraws100certificateB$tch123");

        public static string Encrypt(string plainText)
        {
            try
            {

                using (var aes = Aes.Create())
                {
                    aes.Key = Encoding.UTF8.GetBytes(nKey);
                    aes.IV = Encoding.UTF8.GetBytes(nIV);

                    using (var encryptor = aes.CreateEncryptor())
                    using (var ms = new MemoryStream())
                    using (var cryptoStream = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                    using (var sw = new StreamWriter(cryptoStream))
                    {
                        sw.Write(plainText);
                        sw.Close();
                        return Convert.ToBase64String(ms.ToArray());
                    }
                }
            }
            catch (Exception ex)
            {
                var error = ex;
            }
            finally
            {

            }
            return null;
        }

        public static string Decrypt(string cipherText)
        {
            if (cipherText == null) return cipherText;

            using (var aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(nKey);
                aes.IV = Encoding.UTF8.GetBytes(nIV);

                using (var decryptor = aes.CreateDecryptor())
                using (var ms = new MemoryStream(Convert.FromBase64String(cipherText)))
                using (var cryptoStream = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                using (var sr = new StreamReader(cryptoStream))
                {
                    return sr.ReadToEnd();
                }

            }
        }

        public static (byte[] EncryptedData, byte[] IV) EncryptForTariff(string plainText)
        {
            if (TariffKey.Length != 32)
                throw new ArgumentException("Key must be 32 bytes for AES-256.");

            using (Aes aes = Aes.Create())
            {
                aes.Key = TariffKey;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                // Generate a new IV for each encryption
                aes.GenerateIV();

                using (var encryptor = aes.CreateEncryptor(aes.Key, aes.IV))
                using (var ms = new MemoryStream())
                using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                using (var sw = new StreamWriter(cs))
                {
                    sw.Write(plainText);
                    sw.Flush();
                    cs.FlushFinalBlock();

                    byte[] encryptedBytes = ms.ToArray();
                    return (encryptedBytes, aes.IV);
                }
            }
        }
    }
}
