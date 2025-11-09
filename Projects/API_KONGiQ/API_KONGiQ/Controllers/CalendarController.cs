/*=======================================================================================================================================================================================================
-------------------------------------------------------------------API Objects---------------------------------------------------------------------------------------------------------------------------
Controller                                                   IBAL                         	            BAL		 			                        DAL		 			                     Model                   
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
CalendarController.cs                                   ICalendarBAL.cs                              CalendarBAL .cs   		                        CalendarDAL.cs		                CalendarModel.cs  
                           
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			    When                                What 
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Usman S                             26-Feb-2025                        Initial
                    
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
    public class CalendarController : ControllerBase
    {
        private readonly ICalendarBAL _callendarBAL;
        private readonly IConfiguration _configuration;

        public CalendarController(ICalendarBAL callendarBAL,IConfiguration configuration)
        {
            _callendarBAL = callendarBAL;
            _configuration = configuration;
        }

        #region GetCalendar
        [HttpPost("GetCalendar")]
        public IActionResult GetCalendar([FromBody] DtoGetCalendarInModel dtoGetCalendarInModel)
        {
            try
            {
                string? strengthColorCode = _configuration["StrengthColorCode"];
                string? performanceColorCode = _configuration["PerformaceColorCode"];
                string? nutritionColorCode = _configuration["NutritionColorCode"];
                string? academicColorCode = _configuration["AcademicColorCode"];
                var getCalendarResponse = _callendarBAL.GetCalendar(dtoGetCalendarInModel, strengthColorCode, performanceColorCode, nutritionColorCode, academicColorCode);
                if (getCalendarResponse != null)
                {
                    if (getCalendarResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getCalendarResponse.Item2);
                        return Ok(getCalendarResponse.Item2); // returns 200
                    }
                    else if (getCalendarResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getCalendarResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetCalendarInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);    // returns 500
            }
        }

        #endregion

        #region GetCalendarScheduleAppointments
        [HttpPost("GetCalendarScheduleAppointments")]
        public IActionResult GetCalendarScheduleAppointments([FromBody] DtoGetCalendarScheduleAppointmentsInModel dtoGetCalendarScheduleAppointmentsInModel)
        {
            try
            {
                string? strengthColorCode = _configuration["StrengthColorCode"];
                string? performanceColorCode = _configuration["PerformaceColorCode"];
                string? nutritionColorCode = _configuration["NutritionColorCode"];
                string? academicColorCode = _configuration["AcademicColorCode"];
                var getCalendarScheduleAppointmentsResponse = _callendarBAL.GetCalendarScheduleAppointments(dtoGetCalendarScheduleAppointmentsInModel, strengthColorCode, performanceColorCode, nutritionColorCode, academicColorCode);
                if (getCalendarScheduleAppointmentsResponse != null)
                {
                    if (getCalendarScheduleAppointmentsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getCalendarScheduleAppointmentsResponse.Item2);
                        return Ok(getCalendarScheduleAppointmentsResponse.Item2); // returns 200
                    }
                    else if (getCalendarScheduleAppointmentsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getCalendarScheduleAppointmentsResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetCalendarScheduleAppointmentsInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);    // returns 500
            }
        }

        #endregion

        #region GetEventParticipants
        [HttpPost("GetEventParticipants")]
        public IActionResult GetEventParticipants([FromBody] DtoGetEventParticipantsInModel dtoGetEventParticipantsInModel)
        {
            try
            {
                var getEventParticipantsResponse = _callendarBAL.GetEventParticipants(dtoGetEventParticipantsInModel);
                if (getEventParticipantsResponse != null)
                {
                    if (getEventParticipantsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getEventParticipantsResponse.Item2);
                        return Ok(getEventParticipantsResponse.Item2); // returns 200
                    }
                    else if (getEventParticipantsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getEventParticipantsResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetEventParticipantsInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);    // returns 500
            }
        }
        #endregion

        #region GetParentCalendar
        [HttpPost("GetParentCalendar")]
        public IActionResult GetParentCalendar([FromBody] DtoGetParentCalendarInModel dtoGetParentCalendarInModel)
        {
            try
            {
                var getParentCalendarResponse = _callendarBAL.GetParentCalendar(dtoGetParentCalendarInModel);
                if (getParentCalendarResponse != null)
                {
                    if (getParentCalendarResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getParentCalendarResponse.Item2);
                        return Ok(getParentCalendarResponse.Item2); // returns 200
                    }
                    else if (getParentCalendarResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getParentCalendarResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetParentCalendarInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);    // returns 500
            }
        }
        #endregion

        #region GetParentCalendarAppointments
        [HttpPost("GetParentCalendarAppointments")]
        public IActionResult GetParentCalendarAppointments([FromBody] DtoGetParentCalendarAppointmentsInModel dtoGetParentCalendarAppointmentsInModel)
        {
            try
            {
                var getParentCalendarAppointmentsResponse = _callendarBAL.GetParentCalendarAppointments(dtoGetParentCalendarAppointmentsInModel);
                if (getParentCalendarAppointmentsResponse != null)
                {
                    if (getParentCalendarAppointmentsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getParentCalendarAppointmentsResponse.Item2);
                        return Ok(getParentCalendarAppointmentsResponse.Item2); // returns 200
                    }
                    else if (getParentCalendarAppointmentsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getParentCalendarAppointmentsResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetParentCalendarAppointmentsInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);    // returns 500
            }
        }
        #endregion

        #region GetTeamEventDetails Start
        [HttpPost("GetTeamEventDetails")]

        public IActionResult GetTeamEventDetails([FromBody] DtoGetTeamEventDetailsInModel dtoGetTeamEventDetailsInModel)
        {
            try
            {
                var getTeamEventGetailsResponse = _callendarBAL.GetTeamEventDetails(dtoGetTeamEventDetailsInModel);
                if (getTeamEventGetailsResponse != null)
                {
                    if (getTeamEventGetailsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getTeamEventGetailsResponse.Item2);
                        return Ok(getTeamEventGetailsResponse.Item2);
                    }
                    else if (getTeamEventGetailsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getTeamEventGetailsResponse.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetTeamEventDetailsInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        #endregion
    }
}
