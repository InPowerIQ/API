/* ----------------------------------------------------------------------------------------------------------------------------------------------------------
Who                             When                            What
------------------------------------------------------------------------------------------------------------------------------------------------------------
Usman S                        09-Apr-2025                     Initial
------------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_KONGiQADMIN.Helpers;
using DAL_KONGiQADMIN.Models;
using DAL_KONGiQADMIN.Services;

namespace BAL_KONGiQADMIN.Services
{
    public class SearchStudentBAL : ISearchStudentBAL
    {
        private SearchStudentDAL _searchStudentDAL;
        public SearchStudentBAL()
        {
            _searchStudentDAL = new SearchStudentDAL();
        }
        public Tuple<string, IEnumerable<DtoSearchStudentOutModel>> GetSearchStudent(DtoSearchStudentInModel dtoSearchStudentInModel)
        {
            try
            {
                return _searchStudentDAL.GetSearchStudent(dtoSearchStudentInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoSearchStudentInModel.Token);
                return null;
            }
        }
    }
}
