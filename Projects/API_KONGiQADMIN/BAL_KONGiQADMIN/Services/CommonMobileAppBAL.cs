/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 

Usman S                             04-Apr-2025                        Initial        
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_KONGiQADMIN.Helpers;
using DAL_KONGiQADMIN.Models;
using DAL_KONGiQADMIN.Services;

namespace BAL_KONGiQADMIN.Services
{
    public class CommonMobileAppBAL : ICommonMobileAppBAL
    {
        private CommonMobileAppDAL _commonMobileAppDAL;

        public CommonMobileAppBAL()
        {
            _commonMobileAppDAL = new CommonMobileAppDAL();
        }

        #region GetMyMobileWidgetItems
        public Tuple<string, IEnumerable<DtoGetMobWidgetOutModel>> GetMyMobileWidgetItems(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _commonMobileAppDAL.GetMyMobileWidgetItems(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        #endregion

        #region InsMobileLogVals Start
        public string InsMobileErrorAfterLogin(DtoInsMobileErrorAfterLoginInModel dtoInsMobileErrorAfterLoginInModel)
        {
            try
            {
                return _commonMobileAppDAL.InsMobileErrorAfterLogin(dtoInsMobileErrorAfterLoginInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoInsMobileErrorAfterLoginInModel.Token);
                return null;
            }
        }
        #endregion InsMobileLogVals

        #region Change password Start
        public Tuple<string, string> ChangePassword(DtoChangePasswordInModel dtoChangePasswordInModel)
        {
            try
            {
                return _commonMobileAppDAL.ChangePassword(dtoChangePasswordInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoChangePasswordInModel.Token);
                return null;
            }
        }
        #endregion

        #region ManageAlertAllergy Start
        public string ManageAlertAllergy(DtoManageAlertAllergyInModel dtoManageAlertAllergyInModel)
        {
            try
            {
                return _commonMobileAppDAL.ManageAlertAllergy(dtoManageAlertAllergyInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoManageAlertAllergyInModel.Token);
                return null;
            }
        }
        #endregion 

        #region GetBillableFlagCount Start
        public string GetBillableFlagCount(DtoGetBillableFlagCountInModel dtoGetBillableFlagCountInModel)
        {
            try
            {
                return _commonMobileAppDAL.GetBillableFlagCount(dtoGetBillableFlagCountInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetBillableFlagCountInModel.Token);
                return null;
            }
        }
        #endregion

        #region GetPartyDetails Start
        public Tuple<string, DtoGetPartyDetailsOutModel> GetPartyDetails(DtoGetPartyDetailsInModel dtoGetPartyDetailsInModel)
        {
            try
            {
                return _commonMobileAppDAL.GetPartyDetails(dtoGetPartyDetailsInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetPartyDetailsInModel.Token);
                return null;
            }
        }
        #endregion

        #region GetTeamEventAppts
        public Tuple<string, IEnumerable<DtoGetTeamEventApptsOutModel>> GetTeamEventAppts(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _commonMobileAppDAL.GetTeamEventAppts(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion

        #region ManageCovidTestResult Start
        public string ManageCovidTestResult(DtoManageCovidTestResultInModel dtoManageCovidTestResultInModel)
        {
            try
            {
                return _commonMobileAppDAL.ManageCovidTestResult(dtoManageCovidTestResultInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoManageCovidTestResultInModel.Token);
                return null;
            }
        }
        #endregion

        #region GetAttachmentTypes Start
        public Tuple<string, IEnumerable<DtoGetAttachmentTypesOutModel>> GetAttachmentTypes(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _commonMobileAppDAL.GetAttachmentTypes(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion

        #region GetCov19Groups Start
        public Tuple<string, IEnumerable<DtoGetCov19GroupsOutModel>> GetCov19Groups(DtoGetCov19GroupsInModel dtoGetCov19GroupsInModel)
        {
            try
            {
                return _commonMobileAppDAL.GetCov19Groups(dtoGetCov19GroupsInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetCov19GroupsInModel.Token);
                return null;
            }
        }
        #endregion

        #region GetUnreadInAppMsg Start
        public Tuple<string, IEnumerable<DtoGetMyUnreadInAppMsgOutModel>> GetUnreadInAppMsg(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _commonMobileAppDAL.GetUnreadInAppMsg(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        #endregion  

        #region GetUnreadInAppMsgCount Start
        public string GetUnreadInAppMsgCount(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _commonMobileAppDAL.GetUnreadInAppMsgCount(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        #endregion  

        #region GetUnreadMsgCnt Start
        public string GetUnreadMsgCnt(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _commonMobileAppDAL.GetUnreadMsgCnt(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        #endregion  

        #region GetSurveyAlertNotificationCnt Start
        public string GetSurveyAlertNotificationCnt(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _commonMobileAppDAL.GetSurveyAlertNotificationCnt(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        #endregion 

        #region GetAdmUnreadSurveyAlert Start

        public Tuple<string, IEnumerable<DtoGetAdmUnreadSurveyAlertOutModel>> GetAdmUnreadSurveyAlert(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _commonMobileAppDAL.GetAdmUnreadSurveyAlert(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        #endregion

        #region GetTeamEvents Start

        public Tuple<string, IEnumerable<DtoGetTeamEventsOutModel>> GetTeamEvents(DtoGetTeamEventsInModel dtoGetTeamEventsInModel)
        {
            try
            {
                return _commonMobileAppDAL.GetTeamEvents(dtoGetTeamEventsInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetTeamEventsInModel.Token);
                return null;
            }
        }

        #endregion  

        #region GetUserName Start

        public Tuple<string, DtoGetUserNameOutModel> GetUserName(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _commonMobileAppDAL.GetUserName(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        #endregion

        #region GetMyProfile Start
        public Tuple<string, DtoGetMyProfileOutModel> GetMyProfile(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _commonMobileAppDAL.GetMyProfile(dtoBaseInModel);

            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion

        #region UpdChangeUserID Start
        public Tuple<string, string> UpdChangeUserID(DtoUpdChangeUserIDInModel dtoUpdChangeUserIDInModel)
        {
            try
            {
                return _commonMobileAppDAL.UpdChangeUserID(dtoUpdChangeUserIDInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoUpdChangeUserIDInModel.Token);
                return null;
            }
        }

        #endregion

        #region CheckAvailableUserId
        public Tuple<string, string> CheckAvailableUserId(DtoCheckAvailableUserIDInModel dtoCheckAvailableUserIDInModel)
        {

            try
            {
                return _commonMobileAppDAL.CheckAvailableUserId(dtoCheckAvailableUserIDInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoCheckAvailableUserIDInModel.Token);
                return null;
            }
        }

        #endregion

        #region GetMyTrustedDevice Start

        public Tuple<string, IEnumerable<DtoGetTrustedDeviceOutModel>> GetMyTrustedDevice(DtoBaseInModel dtoBaseInModel, string deviceToken)
        {
            try
            {
                return _commonMobileAppDAL.GetMyTrustedDevice(dtoBaseInModel, deviceToken);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        #endregion

        #region DeleteTrustedDevice Start

        public string DeleteTrustedDevice(DtoDeleteTrustedDeviceInModel dtoDeleteTrustedDeviceInModel)
        {
            try
            {
                return _commonMobileAppDAL.DeleteTrustedDevice(dtoDeleteTrustedDeviceInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoDeleteTrustedDeviceInModel.Token);
                return null;
            }

        }

        #endregion

        #region MngMyContactInfo
        public Tuple<string, string> MngMyContactInfo(DtoMngMyContactInfoInModel dtoMngMyContactInfoInModel)
        {
            try
            {
                return _commonMobileAppDAL.MngMyContactInfo(dtoMngMyContactInfoInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoMngMyContactInfoInModel.Token);
                return null;
            }
        }
        #endregion

        #region ValMyTFACode
        public Tuple<string, string> ValMyTFACode(DtoValMyTFACodeInModel dtoValMyTFACodeInModel)
        {
            try
            {
                return _commonMobileAppDAL.ValMyTFACode(dtoValMyTFACodeInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoValMyTFACodeInModel.Token);
                return null;
            }
        }
        #endregion

        #region ManageCovidTestResultImage Start
        public string ManageCovidTestResultImage(DtoManageCovidTestResultImageInModel dtoManageCovidTestResultImageInModel, string fileName)
        {
            try
            {
                return _commonMobileAppDAL.ManageCovidTestResultImage(dtoManageCovidTestResultImageInModel, fileName);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoManageCovidTestResultImageInModel.Token);
                return null;
            }
        }
        #endregion

        #region Mng_Attachments
        public Tuple<string, string> MngAttachments(DtoMngAttachmentInModel dtoMngAttachmentInModel)
        {
            try
            {
                return _commonMobileAppDAL.MngAttachments(dtoMngAttachmentInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoMngAttachmentInModel.Token);
                return null;
            }
        }
        #endregion Mng_Attachments   
    }
}
