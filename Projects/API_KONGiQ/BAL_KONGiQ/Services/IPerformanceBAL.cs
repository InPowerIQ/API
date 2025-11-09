/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Rishi Priya V                        06-Mar-2025                          Initial   
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_KONGiQ.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL_KONGiQ.Services
{
    public interface IPerformanceBAL
    {

        #region GetPerformanceDetails Start

        Tuple<string, IEnumerable<DtoGetPerformanceDetailsOutModel>> GetPerformanceDetails(DtoGetPerformanceDetailsInModel dtoGetPerformanceDetailsInModel);

        #endregion

        #region GetScheduledPerformanceDetails Start

        Tuple<string, IEnumerable<DtoGetScheduledPerformanceDetailsOutModel>> GetScheduledPerformanceDetails(DtoGetScheduledPerformanceDetailsInModel dtoGetScheduledPerformanceDetailsInModel);

        #endregion

        #region GetPerformanceAttemptsDetails Start

        Tuple<string, IEnumerable<DtoGetPerformanceAttemptsDetailsOutModel>> GetPerformanceAttemptsDetails(DtoGetPerformanceAttemptsDetailsInModel dtoGetPerformanceAttemptsDetailsInModel);

        #endregion

        #region GetPerformanceGraphDetails Start

        Tuple<string, IEnumerable<DtoGetPerformanceGraphDetailsOutModel>> GetPerformanceGraphDetails(DtoGetPerformanceGraphDetailsInModel dtoGetPerformanceGraphDetailsInModel);

        #endregion 
    }
}

