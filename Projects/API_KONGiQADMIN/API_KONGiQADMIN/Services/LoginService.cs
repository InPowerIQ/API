/*------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Nishanthi D                         18-Feb-2025                       Initial

Usman S                             29-Apr-2025                       Implement Appsettings Encryption.
------------------------------------------------------------------------------------------------------------------------------------------------------*/

using API_KONGiQADMIN.Resources;
using DAL_KONGiQADMIN.Helpers;
using DAL_KONGiQADMIN.Extension;
using DAL_KONGiQADMIN.Models;
using DAL_KONGiQADMIN.OracleConnectionServices;
using DAL_KONGiQADMIN.PII_Services;
using Oracle.ManagedDataAccess.Client;
using System.Security.Cryptography;
using System.Text;
using DAL_KONGiQADMIN.Helpers;
using API_KONGiQADMIN.Services;

namespace API_KONGiQADMIN.Services
{
    public class LoginService
    {
        private IHttpContextAccessor _httpContextAccessor { get; set; }
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public LoginService(
        IHttpContextAccessor httpContextAccessor,
        IConfiguration configuration,
        IWebHostEnvironment webHostEnvironment)
        {
            this._httpContextAccessor = httpContextAccessor;
            this._configuration = configuration;
            this._webHostEnvironment = webHostEnvironment;
        }

        OracleParameter errmsg = new OracleParameter(),
                loggedinsamebrowser = new OracleParameter(),
                sessionid = new OracleParameter(),
                encryptKey = new OracleParameter(),
                tfaInfoFound = new OracleParameter();

        public DtoLoginResponseModel CheckLoginForTFA(DtoLoginInModel model)
        {
            GetClientIP getClientIP = new GetClientIP(_httpContextAccessor);
            string? referer = _httpContextAccessor?.HttpContext?.Request.Headers["Referer"].FirstOrDefault();
            string? deviceModel = _httpContextAccessor?.HttpContext?.Request.Headers["DeviceModel"].FirstOrDefault();
            string? appName = _httpContextAccessor?.HttpContext?.Request.Headers["SourceAppName"].FirstOrDefault();
            string? deviceName = _httpContextAccessor?.HttpContext?.Request.Headers["DeviceName"].FirstOrDefault();
            string? versionNumber = _httpContextAccessor?.HttpContext?.Request.Headers["AppVersion"].FirstOrDefault();
            string? deviceOS = _httpContextAccessor?.HttpContext?.Request.Headers["DeviceOS"].FirstOrDefault();
            string? ipAddress = getClientIP.GetClientIpAddress();
            string? userAgent = _httpContextAccessor?.HttpContext?.Request.Headers["User-Agent"].FirstOrDefault();
            string? deviceToken = _httpContextAccessor?.HttpContext?.Request.Headers["DeviceToken"].FirstOrDefault();
            string? notificationFlag = _httpContextAccessor?.HttpContext?.Request.Headers["NotificationFlag"].FirstOrDefault();
            string? deviceType = _httpContextAccessor?.HttpContext?.Request.Headers["DeviceType"].FirstOrDefault();
            string? uniqueReqID = _httpContextAccessor?.HttpContext?.Request.Headers["UniqueReqID"].FirstOrDefault();
            try
            {
                

                var haskeyResult = GenerateHashKey(userAgent);
                if (!haskeyResult.Result.ToString().Contains("Error|"))
                {
                    using (OracleConnection con = new OracleConnection(OracleDB.OracleConnection))
                    {
                        con.Open();
                        using (OracleCommand cmd = new OracleCommand(Procedures.MOBILE_VAL_LOGIN, con))
                        {
                            cmd.CommandType = System.Data.CommandType.StoredProcedure;
                            cmd.BindByName = true;


                            cmd.Parameters.Add("P_DEVICE_MODEL", OracleDbType.Varchar2, 255).Value = deviceModel;
                            cmd.Parameters.Add("P_APP_NAME", OracleDbType.Varchar2, 255).Value = appName;
                            cmd.Parameters.Add("P_DEVICE_NAME", OracleDbType.Varchar2, 255).Value = deviceName;
                            cmd.Parameters.Add("P_VERSION_NUMBER", OracleDbType.Varchar2, 255).Value = versionNumber;
                            cmd.Parameters.Add("P_DEVICE_OS", OracleDbType.Varchar2, 255).Value = deviceOS;
                            cmd.Parameters.Add("P_USERNAME", OracleDbType.Varchar2, 45).Value = model.Username.ToString().ToUpper().Trim().ToHTMLEncoded();
                            using (PIIDecryption pII = new PIIDecryption(Environment.GetEnvironmentVariable("PWDPvtKey"), model.Username.ToString()))
                            {
                                cmd.Parameters.Add("P_PASSWORD", OracleDbType.Varchar2, 45).Value = pII.ToPIIDec(model.Password.ToString().Trim()).ToHTMLEncoded();
                            }

                            cmd.Parameters.Add("P_IP_ADDRESS", OracleDbType.Varchar2, 45).Value = ipAddress.ToString().ToHTMLEncoded();
                            cmd.Parameters.Add("P_BROWSER_ID", OracleDbType.Varchar2, 255).Value = deviceToken;
                            cmd.Parameters.Add("P_MBL_DEVICE_TOKEN", OracleDbType.Varchar2, 255).Value = deviceToken;
                            cmd.Parameters.Add("P_DEVICE_TYPE", OracleDbType.Varchar2, 80).Value = deviceType;
                            cmd.Parameters.Add("P_NOTIFICATION_FLAG", OracleDbType.Varchar2, 80).Value = notificationFlag;
                            cmd.Parameters.Add("P_USER_AGENT", OracleDbType.Varchar2, 80).Value = userAgent;
                            cmd.Parameters.Add("P_CALLING_URL", OracleDbType.Varchar2, 80).Value = referer;

                            sessionid = new OracleParameter("P_PORT_SESSION_ID", OracleDbType.Char, 50);
                            sessionid.Direction = System.Data.ParameterDirection.Output;
                            errmsg = new OracleParameter("P_MESSAGE", OracleDbType.Char, 250);
                            errmsg.Direction = System.Data.ParameterDirection.Output;
                            encryptKey = new OracleParameter("P_ENCRYPT_KEY", OracleDbType.Char, 500);
                            encryptKey.Direction = System.Data.ParameterDirection.Output;
                            tfaInfoFound = new OracleParameter("P_TFA_INFO_FOUND", OracleDbType.Char, 1);
                            tfaInfoFound.Direction = System.Data.ParameterDirection.Output;

                            OracleDataAdapter da = new OracleDataAdapter(cmd);
                            cmd.Parameters.Add(errmsg);
                            cmd.Parameters.Add(sessionid);
                            cmd.Parameters.Add(encryptKey);
                            cmd.Parameters.Add(tfaInfoFound);

                            cmd.ExecuteNonQuery();

                            errmsg.Value = errmsg.Value.ToString().Trim();
                            sessionid.Value = sessionid.Value.ToString().Trim();
                            encryptKey.Value = encryptKey.Value.ToString().Trim();
                            tfaInfoFound.Value = tfaInfoFound.Value.ToString().Trim();

                            da.Dispose();
                        }
                        con.Close();
                    }

                    DtoLoginResponseModel dtoLoginSessionOutModel = new DtoLoginResponseModel();
                    if (errmsg.Value.ToString() == "INVALID_LOGIN_TYPE")
                        dtoLoginSessionOutModel.Message = Messages.InvalidUserIDPwd;
                    else if (errmsg.Value.ToString() == "NEED_PARENT_APPROVAL")
                        dtoLoginSessionOutModel.Message = Messages.UIDLock;
                    else if (errmsg.Value.ToString() == "INVALID_USER_NAME")
                        dtoLoginSessionOutModel.Message = Messages.InvalidUserIDPwd;
                    else if (errmsg.Value.ToString() == "INVALID_PASSWORD")
                        dtoLoginSessionOutModel.Message = Messages.InvalidUserIDPwd;
                    else if (errmsg.Value.ToString() == "INVALID_ROLE")
                        dtoLoginSessionOutModel.Message = Messages.InvalidUserIDPwd;
                    else if (errmsg.Value.ToString() == "LOCKED")
                        dtoLoginSessionOutModel.Message = Messages.UIDLock;
                    else if (errmsg.Value.ToString() == "INACTIVE")
                        dtoLoginSessionOutModel.Message = Messages.UIDLock;
                    else if (errmsg.Value.ToString() == "DIFF_USER_ALREADY_LOGGED_IN")
                        dtoLoginSessionOutModel.Message = "There is a session already running for different user.";
                    else if (errmsg.Value.ToString() == "DIFF_BROWSER_ID")
                        dtoLoginSessionOutModel.Message = "There is a session already running for same user.";
                    else if (errmsg.Value.ToString() == "LOGGED_IN_CORE_WEBSITE")
                        dtoLoginSessionOutModel.Message = "There is a session already running for different website.";
                    else if (errmsg.Value.ToString() == "INVALID_LOGIN")
                        dtoLoginSessionOutModel.Message = "Invalid User ID / Password.";
                    else if (errmsg.Value.ToString() == "SUCCESS" || errmsg.Value.ToString() == "CHANGE_SECURE_PASSWORD")
                        dtoLoginSessionOutModel.Message = errmsg.Value.ToString();
                    else
                        dtoLoginSessionOutModel.Message = "Problem in Login.  Please contact Administrator.";
                    dtoLoginSessionOutModel.PortSessionID = sessionid.Value.ToString();
                    dtoLoginSessionOutModel.EncryptKey = encryptKey.Value.ToString();
                    dtoLoginSessionOutModel.TFAInfoFound = tfaInfoFound.Value.ToString();
                    dtoLoginSessionOutModel.IPAddress = ipAddress;
                    if (errmsg.Value.ToString() != "SUCCESS")
                    {
                        ErrorLogHandler.LogErrorForLogin(model.Username, model.BrowPubKey, "LoginService", "CheckLoginForTFA", errmsg.Value.ToString()
                        , ipAddress, userAgent, referer, appName, versionNumber, deviceToken, deviceName, deviceModel, deviceType, deviceOS);
                    }
                    return dtoLoginSessionOutModel;
                }
                else
                {
                    DtoLoginResponseModel sessionUser = new DtoLoginResponseModel();
                    sessionUser.Message = haskeyResult.ToString();
                    return sessionUser;
                }
            }
            catch (Exception ex)
            {
                ErrorLogHandler.LogErrorForLoginException(ex, model.Username, model.BrowPubKey, ipAddress, userAgent
                    , referer, appName, versionNumber, deviceName, deviceToken, deviceModel, deviceType, deviceOS);
                DtoLoginResponseModel sessionUser = new DtoLoginResponseModel();
                sessionUser.Message = "Problem in Login. Please contact Administrator.";
                return sessionUser;
            }
        }

        private Task<string> GenerateHashKey(string userAgentInfo)
        {
            try
            {
                SHA256 sha256 = SHA256.Create();
                byte[] hashdata = sha256.ComputeHash(Encoding.UTF8.GetBytes(userAgentInfo));
                return Task.FromResult(Convert.ToBase64String(hashdata));
            }
            catch (Exception ex)
            {
                return Task.FromResult("Error|Problem in Creating Session. Please contact Administrator.");
            }
        }

        public DtoGetSystemAvailabilityOutModel SystemAvailabilityMessage()
        {
            try
            {
                DtoGetSystemAvailabilityOutModel dtoGetSystemAvailabilityOutModel = new DtoGetSystemAvailabilityOutModel();
                var filePath = Path.Combine(_webHostEnvironment.WebRootPath, "BusinessConstants/SystemAvailabilityMessage.txt");
                if (File.Exists(filePath))
                {
                    string fileContent = string.Empty;
                    fileContent = File.ReadAllText(filePath);
                    if (!string.IsNullOrWhiteSpace(fileContent))
                    {
                        dtoGetSystemAvailabilityOutModel.Message = fileContent;
                    }
                    else
                    {
                        dtoGetSystemAvailabilityOutModel.Message = "";
                    }
                }

                return dtoGetSystemAvailabilityOutModel;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
