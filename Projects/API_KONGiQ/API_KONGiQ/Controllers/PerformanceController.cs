/*=======================================================================================================================================================================================================
-------------------------------------------------------------------API Objects---------------------------------------------------------------------------------------------------------------------------
Controller                                                   IBAL                         	            BAL		 			                        DAL		 			                 Model                   
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
PerformanceController.cs                               IPerformanceBAL.cs                         PerformanceBAL.cs   		                  PerformanceDAL.cs		               PerformanceModel.cs  
                           
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			    When                                What 
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Rishi Priya V                         06-Mar-2025                          Initial
                    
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
    public class PerformanceController : ControllerBase
    {
        private readonly IPerformanceBAL _performanceBAL;

        public PerformanceController(IPerformanceBAL PerformanceBAL)
        {
            _performanceBAL = PerformanceBAL;
        }

        #region GetPerformanceDetails
        [HttpPost("GetPerformanceDetails")]
        public IActionResult GetPerformanceDetails([FromBody] DtoGetPerformanceDetailsInModel dtoGetPerformanceDetailsInModel)
        {
            try
            {

                var getPerformanceDetailsResponse = _performanceBAL.GetPerformanceDetails(dtoGetPerformanceDetailsInModel);
                if (getPerformanceDetailsResponse != null)
                {
                    if (getPerformanceDetailsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getPerformanceDetailsResponse.Item2);
                        return Ok(getPerformanceDetailsResponse.Item2); // returns 200
                    }
                    else if (getPerformanceDetailsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getPerformanceDetailsResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetPerformanceDetailsInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);    // returns 500
            }
        }

        #endregion

        #region GetScheduledPerformanceDetails
        [HttpPost("GetScheduledPerformanceDetails")]
        public IActionResult GetScheduledPerformanceDetails([FromBody] DtoGetScheduledPerformanceDetailsInModel dtoGetScheduledPerformanceDetailsInModel)
        {
            try
            {
                var getScheduledPerformanceDetailsResponse = _performanceBAL.GetScheduledPerformanceDetails(dtoGetScheduledPerformanceDetailsInModel);
                if (getScheduledPerformanceDetailsResponse != null)
                {
                    if (getScheduledPerformanceDetailsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getScheduledPerformanceDetailsResponse.Item2);
                        return Ok(getScheduledPerformanceDetailsResponse.Item2); // returns 200
                    }
                    else if (getScheduledPerformanceDetailsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getScheduledPerformanceDetailsResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetScheduledPerformanceDetailsInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);    // returns 500
            }
        }

        #endregion

        #region GetPerformanceAttemptsDetails

        [HttpPost("GetPerformanceAttemptsDetails")]
        public IActionResult GetPerformanceAttemptsDetails([FromBody] DtoGetPerformanceAttemptsDetailsInModel dtoGetPerformanceAttemptsDetailsInModel)
        {
            try
            {
                var getPerfAttemptsDetailsResponse = _performanceBAL.GetPerformanceAttemptsDetails(dtoGetPerformanceAttemptsDetailsInModel);
                if (getPerfAttemptsDetailsResponse != null)
                {
                    if (getPerfAttemptsDetailsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getPerfAttemptsDetailsResponse.Item2);
                        return Ok(getPerfAttemptsDetailsResponse.Item2); // returns 200
                    }
                    else if (getPerfAttemptsDetailsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getPerfAttemptsDetailsResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetPerformanceAttemptsDetailsInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);    // returns 500
            }
        }

        [HttpPost("GetPerformanceGraphDetails")]
        public IActionResult GetPerformanceGraphDetails([FromBody] DtoGetPerformanceGraphDetailsInModel dtoGetPerformanceGraphDetailsInModel)
        {
            try
            {
                var getPerformanceGraphDetailsResponse = _performanceBAL.GetPerformanceGraphDetails(dtoGetPerformanceGraphDetailsInModel);
                if (getPerformanceGraphDetailsResponse != null)
                {
                    if (getPerformanceGraphDetailsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getPerformanceGraphDetailsResponse.Item2);
                        return Ok(getPerformanceGraphDetailsResponse.Item2); // returns 200
                    }
                    else if (getPerformanceGraphDetailsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getPerformanceGraphDetailsResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetPerformanceGraphDetailsInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);    // returns 500
            }
        }

        #endregion
    }
}
