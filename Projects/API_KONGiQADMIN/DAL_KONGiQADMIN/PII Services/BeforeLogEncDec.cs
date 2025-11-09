/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Nishanthi D                           18-Feb-2025                       Initial
          
------------------------------------------------------------------------------------------------------------------------------------------------------*/


using DAL_KONGiQADMIN.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace DAL_KONGiQADMIN.PII_Services
{
    public class BeforeLogEncDec : IDisposable
    {
        Aes aes = null;
        ICryptoTransform encryptor = null;
        ICryptoTransform decryptor = null;
        byte[]? encryptedData;
        string? decryptedData;
        string token = null;
        private bool disposedValue;
        public static string? ConnectionString { get; set; }

        public BeforeLogEncDec(string pIIEncLoginCredKey)
        {
            if (!string.IsNullOrEmpty(pIIEncLoginCredKey) )
            {

                aes = Aes.Create();
                aes.Key = Encoding.UTF8.GetBytes(pIIEncLoginCredKey);
                string IV = pIIEncLoginCredKey.Substring(0, 16);
                byte[] iv = Encoding.UTF8.GetBytes(IV);
                aes.IV = iv;
                decryptor = aes.CreateDecryptor();
                encryptor = aes.CreateEncryptor();
            }
        }


        public string ToEncrypt(string inputString)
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
                    return Convert.ToBase64String(encryptedData);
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

        public string ToDecrypt(string inputString)
        {
            try
            {
                if (!string.IsNullOrEmpty(inputString))
                {
                    byte[] cipher = Convert.FromBase64String(inputString);
                    using (MemoryStream ms = new MemoryStream(cipher))
                    {
                        using (CryptoStream cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                        {
                            using (StreamReader sr = new StreamReader(cs))
                            {
                                decryptedData = sr.ReadToEnd();
                            }
                        }
                        return decryptedData;
                    }
                }
                else
                    return inputString;
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, "Before Login decrypt");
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
    }
}
