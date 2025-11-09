/*=======================================================================================================================================================================================================
-------------------------------------------------------------------API Objects---------------------------------------------------------------------------------------------------------------------------
Controller                                                   IBAL                         	            BAL		 			              DAL		 			             Model                   
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
EmergencyContactsController.cs                               IEmergencyContactsBAL.cs                  EmergencyContactsBAL.cs   		  EmergencyContactsDAL.cs		     EmergencyContactsModel.cs  
                           
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			    When                                What 
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Ruba P                       	        17-Feb-2025             		    Initial
                    
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BAL_KONGiQ.Services;
using DAL_KONGiQ.Helpers;
using DAL_KONGiQ.Models;

namespace API_KONGiQ.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class EmergencyContactsController : Controller
    {
        private readonly IEmergencyContactsBAL _EmergencyContactsBAL;
        public EmergencyContactsController(IEmergencyContactsBAL emergencyContactsBAL)
        {
            _EmergencyContactsBAL = emergencyContactsBAL;
        }
        #region GetEmergencyInfo Start
        [HttpPost("GetEmergencyInfo")]
        public IActionResult GetEmergencyInfo([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var getEmergencyInfoResponse = _EmergencyContactsBAL.GetEmergencyInfo(dtoBaseInModel);
                if (getEmergencyInfoResponse != null)
                {
                    if (getEmergencyInfoResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getEmergencyInfoResponse.Item2);
                        return Ok(getEmergencyInfoResponse.Item2);
                    }
                    else if (getEmergencyInfoResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getEmergencyInfoResponse.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
        #endregion GetEmergencyInfo
        #region MngEmergencyInfo Start
        [HttpPost("MngEmergencyInfo")]
        public IActionResult MngEmergencyInfo([FromBody] DtoMngEmergencyInfoInModel dtoMngEmergencyInfoInModel)
        {
            try
            {
                var mngEmergencyInfoResponse = _EmergencyContactsBAL.MngEmergencyInfo(dtoMngEmergencyInfoInModel);
                if (mngEmergencyInfoResponse != null)
                {
                    if (mngEmergencyInfoResponse == "SUCCESS")
                    {
                        return Ok(mngEmergencyInfoResponse);
                    }
                    else if (mngEmergencyInfoResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, mngEmergencyInfoResponse);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoMngEmergencyInfoInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
        #endregion MngEmergencyInfo
    }
}
