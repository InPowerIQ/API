/*--------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                       When                            What

Thangadurai A                           17-Feb-2025                     Initial   
--------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_KONGiQ.Helpers;
using System.ComponentModel.DataAnnotations;

namespace DAL_KONGiQ.Models
{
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
        public string? StrengthColorCode { get; set; }

        [StringLength(4000)]
        public string? performanceColorCode { get; set; }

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
        public string? ParentColorCode { get; set; }

    }

    #endregion GetVersionNumber  End

    #region GetMyMobileWidgetItems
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

    #region GetParentStudent

    public class DtoGetParentStudentOutModel
    {

        [IDORStrLength]
        public string? PortUserID { get; set; }

        [IDORStrLength]
        public string? ParStuAccessID { get; set; }

        [StringLength(120)]
        public string? StudentName { get; set; }

        [IDORStrLength]
        public string? GrpInsID { get; set; }

        [StringLength(1)]
        public string? ApprovedFlag { get; set; }

        [Range(int.MinValue, int.MaxValue)]
        public Int64? Age { get; set; }

        [StringLength(1)]
        public string? ParentApprovalReq { get; set; }

    }
    #endregion

    #region AuthroizeStudentByParent
    public class DtoMngAuthorizeStudentByParentInModel : DtoBaseInModel
    {

        [IDORStrLength]
        public string? ParStuAccessID { get; set; }

        [INPQStringLength(20)]
        public string? Mode { get; set; }

    }
    #endregion

    #region GetMySystemAlertMessage Start

    public class DtoGetSystemAlertMessageOutModel
    {

        [StringLength(4000)]
        public string? DisplayMessage { get; set; }
    }

    #endregion GetMySystemAlertMessage End

    //#region GetMyUnreadInAppMsg Start
    //public class DtoGetMyUnreadInAppMsgOutModel
    //{
    //    [StringLength(1024)]
    //    public string? InAppMsg { get; set; }

    //    [StringLength(50)]
    //    public string? MsgFrom { get; set; }

    //    [DataType(DataType.Date)]
    //    public DateTime? MessageTime { get; set; }
    //}

    //#endregion GetMyUnreadInAppMsg End

    #region GetFormsCount

    public class DtoGetFormsCountOutModel
    {

        [Range(int.MinValue, int.MaxValue)]
        public Int64? CustomFormCnt { get; set; }

        [Range(int.MinValue, int.MaxValue)]
        public Int64? WellnessFormCnt { get; set; }

    }

    #endregion

    #region GetIncompleteForm

    public class DtoGetIncompleteFormOutModel
    {

        [IDORStrLength]
        public string? CampaignID { get; set; }

        [StringLength(256)]
        public string? CampaignDesc { get; set; }

        [StringLength(20)]
        public string? FormType { get; set; }

        [IDORStrLength]
        public string? CustFormID { get; set; }

        [IDORStrLength]
        public string? WelSurID { get; set; }

    }

    #endregion

    #region GetMyProfile
    public class DtoGetMyProfileOutModel
    {
        [IDORStrLength]
        public string? PtyID { get; set; }

        [IDORStrLength]
        public string? AttID { get; set; }

        [IDORStrLength]
        public string? GrpID { get; set; }

        [IDORStrLength]
        public string? ParGuardID { get; set; }

        [StringLength(200)]
        public string? StudentId { get; set; }

        [StringLength(200)]
        public string? StudentName { get; set; }

        [StringLength(200)]
        public string? LastName { get; set; }

        [StringLength(200)]
        public string? FirstName { get; set; }

        [StringLength(100)]
        public string? BirthDate { get; set; }

        [StringLength(60)]
        public string? Sport { get; set; }

        [StringLength(40)]
        public string? GroupName { get; set; }

        [StringLength(60)]
        public string? SportPosition { get; set; }

        [StringLength(200)]
        public string? Email { get; set; }

        [StringLength(100)]
        public string? Cell { get; set; }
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

    #region GetUserName Start
    public class DtoGetUserNameOutModel
    {

        [StringLength(100)]
        public string? Portusername { get; set; }

        [INPQRequired]
        [Flag]
        public string? UserNameFlag { get; set; }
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

    #region GetParentDetails

    public class DtoGetParentDetailsOutModel
    {

        [StringLength(int.MaxValue)]
        public string? Name { get; set; }

        [StringLength(int.MaxValue)]
        public string? Address1 { get; set; }

        [StringLength(int.MaxValue)]
        public string? Address2 { get; set; }

        [StringLength(int.MaxValue)]
        public string? Email { get; set; }

        [StringLength(int.MaxValue)]
        public string? CellPhone { get; set; }

        [StringLength(1)]
        public string? OptOutEmails { get; set; }

        [StringLength(1)]
        public string? OptOutMsgs { get; set; }

        [StringLength(1)]
        public string? EmailVerifiedFlag { get; set; }

        [StringLength(1)]
        public string? CellVerifiedFlag { get; set; }

    }
    #endregion

    #region GetState
    public class DtoGetStateOutModel
    {
        [IDORStrLength]
        public string? StateID { get; set; }

        [StringLength(2)]
        public string? StateCode { get; set; }

        [StringLength(40)]
        public string? StateName { get; set; }

    }
    #endregion  

    public class MngParentGuardiansInModel : DtoBaseInModel
    {
        [INPQStringLength(100)]
        [AntiXssText("PIIDec", "60")]
        public string? Address1 { get; set; }

        [INPQStringLength(100)]
        [AntiXssText("PIIDec", "60")]
        public string? Address2 { get; set; }

        [INPQStringLength(100)]
        [AntiXssText("PIIDec", "30")]
        public string? City { get; set; }

        [INPQStringLength(100)]
        [AntiXssText("PIIDec", "2")]
        public string? State { get; set; }

        [INPQStringLength(100)]
        [AntiXssText("PIIDec", "10")]
        public string? Zip { get; set; }

        [INPQStringLength(100)]
        [AntiXssText("PIIDec", "120")]
        public string? Email { get; set; }

        [INPQStringLength(100)]
        [AntiXssText("PIIDec", "200")]
        public string? CellPhone { get; set; }

        [INPQStringLength(1)]
        public string? OptOutOfEmails { get; set; }

        [INPQStringLength(1)]
        public string? OptOutOfTextMessages { get; set; }

    }

    #region CheckAvailableUserId

    public class DtoCheckAvailableUserIDInModel : DtoBaseInModel
    {

        [INPQStringLength(100)]
        [AntiXssText("PIIDec", "40")]
        public string? NewUserName { get; set; }

    }
    #endregion

}
