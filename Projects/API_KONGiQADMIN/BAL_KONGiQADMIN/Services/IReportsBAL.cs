/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Nishanthi D	                            18-Feb-2025              		   Initial
          
------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_KONGiQADMIN.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL_KONGiQADMIN.Services
{
    public interface IReportsBAL
    {
        DtoRunBOReportOutModel RunBOReport(DtoRunBOReportInModel dtoRunBOReportInModel);
    }
}
