/*=======================================================================================================================================================================================================
-------------------------------------------------------------------API Objects---------------------------------------------------------------------------------------------------------------------------
Controller                                                   IBAL                         	            BAL		 			                        DAL		 			                     Model                   
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
StrengthScheduleController.cs                       IStrengthScheduleBAL.cs                         StrengthScheduleBAL .cs   		                        StrengthScheduleDAL.cs		            StrengthScheduleModel.cs  
                           
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			    When                                What 
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Usman S                             25-Feb-2025                        Initial
Ruba P                              10-Mar-2025                        Added new method GetStrengthTrainingWorkouts 
                    
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/

using BAL_KONGiQ.Services;
using DAL_KONGiQ.Helpers;
using DAL_KONGiQ.Models;
using DAL_KONGiQ.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_KONGiQ.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class StrengthScheduleController : ControllerBase
    {
        private readonly IStrengthScheduleBAL _strengthScheduleBAL;

        public StrengthScheduleController(IStrengthScheduleBAL strengthScheduleBAL)
        {
            _strengthScheduleBAL = strengthScheduleBAL;
        }

        #region GetPerformanceTestName
        [HttpPost("GetPerformanceTestName")]
        public IActionResult GetPerformanceTestName([FromBody] DtoGetStrengthTrainingNameInModel dtoGetStrengthTrainingNameInModel)
        {
            try
            {

                var getPerformanceTestNameResponse = _strengthScheduleBAL.GetPerformanceTestName(dtoGetStrengthTrainingNameInModel);
                if (getPerformanceTestNameResponse != null)
                {
                    if (getPerformanceTestNameResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getPerformanceTestNameResponse.Item2);
                        return Ok(getPerformanceTestNameResponse.Item2); // returns 200
                    }
                    else if (getPerformanceTestNameResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getPerformanceTestNameResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetStrengthTrainingNameInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);    // returns 500
            }
        }

        #endregion

        #region GetStrengthTrainingName
        [HttpPost("GetStrengthTrainingName")]
        public IActionResult GetStrengthTrainingName([FromBody] DtoGetStrengthTrainingNameInModel dtoGetStrengthTrainingNameInModel)
        {
            try
            {

                var getStrengthTrainingNameResponse = _strengthScheduleBAL.GetStrengthTrainingName(dtoGetStrengthTrainingNameInModel);
                if (getStrengthTrainingNameResponse != null)
                {
                    if (getStrengthTrainingNameResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getStrengthTrainingNameResponse.Item2);
                        return Ok(getStrengthTrainingNameResponse.Item2); // returns 200
                    }
                    else if (getStrengthTrainingNameResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getStrengthTrainingNameResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetStrengthTrainingNameInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);    // returns 500
            }
        }
        #endregion

        #region GetStrengthWorkoutSets
        [HttpPost("GetStrengthWorkoutSets")]
        public IActionResult GetStrengthWorkoutSets([FromBody] DtoGetStrengthWorkoutSetsInModel dtoGetStrengthWorkoutSetsInModel)
        {
            try
            {

                var getStrengthWorkoutSetsResponse = _strengthScheduleBAL.GetStrengthWorkoutSets(dtoGetStrengthWorkoutSetsInModel);
                if (getStrengthWorkoutSetsResponse != null)
                {
                    if (getStrengthWorkoutSetsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getStrengthWorkoutSetsResponse.Item2);
                        return Ok(getStrengthWorkoutSetsResponse.Item2); // returns 200
                    }
                    else if (getStrengthWorkoutSetsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getStrengthWorkoutSetsResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetStrengthWorkoutSetsInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);    // returns 500
            }
        }

        #endregion

        #region ManageScheduleSetReps
        [HttpPost("ManageScheduleSetReps")]
        public IActionResult ManageScheduleSetReps([FromBody] DtoManageScheduleSetRepsInModel dtoManageScheduleSetRepsInModel)
        {
            try
            {

                var manageScheduleSetRepsResponse = _strengthScheduleBAL.ManageScheduleSetReps(dtoManageScheduleSetRepsInModel);
                if (manageScheduleSetRepsResponse != null)
                {
                    if (manageScheduleSetRepsResponse == "SUCCESS")
                    {
                        return Ok(manageScheduleSetRepsResponse); // returns 200
                    }
                    else if (manageScheduleSetRepsResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();  // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, manageScheduleSetRepsResponse);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError); // returns 500
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoManageScheduleSetRepsInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);    // returns 500
            }
        }

        [HttpPost("ManageScheduleSetsReps")]
        public IActionResult ManageScheduleSetsReps([FromBody] DtoManageScheduleSetsRepsInModel dtoManageScheduleSetRepsInModel)
        {
            try
            {

                var manageScheduleSetRepsResponse = _strengthScheduleBAL.ManageScheduleSetsReps(dtoManageScheduleSetRepsInModel);
                if (manageScheduleSetRepsResponse != null)
                {
                    if (manageScheduleSetRepsResponse == "SUCCESS")
                    {
                        return Ok(manageScheduleSetRepsResponse); // returns 200
                    }
                    else if (manageScheduleSetRepsResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();  // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, manageScheduleSetRepsResponse);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError); // returns 500
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoManageScheduleSetRepsInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);    // returns 500
            }
        }
        #endregion

        #region GetMaxDayWorkoutDetails
        [HttpPost("GetMaxDayWorkoutDetails")]
        public IActionResult GetMaxDayWorkoutDetails([FromBody] DtoGetMaxDayWorkoutDetailsInModel dtoGetMaxDayWorkoutDetailsInModel)
        {
            try
            {

                var getMaxDayWorkoutDetailsResponse = _strengthScheduleBAL.GetMaxDayWorkoutDetails(dtoGetMaxDayWorkoutDetailsInModel);
                if (getMaxDayWorkoutDetailsResponse != null)
                {
                    if (getMaxDayWorkoutDetailsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getMaxDayWorkoutDetailsResponse.Item2);
                        return Ok(getMaxDayWorkoutDetailsResponse.Item2); // returns 200
                    }
                    else if (getMaxDayWorkoutDetailsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getMaxDayWorkoutDetailsResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetMaxDayWorkoutDetailsInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);    // returns 500
            }
        }

        #endregion

        #region GetScheduledWorkoutDetails
        [HttpPost("GetScheduledWorkoutDetails")]
        public IActionResult GetScheduledWorkoutDetails([FromBody] DtoGetScheduledWorkoutDetailsInModel dtoGetScheduledWorkoutDetailsInModel)
        {
            try
            {

                var getScheduledWorkoutDetailsResponse = _strengthScheduleBAL.GetScheduledWorkoutDetails(dtoGetScheduledWorkoutDetailsInModel);
                if (getScheduledWorkoutDetailsResponse != null)
                {
                    if (getScheduledWorkoutDetailsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getScheduledWorkoutDetailsResponse.Item2);
                        return Ok(getScheduledWorkoutDetailsResponse.Item2); // returns 200
                    }
                    else if (getScheduledWorkoutDetailsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getScheduledWorkoutDetailsResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetScheduledWorkoutDetailsInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);    // returns 500
            }
        }

        #endregion

        #region GetStrengthTrainingWorkouts
        [HttpPost("GetStrengthTrainingWorkouts")]
        public IActionResult GetStrengthTrainingWorkouts([FromBody] DtoGetStrengthTrainingWorkoutsInModel dtoGetStrengthTrainingWorkoutsInModel)
        {
            try
            {

                var getStrengthTrainingWorkoutsResponse = _strengthScheduleBAL.GetStrengthTrainingWorkouts(dtoGetStrengthTrainingWorkoutsInModel);
                if (getStrengthTrainingWorkoutsResponse != null)
                {
                    if (getStrengthTrainingWorkoutsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getStrengthTrainingWorkoutsResponse.Item2);
                        return Ok(getStrengthTrainingWorkoutsResponse.Item2); // returns 200
                    }
                    else if (getStrengthTrainingWorkoutsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getStrengthTrainingWorkoutsResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetStrengthTrainingWorkoutsInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);    // returns 500
            }
        }
        #endregion GetStrengthTrainingWorkouts

        #region GetStrengthGraphDetails
        [HttpPost("GetStrengthGraphDetails")]
        public IActionResult GetStrengthGraphDetails([FromBody] DtoGetStrengthGraphDetailsInModel dtoGetStrengthGraphDetailsInModel)
        {
            try
            {

                var getStrengthGraphDetailsResponse = _strengthScheduleBAL.GetStrengthGraphDetails(dtoGetStrengthGraphDetailsInModel);
                if (getStrengthGraphDetailsResponse != null)
                {
                    if (getStrengthGraphDetailsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getStrengthGraphDetailsResponse.Item2);
                        return Ok(getStrengthGraphDetailsResponse.Item2); // returns 200
                    }
                    else if (getStrengthGraphDetailsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getStrengthGraphDetailsResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetStrengthGraphDetailsInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);    // returns 500
            }
        }

        #endregion

    }
}
