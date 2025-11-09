/*------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Usman S                         09-Apr-2025              		    Initial 
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_KONGiQADMIN.Helpers;
using DAL_KONGiQADMIN.Models;
using DAL_KONGiQADMIN.OracleConnectionServices;
using DAL_KONGiQADMIN.Services;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace BAL_KONGiQADMIN.Services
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

        public string SetSessionValueList(DtoSetSessionValueListInModel dtoSetSessionValueInModel)
        {
            try
            {
                return _commonAppDAL.SetSessionValueList(dtoSetSessionValueInModel);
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

        public Tuple<string, IEnumerable<DtoGetSportsOutModel>> GetSports(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _commonAppDAL.GetSports(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        public Tuple<string, IEnumerable<DtoGetStuClassOutModel>> GetStuClass(DtoGetStuClassInModel dtoGetStuClassInModel)
        {
            try
            {
                return _commonAppDAL.GetStuClass(dtoGetStuClassInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetStuClassInModel.Token);
                return null;
            }
        }       
    }
}
