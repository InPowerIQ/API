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
using System.Reflection;
using System.Text;
using System.Threading.Tasks;


namespace DAL_KONGiQADMIN.Services
{
    public class WellnessSurveyDAL
    {
        #region  GetSurveyResponse
        public Tuple<string, IEnumerable<DtoGetSurveyResponseOutModel>> GetSurveyResponse(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                IEnumerable<DtoGetSurveyResponseOutModel> dtoGetSurveyResponseOutModel = new Collection<DtoGetSurveyResponseOutModel>();
                encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_SURVEY_RESPONSE, oracleDB.oraCon);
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
                                    dtoGetSurveyResponseOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                       select new DtoGetSurveyResponseOutModel()
                                                                       {
                                                                           MsgTxnID = dr["msg_txn_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["msg_txn_id"].ToString()),
                                                                           SurveyDesc = dr["survey_desc"].ToString(),
                                                                           MsgFrom = dr["msg_from"].ToString(),
                                                                           PtyID = dr["pty_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["pty_id"].ToString()),
                                                                           NotifyReadOrder = dr["notify_read_order"].ToString(),
                                                                           FillingDate = dr["date_of_filling"].ToString() == "" ? null : Convert.ToDateTime(dr["date_of_filling"].ToString()),
                                                                           CampaignID = dr["campaign_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["campaign_id"].ToString()),
                                                                           SurveyDate = dr["survey_date"].ToString() == "" ? null : Convert.ToDateTime(dr["survey_date"].ToString())
                                                                       }).ToList();

                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetSurveyResponseOutModel>>(message, dtoGetSurveyResponseOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        #endregion

        #region  GetActiveCamp
        public Tuple<string, IEnumerable<DtoGetActiveCampOutModel>> GetActiveCamp(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                IEnumerable<DtoGetActiveCampOutModel> dtoGetActiveCampOutModel = new Collection<DtoGetActiveCampOutModel>();
                encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_ACTIVE_CAMP, oracleDB.oraCon);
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
                                    dtoGetActiveCampOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                       select new DtoGetActiveCampOutModel()
                                                                       {
                                                                           CampaignID = dr["campaign_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["campaign_id"].ToString()),
                                                                           WrkTimeZoneID = dr["wrk_time_zone_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["wrk_time_zone_id"].ToString()),
                                                                           ActiveCampDesc = dr["active_camp_desc"].ToString(),  
                                                                       }).ToList();

                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetActiveCampOutModel>>(message, dtoGetActiveCampOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        #endregion

        #region  GetSurveyStatus
        public Tuple<string, IEnumerable<DtoGetSurveyStatusOutModel>> GetSurveyStatus(DtoGetSurveyStatusInModel dtoGetSurveyStatusInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                IEnumerable<DtoGetSurveyStatusOutModel> dtoGetSurveyStatusOutModel = new Collection<DtoGetSurveyStatusOutModel>();
                encryptKey = AESEncrypt.getEncryptKey(dtoGetSurveyStatusInModel.Token);
                var piiKeys = AESEncrypt.getPIIKeys(dtoGetSurveyStatusInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetSurveyStatusInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_SURVEY_STATUS, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetSurveyStatusInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_CAMPAIGN_ID", OracleDbType.Varchar2).Value = dtoGetSurveyStatusInModel.CampaignID == "" ? null : aesEncrypt.ToDec(dtoGetSurveyStatusInModel.CampaignID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_SURVEY_STATUS", OracleDbType.Varchar2).Value = dtoGetSurveyStatusInModel.SurveyStatus;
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
                                    
                                    using PIIEncryption pIIEncryption = new(piiKeys.browserPublicKey, dtoGetSurveyStatusInModel.Token);
                                    dtoGetSurveyStatusOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                  select new DtoGetSurveyStatusOutModel()
                                                                  {
                                                                      PtyName = pIIEncryption.ToPIIEnc(dr["pty_name"].ToString()),
                                                                      PtyID = dr["pty_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["pty_id"].ToString()),
                                                                      Status = dr["status"].ToString(),
                                                                  }).ToList();

                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetSurveyStatusOutModel>>(message, dtoGetSurveyStatusOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetSurveyStatusInModel.Token);
                return null;
            }
        }

        #endregion

        #region  GetSurveyResponseDetails
        public Tuple<string, IEnumerable<DtoGetSurveyResponseDetailsOutModel>> GetSurveyResponseDetails(DtoGetSurveyResponseDetailsInModel dtoGetSurveyResponseDetailsInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                IEnumerable<DtoGetSurveyResponseDetailsOutModel> dtoGetSurveyResponseDetailsOutModel = new Collection<DtoGetSurveyResponseDetailsOutModel>();
                encryptKey = AESEncrypt.getEncryptKey(dtoGetSurveyResponseDetailsInModel.Token);
                var piiKeys = AESEncrypt.getPIIKeys(dtoGetSurveyResponseDetailsInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetSurveyResponseDetailsInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_SURVEY_RESPONSE_DTLS, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetSurveyResponseDetailsInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_PTY_ID", OracleDbType.Varchar2).Value = dtoGetSurveyResponseDetailsInModel.PtyID == "" ? null : aesEncrypt.ToDec(dtoGetSurveyResponseDetailsInModel.PtyID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_CAMPAIGN_ID", OracleDbType.Varchar2).Value = dtoGetSurveyResponseDetailsInModel.CampaignID == "" ? null : aesEncrypt.ToDec(dtoGetSurveyResponseDetailsInModel.CampaignID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_MSG_TXN_ID", OracleDbType.Varchar2).Value = dtoGetSurveyResponseDetailsInModel.MsgTxnID == "" ? null : aesEncrypt.ToDec(dtoGetSurveyResponseDetailsInModel.MsgTxnID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_SURVEY_DATE", OracleDbType.Date).Value = dtoGetSurveyResponseDetailsInModel.SurveyDate ==  null ? null : Convert.ToDateTime (dtoGetSurveyResponseDetailsInModel.SurveyDate);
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

                                    using PIIEncryption pIIEncryption = new(piiKeys.browserPublicKey, dtoGetSurveyResponseDetailsInModel.Token);
                                    dtoGetSurveyResponseDetailsOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                  select new DtoGetSurveyResponseDetailsOutModel()
                                                                  {
                                                                      StudentName = pIIEncryption.ToPIIEnc(dr["student_name"].ToString()),
                                                                      SurveyName = dr["survey_name"].ToString(),
                                                                      StudentId = pIIEncryption.ToPIIEnc(dr["student_id"].ToString()),
                                                                      SportName = dr["sport_name"].ToString(),
                                                                      DateOfFilling = dr["date_of_filling"] == DBNull.Value ? null : Convert.ToDateTime(dr["date_of_filling"].ToString()),
                                                                      QuestionText = dr["question_text"].ToString(),
                                                                      AnswerText = dr["answer_text"].ToString(),
                                                                  }).ToList();

                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetSurveyResponseDetailsOutModel>>(message, dtoGetSurveyResponseDetailsOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetSurveyResponseDetailsInModel.Token);
                return null;
            }
        }

        #endregion      
    }
}
