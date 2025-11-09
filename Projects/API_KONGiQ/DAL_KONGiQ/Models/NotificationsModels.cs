/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Thangadurai A                           18-Feb-2025                     Initial   
--------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_KONGiQ.Helpers;
using System.ComponentModel.DataAnnotations;

namespace DAL_KONGiQ.Models
{
    public class NotificationsModels
    {

    }
    #region GetAppNotifications Start

    public class DtoGetAppNotificationsOutModel
    {
        [IDORStrLength]
        public string? MsgTxnID { get; set; }

        [IDORStrLength]
        public string? SenderPortUserID { get; set; }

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

        [StringLength(255)]
        public string? MsgSentDate { get; set; }

        [StringLength(10)]
        public string? RecpAckPushFlag { get; set; }

        [StringLength(1)]
        public string? NotifyReadOrder { get; set; }

        [StringLength(1)]
        public string? AllowAckFlag { get; set; }

    }

    #endregion 

    #region UpdAppNotifications
    public class DtoUpdAppNotificationsInModel : DtoBaseInModel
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
    #endregion UpdatePushNotifications End

    #region MsgTxns Start

    public class DtoGetMsgTxnsOutModel
    {
        [IDORStrLength]
        public string? MsgTxnID { get; set; }
        [IDORStrLength]
        public string? SenderPortUserID { get; set; }
        [StringLength(255)]
        public string? MsgDesc { get; set; }
        [StringLength(50)]
        public string? MsgFrom { get; set; }
        [StringLength(10)]
        public string? Type { get; set; }
        [IDORStrLength]
        public string? MsgTxnRecpID { get; set; }
        [StringLength(255)]
        public string? MsgSentDate { get; set; }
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
        [StringLength(1)]
        public string? AllowAckFlag { get; set; }
    }

    public class DtoGetMyUnreadInAppMsgOutModel
    {
        [StringLength(1024)]
        public string? InAppMsg { get; set; }

        [StringLength(50)]
        public string? MsgFrom { get; set; }

        [DataType(DataType.Date)]
        public DateTime? MessageTime { get; set; }
    }

    public class DtoGetMyMsgTxnsOutModel
    {
        public List<DtoGetMsgTxnsOutModel> dtoGetMsgTxnsOutModel { get; set; }
        public List<DtoGetMyUnreadInAppMsgOutModel> dtoGetMyUnreadInAppMsgOutModel { get; set; }
    }

    #endregion MsgTxns End

    #region GetMessageTransaction Start

    public class DtoGetMessageTransactionOutModel
    {
        [IDORStrLength]
        public string? MsgTxnID { get; set; }
        [StringLength(255)]
        public string? MsgDesc { get; set; }
        [StringLength(50)]
        public string? MsgFrom { get; set; }
        [StringLength(10)]
        public string? Type { get; set; }
        [IDORStrLength]
        public string? MsgTxnRecpID { get; set; }
        [StringLength(255)]
        public string? MsgSentDate { get; set; }
        [StringLength(10)]
        public string? SmsAckFlag { get; set; }
        [StringLength(10)]
        public string? EmailAckFlag { get; set; }
        [StringLength(10)]
        public string? RecpAckPushApp { get; set; }
        [StringLength(10)]
        public string? RecpAckInApp { get; set; }
        [StringLength(int.MaxValue)]
        public string? NotifyReadOrder { get; set; }
        [StringLength(25)]
        public string? WrkTimeZoneCode { get; set; }
        [StringLength(1)]
        public string? AllowAckFlag { get; set; }
    }

    #endregion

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
        public string? UserResponse { get; set; }

    }
    #endregion AckNotifications End

    #region GetActivities Start

    public class DtoGetActivitiesInModel : DtoBaseInModel
    {
       
        [INPQStringLength(1)]
        [AntiXssText]
        public string? MaxDayFlag { get; set; }

    }

    public class DtoGetActivitiesOutModel
    {
        [IDORStrLength]
        public string? ActivityID { get; set; }

        [StringLength(25)]
        public string? TestStrength { get; set; }

        [StringLength(60)]
        public string? DisplayDesc { get; set; }

        [DataType(DataType.Date)]
        public DateTime? ActivityDate { get; set; }      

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


}
