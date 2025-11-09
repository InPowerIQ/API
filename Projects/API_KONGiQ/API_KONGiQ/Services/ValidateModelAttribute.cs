/*------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Nishanthi D                         07-Feb-2025                       Initial
------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_KONGiQ.AES_Services;
using DAL_KONGiQ.Helpers;
using DAL_KONGiQ.OracleConnectionServices;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using System.Dynamic;
using API_KONGiQ.Services;
using DAL_KONGiQ.Helpers;
using Newtonsoft.Json.Linq;

namespace API_KONGiQ.Services
{
    public class ValidateModelAttribute : ActionFilterAttribute
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ValidateModelAttribute(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            context.HttpContext.Response.Headers["Cache-Control"] = "no-store";
            var uniqueReqID = context.HttpContext.Request.Headers["UniqueReqID"].FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(uniqueReqID))
            {
                var controller = context.RouteData.Values["controller"].ToString();
                var method = context.RouteData.Values["action"].ToString();
                var dictionary = context.ActionArguments;
                string portSessionID = "";
                string token = "";
                string request = "";
                foreach (var key in dictionary.Keys)
                {
                    var dictionaryKey = dictionary[key];
                    var dictionaryJsonObject = JsonConvert.SerializeObject(dictionaryKey);
                    if (method != "Login" && method != "RefreshToken")
                    {
                        var reqParam = JsonConvert.DeserializeObject<dynamic>(dictionaryJsonObject.ToString());
                        request = reqParam.ToString();
                        portSessionID = reqParam.PortSessionID;
                        token = reqParam.Token;
                    }
                    context.HttpContext.Items[uniqueReqID] = dictionaryJsonObject;
                }

                string[] annonymousMethod = { "Login", "RefreshToken" , "Logout", "Decrypt", "GetTFADeliveryDetails", "SendTFAAccessCode", "VerifyTFAAccessCode", "VerifyTFATrustDevice",
                                              "GetGroups", "GetGroupLogo", "CanUserAccessMenu", "SetGroup", "GetSessionValue", "GetSessionValueForEncrypt", "SetSessionValue",
                                              "SetSessionValueForDecrypt", "SetSessionValueList", "SetSessionValueForList" , "GetAllowUserNameChange","PiiApiKeyGen", "SendForgotUserIDPassword",
                                              "GetMyProviderService","GetMyProfile","GetMyHomeInfo","DownloadByteAttachment","GetMyContactChange","GetMyContactChangeRequest",
                                              "GetMyAddressChangeView","GetMyAppInfo","GetMyStateNew","GetMyAddressCounty","ManagePortUserNotiDevices", "GetMyMobileWidgetItems","GetMyLeaveBalance",
                                              "GetMyUnreadMsgCnt","GetMyUnreadInAppMsgCount","GetMyCompanyNews","GetMyUnreadInAppMsg", "ChangePassword", "GetUserName","UpdChangeUserID",
                                              "InsMobileErrorAfterLogin","InsMobileErrorBeforeLogin","GetEmpImage","MngAttachments","ForgotUserIDPassword", "GetValidateTFACode","ChangeMyPwd","GetVersionNumber","GetTrustedDevice","DeleteTrustedDevice","GetToken","AppData","GetSystemAvailabilityMessage","GetMyMsgTxns" };

                if (!annonymousMethod.Contains(method))
                {
                    string retVal = "";
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        oracleDB.oraCmd = new OracleCommand(Procedures.EE_CAN_ACC_APP_MENU, oracleDB.oraCon);
                        oracleDB.oraCmd.BindByName = true;
                        oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                        oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = token;
                        oracleDB.oraCmd.Parameters.Add("P_ACTION_NAME", OracleDbType.Varchar2).Value = method;
                        oracleDB.oraCmd.Parameters.Add("P_APPLICATION_NAME", OracleDbType.Varchar2).Value = BusinessConstants.applicationName;
                        oracleDB.oraCmd.Parameters.Add("P_CONTROLLER_NAME", OracleDbType.Varchar2).Value = controller;
                        oracleDB.oraCmd.Parameters.Add("retVal", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.ReturnValue;
                        oracleDB.oraCmd.CommandTimeout = 0;
                        oracleDB.oraCmd.ExecuteNonQuery();
                        retVal = oracleDB.oraCmd.Parameters["retVal"].Value.ToString();
                    }

                    if (retVal == "N")
                    {
                        string encryptKey = StaticValues.tokenList.FirstOrDefault(x => x.Key == token).Value;
                        string decryptedPortSessionID = "";
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, token))
                        {
                            decryptedPortSessionID = aesEncrypt.ToDec(portSessionID.ToString());
                        }
                        int statusCode = 401;
                        string urlPath = "/api/" + controller + "/" + method;
                        var message = LogService.AddActivityLog(urlPath, request, decryptedPortSessionID, token, statusCode, "");
                        context.Result = new ObjectResult("Access Denied")
                        {
                            StatusCode = 401
                        };
                        base.OnActionExecuting(context);
                        context.HttpContext.Items.Remove(uniqueReqID);
                    }
                }

                if (method != "Login" && method != "RefreshToken" && method != "Decrypt" && method != "SendEmail" && method != "SendForgotUserIDPassword" && method != "GetToken" && method != "GetVersionNumber" && method != "ForgotUserIDPassword" && method != "GetValidateTFACode" && method != "ChangeMyPwd" && method != "AppData" && method != "InsMobileErrorAfterLogin" && method != "InsMobileErrorBeforeLogin" && method != "GetSystemAvailabilityMessage")
                {
                    bool isValid = HttpContextExtentions.TokenVerification(context.HttpContext, portSessionID, token);
                    if (!isValid)
                    {
                        string encryptKey = StaticValues.tokenList.FirstOrDefault(x => x.Key == token).Value;
                        string decryptedPortSessionID = "";
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, token))
                        {
                            decryptedPortSessionID = aesEncrypt.ToDec(portSessionID.ToString());
                        }
                        int statusCode = 401;
                        string urlPath = "/api/" + controller + "/" + method;
                        var message = LogService.AddActivityLog(urlPath, request, decryptedPortSessionID, token, statusCode, "");
                        context.Result = new ObjectResult(message.Item2)
                        {
                            StatusCode = 401
                        };
                        base.OnActionExecuting(context);
                        context.HttpContext.Items.Remove(uniqueReqID);
                    }
                }
            }
            else
            {
                context.Result = new UnauthorizedResult();
            }
        }
        public override void OnActionExecuted(ActionExecutedContext context)
        {
            var uniqueReqID = context.HttpContext.Request.Headers["UniqueReqID"].FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(uniqueReqID))
            {
                if (!context.ModelState.IsValid)
                {
                    context.Result = new BadRequestObjectResult(context.ModelState);
                }
                base.OnActionExecuted(context);
                var controller = context.RouteData.Values["controller"].ToString();
                var method = context.RouteData.Values["action"].ToString();
                long statusCode = Convert.ToInt64((context.Result as IStatusCodeActionResult)?.StatusCode);
                string urlPath = "/api/" + controller + "/" + method;
                var dictionary = context.HttpContext.Items[uniqueReqID];
                dynamic reqParam = new ExpandoObject();
                string request = String.Empty;
                if (urlPath != "/api/Login/GetToken" && urlPath != "/api/Login/AppData" && urlPath != "/api/Login/GetSystemAvailabilityMessage")
                {
                    reqParam = JsonConvert.DeserializeObject<dynamic>(dictionary.ToString());
                    request = reqParam.ToString();
                    context.HttpContext.Items.Remove(uniqueReqID);
                }

                //For Login Call
                if (method == "Login")
                {
                    var result = context.Result as ObjectResult;
                    var value = result.Value;
                    var dicJsonObject = JsonConvert.SerializeObject(value);
                    var responseParams = JsonConvert.DeserializeObject<dynamic>(dicJsonObject.ToString());
                    string resMessage = responseParams.Message;
                    if (string.Equals(resMessage, "SUCCESS"))
                    {
                        string token = responseParams.Token;
                        string resPortalSessionID = responseParams.PortSessionID;
                        string encryptKey = StaticValues.tokenList.FirstOrDefault(x => x.Key == token).Value;
                        string decryptedPortSessionID = "";
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, token))
                        {
                            decryptedPortSessionID = aesEncrypt.ToDec(resPortalSessionID.ToString());
                        }
                        var message = LogService.AddActivityLog(urlPath, request, decryptedPortSessionID, token, statusCode, "");
                    }
                }

                // For Refresh token call
                else if (method == "RefreshToken")
                {
                    var result = context.Result as ObjectResult;
                    if (result != null)
                    {
                        if (string.Equals(result.Value.ToString(), "TokenExpired"))
                        {
                            string token = reqParam.Token;
                            string portSessionID = reqParam.PortSessionID;
                            string encryptKey = StaticValues.tokenList.FirstOrDefault(x => x.Key == token).Value;
                            string decryptedPortSessionID = "";
                            using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, token))
                            {
                                decryptedPortSessionID = aesEncrypt.ToDec(portSessionID.ToString());
                            }
                            var message = LogService.AddActivityLog(urlPath, request, decryptedPortSessionID, token, statusCode, "");
                        }
                        else
                        {
                            string token = result.Value.ToString();
                            string portSessionID = reqParam.PortSessionID;
                            string encryptKey = StaticValues.tokenList.FirstOrDefault(x => x.Key == token).Value;
                            string decryptedPortSessionID = "";
                            using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, token))
                            {
                                decryptedPortSessionID = aesEncrypt.ToDec(portSessionID.ToString());
                            }
                            var message = LogService.AddActivityLog(urlPath, request, decryptedPortSessionID, token, statusCode, "");
                        }
                    }
                    else
                    {
                        context.Result = new ObjectResult("")
                        {
                            StatusCode = 401
                        };
                    }
                }

                // For Logout call
                else if (method == "Logout" || method == "SendEmail" || method == "SendForgotUserIDPassword" || method == "ForgotUserIDPassword" || method == "InsMobileErrorAfterLogin" || method == "InsMobileErrorBeforeLogin")
                {
                    return;
                }

                else if (method == "GetToken" || method == "GetSystemAvailabilityMessage" || method == "AppData" || method == "GetVersionNumber")
                {
                    if (statusCode != 200)
                    {
                        var result = context.Result as ObjectResult;
                        if (result != null)
                        {
                            var errorMessage = result.Value.ToString();
                            GetClientIP getClientIP = new GetClientIP(_httpContextAccessor);
                            string? ipAddress = getClientIP.GetClientIpAddress();
                            string? userAgent = context?.HttpContext?.Request.Headers["User-Agent"].FirstOrDefault();
                            string? referer = context?.HttpContext?.Request.Headers["Referer"].FirstOrDefault();
                            string? appName = context?.HttpContext?.Request.Headers["SourceAppName"].FirstOrDefault();
                            string? versionNumber = context?.HttpContext?.Request.Headers["AppVersion"].FirstOrDefault();
                            string? deviceToken = context?.HttpContext?.Request.Headers["DeviceToken"].FirstOrDefault();
                            string? deviceName = context?.HttpContext?.Request.Headers["DeviceName"].FirstOrDefault();
                            string? deviceModel = context?.HttpContext?.Request.Headers["DeviceModel"].FirstOrDefault();
                            string? deviceType = context?.HttpContext?.Request.Headers["DeviceType"].FirstOrDefault();
                            string? deviceOS = context?.HttpContext?.Request.Headers["DeviceOS"].FirstOrDefault();

                            string controllerName = urlPath.Split('/')[2] + "Controller";
                            string methodName = urlPath.Split('/')[3];

                            ErrorLogHandler.LogErrorForLogin("", "", controllerName, methodName, errorMessage
                             , ipAddress, userAgent, referer, appName, versionNumber, deviceToken, deviceName, deviceModel, deviceType, deviceOS);
                            if (statusCode == 500)
                            {
                                context.Result = new ObjectResult("Internal Server Error")
                                {
                                    StatusCode = 500
                                };
                            }

                        }
                    }
                }
                // For canUserAccessMenu call
                else if (method == "CanUserAccessMenu")
                {
                    string token = reqParam.Token;
                    string portSessionID = reqParam.PortSessionID;
                    var result = context.Result as ObjectResult;
                    if (result != null)
                    {
                        var response = result.Value;
                        if (string.Equals(response, "Y"))
                        {
                            statusCode = 200;
                        }
                        else
                        {
                            statusCode = 401;
                        }
                    }
                    string encryptKey = StaticValues.tokenList.FirstOrDefault(x => x.Key == token).Value;
                    string decryptedPortSessionID = "";
                    using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, token))
                    {
                        decryptedPortSessionID = aesEncrypt.ToDec(portSessionID.ToString());
                    }
                    var message = LogService.AddActivityLog(urlPath, request, decryptedPortSessionID, token, statusCode, "");
                }

                //For Common Call
                else
                {
                    string token = reqParam.Token;
                    string portSessionID = reqParam.PortSessionID;
                    if (!string.IsNullOrWhiteSpace(token))
                    {
                        string encryptKey = StaticValues.tokenList.FirstOrDefault(x => x.Key == token).Value;
                        if (!string.IsNullOrWhiteSpace(encryptKey))
                        {
                            string decryptedPortSessionID = "";
                            using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, token))
                            {
                                decryptedPortSessionID = aesEncrypt.ToDec(portSessionID.ToString());
                            }
                            string errorMessage = "";
                            if (statusCode == 400 || statusCode == 406 || statusCode == 500)
                            {
                                var result = context.Result as ObjectResult;
                                if (result != null)
                                {
                                    if (statusCode == 400)
                                    {
                                        var value = result.Value;
                                        errorMessage = JsonConvert.SerializeObject(value);
                                    }
                                    else if (statusCode == 500)
                                    {
                                        errorMessage = result.Value.ToString();
                                    }
                                    else if (statusCode == 406)
                                    {
                                        if (errorMessage.Split('|')[0] == "FAILEDSIGN")
                                        {
                                            var value = result.Value;
                                            errorMessage = JsonConvert.SerializeObject(value);
                                            context.Result = new ObjectResult("The uploaded file format sign is invalid.  Please try again.")
                                            {
                                                StatusCode = 406
                                            };
                                        }
                                        else
                                        {
                                            var value = result.Value;
                                            errorMessage = value.ToString();
                                            errorMessage = (errorMessage.Contains('|') ? errorMessage.Split('|')[1] : errorMessage);

                                            context.Result = new ObjectResult(errorMessage)
                                            {
                                                StatusCode = 406
                                            };
                                        }
                                    }
                                }
                            }
                            var message = LogService.AddActivityLog(urlPath, request, decryptedPortSessionID, token, statusCode, errorMessage);
                            if (statusCode == 400)
                            {
                                context.Result = new ObjectResult(message.Item2)
                                {
                                    StatusCode = 400
                                };
                            }
                            else if (statusCode == 401)
                            {
                                context.Result = new ObjectResult(message.Item2)
                                {
                                    StatusCode = 401
                                };
                            }
                            else if (statusCode == 500)
                            {
                                context.Result = new ObjectResult(message.Item2)
                                {
                                    StatusCode = 500
                                };
                            }
                        }
                    }
                }
            }
            else
            {

                context.Result = new UnauthorizedResult();
            }
        }
    }
}
