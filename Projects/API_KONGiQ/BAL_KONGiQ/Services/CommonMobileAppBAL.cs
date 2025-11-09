/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 

Thangadurai A                           17-Feb-2025                        Initial         
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_KONGiQ.Helpers;
using DAL_KONGiQ.Models;
using DAL_KONGiQ.Services;

namespace BAL_KONGiQ.Services
{
    public class CommonMobileAppBAL : ICommonMobileAppBAL
    {
        private CommonMobileAppDAL _commonMobileAppDAL;

        public CommonMobileAppBAL()
        {
            _commonMobileAppDAL = new CommonMobileAppDAL();
        }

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


        #region GetParentStudent Start

        public Tuple<string, IEnumerable<DtoGetParentStudentOutModel>> GetParentStudent(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _commonMobileAppDAL.GetParentStudent(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        #endregion PushNotifications End

        #region MngAuthroizeStudentByParent Start
        public string MngAuthorizeStudentByParent(DtoMngAuthorizeStudentByParentInModel dtoMngAuthorizeStudentByParentInModel)
        {
            try
            {
                return _commonMobileAppDAL.MngAuthorizeStudentByParent(dtoMngAuthorizeStudentByParentInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoMngAuthorizeStudentByParentInModel.Token);
                return null;
            }
        }
        #endregion  End

        #region GetMyProfile
        public Tuple<string, DtoGetMyProfileOutModel> GetMyProfile(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _commonMobileAppDAL.GetMyProfile(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null; ;
            }
        }
        #endregion

        #region GetSystemAlertMessage Start

        public Tuple<string, IEnumerable<DtoGetSystemAlertMessageOutModel>> GetSystemAlertMessage(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _commonMobileAppDAL.GetSystemAlertMessage(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        #endregion  End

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

        #endregion  End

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

        #endregion  End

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

        #endregion  End

        #region GetFormsCount Start

        public Tuple<string, DtoGetFormsCountOutModel> GetFormsCount(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _commonMobileAppDAL.GetFormsCount(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        #endregion  End

        #region GetIncompleteForm Start

        public Tuple<string, IEnumerable<DtoGetIncompleteFormOutModel>> GetIncompleteForm(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _commonMobileAppDAL.GetIncompleteForm(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        #endregion  End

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

        #region GetUserName Start
        public Tuple<string, DtoGetUserNameOutModel> GetMyUserName(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _commonMobileAppDAL.GetMyUserName(dtoBaseInModel);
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

        #region GetCovid19Status Start

        public string GetCovid19Status(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _commonMobileAppDAL.GetCovid19Status(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        #endregion  End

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

        #region GetParentDetails Start

        public Tuple<string, IEnumerable<DtoGetParentDetailsOutModel>> GetParentDetails(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _commonMobileAppDAL.GetParentDetails(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        #endregion

        #region GetState Start

        public Tuple<string, IEnumerable<DtoGetStateOutModel>> GetState(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _commonMobileAppDAL.GetState(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        #endregion

        #region MngParentGuardians
        public string MngParentGuardians(MngParentGuardiansInModel mngParentGuardiansInModel)
        {
            try
            {
                return _commonMobileAppDAL.MngParentGuardians(mngParentGuardiansInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, mngParentGuardiansInModel.Token);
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
    }
}
