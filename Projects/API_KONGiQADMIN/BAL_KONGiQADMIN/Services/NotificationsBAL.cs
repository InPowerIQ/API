/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Rishi Priya V                         07-Apr-2025                         Initial         
, Usman S 
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using BAL_KONGiQADMIN.Services;
using DAL_KONGiQADMIN.Helpers;
using DAL_KONGiQADMIN.Models;
using DAL_KONGiQADMIN.Services;
using DAL_KONGiQADMIN.Helpers;
using DAL_KONGiQADMIN.Models;
using DAL_KONGiQADMIN.Services;

namespace BAL_KONGiQADMIN.Services
{
    public class NotificationsBAL : INotificationsBAL
    {
        private NotificationsDAL _notificationsDAL;

        public NotificationsBAL()
        {
            _notificationsDAL = new NotificationsDAL();
        }

        #region GetMessageTransactions Start

        public Tuple<string, IEnumerable<DtoGetMessageTransactionsOutModel>> GetMessageTransactions(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _notificationsDAL.GetMessageTransactions(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        #endregion 

        #region UpdateAppNotifications Start
        public string UpdateAppNotifications(DtoUpdAppNotificationsInModel dtoUpdAppNotificationsInModel)
        {
            try
            {
                return _notificationsDAL.UpdateAppNotifications(dtoUpdAppNotificationsInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoUpdAppNotificationsInModel.Token);
                return null;
            }
        }
        #endregion UpdatePushNotifications End

        #region MngSendReply Start
        public string MngSendReply(DtoMngSendReplyInModel dtoMngSendReplyInModel)
        {
            try
            {
                return _notificationsDAL.MngSendReply(dtoMngSendReplyInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoMngSendReplyInModel.Token);
                return null;
            }
        }
        #endregion  End

        #region DeleteTransactions Start
        public string DeleteTransactions(DtoDeleteTransactionsInModel dtoDeleteTransactionsInModel)
        {
            try
            {
                return _notificationsDAL.DeleteTransactions(dtoDeleteTransactionsInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoDeleteTransactionsInModel.Token);
                return null;
            }
        }
        #endregion 

        #region MsgTransactionsDetails Start
        public Tuple<string, DtoGetMsgtransactionsDetailsOutModel> GetMsgTransactionsDetails(DtoGetMsgtransactionsDetailsInModel dtoGetMsgtransactionsDetailsInModel)
        {
            try
            {
                return _notificationsDAL.GetMsgTransactionsDetails(dtoGetMsgtransactionsDetailsInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetMsgtransactionsDetailsInModel.Token);
                return null;
            }
        }
        #endregion MsgTransactionsDetails End

        #region AckNotifications Start
        public string AckNotifications(DtoAckNotificationsInModel dtoAckNotificationsInModel)
        {
            try
            {
                return _notificationsDAL.AckNotifications(dtoAckNotificationsInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoAckNotificationsInModel.Token);
                return null;
            }
        }
        #endregion AckNotifications End

        #region GetSendMessages Start

        public Tuple<string, IEnumerable<DtoGetSendMessagesOutModel>> GetSendMessages(DtoGetSendMessagesInModel dtoGetSendMessagesInModel)
        {
            try
            {
                return _notificationsDAL.GetSendMessages(dtoGetSendMessagesInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetSendMessagesInModel.Token);
                return null;
            }
        }

        #endregion

        #region GetViewMessage

        public Tuple<string, DtoGetViewMessageOutModel> GetViewMessage(DtoGetViewMessageInModel dtoGetViewMessageInModel)
        {
            try
            {
                return _notificationsDAL.GetViewMessage(dtoGetViewMessageInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetViewMessageInModel.Token);
                return null;
            }
        }

        #endregion

        #region GetRecipientList

        public Tuple<string, IEnumerable<DtoGetRecipientListOutModel>> GetRecipientList(DtoGetRecipientListInModel dtoGetRecipientListInModel)
        {
            try
            {
                return _notificationsDAL.GetRecipientList(dtoGetRecipientListInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetRecipientListInModel.Token);
                return null;
            }
        }

        #endregion

        #region GetAppNotification Start
        public Tuple<string, IEnumerable<DtoGetAppNotificationOutModel>> GetAppNotification(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _notificationsDAL.GetAppNotification(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        #endregion GetAppNotification End

    }
}