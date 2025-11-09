/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Usman S                                 27-Feb-2025                        Initial   
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_KONGiQ.Helpers;
using DAL_KONGiQ.Models;
using DAL_KONGiQ.Services;

namespace BAL_KONGiQ.Services
{
    public class WellnessSurveyBAL : IWellnessSurveyBAL
    {
        private WellnessSurveyDAL _wellnessSurveyDAL;

        public WellnessSurveyBAL()
        {
            _wellnessSurveyDAL = new WellnessSurveyDAL();
        }

        #region GetWellnessForms Start

        public Tuple<string, IEnumerable<DtoGetWellnessFormsOutModel>> GetWellnessForms(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _wellnessSurveyDAL.GetWellnessForms(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        #endregion

        #region GetWellnessSurveyForm Start

        public Tuple<string, DtoGetWellnessSurveyFormOutModel> GetWellnessSurveyForm(DtoGetWellnessSurveyFormInModel dtoGetWellnessSurveyFormInModel)
        {
            try
            {
                return _wellnessSurveyDAL.GetWellnessSurveyForm(dtoGetWellnessSurveyFormInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetWellnessSurveyFormInModel.Token);
                return null;
            }
        }

        #endregion

        #region GetWellnessErrorList Start

        public Tuple<string, IEnumerable<DtoGetWellnessErrorListOutModel>> GetWellnessErrorList(DtoGetWellnessErrorListInModel dtoGetWellnessErrorListInModel)
        {
            try
            {
                return _wellnessSurveyDAL.GetWellnessErrorList(dtoGetWellnessErrorListInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetWellnessErrorListInModel.Token);
                return null;
            }
        }

        #endregion

        #region ManageWellnessSurvey Start

        public Tuple<string, string, DtoManageWellnessSurveyOutModel> ManageWellnessSurvey(DtoManageWellnessSurveyInModel dtoManageWellnessSurveyInModel)
        {
            try
            {
                return _wellnessSurveyDAL.ManageWellnessSurvey(dtoManageWellnessSurveyInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoManageWellnessSurveyInModel.Token);
                return null;
            }
        }

        #endregion

    }
}
