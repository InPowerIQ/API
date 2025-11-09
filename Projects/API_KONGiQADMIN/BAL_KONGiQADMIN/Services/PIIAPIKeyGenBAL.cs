/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Nishanthi D                             18-Feb-2025                       Initial
         
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_KONGiQADMIN.Helpers;
using DAL_KONGiQADMIN.Models;
using DAL_KONGiQADMIN.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL_KONGiQADMIN.Services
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
