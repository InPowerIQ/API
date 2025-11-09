/*------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Thangadurai A                      21-Feb-2025                        Initial
------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_KONGiQADMIN.Extension;

namespace API_KONGiQADMIN.Services
{
    public class TempFileWrite
    {
        private IHttpContextAccessor HttpContextAccessor { get; set; }
        private static IConfiguration _configuration;

        private IWebHostEnvironment WebHostEnvironment { get; set; }
        public TempFileWrite(IHttpContextAccessor httpContextAccessor, IWebHostEnvironment webHostEnvironment)
        {
            HttpContextAccessor = httpContextAccessor;
            WebHostEnvironment = webHostEnvironment;
        }
        public static Tuple<byte[], string> InsertByteArrayToTemp(byte[] byteArray, string fileName, List<string> allowedExtList, long targetFileSize, string fileSize)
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
                File.WriteAllBytes(filePath, byteArray);

                // Check the file extension and size
                var extension = Path.GetExtension(fileName);
                if ((string.IsNullOrEmpty(extension) || !allowedExtList.Contains(extension.ToUpper())))
                {
                    return new Tuple<byte[], string>(tempArray, "FAILEDSIGN|The file extension is invalid based on the allowed extensions.");
                }
                if (new FileInfo(filePath).Length == 0 || new FileInfo(filePath).Length > targetFileSize)
                {
                    double roundedMegabytes = 0;
                    if (new FileInfo(filePath).Length > targetFileSize)
                    {
                        long bytes = new FileInfo(filePath).Length;
                        double megabytes = bytes / (1024.0 * 1024.0);
                        roundedMegabytes = Math.Round(megabytes, 2);
                    }
                    return new Tuple<byte[], string>(tempArray, "FAILED|The uploaded file size is  " + roundedMegabytes.ToString("F2") + " mb. Allowed maximum file size is " + fileSize);
                }
                string fileSignCheck = CheckFileFormatSign(allowedExtList, fileName, byteArray);
                if (fileSignCheck != "SUCCESS")
                {
                    return new Tuple<byte[], string>(tempArray, fileSignCheck);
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
                    return new Tuple<byte[], string>(filebytes, "SUCCESS");
                }
                return new Tuple<byte[], string>(tempArray, "FAILED|The uploaded file is corrupted. Please try again.");
            }
            catch (Exception ex)
            {
                return new Tuple<byte[], string>(tempArray, ex.Message);
            }
        }

        public static Tuple<byte[], byte[], string> InsertByteArrayToTempCards(byte[] frontImgByteArray, string frontImgName, byte[] backImgByteArray, string backImgName, List<string> allowedExtList, long targetFileSize, string fileSize)
        {
            byte[] tempArray = null;
            byte[] backImgBytes = null;
            try
            {
                string frontImgSignCheck = CheckFileFormatSign(allowedExtList, frontImgName, frontImgByteArray);
                if (frontImgSignCheck != "SUCCESS")
                {
                    return new Tuple<byte[], byte[], string>(tempArray, tempArray, frontImgSignCheck);
                }

                // Save the front image byte array to a file
                string uploadTempPathFront = GetUploadTempPath();
                var frontImgPath = Path.Combine(uploadTempPathFront, frontImgName);
                File.WriteAllBytes(frontImgPath, frontImgByteArray);

                // Check the file extension and size
                var frontImgExt = Path.GetExtension(frontImgPath);

                if ((string.IsNullOrEmpty(frontImgExt) || !allowedExtList.Contains(frontImgExt.ToUpper())))
                {
                    return new Tuple<byte[], byte[], string>(tempArray, tempArray, "FAILEDSIGN|The file extension is invalid based on the allowed extensions.");
                }
                if (new FileInfo(frontImgPath).Length == 0 || new FileInfo(frontImgPath).Length > targetFileSize)
                {
                    double roundedMegabytes = 0;
                    if (new FileInfo(frontImgPath).Length > targetFileSize)
                    {
                        long bytes = new FileInfo(frontImgPath).Length;
                        double megabytes = bytes / (1024.0 * 1024.0);
                        roundedMegabytes = Math.Round(megabytes, 2);
                    }
                    return new Tuple<byte[], byte[], string>(tempArray, tempArray, "FAILED|The uploaded file size is  " + roundedMegabytes.ToString("F2") + " mb. Allowed maximum file size is " + fileSize);
                }

                if (backImgByteArray != null)
                {
                    string backImgSignCheck = CheckFileFormatSign(allowedExtList, backImgName, backImgByteArray);
                    if (backImgSignCheck != "SUCCESS")
                    {
                        return new Tuple<byte[], byte[], string>(tempArray, tempArray, backImgSignCheck);
                    }
                    string uploadTempPathBack = GetUploadTempPath();
                    var backImgPath = Path.Combine(uploadTempPathBack, backImgName);
                    File.WriteAllBytes(backImgPath, backImgByteArray);
                    var backImgExt = Path.GetExtension(backImgPath);
                    if ((string.IsNullOrEmpty(backImgExt) || !allowedExtList.Contains(backImgExt.ToUpper())))
                    {
                        return new Tuple<byte[], byte[], string>(tempArray, tempArray, "FAILEDSIGN|The file extension is invalid based on the allowed extensions.");
                    }
                    if (new FileInfo(backImgPath).Length == 0 || new FileInfo(backImgPath).Length > targetFileSize)
                    {
                        double roundedMegabytes = 0;
                        if (new FileInfo(backImgPath).Length > targetFileSize)
                        {
                            long bytes = new FileInfo(backImgPath).Length;
                            double megabytes = bytes / (1024.0 * 1024.0);
                            roundedMegabytes = Math.Round(megabytes, 2);
                        }
                        return new Tuple<byte[], byte[], string>(tempArray, tempArray, "FAILED|The uploaded file size is  " + roundedMegabytes.ToString("F2") + " mb. Allowed maximum file size is " + fileSize);
                    }
                    // Delay for 20 seconds
                    System.Threading.Thread.Sleep(20000);

                    if (File.Exists(backImgPath))
                    {
                        var backImgFileStream = new FileStream(backImgPath, FileMode.Open, FileAccess.Read);
                        var backFile = new FormFile(backImgFileStream, 0, backImgFileStream.Length, null, Path.GetFileName(backImgFileStream.Name))
                        {
                            Headers = new HeaderDictionary(),
                            ContentType = "application/octet-stream"
                        };
                        backImgBytes = File.ReadAllBytes(backImgPath);
                        backImgFileStream.Read(backImgBytes, 0, (int)backFile.Length);
                        backImgFileStream.Flush();
                        backImgFileStream.Close();
                        backImgFileStream.Dispose();
                        // Delete the temporary file
                        File.Delete(backImgPath);

                    }
                    else
                    {
                        return new Tuple<byte[], byte[], string>(tempArray, tempArray, "FAILED|The uploaded file is corrupted. Please try again.");
                    }
                }
                else
                {
                    // Delay for 20 seconds
                    System.Threading.Thread.Sleep(20000);
                }


                if (File.Exists(frontImgPath))
                {
                    var fileStream = new FileStream(frontImgPath, FileMode.Open, FileAccess.Read);
                    var formFile = new FormFile(fileStream, 0, fileStream.Length, null, Path.GetFileName(fileStream.Name))
                    {
                        Headers = new HeaderDictionary(),
                        ContentType = "application/octet-stream"
                    };
                    // Read the file back to a byte array
                    byte[] frontImgBytes = File.ReadAllBytes(frontImgPath);
                    fileStream.Read(frontImgBytes, 0, (int)formFile.Length);
                    fileStream.Flush();
                    fileStream.Close();
                    fileStream.Dispose();
                    // Delete the temporary file
                    File.Delete(frontImgPath);
                    return new Tuple<byte[], byte[], string>(frontImgBytes, backImgBytes, "SUCCESS");
                }
                return new Tuple<byte[], byte[], string>(tempArray, tempArray, "FAILED|The uploaded file is corrupted. Please try again.");

            }
            catch (Exception ex)
            {
                return new Tuple<byte[], byte[], string>(tempArray, tempArray, ex.Message);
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
                if (extensionSign == ".MOV" || extensionSign == ".MP4" || extensionSign == ".TXT" || extensionSign == ".JPEG" || extensionSign == ".DOC")
                {
                    if (FileUploadVal.BlackListSign.Any(kv => hexSignature.StartsWith(kv.Value)))
                    {
                        return "FAILEDSIGN|The uploaded file format sign contains black listed file format sign values.";
                    }
                    //else if (FileUploadVal.ImageAndDocSign.Any(kv => hexSignature.StartsWith(kv.Value)))
                    //{
                    //    return "FAILEDSIGN|The uploaded file format sign is invalid based on the file format sign dictionary.";
                    //}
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
