/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Usman S                             27-Feb-2025                        Initial   
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_KONGiQ.Models;

namespace BAL_KONGiQ.Services
{
    public interface IWellnessSurveyBAL
    {
        Tuple<string, IEnumerable<DtoGetWellnessFormsOutModel>> GetWellnessForms(DtoBaseInModel dtoBaseInModel);

        Tuple<string, DtoGetWellnessSurveyFormOutModel> GetWellnessSurveyForm(DtoGetWellnessSurveyFormInModel dtoGetWellnessSurveyFormInModel);

        Tuple<string, IEnumerable<DtoGetWellnessErrorListOutModel>> GetWellnessErrorList(DtoGetWellnessErrorListInModel dtoGetWellnessErrorListInModel);

        Tuple<string, string, DtoManageWellnessSurveyOutModel> ManageWellnessSurvey(DtoManageWellnessSurveyInModel dtoManageWellnessSurveyInModel);
    }
}
