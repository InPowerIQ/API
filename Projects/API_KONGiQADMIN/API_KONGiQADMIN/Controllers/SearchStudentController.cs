/*==========================================================================================================================================================
---------------------------------------API Objects----------------------------------------------------------------------------------------------------------
Controller                             IBAL                           BAL		                  DAL		 			        Model                   
------------------------------------------------------------------------------------------------------------------------------------------------------------
PVSearchStudentController.cs           IPVSearchStudentBAL.cs         PVSearchStudentBAL.cs   	  PVSearchStudentDAL.cs		    PVSearchStudentModels.cs 
                           
------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			    When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------------
Usman S                                 09-Apr-2025                     Initial                  
----------------------------------------------------------------------------------------------------------------------------------------------------------*/

using BAL_KONGiQADMIN.Services;
using DAL_KONGiQADMIN.Helpers;
using DAL_KONGiQADMIN.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace API_KONGiQADMIN.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class SearchStudentController : ControllerBase
    {
        private readonly ISearchStudentBAL _searchStudentBAL;

        public SearchStudentController(ISearchStudentBAL iPVSearchStudentBAL)
        {
            _searchStudentBAL = iPVSearchStudentBAL;
        }

        [HttpPost("GetSearchStudent")]
        public IActionResult GetSearchStudent([FromBody] DtoSearchStudentInModel dtoSelectStudentInModel)
        {
            try
            {
                var getSearchStudentResponse = _searchStudentBAL.GetSearchStudent(dtoSelectStudentInModel);
                if (getSearchStudentResponse != null)
                {
                    if (getSearchStudentResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getSearchStudentResponse.Item2);
                        return Ok(getSearchStudentResponse.Item2);
                    }// returns 200
                    else if (getSearchStudentResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getSearchStudentResponse.Item1);
                }
                return BadRequest(); // returns 400
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoSelectStudentInModel.Token);
                return null;
            }
        }
    }
}
