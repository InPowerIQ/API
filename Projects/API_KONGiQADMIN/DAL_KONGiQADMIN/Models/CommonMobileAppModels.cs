/*--------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                            What
----------------------------------------------------------------------------------------------------------------------------------------------------------
Usman S                             04-Apr-2025                        Initial
--------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_KONGiQADMIN.Helpers;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System.ComponentModel.DataAnnotations;

namespace DAL_KONGiQADMIN.Models
{
    #region GetMobileWidget
    public class DtoGetMobWidgetOutModel
    {
        [StringLength(20)]
        public string? WidConCode { get; set; }

        [StringLength(120)]
        public string? ConIconFileName { get; set; }

        [StringLength(128)]
        public string? ConMenuAction { get; set; }

        [Range(int.MinValue, int.MaxValue)]
        public Int64? DisplaySeq { get; set; }

        [StringLength(60)]
        public string? ContainerDesc { get; set; }

        [StringLength(60)]
        public string? LandingPage { get; set; }

        public List<DtoGetMobileWidgetListOutModel>? MobWidgetItemList { get; set; }

    }
    public class DtoGetMobileWidgetListOutModel
    {
        [StringLength(40)]
        public string? WidItemCode { get; set; }

        [StringLength(60)]
        public string? ItemDesc { get; set; }

        [StringLength(30)]
        public string? ItemType { get; set; }

        [StringLength(128)]
        public string? MenuAction { get; set; }

        [StringLength(120)]
        public string? IconFileName { get; set; }

        [StringLength(20)]
        public string? TintColor { get; set; }

        [StringLength(60)]
        public string? Title { get; set; }
    }
    #endregion

    #region GetVersionNumber Start

    public class DtoGetVersionNumberInModel
    {
        [INPQRequired]
        [INPQStringLength(60)]
        [AntiXssText]
        public string? DeviceOS { get; set; }
    }

    public class DtoGetVersionNumberOutModel
    {

        [StringLength(4000)]
        public string? LatestStoreSequenceNumber { get; set; }

        [StringLength(4000)]
        public string? MandateFlag { get; set; }

        [StringLength(4000)]
        public string? ButtonColorCode { get; set; }

        [StringLength(4000)]
        public string? BackgroundColorCode { get; set; }

        [StringLength(4000)]
        public string? PopupBackgroudColorCode { get; set; }

        [StringLength(4000)]
        public string? UploadImageFileByteSize { get; set; }

        [StringLength(4000)]
        public string? ActualImageQuality { get; set; }

        [StringLength(4000)]
        public string? ImageCompressionFlag { get; set; }

        [StringLength(4000)]
        public string? UploadProfileImageByteSize { get; set; }

        [StringLength(4000)]
        public string? ProfileImageSize { get; set; }

        [StringLength(4000)]
        public string? ProfileImageCompressionFlag { get; set; }

        [StringLength(4000)]
        public string? AccessCodeTimeOut { get; set; }

        [StringLength(4000)]
        public string? ImageAttachmentSizeLimit { get; set; }

        [StringLength(4000)]
        public string? FileAttachmentSizeLimit { get; set; }

        [StringLength(4000)]
        public string? VideoAttachmentSizeLimit { get; set; }

        [StringLength(4000)]
        public string? ImageAttachmentSizeLimitInBytes { get; set; }

        [StringLength(4000)]
        public string? FileAttachmentSizeLimitInBytes { get; set; }

        [StringLength(4000)]
        public string? VideoAttachmentSizeLimitInBytes { get; set; }

        [StringLength(4000)]
        public string? FloatingIconBgColorCode { get; set; }

    }

    #endregion GetVersionNumber  End

    #region InsMobileErrorLogVals

    public class DtoInsMobileErrorBeforeLoginInModel
    {

        [INPQStringLength(60)]
        [AntiXssText]
        public string? ApiName { get; set; }

        [INPQStringLength(60)]
        [AntiXssText]
        public string? ControllerName { get; set; }

        [INPQStringLength(60)]
        [AntiXssText]
        public string? MethodName { get; set; }

        [INPQStringLength(4000)]
        [AntiXssText]
        public string? ErrorMessage { get; set; }

        [INPQStringLength(60)]
        [AntiXssText]
        public string? AppName { get; set; }
    }

    public class DtoInsMobileErrorAfterLoginInModel
    {
        [INPQStringLength(60)]
        [AntiXssText]
        public string? ApiName { get; set; }

        [INPQStringLength(60)]
        [AntiXssText]
        public string? ControllerName { get; set; }

        [INPQStringLength(60)]
        [AntiXssText]
        public string? MethodName { get; set; }

        [INPQStringLength(4000)]
        [AntiXssText]
        public string? ErrorMessage { get; set; }

        [INPQStringLength(4000)]
        [AntiXssText]
        public string? Token { get; set; }

        [INPQStringLength(60)]
        [AntiXssText]
        public string? AppName { get; set; }
    }

    #endregion InsMobileErrorLogVals

    #region Change password Start
    public class DtoChangePasswordInModel : DtoBaseInModel
    {
        [INPQRequired]
        [INPQStringLength(100)]
        [PasswordReq("PIIDec", "400")]
        public string? OldPassword { get; set; }

        [INPQRequired]
        [INPQStringLength(100)]
        [PasswordReq("PIIDec", "400")]
        public string? NewPassword { get; set; }

    }
    #endregion

    #region ManageAlertAllergy
    public class DtoManageAlertAllergyInModel : DtoBaseInModel
    {

        [IDORStrLength]
        public string? StuAllergyID { get; set; }

        [IDORStrLength]
        public string? AllergyID { get; set; }

        [INPQStringLength(80)]
        [AntiXssText]
        public string? StuAllergyDesc { get; set; }

        [IDORStrLength]
        public string? StuID { get; set; }

        [INPQStringLength(1)]
        [AntiXssText]
        public string? ConfidentialFlag { get; set; }

        [INPQStringLength(4000)]
        [AntiXssText]
        public string? Comments { get; set; }

        [INPQStringLength(25)]
        [AntiXssText]
        public string? Mode { get; set; }

        [INPQStringLength(1)]
        [AntiXssText]
        public string? VwAthleticFlag { get; set; }

        [INPQStringLength(1)]
        [AntiXssText]
        public string? VwHealthFlag { get; set; }

        [INPQStringLength(1)]
        [AntiXssText]
        public string? VwCouncelFlag { get; set; }

        [INPQStringLength(1)]
        [AntiXssText]
        public string? ApptEmrFlag { get; set; }

        [INPQStringLength(10)]
        [AntiXssText]
        public string? ApplicationName { get; set; }

    }
    #endregion

    #region GetBillableFlagCount  Start

    public class DtoGetBillableFlagCountInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? InjIncID { get; set; }
    }
    #endregion

    #region GetPartyDetails  Start

    public class DtoGetPartyDetailsInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? TeamEventApptID { get; set; }

        [INPQStringLength(100)]
        [AntiXssText("PIIDec", "20")]
        public string? StudentID { get; set; }

        [INPQStringLength(100)]
        [AntiXssText]
        public string? PageName { get; set; }

    }
    public class DtoGetPartyDetailsOutModel
    {
        [IDORStrLength]
        public string? PtyID { get; set; }

        [IDORStrLength]
        public string? StuID { get; set; }

        [StringLength(200)]
        public string? PtyName { get; set; }

        [IDORStrLength]
        public string? AttID { get; set; }

        [StringLength(200)]
        public string? CovidResult { get; set; }

        [StringLength(100)]
        public string? PageName { get; set; }

        [StringLength(200)]
        public string? PrvCovidResult { get; set; }

        [IDORStrLength]
        public string? Covid19TstTxnID { get; set; }
    }
    #endregion

    #region GetTeamEventAppts
    public class DtoGetTeamEventApptsOutModel
    {
        [IDORStrLength]
        public string? TeamEvntApptID { get; set; }

        [INPQStringLength(4000)]
        public string? TeamEventDesc { get; set; }
    }
    #endregion

    #region ManageCovidTestResult
    public class DtoManageCovidTestResultInModel : DtoBaseInModel
    {

        [IDORStrLength]
        public string? PtyID { get; set; }

        [IDORStrLength]
        public string? TeamEventApptID { get; set; }

        [INPQStringLength(1)]
        [AntiXssText]
        public string? TempClearFlag { get; set; }

        [INPQStringLength(50)]
        [AntiXssText]
        public string? Mode { get; set; }

    }
    #endregion

    #region GetAttachmentTypes  Start
    public class DtoGetAttachmentTypesOutModel
    {
        [IDORStrLength]
        public string? AttTypID { get; set; }

        [StringLength(10)]
        public string? AttTypCode { get; set; }

        [StringLength(60)]
        public string? TypDesc { get; set; }

    }
    #endregion

    #region GetCov19Groups  Start

    public class DtoGetCov19GroupsInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? TeamEventApptID { get; set; }

    }
    public class DtoGetCov19GroupsOutModel
    {
        [IDORStrLength]
        public string? Covid19GrpTypID { get; set; }

        [StringLength(30)]
        public string? Covid19GrpCode { get; set; }

        [StringLength(60)]
        public string? Covid19Desc { get; set; }
    }
    #endregion

    #region GetMyUnreadInAppMsg
    public class DtoGetMyUnreadInAppMsgOutModel
    {
        [StringLength(1024)]
        public string? InAppMsg { get; set; }

        [StringLength(50)]
        public string? MsgFrom { get; set; }

        [DataType(DataType.Date)]
        public DateTime? MessageTime { get; set; }
    }
    #endregion

    #region GetAdmUnreadSurveyAlert 

    public class DtoGetAdmUnreadSurveyAlertOutModel
    {

        [IDORStrLength]
        public string? MsgTxnID { get; set; }
        [StringLength(256)]
        public string? SurveyDesc { get; set; }
        [StringLength(50)]
        public string? MsgFrom { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? MessageTime { get; set; }

    }

    #endregion  

    #region GetTeamEvents 

    public class DtoGetTeamEventsInModel : DtoBaseInModel
    {

        [DataType(DataType.Date)]
        public DateTime? EventDate { get; set; }

    }

    public class DtoGetTeamEventsOutModel
    {

        [DataType(DataType.DateTime)]
        public DateTime? FromTime { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? ToTime { get; set; }

        [StringLength(60)]
        public string? Venue { get; set; }

        [StringLength(4000)]
        public string? ToolTip { get; set; }

        [StringLength(255)]
        public string? Subject { get; set; }

        [StringLength(10)]
        public string? ColorCode { get; set; }

    }

    #endregion

    #region GetUserName
    public class DtoGetUserNameOutModel
    {

        [IDORStrLength]
        public string? PortUserID { get; set; }

        [StringLength(100)]
        public string? UserName { get; set; }

        [StringLength(1)]
        public string? UserNameFlag { get; set; }
    }

    #endregion

    #region GetMyProfile Start

    public class DtoGetMyProfileOutModel
    {
        [StringLength(10)]
        public string? GrpNum { get; set; }

        [StringLength(40)]
        public string? GrpName { get; set; }

        [IDORStrLength]
        public string? GrpID { get; set; }

        [IDORStrLength]
        public string? GrpInsID { get; set; }

        [IDORStrLength]
        public string? PortUserID { get; set; }

        [StringLength(500)]
        public string? PortAppName { get; set; }

        [StringLength(1)]
        public string? MultiGrpFlag { get; set; }

        [StringLength(200)]
        public string? Email { get; set; }

        [StringLength(100)]
        public string? Cell { get; set; }

    }
    #endregion

    #region UpdChangeUserID Start

    public class DtoUpdChangeUserIDInModel : DtoBaseInModel
    {
        [INPQStringLength(100)]
        [AntiXssText("PIIDec", "40")]
        public string? NewUserName { get; set; }


        [INPQRequired]
        [INPQStringLength(100)]
        [PasswordReq("PIIDec", "400")]
        public string? Password { get; set; }

    }

    #endregion

    #region CheckAvailableUserId

    public class DtoCheckAvailableUserIDInModel : DtoBaseInModel
    {

        [INPQStringLength(100)]
        [AntiXssText("PIIDec", "40")]
        public string? NewUserName { get; set; }

    }
    #endregion

    #region GetMyTrustedDevice Start
    public class DtoGetTrustedDeviceOutModel
    {

        [StringLength(256)]
        public string? DeviceToken { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? LastLoginDatetime { get; set; }

        [StringLength(10)]
        public string? DeviceType { get; set; }

        [StringLength(60)]
        public string? DeviceModel { get; set; }

        [StringLength(60)]
        public string? DeviceName { get; set; }

        [StringLength(20)]
        public string? DeviceOS { get; set; }
    }

    #endregion

    #region DeleteTrustedDevice Start

    public class DtoDeleteTrustedDeviceInModel : DtoBaseInModel
    {

        [StringLength(4000)]
        [INPQRequired]
        public string? DeviceToken { get; set; }
    }

    #endregion

    #region ManageTFAcontactInfo
    public class DtoMngMyContactInfoInModel : DtoBaseInModel
    {
        [INPQStringLength(10)]
        [INPQRequired]
        public string? Mode { get; set; }

        [INPQRequired]
        [INPQStringLength(100)]
        [PasswordReq("PIIDec", "400")]
        public string? Password { get; set; }

        [INPQStringLength(1)]
        [INPQRequired]
        public string? ContactType { get; set; }

        [INPQStringLength(100)]
        [INPQRequired]
        [AntiXssText("PIIDec", "60")]
        public string? ContactInfo { get; set; }

    }
    public class DtoMngMyContactInfoOutModel
    {

        [StringLength(2000)]
        public string? DisplayInfo { get; set; }

        [StringLength(2000)]
        public string? ErrorMsg { get; set; }

    }
    #endregion

    #region ValMyTFACode
    public class DtoValMyTFACodeInModel : DtoBaseInModel
    {
        [INPQStringLength(100)]
        [AntiXssText("PIIDec", "10")]
        public string? AccessCode { get; set; }

        [INPQStringLength(1)]
        [INPQRequired]
        public string? Resendflag { get; set; }
    }
    #endregion

    #region ManageCovidTestResultImage
    public class DtoManageCovidTestResultImageInModel : DtoBaseInModel
    {

        [IDORStrLength]
        public string? PtyID { get; set; }

        [IDORStrLength]
        public string? TeamEventApptID { get; set; }

        [INPQStringLength(1)]
        [AntiXssText]
        public string? TempClearFlag { get; set; }

        [INPQStringLength(50)]
        [AntiXssText]
        public string? Mode { get; set; }

        [INPQStringLength(10)]
        [AntiXssText]
        public string? TestType { get; set; }

        [INPQStringLength(10)]
        [AntiXssText]
        public string? TestResult { get; set; }

        [INPQStringLength(10)]
        [AntiXssText]
        public string? AnotherTest { get; set; }

        public byte[]? ScanImage { get; set; }
    }
    #endregion

    #region Mng_Attachments
    public class DtoMngAttachmentInModel : DtoBaseInModel
    {

        [IDORStrLength]
        public string? AttID { get; set; }

        [IDORStrLength]
        public string? PtyID { get; set; }

        [StringLength(10)]
        [AntiXssText]
        public string? Mode { get; set; }

        public byte[]? FileByte { get; set; }
    }
    #endregion Mng_Attachments

}
