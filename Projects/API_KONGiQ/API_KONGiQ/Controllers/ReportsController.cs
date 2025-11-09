/*============================================================================================================================================================================
---------------------------------------API Objects----------------------------------------------------------------------------------------------------------------------------
Controller                    IBAL                   BAL                   DAL                          Model                   
------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
ReportsController.cs       IReportsBAL.cs       ReportsBAL.cs           ReportsDAL.cs                ReportsModels.cs  
                           
------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                  When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Usman S	                            11-Feb-2025                         Initial
                 
----------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using BAL_KONGiQ.Services;
using DAL_KONGiQ.Helpers;
using DAL_KONGiQ.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API_KONGiQ.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly IReportsBAL _reportsBAL;
        public ReportsController(
            IReportsBAL reportsBAL)
        {
            _reportsBAL = reportsBAL;
        }

        [HttpPost("RunBOReport")]
        public IActionResult RunBOReport([FromBody] DtoRunBOReportInModel dtoRunBOReportInModel)
        {
            try
            {
                var RunBOReportResponse = _reportsBAL.RunBOReport(dtoRunBOReportInModel);
                if (RunBOReportResponse != null)
                {
                    return Ok(RunBOReportResponse); // returns 200
                }
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoRunBOReportInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }
    }
}