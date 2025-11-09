/*==========================================================================================================================================================
---------------------------------------API Objects----------------------------------------------------------------------------------------------------------
Controller                             IBAL                         	BAL		 			            DAL		 			        Model                   
------------------------------------------------------------------------------------------------------------------------------------------------------------
AttachmentController.cs                 IAttachmentBAL.cs               AttachmentBAL.cs   		        IAttachmentDAL.cs	        IAttachmentModels.cs  
                           
------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			    When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------------
Usman S	                            07-Apr-2025 	                    Initial
----------------------------------------------------------------------------------------------------------------------------------------------------------*/
using BAL_KONGiQADMIN.Services;
using DAL_KONGiQADMIN.Models;
using Microsoft.AspNetCore.Mvc;
using DAL_KONGiQADMIN.Helpers;
using Microsoft.AspNetCore.Authorization;
using API_KONGiQADMIN.Services;

namespace API_KONGiQADMIN.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AttachmentController : ControllerBase
    {
        private readonly IAttachmentBAL _attachmentBAL;
        public AttachmentController(IAttachmentBAL attachmentBAL)
        {
            _attachmentBAL = attachmentBAL;
        }

        #region GetAttachmentType Start
        [HttpPost("GetAttTypeId")]
        public IActionResult GetAttTypeId([FromBody] DtoGetAttTypeIdInModel dtoGetAttTypeIdInModel)
        {
            try
            {
                var GetAttTypeIdResponse = _attachmentBAL.GetAttTypeId(dtoGetAttTypeIdInModel);
                if (GetAttTypeIdResponse != null)
                {

                    return Ok(GetAttTypeIdResponse); // returns 200
                }
                return StatusCode(StatusCodes.Status500InternalServerError, GetAttTypeIdResponse); // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetAttTypeIdInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }
        #endregion GetAttachmentType End

        #region Attachment (Byte)
        [HttpPost("UploadByteAttachment")]
        public IActionResult UploadByteAttachment(DtoUploadByteAttachmentInModel dtoUploadByteAttachmentInModel)
        {
            try
            {
                
                if (dtoUploadByteAttachmentInModel.FileType == "IMAGE")
                {
                    var fileTypeList = FileUploadVal.INPQIMGUPLOAD.ToList();
                    var targetFileSize = FileUploadVal.INPQIMGATTSIZE;
                    var fileSize = FileUploadVal.IMGATTSIZE;
                    Tuple<byte[], string> byteOfcards = TempFileWrite.InsertByteArrayToTemp(dtoUploadByteAttachmentInModel.Filebyte, dtoUploadByteAttachmentInModel.FileName, fileTypeList, (long)targetFileSize, fileSize);
                    if (byteOfcards.Item2 != "SUCCESS")
                    {
                        return StatusCode(StatusCodes.Status406NotAcceptable, byteOfcards.Item2);
                    }
                    dtoUploadByteAttachmentInModel.Filebyte = byteOfcards.Item1;
                }
                else if (dtoUploadByteAttachmentInModel.FileType == "FILE")
                {
                    var fileTypeList = FileUploadVal.INPQDOCUPLOAD.ToList();
                    var targetFileSize = FileUploadVal.INPQFILEATTSIZE;
                    var fileSize = FileUploadVal.FILEATTSIZE;
                    Tuple<byte[], string> byteOfcards = TempFileWrite.InsertByteArrayToTemp(dtoUploadByteAttachmentInModel.Filebyte, dtoUploadByteAttachmentInModel.FileName, fileTypeList, (long)targetFileSize, fileSize);
                    if (byteOfcards.Item2 != "SUCCESS")
                    {
                        return StatusCode(StatusCodes.Status406NotAcceptable, byteOfcards.Item2);
                    }
                    dtoUploadByteAttachmentInModel.Filebyte = byteOfcards.Item1;
                }
                else if (dtoUploadByteAttachmentInModel.FileType == "VIDEO")
                {
                    var fileTypeList = FileUploadVal.INPQVIDEOUPLOAD.ToList();
                    var targetFileSize = FileUploadVal.INPQVIDEOATTSIZE;
                    var fileSize = FileUploadVal.VIDEOATTSIZE;
                    Tuple<byte[], string> byteOfcards = TempFileWrite.InsertByteArrayToTemp(dtoUploadByteAttachmentInModel.Filebyte, dtoUploadByteAttachmentInModel.FileName, fileTypeList, (long)targetFileSize, fileSize);
                    if (byteOfcards.Item2 != "SUCCESS")
                    {
                        return StatusCode(StatusCodes.Status406NotAcceptable, byteOfcards.Item2);
                    }
                    dtoUploadByteAttachmentInModel.Filebyte = byteOfcards.Item1;
                }
                else
                {
                    return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
                }
                var uploadByteAttachmentResponse = _attachmentBAL.UploadByteAttachment(dtoUploadByteAttachmentInModel);
                if (uploadByteAttachmentResponse != null)
                {
                    if (uploadByteAttachmentResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(uploadByteAttachmentResponse.Item2);
                        return Ok(uploadByteAttachmentResponse.Item2);
                    }
                    else if (uploadByteAttachmentResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, uploadByteAttachmentResponse.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500   
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoUploadByteAttachmentInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        [HttpPost("DownloadByteAttachment")]
        public IActionResult DownloadByteAttachment(DtoDownloadByteAttachmentInModel dtoDownloadByteAttachmentInModel)
        {
            try
            {
                var downloadByteAttachmentResponse = _attachmentBAL.DownloadByteAttachment(dtoDownloadByteAttachmentInModel);
                if (downloadByteAttachmentResponse != null)
                {
                    if (downloadByteAttachmentResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(downloadByteAttachmentResponse.Item2);
                        return Ok(downloadByteAttachmentResponse.Item2); // returns 200
                    }
                    else if (downloadByteAttachmentResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, downloadByteAttachmentResponse.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500   
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoDownloadByteAttachmentInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        [HttpPost("UpdateAttachmentDesc")]
        public IActionResult UpdateAttachmentDesc([FromBody] DtoUpdateAttachmentDescInModel dtoUpdateAttachmentDescInModel)
        {
            try
            {
                var updateAttachmentDescResponse = _attachmentBAL.UpdateAttachmentDesc(dtoUpdateAttachmentDescInModel);
                if (updateAttachmentDescResponse != null)
                {
                    if (updateAttachmentDescResponse == "SUCCESS")
                    {
                        return Ok(updateAttachmentDescResponse); // returns 200
                    }
                    else if (updateAttachmentDescResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized(); // returns 401
                    }
                }
                return StatusCode(StatusCodes.Status500InternalServerError);  // returns 500 

            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoUpdateAttachmentDescInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        [HttpPost("UpdateGrpAttInfo")]
        public IActionResult UpdateGrpAttInfo(DtoUpdateGrpAttInfoInModel dtoUpdateGrpAttInfoInModel)
        {
            try
            {
                var updateGrpAttInfoResponse = _attachmentBAL.UpdateGrpAttInfo(dtoUpdateGrpAttInfoInModel);
                if (updateGrpAttInfoResponse != null)
                {
                    if (updateGrpAttInfoResponse == "SUCCESS")
                    {
                        TryValidateModel(updateGrpAttInfoResponse);
                        return Ok(updateGrpAttInfoResponse);
                    }
                    else if (updateGrpAttInfoResponse == "NO_DATA_FOUND")
                    {
                        return StatusCode(StatusCodes.Status406NotAcceptable, "No data found.");
                    }
                    else if (updateGrpAttInfoResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, updateGrpAttInfoResponse);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500   
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoUpdateGrpAttInfoInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        [HttpPost("DeleteAttachment")]
        public IActionResult DeleteAttachment([FromBody] DtoDeleteAttachmentInModel dtoDeleteAttachmentInModel)
        {
            try
            {
                var deleteAttachmentResponse = _attachmentBAL.DeleteAttachment(dtoDeleteAttachmentInModel);
                if (deleteAttachmentResponse != null)
                {
                    if (deleteAttachmentResponse == "SUCCESS")
                    {
                        return Ok(deleteAttachmentResponse); // returns 200
                    }
                    else if (deleteAttachmentResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized(); // returns 401
                    }
                }
                return StatusCode(StatusCodes.Status500InternalServerError);  // returns 500 

            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoDeleteAttachmentInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        [HttpPost("GetAttachmentZip")]
        public IActionResult GetAttachmentZip([FromBody] DtoGetAttachmentZipInModel dtoGetAttachmentZipInModel)
        {
            try
            {
                var getAttachmentZipResponse = _attachmentBAL.GetAttachmentZip(dtoGetAttachmentZipInModel);
                if (getAttachmentZipResponse != null)
                {
                    if (getAttachmentZipResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getAttachmentZipResponse.Item2);
                        return Ok(getAttachmentZipResponse.Item2); // returns 200
                    }
                    else if (getAttachmentZipResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();   // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getAttachmentZipResponse.Item1);     // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetAttachmentZipInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        [HttpPost("ManageProfileImage")]
        public IActionResult ManageProfileImage(ManageProfileImageInModel manageProfileImageInModel)
        {
            try
            {
                var manageProfileImageResponse = _attachmentBAL.ManageProfileImage(manageProfileImageInModel);
                if (manageProfileImageResponse != null)
                {
                    if (manageProfileImageResponse == "SUCCESS")
                    {
                        TryValidateModel(manageProfileImageResponse);
                        return Ok(manageProfileImageResponse);
                    }
                    else if (manageProfileImageResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, manageProfileImageResponse);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, manageProfileImageInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
        #endregion

        #region Portal_Attachment (Byte)

        [HttpPost("UploadPortalByteAttachment")]
        public IActionResult UploadPortalByteAttachment(DtoUploadPortalByteAttachmentInModel dtoUploadPortalByteAttachmentInModel)
        {
            try
            {
                var uploadPortalByteAttachmentResponse = _attachmentBAL.UploadPortalByteAttachment(dtoUploadPortalByteAttachmentInModel);
                if (uploadPortalByteAttachmentResponse != null)
                {
                    if (uploadPortalByteAttachmentResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(uploadPortalByteAttachmentResponse.Item2);
                        return Ok(uploadPortalByteAttachmentResponse.Item2);
                    }
                    else if (uploadPortalByteAttachmentResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, uploadPortalByteAttachmentResponse.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500   
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoUploadPortalByteAttachmentInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        [HttpPost("DownloadPortalByteAttachment")]
        public IActionResult DownloadPortalByteAttachment(DtoDownloadPortalByteAttachmentInModel dtoDownloadPortalByteAttachmentInModel)
        {
            try
            {
                var downloadPortalByteAttachmentResponse = _attachmentBAL.DownloadPortalByteAttachment(dtoDownloadPortalByteAttachmentInModel);
                if (downloadPortalByteAttachmentResponse != null)
                {
                    if (downloadPortalByteAttachmentResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(downloadPortalByteAttachmentResponse.Item2);
                        return Ok(downloadPortalByteAttachmentResponse.Item2); // returns 200
                    }
                    else if (downloadPortalByteAttachmentResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, downloadPortalByteAttachmentResponse.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500   
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoDownloadPortalByteAttachmentInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        [HttpPost("GetPortalAttachment")]
        public IActionResult GetPortalAttachment([FromBody] DtoGetPortalAttachmentInModel dtoGetPortalAttachmentInModel)
        {
            try
            {
                var getPortalAttachmentResponse = _attachmentBAL.GetPortalAttachment(dtoGetPortalAttachmentInModel);
                if (getPortalAttachmentResponse != null)
                {
                    if (getPortalAttachmentResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getPortalAttachmentResponse.Item2);
                        return Ok(getPortalAttachmentResponse.Item2); // returns 200
                    }
                    else if (getPortalAttachmentResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();   // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getPortalAttachmentResponse.Item1);     // returns 500  
                }
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetPortalAttachmentInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }
        #endregion

    }
}
