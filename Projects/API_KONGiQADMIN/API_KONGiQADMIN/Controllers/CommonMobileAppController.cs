/*==================================================================================================================================================================================================================================
-------------------------------------------------------------------API Objects------------------------------------------------------------------------------------------------------------------------------------------------------
Controller                             IBAL                         	BAL		 			            DAL		 			        Model                   
------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
CommonMobileAppController.cs           ICommonMobileAppBAL.cs           CommonMobileAppBAL .cs   		CommonMobileAppDAL.cs		CommonMobileAppModel.cs  
                           
------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			    When                               What 

Usman S                             04-Apr-2025                        Initial

Yoseph Asir                         11-Apr-2025                         Added GetUnreadInAppMsg,GetUnreadInAppMsgCount,GetUnreadMsgCnt,GetSurveyAlertNotificationCnt,GetAdmUnreadSurveyAlert and GetTeamEvents

Yoseph Asir                         11-Apr-2025                         Added UpdChangeUserID,CheckAvailableUserId,GetMyTrustedDevice,DeleteTrustedDevice,MngMyContactInfo and ValMyTFACode

-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/

using API_KONGiQADMIN.JWT;
using API_KONGiQADMIN.Services;
using BAL_KONGiQADMIN.Services;
using DAL_KONGiQADMIN.Helpers;
using DAL_KONGiQADMIN.Models;
using DAL_KONGiQADMIN.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_KONGiQADMIN.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CommonMobileAppController : ControllerBase
    {
        private readonly ICommonMobileAppBAL _commonMobileAppBAL;
        private readonly IJWTRepository _jwtRepository;
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IHttpContextAccessor _httpContextAccessor;
        string? userAgent = null;
        string? ipAddress = null;
        string? uniqueReqID = null;
        string? referer = null;
        string? appName = null;
        string? versionNumber = null;
        string? deviceToken = null;
        string? deviceName = null;
        string? deviceModel = null;
        string? deviceType = null;
        string? deviceOS = null;
        public CommonMobileAppController(ICommonMobileAppBAL commonMobileAppBAL,
            IConfiguration configuration,
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment webHostEnvironment,
            IJWTRepository jwtRepository)
        {
            _commonMobileAppBAL = commonMobileAppBAL;
            this._jwtRepository = jwtRepository;
            this._configuration = configuration;
            this._httpContextAccessor = httpContextAccessor;
            this._webHostEnvironment = webHostEnvironment;
            userAgent = _httpContextAccessor?.HttpContext?.Request.Headers["User-Agent"].FirstOrDefault();
            uniqueReqID = _httpContextAccessor?.HttpContext?.Request.Headers["UniqueReqID"].FirstOrDefault();
            referer = _httpContextAccessor?.HttpContext?.Request.Headers["Referer"].FirstOrDefault();
            appName = _httpContextAccessor?.HttpContext?.Request.Headers["SourceAppName"].FirstOrDefault();
            versionNumber = _httpContextAccessor?.HttpContext?.Request.Headers["AppVersion"].FirstOrDefault();
            deviceToken = _httpContextAccessor?.HttpContext?.Request.Headers["DeviceToken"].FirstOrDefault();
            deviceName = _httpContextAccessor?.HttpContext?.Request.Headers["DeviceName"].FirstOrDefault();
            deviceModel = _httpContextAccessor?.HttpContext?.Request.Headers["DeviceModel"].FirstOrDefault();
            deviceType = _httpContextAccessor?.HttpContext?.Request.Headers["DeviceType"].FirstOrDefault();
            deviceOS = _httpContextAccessor?.HttpContext?.Request.Headers["DeviceOS"].FirstOrDefault();
            GetClientIP getClientIP = new GetClientIP(_httpContextAccessor);
            ipAddress = getClientIP.GetClientIpAddress();
        }

        #region GetMyMobileWidgetItems

        [HttpPost("GetMyMobileWidgetItems")]
        public IActionResult GetMyMobileWidgetItems([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {

                var getMyMobileWidgetResponse = _commonMobileAppBAL.GetMyMobileWidgetItems(dtoBaseInModel);
                if (getMyMobileWidgetResponse != null)
                {
                    if (getMyMobileWidgetResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getMyMobileWidgetResponse.Item2);
                        return Ok(getMyMobileWidgetResponse.Item2); // returns 200
                    }
                    else if (getMyMobileWidgetResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();  // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getMyMobileWidgetResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500 
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500
            }
        }
        #endregion

        #region GetVersionNumber
        [AllowAnonymous]
        [HttpPost("GetVersionNumber")]
        public IActionResult GetVersionNumber(DtoGetVersionNumberInModel dtoGetVersionNumberInModel)
        {
            try
            {
                DtoGetVersionNumberOutModel dtoGetVersionNumberOutModel = new DtoGetVersionNumberOutModel();
                string? latestiOSStoreSequenceNumber = _configuration["LatestiOSStoreSequenceNumber"];
                string? iOSMandateFlag = _configuration["iOSMandateFlag"];
                string? latestAndroidStoreSequenceNumber = _configuration["LatestAndroidStoreSequenceNumber"];
                string? androidMandateFlag = _configuration["AndroidMandateFlag"];
                string? buttonColorCode = _configuration["ButtonColorCode"];
                string? backgroundColorCode = _configuration["BackgroundColorCode"];
                string? popupBackgroudColorCode = _configuration["PopupBackgroudColorCode"];
                string? uploadImageFileByteSize = _configuration["UploadImageFileByteSize"];
                string? actualImageQuality = _configuration["ActualImageQuality"];
                string? imageCompressionFlag = _configuration["ImageCompressionFlag"];
                string? uploadProfileImageByteSize = _configuration["UploadProfileImageByteSize"];
                string? profileImageSize = _configuration["ProfileImageSize"];
                string? profileImageCompressionFlag = _configuration["ProfileImageCompressionFlag"];
                string? accessCodeTimeOut = _configuration["AccessCodeTimeOut"];
                string? imageAttachmentSizeLimit = _configuration["ImageAttachmentSizeLimit"];
                string? fileAttachmentSizeLimit = _configuration["FileAttachmentSizeLimit"];
                string? videoAttachmentSizeLimit = _configuration["VideoAttachmentSizeLimit"];
                string? imageAttachmentSizeLimitInBytes = _configuration["ImageAttachmentSizeLimitInBytes"];
                string? fileAttachmentSizeLimitInBytes = _configuration["FileAttachmentSizeLimitInBytes"];
                string? videoAttachmentSizeLimitInBytes = _configuration["VideoAttachmentSizeLimitInBytes"];
                string? floatingIconBgColorCode = _configuration["FloatingIconBgColorCode"];
                string? sessionSource = _httpContextAccessor?.HttpContext?.Request.Headers["SourceAppName"].FirstOrDefault();
                if (sessionSource == "KONGIQ_ADMIN_APP")
                {
                    dtoGetVersionNumberOutModel.ButtonColorCode = buttonColorCode;
                    dtoGetVersionNumberOutModel.BackgroundColorCode = backgroundColorCode;
                    dtoGetVersionNumberOutModel.PopupBackgroudColorCode = popupBackgroudColorCode;
                    dtoGetVersionNumberOutModel.UploadImageFileByteSize = uploadImageFileByteSize;
                    dtoGetVersionNumberOutModel.ActualImageQuality = actualImageQuality;
                    dtoGetVersionNumberOutModel.ImageCompressionFlag = imageCompressionFlag;
                    dtoGetVersionNumberOutModel.UploadProfileImageByteSize = uploadProfileImageByteSize;
                    dtoGetVersionNumberOutModel.ProfileImageSize = profileImageSize;
                    dtoGetVersionNumberOutModel.ProfileImageCompressionFlag = profileImageCompressionFlag;
                    dtoGetVersionNumberOutModel.AccessCodeTimeOut = accessCodeTimeOut;
                    dtoGetVersionNumberOutModel.ImageAttachmentSizeLimit = imageAttachmentSizeLimit;
                    dtoGetVersionNumberOutModel.FileAttachmentSizeLimit = fileAttachmentSizeLimit;
                    dtoGetVersionNumberOutModel.VideoAttachmentSizeLimit = videoAttachmentSizeLimit;
                    dtoGetVersionNumberOutModel.ImageAttachmentSizeLimitInBytes = imageAttachmentSizeLimitInBytes;
                    dtoGetVersionNumberOutModel.FileAttachmentSizeLimitInBytes = fileAttachmentSizeLimitInBytes;
                    dtoGetVersionNumberOutModel.VideoAttachmentSizeLimitInBytes = videoAttachmentSizeLimitInBytes;
                    dtoGetVersionNumberOutModel.FloatingIconBgColorCode = floatingIconBgColorCode;
                    if (dtoGetVersionNumberInModel.DeviceOS == "iOS")
                    {
                        dtoGetVersionNumberOutModel.LatestStoreSequenceNumber = latestiOSStoreSequenceNumber;
                        dtoGetVersionNumberOutModel.MandateFlag = iOSMandateFlag;
                    }
                    else
                    {
                        dtoGetVersionNumberOutModel.LatestStoreSequenceNumber = latestAndroidStoreSequenceNumber;
                        dtoGetVersionNumberOutModel.MandateFlag = androidMandateFlag;
                    }

                    if (latestiOSStoreSequenceNumber == null || iOSMandateFlag == null || latestAndroidStoreSequenceNumber == null || androidMandateFlag == null)
                    {

                        return StatusCode(StatusCodes.Status500InternalServerError, "Encryption Key not found");
                    }
                    else
                    {
                        return Ok(dtoGetVersionNumberOutModel);
                    }
                }
                else
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, "Invalid_SourceAppName");
                }
            }
            catch (Exception ex)
            {
                ErrorLogHandler.LogErrorForLoginException(ex, "", "", ipAddress, userAgent
                , referer, appName, versionNumber, deviceName, deviceToken, deviceModel, deviceType, deviceOS);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }

        }

        #endregion

        #region InsMobileError Start
        [AllowAnonymous]
        [HttpPost("InsMobileErrorBeforeLogin")]
        public IActionResult InsMobileErrorBeforeLogin(DtoInsMobileErrorBeforeLoginInModel dtoInsMobileErrorBeforeLoginInModel)
        {
            try
            {
                ErrorLogHandler.LogErrorForBeforeLoginException(dtoInsMobileErrorBeforeLoginInModel
                    , ipAddress, userAgent, referer, versionNumber, deviceName, deviceToken, deviceModel, deviceType, deviceOS);

                return Ok("SUCCESS");
            }
            catch (Exception ex)
            {
                ErrorLogHandler.LogErrorForLoginException(ex, "", "", ipAddress, userAgent
                  , referer, appName, versionNumber, deviceName, deviceToken, deviceModel, deviceType, deviceOS);
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500
            }
        }

        [AllowAnonymous]
        [HttpPost("InsMobileErrorAfterLogin")]
        public IActionResult InsMobileErrorAfterLogin([FromBody] DtoInsMobileErrorAfterLoginInModel dtoInsMobileErrorAfterLoginInModel)
        {
            try
            {
                var InsMobileErrorAfterLoginResponse = _commonMobileAppBAL.InsMobileErrorAfterLogin(dtoInsMobileErrorAfterLoginInModel);
                if (InsMobileErrorAfterLoginResponse != null)
                {
                    if (InsMobileErrorAfterLoginResponse == "SUCCESS")
                    {
                        TryValidateModel(InsMobileErrorAfterLoginResponse);
                        return Ok(InsMobileErrorAfterLoginResponse); // returns 200
                    }
                    else if (InsMobileErrorAfterLoginResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();  // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, InsMobileErrorAfterLoginResponse);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500 
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoInsMobileErrorAfterLoginInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500
            }
        }
        #endregion InsMobileError

        #region ChangePassword
        [HttpPost("ChangePassword")]
        public IActionResult ChangePassword([FromBody] DtoChangePasswordInModel dtoChangePasswordInModel)
        {
            try
            {
                var changePasswordResponse = _commonMobileAppBAL.ChangePassword(dtoChangePasswordInModel);
                if (changePasswordResponse != null)
                {
                    if (changePasswordResponse.Item1 == "SUCCESS")
                    {
                        if (changePasswordResponse.Item2 != "")
                        {
                            return Ok(changePasswordResponse.Item2);
                        }

                        return Ok(changePasswordResponse.Item1); // returns 200
                    }
                    else if (changePasswordResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();  // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, changePasswordResponse.Item1);    // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError); // returns 500
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoChangePasswordInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }
        #endregion

        #region ManageAlertAllergy

        [HttpPost("ManageAlertAllergy")]
        public IActionResult ManageAlertAllergy([FromBody] DtoManageAlertAllergyInModel dtoManageAlertAllergyInModel)
        {
            try
            {
                var manageAlertAllergyResponse = _commonMobileAppBAL.ManageAlertAllergy(dtoManageAlertAllergyInModel);
                if (manageAlertAllergyResponse != null)
                {
                    if (manageAlertAllergyResponse == "SUCCESS")
                    {
                        return Ok(manageAlertAllergyResponse); // returns 200
                    }
                    else if (manageAlertAllergyResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();  // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, manageAlertAllergyResponse);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError); // returns 500
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoManageAlertAllergyInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        #endregion

        #region GetBillableFlagCount  Start
        [HttpPost("GetBillableFlagCount")]
        public IActionResult GetBillableFlagCount([FromBody] DtoGetBillableFlagCountInModel dtoGetBillableFlagCountInModel)
        {
            try
            {
                var getBillableFlagCountResponse = _commonMobileAppBAL.GetBillableFlagCount(dtoGetBillableFlagCountInModel);
                if (getBillableFlagCountResponse != null)
                {
                    return Ok(getBillableFlagCountResponse); // returns 200
                }
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetBillableFlagCountInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        #endregion

        #region GetPartyDetails  Start
        [HttpPost("GetPartyDetails")]
        public IActionResult GetPartyDetails([FromBody] DtoGetPartyDetailsInModel dtoGetPartyDetailsInModel)
        {
            try
            {

                var getPartyDetailsResponse = _commonMobileAppBAL.GetPartyDetails(dtoGetPartyDetailsInModel);
                if (getPartyDetailsResponse != null)
                {
                    if (getPartyDetailsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getPartyDetailsResponse.Item2);
                        return Ok(getPartyDetailsResponse.Item2); // returns 200
                    }
                    else if (getPartyDetailsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();  // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getPartyDetailsResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500 
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetPartyDetailsInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500
            }
        }

        #endregion

        #region GetTeamEventAppts

        [HttpPost("GetTeamEventAppts")]
        public IActionResult GetTeamEventAppts([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {

                var getTeamEventApptsResponse = _commonMobileAppBAL.GetTeamEventAppts(dtoBaseInModel);
                if (getTeamEventApptsResponse != null)
                {
                    if (getTeamEventApptsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getTeamEventApptsResponse.Item2);
                        return Ok(getTeamEventApptsResponse.Item2); // returns 200
                    }
                    else if (getTeamEventApptsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();  // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getTeamEventApptsResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500 
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500
            }
        }
        #endregion

        #region ManageCovidTestResult

        [HttpPost("ManageCovidTestResult")]
        public IActionResult ManageCovidTestResult([FromBody] DtoManageCovidTestResultInModel dtoManageCovidTestResultInModel)
        {
            try
            {
                var manageCovidTestResultResponse = _commonMobileAppBAL.ManageCovidTestResult(dtoManageCovidTestResultInModel);
                if (manageCovidTestResultResponse != null)
                {
                    if (manageCovidTestResultResponse == "SUCCESS")
                    {
                        return Ok(manageCovidTestResultResponse); // returns 200
                    }
                    else if (manageCovidTestResultResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();  // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, manageCovidTestResultResponse);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError); // returns 500
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoManageCovidTestResultInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        #endregion

        #region GetAttachmentTypes
        [HttpPost("GetAttachmentTypes")]
        public IActionResult GetAttachmentTypes([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var getAttachmentTypes = _commonMobileAppBAL.GetAttachmentTypes(dtoBaseInModel);
                if (getAttachmentTypes != null)
                {
                    if (getAttachmentTypes.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getAttachmentTypes.Item2);
                        return Ok(getAttachmentTypes.Item2); // returns 200
                    }
                    else if (getAttachmentTypes.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();  // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getAttachmentTypes.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500 
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500
            }
        }
        #endregion

        #region GetCov19Groups  Start
        [HttpPost("GetCov19Groups")]
        public IActionResult GetCov19Groups([FromBody] DtoGetCov19GroupsInModel dtoGetCov19GroupsInModel)
        {
            try
            {

                var GetCov19GroupsResponse = _commonMobileAppBAL.GetCov19Groups(dtoGetCov19GroupsInModel);
                if (GetCov19GroupsResponse != null)
                {
                    if (GetCov19GroupsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(GetCov19GroupsResponse.Item2);
                        return Ok(GetCov19GroupsResponse.Item2); // returns 200
                    }
                    else if (GetCov19GroupsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();  // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, GetCov19GroupsResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500 
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetCov19GroupsInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500
            }
        }

        #endregion

        #region GetUnreadInAppMsg Start
        [HttpPost("GetUnreadInAppMsg")]
        public IActionResult GetUnreadInAppMsg([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var getUnreadInAppMsgResponse = _commonMobileAppBAL.GetUnreadInAppMsg(dtoBaseInModel);
                if (getUnreadInAppMsgResponse != null)
                {
                    if (getUnreadInAppMsgResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getUnreadInAppMsgResponse.Item2);
                        return Ok(getUnreadInAppMsgResponse.Item2); // returns 200
                    }
                    else if (getUnreadInAppMsgResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();  // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getUnreadInAppMsgResponse.Item1); // returns 500 
                }
                return StatusCode(StatusCodes.Status500InternalServerError); // returns 500 

            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        #endregion

        #region GetUnreadInAppMsgCount Start
        [HttpPost("GetUnreadInAppMsgCount")]

        public IActionResult GetUnreadInAppMsgCount([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var getUnreadInAppMsgCountResponse = _commonMobileAppBAL.GetUnreadInAppMsgCount(dtoBaseInModel);
                if (getUnreadInAppMsgCountResponse != null)
                {
                    return Ok(getUnreadInAppMsgCountResponse); // returns 200
                }
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        #endregion

        #region GetUnreadMsgCnt Start
        [HttpPost("GetUnreadMsgCnt")]

        public IActionResult GetUnreadMsgCnt([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var getUnreadMsgCntCountResponse = _commonMobileAppBAL.GetUnreadMsgCnt(dtoBaseInModel);
                if (getUnreadMsgCntCountResponse != null)
                {
                    return Ok(getUnreadMsgCntCountResponse); // returns 200
                }
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        #endregion

        #region GetSurveyAlertNotificationCnt Start

        [HttpPost("GetSurveyAlertNotificationCnt")]

        public IActionResult GetSurveyAlertNotificationCnt([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var getSurveyAlertNotificationCnt = _commonMobileAppBAL.GetSurveyAlertNotificationCnt(dtoBaseInModel);
                if (getSurveyAlertNotificationCnt != null)
                {
                    return Ok(getSurveyAlertNotificationCnt); // returns 200
                }
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        #endregion       

        #region GetAdmUnreadSurveyAlert Start
        [HttpPost("GetAdmUnreadSurveyAlert")]
        public IActionResult GetAdmUnreadSurveyAlert([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {

                var getAdmUnreadSurveyAlertResponse = _commonMobileAppBAL.GetAdmUnreadSurveyAlert(dtoBaseInModel);
                if (getAdmUnreadSurveyAlertResponse != null)
                {
                    if (getAdmUnreadSurveyAlertResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getAdmUnreadSurveyAlertResponse.Item2);
                        return Ok(getAdmUnreadSurveyAlertResponse.Item2); // returns 200
                    }
                    else if (getAdmUnreadSurveyAlertResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();  // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getAdmUnreadSurveyAlertResponse.Item1);  // returns 500 
                }
                return StatusCode(StatusCodes.Status500InternalServerError); // returns 500 
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError); // returns 500  
            }
        }
        #endregion

        #region GetTeamEvents Start
        [HttpPost("GetTeamEvents")]
        public IActionResult GetTeamEvents([FromBody] DtoGetTeamEventsInModel dtoGetTeamEventsInModel)
        {
            try
            {

                var getTeamEventsResponse = _commonMobileAppBAL.GetTeamEvents(dtoGetTeamEventsInModel);
                if (getTeamEventsResponse != null)
                {
                    if (getTeamEventsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getTeamEventsResponse.Item2);
                        return Ok(getTeamEventsResponse.Item2); // returns 200
                    }
                    else if (getTeamEventsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();  // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getTeamEventsResponse.Item1);  // returns 500 
                }
                return StatusCode(StatusCodes.Status500InternalServerError); // returns 500 
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetTeamEventsInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError); // returns 500  
            }
        }
        #endregion GetTeamEvents

        #region GetUserName

        [HttpPost("GetUserName")]
        public IActionResult GetUserName([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {

                var getUserNameResponse = _commonMobileAppBAL.GetUserName(dtoBaseInModel);
                if (getUserNameResponse != null)
                {
                    if (getUserNameResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getUserNameResponse.Item2);
                        return Ok(getUserNameResponse.Item2); // returns 200
                    }
                    else if (getUserNameResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();   // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getUserNameResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500 
            }
        }

        #endregion

        #region GetMyProfile Start

        [HttpPost("GetMyProfile")]
        public IActionResult GetMyProfile([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {

                var getMyProfileResponse = _commonMobileAppBAL.GetMyProfile(dtoBaseInModel);
                if (getMyProfileResponse != null)
                {
                    if (getMyProfileResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getMyProfileResponse.Item2);
                        return Ok(getMyProfileResponse.Item2); // returns 200
                    }
                    else if (getMyProfileResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getMyProfileResponse.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);  // returns 500 
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        #endregion

        #region UpdChangeUserID Start
        [HttpPost("UpdChangeUserID")]
        public IActionResult UpdChangeUserID([FromBody] DtoUpdChangeUserIDInModel dtoUpdChangeUserIDInModel)
        {
            try
            {
                var updChangeUserIDResponse = _commonMobileAppBAL.UpdChangeUserID(dtoUpdChangeUserIDInModel);
                if (updChangeUserIDResponse != null)
                {
                    if (updChangeUserIDResponse.Item1 == "SUCCESS")
                    {
                        if (updChangeUserIDResponse.Item2 != "")
                        {
                            return Ok(updChangeUserIDResponse.Item2);
                        }

                        return Ok(updChangeUserIDResponse.Item1); // returns 200
                    }
                    else if (updChangeUserIDResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();  // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, updChangeUserIDResponse.Item1);    // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError); // returns 500
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoUpdChangeUserIDInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        #endregion

        #region CheckAvailableUserId

        [HttpPost("CheckAvailableUserId")]
        public IActionResult CheckAvailableUserId([FromBody] DtoCheckAvailableUserIDInModel dtoCheckAvailableUserIDInModel)
        {
            try
            {
                var CheckAvailableUserIdResponse = _commonMobileAppBAL.CheckAvailableUserId(dtoCheckAvailableUserIDInModel);
                if (CheckAvailableUserIdResponse != null)
                {
                    if (CheckAvailableUserIdResponse.Item1 == "SUCCESS")
                    {
                        if (CheckAvailableUserIdResponse.Item2 != "")
                        {
                            TryValidateModel(CheckAvailableUserIdResponse.Item2);
                            return Ok(CheckAvailableUserIdResponse.Item2);
                        }

                        return Ok(CheckAvailableUserIdResponse.Item1); // returns 200
                    }
                    else if (CheckAvailableUserIdResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status406NotAcceptable, CheckAvailableUserIdResponse.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError); // returns 400
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoCheckAvailableUserIDInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        #endregion

        #region GetMyTrustedDevice Start 
        [HttpPost("GetMyTrustedDevice")]
        public IActionResult GetMyTrustedDevice([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string? deviceToken = _httpContextAccessor?.HttpContext?.Request.Headers["DeviceToken"].FirstOrDefault();
                var getMyTrustedDeviceresponse = _commonMobileAppBAL.GetMyTrustedDevice(dtoBaseInModel, deviceToken);
                if (getMyTrustedDeviceresponse != null)
                {
                    if (getMyTrustedDeviceresponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getMyTrustedDeviceresponse.Item2);
                        return Ok(getMyTrustedDeviceresponse.Item2); // returns 200
                    }
                    else if (getMyTrustedDeviceresponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();  // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getMyTrustedDeviceresponse.Item1);    // returns 500  
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        #endregion

        #region DeleteTrustedDevice Start
        [HttpPost("DeleteTrustedDevice")]
        public IActionResult DeleteTrustedDevice([FromBody] DtoDeleteTrustedDeviceInModel dtoDeleteTrustedDeviceInModel)
        {
            try
            {
                var deleteTrustedDeviceResponse = _commonMobileAppBAL.DeleteTrustedDevice(dtoDeleteTrustedDeviceInModel);
                if (deleteTrustedDeviceResponse != null)
                {
                    if (deleteTrustedDeviceResponse == "SUCCESS")
                    {
                        TryValidateModel(deleteTrustedDeviceResponse);
                        return Ok(deleteTrustedDeviceResponse);     // returns 200
                    }
                    else if (deleteTrustedDeviceResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, deleteTrustedDeviceResponse);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoDeleteTrustedDeviceInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        #endregion

        #region MngMyContactInfo
        [HttpPost("MngMyContactInfo")]
        public IActionResult MngMyContactInfo([FromBody] DtoMngMyContactInfoInModel dtoMngMyContactInfoInModel)
        {
            try
            {
                var mngMyContactInfoResponse = _commonMobileAppBAL.MngMyContactInfo(dtoMngMyContactInfoInModel);
                if (mngMyContactInfoResponse != null)
                {
                    if (mngMyContactInfoResponse.Item1 == "SUCCESS")
                    {
                        if (mngMyContactInfoResponse.Item2 != "")
                        {
                            return Ok(mngMyContactInfoResponse.Item2);
                        }

                        return Ok(mngMyContactInfoResponse.Item1); // returns 200
                    }
                    else if (mngMyContactInfoResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, mngMyContactInfoResponse.Item1); // returns 500 
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoMngMyContactInfoInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }
        #endregion

        #region ValMyTFACode
        [HttpPost("ValMyTFACode")]
        public IActionResult ValMyTFACode([FromBody] DtoValMyTFACodeInModel dtoValMyTFACodeInModel)
        {
            try
            {
                var valMyTFACodeResponse = _commonMobileAppBAL.ValMyTFACode(dtoValMyTFACodeInModel);
                if (valMyTFACodeResponse != null)
                {
                    if (valMyTFACodeResponse.Item1 == "SUCCESS")
                    {
                        if (valMyTFACodeResponse.Item2 != "")
                        {
                            return Ok(valMyTFACodeResponse.Item2);
                        }

                        return Ok(valMyTFACodeResponse.Item1); // returns 200
                    }
                    else if (valMyTFACodeResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, valMyTFACodeResponse.Item1); // returns 500  
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoValMyTFACodeInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }
        #endregion

        #region ManageCovidTestResultImage
        [HttpPost("ManageCovidTestResultImage")]
        public IActionResult ManageCovidTestResultImage([FromBody] DtoManageCovidTestResultImageInModel dtoManageCovidTestResultImageInModel)
        {
            try
            {
                string fileName = "COVIDTESTRESULT" + "_" + DateTime.Now.ToString("ddMMyyyyhhmmss") + "." + "JPEG";
                var fileTypeList = FileUploadVal.INPQIMGUPLOAD.ToList();
                var targetFileSize = FileUploadVal.INPQIMGFILESIZE;
                var fileSize = FileUploadVal.IMGFILESIZE;
                Tuple<byte[], string> byteOfcards = TempFileWrite.InsertByteArrayToTemp(dtoManageCovidTestResultImageInModel.ScanImage, fileName, fileTypeList, (long)targetFileSize, fileSize);

                if (byteOfcards.Item2 != "SUCCESS")
                {
                    return StatusCode(StatusCodes.Status406NotAcceptable, byteOfcards.Item2);
                }
                dtoManageCovidTestResultImageInModel.ScanImage = byteOfcards.Item1;
                var manageCovidTestResultImageResponse = _commonMobileAppBAL.ManageCovidTestResultImage(dtoManageCovidTestResultImageInModel, fileName);
                if (manageCovidTestResultImageResponse != null)
                {
                    if (manageCovidTestResultImageResponse == "SUCCESS")
                    {
                        return Ok(manageCovidTestResultImageResponse); // returns 200
                    }
                    else if (manageCovidTestResultImageResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();  // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, manageCovidTestResultImageResponse);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError); // returns 500
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoManageCovidTestResultImageInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        #endregion

        #region Mng_Attachments
        [HttpPost("MngAttachments")]
        public IActionResult MngAttachments(DtoMngAttachmentInModel dtoMngAttachmentInModel)
        {
            try
            {
                if (dtoMngAttachmentInModel.Mode != "DELETE")
                {
                    var profilePhoto = "ProfilePhoto" + "_" + DateTime.Now.ToString("ddMMyyyyhhmmss") + ".PNG";
                    var fileTypeList = FileUploadVal.INPQIMGUPLOAD.ToList();
                    var targetFileSize = FileUploadVal.INPQPROFILEIMGSIZE;
                    var fileSize = FileUploadVal.PROFILEIMGSIZE;
                    Tuple<byte[], string> byteOfcards = TempFileWrite.InsertByteArrayToTemp(dtoMngAttachmentInModel.FileByte, profilePhoto, fileTypeList, (long)targetFileSize, fileSize);

                    if (byteOfcards.Item2 != "SUCCESS")
                    {
                        return StatusCode(StatusCodes.Status406NotAcceptable, byteOfcards.Item2);
                    }

                    dtoMngAttachmentInModel.FileByte = byteOfcards.Item1;
                }
                var insImportAttachmenttResponse = _commonMobileAppBAL.MngAttachments(dtoMngAttachmentInModel);
                if (insImportAttachmenttResponse != null)
                {
                    if (insImportAttachmenttResponse.Item1 == "SUCCESS")
                    {
                        if (insImportAttachmenttResponse.Item2 != "")
                        {
                            return Ok(insImportAttachmenttResponse.Item2);
                        }
                        return Ok(insImportAttachmenttResponse.Item1); // returns 200
                    }
                    else if (insImportAttachmenttResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized(); // returns 401
                    }

                    return StatusCode(StatusCodes.Status500InternalServerError, insImportAttachmenttResponse);  // returns 500
                }

                return StatusCode(StatusCodes.Status500InternalServerError);  // returns 500
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoMngAttachmentInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }
        #endregion Mng_Attachments
    }
}
