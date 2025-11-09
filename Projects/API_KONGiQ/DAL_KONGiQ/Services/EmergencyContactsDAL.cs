using DAL_KONGiQ.AES_Services;
using DAL_KONGiQ.Helpers;
using DAL_KONGiQ.Models;
using DAL_KONGiQ.OracleConnectionServices;
using DAL_KONGiQ.PII_Services;
using Oracle.ManagedDataAccess.Client;
using System.Collections.ObjectModel;
using System.Data;
using System.Reflection;

namespace DAL_KONGiQ.Services
{
    public class EmergencyContactsDAL
    {
        #region GetEmergencyInfo
        public Tuple<string, IEnumerable<DtoGetEmergencyInfoOutModel>> GetEmergencyInfo(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string encKey = "";
                string pmsg = "";
                var piiKeys = AESEncrypt.getPIIKeys(dtoBaseInModel.Token);
                ICollection<DtoGetEmergencyInfoOutModel> getEmergencyInfoOutModel = new Collection<DtoGetEmergencyInfoOutModel>();
                encKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);
                if (encKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encKey, dtoBaseInModel.Token))
                        {
                            using (PIIEncryption pIIEncryption = new PIIEncryption(piiKeys.browserPublicKey, dtoBaseInModel.Token))
                            {
                                oracleDB.oraCmd = new OracleCommand(Procedures.GET_EMERGENCY_CONTACT, oracleDB.oraCon);
                                oracleDB.oraCmd.BindByName = true;
                                oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                                oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoBaseInModel.Token;
                                oracleDB.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                                oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                                oracleDB.oraCmd.CommandTimeout = 0;
                                oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                                oracleDB.oraAdp.Fill(oracleDB.dt);
                                pmsg = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                                if (pmsg == "SUCCESS")
                                {
                                    if (oracleDB.dt.Rows.Count > 0)
                                    {
                                        getEmergencyInfoOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                    select new DtoGetEmergencyInfoOutModel()
                                                                    {
                                                                        StuEmerContactID = dr["stu_emer_contact_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["stu_emer_contact_id"].ToString()),
                                                                        ContactName = dr["contact_name"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(dr["contact_name"].ToString()),
                                                                        ContactRelation = dr["contact_relation"] == DBNull.Value ? null : dr["contact_relation"].ToString(),
                                                                        HomePhone = dr["home_phone"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(dr["home_phone"].ToString()),
                                                                        CellPhone = dr["cell_phone"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(dr["cell_phone"].ToString()),
                                                                        WorkPhone = dr["work_phone"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(dr["work_phone"].ToString()),
                                                                    }).ToList();
                                    }
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetEmergencyInfoOutModel>>(pmsg, getEmergencyInfoOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion GetEmergencyInfo 

        #region MngEmergencyInfo
        public  string MngEmergencyInfo(DtoMngEmergencyInfoInModel dtoMngEmergencyInfoInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                encryptKey = AESEncrypt.getEncryptKey(dtoMngEmergencyInfoInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoMngEmergencyInfoInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.MNG_EMERGENCY_CONTACTS, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoMngEmergencyInfoInModel.Token;                            
                            oracleDB.oraCmd.Parameters.Add("P_MODE", OracleDbType.Varchar2).Value = dtoMngEmergencyInfoInModel.Mode;
                            oracleDB.oraCmd.Parameters.Add("P_CONTACT_NAME", OracleDbType.Varchar2).Value = dtoMngEmergencyInfoInModel.ContactName;
                            oracleDB.oraCmd.Parameters.Add("P_CONTACT_RELATION", OracleDbType.Varchar2).Value = dtoMngEmergencyInfoInModel.ContactRelation;
                            oracleDB.oraCmd.Parameters.Add("P_CELL_PHONE", OracleDbType.Varchar2).Value = dtoMngEmergencyInfoInModel.CellPhone;
                            OracleParameter EmerConID = new OracleParameter("P_STU_EMER_CONTACT_ID", OracleDbType.Int64);
                            EmerConID.Direction = ParameterDirection.InputOutput;
                            oracleDB.oraCmd.Parameters.Add(EmerConID);
                            EmerConID.Value = dtoMngEmergencyInfoInModel.StuEmerContactID == "" ? null : aesEncrypt.ToDec(dtoMngEmergencyInfoInModel.StuEmerContactID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.ExecuteNonQuery();
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                        }
                    }
                }
                return new string (message);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoMngEmergencyInfoInModel.Token);
                return null;
            }
        }

        #endregion MngEmergencyInfo 
    }
}
