using DAL_KONGiQ.Helpers;
using DAL_KONGiQ.Models;
/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Usman S	                            11-Feb-2025              		   Initial
          
------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_KONGiQ.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL_KONGiQ.Services
{
    public class ReportsBAL : IReportsBAL
    {
        private ReportsDAL _reportsDAL;
        public ReportsBAL()
        {
            _reportsDAL = new ReportsDAL();
        }

        public DtoRunBOReportOutModel RunBOReport(DtoRunBOReportInModel dtoBOTelerikReportInModel)
        {
            try
            {
                return _reportsDAL.RunBOReport(dtoBOTelerikReportInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBOTelerikReportInModel.Token);
                return null;
            }
        }
    }
}
