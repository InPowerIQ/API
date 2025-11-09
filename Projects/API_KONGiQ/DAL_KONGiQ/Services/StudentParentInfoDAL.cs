/*---------------------------------------------------------------------------------------------
Who                                     When                               What 
-----------------------------------------------------------------------------------------------
Yoseph Asir                  	        24-Feb-2025             		   Initial
-----------------------------------------------------------------------------------------------*/

using DAL_KONGiQ.AES_Services;
using DAL_KONGiQ.Helpers;
using DAL_KONGiQ.Models;
using DAL_KONGiQ.OracleConnectionServices;
using DAL_KONGiQ.PII_Services;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace DAL_KONGiQ.Services
{
    public class StudentParentInfoDAL
    {
        #region GetMyTrustedDevice Start

        public Tuple<string, IEnumerable<DtoGetTrustedDeviceOutModel>> GetMyTrustedDevice(DtoBaseInModel dtoBaseInModel, string deviceToken)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);
                string message = "";
                ICollection<DtoGetTrustedDeviceOutModel> dtoGetTrustedDeviceOutModel = new Collection<DtoGetTrustedDeviceOutModel>();
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_MY_TRUSTED_DEVICES, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoBaseInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_DEVICE_TOKEN", OracleDbType.Varchar2).Value = deviceToken;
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
                                    dtoGetTrustedDeviceOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                   select new DtoGetTrustedDeviceOutModel()
                                                                   {
                                                                       LastLoginDatetime = dr["last_login_datetime"] == DBNull.Value ? null : Convert.ToDateTime(dr["last_login_datetime"]),
                                                                       DeviceToken = dr["device_token"].ToString(),
                                                                       DeviceType = dr["device_type"].ToString(),
                                                                       DeviceModel = dr["device_model"].ToString(),
                                                                       DeviceName = dr["device_name"].ToString(),
                                                                       DeviceOS = dr["device_os"].ToString(),
                                                                   }).ToList();
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetTrustedDeviceOutModel>>(message, dtoGetTrustedDeviceOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        #endregion

        #region DeleteTrustedDevice Start

        public string DeleteTrustedDevice(DtoDeleteTrustedDeviceInModel dtoDeleteTrustedDeviceInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                encryptKey = AESEncrypt.getEncryptKey(dtoDeleteTrustedDeviceInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoDeleteTrustedDeviceInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.DEL_TRUSTED_DEVICES, oracleDB.oraCon);
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoDeleteTrustedDeviceInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_DEVICE_TOKEN", OracleDbType.Varchar2).Value = dtoDeleteTrustedDeviceInModel.DeviceToken;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraCmd.ExecuteNonQuery();
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                        }
                    }
                }
                return message;
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoDeleteTrustedDeviceInModel.Token);
                return null;
            }
        }

        #endregion

        #region MngMyContactInfo
        public Tuple<string, string> MngMyContactInfo(DtoMngMyContactInfoInModel dtoMngMyContactInfoInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoMngMyContactInfoInModel.Token);
                var piiKeys = AESEncrypt.getPIIKeys(dtoMngMyContactInfoInModel.Token);
                string message = "";
                string errorMsg = "";
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoMngMyContactInfoInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.MNG_MY_CONTACT_INFO, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoMngMyContactInfoInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_MODE", OracleDbType.Varchar2).Value = dtoMngMyContactInfoInModel.Mode.ToString();
                            oracleDB.oraCmd.Parameters.Add("P_PASSWORD", OracleDbType.Varchar2).Value = dtoMngMyContactInfoInModel.Password.ToString();
                            oracleDB.oraCmd.Parameters.Add("P_CONTACT_TYPE", OracleDbType.Varchar2).Value = dtoMngMyContactInfoInModel.ContactType.ToString();
                            oracleDB.oraCmd.Parameters.Add("P_CONTACT_INFO", OracleDbType.Varchar2).Value = dtoMngMyContactInfoInModel.ContactInfo.ToString();
                            oracleDB.oraCmd.Parameters.Add("P_OUT_MSG", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraCmd.ExecuteNonQuery();
                            errorMsg = oracleDB.oraCmd.Parameters["P_OUT_MSG"].Value.ToString();
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                        }
                    }
                }

                return new Tuple<string, string>(message, errorMsg == "null" ? "" : errorMsg);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoMngMyContactInfoInModel.Token);
                return null;
            }
        }
        #endregion

        #region ValMyTFACode
        public Tuple<string, string> ValMyTFACode(DtoValMyTFACodeInModel dtoValMyTFACodeInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoValMyTFACodeInModel.Token);
                var piiKeys = AESEncrypt.getPIIKeys(dtoValMyTFACodeInModel.Token);
                string message = "";
                string errorMsg = "";
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoValMyTFACodeInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.VAL_MY_TFA_CODE, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoValMyTFACodeInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_ACCESS_CODE", OracleDbType.Varchar2).Value = dtoValMyTFACodeInModel.AccessCode;
                            oracleDB.oraCmd.Parameters.Add("P_RESEND_FLAG", OracleDbType.Varchar2).Value = dtoValMyTFACodeInModel.Resendflag.ToString();
                            oracleDB.oraCmd.Parameters.Add("P_OUT_MSG", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraCmd.ExecuteNonQuery();
                            errorMsg = oracleDB.oraCmd.Parameters["P_OUT_MSG"].Value.ToString();
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();

                        }
                    }
                }

                return new Tuple<string, string>(message, errorMsg == "null" ? "" : errorMsg);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoValMyTFACodeInModel.Token);
                return null;
            }
        }
        #endregion

        #region SetStudent

        public string SetStudent(DtoSetStudentInModel dtoSetStudentInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoSetStudentInModel.Token);
                string message = "";
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoSetStudentInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.SET_APP_STUDENT, oracleDB.oraCon);
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoSetStudentInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_GRP_INS_ID", OracleDbType.Varchar2).Value = aesEncrypt.ToDec(dtoSetStudentInModel.GrpInsID);
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraCmd.ExecuteNonQuery();
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                        }
                    }
                }
                return message;
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoSetStudentInModel.Token);
                return null;
            }
        }

        #endregion

        #region GetParentStudentGuardian
        public Tuple<string, IEnumerable<DtoGetParentStudentGuardianOutModel>> GetParentStudentGuardian(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                IEnumerable<DtoGetParentStudentGuardianOutModel> dtoGetParentStudentGuardianOutModel = new Collection<DtoGetParentStudentGuardianOutModel>();
                encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);
                var piiKeys = AESEncrypt.getPIIKeys(dtoBaseInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_PARENT_STU_GUARD, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoBaseInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                            oracleDB.oraAdp.Fill(oracleDB.dt);
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            if (message == "SUCCESS")
                            {
                                using PIIEncryption pIIEncryption = new(piiKeys.browserPublicKey, dtoBaseInModel.Token);
                                if (oracleDB.dt.Rows.Count > 0)
                                {
                                    dtoGetParentStudentGuardianOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                           select new DtoGetParentStudentGuardianOutModel()
                                                                           {
                                                                               GrpName = dr["grp_name"].ToString(),
                                                                               ParGuarID = dr["par_guar_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["par_guar_id"].ToString()),
                                                                               ParStuAccessID = dr["par_stu_access_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["par_stu_access_id"].ToString()),
                                                                               StudentName = pIIEncryption.ToPIIEnc(dr["student_name"].ToString()),
                                                                               StuID = dr["stu_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["stu_id"].ToString()),
                                                                               GrpID = dr["grp_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["grp_id"].ToString()),
                                                                               GrpInsID = dr["grp_ins_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["grp_ins_id"].ToString()),
                                                                               ApprovedFlag = dr["approved_flag"].ToString(),
                                                                               Age = dr["age"] == DBNull.Value ? null : Convert.ToInt64(dr["age"].ToString()),
                                                                               ParentApprovalReq = dr["parent_approval_req"].ToString(),
                                                                           }).ToList();

                                }
                            }

                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetParentStudentGuardianOutModel>>(message, dtoGetParentStudentGuardianOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        #endregion

        #region SetGrpStudent

        public string SetGrpStudent(DtoSetStudentInModel dtoSetStudentInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoSetStudentInModel.Token);
                string message = "";
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoSetStudentInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.SET_GRP_STUDENT, oracleDB.oraCon);
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoSetStudentInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_GRP_INS_ID", OracleDbType.Varchar2).Value = aesEncrypt.ToDec(dtoSetStudentInModel.GrpInsID);
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraCmd.ExecuteNonQuery();
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                        }
                    }
                }
                return message;
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoSetStudentInModel.Token);
                return null;
            }
        }

        #endregion
    }
}
