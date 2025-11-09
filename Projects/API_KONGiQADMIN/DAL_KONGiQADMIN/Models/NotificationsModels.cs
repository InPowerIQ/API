/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Rishi Priya V                         07-Apr-2025                         Initial   
, Usman S 
--------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_KONGiQADMIN.Helpers;
using DAL_KONGiQADMIN.Helpers;
using System.ComponentModel.DataAnnotations;

namespace DAL_KONGiQADMIN.Models
{   

    #region GetMessageTransactions Start

        public class DtoGetMessageTransactionsOutModel
        {
            [IDORStrLength]
            public string? MsgTxnID { get; set; }

            [IDORStrLength]
            public string? SendPortUserID { get; set; }

            [StringLength(255)]
            public string? MsgDesc { get; set; }

            [StringLength(255)]
            public string? Subject { get; set; }

            [StringLength(4000)]
            public string? TextMsg { get; set; }

            [StringLength(50)]
            public string? MsgFrom { get; set; }

            [StringLength(10)]
            public string? Type { get; set; }

            [IDORStrLength]
            public string? MsgTxnRecpID { get; set; }

            [DataType(DataType.DateTime)]
            public DateTime? MsgSentDate { get; set; }

            [DataType(DataType.DateTime)]
            public DateTime? SentDate { get; set; }

            [DataType(DataType.DateTime)]
            public DateTime? MessageTime { get; set; }

            [StringLength(10)]
            public string? SmsAckFlag { get; set; }

            [StringLength(10)]
            public string? EmailAckFlag { get; set; }

            [StringLength(10)]
            public string? RecpAckInApp { get; set; }

            [StringLength(int.MaxValue)]
            public string? NotifyReadOrder { get; set; }

            [StringLength(25)]
            public string? WrkTimeZoneCode { get; set; }

            [DataType(DataType.DateTime)]
            public DateTime? MsgOrder { get; set; }
        }
    #endregion

    #region UpdAppNotifications
    public class DtoUpdAppNotificationsInModel : DtoBaseInModel
    {

        [IDORStrLength]
        public string? MsgTxnID { get; set; }

    }
    #endregion

    #region MngSendReply Start
    public class DtoMngSendReplyInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? ParentMsgTxnID { get; set; }

        [IDORStrLength]
        public string? ToPortUserID { get; set; }

        [INPQStringLength(10)]
        [AntiXssText]
        public string? ParticipantSource { get; set; }

        [INPQStringLength(4000)]
        [AntiXssText]
        public string? Msg { get; set; }

        [INPQStringLength(50)]
        [AntiXssText]
        public string? From { get; set; }

    }

    #endregion MngSendReply End

    #region DeleteTransactions Start
    public class DtoDeleteTransactionsInModel : DtoBaseInModel
    {

        [IDORStrLength]
        public string? MsgTxnID { get; set; }

    }
    #endregion

    #region MsgTransactionsDetails Start

    public class DtoGetMsgtransactionsDetailsInModel : DtoBaseInModel
    {

        [IDORStrLength]
        public string? MsgTxnID { get; set; }

        [INPQStringLength(20)]
        [AntiXssText]
        public string? NotifyType { get; set; }

    }

    public class DtoGetMsgDataOutModel
    {
        [StringLength(1)]
        public string? SmsFlag { get; set; }

        [StringLength(175)]
        public string? TextMsg { get; set; }

        [StringLength(1)]
        public string? EmailFlag { get; set; }

        [StringLength(4000)]
        public string? EmailMsg { get; set; }

        [StringLength(255)]
        public string? Subject { get; set; }

        [StringLength(1)]
        public string? NotFlag { get; set; }

        [StringLength(1024)]
        public string? NotMsg { get; set; }
        [StringLength(1)]
        public string? InAppFlag { get; set; }
        [StringLength(1024)]
        public string? InAppMsg { get; set; }
        [StringLength(50)]
        public string? MsgFrom { get; set; }
        [StringLength(255)]
        public string? MsgDesc { get; set; }

        [StringLength(255)]
        public string? MsgSentDate { get; set; }

        [StringLength(10)]
        public string? SmsAckFlag { get; set; }

        [StringLength(10)]
        public string? EmailAckFlag { get; set; }

        [StringLength(10)]
        public string? AckPushNote { get; set; }

        [StringLength(10)]
        public string? InAppAck { get; set; }

        [IDORStrLength]
        public string? MsgTxnRecpID { get; set; }

        [StringLength(1)]
        public string? AllowReplyFlag { get; set; }

        [StringLength(int.MaxValue)]
        public string? ParentMsgCount { get; set; }

        [StringLength(int.MaxValue)]
        public string? SenderPortUserID { get; set; }

        [StringLength(10)]
        public string? WrkTimeZoneCode { get; set; }

        [StringLength(255)]
        public string? RecipientName { get; set; }

        [StringLength(1)]
        public string? AllowAckFlag { get; set; }

    }
    public class DtoGetParentCountOutModel
    {
        [IDORStrLength]
        public string? MsgTxnID { get; set; }

        [DataType(DataType.Date)]
        public DateTime? RepliedMsgTime { get; set; }

        [StringLength(1)]
        public string? InAppFlag { get; set; }

        [StringLength(1024)]
        public string? InAppMsg { get; set; }

        [StringLength(60)]
        public string? ReplyTimezone { get; set; }
    }
    public class DtoGetMsgtransactionsDetailsOutModel
    {
        public DtoGetMsgDataOutModel dtoGetMsgDataOutModel { get; set; }
        public DtoGetParentCountOutModel dtoGetParentCountOutModel { get; set; }

    }
    #endregion  End

    #region AckNotifications Start
    public class DtoAckNotificationsInModel : DtoBaseInModel
    {

        [IDORStrLength]
        public string? MsgTxnRecpID { get; set; }

        [INPQStringLength(15)]
        [AntiXssText]
        public string? Mode { get; set; }

        [INPQStringLength(10)]
        [AntiXssText]
        public string? ParticipantSource { get; set; }

        [INPQStringLength(10)]
        [AntiXssText]
        public string? UserResponse { get; set; }

    }
    #endregion AckNotifications End

    #region GetSendMessages Start

    public class DtoGetSendMessagesInModel : DtoBaseInModel
    {

        [INPQStringLength(25)]
        [AntiXssText]
        public string? Status { get; set; }

        [INPQStringLength(1)]
        [AntiXssText]
        public string? ShowAllFlag { get; set; }
    }

    public class DtoGetSendMessagesOutModel
    {
        [IDORStrLength]
        public string? MsgTxnID { get; set; }

        [StringLength(255)]
        public string? MsgDesc { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? MessageTimeOrder { get; set; }

        [StringLength(100)]
        public string? MessageTime { get; set; }

        [StringLength(40)]
        public string? Sender { get; set; }

        [StringLength(20)]
        public string? Status { get; set; }

        [StringLength(1)]
        public string? AllowEditFlag { get; set; }

    }

    #endregion

    #region GetViewMessage

    public class DtoGetViewMessageInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? MsgTxnID { get; set; }
    }

    public class DtoGetViewMessageOutModel
    {
        [StringLength(175)]
        public string? TextMsg { get; set; }
        [StringLength(225)]
        public string? EmailSubject { get; set; }
        [StringLength(4000)]
        public string? EmailMsg { get; set; }
        [StringLength(1024)]
        public string? PushNotificationMsg { get; set; }
        [StringLength(1)]
        public string? SmsFlag { get; set; }
        [StringLength(1)]
        public string? EmailFlag { get; set; }
        [StringLength(1)]
        public string? PushNotificationFlag { get; set; }
        [StringLength(50)]
        public string? MessageFrom { get; set; }
        [StringLength(1)]
        public string? InAppFlag { get; set; }
        [StringLength(1024)]
        public string? InAppMsg { get; set; }
        [StringLength(1)]
        public string? AllowReplyFlag { get; set; }
        [StringLength(1)]
        public string? AllowAckFlag { get; set; }
        [IDORStrLength]
        public string? WorkTimeZoneID { get; set; }
        [StringLength(60)]
        public string? TimeZoneDesc { get; set; }
    }

    #endregion

    #region GetRecipientList

    public class DtoGetRecipientListInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? MsgTxnID { get; set; }

    }

    public class DtoGetRecipientListOutModel
    {
        [IDORStrLength]
        public string? MsgTxnID { get; set; }
        [StringLength(50)]
        public string? Recipients { get; set; }
        [StringLength(70)]
        public string? Sports { get; set; }
        [StringLength(20)]
        public string? SmsStatus { get; set; }
        [StringLength(20)]
        public string? InAppMsgStatus { get; set; }
        [StringLength(20)]
        public string? EmailStatus { get; set; }
        [StringLength(20)]
        public string? PushNotifyStatus { get; set; }
        [StringLength(1)]
        public string? EmailFlag { get; set; }
        [StringLength(1)]
        public string? PushNotificationFlag { get; set; }
        [StringLength(1)]
        public string? InAppFlag { get; set; }
        [StringLength(1)]
        public string? StuOrUser { get; set; }
        [StringLength(400)]
        public string? SmsFailureMsg { get; set; }
        [StringLength(400)]
        public string? EmailFailureMsg { get; set; }
        [StringLength(400)]
        public string? PushNotifyFailureMsg { get; set; }
    }

    #endregion

    #region GetAppNotification Start

    public class DtoGetAppNotificationOutModel
    {
        [IDORStrLength]
        public string? MsgTxnID { get; set; }
        [IDORStrLength]
        public string? SendPortUserID { get; set; }
        [StringLength(255)]
        public string? MsgDesc { get; set; }
        [StringLength(1024)]
        public string? PushMsg { get; set; }
        [StringLength(50)]
        public string? MsgFrom { get; set; }
        [StringLength(10)]
        public string? Type { get; set; }
        [IDORStrLength]
        public string? MsgTxnRecpID { get; set; }
        [DataType(DataType.DateTime)]
        public DateTime? MsgSentDate { get; set; }
        [DataType(DataType.DateTime)]
        public DateTime? SentDate { get; set; }
        [StringLength(10)]
        public string? RecpAckPushInApp { get; set; }
        [Range(int.MinValue, int.MaxValue)]
        public Int64? NotifyReadOrder { get; set; }
        [StringLength(10)]
        public string? WrkTimeZoneCode { get; set; }
    }

    #endregion GetAppNotification End

}