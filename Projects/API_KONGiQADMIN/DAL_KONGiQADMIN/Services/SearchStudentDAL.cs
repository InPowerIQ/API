/* ----------------------------------------------------------------------------------------------------------------------------------------------------------
Who                             When                            What
------------------------------------------------------------------------------------------------------------------------------------------------------------
Usman S                        09-Apr-2025                     Initial
------------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_KONGiQADMIN.AES_Services;
using DAL_KONGiQADMIN.Helpers;
using DAL_KONGiQADMIN.Models;
using DAL_KONGiQADMIN.OracleConnectionServices;
using DAL_KONGiQADMIN.PII_Services;
using Oracle.ManagedDataAccess.Client;
using System.Collections.ObjectModel;
using System.Data;


namespace DAL_KONGiQADMIN.Services
{
    public class SearchStudentDAL
    {
        public Tuple<string, IEnumerable<DtoSearchStudentOutModel>> GetSearchStudent(DtoSearchStudentInModel dtoSearchStudentInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoSearchStudentInModel.Token);
                var piiKeys = AESEncrypt.getPIIKeys(dtoSearchStudentInModel.Token);
                string message = "";
                ICollection<DtoSearchStudentOutModel> dtoSearchStudentOutModel = new Collection<DtoSearchStudentOutModel>();

                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoSearchStudentInModel.Token))
                        {
                            using (PIIEncryption pIIEncryption = new(piiKeys.browserPublicKey, dtoSearchStudentInModel.Token))
                            {

                                oracleDB.oraCmd = new OracleCommand(Procedures.GET_MY_ATHLETES, oracleDB.oraCon);
                                oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                                oracleDB.oraCmd.BindByName = true;
                                oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoSearchStudentInModel.Token;
                                oracleDB.oraCmd.Parameters.Add("P_STU_STATUS", OracleDbType.Varchar2).Value = dtoSearchStudentInModel.StuStatus;
                                if (dtoSearchStudentInModel.AdditionalActionType != null)
                                {
                                    oracleDB.oraCmd.Parameters.Add("P_ADDL_ACTION_TYPE", OracleDbType.Varchar2).Value = dtoSearchStudentInModel.AdditionalActionType;
                                }
                                oracleDB.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                                oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 4000).Direction = ParameterDirection.Output;
                                oracleDB.oraCmd.CommandTimeout = 0;
                                oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                                oracleDB.oraAdp.Fill(oracleDB.dt);
                                message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                                if (message == "SUCCESS")
                                {
                                    if (oracleDB.dt.Rows.Count > 0)
                                    {
                                        dtoSearchStudentOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                    select new DtoSearchStudentOutModel()
                                                                    {
                                                                        StuID = dr["stu_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["stu_id"].ToString()),
                                                                        PtyID = dr["pty_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["pty_id"].ToString()),
                                                                        GrpInsID = dr["grp_ins_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["grp_ins_id"].ToString()),
                                                                        SportID = dr["sport_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["sport_id"].ToString()),
                                                                        StudentID = dr["student_id"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(dr["student_id"].ToString()),
                                                                        StudentName = dr["student_name"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(dr["student_name"].ToString()),                                                                   
                                                                        SportsDesc = dr["sports_des"].ToString(),
                                                                        CSSClass = dr["css_class"].ToString(),
                                                                        SelectedFlag = dr["Selected_Flag"].ToString()
                                                                    }).ToList();
                                    }

                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoSearchStudentOutModel>>(message, dtoSearchStudentOutModel);

            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoSearchStudentInModel.Token);
                return null;
            }
        }


    }
}