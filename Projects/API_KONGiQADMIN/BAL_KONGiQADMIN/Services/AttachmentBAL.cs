/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Nishanthi D	                            18-Feb-2025              		   Initial
          
------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_KONGiQADMIN.Helpers;
using DAL_KONGiQADMIN.Models;
using DAL_KONGiQADMIN.Services;

namespace BAL_KONGiQADMIN.Services
{
    public class AttachmentBAL : IAttachmentBAL
    {
        private AttachmentDAL _attachmentDAL;

        public AttachmentBAL()
        {
            _attachmentDAL = new AttachmentDAL();
        }       

        #region GetAttachmentType Start
        public string GetAttTypeId(DtoGetAttTypeIdInModel dtoGetAttTypeIdInModel)
        {
            try
            {
                return _attachmentDAL.GetAttTypeId(dtoGetAttTypeIdInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetAttTypeIdInModel.Token);
                return null;
            }
        }
        #endregion GetAttachmentType End

        #region Attachment (Byte)
        public Tuple<string, DtoUploadByteAttachmentOutModel> UploadByteAttachment(DtoUploadByteAttachmentInModel dtoUploadByteAttachmentInModel)
        {
            try
            {
                return _attachmentDAL.UploadByteAttachment(dtoUploadByteAttachmentInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoUploadByteAttachmentInModel.Token);
                return null;
            }
        }
        public Tuple<string, DtoDownloadByteAttachmentOutModel> DownloadByteAttachment(DtoDownloadByteAttachmentInModel dtoDownloadByteAttachmentInModel)
        {
            try
            {
                return _attachmentDAL.DownloadByteAttachment(dtoDownloadByteAttachmentInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoDownloadByteAttachmentInModel.Token);
                return null;
            }
        }
        public string UpdateAttachmentDesc(DtoUpdateAttachmentDescInModel dtoUpdateAttachmentDescInModel)
        {
            try
            {
                return _attachmentDAL.UpdateAttachmentDesc(dtoUpdateAttachmentDescInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoUpdateAttachmentDescInModel.Token);
                return null;
            }

        }
        public string UpdateGrpAttInfo(DtoUpdateGrpAttInfoInModel dtoUpdateGrpAttInfoInModel)
        {
            try
            {
                return _attachmentDAL.UpdateGrpAttInfo(dtoUpdateGrpAttInfoInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoUpdateGrpAttInfoInModel.Token);
                return null;
            }
        }
        public string DeleteAttachment(DtoDeleteAttachmentInModel dtoDeleteAttachmentInModel)
        {
            try
            {
                return _attachmentDAL.DeleteAttachment(dtoDeleteAttachmentInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoDeleteAttachmentInModel.Token);
                return null;
            }

        }
        public Tuple<string, IEnumerable<DtoGetAttachmentZipOutModel>> GetAttachmentZip(DtoGetAttachmentZipInModel dtoGetAttachmentZipInModel)
        {
            try
            {
                return _attachmentDAL.GetAttachmentZip(dtoGetAttachmentZipInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetAttachmentZipInModel.Token);
                return null;
            }
        }
        public string ManageProfileImage(ManageProfileImageInModel manageProfileImageInModel)
        {
            try
            {
                return _attachmentDAL.ManageProfileImage(manageProfileImageInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, manageProfileImageInModel.Token);
                return null;
            }
        }
        #endregion

        #region Portal_Attachment (Byte)
        public Tuple<string, DtoUploadPortalByteAttachmentOutModel> UploadPortalByteAttachment(DtoUploadPortalByteAttachmentInModel dtoUploadPortalByteAttachmentInModel)
        {
            try
            {
                return _attachmentDAL.UploadPortalByteAttachment(dtoUploadPortalByteAttachmentInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoUploadPortalByteAttachmentInModel.Token);
                return null;
            }
        }
        public Tuple<string, DtoDownloadPortalByteAttachmentOutModel> DownloadPortalByteAttachment(DtoDownloadPortalByteAttachmentInModel dtoDownloadPortalByteAttachmentInModel)
        {
            try
            {
                return _attachmentDAL.DownloadPortalByteAttachment(dtoDownloadPortalByteAttachmentInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoDownloadPortalByteAttachmentInModel.Token);
                return null;
            }
        }
        public Tuple<string, DtoGetPortalAttachmentOutModel> GetPortalAttachment(DtoGetPortalAttachmentInModel dtoGetPortalAttachmentInModel)
        {
            try
            {
                return _attachmentDAL.GetPortalAttachment(dtoGetPortalAttachmentInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetPortalAttachmentInModel.Token);
                return null;
            }
        }
        #endregion

    }
}
