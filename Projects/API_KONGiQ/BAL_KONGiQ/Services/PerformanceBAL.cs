/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Rishi Priya V                         06-Mar-2025                         Initial   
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
    public class PerformanceBAL : IPerformanceBAL
    {
        private PerformanceDAL _performanceDAL;

        public PerformanceBAL()
        {
            _performanceDAL = new PerformanceDAL();
        }

        #region GetPerformanceDetails Start

        public Tuple<string, IEnumerable<DtoGetPerformanceDetailsOutModel>> GetPerformanceDetails(DtoGetPerformanceDetailsInModel dtoGetPerformanceDetailsInModel)
        {
            try
            {
                return _performanceDAL.GetPerformanceDetails(dtoGetPerformanceDetailsInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetPerformanceDetailsInModel.Token);
                return null;
            }
        }

        #endregion

        #region GetScheduledPerformanceDetails Start

        public Tuple<string, IEnumerable<DtoGetScheduledPerformanceDetailsOutModel>> GetScheduledPerformanceDetails(DtoGetScheduledPerformanceDetailsInModel dtoGetScheduledPerformanceDetailsInModel)
        {
            try
            {
                return _performanceDAL.GetScheduledPerformanceDetails(dtoGetScheduledPerformanceDetailsInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetScheduledPerformanceDetailsInModel.Token);
                return null;
            }
        }

        #endregion 

        #region GetPerformanceAttemptsDetails Start

        public Tuple<string, IEnumerable<DtoGetPerformanceAttemptsDetailsOutModel>> GetPerformanceAttemptsDetails(DtoGetPerformanceAttemptsDetailsInModel dtoGetPerformanceAttemptsDetailsInModel)
        {
            try
            {
                return _performanceDAL.GetPerformanceAttemptsDetails(dtoGetPerformanceAttemptsDetailsInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetPerformanceAttemptsDetailsInModel.Token);
                return null;
            }
        }

        #endregion

        #region GetPerformanceGraphDetails Start

        public Tuple<string, IEnumerable<DtoGetPerformanceGraphDetailsOutModel>> GetPerformanceGraphDetails(DtoGetPerformanceGraphDetailsInModel dtoGetPerformanceGraphDetailsInModel)
        {
            try
            {
                return _performanceDAL.GetPerformanceGraphDetails(dtoGetPerformanceGraphDetailsInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetPerformanceGraphDetailsInModel.Token);
                return null;
            }
        }

        #endregion 
    }
}