using DAL_KONGiQ.AES_Services;
using DAL_KONGiQ.Helpers;
using DAL_KONGiQ.Models;
using DAL_KONGiQ.OracleConnectionServices;
using DAL_KONGiQ.PII_Services;
using Microsoft.AspNetCore.Http;
using Oracle.ManagedDataAccess.Client;
using System.Collections.ObjectModel;
using System.Data;

namespace DAL_KONGiQ.Services
{
    public class InsuranceCardsDAL
    {
       
        #region GetStuInsCardDetails Start
        public Tuple<string, DtoGetInsuranceDetailsOutModel> GetStuInsCardDetails(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                ICollection<DtoGetStuInsCardDetailsOutModel> getStuInsCardDetailsOutModel = new Collection<DtoGetStuInsCardDetailsOutModel>();
                ICollection<DtoGetNexttDocScanDetailsOutModel> getNexttDocScanDetailsOutModel = new Collection<DtoGetNexttDocScanDetailsOutModel>();
                DtoGetInsuranceDetailsOutModel dtoGetInsuranceDetailsOutModel = new DtoGetInsuranceDetailsOutModel();
                string encryptKey = "";
                string message = "";

                encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);
                var piiKeys = AESEncrypt.getPIIKeys(dtoBaseInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_INS_CARD_DETAILS, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoBaseInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_OUT_INS_CARD_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_OUT_NEXTTDOC_CARD_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                            oracleDB.oraAdp.Fill(oracleDB.ds);
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            if (message == "SUCCESS")
                            {
                                if (oracleDB.ds.Tables.Count > 0)
                                {
                                    if (oracleDB.ds.Tables[0].Rows.Count > 0)
                                    {
                                        using PIIEncryption pIIEncryption = new(piiKeys.browserPublicKey, dtoBaseInModel.Token);
                                        getStuInsCardDetailsOutModel = (from DataRow dr in oracleDB.ds.Tables[0].Rows
                                                             select new DtoGetStuInsCardDetailsOutModel()
                                                             {
                                                                 InsuranceCarrierDesc = dr["insurance_carrier"] == DBNull.Value ? null : dr["insurance_carrier"].ToString(),
                                                                 SubscriberName = dr["subscriber_name"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(dr["subscriber_name"].ToString()),
                                                                 InsuranceCategory = dr["insurance_category"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(dr["insurance_category"].ToString()),
                                                                 PolicyNumber = dr["policy_number"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(dr["policy_number"].ToString()),
                                                                 EffDate = dr["effective_date"] == DBNull.Value ? null : Convert.ToDateTime(dr["effective_date"].ToString()),
                                                                 ExpDate = dr["expiration_date"] == DBNull.Value ? null : Convert.ToDateTime(dr["expiration_date"].ToString()),
                                                                 FrontAttID = dr["att_front_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["att_front_id"].ToString()),
                                                                 BackAttID = dr["att_back_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["att_back_id"].ToString()),                                                                 
                                                             }).ToList();
                                    }
                                    if (oracleDB.ds.Tables[1].Rows.Count > 0)
                                    {
                                        using PIIEncryption pIIEncryption = new(piiKeys.browserPublicKey, dtoBaseInModel.Token);
                                        getNexttDocScanDetailsOutModel = (from DataRow dr in oracleDB.ds.Tables[1].Rows
                                                                        select new DtoGetNexttDocScanDetailsOutModel()
                                                                        {
                                                                            NexttDocScanID = dr["nextt_doc_scan_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["nextt_doc_scan_id"].ToString()),
                                                                            StudentName = dr["student_name"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(dr["student_name"].ToString()),
                                                                            SchoolName = dr["school_name"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(dr["school_name"].ToString()),                                                                            
                                                                        }).ToList();
                                    }
                                }
                                dtoGetInsuranceDetailsOutModel.dtoGetStuInsCardDetailsOutModel = getStuInsCardDetailsOutModel.ToList();
                                dtoGetInsuranceDetailsOutModel.dtoGetNexttDocScanDetailsOutModel = getNexttDocScanDetailsOutModel.ToList();
                            }
                        }
                    }
                }
                else
                {
                    message = "UNAUTHORIZED";
                }
                return new Tuple<string, DtoGetInsuranceDetailsOutModel>(message, dtoGetInsuranceDetailsOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        #endregion GetStuInsCardDetails End

        #region GetNexttDocCardImage Start
        public Tuple<string, DtoGetNexttDocScanImageOutModel> GetNexttDocCardImage(DtoGetNexttDocScanImageInModel dtoGetNexttDocScanImageInModel)
        {
            try
            {
                string encryptKey = "";
                string message = "";
                DtoGetNexttDocScanImageOutModel dtoGetNexttDocScanImageOutModel = new DtoGetNexttDocScanImageOutModel();
                encryptKey = AESEncrypt.getEncryptKey(dtoGetNexttDocScanImageInModel.Token);

                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetNexttDocScanImageInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_NEXTT_DOC_IMAGE, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetNexttDocScanImageInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_NEXTT_DOC_SCAN_ID", OracleDbType.Varchar2).Value = aesEncrypt.ToDec(dtoGetNexttDocScanImageInModel.NexttDocScanID);
                            oracleDB.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                            oracleDB.oraAdp.Fill(oracleDB.dt);
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            if (message == "SUCCESS")
                            {
                                if (oracleDB.dt.Rows.Count > 0)
                                {
                                    if (oracleDB.dt.Rows[0]["front_image"] != DBNull.Value)
                                    {
                                        dtoGetNexttDocScanImageOutModel.IDCardFront = (oracleDB.dt.Rows[0]["front_image"].ToString());
                                    }
                                    if (oracleDB.dt.Rows[0]["back_image"] != DBNull.Value)
                                    {
                                        dtoGetNexttDocScanImageOutModel.IDCardBack = (oracleDB.dt.Rows[0]["back_image"].ToString());
                                    }
                                }
                            }
                        }
                    }
                }
                return new Tuple<string,DtoGetNexttDocScanImageOutModel>(message, dtoGetNexttDocScanImageOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetNexttDocScanImageInModel.Token);
                return null;
            }
        }

        #endregion GetNexttDocCardImage End

        #region MngNexttDocScanImage
        public string MngNexttDocScanImage(DtoMngNexttDocScanImageInModel dtoMngNexttDocScanImageInModel,string ipAddress, string UserAgent)
        {
            try
            {                
                string message = "";
                string encryptKey = "";
                encryptKey = AESEncrypt.getEncryptKey(dtoMngNexttDocScanImageInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoMngNexttDocScanImageInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.MNG_INS_CARD_IMAGE, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoMngNexttDocScanImageInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_STUDENT_NAME", OracleDbType.Varchar2).Value = dtoMngNexttDocScanImageInModel.StudentName;
                            oracleDB.oraCmd.Parameters.Add("P_SCHOOL_NAME", OracleDbType.Varchar2).Value = dtoMngNexttDocScanImageInModel.SchoolName;
                            oracleDB.oraCmd.Parameters.Add("P_STUDENT_ID", OracleDbType.Varchar2).Value = dtoMngNexttDocScanImageInModel.StudentID;
                            oracleDB.oraCmd.Parameters.Add("P_IMAGE_TYPE", OracleDbType.Varchar2).Value = dtoMngNexttDocScanImageInModel.ImageType;
                            oracleDB.oraCmd.Parameters.Add("P_FRONT_IMAGE", OracleDbType.Clob).Value = dtoMngNexttDocScanImageInModel.FrontImage;
                            oracleDB.oraCmd.Parameters.Add("P_BACK_IMAGE", OracleDbType.Clob).Value = dtoMngNexttDocScanImageInModel.BackImage;
                            oracleDB.oraCmd.Parameters.Add("P_USER_HOST_ADDRESS", OracleDbType.Varchar2).Value = ipAddress;                           
                            oracleDB.oraCmd.Parameters.Add("P_USER_AGENT", OracleDbType.Varchar2).Value = UserAgent + " | " + dtoMngNexttDocScanImageInModel.ImageDetails;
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
                LogService.AddLog(ex, dtoMngNexttDocScanImageInModel.Token);
                return null;
            }
        }

        #endregion MngNexttDocScanImage 
    }
}
