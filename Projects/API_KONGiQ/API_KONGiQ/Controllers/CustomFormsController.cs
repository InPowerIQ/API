/*=======================================================================================================================================================================================================
-------------------------------------------------------------------API Objects---------------------------------------------------------------------------------------------------------------------------
Controller                                                   IBAL                         	            BAL		 			                        DAL		 			                     Model                   
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
CustomFormsController.cs                                    ICustomFormsBAL.cs                     CustomFormsBAL .cs   		                    CustomFormsDAL.cs		             CustomFormsModel.cs  
                           
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			    When                                What 
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Ruba P                       	        13-Feb-2025             		    Initial
                    
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using BAL_KONGiQ.Services;
using DAL_KONGiQ.Helpers;
using DAL_KONGiQ.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_KONGiQ.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CustomFormsController : Controller
    {
        private readonly ICustomFormsBAL _CustomFormsBAL;
        public CustomFormsController(ICustomFormsBAL customFormsBAL)
        {
            _CustomFormsBAL = customFormsBAL;
        }

        [HttpPost("GetCustomForms")]
        public IActionResult GetCustomForms([FromBody] DtoGetCustFormsInModel dtoGetCustFormsInModel)
        {
            try
            {
                var getCustFormsResponse = _CustomFormsBAL.GetCustomForms(dtoGetCustFormsInModel);
                if (getCustFormsResponse != null)
                {
                    if (getCustFormsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getCustFormsResponse.Item2);
                        return Ok(getCustFormsResponse.Item2);
                    }
                    else if (getCustFormsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getCustFormsResponse.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetCustFormsInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPost("GetCustFormDetails")]
        public IActionResult GetCustFormDetails([FromBody] DtoGetCustomFormInModel getCustomFormInModel)
        {
            try
            {
                var getCustomForm = _CustomFormsBAL.GetCustFormDetails(getCustomFormInModel);
                if (getCustomForm != null)
                {
                    if (getCustomForm.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getCustomForm.Item2);
                        return Ok(getCustomForm.Item2);
                    }
                    else if (getCustomForm.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getCustomForm.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, getCustomFormInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPost("GetAutoSaveUpdateAnswer")]
        public IActionResult GetAutoSaveUpdateAnswer([FromBody] DtoSaveAutoCFInModel saveCustomFormsInModel)
        {
            try
            {
                var getCustomFormsResponse = _CustomFormsBAL.GetAutoSaveUpdateAnswer(saveCustomFormsInModel);
                if (getCustomFormsResponse != null)
                {
                    if (getCustomFormsResponse.Item1 == "SUCCESS")
                    {
                        if (getCustomFormsResponse.Item2 != null)
                        {
                            TryValidateModel(getCustomFormsResponse.Item2);
                        }
                        return Ok(getCustomFormsResponse);                                                 // returns 200
                    }
                    else if (getCustomFormsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getCustomFormsResponse.Item1);   // returns 500 
                }
                return StatusCode(StatusCodes.Status500InternalServerError);                                    // returns 500 
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, saveCustomFormsInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPost("CustomFormSubmit")]
        public IActionResult CustomFormSubmit([FromBody] DtoCustomFormSubmitInModel dtoCustomFormSubmitInModel)
        {
            try
            {
                var customFormSubmitResponse = _CustomFormsBAL.CustomFormSubmit(dtoCustomFormSubmitInModel);
                if (customFormSubmitResponse != null)
                {

                    if (customFormSubmitResponse.Item1 == "SUCCESS")
                    {
                        if (customFormSubmitResponse.Item2 != "")
                        {
                            return Ok(customFormSubmitResponse.Item2);
                        }

                        return Ok(customFormSubmitResponse.Item1); // returns 200
                    }
                    else if (customFormSubmitResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();  // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, customFormSubmitResponse.Item1);    // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError); // returns 500
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoCustomFormSubmitInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        [HttpPost("GetCFErrorList")]
        public IActionResult GetCFErrorList([FromBody] DtoGetCFErrorListInModel dtoGetCFErrorListInModel)
        {
            try
            {
                var getCFErrorListResponse = _CustomFormsBAL.GetCFErrorList(dtoGetCFErrorListInModel);
                if (getCFErrorListResponse != null)
                {
                    if (getCFErrorListResponse.Item1 == "SUCCESS")
                    {
                        if (getCFErrorListResponse.Item2 != null)
                        {
                            TryValidateModel(getCFErrorListResponse.Item2);
                        }
                        return Ok(getCFErrorListResponse);                                                 // returns 200
                    }
                    else if (getCFErrorListResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getCFErrorListResponse.Item1);   // returns 500 
                }
                return StatusCode(StatusCodes.Status500InternalServerError);                                    // returns 500 
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetCFErrorListInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }       
    }
}
