/*=======================================================================================================================================================================================================
-------------------------------------------------------------------API Objects---------------------------------------------------------------------------------------------------------------------------
Controller                                          IBAL                         	         BAL		 			                 DAL		 			                Model                   
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
NotificationsController.cs                    INotificationsBAL.cs                    NotificationsBAL .cs   		          NotificationsDAL.cs		              NotificationsModel.cs  
                           
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			    When                                What 
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Rishi Priya V                        07-Apr-2025                           Initial
, Usman S       

Dharsa MD                            09-Apr-2025                           Added GetSendMessages,GetViewMessage and GetRecipientList methods
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using BAL_KONGiQADMIN.Services;
using DAL_KONGiQADMIN.Helpers;
using DAL_KONGiQADMIN.Models;
using DAL_KONGiQADMIN.Helpers;
using DAL_KONGiQADMIN.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_KONGiQADMIN.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationsController : ControllerBase
    {
        private readonly INotificationsBAL _notificationsBAL;

        public NotificationsController(INotificationsBAL notificationsBAL)
        {
            _notificationsBAL = notificationsBAL;
        }

        #region GetMessageTransactions

        [HttpPost("GetMessageTransactions")]
        public IActionResult GetMessageTransactions([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {

                var geMessageTransactionsResponse = _notificationsBAL.GetMessageTransactions(dtoBaseInModel);
                if (geMessageTransactionsResponse != null)
                {
                    if (geMessageTransactionsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(geMessageTransactionsResponse.Item2);
                        return Ok(geMessageTransactionsResponse.Item2); // returns 200
                    }
                    else if (geMessageTransactionsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();   // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, geMessageTransactionsResponse.Item1);   // returns 500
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

        #region UpdateAppNotifications

        [HttpPost("UpdateAppNotifications")]
        public IActionResult UpdateAppNotifications([FromBody] DtoUpdAppNotificationsInModel dtoUpdAppNotificationsInModel)
        {
            try
            {
                var UpdateAppNotificationsResponse = _notificationsBAL.UpdateAppNotifications(dtoUpdAppNotificationsInModel);
                if (UpdateAppNotificationsResponse != null)
                {
                    if (UpdateAppNotificationsResponse == "SUCCESS")
                    {
                        return Ok(UpdateAppNotificationsResponse); // returns 200
                    }
                    else if (UpdateAppNotificationsResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();  // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, UpdateAppNotificationsResponse);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError); // returns 500
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoUpdAppNotificationsInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        #endregion

        #region MngSendReply

        [HttpPost("MngSendReply")]
        public IActionResult MngSendReply([FromBody] DtoMngSendReplyInModel dtoMngSendReplyInModel)
        {
            try
            {
                var mngSendReplyResponse = _notificationsBAL.MngSendReply(dtoMngSendReplyInModel);
                if (mngSendReplyResponse != null)
                {
                    if (mngSendReplyResponse == "SUCCESS")
                    {
                        return Ok(mngSendReplyResponse); // returns 200
                    }
                    else if (mngSendReplyResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();  // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, mngSendReplyResponse);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError); // returns 500
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoMngSendReplyInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);  // returns 500  
            }
        }
        #endregion

        #region DeleteTransactions Start

        [HttpPost("DeleteTransactions")]
        public IActionResult DeleteTransactions([FromBody] DtoDeleteTransactionsInModel dtoDeleteTransactionsInModel)
        {
            try
            {
                var deleteTransactionsNewResponse = _notificationsBAL.DeleteTransactions(dtoDeleteTransactionsInModel);
                if (deleteTransactionsNewResponse != null)
                {
                    if (deleteTransactionsNewResponse == "SUCCESS")
                    {
                        return Ok(deleteTransactionsNewResponse); // returns 200
                    }
                    else if (deleteTransactionsNewResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();  // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, deleteTransactionsNewResponse);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError); // returns 500
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoDeleteTransactionsInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }
        #endregion  End

        #region GetMsgTransactionsDetails

        [HttpPost("GetMsgTransactionsDetails")]
        public IActionResult GetMsgTransactionsDetails([FromBody] DtoGetMsgtransactionsDetailsInModel dtoGetMsgtransactionsDetailsInModel)
        {
            try
            {
                var getMsgTransactionsdetailsResponse = _notificationsBAL.GetMsgTransactionsDetails(dtoGetMsgtransactionsDetailsInModel);
                if (getMsgTransactionsdetailsResponse != null)
                {
                    if (getMsgTransactionsdetailsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getMsgTransactionsdetailsResponse.Item2);
                        return Ok(getMsgTransactionsdetailsResponse.Item2); // returns 200
                    }
                    else if (getMsgTransactionsdetailsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getMsgTransactionsdetailsResponse.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetMsgtransactionsDetailsInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        #endregion

        #region AckNotifications

        [HttpPost("AckNotifications")]
        public IActionResult AckNotifications([FromBody] DtoAckNotificationsInModel dtoAckNotificationsInModel)
        {
            try
            {
                var AckNotificationsResponse = _notificationsBAL.AckNotifications(dtoAckNotificationsInModel);
                if (AckNotificationsResponse != null)
                {
                    if (AckNotificationsResponse == "SUCCESS")
                    {
                        return Ok(AckNotificationsResponse); // returns 200
                    }
                    else if (AckNotificationsResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();  // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, AckNotificationsResponse);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError); // returns 500
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoAckNotificationsInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        #endregion

        #region GetSendMessages Start
        [HttpPost("GetSendMessages")]
        public IActionResult GetSendMessages([FromBody] DtoGetSendMessagesInModel dtoGetSendMessagesInModel)
        {
            try
            {
                var getSendMessagesResponse = _notificationsBAL.GetSendMessages(dtoGetSendMessagesInModel);
                if (getSendMessagesResponse != null)
                {
                    if (getSendMessagesResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getSendMessagesResponse.Item2);
                        return Ok(getSendMessagesResponse.Item2); // returns 200
                    }
                    else if (getSendMessagesResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();  // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getSendMessagesResponse.Item1);  // returns 500 
                }
                return StatusCode(StatusCodes.Status500InternalServerError); // returns 500 
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetSendMessagesInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError); // returns 500  
            }
        }

        #endregion

        #region GetViewMessage Start

        [HttpPost("GetViewMessage")]
        public IActionResult GetViewMessage([FromBody] DtoGetViewMessageInModel dtoGetViewMessageInModel)
        {
            try
            {
                var getViewMessageResponse = _notificationsBAL.GetViewMessage(dtoGetViewMessageInModel);
                if (getViewMessageResponse != null)
                {
                    if (getViewMessageResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getViewMessageResponse.Item2);
                        return Ok(getViewMessageResponse.Item2); // returns 200
                    }
                    else if (getViewMessageResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();   // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getViewMessageResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetViewMessageInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500 
            }
        }

        #endregion

        #region GetRecipientList Start

        [HttpPost("GetRecipientList")]
        public IActionResult GetRecipientList([FromBody] DtoGetRecipientListInModel dtoGetRecipientListInModel)
        {
            try
            {
                var getRecipientListResponse = _notificationsBAL.GetRecipientList(dtoGetRecipientListInModel);
                if (getRecipientListResponse != null)
                {
                    if (getRecipientListResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getRecipientListResponse.Item2);
                        return Ok(getRecipientListResponse.Item2); // returns 200
                    }
                    else if (getRecipientListResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();   // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getRecipientListResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetRecipientListInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500 
            }
        }

        #endregion

        #region GetAppNotification Start

        [HttpPost("GetAppNotification")]
        public IActionResult GetAppNotification([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {

                var getAppNotificationResponse = _notificationsBAL.GetAppNotification(dtoBaseInModel);
                if (getAppNotificationResponse != null)
                {
                    if (getAppNotificationResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getAppNotificationResponse.Item2);
                        return Ok(getAppNotificationResponse.Item2); // returns 200
                    }
                    else if (getAppNotificationResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();   // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getAppNotificationResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500 
            }
        }

        #endregion GetAppNotification End

    }
}