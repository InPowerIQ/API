/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Usman S	                            07-Apr-2025              		   Initial
          
------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_KONGiQADMIN.Helpers;
using System.ComponentModel.DataAnnotations;

namespace DAL_KONGiQADMIN.Models
{
    #region GetAttachmentType Start
    public class DtoGetAttTypeIdInModel : DtoBaseInModel
    {
        [INPQStringLength(10)]
        public string? AttTypCode { get; set; }
    }
    #endregion GetAttachmentType End

    #region Byte Attachment
    public class DtoUploadByteAttachmentInModel : DtoBaseInModel
    {
        [INPQStringLength(60)]
        [AntiXssText]
        public string? FileName { get; set; }

        [INPQStringLength(200)]
        [AntiXssText]
        public string? FileSpec { get; set; }

        [IDORStrLength]
        public string? AttTypID { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? ReceivedDate { get; set; }

        [IDORStrLength]
        public string? GrpAttTypID { get; set; }
        [IDORStrLength]
        public string? StuID { get; set; }

        public byte[] Filebyte { get; set; }

        [INPQStringLength(35)]
        public string? ARCColumnName { get; set; }

        [IDORStrLength]
        public string? ARCColumnValue { get; set; }

        [INPQStringLength(35)]
        public string? FileType { get; set; }
    }

    public class DtoUploadByteAttachmentOutModel
    {
        [IDORStrLength]
        public string? AttID { get; set; }
    }

    public class DtoDownloadByteAttachmentInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? AttID { get; set; }
    }

    public class DtoDownloadByteAttachmentOutModel
    {
        [StringLength(200)]
        public string? DownloadFileName { get; set; }
        public byte[]? DownloadByte { get; set; }
    }

    public class DtoUpdateAttachmentDescInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? AttID { get; set; }

        [INPQStringLength(200)]
        [AntiXssText]
        public string? FileSpec { get; set; }
    }

    public class DtoUpdateGrpAttInfoInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? AttID { get; set; }

        [IDORStrLength]
        public string? PtyID { get; set; }

        [INPQStringLength(60)]
        [AntiXssText]
        public string? FileName { get; set; }

        [IDORStrLength]
        public string? AttTypID { get; set; }

        [IDORStrLength]
        public string? StuID { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? ReceivedDate { get; set; }

        [IDORStrLength]
        public string? GrpAttTypID { get; set; }

        [IDORStrLength]
        public string? StuInsInfoID { get; set; }

        [INPQStringLength(200)]
        [AntiXssText]
        public string? FileSpec { get; set; }

        public byte[]? Filebyte { get; set; }
    }

    public class DtoDeleteAttachmentInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? AttID { get; set; }
    }

    public class DtoGetAttachmentZipInModel : DtoBaseInModel
    {
        [INPQRequired]
        [StringLength(int.MaxValue)]
        public string? AttID { get; set; }
    }
    public class DtoGetAttachmentZipOutModel
    {
        public Byte[]? OutFile { get; set; }

        [StringLength(150)]
        public string? FileName { get; set; }

        [StringLength(150)]
        public string? OutFileName { get; set; }
    }

    public class ManageProfileImageInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? AttID { get; set; }

        [IDORStrLength]
        public string? PtyID { get; set; }


        [StringLength(10)]
        public string? Mode { get; set; }

        public byte[]? FileByte { get; set; }
    }
    #endregion

    #region Portal_Attachment
    public class DtoUploadPortalByteAttachmentInModel : DtoBaseInModel
    {
        [INPQStringLength(200)]
        [AntiXssText]
        public string? FileDesc { get; set; }
        public byte[]? Filebyte { get; set; }
        [IDORStrLength]
        public string? PortAttTypID { get; set; }
        [IDORStrLength]
        public string? PayHdrID { get; set; }
        [IDORStrLength]
        public string? BilHdrID { get; set; }
        [IDORStrLength]
        public string? PayTxnID { get; set; }
        [IDORStrLength]
        public string? InjIncID { get; set; }
    }

    public class DtoUploadPortalByteAttachmentOutModel
    {
        [IDORStrLength]
        public string? PortAttID { get; set; }
    }

    public class DtoDownloadPortalByteAttachmentInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? PortAttID { get; set; }
    }

    public class DtoDownloadPortalByteAttachmentOutModel
    {
        [StringLength(200)]
        public string? DownloadFileName { get; set; }
        public byte[]? DownloadByte { get; set; }
    }

    public class DtoGetPortalAttachmentInModel : DtoBaseInModel
    {
        [INPQRequired]
        [IDORStrLength]
        public string? DocID { get; set; }

        [INPQStringLength(150)]
        [INPQRequired]
        [AntiXssText]
        public string? DocType { get; set; }
    }

    public class DtoGetPortalAttachmentOutModel
    {
        public byte[]? OutFile { get; set; }

        [StringLength(200)]
        public string? OutFileName { get; set; }
    }
    #endregion
}
