using DAL_KONGiQADMIN.Helpers;
using DAL_KONGiQADMIN.Models;
using DAL_KONGiQADMIN.Services;

namespace BAL_KONGiQADMIN.Services
{
    public class StudentInformationBAL : IStudentInformationBAL
    {
        private StudentInformationDAL _studentInformationDAL;
        public StudentInformationBAL()
        {
            _studentInformationDAL = new StudentInformationDAL();
        }

        #region GetStudentSportPosition
        public Tuple<string, IEnumerable<DtoGetStuSportPosOutModel>> GetStudentSportPosition(DtoGetStuSportPosInModel dtoGetStuSportPosInModel)
        {
            try
            {
                return _studentInformationDAL.GetStudentSportPosition(dtoGetStuSportPosInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetStuSportPosInModel.Token);
                return null;
            }
        }
        #endregion GetStudentSportPosition
       
        #region GetAthleteInfo
        public Tuple<string, DtoGetAthleteInfoOutModel> GetAthleteInfo(DtoGetAthleteInfoInModel dtoGetAthleteInfoInModel)
        {
            try
            {
                return _studentInformationDAL.GetAthleteInfo(dtoGetAthleteInfoInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetAthleteInfoInModel.Token);
                return null;
            }
        }
        #endregion GetAthleteInfo

        #region GetUOM
        public Tuple<string, DtoGetUOMOutModel> GetUOM(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _studentInformationDAL.GetUOM(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion GetUOM

        #region GetFileAttachments
        public Tuple<string, IEnumerable<DtoGetFileAttachmentsOutModel>> GetFileAttachments(DtoGetFileAttachmentsInModel dtoGetFileAttachmentsInModel)
        {
            try
            {
                return _studentInformationDAL.GetFileAttachments(dtoGetFileAttachmentsInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetFileAttachmentsInModel.Token);
                return null;
            }
        }
        #endregion GetFileAttachments

        #region GetMedicalAlerts
        public Tuple<string, IEnumerable<DtoGetMedAlertsOutModel>> GetMedicalAlerts(DtoGetMedAlertsInModel dtoGetMedAlertsInModel)
        {
            try
            {
                return _studentInformationDAL.GetMedicalAlerts(dtoGetMedAlertsInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetMedAlertsInModel.Token);
                return null;
            }
        }
        #endregion GetMedicalAlerts

        #region UnlockUser
        public string UnlockUser(DtoUnlockUserInModel dtoUnlockUserInModel)
        {
            try
            {
                return _studentInformationDAL.UnlockUser(dtoUnlockUserInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoUnlockUserInModel.Token);
                return null;
            }
        }
        #endregion UnlockUser

        #region GetStrTrainings
        public Tuple<string, IEnumerable<DtoGetStrTrainingsOutModel>> GetStrTrainings(DtoGetStrTrainingsInModel dtoGetStrTrainingsInModel)
        {
            try
            {
                return _studentInformationDAL.GetStrTrainings(dtoGetStrTrainingsInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetStrTrainingsInModel.Token);
                return null;
            }
        }
        #endregion GetStrTrainings

        #region GetWgtHistGraph
        public Tuple<string, IEnumerable<DtoGetWgtHistGraphOutModel>> GetWgtHistGraph(DtoGetWgtHistGraphInModel dtoGetWgtHistGraphInModel)
        {
            try
            {
                return _studentInformationDAL.GetWgtHistGraph(dtoGetWgtHistGraphInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetWgtHistGraphInModel.Token);
                return null;
            }
        }
        #endregion GetWgtHistGraph

        #region GetStrHistGraph
        public Tuple<string, IEnumerable<DtoGetStrHistGraphOutModel>> GetStrHistGraph(DtoGetStrHistGraphInModel dtoGetStrHistGraphInModel)
        {
            try
            {
                return _studentInformationDAL.GetStrHistGraph(dtoGetStrHistGraphInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetStrHistGraphInModel.Token);
                return null;
            }
        }
        #endregion GetStrHistGraph      

        #region MngUpdateCovidSurFlag
        public string MngUpdateCovidSurFlag(DtoMngUpdateCovidSurFlagInModel dtoMngUpdateCovidSurFlagInModel)
        {
            try
            {
                return _studentInformationDAL.MngUpdateCovidSurFlag(dtoMngUpdateCovidSurFlagInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoMngUpdateCovidSurFlagInModel.Token);
                return null;
            }
        }
        #endregion MngUpdateCovidSurFlag

        #region MngAthleteInfo
        public string MngAthleteInfo(DtoMngAthleteInfoInModel dtoMngAthleteInfoInModel)
        {
            try
            {
                return _studentInformationDAL.MngAthleteInfo(dtoMngAthleteInfoInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoMngAthleteInfoInModel.Token);
                return null;
            }
        }
        #endregion MngAthleteInfo

        #region MngContactInfo
        public string MngContactInfo(DtoMngContactInfoInModel dtoMngContactInfoInModel)
        {
            try
            {
                return _studentInformationDAL.MngContactInfo(dtoMngContactInfoInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoMngContactInfoInModel.Token);
                return null;
            }
        }
        #endregion MngAthleteInfo

        #region GetAllergyTypes Start

        public Tuple<string, IEnumerable<DtoGetAllergyTypesOutModel>> GetAllergyTypes(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _studentInformationDAL.GetAllergyTypes(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        #endregion 

        #region GetEditAlerts Start

        public Tuple<string, DtoGetEditAlertsOutModel> GetEditAlerts(DtoGetEditAlertsInModel dtoGetEditAlertsInModel)
        {
            try
            {
                return _studentInformationDAL.GetEditAlerts(dtoGetEditAlertsInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetEditAlertsInModel.Token);
                return null;
            }
        }

        #endregion

        #region SendPortalUserInvite
        public string SendPortalUserInvite(DtoSendPortalUserInviteInModel dtoSendPortalUserInviteInModel)
        {

            try
            {
                return _studentInformationDAL.SendPortalUserInvite(dtoSendPortalUserInviteInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoSendPortalUserInviteInModel.Token);
                return null;
            }
        }

        #endregion

        #region GetStudentList
        public Tuple<string, IEnumerable<DtoGetStudentListOutModel>> GetStudentList(DtoGetStudentListInModel dtoGetStudentListInModel)
        {
            try
            {
                return _studentInformationDAL.GetStudentList(dtoGetStudentListInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetStudentListInModel.Token);
                return null;
            }
        }
        #endregion GetStudentList      
    }
}
