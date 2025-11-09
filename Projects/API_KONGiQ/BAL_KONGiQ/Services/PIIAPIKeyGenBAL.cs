/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Nishanthi D                             07-Feb-2025                       Initial
         
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_KONGiQ.Helpers;
using DAL_KONGiQ.Models;
using DAL_KONGiQ.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL_KONGiQ.Services
{
    public class PIIAPIKeyGenBAL : IPIIAPIKeyGenBAL
    {
        private PIIAPIKeyGenDAL pIIAPIKeyGenDAL;

        public PIIAPIKeyGenBAL()
        {
            pIIAPIKeyGenDAL = new PIIAPIKeyGenDAL();
        }
        #region PII Key Generation
        public Tuple<string, PIIAPIKeyOutModel> PiiApiKeyGen(PIIBrowKeyInModel pIIBrowKeyInModel, string PIIEncPvtKey)
        {
            try
            {
                return pIIAPIKeyGenDAL.PiiApiKeyGen(pIIBrowKeyInModel, PIIEncPvtKey);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, pIIBrowKeyInModel.Token);
                return null;
            }
        }
        #endregion
    }
}
