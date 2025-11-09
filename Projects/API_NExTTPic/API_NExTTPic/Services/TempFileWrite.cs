/*------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    Who                        When                             What 
------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Nishanthi D                   07-Feb-2025            		   Initial
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/


namespace API_NExTTPic.Services
{
    public class TempFileWrite
    {
        private IHttpContextAccessor HttpContextAccessor { get; set; }
        private static  IConfiguration _configuration;

        private IWebHostEnvironment WebHostEnvironment { get; set; }
        public TempFileWrite(IHttpContextAccessor httpContextAccessor, IWebHostEnvironment webHostEnvironment)
        {
            HttpContextAccessor = httpContextAccessor;
            WebHostEnvironment = webHostEnvironment;
        }
        public static string InsertByteArrayToTemp(byte[] byteArray, string fileName, List<string> allowedExtList, long fileSize)
        {
            _configuration = new ConfigurationBuilder()
          .AddJsonFile("appsettings.json")
          .Build();
            byte[] tempArray = null;
            try
            {

                // Save the byte array to a file
                string uploadTempPath = GetUploadTempPath();
                string filePath = Path.Combine(uploadTempPath, fileName);
                string scannedImagefilePath = "";
                File.WriteAllBytes(filePath, byteArray);

                // Check the file extension and size
                var extension = Path.GetExtension(fileName);
                if ((string.IsNullOrEmpty(extension) || !allowedExtList.Contains(extension.ToUpper())))
                {
                    return "FAILEDSIGN|The file extension is invalid based on the allowed extensions.";
                }
                if (new FileInfo(filePath).Length == 0 || new FileInfo(filePath).Length > fileSize)
                {
                    double roundedMegabytes = 0;
                    if (new FileInfo(filePath).Length > fileSize)
                    {
                        long bytes = new FileInfo(filePath).Length;
                        double megabytes = bytes / (1024.0 * 1024.0);
                        roundedMegabytes = Math.Round(megabytes, 2);
                    }
                    return "FAILED|The uploaded file size is " + roundedMegabytes.ToString("F2") + " mb. Allowed maximum file size is " + _configuration["XMLFileSize"];
                }
                string fileSignCheck = CheckFileFormatSign(allowedExtList, fileName, byteArray);
                if (fileSignCheck != "SUCCESS")
                {
                    return fileSignCheck;
                }
                System.Threading.Thread.Sleep(20000);

                if (File.Exists(filePath))
                {
                    var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
                    var formFile = new FormFile(fileStream, 0, fileStream.Length, null, Path.GetFileName(fileStream.Name))
                    {
                        Headers = new HeaderDictionary(),
                        ContentType = "application/octet-stream"
                    };
                    // Read the file back to a byte array
                    byte[] filebytes = File.ReadAllBytes(filePath);
                    fileStream.Read(filebytes, 0, (int)formFile.Length);
                    fileStream.Flush();
                    fileStream.Close();
                    fileStream.Dispose();
                    // Delete the temporary file
                    File.Delete(filePath);

                    string serverName = Environment.MachineName;
                    string uploadScannedImages = @"F:\NexttPic\ScannedImages\";
                    if (!Directory.Exists(uploadScannedImages))
                    {
                        try
                        {
                            Directory.CreateDirectory(uploadScannedImages);
                        }
                        catch (Exception ex)
                        {
                            {
                                return ex.Message.ToString();
                            }
                        }
                    }
                    scannedImagefilePath = Path.Combine(uploadScannedImages, fileName);
                    File.WriteAllBytes(scannedImagefilePath, filebytes);
                    return "SUCCESS";
                }
                return "FAILED|The uploaded file is corrupted. Please try again.";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        private static string CheckFileFormatSign(List<string> allowedExtList, string fileName, byte[] fileBytes)
        {
            try
            {
                byte[] tempSignByteArray = null;
                string hexSignature;
                using (MemoryStream memoryStream = new MemoryStream())
                {
                    hexSignature = BitConverter.ToString(fileBytes).Replace("-", " ");
                }
                var extensionSign = Path.GetExtension(fileName).ToUpper();
                //MOV, MP4, TXT and XML - Dont have magic numbers so here reverse check against BlackListSign and ImageAndDocSign and asume it is a proper file
                if (extensionSign == ".MOV" || extensionSign == ".MP4" || extensionSign == ".TXT" || extensionSign == ".XML")
                {
                    if (FileUploadVal.BlackListSign.Any(kv => hexSignature.StartsWith(kv.Value)))
                    {
                        return "FAILEDSIGN|The uploaded file format sign contains black listed file format sign values.";
                    }
                    else if (FileUploadVal.ImageAndDocSign.Any(kv => hexSignature.StartsWith(kv.Value)))
                    {
                        return "FAILEDSIGN|The uploaded file format sign is invalid based on the file format sign dictionary.";
                    }
                    else
                    {
                        return "SUCCESS";
                    }
                }

                Dictionary<string, string> signDictionary = GetSignDictionary(allowedExtList);
                if (signDictionary != null && signDictionary.Any(kv => hexSignature.StartsWith(kv.Value)))
                {
                    if (signDictionary == FileUploadVal.DocOnlySign || signDictionary == FileUploadVal.ImageAndDocSign)
                    { // DOCX, XLSX, XPS share the same magic numbers with ZIP, APK, JAR 
                        if (extensionSign != ".DOCX" && extensionSign != ".XLSX" && extensionSign != ".XPS")   //so checking other extensions against black list
                        {
                            if (FileUploadVal.BlackListSign.Any(kv => hexSignature.StartsWith(kv.Value)))
                            {
                                return "FAILEDSIGN|The uploaded file format sign contains black listed file format sign values.";
                            }
                        }
                    }
                    return "SUCCESS";
                }

                return "FAILEDSIGN|The uploaded file format sign is invalid based on the file format sign dictionary.";

            }
            catch (Exception ex)
            {
                throw new Exception("CheckFileSign_Failed", ex);
            }

        }

        private static Dictionary<string, string> GetSignDictionary(List<string> allowedExtList)
        {
            try
            {
                Dictionary<string, string> selectedSignDictionary = null;
                if (allowedExtList.All(s => FileUploadVal.ImageOnlySign.ContainsKey(s.ToUpper())))
                {
                    selectedSignDictionary = FileUploadVal.ImageOnlySign;
                }
                else if (allowedExtList.All(s => FileUploadVal.DocOnlySign.ContainsKey(s.ToUpper())))
                {
                    selectedSignDictionary = FileUploadVal.DocOnlySign;
                }
                else if (allowedExtList.All(s => FileUploadVal.ImageAndDocSign.ContainsKey(s.ToUpper())))
                {
                    selectedSignDictionary = FileUploadVal.ImageAndDocSign;
                }
                return selectedSignDictionary;
            }
            catch (Exception ex)
            {
                throw new Exception("GetSelectedDictionary_Failed", ex);
            }

        }

        public static string GetUploadTempPath()
        {
            string serverName = Environment.MachineName;
            string uploadTempFolder = @"E:\UploadTemp\" + serverName;
            if (!Directory.Exists(uploadTempFolder))
            {
                try
                {
                    Directory.CreateDirectory(uploadTempFolder);
                }
                catch
                {
                    // If creating directory on E drive fails, try creating on D drive
                    uploadTempFolder = @"D:\UploadTemp\" + serverName;

                    if (!Directory.Exists(uploadTempFolder))
                    {
                        try
                        {
                            Directory.CreateDirectory(uploadTempFolder);
                        }
                        catch
                        {
                            // If creating directory on D drive fails, create on C drive
                            uploadTempFolder = @"C:\UploadTemp\" + serverName;
                            if (!Directory.Exists(uploadTempFolder))
                            {
                                Directory.CreateDirectory(uploadTempFolder);
                            }
                        }
                    }
                }
            }
            return uploadTempFolder;
        }
    }
}
