/*------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Nishanthi D                         07-Feb-2025                       Initial
------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_NExTTPic.Helpers;
using DAL_NExTTPic.Extension;
using DAL_NExTTPic.Models;
using System.Text;

namespace API_NExTTPic.Services
{
    public class NexttPicService
    {
        private IHttpContextAccessor _httpContextAccessor { get; set; }
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _webHostEnvironment;
        string? userAgent = null;
        string? uniqueReqID = null;
        string? ipAddress = null;
        string? referer = null;
        string? appName = null;
        string? versionNumber = null;
        string? deviceName = null;
        string? deviceModel = null;
        string? deviceType = null;
        string? deviceOS = null;

        public NexttPicService(
        IHttpContextAccessor httpContextAccessor,
        IConfiguration configuration,
        IWebHostEnvironment webHostEnvironment)
        {
            this._httpContextAccessor = httpContextAccessor;
            this._configuration = configuration;
            this._webHostEnvironment = webHostEnvironment;
            userAgent = _httpContextAccessor?.HttpContext?.Request.Headers["User-Agent"].FirstOrDefault();
            uniqueReqID = _httpContextAccessor?.HttpContext?.Request.Headers["UniqueReqID"].FirstOrDefault();
            referer = _httpContextAccessor?.HttpContext?.Request.Headers["Referer"].FirstOrDefault();
            appName = _httpContextAccessor?.HttpContext?.Request.Headers["SourceAppName"].FirstOrDefault();
            versionNumber = _httpContextAccessor?.HttpContext?.Request.Headers["AppVersion"].FirstOrDefault();
            deviceName = _httpContextAccessor?.HttpContext?.Request.Headers["DeviceName"].FirstOrDefault();
            deviceModel = _httpContextAccessor?.HttpContext?.Request.Headers["DeviceModel"].FirstOrDefault();
            deviceType = _httpContextAccessor?.HttpContext?.Request.Headers["DeviceType"].FirstOrDefault();
            deviceOS = _httpContextAccessor?.HttpContext?.Request.Headers["DeviceOS"].FirstOrDefault();
            GetClientIP getClientIP = new GetClientIP(_httpContextAccessor);
            ipAddress = getClientIP.GetClientIpAddress();
        }
      
        public DtoGetSystemAvailabilityOutModel SystemAvailabilityMessage()
        {
            try
            {
                DtoGetSystemAvailabilityOutModel dtoGetSystemAvailabilityOutModel = new DtoGetSystemAvailabilityOutModel();
                var filePath = Path.Combine(_webHostEnvironment.WebRootPath, "BusinessConstants/SystemAvailabilityMessage.txt");
                if (File.Exists(filePath))
                {
                    string fileContent = string.Empty;
                    fileContent = File.ReadAllText(filePath);
                    if (!string.IsNullOrWhiteSpace(fileContent))
                    {
                        dtoGetSystemAvailabilityOutModel.Message = fileContent;
                    }
                    else
                    {
                        dtoGetSystemAvailabilityOutModel.Message = "";
                    }
                }

                return dtoGetSystemAvailabilityOutModel;
            }
            catch (Exception ex)
            {
                return null;
            }


        }

        public string SaveImages(DtoMngSaveImagesInModel dtoMngSaveImagesInModel)
        {
            var returnMessage = "SUCCESS";
            if (dtoMngSaveImagesInModel.Numbers == "ArborHills")      // Process the request only when it comes with the authentication code
            {
                if (dtoMngSaveImagesInModel.StudentName != "" && dtoMngSaveImagesInModel.SchoolName != "" && dtoMngSaveImagesInModel.StudentID != "" && dtoMngSaveImagesInModel.ImageType != "" && dtoMngSaveImagesInModel.FrontImage != "" && dtoMngSaveImagesInModel.BackImage != "")
                {

                    try
                    {
                        // Frame the XML file
                        string docXML;
                        docXML = "<?xml version='1.0' encoding='UTF-8'?>";
                        docXML = docXML + "<ImageReceiver>";
                        docXML = docXML + "<StudentName>" + (dtoMngSaveImagesInModel.StudentName.Replace("&", "~CHR(38)~").Replace("<", "~CHR(60)~").Replace(">", "~CHR(62)~").Replace("\"", "~CHR(34)~").Replace("'", "~CHR(39)~")).ToHTMLEncoded() + "</StudentName>";
                        docXML = docXML + "<SchoolName>" + (dtoMngSaveImagesInModel.SchoolName.Replace("&", "~CHR(38)~").Replace("<", "~CHR(60)~").Replace(">", "~CHR(62)~").Replace("\"", "~CHR(34)~").Replace("'", "~CHR(39)~")).ToHTMLEncoded() + "</SchoolName>";
                        docXML = docXML + "<StudentIDNumber>" + (dtoMngSaveImagesInModel.StudentID.Replace("&", "~CHR(38)~").Replace("<", "~CHR(60)~").Replace(">", "~CHR(62)~").Replace("\"", "~CHR(34)~").Replace("'", "~CHR(39)~")).ToHTMLEncoded() + "</StudentIDNumber>";
                        docXML = docXML + "<ImageType>" + dtoMngSaveImagesInModel.ImageType.ToHTMLEncoded() + "</ImageType>";
                        docXML = docXML + "<FrontImage>" + dtoMngSaveImagesInModel.FrontImage + "</FrontImage>";
                        docXML = docXML + "<BackImage>" + dtoMngSaveImagesInModel.BackImage + "</BackImage>";
                        docXML = docXML + "<UserAgent>" + _httpContextAccessor?.HttpContext?.Request.Headers["User-Agent"].FirstOrDefault() + " | "+ dtoMngSaveImagesInModel.DeviceInfo + " | IpAddress - " + ipAddress + "</UserAgent>";
                        docXML = docXML + "</ImageReceiver>";

                        byte[] byteArray = Encoding.UTF8.GetBytes(docXML);

                        //Save the file with the Card Images in the server
                        string destFileName = "NexttDocScanner_" + "_" + DateTime.Now.ToString("ddMMyyyyhhmmss") + ".xml";
                        var fileTypeList = FileUploadVal.INPQXMLUPLOADONLY.ToList();
                        var fileSize = FileUploadVal.INPQXMLFILESIZE;
                        string insertByteArrayToTempResponse = TempFileWrite.InsertByteArrayToTemp(byteArray, destFileName, fileTypeList, (long)fileSize);

                        if (insertByteArrayToTempResponse != "SUCCESS")
                        {             
                            return insertByteArrayToTempResponse;
                        }

                        return returnMessage;
                    }
                    catch (Exception ex)
                    {
                        ErrorLogHandler.LogErrorForException(ex, ipAddress, userAgent
              , referer, appName, versionNumber, deviceName, deviceModel, deviceType, deviceOS);
                        returnMessage = "Unable to sent card images.  Please try again.";
                    }
                }

            }
            return returnMessage;
        }
    }
}
