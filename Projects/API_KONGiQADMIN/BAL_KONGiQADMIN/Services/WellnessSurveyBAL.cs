using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL_KONGiQADMIN.Models;
using DAL_KONGiQADMIN.Helpers;
using DAL_KONGiQADMIN.Services;


namespace BAL_KONGiQADMIN.Services
{
    public class WellnessSurveyBAL: IWellnessSurveyBAL
    {
        private WellnessSurveyDAL _wellnessSurveyDAL;

        public WellnessSurveyBAL()
        {
            _wellnessSurveyDAL = new WellnessSurveyDAL();
        }

        #region GetSurveyResponseNew Start

        public Tuple<string, IEnumerable<DtoGetSurveyResponseOutModel>> GetSurveyResponse(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _wellnessSurveyDAL.GetSurveyResponse(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        #endregion


        #region GetActiveCamp Start

        public Tuple<string, IEnumerable<DtoGetActiveCampOutModel>> GetActiveCamp(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _wellnessSurveyDAL.GetActiveCamp(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        #endregion


        #region GetSurveyStatus Start

        public Tuple<string, IEnumerable<DtoGetSurveyStatusOutModel>> GetSurveyStatus(DtoGetSurveyStatusInModel dtoGetSurveyStatusInModel)
        {
            try
            {
                return _wellnessSurveyDAL.GetSurveyStatus(dtoGetSurveyStatusInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetSurveyStatusInModel.Token);
                return null;
            }
        }

        #endregion


        #region GetSurveyResponseDetails Start

        public Tuple<string, IEnumerable<DtoGetSurveyResponseDetailsOutModel>> GetSurveyResponseDetails(DtoGetSurveyResponseDetailsInModel dtoGetSurveyResponseDetailsInModel)
        {
            try
            {
                return _wellnessSurveyDAL.GetSurveyResponseDetails(dtoGetSurveyResponseDetailsInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetSurveyResponseDetailsInModel.Token);
                return null;
            }
        }

        #endregion

        


    }
}
