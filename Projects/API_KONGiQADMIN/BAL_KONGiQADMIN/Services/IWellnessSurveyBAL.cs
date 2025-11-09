using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL_KONGiQADMIN.Models;

namespace BAL_KONGiQADMIN.Services
{
    public interface IWellnessSurveyBAL
    {
        Tuple<string, IEnumerable<DtoGetSurveyResponseOutModel>> GetSurveyResponse(DtoBaseInModel dtoBaseInModel);

        Tuple<string, IEnumerable<DtoGetActiveCampOutModel>> GetActiveCamp(DtoBaseInModel dtoBaseInModel);

        Tuple<string, IEnumerable<DtoGetSurveyStatusOutModel>> GetSurveyStatus(DtoGetSurveyStatusInModel dtoGetSurveyStatusInModel);

        Tuple<string, IEnumerable<DtoGetSurveyResponseDetailsOutModel>> GetSurveyResponseDetails(DtoGetSurveyResponseDetailsInModel dtoGetSurveyResponseDetailsInModel);

        
    }
}
