/*------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Usman S                         09-Apr-2025              		    Initial 
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_KONGiQADMIN.Models;

namespace BAL_KONGiQADMIN.Services
{
    public interface ICommonAppBAL
    {
        Tuple<string, IEnumerable<DtoGetGroupsOutModel>> GetGroups(DtoBaseInModel dtoGetDashboardIntModel);
        string GetGroupLogo(DtoBaseInModel dtoBaseInModel);
        string SetGroup(DtoSetGroupInModel dtoSetGroupInModel);
        Tuple<string, string> GetSessionValue(DtoGetSessionValueInModel dtoGetSessionValueInModel);
        Tuple<string, string> GetSessionValueForEncrypt(DtoGetSessionValueInModel dtoGetSessionValueInModel);
        string SetSessionValue(DtoSetSessionValueInModel dtoSetSessionValueInModel);
        string SetSessionValueForDecrypt(DtoSetSessionValueInModel dtoSetSessionValueInModel);
        Tuple<string, IEnumerable<DtoGetSportsOutModel>> GetSports(DtoBaseInModel dtoBaseInModel);
        Tuple<string, IEnumerable<DtoGetStuClassOutModel>> GetStuClass(DtoGetStuClassInModel dtoGetStuClassInModel);
        string SetSessionValueList(DtoSetSessionValueListInModel dtoSetSessionValueInModel);
        string SetSessionValueForList(DtoSetSessionValueForListInModel dtoSetSessionValueForListInModel);
        
    }
}
