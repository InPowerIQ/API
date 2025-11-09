/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Nishanthi D                             07-Feb-2025                       Initial
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_KONGiQ.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL_KONGiQ.Services
{
    #region PII Key Generation
    public interface IPIIAPIKeyGenBAL
    {
        Tuple<string, PIIAPIKeyOutModel> PiiApiKeyGen(PIIBrowKeyInModel pIIBrowKeyInModel, string PIIEncPvtKey);
    }
    #endregion
}
