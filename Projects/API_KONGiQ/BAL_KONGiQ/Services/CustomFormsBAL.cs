/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Ruba P                      	        13-Feb-2025               		   Initial
         
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_KONGiQ.Helpers;
using DAL_KONGiQ.Models;
using DAL_KONGiQ.Services;
namespace BAL_KONGiQ.Services
{
    public class CustomFormsBAL : ICustomFormsBAL
    {
        private CustomFormsDAL _customFormsDAL;
        public CustomFormsBAL()
        {
            _customFormsDAL = new CustomFormsDAL();
        }
        public Tuple<string, IEnumerable<DtoGetFormsOutModel>> GetCustomForms(DtoGetCustFormsInModel dtoGetCustFormsInModel)
        {
            try
            {
                return _customFormsDAL.GetCustomForms(dtoGetCustFormsInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetCustFormsInModel.Token);
                return null;
            }
        }
        public Tuple<string, DtoGetCustomFormsOutModel> GetCustFormDetails(DtoGetCustomFormInModel getCustomFormInModel)
        {
            try
            {
                return _customFormsDAL.GetCustFormDetails(getCustomFormInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, getCustomFormInModel.Token);
                return null;
            }
        }
        public Tuple<string, string> GetAutoSaveUpdateAnswer(DtoSaveAutoCFInModel saveCustomFormsInModel)
        {
            try
            {
                return _customFormsDAL.GetAutoSaveUpdateAnswer(saveCustomFormsInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, saveCustomFormsInModel.Token);
                return null;
            }
        }
        public Tuple<string, string> CustomFormSubmit(DtoCustomFormSubmitInModel dtoCustomFormSubmitInModel)
        {
            try
            {
                return _customFormsDAL.CustomFormSubmit(dtoCustomFormSubmitInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoCustomFormSubmitInModel.Token);
                return null;
            }

        }
        public Tuple<string, IEnumerable<DtoGetCFErrorListOutModel>> GetCFErrorList(DtoGetCFErrorListInModel dtoGetCFErrorListInModel)
        {
            try
            {
                return _customFormsDAL.GetCFErrorList(dtoGetCFErrorListInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetCFErrorListInModel.Token);
                return null;
            }
        }      
    }
}
