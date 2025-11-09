/*=======================================================================================================================================================================================================
-------------------------------------------------------------------API Objects---------------------------------------------------------------------------------------------------------------------------
Controller                               IBAL                         	 BAL		 			 DAL		 			     Model                   
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
TreatmentController.cs                   ITreatmentBAL.cs               TreatmentBAL.cs   		 TreatmentDAL.cs		    TreatmentModels.cs  
                           
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			    When                                What 
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Ruba P                       	        7-Apr-2025             		    Initial

Usman S                                 25-Apr-2025                     Added one method  MngStuTreatmentCheckIn        
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using API_KONGiQADMIN.Services;
using BAL_KONGiQADMIN.Services;
using DAL_KONGiQADMIN.Helpers;
using DAL_KONGiQADMIN.Models;
using DAL_KONGiQADMIN.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_KONGiQADMIN.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class TreatmentController : Controller
    {
        private readonly ITreatmentBAL _TreatmentBAL;
        private IHttpContextAccessor _httpContextAccessor;
        public TreatmentController (ITreatmentBAL treatmentBAL, IHttpContextAccessor httpContextAccessor)
        {
            _TreatmentBAL = treatmentBAL;
            _httpContextAccessor = httpContextAccessor;
        }

        #region GetInjuryIncidents
        [HttpPost("GetInjuryIncidents")]
        public IActionResult GetInjuryIncidents([FromBody] DtoGetInjuryIncidentsInModel dtoGetInjuryIncidentsInModel)
        {
            try
            {
                var getInjuryIncidentsResponse = _TreatmentBAL.GetInjuryIncidents(dtoGetInjuryIncidentsInModel);
                if (getInjuryIncidentsResponse != null)
                {
                    if (getInjuryIncidentsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getInjuryIncidentsResponse.Item2);
                        return Ok(getInjuryIncidentsResponse.Item2);
                    }
                    else if (getInjuryIncidentsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getInjuryIncidentsResponse.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetInjuryIncidentsInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
        #endregion GetInjuryIncidents

        #region GetTreatments
        [HttpPost("GetTreatments")]
        public IActionResult GetTreatments([FromBody] DtoGetTreatmentsInModel dtoGetTreatmentsInModel)
        {
            try
            {
                var getTreatmentsResponse = _TreatmentBAL.GetTreatments(dtoGetTreatmentsInModel);
                if (getTreatmentsResponse != null)
                {
                    if (getTreatmentsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getTreatmentsResponse.Item2);
                        return Ok(getTreatmentsResponse.Item2);
                    }
                    else if (getTreatmentsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getTreatmentsResponse.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetTreatmentsInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
        #endregion GetTreatments

        #region GetAthleticTrainers
        [HttpPost("GetAthleticTrainers")]
        public IActionResult GetAthleticTrainers([FromBody] DtoGetAthleticTrainersInModel dtoGetAthleticTrainersInModel)
        {
            try
            {
                var getAthleticTrainersResponse = _TreatmentBAL.GetAthleticTrainers(dtoGetAthleticTrainersInModel);
                if (getAthleticTrainersResponse != null)
                {
                    if (getAthleticTrainersResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getAthleticTrainersResponse.Item2);
                        return Ok(getAthleticTrainersResponse.Item2);
                    }
                    else if (getAthleticTrainersResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getAthleticTrainersResponse.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetAthleticTrainersInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
        #endregion GetAthleticTrainers

        #region MngTreatmentHdrs
        [HttpPost("MngTreatmentHdrs")]
        public IActionResult MngTreatmentHdrs([FromBody] DtoMngTreatmentHdrsInModel dtoMngTreatmentHdrsInModel)
        {
            try
            {
                var mngTreatmentHdrsResponse = _TreatmentBAL.MngTreatmentHdrs(dtoMngTreatmentHdrsInModel);
                if (mngTreatmentHdrsResponse != null)
                {
                    if (mngTreatmentHdrsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(mngTreatmentHdrsResponse.Item2);
                        return Ok(mngTreatmentHdrsResponse.Item2); 
                    }
                    else if (mngTreatmentHdrsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, mngTreatmentHdrsResponse);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoMngTreatmentHdrsInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
        #endregion MngTreatmentHdrs

        #region MngTreatmentDtls
        [HttpPost("MngTreatmentDtls")]
        public IActionResult MngTreatmentDtls([FromBody] DtoMngTreatmentDtlsInModel dtoMngTreatmentDtlsInModel)
        {
            try
            {
                var mngTreatmentDtlsResponse = _TreatmentBAL.MngTreatmentDtls(dtoMngTreatmentDtlsInModel);
                if (mngTreatmentDtlsResponse != null)
                {
                    if (mngTreatmentDtlsResponse == "SUCCESS")
                    {
                        return Ok(mngTreatmentDtlsResponse);
                    }
                    else if (mngTreatmentDtlsResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, mngTreatmentDtlsResponse);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoMngTreatmentDtlsInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
        #endregion MngTreatmentDtls    

        #region GetPrevTreatmentCheckIn
        [HttpPost("GetPrevTreatmentCheckIn")]
        public IActionResult GetPrevTreatmentCheckIn([FromBody] DtoGetPrevTreatmentCheckInModel dtoGetPrevTreatmentCheckInModel)
        {
            try
            {

                var getGetPrevTreatmentCheckInResponse = _TreatmentBAL.GetPrevTreatmentCheckIn(dtoGetPrevTreatmentCheckInModel);
                if (getGetPrevTreatmentCheckInResponse != null)
                {
                    if (getGetPrevTreatmentCheckInResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getGetPrevTreatmentCheckInResponse.Item2);
                        return Ok(getGetPrevTreatmentCheckInResponse.Item2); // returns 200
                    }
                    else if (getGetPrevTreatmentCheckInResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getGetPrevTreatmentCheckInResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetPrevTreatmentCheckInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);    // returns 500
            }
        }

        #endregion

        #region MngStuTreatmentCheckIn Start
        [HttpPost("MngStuTreatmentCheckIn")]
        public IActionResult MngStuTreatmentCheckIn([FromBody] DtoMngStuTreatmentCheckInInModel dtoMngStuTreatmentCheckInModel)
        {
            try
            {
                GetClientIP getClientIP = new GetClientIP(_httpContextAccessor);
                string? ipAddress = getClientIP.GetClientIpAddress();
                var mngStuTreatmentCheckInResponse = _TreatmentBAL.MngStuTreatmentCheckIn(dtoMngStuTreatmentCheckInModel, ipAddress);
                if (mngStuTreatmentCheckInResponse != null)
                {
                    if (mngStuTreatmentCheckInResponse == "SUCCESS")
                    {
                        return Ok(mngStuTreatmentCheckInResponse); // returns 200
                    }
                    else if (mngStuTreatmentCheckInResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();  // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, mngStuTreatmentCheckInResponse);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError); // returns 500
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoMngStuTreatmentCheckInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        #endregion

        #region GetDecryptTreatmentID
        [HttpPost("GetDecryptTreatmentID")]
        public IActionResult GetDecryptTreatmentID([FromBody] DtoDecryptTrmtIDInModel dtoDecryptTrmtIDInModel)
        {
            try
            {
                var getDecryptTreatmentIDResponse = _TreatmentBAL.GetDecryptTreatmentID(dtoDecryptTrmtIDInModel);
                if (getDecryptTreatmentIDResponse != null)
                {
                    if (getDecryptTreatmentIDResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getDecryptTreatmentIDResponse.Item2);
                        return Ok(getDecryptTreatmentIDResponse.Item2);
                    }
                    else if (getDecryptTreatmentIDResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getDecryptTreatmentIDResponse.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoDecryptTrmtIDInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
        #endregion GetDecryptTreatmentID
    }
}
