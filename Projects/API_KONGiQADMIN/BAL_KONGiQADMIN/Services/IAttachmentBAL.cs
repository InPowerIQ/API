/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Usman S                             07-Apr-2025              		   Initial
          
------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_KONGiQADMIN.Models;

namespace BAL_KONGiQADMIN.Services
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
        string UpdateGrpAttInfo(DtoUpdateGrpAttInfoInModel dtoUpdateGrpAttInfoInModel);
        string DeleteAttachment(DtoDeleteAttachmentInModel dtoDeleteAttachmentInModel);
        Tuple<string, IEnumerable<DtoGetAttachmentZipOutModel>> GetAttachmentZip(DtoGetAttachmentZipInModel dtoGetAttachmentZipInModel);
        string ManageProfileImage(ManageProfileImageInModel manageProfileImageInModel);
        #endregion

        #region Portal_Attachment (Byte)
        public Tuple<string, DtoUploadPortalByteAttachmentOutModel> UploadPortalByteAttachment(DtoUploadPortalByteAttachmentInModel dtoUploadPortalByteAttachmentInModel);
        public Tuple<string, DtoDownloadPortalByteAttachmentOutModel> DownloadPortalByteAttachment(DtoDownloadPortalByteAttachmentInModel dtoDownloadPortalByteAttachmentInModel);
        Tuple<string, DtoGetPortalAttachmentOutModel> GetPortalAttachment(DtoGetPortalAttachmentInModel dtoGetPortalAttachmentInModel);

        #endregion
    }
}
