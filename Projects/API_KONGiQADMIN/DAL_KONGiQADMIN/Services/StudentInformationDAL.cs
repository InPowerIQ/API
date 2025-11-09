using DAL_KONGiQADMIN.AES_Services;
using DAL_KONGiQADMIN.Helpers;
using DAL_KONGiQADMIN.Models;
using DAL_KONGiQADMIN.OracleConnectionServices;
using DAL_KONGiQADMIN.PII_Services;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_KONGiQADMIN.Services
{
    public class StudentInformationDAL
    {
        #region GetStudentSportPosition
        public Tuple<string, IEnumerable<DtoGetStuSportPosOutModel>> GetStudentSportPosition(DtoGetStuSportPosInModel dtoGetStuSportPosInModel)
        {
            try
            {
                string encKey = "";
                string pmsg = "";
                var piiKeys = AESEncrypt.getPIIKeys(dtoGetStuSportPosInModel.Token);
                ICollection<DtoGetStuSportPosOutModel> getStuSportPosOutModel = new Collection<DtoGetStuSportPosOutModel>();
                encKey = AESEncrypt.getEncryptKey(dtoGetStuSportPosInModel.Token);
                if (encKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encKey, dtoGetStuSportPosInModel.Token))
                        {
                            using (PIIEncryption pIIEncryption = new PIIEncryption(piiKeys.browserPublicKey, dtoGetStuSportPosInModel.Token))
                            {
                                oracleDB.oraCmd = new OracleCommand(Procedures.GET_STU_SPORT_POS, oracleDB.oraCon);
                                oracleDB.oraCmd.BindByName = true;
                                oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                                oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetStuSportPosInModel.Token;
                                oracleDB.oraCmd.Parameters.Add("P_SPORT_ID", OracleDbType.Int64).Value = dtoGetStuSportPosInModel.SportID == "" ? null : aesEncrypt.ToDec(dtoGetStuSportPosInModel.SportID.ToString());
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
                                        getStuSportPosOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                  select new DtoGetStuSportPosOutModel()
                                                                  {
                                                                      SportPosID = dr["sport_pos_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["sport_pos_id"].ToString()),
                                                                      SportDesc = dr["sport_desc"] == DBNull.Value ? null : dr["sport_desc"].ToString(),
                                                                  }).ToList();
                                    }
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetStuSportPosOutModel>>(pmsg, getStuSportPosOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetStuSportPosInModel.Token);
                return null;
            }
        }
        #endregion GetStudentSportPosition

        #region GetAthleteInfo
        public Tuple<string, DtoGetAthleteInfoOutModel> GetAthleteInfo(DtoGetAthleteInfoInModel dtoGetAthleteInfoInModel)
        {
            try
            {
                string encKey = "";
                string pmsg = "";
                var piiKeys = AESEncrypt.getPIIKeys(dtoGetAthleteInfoInModel.Token);
                DtoGetAthleteInfoOutModel getAthleteInfoOutModel = new DtoGetAthleteInfoOutModel();
                encKey = AESEncrypt.getEncryptKey(dtoGetAthleteInfoInModel.Token);
                if (encKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encKey, dtoGetAthleteInfoInModel.Token))
                        {
                            using (PIIEncryption pIIEncryption = new PIIEncryption(piiKeys.browserPublicKey, dtoGetAthleteInfoInModel.Token))
                            {
                                oracleDB.oraCmd = new OracleCommand(Procedures.GET_ATHLETE_INFO, oracleDB.oraCon);
                                oracleDB.oraCmd.BindByName = true;
                                oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                                oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetAthleteInfoInModel.Token;
                                oracleDB.oraCmd.Parameters.Add("P_STUDENT_ID", OracleDbType.Varchar2).Value = dtoGetAthleteInfoInModel.StudentID;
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
                                        getAthleteInfoOutModel.BirthDate = oracleDB.dt.Rows[0]["birth_date"] == DBNull.Value ? null : Convert.ToDateTime(oracleDB.dt.Rows[0]["birth_date"]);
                                        getAthleteInfoOutModel.StuID = oracleDB.dt.Rows[0]["stu_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(oracleDB.dt.Rows[0]["stu_id"].ToString());
                                        getAthleteInfoOutModel.Sport = oracleDB.dt.Rows[0]["sport"] == DBNull.Value ? null : oracleDB.dt.Rows[0]["sport"].ToString();
                                        getAthleteInfoOutModel.Gender = oracleDB.dt.Rows[0]["gender"] == DBNull.Value ? null : oracleDB.dt.Rows[0]["gender"].ToString();
                                        getAthleteInfoOutModel.PosDesc = oracleDB.dt.Rows[0]["pos_description"] == DBNull.Value ? null : oracleDB.dt.Rows[0]["pos_description"].ToString();
                                        getAthleteInfoOutModel.Height = oracleDB.dt.Rows[0]["height"] == DBNull.Value ? null : oracleDB.dt.Rows[0]["height"].ToString();
                                        getAthleteInfoOutModel.StuClass = oracleDB.dt.Rows[0]["student_classification"] == DBNull.Value ? null : oracleDB.dt.Rows[0]["student_classification"].ToString();
                                        getAthleteInfoOutModel.StuClassID = oracleDB.dt.Rows[0]["stu_class_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(oracleDB.dt.Rows[0]["stu_class_id"].ToString());
                                        getAthleteInfoOutModel.SportPosID = oracleDB.dt.Rows[0]["sport_pos_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(oracleDB.dt.Rows[0]["sport_pos_id"].ToString());
                                        getAthleteInfoOutModel.SportID = oracleDB.dt.Rows[0]["sport_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(oracleDB.dt.Rows[0]["sport_id"].ToString());
                                        getAthleteInfoOutModel.Email = oracleDB.dt.Rows[0]["email"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(oracleDB.dt.Rows[0]["email"].ToString());
                                        getAthleteInfoOutModel.PtyID = oracleDB.dt.Rows[0]["pty_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(oracleDB.dt.Rows[0]["pty_id"].ToString());
                                        getAthleteInfoOutModel.Cell = oracleDB.dt.Rows[0]["cell"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(oracleDB.dt.Rows[0]["cell"].ToString());
                                        getAthleteInfoOutModel.HeightFt = oracleDB.dt.Rows[0]["height_ft"] == DBNull.Value ? null : oracleDB.dt.Rows[0]["height_ft"].ToString();
                                        getAthleteInfoOutModel.HeightInches = oracleDB.dt.Rows[0]["height_inches"] == DBNull.Value ? null : oracleDB.dt.Rows[0]["height_inches"].ToString();
                                        getAthleteInfoOutModel.CellPhone = oracleDB.dt.Rows[0]["cell_phone"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(oracleDB.dt.Rows[0]["cell_phone"].ToString());
                                        getAthleteInfoOutModel.ContactName = oracleDB.dt.Rows[0]["contact_name"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(oracleDB.dt.Rows[0]["contact_name"].ToString());
                                        getAthleteInfoOutModel.ContactRelation = oracleDB.dt.Rows[0]["contact_relation"] == DBNull.Value ? null : oracleDB.dt.Rows[0]["contact_relation"].ToString();
                                        getAthleteInfoOutModel.HomePhone = oracleDB.dt.Rows[0]["home_phone"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(oracleDB.dt.Rows[0]["home_phone"].ToString());
                                        getAthleteInfoOutModel.WorkPhone = oracleDB.dt.Rows[0]["work_phone"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(oracleDB.dt.Rows[0]["work_phone"].ToString());
                                        getAthleteInfoOutModel.StuEmerContactID = oracleDB.dt.Rows[0]["stu_emer_contact_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(oracleDB.dt.Rows[0]["stu_emer_contact_id"].ToString());
                                        getAthleteInfoOutModel.StuAttID = oracleDB.dt.Rows[0]["stu_att_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(oracleDB.dt.Rows[0]["stu_att_id"].ToString());
                                        getAthleteInfoOutModel.CovidTestStatus = oracleDB.dt.Rows[0]["covid_test_status"] == DBNull.Value ? null : oracleDB.dt.Rows[0]["covid_test_status"].ToString();
                                        getAthleteInfoOutModel.AllowCovidSurEditFlag = oracleDB.dt.Rows[0]["allow_covid_survey_edit_flag"] == DBNull.Value ? null : oracleDB.dt.Rows[0]["allow_covid_survey_edit_flag"].ToString();
                                        getAthleteInfoOutModel.CovidSurClearFlag = oracleDB.dt.Rows[0]["covid_survey_clear_flag"] == DBNull.Value ? null : oracleDB.dt.Rows[0]["covid_survey_clear_flag"].ToString();
                                        getAthleteInfoOutModel.UnlockUser = oracleDB.dt.Rows[0]["unlock_user"] == DBNull.Value ? null : oracleDB.dt.Rows[0]["unlock_user"].ToString();
                                        getAthleteInfoOutModel.ResetPwd = oracleDB.dt.Rows[0]["reset_pwd"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(oracleDB.dt.Rows[0]["reset_pwd"].ToString());
                                        getAthleteInfoOutModel.PortUserID = oracleDB.dt.Rows[0]["port_user_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(oracleDB.dt.Rows[0]["port_user_id"].ToString());
                                        getAthleteInfoOutModel.UserName = oracleDB.dt.Rows[0]["username"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(oracleDB.dt.Rows[0]["username"].ToString());
                                        getAthleteInfoOutModel.HeightCentimeters = oracleDB.dt.Rows[0]["height_centimetres"] == DBNull.Value ? null : Convert.ToDecimal(oracleDB.dt.Rows[0]["height_centimetres"].ToString());
                                        getAthleteInfoOutModel.FirstName = oracleDB.dt.Rows[0]["first_name"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(oracleDB.dt.Rows[0]["first_name"].ToString());
                                        getAthleteInfoOutModel.LastName = oracleDB.dt.Rows[0]["last_name_only"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(oracleDB.dt.Rows[0]["last_name_only"].ToString());
                                        getAthleteInfoOutModel.InviteFor = oracleDB.dt.Rows[0]["invite_for"] == DBNull.Value ? null : oracleDB.dt.Rows[0]["invite_for"].ToString();
                                    }
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, DtoGetAthleteInfoOutModel>(pmsg, getAthleteInfoOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetAthleteInfoInModel.Token);
                return null;
            }
        }
        #endregion GetAthleteInfo

        #region GetUOM
        public Tuple<string, DtoGetUOMOutModel> GetUOM(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string encKey = "";
                string pmsg = "";
                var piiKeys = AESEncrypt.getPIIKeys(dtoBaseInModel.Token);
                DtoGetUOMOutModel getUOMOutModel = new DtoGetUOMOutModel();
                encKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);
                if (encKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encKey, dtoBaseInModel.Token))
                        {
                            using (PIIEncryption pIIEncryption = new PIIEncryption(piiKeys.browserPublicKey, dtoBaseInModel.Token))
                            {
                                oracleDB.oraCmd = new OracleCommand(Procedures.GET_UOM, oracleDB.oraCon);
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
                                        getUOMOutModel.UnitOfMeasurement = oracleDB.dt.Rows[0]["unit_of_measurement"] == DBNull.Value ? null : oracleDB.dt.Rows[0]["unit_of_measurement"].ToString();
                                        getUOMOutModel.WeightUOM = oracleDB.dt.Rows[0]["weight_uom"] == DBNull.Value ? null : oracleDB.dt.Rows[0]["weight_uom"].ToString();
                                        getUOMOutModel.HeightUOM = oracleDB.dt.Rows[0]["height_uom"] == DBNull.Value ? null : oracleDB.dt.Rows[0]["height_uom"].ToString();
                                        getUOMOutModel.WingspanUOM = oracleDB.dt.Rows[0]["wingspan_uom"] == DBNull.Value ? null : oracleDB.dt.Rows[0]["wingspan_uom"].ToString();

                                    }
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, DtoGetUOMOutModel>(pmsg, getUOMOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion GetUOM

        #region GetFileAttachments
        public Tuple<string, IEnumerable<DtoGetFileAttachmentsOutModel>> GetFileAttachments(DtoGetFileAttachmentsInModel dtoGetFileAttachmentsInModel)
        {
            try
            {
                string encKey = "";
                string pmsg = "";
                var piiKeys = AESEncrypt.getPIIKeys(dtoGetFileAttachmentsInModel.Token);
                ICollection<DtoGetFileAttachmentsOutModel> getFileAttachmentsOutModel = new Collection<DtoGetFileAttachmentsOutModel>();
                encKey = AESEncrypt.getEncryptKey(dtoGetFileAttachmentsInModel.Token);
                if (encKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encKey, dtoGetFileAttachmentsInModel.Token))
                        {
                            using (PIIEncryption pIIEncryption = new PIIEncryption(piiKeys.browserPublicKey, dtoGetFileAttachmentsInModel.Token))
                            {
                                oracleDB.oraCmd = new OracleCommand(Procedures.GET_FILE_ATTACHMENTS, oracleDB.oraCon);
                                oracleDB.oraCmd.BindByName = true;
                                oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                                oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetFileAttachmentsInModel.Token;
                                oracleDB.oraCmd.Parameters.Add("P_STU_ID", OracleDbType.Int64).Value = dtoGetFileAttachmentsInModel.StuID == "" ? null : aesEncrypt.ToDec(dtoGetFileAttachmentsInModel.StuID.ToString());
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
                                        getFileAttachmentsOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                      select new DtoGetFileAttachmentsOutModel()
                                                                      {
                                                                          AttID = dr["att_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["att_id"].ToString()),
                                                                          FileName = dr["file_name"] == DBNull.Value ? null : dr["file_name"].ToString(),
                                                                          AttDesc = dr["att_desc"] == DBNull.Value ? null : dr["att_desc"].ToString(),
                                                                      }).ToList();
                                    }
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetFileAttachmentsOutModel>>(pmsg, getFileAttachmentsOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetFileAttachmentsInModel.Token);
                return null;
            }
        }
        #endregion GetFileAttachments

        #region GetMedicalAlerts
        public Tuple<string, IEnumerable<DtoGetMedAlertsOutModel>> GetMedicalAlerts(DtoGetMedAlertsInModel dtoGetMedAlertsInModel)
        {
            try
            {
                string encKey = "";
                string pmsg = "";
                var piiKeys = AESEncrypt.getPIIKeys(dtoGetMedAlertsInModel.Token);
                ICollection<DtoGetMedAlertsOutModel> getMedAlertsOutModel = new Collection<DtoGetMedAlertsOutModel>();
                encKey = AESEncrypt.getEncryptKey(dtoGetMedAlertsInModel.Token);
                if (encKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encKey, dtoGetMedAlertsInModel.Token))
                        {
                            using (PIIEncryption pIIEncryption = new PIIEncryption(piiKeys.browserPublicKey, dtoGetMedAlertsInModel.Token))
                            {
                                oracleDB.oraCmd = new OracleCommand(Procedures.GET_MEDICAL_ALERTS, oracleDB.oraCon);
                                oracleDB.oraCmd.BindByName = true;
                                oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                                oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetMedAlertsInModel.Token;
                                oracleDB.oraCmd.Parameters.Add("P_STU_ID", OracleDbType.Int64).Value = dtoGetMedAlertsInModel.StuID == "" ? null : aesEncrypt.ToDec(dtoGetMedAlertsInModel.StuID.ToString());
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
                                        getMedAlertsOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                select new DtoGetMedAlertsOutModel()
                                                                {
                                                                    AllergyID = dr["allergy_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["allergy_id"].ToString()),
                                                                    StuAllergyID = dr["stu_allergy_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["stu_allergy_id"].ToString()),
                                                                    AllergyType = dr["allergy_type"] == DBNull.Value ? null : dr["allergy_type"].ToString(),
                                                                    AllergyDesc = dr["allergy_desc"] == DBNull.Value ? null : dr["allergy_desc"].ToString(),
                                                                    Comments = dr["comments"] == DBNull.Value ? null : dr["comments"].ToString(),
                                                                }).ToList();
                                    }
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetMedAlertsOutModel>>(pmsg, getMedAlertsOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetMedAlertsInModel.Token);
                return null;
            }
        }
        #endregion GetMedicalAlerts

        #region UnlockUser
        public string UnlockUser(DtoUnlockUserInModel dtoUnlockUserInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                encryptKey = AESEncrypt.getEncryptKey(dtoUnlockUserInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoUnlockUserInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.UNLOCK_USER, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoUnlockUserInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_PORT_USER_ID", OracleDbType.Int64).Value = dtoUnlockUserInModel.PortUserID == "" ? null : aesEncrypt.ToDec(dtoUnlockUserInModel.PortUserID.ToString());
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
                LogService.AddLog(ex, dtoUnlockUserInModel.Token);
                return null;
            }

        }
        #endregion UnlockUser

        #region GetStrTrainings
        public Tuple<string, IEnumerable<DtoGetStrTrainingsOutModel>> GetStrTrainings(DtoGetStrTrainingsInModel dtoGetStrTrainingsInModel)
        {
            try
            {
                string encKey = "";
                string pmsg = "";
                var piiKeys = AESEncrypt.getPIIKeys(dtoGetStrTrainingsInModel.Token);
                ICollection<DtoGetStrTrainingsOutModel> getStrTrainingsOutModel = new Collection<DtoGetStrTrainingsOutModel>();
                encKey = AESEncrypt.getEncryptKey(dtoGetStrTrainingsInModel.Token);
                if (encKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encKey, dtoGetStrTrainingsInModel.Token))
                        {
                            using (PIIEncryption pIIEncryption = new PIIEncryption(piiKeys.browserPublicKey, dtoGetStrTrainingsInModel.Token))
                            {
                                oracleDB.oraCmd = new OracleCommand(Procedures.GET_STR_TRAININGS, oracleDB.oraCon);
                                oracleDB.oraCmd.BindByName = true;
                                oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                                oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetStrTrainingsInModel.Token;
                                oracleDB.oraCmd.Parameters.Add("P_STU_ID", OracleDbType.Int64).Value = dtoGetStrTrainingsInModel.StuID == "" ? null : aesEncrypt.ToDec(dtoGetStrTrainingsInModel.StuID.ToString());
                                oracleDB.oraCmd.Parameters.Add("P_SPORT_ID", OracleDbType.Int64).Value = dtoGetStrTrainingsInModel.SportID == "" ? null : aesEncrypt.ToDec(dtoGetStrTrainingsInModel.SportID.ToString());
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
                                        getStrTrainingsOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                   select new DtoGetStrTrainingsOutModel()
                                                                   {
                                                                       StrTgtID = dr["str_tgt_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["str_tgt_id"].ToString()),
                                                                       Target = dr["target"] == DBNull.Value ? null : Convert.ToDecimal(dr["target"]),
                                                                       StrTraID = dr["str_tra_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["str_tra_id"].ToString()),
                                                                       DispDesc = dr["disp_desc"] == DBNull.Value ? null : dr["disp_desc"].ToString(),
                                                                   }).ToList();
                                    }
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetStrTrainingsOutModel>>(pmsg, getStrTrainingsOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetStrTrainingsInModel.Token);
                return null;
            }
        }
        #endregion GetStrTrainings

        #region GetWgtHistGraph
        public Tuple<string, IEnumerable<DtoGetWgtHistGraphOutModel>> GetWgtHistGraph(DtoGetWgtHistGraphInModel dtoGetWgtHistGraphInModel)
        {
            try
            {
                string encKey = "";
                string pmsg = "";
                var piiKeys = AESEncrypt.getPIIKeys(dtoGetWgtHistGraphInModel.Token);
                ICollection<DtoGetWgtHistGraphOutModel> getWgtHistGraphOutModel = new Collection<DtoGetWgtHistGraphOutModel>();
                encKey = AESEncrypt.getEncryptKey(dtoGetWgtHistGraphInModel.Token);
                if (encKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encKey, dtoGetWgtHistGraphInModel.Token))
                        {
                            using (PIIEncryption pIIEncryption = new PIIEncryption(piiKeys.browserPublicKey, dtoGetWgtHistGraphInModel.Token))
                            {
                                oracleDB.oraCmd = new OracleCommand(Procedures.GET_WGT_HIST_GRAPH, oracleDB.oraCon);
                                oracleDB.oraCmd.BindByName = true;
                                oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                                oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetWgtHistGraphInModel.Token;
                                oracleDB.oraCmd.Parameters.Add("P_STU_ID", OracleDbType.Int64).Value = dtoGetWgtHistGraphInModel.StuID == "" ? null : aesEncrypt.ToDec(dtoGetWgtHistGraphInModel.StuID.ToString());
                                oracleDB.oraCmd.Parameters.Add("P_DATE_RANGE", OracleDbType.Int64).Value = dtoGetWgtHistGraphInModel.DateRange;
                                oracleDB.oraCmd.Parameters.Add("P_UOM", OracleDbType.Varchar2).Value = dtoGetWgtHistGraphInModel.UOM;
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
                                        getWgtHistGraphOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                   select new DtoGetWgtHistGraphOutModel()
                                                                   {
                                                                       FromEntryDate = dr["from_entry_date"] == DBNull.Value ? null : Convert.ToDateTime(dr["from_entry_date"]),
                                                                       ToEntryDate = dr["to_entry_date"] == DBNull.Value ? null : Convert.ToDateTime(dr["to_entry_date"]),
                                                                       FromWeightLbs = dr["from_wgt_lbs"] == DBNull.Value ? null : Convert.ToDecimal(dr["from_wgt_lbs"]),
                                                                       ToWeightLbs = dr["to_wgt_lbs"] == DBNull.Value ? null : Convert.ToDecimal(dr["to_wgt_lbs"]),
                                                                       FromWeightKgs = dr["from_wgt_kgs"] == DBNull.Value ? null : Convert.ToDecimal(dr["from_wgt_kgs"]),
                                                                       ToWeightKgs = dr["to_wgt_kgs"] == DBNull.Value ? null : Convert.ToDecimal(dr["to_wgt_kgs"]),
                                                                       EntryDate = dr["entry_date"] == DBNull.Value ? null : Convert.ToDateTime(dr["entry_date"]),
                                                                       EntrySource = dr["entry_source"] == DBNull.Value ? null : dr["entry_source"].ToString(),
                                                                       WeightLbs = dr["weight_lbs"] == DBNull.Value ? null : Convert.ToDecimal(dr["weight_lbs"]),
                                                                       WeightKgs = dr["weight_kgs"] == DBNull.Value ? null : Convert.ToDecimal(dr["weight_kgs"]),
                                                                   }).ToList();
                                    }
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetWgtHistGraphOutModel>>(pmsg, getWgtHistGraphOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetWgtHistGraphInModel.Token);
                return null;
            }
        }
        #endregion GetWgtHistGraph

        #region GetStrHistGraph
        public Tuple<string, IEnumerable<DtoGetStrHistGraphOutModel>> GetStrHistGraph(DtoGetStrHistGraphInModel dtoGetStrHistGraphInModel)
        {
            try
            {
                string encKey = "";
                string pmsg = "";
                var piiKeys = AESEncrypt.getPIIKeys(dtoGetStrHistGraphInModel.Token);
                ICollection<DtoGetStrHistGraphOutModel> getStrHistGraphOutModel = new Collection<DtoGetStrHistGraphOutModel>();
                encKey = AESEncrypt.getEncryptKey(dtoGetStrHistGraphInModel.Token);
                if (encKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encKey, dtoGetStrHistGraphInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_STR_HIST_GRAPH, oracleDB.oraCon);
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetStrHistGraphInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_STR_TGT_ID", OracleDbType.Int64).Value = dtoGetStrHistGraphInModel.StrTgtID == "" ? null : aesEncrypt.ToDec(dtoGetStrHistGraphInModel.StrTgtID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_DATE_RANGE", OracleDbType.Int64).Value = dtoGetStrHistGraphInModel.DateRange;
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
                                    getStrHistGraphOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                               select new DtoGetStrHistGraphOutModel()
                                                               {
                                                                   EnteredDate = dr["entered_date"] == DBNull.Value ? null : Convert.ToDateTime(dr["entered_date"]),
                                                                   Target = dr["target"] == DBNull.Value ? null : Convert.ToDecimal(dr["target"]),
                                                                   MaxTarget = dr["max_target"] == DBNull.Value ? null : Convert.ToDecimal(dr["max_target"]),
                                                                   MinTarget = dr["min_target"] == DBNull.Value ? null : Convert.ToDecimal(dr["min_target"]),
                                                                   FromEntryDate = dr["from_entry_date"] == DBNull.Value ? null : Convert.ToDateTime(dr["from_entry_date"]),
                                                                   ToEntryDate = dr["to_entry_date"] == DBNull.Value ? null : Convert.ToDateTime(dr["to_entry_date"]),
                                                                   TargetUnit = dr["target_unit"] == DBNull.Value ? null : dr["target_unit"].ToString(),
                                                                   EntrySource = dr["entry_source"] == DBNull.Value ? null : dr["entry_source"].ToString(),
                                                               }).ToList();
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetStrHistGraphOutModel>>(pmsg, getStrHistGraphOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetStrHistGraphInModel.Token);
                return null;
            }
        }
        #endregion GetStrHistGraph

        #region MngUpdateCovidSurFlag
        public string MngUpdateCovidSurFlag(DtoMngUpdateCovidSurFlagInModel dtoMngUpdateCovidSurFlagInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                encryptKey = AESEncrypt.getEncryptKey(dtoMngUpdateCovidSurFlagInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoMngUpdateCovidSurFlagInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.MNG_COVID_SURVEY_CLR_FLAG, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoMngUpdateCovidSurFlagInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_PTY_ID", OracleDbType.Int64).Value = dtoMngUpdateCovidSurFlagInModel.PtyID == "" ? null : aesEncrypt.ToDec(dtoMngUpdateCovidSurFlagInModel.PtyID);
                            oracleDB.oraCmd.Parameters.Add("P_COVID_SUR_CLR_FLAG", OracleDbType.Varchar2).Value = dtoMngUpdateCovidSurFlagInModel.CovidSurClrFlag;
                            oracleDB.oraCmd.Parameters.Add("P_MODE", OracleDbType.Varchar2).Value = dtoMngUpdateCovidSurFlagInModel.Mode;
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
                LogService.AddLog(ex, dtoMngUpdateCovidSurFlagInModel.Token);
                return null;
            }

        }
        #endregion MngUpdateCovidSurFlag

        #region MngAthleteInfo
        public string MngAthleteInfo(DtoMngAthleteInfoInModel dtoMngAthleteInfoInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                encryptKey = AESEncrypt.getEncryptKey(dtoMngAthleteInfoInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoMngAthleteInfoInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.MNG_ATHLETE_INFO, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoMngAthleteInfoInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_STU_ID", OracleDbType.Int64).Value = dtoMngAthleteInfoInModel.StuID == "" ? null : aesEncrypt.ToDec(dtoMngAthleteInfoInModel.StuID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_PTY_ID", OracleDbType.Int64).Value = dtoMngAthleteInfoInModel.PtyID == "" ? null : aesEncrypt.ToDec(dtoMngAthleteInfoInModel.PtyID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_SPORT_ID", OracleDbType.Int64).Value = dtoMngAthleteInfoInModel.SportID == "" ? null : aesEncrypt.ToDec(dtoMngAthleteInfoInModel.SportID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_SPORT_POS_ID", OracleDbType.Int64).Value = dtoMngAthleteInfoInModel.SportPosID == "" ? null : aesEncrypt.ToDec(dtoMngAthleteInfoInModel.SportPosID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_STU_CLASS_ID", OracleDbType.Int64).Value = dtoMngAthleteInfoInModel.StuClassID == "" ? null : aesEncrypt.ToDec(dtoMngAthleteInfoInModel.StuClassID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_BIRTH_DATE", OracleDbType.Varchar2).Value = dtoMngAthleteInfoInModel.BirthDate;
                            oracleDB.oraCmd.Parameters.Add("P_GENDER", OracleDbType.Varchar2).Value = dtoMngAthleteInfoInModel.Gender;
                            oracleDB.oraCmd.Parameters.Add("P_HEIGHT_FT", OracleDbType.Varchar2).Value = dtoMngAthleteInfoInModel.HeightFt;
                            oracleDB.oraCmd.Parameters.Add("P_HEIGHT_INCHES", OracleDbType.Varchar2).Value = dtoMngAthleteInfoInModel.HeightInches;
                            oracleDB.oraCmd.Parameters.Add("P_HEIGHT_CENTIMETRES", OracleDbType.Varchar2).Value = dtoMngAthleteInfoInModel.HeightCentimetres;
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
                LogService.AddLog(ex, dtoMngAthleteInfoInModel.Token);
                return null;
            }
        }
        #endregion MngAthleteInfo

        #region MngContactInfo
        public string MngContactInfo(DtoMngContactInfoInModel dtoMngContactInfoInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                encryptKey = AESEncrypt.getEncryptKey(dtoMngContactInfoInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoMngContactInfoInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.MNG_CONTACT_INFO, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoMngContactInfoInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_STU_ID", OracleDbType.Int64).Value = dtoMngContactInfoInModel.StuID == "" ? null : aesEncrypt.ToDec(dtoMngContactInfoInModel.StuID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_PTY_ID", OracleDbType.Int64).Value = dtoMngContactInfoInModel.PtyID == "" ? null : aesEncrypt.ToDec(dtoMngContactInfoInModel.PtyID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_PORT_USER_ID", OracleDbType.Int64).Value = dtoMngContactInfoInModel.PortUserID == "" ? null : aesEncrypt.ToDec(dtoMngContactInfoInModel.PortUserID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_STU_EMER_CONTACT_ID", OracleDbType.Int64).Value = dtoMngContactInfoInModel.StuEmerConID == "" ? null : aesEncrypt.ToDec(dtoMngContactInfoInModel.StuEmerConID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_CELL", OracleDbType.Varchar2).Value = dtoMngContactInfoInModel.Cell == "" ? "" : dtoMngContactInfoInModel.Cell;
                            oracleDB.oraCmd.Parameters.Add("P_EMAIL", OracleDbType.Varchar2).Value = dtoMngContactInfoInModel.Email == "" ? "" : dtoMngContactInfoInModel.Email;
                            oracleDB.oraCmd.Parameters.Add("P_CONTACT_NAME", OracleDbType.Varchar2).Value = dtoMngContactInfoInModel.ContactName == "" ? "" : dtoMngContactInfoInModel.ContactName;
                            oracleDB.oraCmd.Parameters.Add("P_CONTACT_RELATION", OracleDbType.Varchar2).Value = dtoMngContactInfoInModel.ContactRelation == "" ? "" : dtoMngContactInfoInModel.ContactRelation;
                            oracleDB.oraCmd.Parameters.Add("P_CELL_PHONE", OracleDbType.Varchar2).Value = dtoMngContactInfoInModel.CellPhone == "" ? "" : dtoMngContactInfoInModel.CellPhone;
                            oracleDB.oraCmd.Parameters.Add("P_HOME_PHONE", OracleDbType.Varchar2).Value = dtoMngContactInfoInModel.HomePhone == "" ? "" : dtoMngContactInfoInModel.HomePhone;
                            oracleDB.oraCmd.Parameters.Add("P_WORK_PHONE", OracleDbType.Varchar2).Value = dtoMngContactInfoInModel.WorkPhone == "" ? "" : dtoMngContactInfoInModel.WorkPhone;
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
                LogService.AddLog(ex, dtoMngContactInfoInModel.Token);
                return null;
            }
        }
        #endregion MngContactInfo

        #region GetAllergyTypes Start
        public Tuple<string, IEnumerable<DtoGetAllergyTypesOutModel>> GetAllergyTypes(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                IEnumerable<DtoGetAllergyTypesOutModel> dtoGetAllergyTypesOutModel = new Collection<DtoGetAllergyTypesOutModel>();
                encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_ALLERGY_TYPE, oracleDB.oraCon);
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
                                if (oracleDB.dt.Rows.Count > 0)
                                {
                                    dtoGetAllergyTypesOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                  select new DtoGetAllergyTypesOutModel()
                                                                  {
                                                                      AllergyID = dr["allergy_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["allergy_id"].ToString()),
                                                                      AllergyType = dr["allergy_type"].ToString(),
                                                                      AllergyDesc = dr["allergy_desc"].ToString(),
                                                                      DisplaySeq = dr["display_seq"].ToString(),
                                                                  }).ToList();
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetAllergyTypesOutModel>>(message, dtoGetAllergyTypesOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion

        #region GetEditAlerts Start
        public Tuple<string, DtoGetEditAlertsOutModel> GetEditAlerts(DtoGetEditAlertsInModel dtoGetEditAlertsInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoGetEditAlertsInModel.Token);
                string message = "";
                DtoGetEditAlertsOutModel dtoGetEditAlertsOutModel = new DtoGetEditAlertsOutModel();
                var piiKeys = AESEncrypt.getPIIKeys(dtoGetEditAlertsInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetEditAlertsInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_EDIT_ALERTS, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetEditAlertsInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_STU_ALLERGY_ID", OracleDbType.Int64).Value = dtoGetEditAlertsInModel.StuAllergyID == null ? null : aesEncrypt.ToDec(dtoGetEditAlertsInModel.StuAllergyID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                            oracleDB.oraAdp.Fill(oracleDB.dt);
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            if (message == "SUCCESS")
                            {
                                using PIIEncryption pIIEncryption = new(piiKeys.browserPublicKey, dtoGetEditAlertsInModel.Token);
                                if (oracleDB.dt.Rows.Count > 0)
                                {
                                    dtoGetEditAlertsOutModel.AllergyID = oracleDB.dt.Rows[0]["allergy_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(oracleDB.dt.Rows[0]["allergy_id"].ToString());
                                    dtoGetEditAlertsOutModel.StuAllergyID = oracleDB.dt.Rows[0]["stu_allergy_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(oracleDB.dt.Rows[0]["stu_allergy_id"].ToString());
                                    dtoGetEditAlertsOutModel.Allergy = oracleDB.dt.Rows[0]["allergy"].ToString();
                                    dtoGetEditAlertsOutModel.StuAllergyDesc = oracleDB.dt.Rows[0]["stu_allergy_desc"].ToString();
                                    dtoGetEditAlertsOutModel.AllergyComment = oracleDB.dt.Rows[0]["allergy_comment"] == DBNull.Value ? null : (oracleDB.dt.Rows[0]["allergy_comment"].ToString());
                                    dtoGetEditAlertsOutModel.Confidential = oracleDB.dt.Rows[0]["confidential"].ToString();
                                    dtoGetEditAlertsOutModel.ApptEmrFlag = oracleDB.dt.Rows[0]["appt_emr_flag"].ToString();
                                    dtoGetEditAlertsOutModel.AthleticFlag = oracleDB.dt.Rows[0]["athletic_flag"].ToString();
                                    dtoGetEditAlertsOutModel.HealthFlag = oracleDB.dt.Rows[0]["health_flag"].ToString();
                                    dtoGetEditAlertsOutModel.CounselingFlag = oracleDB.dt.Rows[0]["counseling_flag"].ToString();
                                    dtoGetEditAlertsOutModel.ApplicationName = oracleDB.dt.Rows[0]["application_name"].ToString();
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, DtoGetEditAlertsOutModel>(message, dtoGetEditAlertsOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetEditAlertsInModel.Token);
                return null;
            }
        }
        #endregion

        #region SendPortalUserInvite
        public string SendPortalUserInvite(DtoSendPortalUserInviteInModel dtoSendPortalUserInviteInModel)
        {
            try
            {
                string encryptKey = "";
                encryptKey = AESEncrypt.getEncryptKey(dtoSendPortalUserInviteInModel.Token);
                string message = "";
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesObj = new AESEncrypt(encryptKey, dtoSendPortalUserInviteInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.REQ_ADS_NEW_USER_INVITES, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoSendPortalUserInviteInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_INVITE_TYPE", OracleDbType.Varchar2).Value = dtoSendPortalUserInviteInModel.InviteType;
                            oracleDB.oraCmd.Parameters.Add("P_TARGET_PORT_USER_ID", OracleDbType.Varchar2).Value = dtoSendPortalUserInviteInModel.TargetPortUserID == null ? null : aesObj.ToDec(dtoSendPortalUserInviteInModel.TargetPortUserID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_URL_EXP_DATE_TIME_ZONE", OracleDbType.Varchar2).Value = dtoSendPortalUserInviteInModel.UrlExpDateTimeZone;
                            oracleDB.oraCmd.Parameters.Add("P_REQUESTING_URL", OracleDbType.Varchar2).Value = dtoSendPortalUserInviteInModel.RequestingUrl;
                            oracleDB.oraCmd.Parameters.Add("P_BASE_URL", OracleDbType.Varchar2).Value = dtoSendPortalUserInviteInModel.SelfRegBaseURL;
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
                LogService.AddLog(ex, dtoSendPortalUserInviteInModel.Token);
                return null;
            }
        }

        #endregion

        #region GetStudentList
        public Tuple<string, IEnumerable<DtoGetStudentListOutModel>> GetStudentList(DtoGetStudentListInModel dtoGetStudentListInModel)
        {
            try
            {
                string encKey = "";
                string pmsg = "";
                var piiKeys = AESEncrypt.getPIIKeys(dtoGetStudentListInModel.Token);
                ICollection<DtoGetStudentListOutModel> dtoGetStudentListOutModel = new Collection<DtoGetStudentListOutModel>();
                encKey = AESEncrypt.getEncryptKey(dtoGetStudentListInModel.Token);
                if (encKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encKey, dtoGetStudentListInModel.Token))
                        {
                            using (PIIEncryption pIIEncryption = new(piiKeys.browserPublicKey, dtoGetStudentListInModel.Token))
                            {
                                oracleDB.oraCmd = new OracleCommand(Procedures.GET_STUDENT_SPORTS, oracleDB.oraCon);
                                oracleDB.oraCmd.BindByName = true;
                                oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                                oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetStudentListInModel.Token;
                                oracleDB.oraCmd.Parameters.Add("P_SPORT_ID", OracleDbType.Int64).Value = dtoGetStudentListInModel.SportID == "" ? null : aesEncrypt.ToDec(dtoGetStudentListInModel.SportID.ToString());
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
                                        dtoGetStudentListOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                     select new DtoGetStudentListOutModel()
                                                                     {
                                                                         StudentID = dr["student_id"] == DBNull.Value ? null : dr["student_id"].ToString(),
                                                                         StudentName = dr["student_name"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(dr["student_name"].ToString()),
                                                                         FirstName = dr["student_name"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(dr["student_name"].ToString()),
                                                                         StuID = dr["stu_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["stu_id"].ToString()),
                                                                         SportDesc = dr["sports_des"] == DBNull.Value ? null : dr["sports_des"].ToString(),
                                                                         SportID = dr["sport_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["sport_id"].ToString()),
                                                                     }).ToList();
                                    }
                                }
                            }

                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetStudentListOutModel>>(pmsg, dtoGetStudentListOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetStudentListInModel.Token);
                return null;
            }
        }
        #endregion GetStudentList
    }
}
