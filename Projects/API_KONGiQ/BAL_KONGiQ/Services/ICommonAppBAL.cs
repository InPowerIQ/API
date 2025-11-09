/*------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Usman S                         19-Feb-2025              		    Initial - GetGroups , GetGroupLogo , SetGroup , GetSessionValue, 
                                                                        GetSessionValueForEncrypt, SetSessionValue , SetSessionValueForDecrypt , 
                                                                        SetSessionValueForList - Implemented
                    
------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_KONGiQ.Models;

namespace BAL_KONGiQ.Services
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
        string SetSessionValueForList(DtoSetSessionValueForListInModel dtoSetSessionValueForListInModel);       
    }
}
