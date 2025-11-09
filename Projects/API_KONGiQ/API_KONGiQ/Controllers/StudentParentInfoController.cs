/*=================================================================================================================================================================================================================
-------------------------------------------------------------------API Objects-------------------------------------------------------------------------------------------------------------------------------------
Controller                                                   IBAL                         	            BAL		 			                        DAL		 			                     Model                   
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
StudentParentInfoController.cs                               IStudentParentInfoBAL.cs                StudentParentInfoBAL.cs                        StudentParentInfoDAL.cs              StudentParentInfoModels.cs     
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			    When                                What 
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Yoseph Asir                       	    24-Feb-2025             		    Initial                    
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/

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
    public class StudentParentInfoController : ControllerBase
    {
        private readonly IStudentParentInfoBAL _studentParentInfoBAL;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IConfiguration _configuration;

        public StudentParentInfoController(IStudentParentInfoBAL studentParentInfoBAL, IHttpContextAccessor httpContextAccessor, IConfiguration configuration)
        {
            _studentParentInfoBAL = studentParentInfoBAL;
            _configuration = configuration;
            _httpContextAccessor = httpContextAccessor;
        }

        #region GetMyTrustedDevice Start 
        [HttpPost("GetMyTrustedDevice")]
        public IActionResult GetMyTrustedDevice([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string? deviceToken = _httpContextAccessor?.HttpContext?.Request.Headers["DeviceToken"].FirstOrDefault();
                var getMyTrustedDeviceresponse = _studentParentInfoBAL.GetMyTrustedDevice(dtoBaseInModel, deviceToken);
                if (getMyTrustedDeviceresponse != null)
                {
                    if (getMyTrustedDeviceresponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getMyTrustedDeviceresponse.Item2);
                        return Ok(getMyTrustedDeviceresponse.Item2); // returns 200
                    }
                    else if (getMyTrustedDeviceresponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();  // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getMyTrustedDeviceresponse.Item1);    // returns 500  
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        #endregion

        #region DeleteTrustedDevice Start
        [HttpPost("DeleteTrustedDevice")]
        public IActionResult DeleteTrustedDevice([FromBody] DtoDeleteTrustedDeviceInModel dtoDeleteTrustedDeviceInModel)
        {
            try
            {
                var deleteTrustedDeviceResponse = _studentParentInfoBAL.DeleteTrustedDevice(dtoDeleteTrustedDeviceInModel);
                if (deleteTrustedDeviceResponse != null)
                {
                    if (deleteTrustedDeviceResponse == "SUCCESS")
                    {
                        TryValidateModel(deleteTrustedDeviceResponse);
                        return Ok(deleteTrustedDeviceResponse);     // returns 200
                    }
                    else if (deleteTrustedDeviceResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, deleteTrustedDeviceResponse);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoDeleteTrustedDeviceInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        #endregion

        #region MngMyContactInfo
        [HttpPost("MngMyContactInfo")]
        public IActionResult MngMyContactInfo([FromBody] DtoMngMyContactInfoInModel dtoMngMyContactInfoInModel)
        {
            try
            {
                var mngMyContactInfoResponse = _studentParentInfoBAL.MngMyContactInfo(dtoMngMyContactInfoInModel);
                if (mngMyContactInfoResponse != null)
                {
                    if (mngMyContactInfoResponse.Item1 == "SUCCESS")
                    {
                        if (mngMyContactInfoResponse.Item2 != "")
                        {
                            return Ok(mngMyContactInfoResponse.Item2);
                        }

                        return Ok(mngMyContactInfoResponse.Item1); // returns 200
                    }
                    else if (mngMyContactInfoResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, mngMyContactInfoResponse.Item1); // returns 500 
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoMngMyContactInfoInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }
        #endregion

        #region ValMyTFACode
        [HttpPost("ValMyTFACode")]
        public IActionResult ValMyTFACode([FromBody] DtoValMyTFACodeInModel dtoValMyTFACodeInModel)
        {
            try
            {
                var valMyTFACodeResponse = _studentParentInfoBAL.ValMyTFACode(dtoValMyTFACodeInModel);
                if (valMyTFACodeResponse != null)
                {
                    if (valMyTFACodeResponse.Item1 == "SUCCESS")
                    {
                        if (valMyTFACodeResponse.Item2 != "")
                        {
                            return Ok(valMyTFACodeResponse.Item2);
                        }

                        return Ok(valMyTFACodeResponse.Item1); // returns 200
                    }
                    else if (valMyTFACodeResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, valMyTFACodeResponse.Item1); // returns 500  
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoValMyTFACodeInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }
        #endregion

        #region SetStudent

        [HttpPost("SetStudent")]
        public IActionResult SetStudent(DtoSetStudentInModel dtoSetStudentInModel)
        {
            try
            {
                var setStudentResponse = _studentParentInfoBAL.SetStudent(dtoSetStudentInModel);
                if (setStudentResponse != null)
                {
                    if (setStudentResponse == "SUCCESS")
                    {
                        TryValidateModel(setStudentResponse);
                        return Ok(setStudentResponse);   // returns 200
                    }
                    else if (setStudentResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();   // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, setStudentResponse);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoSetStudentInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500             
            }
        }

        #endregion

        #region  GetParentStudentGuardian
        [HttpPost("GetParentStudentGuardian")]
        public IActionResult GetParentStudentGuardian([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {

                var getParentStudentGuardianResponse = _studentParentInfoBAL.GetParentStudentGuardian(dtoBaseInModel);
                if (getParentStudentGuardianResponse != null)
                {
                    if (getParentStudentGuardianResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getParentStudentGuardianResponse.Item2);
                        return Ok(getParentStudentGuardianResponse.Item2); // returns 200
                    }
                    else if (getParentStudentGuardianResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getParentStudentGuardianResponse.Item1);   // returns 500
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

        #region SetGrpStudent

        [HttpPost("SetGrpStudent")]
        public IActionResult SetGrpStudent(DtoSetStudentInModel dtoSetStudentInModel)
        {
            try
            {
                var setGrpStudentResponse = _studentParentInfoBAL.SetGrpStudent(dtoSetStudentInModel);
                if (setGrpStudentResponse != null)
                {
                    if (setGrpStudentResponse == "SUCCESS")
                    {
                        TryValidateModel(setGrpStudentResponse);
                        return Ok(setGrpStudentResponse);   // returns 200
                    }
                    else if (setGrpStudentResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();   // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, setGrpStudentResponse);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoSetStudentInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500             
            }
        }

        #endregion
    }
}
