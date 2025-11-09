/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Usman S                                 25-Feb-2025                        Initial   
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_KONGiQ.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL_KONGiQ.Services
{
    public interface IStrengthScheduleBAL
    {
        #region GetPerformanceTestName Start

        Tuple<string, IEnumerable<DtoGetStrengthTrainingNameOutModel>> GetPerformanceTestName(DtoGetStrengthTrainingNameInModel dtoGetStrengthTrainingNameInModel);

        #endregion 

        #region GetStrengthTrainingName Start

        Tuple<string, IEnumerable<DtoGetStrengthTrainingNameOutModel>> GetStrengthTrainingName(DtoGetStrengthTrainingNameInModel dtoGetStrengthTrainingNameInModel);

        #endregion 

        #region GetStrengthWorkoutSets Start

        Tuple<string, IEnumerable<DtoGetStrengthWorkoutSetsOutModel>> GetStrengthWorkoutSets(DtoGetStrengthWorkoutSetsInModel dtoGetStrengthWorkoutSetsInModel);

        #endregion 

        #region ManageScheduleSetReps Start
        string ManageScheduleSetReps(DtoManageScheduleSetRepsInModel dtoManageScheduleSetRepsInModel);
        string ManageScheduleSetsReps(DtoManageScheduleSetsRepsInModel dtoManageScheduleSetRepsInModel);
        #endregion

        #region GetMaxDayWorkoutDetails Start

        Tuple<string, IEnumerable<DtoGetMaxDayWorkoutDetailsOutModel>> GetMaxDayWorkoutDetails(DtoGetMaxDayWorkoutDetailsInModel dtoGetMaxDayWorkoutDetailsInModel);

        #endregion

        #region GetScheduledWorkoutDetails Start
        Tuple<string, DtoGetScheduledWorkoutDetailsOutModel> GetScheduledWorkoutDetails(DtoGetScheduledWorkoutDetailsInModel dtoGetScheduledWorkoutDetailsInModel);
        #endregion

        #region GetStrengthTrainingWorkouts
        Tuple<string, IEnumerable<DtoGetStrengthTrainingWorkoutsOutModel>> GetStrengthTrainingWorkouts(DtoGetStrengthTrainingWorkoutsInModel dtoGetStrengthTrainingWorkoutsInModel);
        #endregion GetStrengthTrainingWorkouts

        #region GetStrengthGraphDetails Start

        Tuple<string, IEnumerable<DtoGetStrengthGraphDetailsOutModel>> GetStrengthGraphDetails(DtoGetStrengthGraphDetailsInModel dtoGetStrengthGraphDetailsInModel);

        #endregion
    }
}
