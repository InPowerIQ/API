/*=======================================================================================================================================================================================================
-------------------------------------------------------------------API Objects---------------------------------------------------------------------------------------------------------------------------
Controller                              IBAL                         	            BAL		 			                        DAL		 			        Model                   
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
CommonMobileAppController.cs            ICommonMobileAppBAL.cs                    CommonMobileAppBAL .cs   		            CommonMobileAppDAL.cs		CommonMobileAppModel.cs  
                           
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			    When                                What 
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Usman S                       	        07-Feb-2025             		   Initial
                    
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/

using API_NExTTPic.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DAL_NExTTPic.Models;
using DAL_NExTTPic.Helpers;

namespace API_NExTTPic.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CommonMobileAppController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _webHostEnvironment;
        string? userAgent = null;
        string? ipAddress = null;
        string? uniqueReqID = null;
        string? referer = null;
        string? appName = null;
        string? versionNumber = null;
        string? deviceName = null;
        string? deviceModel = null;
        string? deviceType = null;
        string? deviceOS = null;

        private readonly IHttpContextAccessor _httpContextAccessor;
        public CommonMobileAppController(
            IConfiguration configuration,
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment webHostEnvironment)
        {
            this._configuration = configuration;
            this._httpContextAccessor = httpContextAccessor;
            this._webHostEnvironment = webHostEnvironment;
            userAgent = _httpContextAccessor?.HttpContext?.Request.Headers["User-Agent"].FirstOrDefault();
            uniqueReqID = _httpContextAccessor?.HttpContext?.Request.Headers["UniqueReqID"].FirstOrDefault();
            referer = _httpContextAccessor?.HttpContext?.Request.Headers["Referer"].FirstOrDefault();
            appName = _httpContextAccessor?.HttpContext?.Request.Headers["SourceAppName"].FirstOrDefault();
            versionNumber = _httpContextAccessor?.HttpContext?.Request.Headers["AppVersion"].FirstOrDefault();
            deviceName = _httpContextAccessor?.HttpContext?.Request.Headers["DeviceName"].FirstOrDefault();
            deviceModel = _httpContextAccessor?.HttpContext?.Request.Headers["DeviceModel"].FirstOrDefault();
            deviceType = _httpContextAccessor?.HttpContext?.Request.Headers["DeviceType"].FirstOrDefault();
            deviceOS = _httpContextAccessor?.HttpContext?.Request.Headers["DeviceOS"].FirstOrDefault();
            GetClientIP getClientIP = new GetClientIP(_httpContextAccessor);
            ipAddress = getClientIP.GetClientIpAddress();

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

        [AllowAnonymous]
        [HttpPost("GetVersionNumber")]
        public IActionResult GetVersionNumber(DtoGetVersionNumberInModel dtoGetVersionNumberInModel)
        {
            try
            {
                List<DtoGetVersionNumberOutModel> dtoGetVersionNumberOutModel;
                string? latestiOSStoreSequenceNumber = _configuration["LatestiOSStoreSequenceNumber"];
                string? iOSMandateFlag = _configuration["iOSMandateFlag"];
                string? latestAndroidStoreSequenceNumber = _configuration["LatestAndroidStoreSequenceNumber"];
                string? androidMandateFlag = _configuration["AndroidMandateFlag"];
                string? targetImageByteSize = _configuration["TargetImageByteSize"];
                string? actualImageQuality = _configuration["ActualImageQuality"];
                string? imageCompressionFlag = _configuration["ImageCompressionFlag"];
                string? sessionSource = _httpContextAccessor?.HttpContext?.Request.Headers["SourceAppName"].FirstOrDefault();
                if (sessionSource == "NEXTTPIC_APP")
                {
                    if (dtoGetVersionNumberInModel.DeviceOS == "iOS")
                    {
                        dtoGetVersionNumberOutModel = new List<DtoGetVersionNumberOutModel>()
                        {
                            new DtoGetVersionNumberOutModel(){LatestStoreSequenceNumber = latestiOSStoreSequenceNumber, MandateFlag =  iOSMandateFlag, TargetImageByteSize = targetImageByteSize, ActualImageQuality = actualImageQuality, ImageCompressionFlag = imageCompressionFlag},
                        };
                    }
                    else
                    {
                        dtoGetVersionNumberOutModel = new List<DtoGetVersionNumberOutModel>()
                        {
                            new DtoGetVersionNumberOutModel(){LatestStoreSequenceNumber = latestAndroidStoreSequenceNumber, MandateFlag =  iOSMandateFlag, TargetImageByteSize = targetImageByteSize, ActualImageQuality = actualImageQuality, ImageCompressionFlag = imageCompressionFlag},
                        };
                    }

                    if (latestiOSStoreSequenceNumber == null || iOSMandateFlag == null || latestAndroidStoreSequenceNumber == null || androidMandateFlag == null)
                    {

                        return StatusCode(StatusCodes.Status500InternalServerError, "Encryption Key not found");
                    }
                    else
                    {
                        return Ok(new { item1 = "SUCCESS", item2 = dtoGetVersionNumberOutModel });
                    }
                }
                else
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, "Invalid_SourceAppName");
                }
            }
            catch (Exception ex)
            {
                ErrorLogHandler.LogErrorForException(ex, ipAddress, userAgent
                , referer, appName, versionNumber, deviceName, deviceModel, deviceType, deviceOS);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }

        }

        [AllowAnonymous]
        [HttpPost("GetSystemAvailabilityMessage")]
        public IActionResult GetSystemAvailabilityMessage()
        {
            try
            {
                NexttPicService nexttPicService = new NexttPicService(_httpContextAccessor, _configuration, _webHostEnvironment);
                DtoGetSystemAvailabilityOutModel dtoGetSystemAvailabilityOutModel = nexttPicService.SystemAvailabilityMessage();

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

        #region InsMobileError Start
        [AllowAnonymous]
        [HttpPost("InsMobileErrorBeforeLogin")]
        public IActionResult InsMobileErrorBeforeLogin(DtoInsMobileErrorBeforeLoginInModel dtoInsMobileErrorBeforeLoginInModel)
        {           
            try
            {
                ErrorLogHandler.LogErrorFromNexttpicApp(dtoInsMobileErrorBeforeLoginInModel
                , ipAddress, userAgent, referer, versionNumber, deviceName, deviceModel, deviceType, deviceOS);

                return Ok("SUCCESS");
            }
            catch (Exception ex)
            {
                ErrorLogHandler.LogErrorForException(ex, ipAddress, userAgent
                  , referer, appName, versionNumber, deviceName,  deviceModel, deviceType, deviceOS);
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500
            }
        }
        #endregion InsMobileError      

        [AllowAnonymous]
        [HttpPost("SaveImages")]
        public IActionResult SaveImages(DtoMngSaveImagesInModel dtoMngSaveImagesInModel)
        {
            try
            {
                NexttPicService nexttPicService = new NexttPicService(_httpContextAccessor, _configuration, _webHostEnvironment);
                var saveImagesResponse = nexttPicService.SaveImages(dtoMngSaveImagesInModel);

                if (saveImagesResponse != null)
                {
                    if (saveImagesResponse == "SUCCESS")
                    {
                        TryValidateModel(saveImagesResponse);
                        return Ok(saveImagesResponse); // returns 200
                    }
                    else if (saveImagesResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();  // returns 401
                    }
                    else if (saveImagesResponse.Contains('|'))
                    {
                        return StatusCode(StatusCodes.Status406NotAcceptable, saveImagesResponse);
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, saveImagesResponse); // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);    // returns 500            
            }
            catch (Exception ex)
            {
                ErrorLogHandler.LogErrorForException(ex, ipAddress, userAgent
               , referer, appName, versionNumber, deviceName, deviceModel, deviceType, deviceOS);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

    }
}
