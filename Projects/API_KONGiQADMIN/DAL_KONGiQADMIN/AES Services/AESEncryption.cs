/*------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Nishanthi D                         18-Feb-2025                       Initial
------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_KONGiQADMIN.Helpers;
using DAL_KONGiQADMIN.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace DAL_KONGiQADMIN.AES_Services
{
    public class AESEncrypt : IDisposable
    {
        Aes aes = null;
        ICryptoTransform encryptor = null;
        ICryptoTransform decryptor = null;
        byte[]? encryptedData;
        string? decryptedData;
        string token = null;
        private bool disposedValue;
        public static string? ConnectionString { get; set; }

        public static string GenerateRandomKey()
        {
            using (Aes aesAlgorithm = Aes.Create())
            {
                aesAlgorithm.KeySize = 256;
                aesAlgorithm.GenerateKey();

                string keyBase64 = Convert.ToBase64String(aesAlgorithm.Key);
                return keyBase64;
            }
        }


        public AESEncrypt(string ENCRYPTION_KEY, string Token)
        {
            if (!string.IsNullOrEmpty(ENCRYPTION_KEY) && (!string.IsNullOrEmpty(Token)))
            {
                token = Token;
                aes = Aes.Create();
                aes.Key = Convert.FromBase64String(ENCRYPTION_KEY.Split('|')[0]);
                aes.IV = Convert.FromBase64String(ENCRYPTION_KEY.Split('|')[1]);
                encryptor = aes.CreateEncryptor();
                decryptor = aes.CreateDecryptor();
            }
            else
                throw new ArgumentException("Encryption key Or Token cannot be empty or null.");
        }

        public string ToEnc(string inputString)
        {
            try
            {
                if (!string.IsNullOrEmpty(inputString))
                {
                    using (MemoryStream ms = new MemoryStream())
                    {
                        using (CryptoStream cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                        {
                            using (StreamWriter sw = new StreamWriter(cs))
                            {
                                sw.Write(inputString);
                            }
                        }

                        encryptedData = ms.ToArray();
                    }
                    // Convert the encrypted byte array to a hex string
                    String encryptedValue = Convert.ToHexString(encryptedData);
                    // Regular expression to match hex characters
                    string pattern = @"^[0-9A-Fa-f]+$";
                    bool isHex = Regex.IsMatch(encryptedValue, pattern);

                    if (!isHex)
                    {
                        ErrorLogHandler.LogForEncryptionNonHex("AESEncrypt", "ToEnc", inputString, encryptedValue);
                        throw new Exception("UNAUTHORIZED : Includes characters that are not valid in hexadecimal during encryption. Plain value : " + inputString + " , Encrypted value : " + encryptedValue);
                    }
                    return encryptedValue;
                }
                else
                    return inputString;
            }
            catch (Exception ex)
            {
                LogService.AddLogForDec(ex, token, inputString);
                throw new Exception("UNAUTHORIZED", ex);
            }

        }

        public string EncToBase64(string inputString)
        {
            try
            {
                if (!string.IsNullOrEmpty(inputString))
                {
                    MemoryStream ms = new MemoryStream();
                    CryptoStream cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write);
                    using (StreamWriter sw = new StreamWriter(cs))
                    {
                        sw.Write(inputString);
                    }
                    return Convert.ToBase64String(ms.ToArray());
                }
                else
                    return inputString;
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, token);
                throw new Exception("UNAUTHORIZED", ex);
            }

        }


        public string ToDec(string inputString)
        {
            try
            {
                if (!string.IsNullOrEmpty(inputString))
                {
                    byte[] cipher = Convert.FromHexString(inputString);
                    using (MemoryStream ms = new MemoryStream(cipher))
                    {
                        using (CryptoStream cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                        {
                            using (StreamReader sr = new StreamReader(cs))
                            {
                                decryptedData = sr.ReadToEnd();
                            }
                        }
                    }
                    return decryptedData;
                }
                else
                    return inputString;
            }
            catch (Exception ex)
            {
                LogService.AddLogForDec(ex, token, inputString);
                throw new Exception("UNAUTHORIZED", ex);
            }
        }

        /// <summary>
        /// Method <c>DecFromBase64</c> Decrypts the given Base64EncodedString string and retuns as string.
        /// (<paramref name="inputString"/>).
        /// </summary>
        /// <param name="inputString">
        /// Encrypted Text as Base64EncodedString
        /// </param>
        public string DecFromBase64(string inputString)
        {
            try
            {
                if (!string.IsNullOrEmpty(inputString))
                {
                    byte[] cipher = Convert.FromBase64String(inputString);
                    MemoryStream ms = new MemoryStream(cipher);
                    CryptoStream cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read);
                    using (StreamReader sr = new StreamReader(cs))
                    {
                        decryptedData = sr.ReadToEnd();
                    }
                    return decryptedData;
                }
                else
                    return inputString;
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, token);
                throw new Exception("UNAUTHORIZED", ex);
            }
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    if (aes != null)
                    {
                        aes.Dispose();
                    }
                }
                disposedValue = true;
            }
        }

        public void Dispose()
        {
            // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }

        public static string getEncryptKey(string token)
        {
            if (!string.IsNullOrEmpty(token))
            {
                return StaticValues.tokenList.FirstOrDefault(x => x.Key == token).Value;
            }
            else
                throw new ArgumentException("Token cannot be empty or null.");
        }
        public static (string browserPublicKey, string apiPrivateKey) getPIIKeys(string token)
        {
            if (!string.IsNullOrEmpty(token))
            {
                return (StaticValues.browserPublicKey.FirstOrDefault(x => x.Key == token).Value, StaticValues.apiPrivateKey.FirstOrDefault(x => x.Key == token).Value);
            }
            else
                throw new ArgumentException("Token cannot be empty or null.");
        }
    }
}

