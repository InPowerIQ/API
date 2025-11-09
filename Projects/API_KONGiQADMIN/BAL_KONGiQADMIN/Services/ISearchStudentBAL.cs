/* ----------------------------------------------------------------------------------------------------------------------------------------------------------
Who                             When                            What
------------------------------------------------------------------------------------------------------------------------------------------------------------
Usman S                        09-Apr-2025                     Initial
------------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_KONGiQADMIN.Models;

namespace BAL_KONGiQADMIN.Services
{
    public interface ISearchStudentBAL
    {
        Tuple<string, IEnumerable<DtoSearchStudentOutModel>> GetSearchStudent(DtoSearchStudentInModel dtoSearchStudentInModel);
    }
}
