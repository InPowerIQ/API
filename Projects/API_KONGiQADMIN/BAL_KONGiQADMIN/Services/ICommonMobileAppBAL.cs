/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 

Usman S                             04-Apr-2025                        Initiall   
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_KONGiQADMIN.Models;

namespace BAL_KONGiQADMIN.Services
{
    public interface ICommonMobileAppBAL
    {
        Tuple<string, IEnumerable<DtoGetMobWidgetOutModel>> GetMyMobileWidgetItems(DtoBaseInModel dtoBaseInModel);

        string InsMobileErrorAfterLogin(DtoInsMobileErrorAfterLoginInModel dtoInsMobileErrorAfterLoginInModel);

        Tuple<string, string> ChangePassword(DtoChangePasswordInModel dtoChangePasswordInModel);

        string ManageAlertAllergy(DtoManageAlertAllergyInModel dtoManageAlertAllergyInModel);

        string GetBillableFlagCount(DtoGetBillableFlagCountInModel dtoGetBillableFlagCountInModel);

        Tuple<string, DtoGetPartyDetailsOutModel> GetPartyDetails(DtoGetPartyDetailsInModel dtoGetPartyDetailsInModel);

        Tuple<string, IEnumerable<DtoGetTeamEventApptsOutModel>> GetTeamEventAppts(DtoBaseInModel dtoBaseInModel);

        string ManageCovidTestResult(DtoManageCovidTestResultInModel dtoManageCovidTestResultInModel);

        Tuple<string, IEnumerable<DtoGetAttachmentTypesOutModel>> GetAttachmentTypes(DtoBaseInModel dtoBaseInModel);

        Tuple<string, IEnumerable<DtoGetCov19GroupsOutModel>> GetCov19Groups(DtoGetCov19GroupsInModel dtoGetCov19GroupsInModel);

        Tuple<string, IEnumerable<DtoGetMyUnreadInAppMsgOutModel>> GetUnreadInAppMsg(DtoBaseInModel dtoBaseInModel);

        string GetUnreadInAppMsgCount(DtoBaseInModel dtoBaseInModel);

        string GetUnreadMsgCnt(DtoBaseInModel dtoBaseInModel);

        string GetSurveyAlertNotificationCnt(DtoBaseInModel dtoBaseInModel);

        Tuple<string, IEnumerable<DtoGetAdmUnreadSurveyAlertOutModel>> GetAdmUnreadSurveyAlert(DtoBaseInModel dtoBaseInModel);

        Tuple<string, IEnumerable<DtoGetTeamEventsOutModel>> GetTeamEvents(DtoGetTeamEventsInModel dtoGetTeamEventsInModel);

        Tuple<string, DtoGetUserNameOutModel> GetUserName(DtoBaseInModel dtoBaseInModel);

        Tuple<string, DtoGetMyProfileOutModel> GetMyProfile(DtoBaseInModel dtoBaseInModel);

        Tuple<string, string> UpdChangeUserID(DtoUpdChangeUserIDInModel dtoUpdChangeUserIDInModel);

        Tuple<string, string> CheckAvailableUserId(DtoCheckAvailableUserIDInModel dtoCheckAvailableUserIDInModel);

        Tuple<string, IEnumerable<DtoGetTrustedDeviceOutModel>> GetMyTrustedDevice(DtoBaseInModel dtoBaseInModel, string deviceToken);

        public string DeleteTrustedDevice(DtoDeleteTrustedDeviceInModel dtoDeleteTrustedDeviceInModel);

        public Tuple<string, string> MngMyContactInfo(DtoMngMyContactInfoInModel dtoMngMyContactInfoInModel);

        public Tuple<string, string> ValMyTFACode(DtoValMyTFACodeInModel dtoValMyTFACodeInModel);

        string ManageCovidTestResultImage(DtoManageCovidTestResultImageInModel dtoManageCovidTestResultImageInModel, string fileName);

        public Tuple<string, string> MngAttachments(DtoMngAttachmentInModel dtoMngAttachmentInModel);
    }
}
