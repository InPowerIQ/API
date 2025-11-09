/*=======================================================================================================================================================================================================
-------------------------------------------------------------------API Objects---------------------------------------------------------------------------------------------------------------------------
Controller                                                   IBAL                         	            BAL		 			              DAL		 			             Model                   
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
InsuranceCardsController.cs                               IInsuranceCardsBAL.cs                  InsuranceCardsBAL.cs   		  InsuranceCardsDAL.cs		     InsuranceCardsModel.cs  
                           
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			    When                                What 
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Ruba P                       	        24-Feb-2025             		    Initial
                    
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using API_KONGiQ.Services;
using BAL_KONGiQ.Services;
using DAL_KONGiQ.Helpers;
using DAL_KONGiQ.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace API_KONGiQ.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class InsuranceCardsController : Controller
    {
        private readonly IInsuranceCardsBAL _InsuranceCardsBAL;
        private IHttpContextAccessor _httpContextAccessor;

        public InsuranceCardsController(IInsuranceCardsBAL insuranceCardsBAL, IHttpContextAccessor httpContextAccessor)
        {
            _InsuranceCardsBAL = insuranceCardsBAL;
            _httpContextAccessor = httpContextAccessor;
        }
        #region GetStuInsCardDetails Start
        [HttpPost("GetStuInsCardDetails")]
        public IActionResult GetStuInsCardDetails([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var getStuInsCardDetailsResponse = _InsuranceCardsBAL.GetStuInsCardDetails(dtoBaseInModel);
                if (getStuInsCardDetailsResponse != null)
                {
                    if(getStuInsCardDetailsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getStuInsCardDetailsResponse.Item2);
                        return Ok(getStuInsCardDetailsResponse.Item2);
                    }
                    else if (getStuInsCardDetailsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getStuInsCardDetailsResponse.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        #endregion GetStuInsCardDetails

        #region GetCardsImage Start

        [HttpPost("GetNexttDocCardImage")]
        public IActionResult GetNexttDocCardImage([FromBody] DtoGetNexttDocScanImageInModel dtoGetNexttDocScanImageInModel)
        {
            try
            {
                var getNexttDocCardImageResponse = _InsuranceCardsBAL.GetNexttDocCardImage(dtoGetNexttDocScanImageInModel);
                if (getNexttDocCardImageResponse != null)
                {
                    if (getNexttDocCardImageResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getNexttDocCardImageResponse.Item2);
                        return Ok(getNexttDocCardImageResponse.Item2); // returns 200
                    }
                    else if (getNexttDocCardImageResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getNexttDocCardImageResponse.Item1);
                }
                return BadRequest(); // returns 400 
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetNexttDocScanImageInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        #endregion GetCardsImage End

        #region MngNexttDocScanImage 
        [HttpPost("MngNexttDocScanImage")]
        public IActionResult MngNexttDocScanImage([FromBody] DtoMngNexttDocScanImageInModel dtoMngNexttDocScanImageInModel)
        {
            try
            {
                var insFrontImgName = "Front" + "_" + DateTime.Now.ToString("ddMMyyyyhhmmss") + "." + "JPEG";
                var insBackImgName = (dtoMngNexttDocScanImageInModel.BackImage == null) ? "" : "Back" + "_" + DateTime.Now.ToString("ddMMyyyyhhmmss") + "." + "JPEG";
                var fileTypeList = FileUploadVal.INPQIMGUPLOAD.ToList();
                var targetFileSize = FileUploadVal.INPQIMGFILESIZE;
                var fileSize = FileUploadVal.IMGFILESIZE;
                Byte[] FrontImage = Encoding.UTF8.GetBytes(dtoMngNexttDocScanImageInModel.FrontImage);
                Byte[] BackImage = Encoding.UTF8.GetBytes(dtoMngNexttDocScanImageInModel.BackImage);
                Tuple<byte[], byte[], string> byteOfcards = TempFileWrite.InsertByteArrayToTempCards(FrontImage, insFrontImgName, BackImage, insBackImgName, fileTypeList, (long)targetFileSize, fileSize);

                if (byteOfcards.Item3 != "SUCCESS")
                {
                    return StatusCode(StatusCodes.Status406NotAcceptable, byteOfcards.Item3);
                }
                FrontImage = byteOfcards.Item1;
                BackImage = byteOfcards.Item2;
                GetClientIP getClientIP = new GetClientIP(_httpContextAccessor);
                string? ipAddress = getClientIP.GetClientIpAddress();
                string UserAgent = _httpContextAccessor?.HttpContext?.Request.Headers["User-Agent"].FirstOrDefault();
                var mngNexttDocScanImageResponse = _InsuranceCardsBAL.MngNexttDocScanImage(dtoMngNexttDocScanImageInModel,  ipAddress, UserAgent);
                if (mngNexttDocScanImageResponse != null)
                {
                    if (mngNexttDocScanImageResponse == "SUCCESS")
                    {
                        TryValidateModel(mngNexttDocScanImageResponse);
                        return Ok(mngNexttDocScanImageResponse); // returns 200
                    }
                    else if (mngNexttDocScanImageResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, mngNexttDocScanImageResponse);
                }
                return BadRequest(); // returns 400 
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoMngNexttDocScanImageInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }
        #endregion MngNexttDocScanImage End
    }
}
