/*=======================================================================================================================================================================================================
-------------------------------------------------------------------API Objects---------------------------------------------------------------------------------------------------------------------------
Controller                                                   IBAL                         	            BAL		 			                        DAL		 			        Model                   
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
LoginCredentialController.cs                             ILoginCredentialBAL.cs                       LoginCredentialBAL .cs   		              LoginCredentialDAL.cs		  LoginCredentialModel.cs  
                           
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			    When                                What 
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Nishanthi D                   	        07-Feb-2025             		   Initial

Usman S                                 15-Apr-2025                       Implement Appsettings Encryption.
                    
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/

using BAL_KONGiQ.Services;
using DAL_KONGiQ.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DAL_KONGiQ.Helpers;
using API_KONGiQ.Services;
using System.Security.Cryptography;
using System.Text;

namespace API_KONGiQ.Controllers
{
    [AllowAnonymous]
    [Route("api/[controller]")]
    [ApiController]
    public class LoginCredentialController : ControllerBase
    {

        private readonly ILoginCredentialBAL _loginCredentialBAL;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public LoginCredentialController(ILoginCredentialBAL loginCredentialBAL,
            IHttpContextAccessor httpContextAccessor,
            IConfiguration configuration, IWebHostEnvironment webHostEnvironment)
        {
            _loginCredentialBAL = loginCredentialBAL;
            _httpContextAccessor = httpContextAccessor;
            _configuration = configuration;
            _webHostEnvironment = webHostEnvironment;
        }
        #region Login Credential
        [HttpPost("SendForgotUserIDPassword")]
        public IActionResult SendForgotUserIDPassword([FromBody] DtoSendForgotUserIDPasswordInModel dtoSendForgotUserIDPasswordInModel)
        {
            try
            {
                string? aspSessionID = _httpContextAccessor?.HttpContext?.Request.Headers["AspSessionID"].FirstOrDefault();
                string? browserIdentifier = "";
                string? SelfRegBaseURL = "";
                string? sessionSource = _httpContextAccessor?.HttpContext?.Request.Headers["SourceAppName"].FirstOrDefault();
                GetClientIP getClientIP = new GetClientIP(_httpContextAccessor);
                string? ipAddress = getClientIP.GetClientIpAddress();

                string? userAgent = _httpContextAccessor?.HttpContext?.Request.Headers["User-Agent"].FirstOrDefault();
                string? deviceType = _httpContextAccessor?.HttpContext?.Request.Headers["DeviceType"].FirstOrDefault();

                var haskeyResult = GenerateHashKey(userAgent);
                SelfRegBaseURL = _configuration["InviteUrlSettings:SelfRegistrationUrl"];
                var sendForgotUserIDPasswordResponse = _loginCredentialBAL.SendForgotUserIDPassword(dtoSendForgotUserIDPasswordInModel,
                    ipAddress, sessionSource, aspSessionID, haskeyResult, userAgent, SelfRegBaseURL, deviceType, Environment.GetEnvironmentVariable("PWDPvtKey"));
                if (sendForgotUserIDPasswordResponse != null)
                {
                    if (sendForgotUserIDPasswordResponse == "SUCCESS")
                    {
                        return Ok(sendForgotUserIDPasswordResponse); // returns 200
                    }
                    else if (sendForgotUserIDPasswordResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }

                    return StatusCode(StatusCodes.Status500InternalServerError, sendForgotUserIDPasswordResponse);
                }

                return StatusCode(StatusCodes.Status500InternalServerError); // returns 400
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        private string GenerateHashKey(string userAgentInfo)
        {
            try
            {
                SHA256 sha256 = SHA256.Create();
                byte[] hashdata = sha256.ComputeHash(Encoding.UTF8.GetBytes(userAgentInfo));
                return Convert.ToBase64String(hashdata);
            }
            catch (Exception ex)
            {
                return "Error|Problem in Creating Session. Please contact Administrator.";
            }
        }
        #endregion

        #region login credential for mobile app
        [HttpPost("ForgotUserIDPassword")]
        public IActionResult ForgotUserIDPassword([FromBody] DtoGetMyForgotUserIDPasswordInModel dtoGetMyForgotUserIDPasswordInModel)
        {
            try
            {
                string? aspSessionID = _httpContextAccessor?.HttpContext?.Request.Headers["AspSessionID"].FirstOrDefault();
                string? browserIdentifier = "";
                string? sessionSource = _httpContextAccessor?.HttpContext?.Request.Headers["SourceAppName"].FirstOrDefault();
                string? ipAddress = _httpContextAccessor?.HttpContext?.Request.Headers["IPAddress"].FirstOrDefault();
                string? userAgent = _httpContextAccessor?.HttpContext?.Request.Headers["User-Agent"].FirstOrDefault();
                string? deviceType = _httpContextAccessor?.HttpContext?.Request.Headers["DeviceType"].FirstOrDefault();

                var haskeyResult = GenerateHashKey(userAgent);
                var getMyForgotUserIDPasswordResponse = _loginCredentialBAL.ForgotUserIDPassword(dtoGetMyForgotUserIDPasswordInModel,
                    ipAddress, sessionSource, aspSessionID, haskeyResult, userAgent, deviceType, Environment.GetEnvironmentVariable("PWDPvtKey"), Environment.GetEnvironmentVariable("PIIEncLoginCredKey"));

                if (getMyForgotUserIDPasswordResponse != null)
                {
                    if (getMyForgotUserIDPasswordResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getMyForgotUserIDPasswordResponse.Item3);
                        return Ok(getMyForgotUserIDPasswordResponse.Item3); // returns 200
                    }
                    else if (getMyForgotUserIDPasswordResponse.Item2 == "INVALID_CONTACT_INFO OR USER_NAME" || getMyForgotUserIDPasswordResponse.Item2 == "INVALID_CONTACT_INFO OR BIRTH_DATE")
                    {
                        return StatusCode(StatusCodes.Status406NotAcceptable, getMyForgotUserIDPasswordResponse.Item2);
                    }
                    else if (getMyForgotUserIDPasswordResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();  // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getMyForgotUserIDPasswordResponse.Item1);   // returns 500 
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500 
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        [HttpPost("GetValidateTFACode")]
        public IActionResult GetValidateTFACode([FromBody] DtoGetValTFACodeInModel dtoGetValTFACodeInModel)
        {
            try
            {

                var getValidateTFACodeResponse = _loginCredentialBAL.GetValidateTFACode(dtoGetValTFACodeInModel, Environment.GetEnvironmentVariable("PIIEncLoginCredKey"));
                if (getValidateTFACodeResponse != null)
                {
                    if (getValidateTFACodeResponse.Item1 == "SUCCESS")
                    {

                        TryValidateModel(getValidateTFACodeResponse.Item2);
                        return Ok(getValidateTFACodeResponse.Item2); // returns 200
                    }
                    else if (getValidateTFACodeResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getValidateTFACodeResponse.Item1);     // returns 500 
                }
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        [HttpPost("ChangeMyPwd")]
        public IActionResult ChangeMyPwd([FromBody] DtoGetChangePwdInModel dtoGetChangePwdInModel)
        {
            try
            {
                var getChangePwdResponse = _loginCredentialBAL.ChangeMyPwd(dtoGetChangePwdInModel, Environment.GetEnvironmentVariable("PIIEncLoginCredKey"));
                if (getChangePwdResponse != null)
                {
                    return Ok(getChangePwdResponse); // returns 200
                }
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }
        #endregion 
    }
}
