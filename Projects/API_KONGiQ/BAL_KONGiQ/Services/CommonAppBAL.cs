/*------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Usman S                         19-Feb-2025              		    Initial - GetGroups , GetGroupLogo , SetGroup , GetSessionValue, 
                                                                        GetSessionValueForEncrypt, SetSessionValue , SetSessionValueForDecrypt , 
                                                                        SetSessionValueForList - Implemented
                    
------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_KONGiQ.Helpers;
using DAL_KONGiQ.Models;
using DAL_KONGiQ.Services;

namespace BAL_KONGiQ.Services
{
    public class CommonAppBAL : ICommonAppBAL
    {
        private CommonAppDAL _commonAppDAL;

        public CommonAppBAL()
        {
            _commonAppDAL = new CommonAppDAL();
        }

        public Tuple<string, IEnumerable<DtoGetGroupsOutModel>> GetGroups(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _commonAppDAL.GetGroups(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        public string GetGroupLogo(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _commonAppDAL.GetGroupLogo(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        public string SetGroup(DtoSetGroupInModel dtoSetGroupInModel)
        {
            try
            {
                return _commonAppDAL.SetGroup(dtoSetGroupInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoSetGroupInModel.Token);
                return null;
            }
        }

        public Tuple<string, string> GetSessionValue(DtoGetSessionValueInModel dtoGetSessionValueInModel)
        {
            try
            {
                return _commonAppDAL.GetSessionValue(dtoGetSessionValueInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetSessionValueInModel.Token);
                return null;
            }
        }
        
        public Tuple<string, string> GetSessionValueForEncrypt(DtoGetSessionValueInModel dtoGetSessionValueInModel)
        {
            try
            {
                return _commonAppDAL.GetSessionValueForEncrypt(dtoGetSessionValueInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetSessionValueInModel.Token);
                return null;
            }
        }

        public string SetSessionValue(DtoSetSessionValueInModel dtoSetSessionValueInModel)
        {
            try
            {
                return _commonAppDAL.SetSessionValue(dtoSetSessionValueInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoSetSessionValueInModel.Token);
                return null;
            }
        }

        public string SetSessionValueForDecrypt(DtoSetSessionValueInModel dtoSetSessionValueInModel)
        {
            try
            {
                return _commonAppDAL.SetSessionValueForDecrypt(dtoSetSessionValueInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoSetSessionValueInModel.Token);
                return null;
            }
        }

        public string SetSessionValueForList(DtoSetSessionValueForListInModel dtoSetSessionValueForListInModel)
        {
            try
            {
                return _commonAppDAL.SetSessionValueForList(dtoSetSessionValueForListInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoSetSessionValueForListInModel.Token);
                return null;
            }
        }       
    }
}
