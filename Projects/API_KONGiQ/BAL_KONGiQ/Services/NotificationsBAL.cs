/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Thangadurai A                           18-Feb-2025                        Initial         
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_KONGiQ.Helpers;
using DAL_KONGiQ.Models;
using DAL_KONGiQ.Services;

namespace BAL_KONGiQ.Services
{
    public class NotificationsBAL : INotificationsBAL
    {
        private NotificationsDAL _notificationsDAL;

        public NotificationsBAL()
        {
            _notificationsDAL = new NotificationsDAL();
        }
        #region GetAppNotifications Start

        public Tuple<string, IEnumerable<DtoGetAppNotificationsOutModel>> GetAppNotifications(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _notificationsDAL.GetAppNotifications(dtoBaseInModel);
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

        #region MsgTransactionsDetails Start
        public Tuple<string, DtoGetMsgtransactionsDetailsOutModel> GetMyMsgTransactionsDetails(DtoGetMsgtransactionsDetailsInModel dtoGetMsgtransactionsDetailsInModel)
        {
            try
            {
                return _notificationsDAL.GetMyMsgTransactionsDetails(dtoGetMsgtransactionsDetailsInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetMsgtransactionsDetailsInModel.Token);
                return null;
            }
        }
        #endregion MsgTransactionsDetails End

        #region MsgTxns Start

        public Tuple<string, DtoGetMyMsgTxnsOutModel> GetMyMsgTxns(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _notificationsDAL.GetMyMsgTxns(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        #endregion MsgTxns End

        #region GetMessageTransaction Start

        public Tuple<string, IEnumerable<DtoGetMessageTransactionOutModel>> GetMessageTransaction(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _notificationsDAL.GetMessageTransaction(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        #endregion 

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

        #region GetActivities Start

        public Tuple<string, IEnumerable<DtoGetActivitiesOutModel>> GetActivities(DtoGetActivitiesInModel dtoGetActivitiesInModel)
        {
            try
            {
                return _notificationsDAL.GetActivities(dtoGetActivitiesInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetActivitiesInModel.Token);
                return null;
            }
        }

        #endregion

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
        #endregion GetSendReply End

    }
}
