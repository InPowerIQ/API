using DAL_KONGiQADMIN.AES_Services;
using DAL_KONGiQADMIN.Helpers;
using DAL_KONGiQADMIN.OracleConnectionServices;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using System.Security.Claims;

namespace API_KONGiQADMIN.Services
{
    public static class HttpContextExtentions
    {
        public static bool TokenVerification(HttpContext context, string portSessionID, string token)
        {
            try
            {
                return true;
                string? browserDetailsFromReq = context.Request.Headers["User-Agent"].FirstOrDefault();
                string? deviceTokenFromReq = context.Request.Headers["DeviceToken"].FirstOrDefault();
                string? sessionIDFromReq = context.Request.Headers["DeviceToken"].FirstOrDefault();               
                string tokenFromReq = context.Request.Headers.Authorization.ToString().Split(' ')[1];
                if (string.Equals(token, tokenFromReq))
                {
                    if (StaticValues.tokenList.Any(s => s.Key == tokenFromReq))
                    {
                        string encryptKey = StaticValues.tokenList.FirstOrDefault(x => x.Key == tokenFromReq).Value;

                        var identity = context.User.Identity as ClaimsIdentity;

                        var claimEncryptedPortSessionID = identity.Claims.Where(c => c.Type == "Info1")
                              .Select(c => c.Value).SingleOrDefault();

                        var claimEncryptedBrowserDetails = identity.Claims.Where(c => c.Type == "Info2")
                              .Select(c => c.Value).SingleOrDefault();

                        var claimEncryptedDeviceToken = identity?.Claims.Where(c => c.Type == "Info3")
                              .Select(c => c.Value).SingleOrDefault();

                        var claimEncryptedSessionID = identity?.Claims.Where(c => c.Type == "Info4")
                              .Select(c => c.Value).SingleOrDefault();

                        string portSessionIDFromReq = "";
                        string portSessionIDInToken = "";
                        string browserDetailsInToken = "";
                        string deviceTokenInToken = "";
                        string sessionIDInToken = "";

                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, tokenFromReq))
                        {
                            portSessionIDFromReq = aesEncrypt.ToDec(portSessionID);
                            portSessionIDInToken = aesEncrypt.ToDec(claimEncryptedPortSessionID.ToString());
                            browserDetailsInToken = aesEncrypt.ToDec(claimEncryptedBrowserDetails.ToString());
                            deviceTokenInToken = aesEncrypt.ToDec(claimEncryptedDeviceToken.ToString());
                            sessionIDInToken = aesEncrypt.ToDec(claimEncryptedSessionID.ToString());
                        }
                        //Verify PortSessionId , BrowserDetails , DeviceToken , SessionID
                        if (string.Equals(portSessionIDFromReq, portSessionIDInToken) && string.Equals(browserDetailsFromReq, browserDetailsInToken) && string.Equals(deviceTokenFromReq, deviceTokenInToken) && string.Equals(sessionIDFromReq, sessionIDInToken))
                        {
                            // Verify Port SessionId is active
                            string isValidSession = "";
                            using (OracleDB oracleDB = new OracleDB())
                            {
                                oracleDB.oraCmd = new OracleCommand(Procedures.VAL_TOKEN_STATUS_APP, oracleDB.oraCon);
                                oracleDB.oraCmd.BindByName = true;
                                oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                                oracleDB.oraCmd.Parameters.Add("P_PORT_SESSION_ID", OracleDbType.Int64).Value = Convert.ToInt64(portSessionIDFromReq);
                                oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = tokenFromReq;
                                oracleDB.oraCmd.Parameters.Add("retVal", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.ReturnValue;
                                oracleDB.oraCmd.CommandTimeout = 0;
                                oracleDB.oraCmd.ExecuteNonQuery();
                                isValidSession = oracleDB.oraCmd.Parameters["retVal"].Value.ToString();
                            }
                            if (isValidSession == "VALID")
                            {
                                return true;
                            }
                        }
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, token);
                return false;
            }
        }
    }
}

