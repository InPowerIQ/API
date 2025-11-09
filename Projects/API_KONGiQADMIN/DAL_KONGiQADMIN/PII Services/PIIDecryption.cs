/*--------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                            What
----------------------------------------------------------------------------------------------------------------------------------------------------------
Nishanthi D                         18-Feb-2025                       Initial
--------------------------------------------------------------------------------------------------------------------------------------------------------*/


using DAL_KONGiQADMIN.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace DAL_KONGiQADMIN.PII_Services
{
    public class PIIDecryption : IDisposable
    {
        RSA rsa = null;
        string token = null;
        string base64String = null;
        int paddingLength = 0;
        private bool disposedValue;

        public PIIDecryption(string private_key, string Token)
        {
            if (!string.IsNullOrEmpty(private_key) && (!string.IsNullOrEmpty(Token)))
            {
                token = Token;
                rsa = RSA.Create();
                rsa.FromXmlString(private_key);
            }
            else
                throw new ArgumentException("API private key Or Token cannot be empty or null.");
        }
        public string ToPIIDec(string inputString)
        {
            try
            {
                if (!string.IsNullOrEmpty(inputString))
                {
                    base64String = inputString.Replace('-', '+').Replace('_', '/');
                    paddingLength = base64String.Length % 4;
                    if (paddingLength > 0)
                    {
                        base64String += new string('=', 4 - paddingLength);
                    }
                    return System.Text.Encoding.ASCII.GetString(rsa.Decrypt(Convert.FromBase64String(base64String), RSAEncryptionPadding.Pkcs1));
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
            if (disposing)
            {
                if (rsa != null)
                {
                    rsa.Dispose();
                }
            }
            disposedValue = true;
        }
        public void Dispose()
        {
            // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }
}
