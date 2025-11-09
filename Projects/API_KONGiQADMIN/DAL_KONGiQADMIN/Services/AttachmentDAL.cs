/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Usman S                             07-Apr-2025              		   Initial
          
------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_KONGiQADMIN.AES_Services;
using DAL_KONGiQADMIN.Helpers;
using DAL_KONGiQADMIN.Models;
using DAL_KONGiQADMIN.OracleConnectionServices;
using Oracle.ManagedDataAccess.Client;
using System.Collections.ObjectModel;
using System.Data;
using System.Reflection;

namespace DAL_KONGiQADMIN.Services
{
    public class AttachmentDAL
    {
        #region GetAttachmentType Start
        public string GetAttTypeId(DtoGetAttTypeIdInModel dtoGetAttTypeIdInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                encryptKey = AESEncrypt.getEncryptKey(dtoGetAttTypeIdInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetAttTypeIdInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_ATT_TYPE_ID, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetAttTypeIdInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_ATT_TYP_CODE", OracleDbType.Varchar2).Value = dtoGetAttTypeIdInModel.AttTypCode;
                            oracleDB.oraCmd.Parameters.Add("retVal", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.ReturnValue;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraCmd.ExecuteNonQuery();
                            string resultAttTypID = oracleDB.oraCmd.Parameters["retVal"].Value.ToString();
                            string attid = "";
                            if (resultAttTypID != null || resultAttTypID != "")
                            {
                                message = aesEncrypt.ToEnc(resultAttTypID);
                            }
                        }
                    }
                }
                return message;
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
            DtoUploadByteAttachmentOutModel dtoUploadByteAttachmentOutModel = new DtoUploadByteAttachmentOutModel();
            string message = "", encryptKey = "";
            try
            {
                encryptKey = AESEncrypt.getEncryptKey(dtoUploadByteAttachmentInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracle = new OracleDB())
                    {
                        using (AESEncrypt objAESEncrypt = new AESEncrypt(encryptKey, dtoUploadByteAttachmentInModel.Token))
                        {
                            string ARCColumnName = dtoUploadByteAttachmentInModel.ARCColumnName.ToString();
                            oracle.oraCmd = new OracleCommand(Procedures.UPLOAD_BYTE_ATTACHMENT, oracle.oraCon);
                            oracle.oraCmd.BindByName = true;
                            oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracle.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2, 4000).Value = dtoUploadByteAttachmentInModel.Token;
                            oracle.oraCmd.Parameters.Add("P_FILE_NAME", OracleDbType.Varchar2, 60).Value = dtoUploadByteAttachmentInModel.FileName;
                            oracle.oraCmd.Parameters.Add("P_DESCRIPTION", OracleDbType.Varchar2, 60).Value = dtoUploadByteAttachmentInModel.FileSpec;
                            oracle.oraCmd.Parameters.Add("P_ATT_TYP_ID", OracleDbType.Int64).Value = objAESEncrypt.ToDec(dtoUploadByteAttachmentInModel.AttTypID);
                            oracle.oraCmd.Parameters.Add("P_RECEIVED_DATE", OracleDbType.Date).Value = dtoUploadByteAttachmentInModel.ReceivedDate == null ? null : Convert.ToDateTime(dtoUploadByteAttachmentInModel.ReceivedDate);
                            oracle.oraCmd.Parameters.Add("P_GRP_ATT_TYP_ID", OracleDbType.Int64).Value = dtoUploadByteAttachmentInModel.GrpAttTypID == null ? null : objAESEncrypt.ToDec(dtoUploadByteAttachmentInModel.GrpAttTypID.ToString());
                            oracle.oraCmd.Parameters.Add("P_CAMP_STU_ID", OracleDbType.Int64).Value = dtoUploadByteAttachmentInModel.StuID == null ? null : objAESEncrypt.ToDec(dtoUploadByteAttachmentInModel.StuID.ToString());
                            oracle.oraCmd.Parameters.Add("P_FILE_BYTE", OracleDbType.Blob).Value = dtoUploadByteAttachmentInModel.Filebyte;
                            oracle.oraCmd.Parameters.Add(ARCColumnName, OracleDbType.Int64).Value = objAESEncrypt.ToDec(dtoUploadByteAttachmentInModel.ARCColumnValue);
                            oracle.oraCmd.Parameters.Add("P_ATT_ID", OracleDbType.Int64).Direction = ParameterDirection.Output;
                            oracle.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 4000).Direction = ParameterDirection.Output;
                            oracle.oraCmd.CommandTimeout = 0;
                            oracle.oraCmd.ExecuteNonQuery();
                            message = oracle.oraCmd.Parameters["P_MESSAGE"].Value.ToString();

                            if (message == "SUCCESS")
                            {
                                dtoUploadByteAttachmentOutModel.AttID = objAESEncrypt.ToEnc(oracle.oraCmd.Parameters["P_ATT_ID"].Value.ToString());
                            }
                        }
                    }
                }
                return new Tuple<string, DtoUploadByteAttachmentOutModel>(message, dtoUploadByteAttachmentOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoUploadByteAttachmentInModel.Token);
                return null;
            }
        }

        public Tuple<string, DtoDownloadByteAttachmentOutModel> DownloadByteAttachment(DtoDownloadByteAttachmentInModel dtoDownloadByteAttachmentInModel)
        {
            DtoDownloadByteAttachmentOutModel dtoDownloadByteAttachmentOutModel = new DtoDownloadByteAttachmentOutModel();
            string message = "", encryptKey = "";
            try
            {
                encryptKey = AESEncrypt.getEncryptKey(dtoDownloadByteAttachmentInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracle = new OracleDB())
                    {
                        using (AESEncrypt aesObj = new AESEncrypt(encryptKey, dtoDownloadByteAttachmentInModel.Token))
                        {
                            oracle.oraCmd = new OracleCommand(Procedures.DOWNLOAD_BYTE_ATTACHMENT, oracle.oraCon);
                            oracle.oraCmd.BindByName = true;
                            oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracle.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2, 4000).Value = dtoDownloadByteAttachmentInModel.Token;
                            oracle.oraCmd.Parameters.Add("P_ATT_ID", OracleDbType.Int64).Value = dtoDownloadByteAttachmentInModel.AttID == null ? null : aesObj.ToDec(dtoDownloadByteAttachmentInModel.AttID.ToString());
                            oracle.oraCmd.Parameters.Add("P_FILE_NAME", OracleDbType.Varchar2, 4000).Direction = ParameterDirection.Output;
                            oracle.oraCmd.Parameters.Add("P_FILE_BYTE", OracleDbType.Blob).Direction = ParameterDirection.Output;
                            oracle.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 4000).Direction = ParameterDirection.Output;
                            oracle.oraCmd.CommandTimeout = 0;
                            oracle.oraCmd.ExecuteNonQuery();
                            message = oracle.oraCmd.Parameters["P_MESSAGE"].Value.ToString();

                            if (message == "SUCCESS")
                            {
                                Stream streamFile = (Stream)oracle.oraCmd.Parameters["P_FILE_BYTE"].Value;
                                AttachmentByte attachmentByte = new AttachmentByte();
                                byte[] bytes = attachmentByte.BufferedStream(streamFile);
                                dtoDownloadByteAttachmentOutModel.DownloadFileName = oracle.oraCmd.Parameters["P_FILE_NAME"].Value.ToString();
                                dtoDownloadByteAttachmentOutModel.DownloadByte = bytes;
                            }
                        }
                    }
                }
                return new Tuple<string, DtoDownloadByteAttachmentOutModel>(message, dtoDownloadByteAttachmentOutModel);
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
                string message = "";
                string encryptKey = "";
                encryptKey = AESEncrypt.getEncryptKey(dtoUpdateAttachmentDescInModel.Token);
                if (encryptKey != null)
                {

                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoUpdateAttachmentDescInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.UPDATE_ATT_DESC, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoUpdateAttachmentDescInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_ATT_ID", OracleDbType.Int64).Value = dtoUpdateAttachmentDescInModel.AttID == null ? null : aesEncrypt.ToDec(dtoUpdateAttachmentDescInModel.AttID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_DESCRIPTION", OracleDbType.Varchar2, 60).Value = dtoUpdateAttachmentDescInModel.FileSpec;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.ExecuteNonQuery();
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                        }
                    }
                }
                return message;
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
                string message = "";
                string encryptKey = "";
                encryptKey = AESEncrypt.getEncryptKey(dtoUpdateGrpAttInfoInModel.Token);
                if (encryptKey != null)
                {

                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoUpdateGrpAttInfoInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.UPDATE_GRP_ATT_INFO, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoUpdateGrpAttInfoInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_ATT_ID", OracleDbType.Int64).Value = dtoUpdateGrpAttInfoInModel.AttID == null ? null : aesEncrypt.ToDec(dtoUpdateGrpAttInfoInModel.AttID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_PTY_ID", OracleDbType.Int64).Value = dtoUpdateGrpAttInfoInModel.PtyID == null ? null : aesEncrypt.ToDec(dtoUpdateGrpAttInfoInModel.PtyID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_FILE_NAME", OracleDbType.Varchar2, 60).Value = dtoUpdateGrpAttInfoInModel.FileName;
                            oracleDB.oraCmd.Parameters.Add("P_ATT_TYP_ID", OracleDbType.Int64).Value = dtoUpdateGrpAttInfoInModel.AttTypID == null ? null : aesEncrypt.ToDec(dtoUpdateGrpAttInfoInModel.AttTypID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_STU_ID", OracleDbType.Int64).Value = dtoUpdateGrpAttInfoInModel.StuID == null ? null : aesEncrypt.ToDec(dtoUpdateGrpAttInfoInModel.StuID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_RECEIVED_DATE", OracleDbType.Date).Value = dtoUpdateGrpAttInfoInModel.ReceivedDate == null ? null : Convert.ToDateTime(dtoUpdateGrpAttInfoInModel.ReceivedDate);
                            oracleDB.oraCmd.Parameters.Add("P_GRP_ATT_TYP_ID", OracleDbType.Int64).Value = dtoUpdateGrpAttInfoInModel.GrpAttTypID == null ? null : aesEncrypt.ToDec(dtoUpdateGrpAttInfoInModel.GrpAttTypID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_STU_INS_INFO_ID", OracleDbType.Int64).Value = dtoUpdateGrpAttInfoInModel.StuInsInfoID == null ? null : aesEncrypt.ToDec(dtoUpdateGrpAttInfoInModel.StuInsInfoID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_DESCRIPTION", OracleDbType.Varchar2, 60).Value = dtoUpdateGrpAttInfoInModel.FileSpec;
                            oracleDB.oraCmd.Parameters.Add("P_FILE_BYTE", OracleDbType.Blob).Value = dtoUpdateGrpAttInfoInModel.Filebyte;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.ExecuteNonQuery();
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                        }
                    }
                }
                return message;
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
                string message = "";
                string encryptKey = "";
                encryptKey = AESEncrypt.getEncryptKey(dtoDeleteAttachmentInModel.Token);
                if (encryptKey != null)
                {

                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoDeleteAttachmentInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.DELETE_ATTACHMENT, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoDeleteAttachmentInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_ATT_ID", OracleDbType.Int64).Value = dtoDeleteAttachmentInModel.AttID == null ? null : aesEncrypt.ToDec(dtoDeleteAttachmentInModel.AttID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.ExecuteNonQuery();
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                        }
                    }
                }
                return message;
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoDeleteAttachmentInModel.Token);
                return null;
            }
        }

        public Tuple<string, IEnumerable<DtoGetAttachmentZipOutModel>> GetAttachmentZip(DtoGetAttachmentZipInModel dtoGetAttachmentZipInModel)
        {
            string splitatt_id = dtoGetAttachmentZipInModel.AttID;
            string[] attidlist = splitatt_id.Split(",");
            Byte[] downloadfile = null;
            Byte[] zipdownloadfile = null;
            var zipfileName = "";
            string filename = "";
            string encKey = "";
            byte[] file = null;
            DtoGetAttachmentZipOutModel dtoGetAttachmentZipOutModel1 = new DtoGetAttachmentZipOutModel();
            ICollection<DtoGetAttachmentZipOutModel> dtoGetAttachmentZipOutModel = new Collection<DtoGetAttachmentZipOutModel>();
            var random = String.Format(DateTime.Now.ToString("HHmmssffff"));
            try
            {
                encKey = AESEncrypt.getEncryptKey(dtoGetAttachmentZipInModel.Token);

                //  ZipOutputStream zipOutputStream = new ZipOutputStream(File.Create(zipfileName));
                foreach (string item in attidlist)
                {
                    var file1 = GetAttFile(encKey, dtoGetAttachmentZipInModel.Token, item);

                    dtoGetAttachmentZipOutModel.Add(new DtoGetAttachmentZipOutModel
                    {
                        OutFile = file1.Item2,
                        FileName = file1.Item1,
                        OutFileName = file1.Item1
                    });
                }

                return new Tuple<string, IEnumerable<DtoGetAttachmentZipOutModel>>("SUCCESS", dtoGetAttachmentZipOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetAttachmentZipInModel.Token);
                return null;
            }
        }

        private Tuple<string, byte[]> GetAttFile(string encKey, string Token, string attId)
        {
            string pmsg = "", filename = "";
            byte[] DownloadByte = null;
            try
            {
                using (OracleDB oracle = new OracleDB())
                {
                    using (AESEncrypt objAESEncrypt = new AESEncrypt(encKey, Token))
                    {
                        oracle.oraCmd = new OracleCommand(Procedures.DOWNLOAD_BYTE_ATTACHMENT, oracle.oraCon);
                        oracle.oraCmd.BindByName = true;
                        oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                        oracle.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = Token;
                        oracle.oraCmd.Parameters.Add("P_ATT_ID", OracleDbType.Int64).Value = objAESEncrypt.ToDec(attId);
                        oracle.oraCmd.Parameters.Add("P_FILE_NAME", OracleDbType.Varchar2, 4000).Direction = ParameterDirection.Output;
                        oracle.oraCmd.Parameters.Add("P_FILE_BYTE", OracleDbType.Blob).Direction = ParameterDirection.Output;
                        oracle.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                        oracle.oraCmd.CommandTimeout = 0;
                        oracle.oraCmd.ExecuteNonQuery();
                        pmsg = oracle.oraCmd.Parameters["P_MESSAGE"].Value.ToString();

                        if (pmsg == "SUCCESS")
                        {
                            Stream streamFile = (Stream)oracle.oraCmd.Parameters["P_FILE_BYTE"].Value;
                            AttachmentByte attachmentByte = new AttachmentByte();
                            byte[] bytes = attachmentByte.BufferedStream(streamFile);
                            filename = oracle.oraCmd.Parameters["P_FILE_NAME"].Value.ToString();
                            DownloadByte = bytes;
                        }
                    }
                }
                return new Tuple<string, byte[]>(filename, DownloadByte);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, Token);
                return null;
            }
        }

        public string ManageProfileImage(ManageProfileImageInModel manageProfileImageInModel)
        {
            try
            {
                string message = "";
                string encryptKey = AESEncrypt.getEncryptKey(manageProfileImageInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracle = new OracleDB())
                    {
                        using (AESEncrypt objAESEncrypt = new AESEncrypt(encryptKey, manageProfileImageInModel.Token))
                        {
                            oracle.oraCmd = new OracleCommand(Procedures.MNG_PROFILE_ATTACHMENTS, oracle.oraCon);
                            oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracle.oraCmd.BindByName = true;
                            oracle.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2, 4000).Value = manageProfileImageInModel.Token;
                            oracle.oraCmd.Parameters.Add("P_ATT_ID", OracleDbType.Int64).Value = manageProfileImageInModel.AttID == null ? null : objAESEncrypt.ToDec(manageProfileImageInModel.AttID);
                            oracle.oraCmd.Parameters.Add("P_PTY_ID", OracleDbType.Int64).Value = manageProfileImageInModel.PtyID == null ? null : objAESEncrypt.ToDec(manageProfileImageInModel.PtyID);
                            oracle.oraCmd.Parameters.Add("P_MODE", OracleDbType.Varchar2, 10).Value = manageProfileImageInModel.Mode;
                            oracle.oraCmd.Parameters.Add("P_FILE_BYTE", OracleDbType.Blob).Value = manageProfileImageInModel.FileByte == null ? null : manageProfileImageInModel.FileByte;
                            oracle.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 4000).Direction = ParameterDirection.Output;
                            oracle.oraCmd.ExecuteNonQuery();
                            message = oracle.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                        }
                    }
                }
                return message;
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
            DtoUploadPortalByteAttachmentOutModel dtoUploadPortalByteAttachmentOutModel = new DtoUploadPortalByteAttachmentOutModel();
            string message = "", encryptKey = "";
            try
            {
                encryptKey = AESEncrypt.getEncryptKey(dtoUploadPortalByteAttachmentInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracle = new OracleDB())
                    {
                        using (AESEncrypt objAESEncrypt = new AESEncrypt(encryptKey, dtoUploadPortalByteAttachmentInModel.Token))
                        {
                            oracle.oraCmd = new OracleCommand(Procedures.UPLOAD_PORT_BYTE_ATTACHMENT, oracle.oraCon);
                            oracle.oraCmd.BindByName = true;
                            oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracle.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2, 4000).Value = dtoUploadPortalByteAttachmentInModel.Token;
                            oracle.oraCmd.Parameters.Add("P_DESCRIPTION", OracleDbType.Varchar2, 60).Value = dtoUploadPortalByteAttachmentInModel.FileDesc;
                            oracle.oraCmd.Parameters.Add("P_FILE_BYTE", OracleDbType.Blob).Value = dtoUploadPortalByteAttachmentInModel.Filebyte;
                            oracle.oraCmd.Parameters.Add("P_PORT_ATT_TYP_ID", OracleDbType.Int64).Value = objAESEncrypt.ToDec(dtoUploadPortalByteAttachmentInModel.PortAttTypID);
                            oracle.oraCmd.Parameters.Add("P_PAY_HDR_ID", OracleDbType.Int64).Value = objAESEncrypt.ToDec(dtoUploadPortalByteAttachmentInModel.PayHdrID);
                            oracle.oraCmd.Parameters.Add("P_BIL_HDR_ID", OracleDbType.Int64).Value = objAESEncrypt.ToDec(dtoUploadPortalByteAttachmentInModel.BilHdrID);
                            oracle.oraCmd.Parameters.Add("P_PAY_TXN_ID", OracleDbType.Int64).Value = objAESEncrypt.ToDec(dtoUploadPortalByteAttachmentInModel.PayTxnID);
                            oracle.oraCmd.Parameters.Add("P_INJ_INC_ID", OracleDbType.Int64).Value = objAESEncrypt.ToDec(dtoUploadPortalByteAttachmentInModel.InjIncID);
                            oracle.oraCmd.Parameters.Add("P_PORT_ATT_ID", OracleDbType.Int64).Direction = ParameterDirection.Output;
                            oracle.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 4000).Direction = ParameterDirection.Output;
                            oracle.oraCmd.CommandTimeout = 0;
                            oracle.oraCmd.ExecuteNonQuery();
                            message = oracle.oraCmd.Parameters["P_MESSAGE"].Value.ToString();

                            if (message == "SUCCESS")
                            {
                                dtoUploadPortalByteAttachmentOutModel.PortAttID = objAESEncrypt.ToEnc(oracle.oraCmd.Parameters["P_PORT_ATT_ID"].Value.ToString());
                            }
                        }
                    }
                }
                return new Tuple<string, DtoUploadPortalByteAttachmentOutModel>(message, dtoUploadPortalByteAttachmentOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoUploadPortalByteAttachmentInModel.Token);
                return null;
            }
        }

        public Tuple<string, DtoDownloadPortalByteAttachmentOutModel> DownloadPortalByteAttachment(DtoDownloadPortalByteAttachmentInModel dtoDownloadPortalByteAttachmentInModel)
        {
            DtoDownloadPortalByteAttachmentOutModel dtoDownloadPortalByteAttachmentOutModel = new DtoDownloadPortalByteAttachmentOutModel();
            string message = "", encryptKey = "";
            try
            {
                encryptKey = AESEncrypt.getEncryptKey(dtoDownloadPortalByteAttachmentInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracle = new OracleDB())
                    {
                        using (AESEncrypt aesObj = new AESEncrypt(encryptKey, dtoDownloadPortalByteAttachmentInModel.Token))
                        {
                            oracle.oraCmd = new OracleCommand(Procedures.DOWNLOAD_PORT_BYTE_ATTACHMENT, oracle.oraCon);
                            oracle.oraCmd.BindByName = true;
                            oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracle.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2, 4000).Value = dtoDownloadPortalByteAttachmentInModel.Token;
                            oracle.oraCmd.Parameters.Add("P_PORT_ATT_ID", OracleDbType.Int64).Value = dtoDownloadPortalByteAttachmentInModel.PortAttID == null ? null : aesObj.ToDec(dtoDownloadPortalByteAttachmentInModel.PortAttID.ToString());
                            oracle.oraCmd.Parameters.Add("P_FILE_NAME", OracleDbType.Varchar2, 4000).Direction = ParameterDirection.Output;
                            oracle.oraCmd.Parameters.Add("P_FILE_BYTE", OracleDbType.Blob).Direction = ParameterDirection.Output;
                            oracle.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 4000).Direction = ParameterDirection.Output;
                            oracle.oraCmd.CommandTimeout = 0;
                            oracle.oraCmd.ExecuteNonQuery();
                            message = oracle.oraCmd.Parameters["P_MESSAGE"].Value.ToString();

                            if (message == "SUCCESS")
                            {
                                Stream streamFile = (Stream)oracle.oraCmd.Parameters["P_FILE_BYTE"].Value;
                                AttachmentByte attachmentByte = new AttachmentByte();
                                byte[] bytes = attachmentByte.BufferedStream(streamFile);
                                dtoDownloadPortalByteAttachmentOutModel.DownloadFileName = oracle.oraCmd.Parameters["P_FILE_NAME"].Value.ToString();
                                dtoDownloadPortalByteAttachmentOutModel.DownloadByte = bytes;
                            }
                        }
                    }
                }
                return new Tuple<string, DtoDownloadPortalByteAttachmentOutModel>(message, dtoDownloadPortalByteAttachmentOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoDownloadPortalByteAttachmentInModel.Token);
                return null;
            }
        }

        public Tuple<string, DtoGetPortalAttachmentOutModel> GetPortalAttachment(DtoGetPortalAttachmentInModel dtoGetPortalAttachmentInModel)
        {
            DtoGetPortalAttachmentOutModel dtoGetPortalAttachmentOutModel = new DtoGetPortalAttachmentOutModel();
            string encryptKey = "";
            string encKey = "", attchPath = "";
            string pmsg = "", Filename = "";
            try
            {
                encKey = AESEncrypt.getEncryptKey(dtoGetPortalAttachmentInModel.Token);
                if (encKey != "")
                {
                    using (OracleDB oracle = new OracleDB())
                    {
                        using (AESEncrypt objAESEncrypt = new AESEncrypt(encKey, dtoGetPortalAttachmentInModel.Token))
                        {
                            oracle.oraCmd = new OracleCommand(Procedures.GET_PORTAL_ATTACH, oracle.oraCon);
                            oracle.oraCmd.BindByName = true;
                            oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracle.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetPortalAttachmentInModel.Token;
                            oracle.oraCmd.Parameters.Add("P_DOC_ID", OracleDbType.Varchar2).Value = objAESEncrypt.ToDec(dtoGetPortalAttachmentInModel.DocID);
                            oracle.oraCmd.Parameters.Add("P_DOC_TYPE", OracleDbType.Varchar2).Value = dtoGetPortalAttachmentInModel.DocType;
                            oracle.oraCmd.Parameters.Add("P_FILE_NAME", OracleDbType.Varchar2, 4000).Direction = ParameterDirection.Output;
                            oracle.oraCmd.Parameters.Add("P_FILE_BYTE", OracleDbType.Blob).Direction = ParameterDirection.Output;
                            oracle.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracle.oraCmd.CommandTimeout = 0;
                            oracle.oraCmd.ExecuteNonQuery();
                            pmsg = oracle.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            Filename = oracle.oraCmd.Parameters["P_FILE_NAME"].Value.ToString();

                            if (pmsg == "SUCCESS")
                            {
                                Stream streamFile = (Stream)oracle.oraCmd.Parameters["P_FILE_BYTE"].Value;
                                AttachmentByte attachmentByte = new AttachmentByte();
                                byte[] bytes = attachmentByte.BufferedStream(streamFile);
                                dtoGetPortalAttachmentOutModel.OutFileName = oracle.oraCmd.Parameters["P_FILE_NAME"].Value.ToString();
                                dtoGetPortalAttachmentOutModel.OutFile = bytes;
                            }
                        }
                    }
                }
                return new Tuple<string, DtoGetPortalAttachmentOutModel>(pmsg, dtoGetPortalAttachmentOutModel);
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
