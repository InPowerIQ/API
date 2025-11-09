/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Thangadurai A                        19-Feb-2025                        Initial
          
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_KONGiQ.Models;

namespace BAL_KONGiQ.Services
{
    public interface IAttachmentBAL
    {
        #region GetAttachmentType Start
        string GetAttTypeId(DtoGetAttTypeIdInModel dtoGetAttTypeIdInModel);

        #endregion GetAttachmentType End

        #region Attachment (Byte)
        public Tuple<string, DtoUploadByteAttachmentOutModel> UploadByteAttachment(DtoUploadByteAttachmentInModel dtoUploadByteAttachmentInModel);
        public Tuple<string, DtoDownloadByteAttachmentOutModel> DownloadByteAttachment(DtoDownloadByteAttachmentInModel dtoDownloadByteAttachmentInModel);
        string UpdateAttachmentDesc(DtoUpdateAttachmentDescInModel dtoUpdateAttachmentDescInModel);
        string DeleteAttachment(DtoDeleteAttachmentInModel dtoDeleteAttachmentInModel);
        Tuple<string, IEnumerable<DtoGetAttachmentZipOutModel>> GetAttachmentZip(DtoGetAttachmentZipInModel dtoGetAttachmentZipInModel);

        #endregion

        #region Portal_Attachment (Byte)
        public Tuple<string, DtoUploadPortalByteAttachmentOutModel> UploadPortalByteAttachment(DtoUploadPortalByteAttachmentInModel dtoUploadPortalByteAttachmentInModel);
        public Tuple<string, DtoDownloadPortalByteAttachmentOutModel> DownloadPortalByteAttachment(DtoDownloadPortalByteAttachmentInModel dtoDownloadPortalByteAttachmentInModel);
        Tuple<string, DtoGetPortalAttachmentOutModel> GetPortalAttachment(DtoGetPortalAttachmentInModel dtoGetPortalAttachmentInModel);
        #endregion
    }
}
