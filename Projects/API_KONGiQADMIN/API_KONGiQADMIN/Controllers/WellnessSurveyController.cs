/*=======================================================================================================================================================================================================
-------------------------------------------------------------------API Objects---------------------------------------------------------------------------------------------------------------------------
Controller                               IBAL                         	 BAL		 			 DAL		 			     Model                   
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
WellnessSurveyController.cs        IWellnessSurveyBAL.cs        WellnessSurveyBAL.cs      WellnessSurveyDAL.cs		  WellnessSurveyModels.cs  
                           
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			    When                                What 
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Daniel Raj P                       	  9-Apr-2025             		      Initial
                    
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/

using API_KONGiQADMIN.JWT;
using API_KONGiQADMIN.Services;
using BAL_KONGiQADMIN.Services;
using DAL_KONGiQADMIN.Helpers;
using DAL_KONGiQADMIN.Models;
using DAL_KONGiQADMIN.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API_KONGiQADMIN.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class WellnessSurveyController : ControllerBase
    {
        private readonly IWellnessSurveyBAL _wellnessSurveyBAL;
        private IHttpContextAccessor _httpContextAccessor;
        public WellnessSurveyController(IWellnessSurveyBAL wellnessSurveyBAL, IHttpContextAccessor httpContextAccessor)
        {
            _wellnessSurveyBAL = wellnessSurveyBAL;
            _httpContextAccessor = httpContextAccessor;
        }

        #region GetSurveyResponse
        [HttpPost("GetSurveyResponse")]
        public IActionResult GetSurveyResponse([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {

                var getGetSurveyResponse = _wellnessSurveyBAL.GetSurveyResponse(dtoBaseInModel);
                if (getGetSurveyResponse != null)
                {
                    if (getGetSurveyResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getGetSurveyResponse.Item2);
                        return Ok(getGetSurveyResponse.Item2); // returns 200
                    }
                    else if (getGetSurveyResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getGetSurveyResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);    // returns 500
            }
        }

        #endregion

        #region GetActiveCamp
        [HttpPost("GetActiveCamp")]
        public IActionResult GetActiveCamp([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {

                var getActiveCampResponse = _wellnessSurveyBAL.GetActiveCamp(dtoBaseInModel);
                if (getActiveCampResponse != null)
                {
                    if (getActiveCampResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getActiveCampResponse.Item2);
                        return Ok(getActiveCampResponse.Item2); // returns 200
                    }
                    else if (getActiveCampResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getActiveCampResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);    // returns 500
            }
        }

        #endregion

        #region GetSurveyStatus
        [HttpPost("GetSurveyStatus")]
        public IActionResult GetSurveyStatus([FromBody] DtoGetSurveyStatusInModel dtoGetSurveyStatusInModel)
        {
            try
            {
                var getGetSurveyStatusResponse = _wellnessSurveyBAL.GetSurveyStatus(dtoGetSurveyStatusInModel);
                if (getGetSurveyStatusResponse != null)
                {
                    if (getGetSurveyStatusResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getGetSurveyStatusResponse.Item2);
                        return Ok(getGetSurveyStatusResponse.Item2); // returns 200
                    }
                    else if (getGetSurveyStatusResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getGetSurveyStatusResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetSurveyStatusInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);    // returns 500
            }
        }

        #endregion

        #region GetSurveyResponseDetails     
        [HttpPost("GetSurveyResponseDetails")]
        public IActionResult GetSurveyResponseDetails([FromBody] DtoGetSurveyResponseDetailsInModel dtoGetSurveyResponseDetailsInModel)
        {
            try
            {
                var getGetSurveyResponseDetailsResponse = _wellnessSurveyBAL.GetSurveyResponseDetails(dtoGetSurveyResponseDetailsInModel);
                if (getGetSurveyResponseDetailsResponse != null)
                {
                    if (getGetSurveyResponseDetailsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getGetSurveyResponseDetailsResponse.Item2);
                        return Ok(getGetSurveyResponseDetailsResponse.Item2); // returns 200
                    }
                    else if (getGetSurveyResponseDetailsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getGetSurveyResponseDetailsResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetSurveyResponseDetailsInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);    // returns 500
            }
        }

        #endregion  

      

    }
}
