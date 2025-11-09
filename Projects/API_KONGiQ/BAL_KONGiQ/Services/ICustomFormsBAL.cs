/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Ruba P                      	        13-Feb-2025               		   Initial
         
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_KONGiQ.Models;

namespace BAL_KONGiQ.Services
{
    public interface ICustomFormsBAL
    {
        Tuple<string, IEnumerable<DtoGetFormsOutModel>> GetCustomForms(DtoGetCustFormsInModel dtoGetCustFormsInModel);
        Tuple<string, DtoGetCustomFormsOutModel> GetCustFormDetails(DtoGetCustomFormInModel getCustomFormInModel);
        Tuple<string, string> GetAutoSaveUpdateAnswer(DtoSaveAutoCFInModel saveCustomFormsInModel);
        Tuple<string, string> CustomFormSubmit(DtoCustomFormSubmitInModel dtoCustomFormSubmitInModel);
        Tuple<string, IEnumerable<DtoGetCFErrorListOutModel>> GetCFErrorList(DtoGetCFErrorListInModel dtoGetCFErrorListInModel);       
    }
}
