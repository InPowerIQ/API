/*=======================================================================================================================================================================================================
-------------------------------------------------------------------API Objects---------------------------------------------------------------------------------------------------------------------------
Controller                               IBAL                         	 BAL		 			        DAL		 			                Model                   
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
StudentInformationController.cs          IStudentInformationBAL.cs      StudentInformationBAL.cs   		StudentInformationDAL.cs		    StudentInformationModels.cs  
                           
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			    When                                What 
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Ruba P                       	        7-Apr-2025             		        Initial

Usman S                                 24-Apr-2025                         Added New Method for SendPortalUserInvite
                    
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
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
    public class StudentInformationController : Controller
    {
        private readonly IStudentInformationBAL _StudentInformationBAL;
        private readonly IConfiguration _configuration;
        public StudentInformationController(IStudentInformationBAL studentInformationBAL,
          IConfiguration configuration)
        {
            _StudentInformationBAL = studentInformationBAL;
            _configuration = configuration;
        }

        #region GetStudentSportPosition
        [HttpPost("GetStudentSportPosition")]
        public IActionResult GetStudentSportPosition([FromBody] DtoGetStuSportPosInModel dtoGetStuSportPosInModel)
        {
            try
            {
                var getStudentSportPositionResponse = _StudentInformationBAL.GetStudentSportPosition(dtoGetStuSportPosInModel);
                if (getStudentSportPositionResponse != null)
                {
                    if (getStudentSportPositionResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getStudentSportPositionResponse.Item2);
                        return Ok(getStudentSportPositionResponse.Item2);
                    }
                    else if (getStudentSportPositionResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getStudentSportPositionResponse.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetStuSportPosInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
        #endregion GetStudentSportPosition
       
        #region GetAthleteInfo
        [HttpPost("GetAthleteInfo")]
        public IActionResult GetAthleteInfo([FromBody] DtoGetAthleteInfoInModel dtoGetAthleteInfoInModel)
        {
            try
            {
                var getAthleteInfoResponse = _StudentInformationBAL.GetAthleteInfo(dtoGetAthleteInfoInModel);
                if (getAthleteInfoResponse != null)
                {
                    if (getAthleteInfoResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getAthleteInfoResponse.Item2);
                        return Ok(getAthleteInfoResponse.Item2);
                    }
                    else if (getAthleteInfoResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getAthleteInfoResponse.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetAthleteInfoInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
        #endregion GetAthleteInfo

        #region GetUOM
        [HttpPost("GetUOM")]
        public IActionResult GetUOM([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var getUOMResponse = _StudentInformationBAL.GetUOM(dtoBaseInModel);
                if (getUOMResponse != null)
                {
                    if (getUOMResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getUOMResponse.Item2);
                        return Ok(getUOMResponse.Item2);
                    }
                    else if (getUOMResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getUOMResponse.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
        #endregion GetUOM

        #region GetFileAttachments
        [HttpPost("GetFileAttachments")]
        public IActionResult GetFileAttachments([FromBody] DtoGetFileAttachmentsInModel dtoGetFileAttachmentsInModel)
        {
            try
            {
                var getFileAttachmentsResponse = _StudentInformationBAL.GetFileAttachments(dtoGetFileAttachmentsInModel);
                if (getFileAttachmentsResponse != null)
                {
                    if (getFileAttachmentsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getFileAttachmentsResponse.Item2);
                        return Ok(getFileAttachmentsResponse.Item2);
                    }
                    else if (getFileAttachmentsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getFileAttachmentsResponse.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetFileAttachmentsInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
        #endregion GetFileAttachments

        #region GetMedicalAlerts
        [HttpPost("GetMedicalAlerts")]
        public IActionResult GetMedicalAlerts([FromBody] DtoGetMedAlertsInModel dtoGetMedAlertsInModel)
        {
            try
            {
                var getMedicalAlertsResponse = _StudentInformationBAL.GetMedicalAlerts(dtoGetMedAlertsInModel);
                if (getMedicalAlertsResponse != null)
                {
                    if (getMedicalAlertsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getMedicalAlertsResponse.Item2);
                        return Ok(getMedicalAlertsResponse.Item2);
                    }
                    else if (getMedicalAlertsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getMedicalAlertsResponse.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetMedAlertsInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
        #endregion GetMedicalAlerts

        #region UnlockUser
        [HttpPost("UnlockUser")]
        public IActionResult UnlockUser([FromBody] DtoUnlockUserInModel dtoUnlockUserInModel)
        {
            try
            {
                var unlockUserResponse = _StudentInformationBAL.UnlockUser(dtoUnlockUserInModel);
                if (unlockUserResponse != null)
                {
                    if (unlockUserResponse == "SUCCESS")
                    {                       
                        return Ok(unlockUserResponse);
                    }
                    else if (unlockUserResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, unlockUserResponse);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoUnlockUserInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
        #endregion UnlockUser

        #region GetStrTrainings
        [HttpPost("GetStrTrainings")]
        public IActionResult GetStrTrainings([FromBody] DtoGetStrTrainingsInModel dtoGetStrTrainingsInModel)
        {
            try
            {
                var getStrTrainingsResponse = _StudentInformationBAL.GetStrTrainings(dtoGetStrTrainingsInModel);
                if (getStrTrainingsResponse != null)
                {
                    if (getStrTrainingsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getStrTrainingsResponse.Item2);
                        return Ok(getStrTrainingsResponse.Item2);
                    }
                    else if (getStrTrainingsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getStrTrainingsResponse.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetStrTrainingsInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
        #endregion GetStrTrainings

        #region GetWgtHistGraph
        [HttpPost("GetWgtHistGraph")]
        public IActionResult GetWgtHistGraph([FromBody] DtoGetWgtHistGraphInModel dtoGetWgtHistGraphInModel)
        {
            try
            {
                var getWgtHistGraphResponse = _StudentInformationBAL.GetWgtHistGraph(dtoGetWgtHistGraphInModel);
                if (getWgtHistGraphResponse != null)
                {
                    if (getWgtHistGraphResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getWgtHistGraphResponse.Item2);
                        return Ok(getWgtHistGraphResponse.Item2);
                    }
                    else if (getWgtHistGraphResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getWgtHistGraphResponse.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetWgtHistGraphInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
        #endregion GetWgtHistGraph

        #region GetStrHistGraph
        [HttpPost("GetStrHistGraph")]
        public IActionResult GetStrHistGraph([FromBody] DtoGetStrHistGraphInModel dtoGetStrHistGraphInModel)
        {
            try
            {
                var getStrHistGraphResponse = _StudentInformationBAL.GetStrHistGraph(dtoGetStrHistGraphInModel);
                if (getStrHistGraphResponse != null)
                {
                    if (getStrHistGraphResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getStrHistGraphResponse.Item2);
                        return Ok(getStrHistGraphResponse.Item2);
                    }
                    else if (getStrHistGraphResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getStrHistGraphResponse.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetStrHistGraphInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
        #endregion GetStrHistGraph

        #region MngUpdateCovidSurFlag
        [HttpPost("MngUpdateCovidSurFlag")]
        public IActionResult MngUpdateCovidSurFlag([FromBody] DtoMngUpdateCovidSurFlagInModel dtoMngUpdateCovidSurFlagInModel)
        {
            try
            {
                var mngUpdateCovidSurFlagResponse = _StudentInformationBAL.MngUpdateCovidSurFlag(dtoMngUpdateCovidSurFlagInModel);
                if (mngUpdateCovidSurFlagResponse != null)
                {
                    if (mngUpdateCovidSurFlagResponse == "SUCCESS")
                    {
                        return Ok(mngUpdateCovidSurFlagResponse);
                    }
                    else if (mngUpdateCovidSurFlagResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, mngUpdateCovidSurFlagResponse);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoMngUpdateCovidSurFlagInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
        #endregion MngUpdateCovidSurFlag

        #region MngAthleteInfo
        [HttpPost("MngAthleteInfo")]
        public IActionResult MngAthleteInfo([FromBody] DtoMngAthleteInfoInModel dtoMngAthleteInfoInModel)
        {
            try
            {
                var mngAthleteInfoResponse = _StudentInformationBAL.MngAthleteInfo(dtoMngAthleteInfoInModel);
                if (mngAthleteInfoResponse != null)
                {
                    if (mngAthleteInfoResponse == "SUCCESS")
                    {
                        return Ok(mngAthleteInfoResponse);
                    }
                    else if (mngAthleteInfoResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, mngAthleteInfoResponse);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoMngAthleteInfoInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
        #endregion MngAthleteInfo

        #region MngContactInfo
        [HttpPost("MngContactInfo")]
        public IActionResult MngContactInfo([FromBody] DtoMngContactInfoInModel dtoMngContactInfoInModel)
        {
            try
            {
                var mngContactInfoResponse = _StudentInformationBAL.MngContactInfo(dtoMngContactInfoInModel);
                if (mngContactInfoResponse != null)
                {
                    if (mngContactInfoResponse == "SUCCESS")
                    {
                        return Ok(mngContactInfoResponse);
                    }
                    else if (mngContactInfoResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    else if(mngContactInfoResponse == "EMAIL AND CELL ALREADY EXIST" || mngContactInfoResponse == "CELL ALREADY EXIST" || mngContactInfoResponse == "EMAIL ALREADY EXIST")
                    {
                        return StatusCode(StatusCodes.Status406NotAcceptable, mngContactInfoResponse);
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, mngContactInfoResponse);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoMngContactInfoInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
        #endregion MngContactInfo

        #region GetAllergyTypes

        [HttpPost("GetAllergyTypes")]
        public IActionResult GetAllergyTypes([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var getAllergyTypesResponse = _StudentInformationBAL.GetAllergyTypes(dtoBaseInModel);
                if (getAllergyTypesResponse != null)
                {
                    if (getAllergyTypesResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getAllergyTypesResponse.Item2);
                        return Ok(getAllergyTypesResponse.Item2); // returns 200
                    }
                    else if (getAllergyTypesResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();   // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getAllergyTypesResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500 
            }
        }

        #endregion GetAllergyTypes End

        #region GetEditAlerts Start

        [HttpPost("GetEditAlerts")]
        public IActionResult GetEditAlerts([FromBody] DtoGetEditAlertsInModel dtoGetEditAlertsInModel)
        {
            try
            {
                var getEditAlertsResponse = _StudentInformationBAL.GetEditAlerts(dtoGetEditAlertsInModel);
                if (getEditAlertsResponse != null)
                {
                    if (getEditAlertsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getEditAlertsResponse.Item2);
                        return Ok(getEditAlertsResponse.Item2); // returns 200
                    }
                    else if (getEditAlertsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();   // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getEditAlertsResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetEditAlertsInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500 
            }
        }

        #endregion

        #region SendPortalUserInvite

        [HttpPost("SendPortalUserInvite")]
        public IActionResult SendPortalUserInvite([FromBody] DtoSendPortalUserInviteInModel dtoSendPortalUserInviteInModel)
        {
            try
            {
                string inviteurl = dtoSendPortalUserInviteInModel.InviteType == "FORGOT_PASSWORD" ? _configuration["InviteUrlSettings:ResetPasswordUrl"] : _configuration["InviteUrlSettings:NewUserUrl"];
                dtoSendPortalUserInviteInModel.RequestingUrl = inviteurl;
                dtoSendPortalUserInviteInModel.SelfRegBaseURL = _configuration["InviteUrlSettings:SelfRegistrationUrl"];
                var sendPortalUserInviteResponse = _StudentInformationBAL.SendPortalUserInvite(dtoSendPortalUserInviteInModel);
                if (sendPortalUserInviteResponse != null)
                {
                    if (sendPortalUserInviteResponse == "SUCCESS")
                    {
                        return Ok(sendPortalUserInviteResponse);// returns 200
                    }

                    else if (sendPortalUserInviteResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, sendPortalUserInviteResponse);
                }
                return StatusCode(StatusCodes.Status500InternalServerError); // returns 400
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoSendPortalUserInviteInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        #endregion

        #region GetStudentList
        [HttpPost("GetStudentList")]
        public IActionResult GetStudentList([FromBody] DtoGetStudentListInModel dtoGetStudentListInModel)
        {
            try
            {
                var getStudentListResponse = _StudentInformationBAL.GetStudentList(dtoGetStudentListInModel);
                if (getStudentListResponse != null)
                {
                    if (getStudentListResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getStudentListResponse.Item2);
                        return Ok(getStudentListResponse.Item2);
                    }
                    else if (getStudentListResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getStudentListResponse.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetStudentListInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
        #endregion GetStudentList
    }
}
