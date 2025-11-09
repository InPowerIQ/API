/*=======================================================================================================================================================================================================
-------------------------------------------------------------------API Objects---------------------------------------------------------------------------------------------------------------------------
Controller                             IBAL                         	BAL		 			            DAL		 			        Model                   
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
CommonMobileAppController.cs           ICommonMobileAppBAL.cs           CommonMobileAppBAL .cs   		CommonMobileAppDAL.cs		CommonMobileAppModel.cs  
                           
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			    When                               What 

Thangadurai A                         17-Feb-2025                        Initial
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/

using API_KONGiQ.JWT;
using API_KONGiQ.Services;
using BAL_KONGiQ.Services;
using DAL_KONGiQ.Helpers;
using DAL_KONGiQ.Models;
using DAL_KONGiQ.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.RenderTree;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Text;

namespace API_KONGiQ.Controllers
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
                string? strengthColorCode = _configuration["StrengthColorCode"];
                string? performanceColorCode = _configuration["PerformanceColorCode"];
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
                string? parentColorCode = _configuration["ParentColorCode"];
                string? sessionSource = _httpContextAccessor?.HttpContext?.Request.Headers["SourceAppName"].FirstOrDefault();
                if (sessionSource == "KONGIQ_APP")
                {
                    dtoGetVersionNumberOutModel.StrengthColorCode = strengthColorCode;
                    dtoGetVersionNumberOutModel.performanceColorCode = performanceColorCode;
                    dtoGetVersionNumberOutModel.ButtonColorCode = buttonColorCode;
                    dtoGetVersionNumberOutModel.BackgroundColorCode = backgroundColorCode;
                    dtoGetVersionNumberOutModel.PopupBackgroudColorCode = popupBackgroudColorCode;
                    dtoGetVersionNumberOutModel.UploadImageFileByteSize = uploadImageFileByteSize;
                    dtoGetVersionNumberOutModel.ActualImageQuality = actualImageQuality;
                    dtoGetVersionNumberOutModel.ImageCompressionFlag = imageCompressionFlag;
                    dtoGetVersionNumberOutModel.UploadProfileImageByteSize = uploadProfileImageByteSize;
                    dtoGetVersionNumberOutModel.ProfileImageSize = profileImageSize;
                    dtoGetVersionNumberOutModel.ProfileImageCompressionFlag = profileImageCompressionFlag;
                    dtoGetVersionNumberOutModel.ParentColorCode = parentColorCode;
                    dtoGetVersionNumberOutModel.AccessCodeTimeOut = accessCodeTimeOut;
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

        #region  GetParentStudent
        [HttpPost("GetParentStudent")]
        public IActionResult GetParentStudent([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {

                var getParentStudentResponse = _commonMobileAppBAL.GetParentStudent(dtoBaseInModel);
                if (getParentStudentResponse != null)
                {
                    if (getParentStudentResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getParentStudentResponse.Item2);
                        return Ok(getParentStudentResponse.Item2); // returns 200
                    }
                    else if (getParentStudentResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getParentStudentResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);    // returns 500
            }
        }

        #endregion

        #region MngAuthroizeStudentByParent

        [HttpPost("MngAuthorizeStudentByParent")]
        public IActionResult MngAuthorizeStudentByParent([FromBody] DtoMngAuthorizeStudentByParentInModel dtoMngAuthorizeStudentByParentInModel)
        {
            try
            {
                var mngAuthorizeStudentByParentInModelResponse = _commonMobileAppBAL.MngAuthorizeStudentByParent(dtoMngAuthorizeStudentByParentInModel);
                if (mngAuthorizeStudentByParentInModelResponse != null)
                {
                    if (mngAuthorizeStudentByParentInModelResponse == "SUCCESS")
                    {
                        return Ok(mngAuthorizeStudentByParentInModelResponse); // returns 200
                    }
                    else if (mngAuthorizeStudentByParentInModelResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();  // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, mngAuthorizeStudentByParentInModelResponse);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError); // returns 500
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoMngAuthorizeStudentByParentInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        #endregion

        #region GetMyProfile
        [HttpPost("GetMyProfile")]
        public IActionResult GetMyProfile([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var getMyProfileresponse = _commonMobileAppBAL.GetMyProfile(dtoBaseInModel);
                if (getMyProfileresponse != null)
                {
                    if (getMyProfileresponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getMyProfileresponse.Item2);
                        return Ok(getMyProfileresponse.Item2); // returns 200
                    }
                    else if (getMyProfileresponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();  // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getMyProfileresponse.Item1);    // returns 500  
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

        #region GetSystemAlertMessage Start

        [HttpPost("GetSystemAlertMessage")]
        public IActionResult GetSystemAlertMessage([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {

                var getSystemAlertMessageResponse = _commonMobileAppBAL.GetSystemAlertMessage(dtoBaseInModel);
                if (getSystemAlertMessageResponse != null)
                {
                    if (getSystemAlertMessageResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getSystemAlertMessageResponse.Item2);
                        return Ok(getSystemAlertMessageResponse.Item2); // returns 200
                    }
                    else if (getSystemAlertMessageResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();   // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getSystemAlertMessageResponse.Item1);  // returns 500 
                }
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500 
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);  // returns 500            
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

        #region GetFormsCount Start

        [HttpPost("GetFormsCount")]
        public IActionResult GetFormsCount([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var getFormsCountResponse = _commonMobileAppBAL.GetFormsCount(dtoBaseInModel);
                if (getFormsCountResponse != null)
                {
                    if (getFormsCountResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getFormsCountResponse.Item2);
                        return Ok(getFormsCountResponse.Item2); // returns 200
                    }
                    else if (getFormsCountResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();  // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getFormsCountResponse.Item1); // returns 500 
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

        #region GetIncompleteForm Start

        [HttpPost("GetIncompleteForm")]
        public IActionResult GetIncompleteForm([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var getIncompleteFormResponse = _commonMobileAppBAL.GetIncompleteForm(dtoBaseInModel);
                if (getIncompleteFormResponse != null)
                {
                    if (getIncompleteFormResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getIncompleteFormResponse.Item2);
                        return Ok(getIncompleteFormResponse.Item2); // returns 200
                    }
                    else if (getIncompleteFormResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();  // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getIncompleteFormResponse.Item1); // returns 500 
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

        #region GetUserName Start
        [HttpPost("GetMyUserName")]
        public IActionResult GetMyUserName([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {

                var getUserNameResponse = _commonMobileAppBAL.GetMyUserName(dtoBaseInModel);
                if (getUserNameResponse != null)
                {
                    if (getUserNameResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getUserNameResponse.Item2);
                        return Ok(getUserNameResponse.Item2); // returns 200
                    }
                    else if (getUserNameResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();  // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getUserNameResponse.Item1);   // returns 500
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

        #region GetCovid19Status Start

        [HttpPost("GetCovid19Status")]

        public IActionResult GetCovid19Status([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var getCovid19StatusResponse = _commonMobileAppBAL.GetCovid19Status(dtoBaseInModel);
                if (getCovid19StatusResponse != null)
                {
                    return Ok(getCovid19StatusResponse); // returns 200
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

        #region GetParentDetails
        [HttpPost("GetParentDetails")]
        public IActionResult GetParentDetails([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var GetParentDetailsResponse = _commonMobileAppBAL.GetParentDetails(dtoBaseInModel);
                if (GetParentDetailsResponse != null)
                {
                    if (GetParentDetailsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(GetParentDetailsResponse.Item2);
                        return Ok(GetParentDetailsResponse.Item2); // returns 200
                    }
                    else if (GetParentDetailsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, GetParentDetailsResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);    // returns 500
            }
        }
        #endregion

        #region GetState
        [HttpPost("GetState")]
        public IActionResult GetState([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var getStateResponse = _commonMobileAppBAL.GetState(dtoBaseInModel);
                if (getStateResponse != null)
                {
                    if (getStateResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getStateResponse.Item2);
                        return Ok(getStateResponse.Item2); // returns 200
                    }
                    else if (getStateResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getStateResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);    // returns 500
            }
        }
        #endregion

        #region MngParentGuardians
        [HttpPost("MngParentGuardians")]
        public IActionResult MngParentGuardians([FromBody] MngParentGuardiansInModel mngParentGuardiansInModel)
        {
            try
            {
                var mngParentGuardiansResponse = _commonMobileAppBAL.MngParentGuardians(mngParentGuardiansInModel);
                if (mngParentGuardiansResponse != null)
                {
                    if (mngParentGuardiansResponse == "SUCCESS")
                    {
                        return Ok(mngParentGuardiansResponse); // returns 200
                    }
                    else if (mngParentGuardiansResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();  // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, mngParentGuardiansResponse);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError); // returns 500
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, mngParentGuardiansInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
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

    }
}
