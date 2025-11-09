/*------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Nishanthi D                         18-Feb-2025                       Initial

Usman S                             29-Apr-2025                       Implement Appsettings Encryption.
------------------------------------------------------------------------------------------------------------------------------------------------------*/

using API_KONGiQADMIN.JWT;
using API_KONGiQADMIN.Services;
using BAL_KONGiQADMIN.Services;
using DAL_KONGiQADMIN.AES_Services;
using DAL_KONGiQADMIN.Helpers;
using DAL_KONGiQADMIN.Models;
using DAL_KONGiQADMIN.OracleConnectionServices;
using DAL_KONGiQADMIN.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Oracle.ManagedDataAccess.Client;
using System.Collections.ObjectModel;
using System.Data;
using System.Security.Claims;

namespace API_KONGiQADMIN.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {        
        private readonly IJWTRepository _jwtRepository;
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _webHostEnvironment;


        private IHttpContextAccessor _httpContextAccessor { get; set; }

        public LoginController(IJWTRepository jwtRepository,
            IConfiguration configuration,
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment webHostEnvironment)
        {
            this._jwtRepository = jwtRepository;
            this._configuration = configuration;
            this._httpContextAccessor = httpContextAccessor;
            this._webHostEnvironment = webHostEnvironment;
        }

        public string OurUrl
        {
            get
            {
                return _configuration["Url"];
            }
        }
        [AllowAnonymous]
        [HttpPost("GetToken")]
        public IActionResult GetToken()
        {
            try
            {
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri(OurUrl);
                string token = client.GetStringAsync("challenge-token").Result;
                return Ok(token);
            }
            catch
            {
                return NotFound("Unable to Access Promon Server");
            }
        }

        //[AllowAnonymous]
        //[HttpGet("VerifyToken")]
        //public string Verify(string token)
        //{

        //    HttpClient client = new HttpClient();
        //    client.BaseAddress = new Uri(OurUrl);

        //    client.DefaultRequestHeaders.Add("responseToken", token);

        //    var msg = client.GetStringAsync("verify-token").Result;



        //    return msg;

        //}

        [AllowAnonymous]
        [HttpPost("Login")]
        public IActionResult Login(DtoLoginInModel dtoLoginInModel)
        {
            LoginService loginService = new LoginService(_httpContextAccessor, _configuration, _webHostEnvironment);
            DtoLoginResponseModel dtoLoginResponseModel = loginService.CheckLoginForTFA(dtoLoginInModel);
            string? portSessionID = dtoLoginResponseModel.PortSessionID;
            try
            {
                DtoLoginOutModel dtoLoginOutModel = new DtoLoginOutModel();
                PIIBrowKeyInModel pIIBrowKeyInModel = new PIIBrowKeyInModel();
                pIIBrowKeyInModel.BrowPubKey = dtoLoginInModel.BrowPubKey;
                dtoLoginOutModel.Message = dtoLoginResponseModel.Message;
                dtoLoginOutModel.PortSessionID = dtoLoginResponseModel.PortSessionID;
                dtoLoginOutModel.TFAInfoFound = dtoLoginResponseModel.TFAInfoFound;
                dtoLoginOutModel.IPAddress = dtoLoginResponseModel.IPAddress;
                if (dtoLoginOutModel.Message == "SUCCESS")
                {
                    using (AESEncrypt aesEncrypt = new AESEncrypt(dtoLoginResponseModel.EncryptKey, "Token"))
                    {
                        dtoLoginOutModel.PortSessionID = aesEncrypt.ToEnc(dtoLoginOutModel.PortSessionID);
                    }
                    //Generate Token
                    var token = _jwtRepository.GenerateToken(dtoLoginOutModel.PortSessionID, dtoLoginResponseModel.EncryptKey);
                    if (token == null)
                    {
                        return BadRequest();  // returns 400
                    }

                    string message = LogService.ManageTokenDetails(token, portSessionID, "ISSUE");
                    if (message != "SUCCESS")
                    {
                        LogService.AddLogs("Login", "Login", BusinessConstants.applicationName, "Problem in insert the Token details in Token_Details table.", token);
                    }
                    dtoLoginOutModel.Token = token;
                    StaticValues.tokenList.Add(dtoLoginOutModel.Token, dtoLoginResponseModel.EncryptKey);
                    pIIBrowKeyInModel.Token = token;
                    using (AESEncrypt aesEncrypt = new AESEncrypt(dtoLoginResponseModel.EncryptKey, token))
                    {
                        pIIBrowKeyInModel.PortSessionID = aesEncrypt.ToEnc(dtoLoginOutModel.PortSessionID);
                    }
                    string pvtkey = Environment.GetEnvironmentVariable("PIIEncPvtKey");
                    Tuple<string, PIIAPIKeyOutModel> piiKeyOutModel = PIIAPIKeyGen.PiiApiKeyGen(pIIBrowKeyInModel, pvtkey);
                    dtoLoginOutModel.ApiPubKey = piiKeyOutModel.Item2.ApiPubKey;
                    return Ok(dtoLoginOutModel);
                }
                return Ok(dtoLoginOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLogForLogin(ex, portSessionID);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500             
            }
        }

        [AllowAnonymous]
        [HttpPost("RefreshToken")]
        public IActionResult RefreshToken(DtoRefreshTokenInModel refreshTokenInputModel)
        {
            try
            {
                lock (StaticValues.TokenLock)
                {
                    // Check if a new token has already been generated for the given token within the last 30 seconds
                    if (StaticValues.TokenCache.TryGetValue(refreshTokenInputModel.Token, out var cachedTokenInfo))
                    {
                        var (cachedTime, cachedToken) = cachedTokenInfo;
                        if ((DateTime.UtcNow - cachedTime).TotalSeconds < 30)
                        {
                            return Ok(cachedToken);
                        }
                    }
                    if (!StaticValues.tokenList.Any(s => s.Key == refreshTokenInputModel.Token))
                    {
                        return Unauthorized();  // returns 401
                    }

                    //Verify the Token is Valid
                    bool isValidToken = _jwtRepository.VerifyValidToken(refreshTokenInputModel.Token);
                    if (isValidToken)
                    {
                        return Ok(refreshTokenInputModel.Token);  // returns 200
                    }

                    //Verify the Token is expired and it expied within 15mins
                    bool isTokenExpired = _jwtRepository.VerifyExpiredToken(refreshTokenInputModel.Token);
                    if (!isTokenExpired)
                    {
                        return Unauthorized("TokenExpired");  // returns 401
                    }

                    // Get Browser Details
                    string? browserDetailsFromReq = Request.Headers["User-Agent"].FirstOrDefault();
                    string? deviceTokenFromReq = Request.Headers["DeviceToken"].FirstOrDefault();
                    string? deviceTypeFromReq = Request.Headers["DeviceType"].FirstOrDefault();
                    string? sessionIDFromReq = _httpContextAccessor?.HttpContext?.Request.Headers["DeviceToken"].FirstOrDefault();
                    string encryptKey = StaticValues.tokenList.FirstOrDefault(x => x.Key == refreshTokenInputModel.Token).Value;
                    string browserPublicKey = StaticValues.browserPublicKey.FirstOrDefault(x => x.Key == refreshTokenInputModel.Token).Value;
                    string apiPrivatetKey = StaticValues.apiPrivateKey.FirstOrDefault(x => x.Key == refreshTokenInputModel.Token).Value;
                    string portSessionIDFromReq = "";
                    using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, refreshTokenInputModel.Token))
                    {
                        portSessionIDFromReq = aesEncrypt.ToDec(refreshTokenInputModel.PortSessionID);
                    }
                    // Get Claims from Expired Token
                    var principal = _jwtRepository.GetPrincipalFromExpiredToken(refreshTokenInputModel.Token, portSessionIDFromReq);
                    var identity = principal.Identity as ClaimsIdentity;

                    var claimEncryptedPortSessionID = identity?.Claims.Where(c => c.Type == "Info1")
                           .Select(c => c.Value).SingleOrDefault();

                    var claimEncryptedBrowserDetails = identity?.Claims.Where(c => c.Type == "Info2")
                          .Select(c => c.Value).SingleOrDefault();

                    var claimEncryptedDeviceToken = identity?.Claims.Where(c => c.Type == "Info3")
                          .Select(c => c.Value).SingleOrDefault();

                    var claimEncryptedSessionID = identity?.Claims.Where(c => c.Type == "Info4")
                          .Select(c => c.Value).SingleOrDefault();

                    string browserDetailsInToken = "";
                    string portSessionIDInToken = "";
                    string deviceTokenInToken = "";
                    string sessionIDInToken = "";

                    using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, refreshTokenInputModel.Token))
                    {
                        browserDetailsInToken = aesEncrypt.ToDec(claimEncryptedBrowserDetails.ToString());
                        portSessionIDInToken = aesEncrypt.ToDec(claimEncryptedPortSessionID.ToString());
                        deviceTokenInToken = aesEncrypt.ToDec(claimEncryptedDeviceToken.ToString());
                        sessionIDInToken = aesEncrypt.ToDec(claimEncryptedSessionID.ToString());
                    }

                    if (!string.Equals(portSessionIDFromReq, portSessionIDInToken) || !string.Equals(browserDetailsFromReq, browserDetailsInToken) || !string.Equals(deviceTokenFromReq, deviceTokenInToken) || !string.Equals(sessionIDFromReq, sessionIDInToken))
                    {
                        return Unauthorized();  // returns 401
                    }

                    // Verify Port SessionId is active
                    string isValidSession = "";
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        oracleDB.oraCmd = new OracleCommand(Procedures.VAL_REFRESH_TOKEN, oracleDB.oraCon);
                        oracleDB.oraCmd.BindByName = true;
                        oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                        oracleDB.oraCmd.Parameters.Add("P_PORT_SESSION_ID", OracleDbType.Int64).Value = Convert.ToInt64(portSessionIDFromReq);
                        oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = refreshTokenInputModel.Token;
                        oracleDB.oraCmd.Parameters.Add("retVal", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.ReturnValue;
                        oracleDB.oraCmd.CommandTimeout = 0;
                        oracleDB.oraCmd.ExecuteNonQuery();
                        isValidSession = oracleDB.oraCmd.Parameters["retVal"].Value.ToString();
                    }

                    if (isValidSession != "VALID")
                    {
                        return Unauthorized();
                    }

                    // Generate New Token
                    string token = _jwtRepository.GenerateToken(claimEncryptedPortSessionID, encryptKey);
                    if (token == null && token == "")
                    {
                        return Unauthorized();  // returns 401
                    }

                    string message = LogService.ManageTokenDetails(token, portSessionIDFromReq, "REFRESH");
                    if (message != "SUCCESS")
                    {
                        LogService.AddLogs("RefreshToken", "Login", BusinessConstants.applicationName, "Problem in insert the Token details in Token_Details table.", token);
                    }

                    StaticValues.tokenList.Remove(refreshTokenInputModel.Token);
                    StaticValues.TokenCache[refreshTokenInputModel.Token] = (DateTime.UtcNow, token);
                    StaticValues.tokenList.Add(token, encryptKey);
                    if (!string.IsNullOrEmpty(browserPublicKey))
                    {
                        StaticValues.browserPublicKey.Remove(refreshTokenInputModel.Token);
                        StaticValues.browserPublicKey.Add(token, browserPublicKey);
                    }
                    if (!string.IsNullOrEmpty(apiPrivatetKey))
                    {
                        StaticValues.apiPrivateKey.Remove(refreshTokenInputModel.Token);
                        StaticValues.apiPrivateKey.Add(token, apiPrivatetKey);
                    }
                    return Ok(token);
                }
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, refreshTokenInputModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500             
            }
        }

        [HttpPost("Logout")]
        public IActionResult Logout(DtoLogoutInModel dtoLogoutInModel)
        {
            try
            {
                string encryptKey = StaticValues.tokenList.FirstOrDefault(x => x.Key == dtoLogoutInModel.Token).Value;
                string portSessionIDFromReq = "";
                using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoLogoutInModel.Token))
                {
                    portSessionIDFromReq = aesEncrypt.ToDec(dtoLogoutInModel.PortSessionID);
                }
                string logoutResult = "";
                using (OracleDB oracleDB = new OracleDB())
                {
                    oracleDB.oraCmd = new OracleCommand(Procedures.VALIDATE_LOGOUT_APP, oracleDB.oraCon);
                    oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                    oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoLogoutInModel.Token;
                    oracleDB.oraCmd.Parameters.Add("P_LOGOUT_REASON", OracleDbType.Varchar2).Value = "";
                    oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    oracleDB.oraCmd.CommandTimeout = 0;
                    oracleDB.oraCmd.ExecuteNonQuery();
                    logoutResult = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                }

                if (logoutResult == "SUCCESS")
                {
                    string message = LogService.ManageTokenDetails(dtoLogoutInModel.Token, portSessionIDFromReq, "LOGOUT");
                    if (message != "SUCCESS")
                    {
                        LogService.AddLogs("Logout", "Login", BusinessConstants.applicationName, "Problem in update the token in Token_Details table.", dtoLogoutInModel.Token);
                    }

                    StaticValues.tokenList.Remove(dtoLogoutInModel.Token);
                    StaticValues.browserPublicKey.Remove(dtoLogoutInModel.Token);
                    StaticValues.apiPrivateKey.Remove(dtoLogoutInModel.Token);

                    string urlPath = "/api/Login/logout";
                    string request = JsonConvert.SerializeObject(dtoLogoutInModel);
                    var results = LogService.AddActivityLog(urlPath, request, portSessionIDFromReq, dtoLogoutInModel.Token, 200, "");
                    return Content("Logout Succeed");  // returns 200
                }
                return BadRequest("Logout Failed");  // returns 400
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoLogoutInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500             
            }
        }

        [AllowAnonymous]
        [HttpPost("AppData")]
        public Tuple<string, IEnumerable<DtoAppDataOutModel>> AppData()
        {
            try
            {
                string? sessionSource = _httpContextAccessor?.HttpContext?.Request.Headers["SourceAppName"].FirstOrDefault();

                string Result = "";
                ICollection<DtoAppDataOutModel> dtoAppDataOutModel = new Collection<DtoAppDataOutModel>();
                using (OracleDB oracleDB = new OracleDB())
                {
                    oracleDB.oraCmd = new OracleCommand(Procedures.GET_APP_DATA, oracleDB.oraCon);
                    oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                    oracleDB.oraCmd.Parameters.Add("P_SOURCE_APP_NAME", OracleDbType.Varchar2).Value = sessionSource;
                    oracleDB.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    oracleDB.oraCmd.CommandTimeout = 0;
                    oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                    oracleDB.oraAdp.Fill(oracleDB.dt);
                    Result = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();

                    if (Result == "SUCCESS")
                    {
                        if (oracleDB.dt.Rows.Count > 0)
                        {
                            dtoAppDataOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                  select new DtoAppDataOutModel()
                                                  {
                                                      AppName = dr["app_name"].ToString(),
                                                      AppData = dr["app_data"].ToString(),
                                                  }).ToList();
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoAppDataOutModel>>(Result, dtoAppDataOutModel);
            }
            catch (Exception ex)
            {
                return null;

            }
        }
        [AllowAnonymous]
        [HttpPost("GetSystemAvailabilityMessage")]
        public IActionResult GetSystemAvailabilityMessage()
        {
            try
            {
                LoginService loginService = new LoginService(_httpContextAccessor, _configuration, _webHostEnvironment);
                DtoGetSystemAvailabilityOutModel dtoGetSystemAvailabilityOutModel = loginService.SystemAvailabilityMessage();

                if (dtoGetSystemAvailabilityOutModel == null)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, "Error in GetSystemAvailabilityMessage ");
                }
                return Ok(dtoGetSystemAvailabilityOutModel);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }
    }
}