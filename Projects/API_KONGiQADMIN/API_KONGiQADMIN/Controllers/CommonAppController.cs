/*------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Usman S                         09-Apr-2025              		    Initial 
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using BAL_KONGiQADMIN.Services;
using DAL_KONGiQADMIN.Helpers;
using DAL_KONGiQADMIN.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API_KONGiQADMIN.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CommonAppController : ControllerBase
    {
        private readonly ICommonAppBAL _commonAppBAL;
        public CommonAppController(ICommonAppBAL commonAppBAL)
        {
            _commonAppBAL = commonAppBAL;
        }

        [HttpPost("GetGroups")]
        public IActionResult GetGroups([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var getMyGroupsResponse = _commonAppBAL.GetGroups(dtoBaseInModel);
                if (getMyGroupsResponse != null)
                {
                    if (getMyGroupsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getMyGroupsResponse.Item2);
                        return Ok(getMyGroupsResponse.Item2);   // returns 200
                    }
                    else if (getMyGroupsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();   // returns 401  
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getMyGroupsResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
        }

        [HttpPost("GetGroupLogo")]
        public IActionResult GetGroupLogo([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var getGroupLogoResponse = _commonAppBAL.GetGroupLogo(dtoBaseInModel);
                if (getGroupLogoResponse != null)
                {
                    TryValidateModel(getGroupLogoResponse);
                    return Ok(getGroupLogoResponse);   // returns 200
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
        }

        [HttpPost("SetGroup")]
        public IActionResult SetGroup(DtoSetGroupInModel dtoSetGroupInModel)
        {
            try
            {
                var setMyGroupResponse = _commonAppBAL.SetGroup(dtoSetGroupInModel);
                if (setMyGroupResponse != null)
                {
                    if (setMyGroupResponse == "SUCCESS")
                    {
                        TryValidateModel(setMyGroupResponse);
                        return Ok(setMyGroupResponse);   // returns 200
                    }
                    else if (setMyGroupResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();   // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, setMyGroupResponse);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoSetGroupInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500             
            }
        }

        [HttpPost("GetSessionValue")]
        public IActionResult GetSessionValue(DtoGetSessionValueInModel dtoGetSessionValueInModel)
        {
            try
            {
                var getSessionValueResponse = _commonAppBAL.GetSessionValue(dtoGetSessionValueInModel);
                if (getSessionValueResponse != null)
                {
                    if (getSessionValueResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getSessionValueResponse.Item2);
                        return Ok(getSessionValueResponse.Item2);   // returns 200
                    }
                    else if (getSessionValueResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();   // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getSessionValueResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetSessionValueInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500             
            }
        }

        [HttpPost("GetSessionValueForEncrypt")]
        public IActionResult GetSessionValueForEncrypt(DtoGetSessionValueInModel dtoGetSessionValueInModel)
        {
            try
            {
                var getSessionValueResponse = _commonAppBAL.GetSessionValueForEncrypt(dtoGetSessionValueInModel);
                if (getSessionValueResponse != null)
                {
                    if (getSessionValueResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getSessionValueResponse.Item2);
                        return Ok(getSessionValueResponse.Item2);   // returns 200
                    }
                    else if (getSessionValueResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();   // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getSessionValueResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetSessionValueInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500             
            }
        }

        [HttpPost("SetSessionValue")]
        public IActionResult SetSessionValue(DtoSetSessionValueInModel dtoSetSessionValueInModel)
        {
            try
            {
                var setSessionValueResponse = _commonAppBAL.SetSessionValue(dtoSetSessionValueInModel);
                if (setSessionValueResponse != null)
                {
                    if (setSessionValueResponse == "SUCCESS")
                    {
                        TryValidateModel(setSessionValueResponse);
                        return Ok(setSessionValueResponse);   // returns 200
                    }
                    else if (setSessionValueResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();   // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, setSessionValueResponse);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoSetSessionValueInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500             
            }
        }

        [HttpPost("SetSessionValueForDecrypt")]
        public IActionResult SetSessionValueForDecrypt(DtoSetSessionValueInModel dtoSetSessionValueInModel)
        {
            try
            {
                var setSessionValueForDecryptResponse = _commonAppBAL.SetSessionValueForDecrypt(dtoSetSessionValueInModel);
                if (setSessionValueForDecryptResponse != null)
                {
                    if (setSessionValueForDecryptResponse == "SUCCESS")
                    {
                        TryValidateModel(setSessionValueForDecryptResponse);
                        return Ok(setSessionValueForDecryptResponse);   // returns 200
                    }
                    else if (setSessionValueForDecryptResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();   // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, setSessionValueForDecryptResponse);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoSetSessionValueInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500             
            }
        }

        [HttpPost("GetSports")]
        public IActionResult GetSports([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var getSportsResponse = _commonAppBAL.GetSports(dtoBaseInModel);
                if (getSportsResponse != null)
                {
                    if (getSportsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getSportsResponse.Item2);
                        return Ok(getSportsResponse.Item2); // returns 200
                    }
                    else if (getSportsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();   // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getSportsResponse.Item1);     // returns 500  
                }
                return StatusCode(StatusCodes.Status500InternalServerError); // returns 500 
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        [HttpPost("GetStuClass")]
        public IActionResult GetStuClass([FromBody] DtoGetStuClassInModel dtoGetStuClassInModel)
        {
            try
            {
                var getStuClassResponse = _commonAppBAL.GetStuClass(dtoGetStuClassInModel);
                if (getStuClassResponse != null)
                {
                    if (getStuClassResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getStuClassResponse.Item2);
                        return Ok(getStuClassResponse.Item2); // returns 200
                    }
                    else if (getStuClassResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getStuClassResponse.Item1);     // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);        // returns 500
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetStuClassInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        [HttpPost("SetSessionValueList")]
        public IActionResult SetSessionValueList(DtoSetSessionValueListInModel dtoSetSessionValueInModel)
        {
            try
            {
                var setSessionValueResponse = _commonAppBAL.SetSessionValueList(dtoSetSessionValueInModel);
                if (setSessionValueResponse != null)
                {
                    if (setSessionValueResponse == "SUCCESS")
                    {
                        TryValidateModel(setSessionValueResponse);
                        return Ok(setSessionValueResponse);   // returns 200
                    }
                    else if (setSessionValueResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();   // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, setSessionValueResponse);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoSetSessionValueInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500             
            }
        }

        [HttpPost("SetSessionValueForList")]
        public IActionResult SetSessionValueForList(DtoSetSessionValueForListInModel dtoSetSessionValueForListInModel)
        {
            try
            {
                var setSessionValueForListResponse = _commonAppBAL.SetSessionValueForList(dtoSetSessionValueForListInModel);
                if (setSessionValueForListResponse != null)
                {
                    if (setSessionValueForListResponse == "SUCCESS")
                    {
                        TryValidateModel(setSessionValueForListResponse);
                        return Ok(setSessionValueForListResponse);   // returns 200
                    }
                    else if (setSessionValueForListResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();   // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, setSessionValueForListResponse);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoSetSessionValueForListInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500             
            }
        }

    }

}
