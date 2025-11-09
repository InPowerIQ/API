/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Usman S                             21-Apr-2025                         Initial         
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_KONGiQADMIN.Helpers;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_KONGiQADMIN.Models
{
    #region GetTimeZone

    public class DtoGetTimeZonesOutModel
    {
        public List<DtoGetTimeZoneOutModel> dtoGetTimeZoneOutModel { get; set; }
        public DtoGetGrpTimeZoneOutModel dtoGetGrpTimeZoneOutModel { get; set; }
    }
    public class DtoGetTimeZoneOutModel
    {
        [IDORStrLength]
        public string? WrkTimeZoneID { get; set; }

        [StringLength(10)]
        public string? WrkTimeZoneCode { get; set; }

        [StringLength(60)]
        public string? WrkTimeDesc { get; set; }
    }
    public class DtoGetGrpTimeZoneOutModel
    {
        [IDORStrLength]
        public string? WrkTimeZoneID { get; set; }
    }

    #endregion

    #region GetAlertTimeZone

    public class DtoGetAlertTimeZoneInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? WrkTimeZoneID { get; set; }

        [DataType(DataType.Date)]
        public DateTime? ScheduledDate { get; set; }
    }

    public class DtoGetAlertTimeZoneOutModel
    {
        [StringLength(1)]
        public string? PastApptTimeFlag { get; set; }
    }
    #endregion

    #region GetAdminContextInformation
    public class DtoGetAdminContextInformationOutModel
    {
        [IDORStrLength]
        public string? TeamEventContID { get; set; }

        [StringLength(20)]
        public string? ContextCode { get; set; }

        [StringLength(60)]
        public string? TeamEventeDesc { get; set; }
    }

    #endregion

    #region GetStudentRecipients
    public class DtoGetStudentRecipientsInmodel : DtoBaseInModel
    {
        public List<string>? SportID { get; set; }
        public List<string>? StuClassID { get; set; }
        public List<string>? StrengthTrainGroupID { get; set; }
        public List<string>? TeamEventGroupID { get; set; }
        public List<string>? CampID { get; set; }
    }

    public class DtoGetStudentRecipientsOutmodel
    {
        [StringLength(160)]
        public string? RecpName { get; set; }

        [StringLength(160)]
        public string? LastName { get; set; }

        [StringLength(160)]
        public string? FirstName { get; set; }

        [StringLength(160)]
        public string? StudentID { get; set; }

        [StringLength(100)]
        public string? BirthDate { get; set; }

        [StringLength(100)]
        public string? Email { get; set; }

        [StringLength(100)]
        public string? CellPhone { get; set; }

        [IDORStrLength]
        public string? PtyID { get; set; }

        [IDORStrLength]
        public string? SportID { get; set; }

        [StringLength(60)]
        public string? Sport { get; set; }

    }

    #endregion

    #region GetSelectRecipients
    public class DtoGetSelectRecipientsInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? MsgTxnID { get; set; }
        public List<string>? TeamEventContID { get; set; }
    }

    public class DtoGetSelectRecipientsOutModel
    {
        public List<DtoGetSportOutModel> dtoGetSportOutModel { get; set; }
        public List<DtoGetOwnerOutModel> dtoGetOwnerOutModel { get; set; }
        public List<DtoGetRoleOutModel> dtoGetRoleOutModel { get; set; }

    }

    public class DtoGetSportOutModel
    {
        [IDORStrLength]
        public string? SportID { get; set; }

        [StringLength(60)]
        public string? StuSportDesc { get; set; }
    }

    public class DtoGetOwnerOutModel
    {
        [IDORStrLength]
        public string? PortUserID { get; set; }

        [StringLength(100)]
        public string? UserName { get; set; }

        [StringLength(100)]
        public string? FullName { get; set; }

        [StringLength(1)]
        public string? InternalUser { get; set; }
    }

    public class DtoGetRoleOutModel
    {
        [IDORStrLength]
        public string? TeamEventContRoleID { get; set; }

        [StringLength(60)]
        public string? PortRoleDesc { get; set; }

        [StringLength(10)]
        public string? PortRole { get; set; }

        [IDORStrLength]
        public string? PortRoleID { get; set; }
    }
    #endregion

    #region GetEditRecipients
    public class DtoGetEditRecipientsInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? MsgTxnID { get; set; }
    }

    public class DtoGetEditRecipientsOutModel
    {
        [IDORStrLength]
        public string? MsgTxnID { get; set; }

        [StringLength(255)]
        public string? MsgDesc { get; set; }

        [StringLength(1)]
        public string? SmsFlag { get; set; }

        [StringLength(1)]
        public string? EmailFlag { get; set; }

        [StringLength(1)]
        public string? PushNotificationFlag { get; set; }

        [StringLength(1)]
        public string? InAppFlag { get; set; }

        [StringLength(1)]
        public string? SelectedRecipientsFlag { get; set; }

        [StringLength(1)]
        public string? SelectedRoleRecpFlag { get; set; }

        [StringLength(175)]
        public string? TextMsg { get; set; }

        [StringLength(225)]
        public string? EmailSubject { get; set; }

        [StringLength(4000)]
        public string? EmailMsg { get; set; }

        [StringLength(1024)]
        public string? PushNotificationMsg { get; set; }

        [StringLength(1024)]
        public string? InAppMsg { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? ScheduledDate { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? ScheduledTime { get; set; }

        [StringLength(int.MaxValue)]
        public string? PortRoleName { get; set; }

        [StringLength(int.MaxValue)]
        public string? SportName { get; set; }

        [StringLength(int.MaxValue)]
        public string? StrGrpName { get; set; }

        [StringLength(int.MaxValue)]
        public string? StuClassName { get; set; }

        [StringLength(int.MaxValue)]
        public string? CampCode { get; set; }

        [StringLength(int.MaxValue)]
        public string? CampDesc { get; set; }

        [StringLength(int.MaxValue)]
        public string? TeamEventName { get; set; }

        [StringLength(int.MaxValue)]
        public string? ContextCode { get; set; }

        [StringLength(int.MaxValue)]
        public string? ID { get; set; }

        [StringLength(int.MaxValue)]
        public string? RecpID { get; set; }

        [StringLength(int.MaxValue)]
        public string? Name { get; set; }

        [StringLength(int.MaxValue)]
        public string? Email { get; set; }

        [StringLength(int.MaxValue)]
        public string? Cell { get; set; }

        [StringLength(int.MaxValue)]
        public string? LastName { get; set; }

        [StringLength(int.MaxValue)]
        public string? FirstName { get; set; }

        [StringLength(int.MaxValue)]
        public string? StudentID { get; set; }

        [StringLength(int.MaxValue)]
        public string? RecpSportID { get; set; }

        [StringLength(int.MaxValue)]
        public string? RecpSportDesc { get; set; }

        [StringLength(int.MaxValue)]
        public string? RoleDesc { get; set; }

        [StringLength(10)]
        public string? ParticipantSource { get; set; }

        [StringLength(50)]
        public string? MsgFrom { get; set; }

        [StringLength(20)]
        public string? Status { get; set; }

        [StringLength(1)]
        public string? IgnoreRecpFlag { get; set; }

        [IDORStrLength]
        public string? WrkTimeZoneID { get; set; }

        [StringLength(60)]
        public string? TimeZoneDesc { get; set; }

        [StringLength(1)]
        public string? AllowReplyFlag { get; set; }

        [StringLength(1)]
        public string? AllowAckFlag { get; set; }

        [StringLength(100)]
        public string? SenderEmail { get; set; }

        [StringLength(100)]
        public string? SenderMobileNumber { get; set; }

        [StringLength(int.MaxValue)]
        public string? EditAccessesName { get; set; }

        public List<DtoSportIDOutModel>? SportID { get; set; }

        public List<DtoStrGrpIDOutModel>? StrGrpID { get; set; }

        public List<DtoStuClassIDOutModel>? StuClassID { get; set; }

        public List<DtoCampIDOutModel>? CampID { get; set; }

        public List<DtoTeamGrpIDOutModel>? TeamGrpID { get; set; }

        public List<DtoPortRoleIDOutModel>? PortRoleID { get; set; }

        public List<DtoTeamEventContIDOutModel>? TeamEventContID { get; set; }

        public List<DtoEditedByIDOutModel>? EditedByID { get; set; }
    }

    public class DtoSportIDOutModel
    {

        [IDORStrLength]
        public string? SportID { get; set; }
    }

    public class DtoStrGrpIDOutModel
    {

        [IDORStrLength]
        public string? StrGrpID { get; set; }
    }

    public class DtoStuClassIDOutModel
    {

        [IDORStrLength]
        public string? StuClassID { get; set; }
    }

    public class DtoCampIDOutModel
    {

        [IDORStrLength]
        public string? CampID { get; set; }
    }

    public class DtoTeamGrpIDOutModel
    {

        [IDORStrLength]
        public string? TeamGrpID { get; set; }
    }

    public class DtoPortRoleIDOutModel
    {

        [IDORStrLength]
        public string? PortRoleID { get; set; }
    }

    public class DtoTeamEventContIDOutModel
    {

        [IDORStrLength]
        public string? TeamEventContID { get; set; }
    }

    public class DtoEditedByIDOutModel
    {

        [IDORStrLength]
        public string? EditedByID { get; set; }
    }
    #endregion


    #region GetPersonalRecipients
    public class DtoGetPersonalRecipientsInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? MsgTxnID { get; set; }
    }

    public class DtoGetPersonalRecipientsOutModel
    {
        public List<DtoGetStuPersonalOutModel> dtoGetStuPersonalOutModel { get; set; }
        public List<DtoGetAdminStaffPersonalOutModel> dtoGetAdminStaffPersonalOutModel { get; set; }
    }

    public class DtoGetStuPersonalOutModel
    {
        [StringLength(100)]
        public string? RecpName { get; set; }

        [IDORStrLength]
        public string? SportID { get; set; }

        [IDORStrLength]
        public string? PtyID { get; set; }

        [StringLength(60)]
        public string? Sport { get; set; }
    }

    public class DtoGetAdminStaffPersonalOutModel
    {
        [StringLength(100)]
        public string? StaffName { get; set; }

        [IDORStrLength]
        public string? PortUserID { get; set; }

        [StringLength(int.MaxValue)]
        public string? RoleDesc { get; set; }
    }
    #endregion

    #region ManageSendMessages

    public class DtoManageSendMessagesInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? MsgTxnID { get; set; }

        [INPQStringLength(255)]
        [AntiXssText]
        public string? MsgTxnDesc { get; set; }

        [INPQStringLength(20)]
        [AntiXssText]
        public string? Status { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? ScheduledDate { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? SentDate { get; set; }

        [INPQStringLength(1)]
        [AntiXssText]
        public string? SelectedRecipientsFlag { get; set; }

        [INPQStringLength(1)]
        [AntiXssText]
        public string? InternationalFlag { get; set; }

        [INPQStringLength(1)]
        [AntiXssText]
        public string? SystemFlag { get; set; }

        [INPQStringLength(1)]
        [AntiXssText]
        public string? StoreRecipientFlag { get; set; }

        [IDORStrLength]
        public string? ApptID { get; set; }

        [IDORStrLength]
        public string? CampaignID { get; set; }

        [IDORStrLength]
        public string? AdsApptID { get; set; }

        [INPQStringLength(1)]
        [AntiXssText]
        public string? SmsFlag { get; set; }

        [INPQStringLength(175)]
        [AntiXssText]
        public string? TextMsg { get; set; }

        [INPQStringLength(1)]
        [AntiXssText]
        public string? EmailFlag { get; set; }

        [INPQStringLength(225)]
        [AntiXssText]
        public string? EmailSubject { get; set; }

        [INPQStringLength(4000)]
        [AntiXssText]
        public string? EmailMsg { get; set; }

        [INPQStringLength(1)]
        [AntiXssText]
        public string? PushNotifiactionFlag { get; set; }

        [INPQStringLength(1024)]
        [AntiXssText]
        public string? PushNotifiactionMsg { get; set; }

        [INPQStringLength(1)]
        [AntiXssText]
        public string? InAppFlag { get; set; }

        [INPQStringLength(1024)]
        [AntiXssText]
        public string? InAppMsg { get; set; }

        [IDORStrLength]
        public string? TeamEventApptID { get; set; }

        public List<DtoMsgTxnRecpInmodel>? MsgTxnRecp { get; set; }
        
        public List<string>? PortUserIDList { get; set; }
        public List<string>? SportIDList { get; set; }
        public List<string>? CampIDList { get; set; }
        public List<string>? StuClassIDList { get; set; }
        public List<string>? StrTraGrpIDList { get; set; }
        public List<string>? TeamEventGrpIDList { get; set; }

        [INPQStringLength(10)]
        [AntiXssText]
        public string? ParticipantSource { get; set; }

        public List<string>? PortRoleIDList { get; set; }
        public List<string>? TeamEventContIDList { get; set; }

        [INPQStringLength(1)]
        [AntiXssText]
        public string? IgnoreRecpFlag { get; set; }

        [INPQStringLength(20)]
        [AntiXssText]
        public string? ClassType { get; set; }

        [INPQStringLength(50)]
        [AntiXssText]
        public string? MsgFrom { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? TxnDate { get; set; }

        [IDORStrLength]
        public string? WrkTimeZoneID { get; set; }

        [INPQStringLength(50)]
        [AntiXssText]
        public string? TxnType { get; set; }

        [INPQStringLength(1)]
        [AntiXssText]
        public string? AllowReplyFlag { get; set; }

        [INPQStringLength(1)]
        [AntiXssText]
        public string? AllowAckFlag { get; set; }

        [INPQStringLength(100)]
        [AntiXssText("PIIDec", "60")]
        public string? SenderEmail { get; set; }

        [INPQStringLength(100)]
        [AntiXssText("PIIDec", "60")]
        public string? SenderMobileNumber { get; set; }

        [IDORStrLength]
        public string? ParentMsgTxnID { get; set; }

        [INPQStringLength(1)]
        [AntiXssText]
        public string? SelectedRoleRecpFlag { get; set; }

        [INPQStringLength(30)]
        [AntiXssText]
        public string? Mode { get; set; }

        [IDORStrLength]
        public string? SurAlertForPtyID { get; set; }

        [INPQStringLength(1)]
        [AntiXssText]
        public string? CorporateFlag { get; set; }

        [INPQStringLength(1)]
        [AntiXssText]
        public string? CampGrpFlag { get; set; }
    }

    public class DtoMsgTxnRecpInmodel
    {
        [IDORStrLength]
        public string? PtyID { get; set; }
        [IDORStrLength]
        public string? PortUserID { get; set; }
        [IDORStrLength]
        public string? SportID { get; set; }
    }

    [OracleCustomTypeMapping("ecs.MSG_TXN_RECIPIENTS_REC_TYPE")]
    public class DtoMsgTxnRecpInModels : IOracleCustomType, IOracleCustomTypeFactory, INullable
    {
        private bool _isNull;

        [OracleObjectMapping("PTY_ID")]
        public Int64? PtyID { get; set; }
        [OracleObjectMapping("PORT_USER_ID")]
        public Int64? PortUserID { get; set; }
        [OracleObjectMapping("SPORT_ID")]
        public Int64? SportID { get; set; }

        public void FromCustomObject(Oracle.ManagedDataAccess.Client.OracleConnection con, object udt)
        {
            OracleUdt.SetValue(con, udt, "PTY_ID", PtyID);
            OracleUdt.SetValue(con, udt, "PORT_USER_ID", PortUserID);
            OracleUdt.SetValue(con, udt, "SPORT_ID", SportID);
        }
        public void ToCustomObject(Oracle.ManagedDataAccess.Client.OracleConnection con, object udt)
        {
            PtyID = (Int64)OracleUdt.GetValue(con, udt, "PTY_ID");
            PortUserID = (Int64)OracleUdt.GetValue(con, udt, "PORT_USER_ID");
            SportID = (Int64)OracleUdt.GetValue(con, udt, "SPORT_ID");          
        }
        public bool IsNull
        {
            get { return this._isNull; }
        }
        IOracleCustomType IOracleCustomTypeFactory.CreateObject()
        {
            return new DtoMsgTxnRecpInModels();
        }
    }

    [OracleCustomTypeMapping("ecs.MSG_TXN_RECIPIENTS_TAB_TYPE")]
    public class DtoMsgTxnRecpInInModelsLst : IOracleCustomType, INullable, IOracleCustomTypeFactory, IOracleArrayTypeFactory
    {
        [OracleArrayMapping()]
        public DtoMsgTxnRecpInModels[] objExcludeList;
        private bool ObjectIsNull;
        public void FromCustomObject(OracleConnection con, object udt)
        {
            OracleUdt.SetValue(con, udt, 0, objExcludeList);
        }
        public void ToCustomObject(OracleConnection con, object udt)
        {
            objExcludeList = (DtoMsgTxnRecpInModels[])OracleUdt.GetValue(con, udt, 0);
        }
        IOracleCustomType IOracleCustomTypeFactory.CreateObject()
        {
            return new DtoMsgTxnRecpInInModelsLst();
        }
        Array IOracleArrayTypeFactory.CreateArray(int numElems)
        {
            return new DtoMsgTxnRecpInModels[numElems];
        }
        Array IOracleArrayTypeFactory.CreateStatusArray(int numElems)
        {
            return null;
        }
        public bool IsNull
        {
            get { return ObjectIsNull; }
        }
        public static DtoMsgTxnRecpInInModelsLst Null
        {
            get
            {
                DtoMsgTxnRecpInInModelsLst obj = new DtoMsgTxnRecpInInModelsLst();
                obj.ObjectIsNull = true;
                return obj;
            }
        }
    }

    #endregion

    #region GetAdminAndStaffRecipients
    public class DtoGetAdminAndStaffRecipientsInModel : DtoBaseInModel
    {
        public List<string>? SportIDList { get; set; }
        public List<string>? AdminIDList { get; set; }
    }
    public class DtoGetAdminAndStaffRecipientsOutModel
    {
        [IDORStrLength]
        public string? PortUserID { get; set; }

        [StringLength(172)]
        public string? FullName { get; set; }

        [StringLength(64)]
        public string? FirstName { get; set; }

        [StringLength(64)]
        public string? LastName { get; set; }

        [StringLength(200)]
        public string? StaffName { get; set; }

        [StringLength(88)]
        public string? AdminEmail { get; set; }

        [StringLength(88)]
        public string? AdminCell { get; set; }

        public string? RoleDesc { get; set; }
    }

    #endregion



    #region GetStudentInformation

    public class DtoGetStudentInformationOutModel
    {
        public List<DtoGetTeamEventGrpsOutModel> dtoGetTeamEventGrpsOutModel { get; set; }
        public List<DtoGetCampInfoOutModel> dtoGetCampInfoOutModel { get; set; }
        public List<DtoGetStrGroupsOutModel> dtoGetStrGroupsOutModel { get; set; }
        public List<DtoGetStuClassificationsOutModel> dtoGetStuClassificationsOutModel { get; set; }
    }
    public class DtoGetTeamEventGrpsOutModel
    {
        [IDORStrLength]
        public string? TeamEventGrpID { get; set; }

        [StringLength(60)]
        public string? TeamEventDesc { get; set; }

    }
    
    public class DtoGetCampInfoOutModel
    {
        [IDORStrLength]
        public string? CampInfoID { get; set; }

        [StringLength(20)]
        public string? CampCode { get; set; }

        [StringLength(125)]
        public string? CampInfoDesc { get; set; }

    }

    public class DtoGetStrGroupsOutModel
    {
        [IDORStrLength]
        public string? StrTrnGrpID { get; set; }

        [StringLength(60)]
        public string? StrTrainingDesc { get; set; }

    }
    public class DtoGetStuClassificationsOutModel
    {
        [IDORStrLength]
        public string? StuClassID { get; set; }

        [StringLength(60)]
        public string? StuClassDesc { get; set; }

    }
    #endregion
}
