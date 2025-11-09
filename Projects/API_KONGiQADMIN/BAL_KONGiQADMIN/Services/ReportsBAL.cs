using DAL_KONGiQADMIN.Helpers;
using DAL_KONGiQADMIN.Models;
/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Nishanthi D	                            18-Feb-2025              		   Initial
          
------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_KONGiQADMIN.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL_KONGiQADMIN.Services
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
