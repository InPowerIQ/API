/*=======================================================================================================================================================================================================
-------------------------------------------------------------------API Objects---------------------------------------------------------------------------------------------------------------------------
Controller                                                   IBAL                         	            BAL		 			                        DAL		 			                     Model                   
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
WellnessSurveyController.cs                       IWellnessSurveyBAL.cs                         WellnessSurveyBAL .cs   		              WellnessSurveyDAL.cs		            WellnessSurveyModel.cs  
                           
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			    When                                What 
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Usman S                             25-Feb-2025                        Initial
                    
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
    public class WellnessSurveyController : ControllerBase
    {
        private readonly IWellnessSurveyBAL _wellnessSurveyBAL;

        public WellnessSurveyController(IWellnessSurveyBAL wellnessSurveyBAL)
        {
            _wellnessSurveyBAL = wellnessSurveyBAL;
        }

        #region GetWellnessForms
        [HttpPost("GetWellnessForms")]
        public IActionResult GetWellnessForms([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {

                var getWellnessFormsResponse = _wellnessSurveyBAL.GetWellnessForms(dtoBaseInModel);
                if (getWellnessFormsResponse != null)
                {
                    if (getWellnessFormsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getWellnessFormsResponse.Item2);
                        return Ok(getWellnessFormsResponse.Item2); // returns 200
                    }
                    else if (getWellnessFormsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getWellnessFormsResponse.Item1);   // returns 500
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

        #region GetWellnessSurveyForm
        [HttpPost("GetWellnessSurveyForm")]
        public IActionResult GetWellnessSurveyForm([FromBody] DtoGetWellnessSurveyFormInModel dtoGetWellnessSurveyFormInModel)
        {
            try
            {

                var getWellnessSurveyFormResponse = _wellnessSurveyBAL.GetWellnessSurveyForm(dtoGetWellnessSurveyFormInModel);
                if (getWellnessSurveyFormResponse != null)
                {
                    if (getWellnessSurveyFormResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getWellnessSurveyFormResponse.Item2);
                        return Ok(getWellnessSurveyFormResponse.Item2); // returns 200
                    }
                    else if (getWellnessSurveyFormResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getWellnessSurveyFormResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetWellnessSurveyFormInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);    // returns 500
            }
        }

        #endregion

        #region GetWellnessErrorList
        [HttpPost("GetWellnessErrorList")]
        public IActionResult GetWellnessErrorList([FromBody] DtoGetWellnessErrorListInModel dtoGetWellnessErrorListInModel)
        {
            try
            {

                var getWellnessErrorListResponse = _wellnessSurveyBAL.GetWellnessErrorList(dtoGetWellnessErrorListInModel);
                if (getWellnessErrorListResponse != null)
                {
                    if (getWellnessErrorListResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getWellnessErrorListResponse.Item2);
                        return Ok(getWellnessErrorListResponse.Item2); // returns 200
                    }
                    else if (getWellnessErrorListResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getWellnessErrorListResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetWellnessErrorListInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);    // returns 500
            }
        }

        #endregion

        #region ManageWellnessSurvey
        [HttpPost("ManageWellnessSurvey")]
        public IActionResult ManageWellnessSurvey([FromBody] DtoManageWellnessSurveyInModel dtoManageWellnessSurveyInModel)
        {
            try
            {

                var manageWellnessSurveyResponse = _wellnessSurveyBAL.ManageWellnessSurvey(dtoManageWellnessSurveyInModel);
                if (manageWellnessSurveyResponse != null)
                {
                    if (manageWellnessSurveyResponse.Item1 == "SUCCESS")
                    {

                        if (!string.IsNullOrEmpty(manageWellnessSurveyResponse.Item2))
                        {
                            TryValidateModel(manageWellnessSurveyResponse.Item3);
                            return Ok(new
                            {
                                Message = manageWellnessSurveyResponse.Item2,
                                Data = manageWellnessSurveyResponse.Item3
                            });
                        }
                        else if (manageWellnessSurveyResponse.Item3 != null)
                        {
                            TryValidateModel(manageWellnessSurveyResponse.Item3);
                            return Ok(manageWellnessSurveyResponse.Item3);
                        }
                    }
                    else if (manageWellnessSurveyResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();   // returns 401
                    }

                    return StatusCode(StatusCodes.Status500InternalServerError, manageWellnessSurveyResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoManageWellnessSurveyInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);    // returns 500
            }
        }

        #endregion
    }
}
