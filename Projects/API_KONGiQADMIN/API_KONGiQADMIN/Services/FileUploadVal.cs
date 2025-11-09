/*------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Thangadurai A                      21-Feb-2025                        Initial
------------------------------------------------------------------------------------------------------------------------------------------------------*/
namespace API_KONGiQADMIN.Services
{
    public class FileUploadVal
    {
        private static readonly IConfiguration _configuration;

        public const ulong kb = 1024;
        public const ulong mb = kb * kb;
        static FileUploadVal()
        {
            INPQXMLUPLOADONLY = new string[] { ".XML" };
            INPQIMGUPLOAD = new string[] { ".JPEG", ".JPG", ".PNG" };
            INPQDOCUPLOAD = new string[] { ".BMP", ".CSV", ".DOC", ".DOCX", ".HTM", ".JPG", ".JPEG", ".PDF", ".PNG", ".TIF", ".TXT", ".XLS", ".XLSX", ".XLT", ".XML", ".XPS" };
            INPQACADOCUPLOAD = new string[] { ".XLS", ".XLSX" };
            INPQAUDUPLOAD = new string[] { ".WAV" };
            INPQACATXTUPLOAD = new string[] { ".TXT" };
            INPQVIDEOUPLOAD = new string[] { ".MOV", ".MP4" };
            INPQALLUPLOAD = new string[] { ".BMP", ".CSV", ".DOC", ".DOCX", ".HTM", ".JPG", ".JPEG", ".PDF", ".PNG", ".TIF", ".TXT", ".XLS", ".XLSX", ".XLT", ".XML", ".XPS", ".WAV", ".MOV", ".MP4" };
            _configuration = new ConfigurationBuilder()
           .AddJsonFile("appsettings.json")
           .Build();
            INPQXMLFILESIZE = 2 * mb;
            INPQIMGFILESIZE = Convert.ToUInt64(_configuration["TargetImageFileByteSize"]);
            INPQPROFILEIMGSIZE = Convert.ToUInt64(_configuration["TargetProfileImageByteSize"]);
            INPQIMGATTSIZE = Convert.ToUInt64(_configuration["ImageAttachmentSizeLimitInBytes"]);
            INPQFILEATTSIZE = Convert.ToUInt64(_configuration["FileAttachmentSizeLimitInBytes"]);
            INPQVIDEOATTSIZE = Convert.ToUInt64(_configuration["VideoAttachmentSizeLimitInBytes"]);
            INPQDOCFILESIZE = 2 * mb;
            INPQACADOCFILESIZE = 2 * mb;
            INPQAUDFILESIZE = 1 * mb;
            INPQACATXTFILESIZE = 2 * mb;
            INPQVIDEOFILESIZE = 5 * mb;
            XMLUPLOAD = "XML";
            IMGUPLOAD = "BMP, DIB, GIF, ICO, JFIF, JPE, JPEG, JPG, PNG, TIF, TIFF";
            DOCUPLOAD = "BMP, CSV, DOC, DOCX, HTM, JPG, JPEG, PDF, PNG, TIF, TXT, XLS, XLSX, XLT, XML, XPS";
            ACADOCUPLOAD = "XLS, XLSX";
            AUDUPLOAD = "WAV";
            ACATXTUPLOAD = "TXT";
            ALLUPLOAD = "BMP, CSV, DOC, DOCX, HTM, JPG, JPEG, PDF, PNG, TIF, TXT, XLS, XLSX, XLT, XML, XPS, WAV, MOV, MP4";
            VIDEOUPLOAD = "MOV, MP4";
            XMLFILESIZE = "2 MB";
            IMGFILESIZE = _configuration["ImageFileSize"];
            PROFILEIMGSIZE = _configuration["ProfileImageSize"];
            IMGATTSIZE = _configuration["ImageAttachmentSizeLimit"];
            FILEATTSIZE = _configuration["FileAttachmentSizeLimit"];
            VIDEOATTSIZE = _configuration["VideoAttachmentSizeLimit"];
            VIDEOFILESIZE = "5 MB";
            AUDFILESIZE = "1 MB";
            DOCANDTXTFILESIZE = "2 MB";
            ImageOnlySign = new Dictionary<string, string>()
            {
                { ".JPEG", "FF D8 FF" },
                { ".JPG", "FF D8 FF" },
                { ".PNG", "89 50 4E 47" }
            };

            DocOnlySign = new Dictionary<string, string>()
             {
                { ".CSV", "43 53 56" },
                { ".DOC", "D0 CF 11 E0" },
                { ".DOCX", "50 4B 03 04" },
                { ".HTM", "3C 21 44 4F" },
                { ".PDF", "25 50 44 46" },
                { ".TXT", "NA" },
                { ".XLS", "D0 CF 11 E0" },
                { ".XLSX", "50 4B 03 04" },
                { ".XLT", "D0 CF 11 E0" },
                { ".XPS", "50 4B 03 04" }
             };

            ImageAndDocSign = new Dictionary<string, string>()
             {
                { ".BMP", "42 4D" },
                { ".CSV", "43 53 56" },
                { ".DIB", "43 53 56" },
                { ".DOC", "D0 CF 11 E0" },
                { ".DOCX", "50 4B 03 04" },
                { ".GIF", "47 49 46" },
                { ".HTM", "3C 21 44 4F" },
                { ".ICO", "00 00 01 00" },
                { ".JFIF", "FF D8 FF" },
                { ".JPE", "FF D8 FF" },
                { ".JPEG", "FF D8 FF" },
                { ".JPG", "FF D8 FF" },
                { ".PDF", "25 50 44 46" },
                { ".PNG", "89 50 4E 47" },
                { ".TIF", "49 49 2A 00" },
                { ".TIFF", "49 49 2A 00" },
                { ".TXT", "NA" },
                { ".XLS", "D0 CF 11 E0" },
                { ".XLSX", "50 4B 03 04" },
                { ".XLT", "D0 CF 11 E0" },
                { ".XPS", "50 4B 03 04" }
             };
            BlackListSign = new Dictionary<string, string>
            {
                { ".EXE", "4D 5A" },          // Executable file
                { ".DLL", "4D 5A" },          // Dynamic Link Library
                { ".ZIP", "50 4B 03 04" },    // ZIP archive
                { ".RAR", "52 61 72" },       // RAR archive
                { ".JS", "EF BB BF 2F 2A" },  // JavaScript file
                { ".APK", "50 4B 03 04" },    // Android Package file
                { ".JAR", "50 4B 03 04" },    // Java Archive file               
            };
        }
        public static readonly string[] INPQXMLUPLOADONLY;
        public static readonly string[] INPQIMGUPLOAD;
        public static readonly string[] INPQDOCUPLOAD;
        public static readonly string[] INPQACADOCUPLOAD;
        public static readonly string[] INPQVIDEOUPLOAD;
        public static readonly string[] INPQAUDUPLOAD;
        public static readonly string[] INPQACATXTUPLOAD;
        public static readonly string[] INPQALLUPLOAD;

        public static readonly ulong INPQXMLFILESIZE;
        public static readonly ulong INPQIMGFILESIZE;
        public static readonly ulong INPQPROFILEIMGSIZE;
        public static readonly ulong INPQIMGATTSIZE;
        public static readonly ulong INPQFILEATTSIZE;
        public static readonly ulong INPQVIDEOATTSIZE;
        public static readonly ulong INPQDOCFILESIZE;
        public static readonly ulong INPQACADOCFILESIZE;
        public static readonly ulong INPQVIDEOFILESIZE;
        public static readonly ulong INPQAUDFILESIZE;
        public static readonly ulong INPQACATXTFILESIZE;

        public static readonly string XMLUPLOAD;
        public static readonly string IMGUPLOAD;
        public static readonly string DOCUPLOAD;
        public static readonly string ACADOCUPLOAD;
        public static readonly string AUDUPLOAD;
        public static readonly string ACATXTUPLOAD;
        public static readonly string VIDEOUPLOAD;
        public static readonly string ALLUPLOAD;

        public static readonly string XMLFILESIZE;
        public static readonly string IMGFILESIZE;
        public static readonly string PROFILEIMGSIZE;
        public static readonly string IMGATTSIZE;
        public static readonly string FILEATTSIZE;
        public static readonly string VIDEOATTSIZE;
        public static readonly string VIDEOFILESIZE;
        public static readonly string AUDFILESIZE;
        public static readonly string DOCANDTXTFILESIZE;

        public static readonly Dictionary<string, string> ImageOnlySign;
        public static readonly Dictionary<string, string> DocOnlySign;
        public static readonly Dictionary<string, string> ImageAndDocSign;
        public static readonly Dictionary<string, string> BlackListSign;



    }
}
