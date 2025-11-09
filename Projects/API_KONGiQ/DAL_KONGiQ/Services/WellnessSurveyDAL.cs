/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Usman S                                 27-Feb-2025                        Initial   
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_KONGiQ.AES_Services;
using DAL_KONGiQ.Helpers;
using DAL_KONGiQ.Models;
using DAL_KONGiQ.OracleConnectionServices;
using DAL_KONGiQ.PII_Services;
using Oracle.ManagedDataAccess.Client;
using System.Collections.ObjectModel;
using System.Data;

namespace DAL_KONGiQ.Services
{
    public class WellnessSurveyDAL
    {
        #region  GetWellnessForms
        public Tuple<string, IEnumerable<DtoGetWellnessFormsOutModel>> GetWellnessForms(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                IEnumerable<DtoGetWellnessFormsOutModel> dtoGetWellnessFormsOutModel = new Collection<DtoGetWellnessFormsOutModel>();
                encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_WELLNESS_FORMS, oracleDB.oraCon);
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
                                    dtoGetWellnessFormsOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                   select new DtoGetWellnessFormsOutModel()
                                                                   {
                                                                       CampaignID = dr["campaign_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["campaign_id"].ToString()),
                                                                       CampDesc = dr["camp_desc"].ToString(),
                                                                       SurveyDate = dr["survey_date"] == DBNull.Value ? null : Convert.ToDateTime(dr["survey_date"]),
                                                                       CustFormID = dr["custom_form_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["custom_form_id"].ToString()),
                                                                       FormType = dr["form_type"].ToString(),
                                                                       WelSurID = dr["wellness_survey_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["wellness_survey_id"].ToString()),
                                                                   }).ToList();

                                }
                            }


                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetWellnessFormsOutModel>>(message, dtoGetWellnessFormsOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        #endregion

        #region  GetWellnessSurveyForm
        public Tuple<string, DtoGetWellnessSurveyFormOutModel> GetWellnessSurveyForm(DtoGetWellnessSurveyFormInModel dtoGetWellnessSurveyFormInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                DtoGetWellnessSurveyOutModel dtoGetWellnessSurveyOutModel = new DtoGetWellnessSurveyOutModel();
                List<DtoGetWellnessSurveyPotentialAnswerOutModel> dtoGetWellnessSurveyPotentialAnswerOutModel = new List<DtoGetWellnessSurveyPotentialAnswerOutModel>();
                DtoGetWellnessSurveyFormOutModel dtoGetWellnessSurveyFormOutModel = new DtoGetWellnessSurveyFormOutModel();
                encryptKey = AESEncrypt.getEncryptKey(dtoGetWellnessSurveyFormInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetWellnessSurveyFormInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_WELLNESS_SER_FORM, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetWellnessSurveyFormInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_CAMPAIGN_ID", OracleDbType.Varchar2).Value = dtoGetWellnessSurveyFormInModel.CampaignID == "" ? null : aesEncrypt.ToDec(dtoGetWellnessSurveyFormInModel.CampaignID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_CUSTFORM_ID", OracleDbType.Varchar2).Value = dtoGetWellnessSurveyFormInModel.CustFormID == "" ? null : aesEncrypt.ToDec(dtoGetWellnessSurveyFormInModel.CustFormID.ToString());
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
                                    dtoGetWellnessSurveyFormOutModel.dtoGetWellnessSurveyOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                                                     select new DtoGetWellnessSurveyOutModel()
                                                                                                     {
                                                                                                         CustFormQuesID = dr["cust_form_ques_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["cust_form_ques_id"].ToString()),
                                                                                                         QuestionText = dr["question_text"].ToString(),
                                                                                                         QuestionNumber = dr["question_number"].ToString(),
                                                                                                         AnswerType = dr["answer_type"].ToString(),
                                                                                                         Decimals = dr["decimals"] == DBNull.Value ? null : Convert.ToInt64(dr["decimals"]),
                                                                                                         PanelReqFlag = dr["panel_req_flag"].ToString(),
                                                                                                         GatherDetailAnsFlag = dr["gather_detail_ans_flag"].ToString(),
                                                                                                         CustFormSecID = dr["cust_form_sec_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["cust_form_sec_id"].ToString()),
                                                                                                         SectionText = dr["section_text"].ToString(),
                                                                                                         CustFormID = dr["cust_form_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["cust_form_id"].ToString()),
                                                                                                         QuesLength = dr["ques_Length"] == DBNull.Value ? null : Convert.ToInt64(dr["ques_Length"]),
                                                                                                         CustFormPanelID = dr["cust_form_panel_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["cust_form_panel_id"].ToString()),
                                                                                                         RequriedFlag = dr["required_flag"].ToString(),
                                                                                                         GatherDetailAnsReqFlag = dr["gather_detail_ans_req_flag"].ToString(),
                                                                                                         LeaveLineBeforeFlag = dr["leave_line_before_flag"].ToString(),
                                                                                                         SectionHintText = dr["section_hint_text"].ToString(),
                                                                                                         HelpText = dr["help_text"].ToString(),
                                                                                                         HintText = dr["hint_text"].ToString(),
                                                                                                         ValidationRangeFrom = dr["validation_range_from"].ToString(),
                                                                                                         ValidationRangeTo = dr["validation_range_to"].ToString(),
                                                                                                         CustFormAnsID = dr["cust_form_ans_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["cust_form_ans_id"].ToString()),
                                                                                                         AnswerText = dr["answer_text"].ToString(),
                                                                                                         DetailedAnswerText = dr["detailed_answer_text"].ToString(),
                                                                                                         SelPotAnsID = dr["sel_pot_ans_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["sel_pot_ans_id"].ToString()),
                                                                                                     }).ToList();

                                }
                                for (var i = 0; i < dtoGetWellnessSurveyFormOutModel.dtoGetWellnessSurveyOutModel.Count(); i++)
                                {
                                    GetWellnessSurveyPotentialAnswer(dtoGetWellnessSurveyFormInModel.Token, dtoGetWellnessSurveyFormOutModel?.dtoGetWellnessSurveyOutModel[i]?.CustFormQuesID, dtoGetWellnessSurveyPotentialAnswerOutModel);

                                }
                                dtoGetWellnessSurveyFormOutModel.dtoGetWellnessSurveyPotentialAnswerOutModel = dtoGetWellnessSurveyPotentialAnswerOutModel;
                            }
                        }
                    }
                }

                return new Tuple<string, DtoGetWellnessSurveyFormOutModel>(message, dtoGetWellnessSurveyFormOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetWellnessSurveyFormInModel.Token);
                return null;
            }
        }

        public List<DtoGetWellnessSurveyPotentialAnswerOutModel> GetWellnessSurveyPotentialAnswer(string token, string CustFormQuesID, List<DtoGetWellnessSurveyPotentialAnswerOutModel> dtoGetWellnessSurveyPotentialAnswerOutModels)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                encryptKey = AESEncrypt.getEncryptKey(token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_WELL_SER_POTENTIAL_ANS, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = token;
                            oracleDB.oraCmd.Parameters.Add("P_CUST_FORM_QUES_ID", OracleDbType.Varchar2).Value = CustFormQuesID == "" ? null : aesEncrypt.ToDec(CustFormQuesID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                            oracleDB.oraAdp.Fill(oracleDB.dt);
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            if (message == "SUCCESS")
                            {
                                for (var i = 0; i < oracleDB.dt.Rows.Count; i++)
                                {
                                    var row = oracleDB.dt.Rows[i];
                                    var dtoGetWellnessSurveyPotentialAnswerOutModel = new DtoGetWellnessSurveyPotentialAnswerOutModel
                                    {
                                        CustPotAnsID = row["cust_pot_ans_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(row["cust_pot_ans_id"].ToString()),
                                        CustPotAnsDesc = row["cust_pot_ans_desc"].ToString(),
                                        CustPotQuesID = row["cust_form_ques_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(row["cust_form_ques_id"].ToString()),
                                        GatherDetailAnsReqFlag = row["gather_detail_ans_req_flag"].ToString(),
                                        MaxLength = row["max_length"] == DBNull.Value ? null : Convert.ToInt64(row["max_length"]),
                                        DisplaySeq = row["display_seq"] == DBNull.Value ? null : Convert.ToInt64(row["display_seq"]),
                                    };
                                    dtoGetWellnessSurveyPotentialAnswerOutModels.Add(dtoGetWellnessSurveyPotentialAnswerOutModel);
                                }
                            }
                        }
                    }
                }
                
                return dtoGetWellnessSurveyPotentialAnswerOutModels;
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, token);
                return null;
            }
        }
        #endregion

        #region  GetWellnessErrorList
        public Tuple<string, IEnumerable<DtoGetWellnessErrorListOutModel>> GetWellnessErrorList(DtoGetWellnessErrorListInModel dtoGetWellnessErrorListInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                IEnumerable<DtoGetWellnessErrorListOutModel> dtoGetWellnessErrorListOutModel = new Collection<DtoGetWellnessErrorListOutModel>();
                encryptKey = AESEncrypt.getEncryptKey(dtoGetWellnessErrorListInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetWellnessErrorListInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_WELLNESS_ERROR_LIST, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetWellnessErrorListInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_WEL_SUR_ID", OracleDbType.Varchar2).Value = dtoGetWellnessErrorListInModel.WelSurID == "" ? null : aesEncrypt.ToDec(dtoGetWellnessErrorListInModel.WelSurID.ToString());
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
                                    dtoGetWellnessErrorListOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                       select new DtoGetWellnessErrorListOutModel()
                                                                       {
                                                                           Section = dr["section"].ToString(),
                                                                           QuestionText = dr["question_text"].ToString(),
                                                                           ValidRangeFrom = dr["valid_range_from"].ToString(),
                                                                           ValidRangeTo = dr["valid_range_to"].ToString(),
                                                                           ValidRes = dr["valid_res"].ToString(),
                                                                           CustFormQuesID = dr["cust_form_ques_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["cust_form_ques_id"].ToString()),
                                                                           QuestionNumber = dr["question_number"].ToString()
                                                                       }).ToList();

                                }
                            }


                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetWellnessErrorListOutModel>>(message, dtoGetWellnessErrorListOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetWellnessErrorListInModel.Token);
                return null;
            }
        }

        #endregion

        #region  ManageWellnessSurvey
        public Tuple<string, string, DtoManageWellnessSurveyOutModel> ManageWellnessSurvey(DtoManageWellnessSurveyInModel dtoManageWellnessSurveyInModel)
        {
            try
            {
                string message = "";
                string outMessage = "";
                string encryptKey = "";
                DtoManageWellnessSurveyOutModel dtoManageWellnessSurveyOutModel = new DtoManageWellnessSurveyOutModel();
                encryptKey = AESEncrypt.getEncryptKey(dtoManageWellnessSurveyInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoManageWellnessSurveyInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.MNG_WELL_SURVEY, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoManageWellnessSurveyInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_WEL_SUR_ID", OracleDbType.Varchar2).Value = dtoManageWellnessSurveyInModel.WelSurID == "" ? null : aesEncrypt.ToDec(dtoManageWellnessSurveyInModel.WelSurID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_MODE", OracleDbType.Varchar2).Value = dtoManageWellnessSurveyInModel.Mode == "" ? null : dtoManageWellnessSurveyInModel.Mode.ToString();
                            ICollection<DtoWellCustFormInModel> dtoWellCustFormInModel = new Collection<DtoWellCustFormInModel>();
                            dtoManageWellnessSurveyInModel.dtoMngWellCustFormInModel.ForEach(x =>
                            {
                                dtoWellCustFormInModel.Add(new DtoWellCustFormInModel
                                {
                                    CustFormQuesID = Convert.ToInt64(x.CustFormQuesID = aesEncrypt.ToDec(x.CustFormQuesID == null ? null : (x.CustFormQuesID.ToString()))),
                                    CustFormAnsID = Convert.ToInt64(x.CustFormAnsID = aesEncrypt.ToDec(x.CustFormAnsID == null ? null : (x.CustFormAnsID.ToString()))),
                                    AnswerText = x.AnswerText == null ? null : Convert.ToString(x.AnswerText),
                                    AnswerType = x.AnswerType == null ? null : Convert.ToString(x.AnswerType),
                                    DetailedAnswerText = x.DetailedAnswerText == null ? null : Convert.ToString(x.DetailedAnswerText),
                                    PotentialAnswerID = Convert.ToInt64(x.PotentialAnswerID = aesEncrypt.ToDec(x.PotentialAnswerID == null ? null : (x.PotentialAnswerID.ToString()))),
                                    CustSelAnswer = x.CustSelAnswer == null ? null : Convert.ToString(x.CustSelAnswer),
                                    
                                });
                            });

                            OracleParameter addArray = new OracleParameter
                            {
                                ParameterName = "P_FILE",
                                OracleDbType = OracleDbType.Object,
                                UdtTypeName = "ecs.STU_WELL_CUST_FORM_TAB_TYPE",
                                Value = dtoWellCustFormInModel.ToArray()
                            };
                            oracleDB.oraCmd.Parameters.Add(addArray);                            
                            oracleDB.oraCmd.Parameters.Add("P_ATH_ALERT_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_RETURN_VAL", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraCmd.ExecuteNonQuery();
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            outMessage = oracleDB.oraCmd.Parameters["P_RETURN_VAL"].Value.ToString();
                            dtoManageWellnessSurveyOutModel.AthleteAlertMsg = oracleDB.oraCmd.Parameters["P_ATH_ALERT_MESSAGE"].Value.ToString();
                        }
                    }
                }
                return new Tuple<string, string, DtoManageWellnessSurveyOutModel>(message, outMessage == "null" ? "" : outMessage, dtoManageWellnessSurveyOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoManageWellnessSurveyInModel.Token);
                return null;
            }
        }

        #endregion
    }
}
