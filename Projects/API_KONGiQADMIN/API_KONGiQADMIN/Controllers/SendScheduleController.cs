/*============================================================================================================================================================================================================================
---------------------------------------API Objects----------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Controller                                      IBAL                                    BAL                                             DAL                                     Model                   
------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
SendScheduleController.cs                ISendScheduleBAL.cs                         SendScheduleBAL.cs                                 SendScheduleDAL.cs                   SendScheduleModels.cs  
                           
------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                   When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Usman S                             21-Apr-2025                        Initial
                    
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/

using BAL_KONGiQADMIN.Services;
using DAL_KONGiQADMIN.Helpers;
using DAL_KONGiQADMIN.Models;
using DAL_KONGiQADMIN.Helpers;
using DAL_KONGiQADMIN.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DAL_KONGiQADMIN.Services;

namespace API_KONGiQADMIN.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class SendScheduleController : ControllerBase
    {
        private readonly ISendScheduleBAL _sendScheduleBAL;

        public SendScheduleController(ISendScheduleBAL sendScheduleBAL)
        {
            _sendScheduleBAL = sendScheduleBAL;
        }

        #region GetTimeZone

        [HttpPost("GetTimeZone")]
        public IActionResult GetTimeZone([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {

                var getTimeZoneResponse = _sendScheduleBAL.GetTimeZone(dtoBaseInModel);
                if (getTimeZoneResponse != null)
                {
                    if (getTimeZoneResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getTimeZoneResponse.Item2);
                        return Ok(getTimeZoneResponse.Item2); // returns 200
                    }
                    else if (getTimeZoneResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();   // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getTimeZoneResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500 
            }
        }

        #endregion GetMessageTransactions End

        #region GetAlertTimeZone

        [HttpPost("GetAlertTimeZone")]
        public IActionResult GetAlertTimeZone([FromBody] DtoGetAlertTimeZoneInModel dtoGetAlertTimeZoneInModel)
        {
            try
            {

                var getAlertTimeZoneResponse = _sendScheduleBAL.GetAlertTimeZone(dtoGetAlertTimeZoneInModel);
                if (getAlertTimeZoneResponse != null)
                {
                    if (getAlertTimeZoneResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getAlertTimeZoneResponse.Item2);
                        return Ok(getAlertTimeZoneResponse.Item2); // returns 200
                    }
                    else if (getAlertTimeZoneResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();   // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getAlertTimeZoneResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetAlertTimeZoneInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500 
            }
        }

        #endregion  End

        #region GetAdminContextInformation

        [HttpPost("GetAdminContextInformation")]
        public IActionResult GetAdminContextInformation([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {

                var getAdminContextInformationResponse = _sendScheduleBAL.GetAdminContextInformation(dtoBaseInModel);
                if (getAdminContextInformationResponse != null)
                {
                    if (getAdminContextInformationResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getAdminContextInformationResponse.Item2);
                        return Ok(getAdminContextInformationResponse.Item2); // returns 200
                    }
                    else if (getAdminContextInformationResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();   // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getAdminContextInformationResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500 
            }
        }

        #endregion  End

        #region GetStudentRecipients       
        [HttpPost("GetStudentRecipients")]
        public IActionResult GetStudentRecipients([FromBody] DtoGetStudentRecipientsInmodel dtoGetStudentRecipientsInmodel)
        {
            try
            {
                var getStudentRecipientsResponse = _sendScheduleBAL.GetStudentRecipients(dtoGetStudentRecipientsInmodel);
                if (getStudentRecipientsResponse != null)
                {
                    if (getStudentRecipientsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getStudentRecipientsResponse.Item2);
                        return Ok(getStudentRecipientsResponse.Item2);
                    }
                    else if (getStudentRecipientsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getStudentRecipientsResponse.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetStudentRecipientsInmodel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        #endregion

        #region GetSelectRecipients

        [HttpPost("GetSelectRecipients")]
        public IActionResult GetSelectRecipients([FromBody] DtoGetSelectRecipientsInModel dtoGetSelectRecipientsInModel)
        {
            try
            {
                var getSelectRecipientsResponse = _sendScheduleBAL.GetSelectRecipients(dtoGetSelectRecipientsInModel);
                if (getSelectRecipientsResponse != null)
                {
                    if (getSelectRecipientsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getSelectRecipientsResponse.Item2);
                        return Ok(getSelectRecipientsResponse.Item2);
                    }
                    else if (getSelectRecipientsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getSelectRecipientsResponse.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetSelectRecipientsInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        #endregion

        #region GetEditRecipients Start
        [HttpPost("GetEditRecipients")]
        public IActionResult GetEditRecipients([FromBody] DtoGetEditRecipientsInModel dtoGetEditRecipientsInModel)
        {
            try
            {

                var getEditRecipientsResponse = _sendScheduleBAL.GetEditRecipients(dtoGetEditRecipientsInModel);
                if (getEditRecipientsResponse != null)
                {
                    if (getEditRecipientsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getEditRecipientsResponse.Item2);
                        return Ok(getEditRecipientsResponse.Item2); // returns 200
                    }
                    else if (getEditRecipientsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();  // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getEditRecipientsResponse.Item1);  // returns 500 
                }
                return StatusCode(StatusCodes.Status500InternalServerError); // returns 500 
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetEditRecipientsInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError); // returns 500  
            }
        }

        #endregion

        #region GetPersonalRecipients

        [HttpPost("GetPersonalRecipients")]
        public IActionResult GetPersonalRecipients([FromBody] DtoGetPersonalRecipientsInModel dtoGetPersonalRecipientsInModel)
        {
            try
            {

                var getPersonalRecipientsResponse = _sendScheduleBAL.GetPersonalRecipients(dtoGetPersonalRecipientsInModel);
                if (getPersonalRecipientsResponse != null)
                {
                    if (getPersonalRecipientsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getPersonalRecipientsResponse.Item2);
                        return Ok(getPersonalRecipientsResponse.Item2); // returns 200
                    }
                    else if (getPersonalRecipientsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();   // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getPersonalRecipientsResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetPersonalRecipientsInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500 
            }
        }

        #endregion  End

        #region ManageSendMessages

        [HttpPost("ManageSendMessages")]
        public IActionResult ManageSendMessages([FromBody] DtoManageSendMessagesInModel dtoManageSendMessagesInModel)
        {
            try
            {
                var manageSendMessagesResponse = _sendScheduleBAL.ManageSendMessages(dtoManageSendMessagesInModel);
                if (manageSendMessagesResponse != null)
                {
                    if (manageSendMessagesResponse == "SUCCESS")
                    {
                        return Ok(manageSendMessagesResponse);
                    }
                    else if (manageSendMessagesResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, manageSendMessagesResponse);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoManageSendMessagesInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        #endregion

        #region GetAdminAndStaffRecipients
        [HttpPost("GetAdminAndStaffRecipients")]
        public IActionResult GetAdminAndStaffRecipients([FromBody] DtoGetAdminAndStaffRecipientsInModel dtoGetAdminAndStaffRecipientsInModel)
        {
            try
            {
                var getAdminAndStaffRecipientsReponse = _sendScheduleBAL.GetAdminAndStaffRecipients(dtoGetAdminAndStaffRecipientsInModel);
                if (getAdminAndStaffRecipientsReponse != null)
                {
                    if (getAdminAndStaffRecipientsReponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getAdminAndStaffRecipientsReponse.Item2);
                        return Ok(getAdminAndStaffRecipientsReponse.Item2); // returns 200
                    }
                    else if (getAdminAndStaffRecipientsReponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();  // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getAdminAndStaffRecipientsReponse.Item1);  // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);    // returns 500
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetAdminAndStaffRecipientsInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);    // returns 500 
            }
        }
        #endregion

        #region GetStudentInformation
        [HttpPost("GetStudentInformation")]
        public IActionResult GetStudentInformation([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var getStudentInformationReponse = _sendScheduleBAL.GetStudentInformation(dtoBaseInModel);
                if (getStudentInformationReponse != null)
                {
                    if (getStudentInformationReponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getStudentInformationReponse.Item2);
                        return Ok(getStudentInformationReponse.Item2); // returns 200
                    }
                    else if (getStudentInformationReponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();  // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getStudentInformationReponse.Item1);  // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);    // returns 500
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);    // returns 500 
            }
        }
        #endregion
    }
}
