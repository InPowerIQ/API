/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Usman S                             25-Feb-2025                        Initial   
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
    public class StrengthScheduleBAL : IStrengthScheduleBAL
    {
        private StrengthScheduleDAL _strengthScheduleDAL;

        public StrengthScheduleBAL()
        {
            _strengthScheduleDAL = new StrengthScheduleDAL();
        }

        #region GetPerformanceTestName Start

        public Tuple<string, IEnumerable<DtoGetStrengthTrainingNameOutModel>> GetPerformanceTestName(DtoGetStrengthTrainingNameInModel dtoGetStrengthTrainingNameInModel)
        {
            try
            {
                return _strengthScheduleDAL.GetPerformanceTestName(dtoGetStrengthTrainingNameInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetStrengthTrainingNameInModel.Token);
                return null;
            }
        }

        #endregion 

        #region GetStrengthTrainingName Start

        public Tuple<string, IEnumerable<DtoGetStrengthTrainingNameOutModel>> GetStrengthTrainingName(DtoGetStrengthTrainingNameInModel dtoGetStrengthTrainingNameInModel)
        {
            try
            {
                return _strengthScheduleDAL.GetStrengthTrainingName(dtoGetStrengthTrainingNameInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetStrengthTrainingNameInModel.Token);
                return null;
            }
        }

        #endregion 

        #region GetStrengthWorkoutSets Start

        public Tuple<string, IEnumerable<DtoGetStrengthWorkoutSetsOutModel>> GetStrengthWorkoutSets(DtoGetStrengthWorkoutSetsInModel dtoGetStrengthWorkoutSetsInModel)
        {
            try
            {
                return _strengthScheduleDAL.GetStrengthWorkoutSets(dtoGetStrengthWorkoutSetsInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetStrengthWorkoutSetsInModel.Token);
                return null;
            }
        }

        #endregion 

        #region ManageScheduleSetReps Start

        public string ManageScheduleSetReps(DtoManageScheduleSetRepsInModel dtoManageScheduleSetRepsInModel)
        {
            try
            {
                return _strengthScheduleDAL.ManageScheduleSetReps(dtoManageScheduleSetRepsInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoManageScheduleSetRepsInModel.Token);
                return null;
            }
        }
        public string ManageScheduleSetsReps(DtoManageScheduleSetsRepsInModel dtoManageScheduleSetRepsInModel)
        {
            try
            {
                return _strengthScheduleDAL.ManageScheduleSetsReps(dtoManageScheduleSetRepsInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoManageScheduleSetRepsInModel.Token);
                return null;
            }
        }
        #endregion

        #region GetMaxDayWorkoutDetails Start

        public Tuple<string, IEnumerable<DtoGetMaxDayWorkoutDetailsOutModel>> GetMaxDayWorkoutDetails(DtoGetMaxDayWorkoutDetailsInModel dtoGetMaxDayWorkoutDetailsInModel)
        {
            try
            {
                return _strengthScheduleDAL.GetMaxDayWorkoutDetails(dtoGetMaxDayWorkoutDetailsInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetMaxDayWorkoutDetailsInModel.Token);
                return null;
            }
        }

        #endregion

        #region GetScheduledWorkoutDetails Start

        public Tuple<string, DtoGetScheduledWorkoutDetailsOutModel> GetScheduledWorkoutDetails(DtoGetScheduledWorkoutDetailsInModel dtoGetScheduledWorkoutDetailsInModel)
        {
            try
            {
                return _strengthScheduleDAL.GetScheduledWorkoutDetails(dtoGetScheduledWorkoutDetailsInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetScheduledWorkoutDetailsInModel.Token);
                return null;
            }
        }

        #endregion 

        #region GetStrengthTrainingWorkouts        
        public Tuple<string, IEnumerable<DtoGetStrengthTrainingWorkoutsOutModel>> GetStrengthTrainingWorkouts(DtoGetStrengthTrainingWorkoutsInModel dtoGetStrengthTrainingWorkoutsInModel)
        {
            try
            {
                return _strengthScheduleDAL.GetStrengthTrainingWorkouts(dtoGetStrengthTrainingWorkoutsInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetStrengthTrainingWorkoutsInModel.Token);
                return null;
            }
        }
        #endregion GetStrengthTrainingWorkouts

        #region GetStrengthGraphDetails Start

        public Tuple<string, IEnumerable<DtoGetStrengthGraphDetailsOutModel>> GetStrengthGraphDetails(DtoGetStrengthGraphDetailsInModel dtoGetStrengthGraphDetailsInModel)
        {
            try
            {
                return _strengthScheduleDAL.GetStrengthGraphDetails(dtoGetStrengthGraphDetailsInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetStrengthGraphDetailsInModel.Token);
                return null;
            }
        }

        #endregion

    }
}
