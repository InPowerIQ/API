/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 

Thangadurai A                           17-Feb-2025                        Initial   
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_KONGiQ.Models;

namespace BAL_KONGiQ.Services
{
    public interface ICommonMobileAppBAL
    {
        Tuple<string, IEnumerable<DtoGetMobWidgetOutModel>> GetMyMobileWidgetItems(DtoBaseInModel dtoBaseInModel);

        Tuple<string, IEnumerable<DtoGetParentStudentOutModel>> GetParentStudent(DtoBaseInModel dtoBaseInModel);

        string MngAuthorizeStudentByParent(DtoMngAuthorizeStudentByParentInModel dtoMngAuthorizeStudentByParentInModel);

        Tuple<string, DtoGetMyProfileOutModel> GetMyProfile(DtoBaseInModel dtoBaseInModel);

        Tuple<string, IEnumerable<DtoGetSystemAlertMessageOutModel>> GetSystemAlertMessage(DtoBaseInModel dtoBaseInModel);

        Tuple<string, IEnumerable<DtoGetMyUnreadInAppMsgOutModel>> GetUnreadInAppMsg(DtoBaseInModel dtoBaseInModel);

        string GetUnreadInAppMsgCount(DtoBaseInModel dtoBaseInModel);

        string GetUnreadMsgCnt(DtoBaseInModel dtoBaseInModel);

        Tuple<string, DtoGetFormsCountOutModel> GetFormsCount(DtoBaseInModel dtoBaseInModel);

        Tuple<string, IEnumerable<DtoGetIncompleteFormOutModel>> GetIncompleteForm(DtoBaseInModel dtoBaseInModel);

        public Tuple<string, string> MngAttachments(DtoMngAttachmentInModel dtoMngAttachmentInModel);

        Tuple<string, DtoGetUserNameOutModel> GetMyUserName(DtoBaseInModel dtoBaseInModel);

        Tuple<string, string> UpdChangeUserID(DtoUpdChangeUserIDInModel dtoUpdChangeUserIDInModel);

        string GetCovid19Status(DtoBaseInModel dtoBaseInModel);

        Tuple<string, string> ChangePassword(DtoChangePasswordInModel dtoChangePasswordInModel);

        #region GetParentDetails Start

        Tuple<string, IEnumerable<DtoGetParentDetailsOutModel>> GetParentDetails(DtoBaseInModel dtoBaseInModel);

        #endregion

        #region GetState Start

        Tuple<string, IEnumerable<DtoGetStateOutModel>> GetState(DtoBaseInModel dtoBaseInModel);

        #endregion

        string MngParentGuardians(MngParentGuardiansInModel mngParentGuardiansInModel);

        string InsMobileErrorAfterLogin(DtoInsMobileErrorAfterLoginInModel dtoInsMobileErrorAfterLoginInModel);

        Tuple<string, string> CheckAvailableUserId(DtoCheckAvailableUserIDInModel dtoCheckAvailableUserIDInModel);
    }
}
