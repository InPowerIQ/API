/*=======================================================================================================================================================================================================
-------------------------------------------------------------------API Objects---------------------------------------------------------------------------------------------------------------------------
Controller                                                   IBAL                         	            BAL		 			                        DAL		 			                     Model                   
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
NotificationsController.cs                   INotificationsBAL.cs              NotificationsBAL .cs   		         NotificationsDAL.cs		  NotificationsModel.cs  
                           
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			    When                                What 
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Thangadurai A                         18-Feb-2025                        Initial
                    
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/

using BAL_KONGiQ.Services;
using DAL_KONGiQ.Helpers;
using DAL_KONGiQ.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_KONGiQ.Controllers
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
        #region GetAppNotifications
        [HttpPost("GetAppNotifications")]
        public IActionResult GetAppNotifications([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {

                var getAppNotificationsResponse = _notificationsBAL.GetAppNotifications(dtoBaseInModel);
                if (getAppNotificationsResponse != null)
                {
                    if (getAppNotificationsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getAppNotificationsResponse.Item2);
                        return Ok(getAppNotificationsResponse.Item2); // returns 200
                    }
                    else if (getAppNotificationsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getAppNotificationsResponse.Item1);   // returns 500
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

        #region GetMyMsgTransactionsDetails

        [HttpPost("GetMyMsgTransactionsDetails")]
        public IActionResult GetMyMsgTransactionsDetails([FromBody] DtoGetMsgtransactionsDetailsInModel dtoGetMsgtransactionsDetailsInModel)
        {
            try
            {
                var getMsgTransactionsdetailsResponse = _notificationsBAL.GetMyMsgTransactionsDetails(dtoGetMsgtransactionsDetailsInModel);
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

        #region GetMyMsgTxns

        [HttpPost("GetMyMsgTxns")]
        public IActionResult GetMyMsgTxns([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {

                var getMsgTxnsResponse = _notificationsBAL.GetMyMsgTxns(dtoBaseInModel);
                if (getMsgTxnsResponse != null)
                {
                    if (getMsgTxnsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getMsgTxnsResponse.Item2);
                        return Ok(getMsgTxnsResponse.Item2); // returns 200
                    }
                    else if (getMsgTxnsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();   // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getMsgTxnsResponse.Item1);   // returns 500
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

        #region GetMessageTransaction

        [HttpPost("GetMessageTransaction")]
        public IActionResult GetMessageTransaction([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {

                var getMessageTransactionResponse = _notificationsBAL.GetMessageTransaction(dtoBaseInModel);
                if (getMessageTransactionResponse != null)
                {
                    if (getMessageTransactionResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getMessageTransactionResponse.Item2);
                        return Ok(getMessageTransactionResponse.Item2); // returns 200
                    }
                    else if (getMessageTransactionResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();   // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getMessageTransactionResponse.Item1);   // returns 500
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

        #region GetActivities
        [HttpPost("GetActivities")]
        public IActionResult GetActivities([FromBody] DtoGetActivitiesInModel dtoGetActivitiesInModel)
        {
            try
            {

                var getActivitiesResponse = _notificationsBAL.GetActivities(dtoGetActivitiesInModel);
                if (getActivitiesResponse != null)
                {
                    if (getActivitiesResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getActivitiesResponse.Item2);
                        return Ok(getActivitiesResponse.Item2); // returns 200
                    }
                    else if (getActivitiesResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getActivitiesResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetActivitiesInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);    // returns 500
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
    }
}
