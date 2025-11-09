/*==========================================================================================================================================================
---------------------------------------API Objects----------------------------------------------------------------------------------------------------------
Controller                             IBAL                         	BAL		 			            DAL		 			        Model                   
------------------------------------------------------------------------------------------------------------------------------------------------------------
PIIAPIKeyGenController.cs           IPIIAPIKeyGenBAL.cs           PIIAPIKeyGenBAL.cs   		PIIAPIKeyGenDAL.cs		PIIAPIKeyGenModels.cs  
                           
------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      	When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------------
Nishanthi D                 7-Feb-2025               		   Initial

Usman S                     29-Apr-2025                       Implement Appsettings Encryption.
                    
----------------------------------------------------------------------------------------------------------------------------------------------------------*/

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
    public class PIIAPIKeyGenController : ControllerBase
    {
        private readonly IPIIAPIKeyGenBAL _pIIAPIKeyGenBAL;
        private readonly IConfiguration _configuration;
        public PIIAPIKeyGenController(IPIIAPIKeyGenBAL pIIAPIKeyGenBAL, IConfiguration configuration)
        {
            _pIIAPIKeyGenBAL = pIIAPIKeyGenBAL;
            _configuration = configuration;
        }
        #region PII Key Generation
        [HttpPost("PiiApiKeyGen")]
        public IActionResult PiiApiKeyGen([FromBody] PIIBrowKeyInModel pIIBrowKeyInModel)
        {
            try
            {
                var PiiApiKeyGenResponse = _pIIAPIKeyGenBAL.PiiApiKeyGen(pIIBrowKeyInModel, Environment.GetEnvironmentVariable("PIIEncPvtKey"));
                if (PiiApiKeyGenResponse != null)
                {
                    if (PiiApiKeyGenResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(PiiApiKeyGenResponse.Item2);
                        return Ok(PiiApiKeyGenResponse.Item2); // returns 200
                    }
                    else if (PiiApiKeyGenResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status406NotAcceptable, PiiApiKeyGenResponse.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, pIIBrowKeyInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }
        #endregion
    }
}
