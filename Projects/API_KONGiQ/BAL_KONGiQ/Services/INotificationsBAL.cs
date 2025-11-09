/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Thangadurai A                           18-Feb-2025                        Initial   
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_KONGiQ.Models;

namespace BAL_KONGiQ.Services
{
    public interface INotificationsBAL
    {
        #region GetAppNotifications Start

        Tuple<string, IEnumerable<DtoGetAppNotificationsOutModel>> GetAppNotifications(DtoBaseInModel dtoBaseInModel);

        #endregion 

        #region UpdateAppNotifications Start
        string UpdateAppNotifications(DtoUpdAppNotificationsInModel dtoUpdAppNotificationsInModel);
        #endregion UpdatePushNotifications End

        #region MsgTransactionsDetails Start
        Tuple<string, DtoGetMsgtransactionsDetailsOutModel> GetMyMsgTransactionsDetails(DtoGetMsgtransactionsDetailsInModel dtoGetMsgtransactionsDetailsInModel);
        #endregion MsgTransactionsDetails End

        #region MsgTxns Start

        Tuple<string, DtoGetMyMsgTxnsOutModel> GetMyMsgTxns(DtoBaseInModel dtoBaseInModel);

        #endregion MsgTxns End

        #region GetMessageTransaction Start

        Tuple<string, IEnumerable<DtoGetMessageTransactionOutModel>> GetMessageTransaction(DtoBaseInModel dtoBaseInModel);

        #endregion 

        #region AckNotifications Start
        string AckNotifications(DtoAckNotificationsInModel dtoAckNotificationsInModel);
        #endregion AckNotifications End

        #region GetActivities Start

        Tuple<string, IEnumerable<DtoGetActivitiesOutModel>> GetActivities(DtoGetActivitiesInModel dtoGetActivitiesInModel);

        #endregion

        #region MngSendReply Start
        string MngSendReply(DtoMngSendReplyInModel dtoMngSendReplyInModel);

        #endregion MngSendReply  End
    }
}
