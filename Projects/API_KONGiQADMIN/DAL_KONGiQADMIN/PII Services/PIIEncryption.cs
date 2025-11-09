/*--------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                            What
----------------------------------------------------------------------------------------------------------------------------------------------------------
Nishanthi D                           18-Feb-2025                       Initial
--------------------------------------------------------------------------------------------------------------------------------------------------------*/


using DAL_KONGiQADMIN.Helpers;
using System.Security.Cryptography;
using System.Text;

namespace DAL_KONGiQADMIN.PII_Services
{
    public class PIIEncryption : IDisposable
    {
        Aes aes;
        ICryptoTransform encryptor;
        byte[]? encryptedData;
        string token;
        private bool disposedValue;

        public PIIEncryption(string public_key, string Token)
        {
            if (!string.IsNullOrEmpty(public_key) && (!string.IsNullOrEmpty(Token)))
            {
                token = Token;
                aes = Aes.Create();
                aes.Key = Encoding.UTF8.GetBytes(public_key);
                string IV = public_key.Substring(0, 16);
                byte[] iv = Encoding.UTF8.GetBytes(IV);
                aes.IV = iv;
                encryptor = aes.CreateEncryptor();
            }
            else
                throw new ArgumentException("Browser public key Or Token cannot be empty or null.");
        }
        public string ToPIIEnc(string inputString)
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
