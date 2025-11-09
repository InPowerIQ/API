/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Ruba P                      	        13-Feb-2025               		   Initial
         
------------------------------------------------------------------------------------------------------------------------------------------------------*/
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
    public class CustomFormsDAL
    {
        #region GetCustForms
        public Tuple<string, IEnumerable<DtoGetFormsOutModel>> GetCustomForms(DtoGetCustFormsInModel dtoGetCustFormsInModel)
        {
            string encKey = "";
            string pmsg = "";
            ICollection<DtoGetFormsOutModel> getFormsOutModel = new Collection<DtoGetFormsOutModel>();
            try
            {
                encKey = AESEncrypt.getEncryptKey(dtoGetCustFormsInModel.Token);
                if (encKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encKey, dtoGetCustFormsInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_CUSTOM_FORMS, oracleDB.oraCon);
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetCustFormsInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_TYPE", OracleDbType.Varchar2).Value = dtoGetCustFormsInModel.Type;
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
                                    getFormsOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                        select new DtoGetFormsOutModel()
                                                        {
                                                            CampaignID = dr["campaign_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["campaign_id"].ToString()),
                                                            CampaignDescription = dr["campaign"] == DBNull.Value ? null : dr["campaign"].ToString(),
                                                            StartDate = dr["camp_start_date"] == DBNull.Value ? null : Convert.ToDateTime(dr["Camp_start_date"].ToString()),
                                                            EndDate = dr["camp_end_date"] == DBNull.Value ? null : Convert.ToDateTime(dr["Camp_end_date"].ToString()),
                                                            CustomFormID = dr["cust_form_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["cust_form_id"].ToString()),
                                                            SubmittedDate = dr["submitted_date"] == DBNull.Value ? null : Convert.ToDateTime(dr["submitted_date"].ToString()),
                                                            FormDesc = dr["form_desc"].ToString(),
                                                        }).ToList();
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetFormsOutModel>>(pmsg, getFormsOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetCustFormsInModel.Token);
                return null;
            }
        }
        #endregion GetCustForms       
        #region GetCustFormDetails
        public Tuple<string, DtoGetCustomFormsOutModel> GetCustFormDetails(DtoGetCustomFormInModel getCustomFormInModel)
        {
            string encKey = "";
            string? pmsg = "";
            try
            {
                DtoGetCustomFormsOutModel getCustomFormsOutModel = new DtoGetCustomFormsOutModel();
                ICollection<DtoSectionOutModel> sectionOutModel = new Collection<DtoSectionOutModel>();
                ICollection<DtoGetPotentialAnswersOutModel> dtogetPotentialAnswersOutModel = new Collection<DtoGetPotentialAnswersOutModel>();
                encKey = AESEncrypt.getEncryptKey(getCustomFormInModel.Token);
                using (OracleDB oracleDB = new OracleDB())
                {
                    if (encKey != "")
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encKey, getCustomFormInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_CUST_FORM_DET, oracleDB.oraCon);
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = getCustomFormInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_CAMPAIGN_ID", OracleDbType.Int64).Value = aesEncrypt.ToDec(getCustomFormInModel.CampaignID);
                            oracleDB.oraCmd.Parameters.Add("P_CUST_FORM_ID", OracleDbType.Int64).Value = aesEncrypt.ToDec(getCustomFormInModel.CustomFormID);
                            oracleDB.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_OUT_POT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                            oracleDB.oraAdp.Fill(oracleDB.ds);
                            pmsg = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            if (pmsg == "SUCCESS")
                            {
                                if (oracleDB.ds.Tables.Count > 0)
                                {
                                    if (oracleDB.ds.Tables[0].Rows.Count > 0)
                                    {
                                        sectionOutModel = (from DataRow dr in oracleDB.ds.Tables[0].Rows
                                                           select new DtoSectionOutModel()
                                                           {
                                                               MainControlID = dr["main_control_id"] == DBNull.Value ? null : dr["main_control_id"].ToString(),
                                                               DetailAnsControlID = dr["det_ans_control_id"] == DBNull.Value ? null : dr["det_ans_control_id"].ToString(),
                                                               QuesSequenceNumber = dr["que_seq_number"] == DBNull.Value ? null : Convert.ToInt64(dr["que_seq_number"]),
                                                               CustFormPanelID = dr["cust_form_panel_id"] == DBNull.Value ? null : Convert.ToInt64(dr["cust_form_panel_id"]),
                                                               PanelDesc = dr["panel_desc"] == DBNull.Value ? null : dr["panel_desc"].ToString(),
                                                               SectionCount = dr["section_count"] == DBNull.Value ? null : Convert.ToDecimal(dr["section_count"]),
                                                               SectionText = dr["section_desc"] == DBNull.Value ? null : dr["section_desc"].ToString(),
                                                               CustFormQuesID = dr["cust_form_ques_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["cust_form_ques_id"].ToString()),
                                                               QuestionNumber = dr["question_number"] == DBNull.Value ? null : dr["question_number"].ToString(),
                                                               QuestionText = dr["question_text"] == DBNull.Value ? null : dr["question_text"].ToString(),
                                                               CusAnsID = dr["cust_form_ans_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["cust_form_ans_id"].ToString()),
                                                               CusAnsText = dr["answer_text"] == DBNull.Value ? null : dr["answer_text"].ToString(),
                                                               CusDetailAnsText = dr["detailed_answer_text"] == DBNull.Value ? null : dr["detailed_answer_text"].ToString(),
                                                               AnsSelections = dr["answer_selections"] == DBNull.Value ? null : dr["answer_selections"].ToString(),
                                                               AnswerType = dr["answer_type"] == DBNull.Value ? null : dr["answer_type"].ToString(),
                                                               Decimals = dr["decimals"] == DBNull.Value ? null : Convert.ToInt64(dr["decimals"]),
                                                               GatherDetailAnsFlag = dr["gather_detail_ans_flag"] == DBNull.Value ? null : dr["gather_detail_ans_flag"].ToString(),
                                                               RequiredFlag = dr["required_flag"] == DBNull.Value ? null : dr["required_flag"].ToString(),
                                                               GatherDetailAnsReqFlag = dr["gather_detail_ans_req_flag"] == DBNull.Value ? null : dr["gather_detail_ans_req_flag"].ToString(),
                                                               CustFormSecID = dr["cust_form_sec_id"] == DBNull.Value ? null : Convert.ToInt64(dr["cust_form_sec_id"]),
                                                               PanelHintText = dr["panel_hint_text"] == DBNull.Value ? null : dr["panel_hint_text"].ToString(),
                                                               SectionHintText = dr["section_hint_text"] == DBNull.Value ? null : dr["section_hint_text"].ToString(),
                                                               HintText = dr["question_hint_text"] == DBNull.Value ? null : dr["question_hint_text"].ToString(),
                                                               HelpText = dr["question_help_text"] == DBNull.Value ? null : dr["question_help_text"].ToString(),
                                                               QuesLength = dr["ques_length"] == DBNull.Value ? null : Convert.ToDecimal(dr["ques_length"]),
                                                               DatevalidationRangeFrom = dr["validation_range_from"] == DBNull.Value ? null : dr["validation_range_from"].ToString(),
                                                               DatevalidationRangeTo = dr["Validation_range_to"] == DBNull.Value ? null : dr["Validation_range_to"].ToString()
                                                           }).ToList();
                                    }
                                    if (oracleDB.ds.Tables[1].Rows.Count > 0)
                                    {
                                        dtogetPotentialAnswersOutModel = (from DataRow dr in oracleDB.ds.Tables[1].Rows
                                                                          select new DtoGetPotentialAnswersOutModel()
                                                                          {
                                                                              cust_pot_ans_id = Convert.ToInt64(dr["cust_pot_ans_id"]),
                                                                              PotentialAnswer = dr["description"].ToString(),
                                                                              cust_form_ques_id = aesEncrypt.ToEnc(dr["cust_form_ques_id"].ToString()),
                                                                              gather_detail_ans_req_flag = dr["gather_detail_ans_req_flag"].ToString(),
                                                                              display_seq = Convert.ToInt64(dr["display_seq"]),
                                                                              Maxlength = Convert.ToDecimal(dr["max_length"])
                                                                          }).ToList();
                                    }
                                }
                                DtoGetCustomFormsOutModel getFinalCustomFormsOutModel = new DtoGetCustomFormsOutModel()
                                {
                                    dtoSectionOutModel = sectionOutModel.ToList(),
                                    dtoGetPotentialAnswersOutModel = dtogetPotentialAnswersOutModel.ToList(),
                                };
                                return new Tuple<string, DtoGetCustomFormsOutModel>(pmsg, getFinalCustomFormsOutModel);
                            }
                        }
                    }
                    return new Tuple<string, DtoGetCustomFormsOutModel>(pmsg, getCustomFormsOutModel);
                }
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, getCustomFormInModel.Token);
                return null;
            }
        }
        #endregion GetCustFormDetails
        #region GetAutoSaveUpdateAnswer
        public Tuple<string, string> GetAutoSaveUpdateAnswer(DtoSaveAutoCFInModel saveCustomFormsInModel)
        {          
            try
            {
                string encKey = "";
                string pmsg = ""; string? pAnsID = string.Empty;
                encKey = AESEncrypt.getEncryptKey(saveCustomFormsInModel.Token);
                if (encKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encKey, saveCustomFormsInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.MNG_CUS_FORM_AUTO_SAVE, oracleDB.oraCon);
                            oracleDB.oraCmd.BindByName = false;
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = saveCustomFormsInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_CAMPAIGN_ID", OracleDbType.Int64).Value = (saveCustomFormsInModel.CampaignID == null) ? null : aesEncrypt.ToDec(saveCustomFormsInModel.CampaignID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_ANSWER_TEXT", OracleDbType.Clob).Value = (saveCustomFormsInModel.AnswerText == null) ? null : saveCustomFormsInModel.AnswerText;
                            oracleDB.oraCmd.Parameters.Add("P_DETAIL_ANSWER_TEXT", OracleDbType.Varchar2).Value = (saveCustomFormsInModel.DetailAnswerText == null) ? null : saveCustomFormsInModel.DetailAnswerText;
                            oracleDB.oraCmd.Parameters.Add("P_ANSWER_ID", OracleDbType.Int64).Value = (saveCustomFormsInModel.AnsID == null) ? null : aesEncrypt.ToDec(saveCustomFormsInModel.AnsID);
                            oracleDB.oraCmd.Parameters.Add("P_POT_ANS", OracleDbType.Varchar2).Value = (saveCustomFormsInModel.PotAns == null) ? null : saveCustomFormsInModel.PotAns;
                            oracleDB.oraCmd.Parameters.Add("P_QUES_ID", OracleDbType.Int64).Value = aesEncrypt.ToDec(saveCustomFormsInModel.QuesID);
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_OUT_ANS_ID", OracleDbType.Int64, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraCmd.ExecuteNonQuery();
                            pmsg = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            pAnsID = oracleDB.oraCmd.Parameters["P_OUT_ANS_ID"].Value.ToString() == "null" ? null : aesEncrypt.ToEnc(oracleDB.oraCmd.Parameters["P_OUT_ANS_ID"].Value.ToString());
                            if (pmsg == "SUCCESS")
                            {
                                return new Tuple<string, string>(pmsg, pAnsID);
                            }
                        }
                    }
                }
                return new Tuple<string, string>(pmsg, pAnsID);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, saveCustomFormsInModel.Token);
                return null;
            }
        }
        #endregion GetAutoSaveUpdateAnswer
        #region CustomFormSubmit
        public Tuple<string, string> CustomFormSubmit(DtoCustomFormSubmitInModel dtoCustomFormSubmitInModel)
        {
            try
            {
                string message = "";
                string outMessage = "";
                string encryptKey = "";
                encryptKey = AESEncrypt.getEncryptKey(dtoCustomFormSubmitInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoCustomFormSubmitInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.MNG_CUST_FORM_SUBMIT, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoCustomFormSubmitInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_CAMPAIGN_ID", OracleDbType.Int64).Value = (dtoCustomFormSubmitInModel.CampaignID == "") ? null : aesEncrypt.ToDec(dtoCustomFormSubmitInModel.CampaignID);
                            oracleDB.oraCmd.Parameters.Add("P_OUT_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.ExecuteNonQuery();
                            outMessage = oracleDB.oraCmd.Parameters["P_OUT_MESSAGE"].Value.ToString();
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                        }
                    }
                }
                return new Tuple<string, string>(message, outMessage == "null" ? "" : outMessage);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoCustomFormSubmitInModel.Token);
                return null;
            }

        }
        #endregion CustomFormSubmit
        #region GetCFErrorList
        public Tuple<string, IEnumerable<DtoGetCFErrorListOutModel>> GetCFErrorList(DtoGetCFErrorListInModel dtoGetCFErrorListInModel)
        {           
            try
            {
                string encKey = "";
                string message = "";
                ICollection<DtoGetCFErrorListOutModel> dtoGetCFErrorListOutModel = new Collection<DtoGetCFErrorListOutModel>();
                encKey = AESEncrypt.getEncryptKey(dtoGetCFErrorListInModel.Token);
                if (encKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encKey, dtoGetCFErrorListInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_CF_ERROR_LIST, oracleDB.oraCon);
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetCFErrorListInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_CAMPAIGN_ID", OracleDbType.Int64).Value = (dtoGetCFErrorListInModel.CampaignID == "") ? null : aesEncrypt.ToDec(dtoGetCFErrorListInModel.CampaignID);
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
                                    dtoGetCFErrorListOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                 select new DtoGetCFErrorListOutModel()
                                                                 {
                                                                     Panel = dr["panel"] == DBNull.Value ? null : dr["panel"].ToString(),
                                                                     DisplaySeq = dr["panel_seq"] == DBNull.Value ? null : Convert.ToInt64(dr["panel_seq"]),
                                                                     Section = dr["section"] == DBNull.Value ? null : dr["section"].ToString(),
                                                                     QuestionText = dr["question_text"] == DBNull.Value ? null : dr["question_text"].ToString(),
                                                                     ValidationRangeFrom = dr["valid_range_from"].ToString() == null ? null : Convert.ToString(dr["valid_range_from"].ToString()),
                                                                     ValidationRangeTo = dr["valid_range_to"].ToString() == null ? null : Convert.ToString(dr["valid_range_to"].ToString()),
                                                                     ValidationResult = dr["valid_res"].ToString() == null ? null : Convert.ToString(dr["valid_res"].ToString()),
                                                                     CustFormQuesID = dr["cust_form_ques_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["cust_form_ques_id"].ToString()),
                                                                     QuestionNumber = dr["question_number"] == DBNull.Value ? null : dr["question_number"].ToString()
                                                                 }).ToList();
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetCFErrorListOutModel>>(message, dtoGetCFErrorListOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetCFErrorListInModel.Token);
                return null;
            }
        }
        #endregion GetCFErrorList
    }
}
