/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Rishi Priya V                         07-Apr-2025                         Initial   
, Usman S 
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_KONGiQADMIN.Models;
using DAL_KONGiQADMIN.Models;

namespace BAL_KONGiQADMIN.Services
{
    public interface INotificationsBAL
    {
        #region GetMessageTransactions Start

        Tuple<string, IEnumerable<DtoGetMessageTransactionsOutModel>> GetMessageTransactions(DtoBaseInModel dtoBaseInModel);

        #endregion 

        #region UpdateAppNotifications Start
        string UpdateAppNotifications(DtoUpdAppNotificationsInModel dtoUpdAppNotificationsInModel);

        #endregion UpdatePushNotifications End

        #region MngSendReply Start
        string MngSendReply(DtoMngSendReplyInModel dtoMngSendReplyInModel);

        #endregion MngSendReply  End

        #region DeleteTransactions Start
        string DeleteTransactions(DtoDeleteTransactionsInModel dtoDeleteTransactionsInModel);

        #endregion

        #region MsgTransactionsDetails Start
        Tuple<string, DtoGetMsgtransactionsDetailsOutModel> GetMsgTransactionsDetails(DtoGetMsgtransactionsDetailsInModel dtoGetMsgtransactionsDetailsInModel);

        #endregion MsgTransactionsDetails End

        #region AckNotifications Start
        string AckNotifications(DtoAckNotificationsInModel dtoAckNotificationsInModel);

        #endregion AckNotifications End

        #region GetSendMessages Start

        Tuple<string, IEnumerable<DtoGetSendMessagesOutModel>> GetSendMessages(DtoGetSendMessagesInModel dtoGetSendMessagesInModel);

        #endregion

        #region GetViewMessage

        Tuple<string, DtoGetViewMessageOutModel> GetViewMessage(DtoGetViewMessageInModel dtoGetViewMessageInModel);

        #endregion

        #region GetRecipientList Start

        Tuple<string, IEnumerable<DtoGetRecipientListOutModel>> GetRecipientList(DtoGetRecipientListInModel dtoGetRecipientListInModel);

        #endregion

        #region GetAppNotification Start

        Tuple<string, IEnumerable<DtoGetAppNotificationOutModel>> GetAppNotification(DtoBaseInModel dtoBaseInModel);

        #endregion GetAppNotification End

    }
}