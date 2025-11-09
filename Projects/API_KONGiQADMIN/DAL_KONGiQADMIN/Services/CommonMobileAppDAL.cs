/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 

Usman S                             04-Apr-2025                        Initial       
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_KONGiQADMIN.AES_Services;
using DAL_KONGiQADMIN.Extension;
using DAL_KONGiQADMIN.Helpers;
using DAL_KONGiQADMIN.Models;
using DAL_KONGiQADMIN.OracleConnectionServices;
using DAL_KONGiQADMIN.PII_Services;
using Oracle.ManagedDataAccess.Client;
using System.Collections.ObjectModel;
using System.Data;
using System.Reflection;

namespace DAL_KONGiQADMIN.Services
{
    public class CommonMobileAppDAL
    {

        #region GetMyMobileWidgetItems
        public Tuple<string, IEnumerable<DtoGetMobWidgetOutModel>> GetMyMobileWidgetItems(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string encryptKey = "";
                string message = "";
                string MobWidget = "";
                ICollection<DtoGetMobWidgetOutModel> dtoGetMobWidgetOutModel = new Collection<DtoGetMobWidgetOutModel>();
                encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);

                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {

                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_KONGIQ_ADMIN_WID_LIST, oracleDB.oraCon);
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
                                    dtoGetMobWidgetOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                               select new DtoGetMobWidgetOutModel()
                                                               {
                                                                   WidConCode = dr["wid_con_code"].ToString() == null ? null : Convert.ToString(dr["wid_con_code"].ToString()),
                                                                   ConIconFileName = dr["con_icon_file_name"] == null ? null : Convert.ToString(dr["con_icon_file_name"].ToString()),
                                                                   ConMenuAction = dr["con_menu_action"] == null ? null : Convert.ToString(dr["con_menu_action"].ToString()),
                                                                   DisplaySeq = Convert.ToInt64(dr["display_seq"] == DBNull.Value ? null : Convert.ToInt64(dr["display_seq"])),
                                                                   ContainerDesc = dr["description"] == null ? null : Convert.ToString(dr["description"].ToString()),
                                                                   LandingPage = dr["landing_page"] == null ? null : Convert.ToString(dr["landing_page"].ToString()),
                                                                   MobWidgetItemList = GetMobileWidgetList(dr["mob_widget_item_list"].ToString()),
                                                               }).ToList();
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetMobWidgetOutModel>>(message, dtoGetMobWidgetOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }


        public List<DtoGetMobileWidgetListOutModel> GetMobileWidgetList(string MobWidget)
        {
            List<DtoGetMobileWidgetListOutModel> dtoGetMobileWidgetListOutModels = new List<DtoGetMobileWidgetListOutModel>();
            List<string> WidgetRow = MobWidget.Trim().Split("~").ToList();

            foreach (string WidgetItems in WidgetRow)
            {
                if (WidgetItems != "")
                {
                    DtoGetMobileWidgetListOutModel dtoGetMobileWidgetListOutModel = new DtoGetMobileWidgetListOutModel();
                    dtoGetMobileWidgetListOutModel.WidItemCode = WidgetItems.Split("|")[0] == "" ? null : WidgetItems.Split("|")[0];
                    dtoGetMobileWidgetListOutModel.ItemDesc = WidgetItems.Split("|")[1] == "" ? null : WidgetItems.Split("|")[1];
                    dtoGetMobileWidgetListOutModel.ItemType = WidgetItems.Split("|")[2] == "" ? null : WidgetItems.Split("|")[2];
                    dtoGetMobileWidgetListOutModel.MenuAction = WidgetItems.Split("|")[3] == "" ? null : WidgetItems.Split("|")[3];
                    dtoGetMobileWidgetListOutModel.IconFileName = WidgetItems.Split("|")[4] == "" ? null : WidgetItems.Split("|")[4];
                    dtoGetMobileWidgetListOutModel.TintColor = WidgetItems.Split("|")[5] == "" ? null : WidgetItems.Split("|")[5];
                    dtoGetMobileWidgetListOutModel.Title = WidgetItems.Split("|")[6] == "" ? null : WidgetItems.Split("|")[6];
                    dtoGetMobileWidgetListOutModels.Add(new DtoGetMobileWidgetListOutModel
                    {
                        WidItemCode = dtoGetMobileWidgetListOutModel.WidItemCode,
                        ItemDesc = dtoGetMobileWidgetListOutModel.ItemDesc,
                        ItemType = dtoGetMobileWidgetListOutModel.ItemType,
                        MenuAction = dtoGetMobileWidgetListOutModel.MenuAction,
                        IconFileName = dtoGetMobileWidgetListOutModel.IconFileName,
                        TintColor = dtoGetMobileWidgetListOutModel.TintColor,
                        Title = dtoGetMobileWidgetListOutModel.Title,
                    });
                }
            }

            return dtoGetMobileWidgetListOutModels;
        }

        #endregion

        #region InsMobileErrors Start
        public string InsMobileErrorAfterLogin(DtoInsMobileErrorAfterLoginInModel dtoInsMobileErrorAfterLoginInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                encryptKey = AESEncrypt.getEncryptKey(dtoInsMobileErrorAfterLoginInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoInsMobileErrorAfterLoginInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.SET_LOG_APP_VALS, oracleDB.oraCon);
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.Parameters.Add("P_API_NAME", OracleDbType.Varchar2).Value = dtoInsMobileErrorAfterLoginInModel.ApiName;
                            oracleDB.oraCmd.Parameters.Add("P_CONTROLLER_NAME", OracleDbType.Varchar2).Value = dtoInsMobileErrorAfterLoginInModel.ControllerName;
                            oracleDB.oraCmd.Parameters.Add("P_METHOD_NAME", OracleDbType.Varchar2).Value = dtoInsMobileErrorAfterLoginInModel.MethodName;
                            oracleDB.oraCmd.Parameters.Add("P_ERROR_MSG", OracleDbType.Varchar2).Value = dtoInsMobileErrorAfterLoginInModel.ErrorMessage;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoInsMobileErrorAfterLoginInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_APP_NAME", OracleDbType.Varchar2).Value = dtoInsMobileErrorAfterLoginInModel.AppName == null ? null : dtoInsMobileErrorAfterLoginInModel.AppName;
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
                LogService.AddLog(ex, dtoInsMobileErrorAfterLoginInModel.Token);
                return null;
            }
        }
        #endregion InsMobileErrors

        #region Change password Start
        public Tuple<string, string> ChangePassword(DtoChangePasswordInModel dtoChangePasswordInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                string outMessage = "";
                encryptKey = AESEncrypt.getEncryptKey(dtoChangePasswordInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoChangePasswordInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.CHANGE_PWD, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoChangePasswordInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_OLDPASSWORD", OracleDbType.Varchar2).Value = dtoChangePasswordInModel.OldPassword.ToString();
                            oracleDB.oraCmd.Parameters.Add("P_NEWPASSWORD", OracleDbType.Varchar2).Value = dtoChangePasswordInModel.NewPassword.ToString();
                            oracleDB.oraCmd.Parameters.Add("P_RETURN_VAL", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraCmd.ExecuteNonQuery();
                            outMessage = oracleDB.oraCmd.Parameters["P_RETURN_VAL"].Value.ToString();
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                        }
                    }
                }
                return new Tuple<string, string>(message, outMessage == "null" ? "" : outMessage);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoChangePasswordInModel.Token);
                return null;
            }
        }
        #endregion

        #region ManageAlertAllergy Start
        public string ManageAlertAllergy(DtoManageAlertAllergyInModel dtoManageAlertAllergyInModel)
        {
            try
            {
                string message = "";

                string encryptKey = "";
                encryptKey = AESEncrypt.getEncryptKey(dtoManageAlertAllergyInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoManageAlertAllergyInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.MNG_ADS_STU_ALLERGY, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoManageAlertAllergyInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_STU_ALLERGY_ID", OracleDbType.Int64).Value = dtoManageAlertAllergyInModel.StuAllergyID == null ? null : aesEncrypt.ToDec(dtoManageAlertAllergyInModel.StuAllergyID);
                            oracleDB.oraCmd.Parameters.Add("P_ALLERGY_ID", OracleDbType.Int64).Value = dtoManageAlertAllergyInModel.AllergyID == null ? null : aesEncrypt.ToDec(dtoManageAlertAllergyInModel.AllergyID);
                            oracleDB.oraCmd.Parameters.Add("P_STU_ALLERGY_DESC", OracleDbType.Varchar2).Value = dtoManageAlertAllergyInModel.StuAllergyDesc == null ? null : dtoManageAlertAllergyInModel.StuAllergyDesc.ToString();
                            oracleDB.oraCmd.Parameters.Add("P_STU_ID", OracleDbType.Int64).Value = dtoManageAlertAllergyInModel.StuID == null ? null : aesEncrypt.ToDec(dtoManageAlertAllergyInModel.StuID);
                            oracleDB.oraCmd.Parameters.Add("P_CONFIDENTIAL_FLAG", OracleDbType.Varchar2).Value = dtoManageAlertAllergyInModel.ConfidentialFlag == null ? null : dtoManageAlertAllergyInModel.ConfidentialFlag;
                            oracleDB.oraCmd.Parameters.Add("P_COMMENTS", OracleDbType.Varchar2).Value = dtoManageAlertAllergyInModel.Comments == null ? null : dtoManageAlertAllergyInModel.Comments;
                            oracleDB.oraCmd.Parameters.Add("P_MODE", OracleDbType.Varchar2).Value = dtoManageAlertAllergyInModel.Mode;
                            oracleDB.oraCmd.Parameters.Add("P_VW_ATHLETIC_FLAG", OracleDbType.Varchar2).Value = dtoManageAlertAllergyInModel.VwAthleticFlag == null ? null : dtoManageAlertAllergyInModel.VwAthleticFlag;
                            oracleDB.oraCmd.Parameters.Add("P_VW_HEALTH_FLAG", OracleDbType.Varchar2).Value = dtoManageAlertAllergyInModel.VwHealthFlag == null ? null : dtoManageAlertAllergyInModel.VwHealthFlag;
                            oracleDB.oraCmd.Parameters.Add("P_VW_COUNSEL_FLAG", OracleDbType.Varchar2).Value = dtoManageAlertAllergyInModel.VwCouncelFlag == null ? null : dtoManageAlertAllergyInModel.VwCouncelFlag;
                            oracleDB.oraCmd.Parameters.Add("P_APPT_EMR_FLAG", OracleDbType.Varchar2).Value = dtoManageAlertAllergyInModel.ApptEmrFlag == null ? null : dtoManageAlertAllergyInModel.ApptEmrFlag;
                            oracleDB.oraCmd.Parameters.Add("P_APPLICATION_NAME", OracleDbType.Varchar2).Value = dtoManageAlertAllergyInModel.ApplicationName == null ? null : dtoManageAlertAllergyInModel.ApplicationName;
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
                LogService.AddLog(ex, dtoManageAlertAllergyInModel.Token);
                return null;
            }

        }
        #endregion  End

        #region GetBillableFlagCount Start

        public string GetBillableFlagCount(DtoGetBillableFlagCountInModel dtoGetBillableFlagCountInModel)
        {
            try
            {
                string encryptKey = "";
                string message = "";
                encryptKey = AESEncrypt.getEncryptKey(dtoGetBillableFlagCountInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetBillableFlagCountInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_BILLABLE_FLAG_CNT, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetBillableFlagCountInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_INJ_INC_ID", OracleDbType.Int64).Value = dtoGetBillableFlagCountInModel.InjIncID == null ? null : aesEncrypt.ToDec(dtoGetBillableFlagCountInModel.InjIncID);
                            oracleDB.oraCmd.Parameters.Add("retVal", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.ReturnValue;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraCmd.ExecuteNonQuery();
                            message = oracleDB.oraCmd.Parameters["retVal"].Value.ToString();

                        }
                    }
                }
                return message;
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetBillableFlagCountInModel.Token);
                return null;
            }
        }

        #endregion

        #region GetPartyDetails Start

        public Tuple<string, DtoGetPartyDetailsOutModel> GetPartyDetails(DtoGetPartyDetailsInModel dtoGetPartyDetailsInModel)
        {
            try
            {
                string encryptKey = "";
                string message = "";
                DtoGetPartyDetailsOutModel dtoGetPartyDetailsOutModel = new DtoGetPartyDetailsOutModel();
                encryptKey = AESEncrypt.getEncryptKey(dtoGetPartyDetailsInModel.Token);
                var piiKeys = AESEncrypt.getPIIKeys(dtoGetPartyDetailsInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetPartyDetailsInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_PARTY_DETAILS, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetPartyDetailsInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_TEAM_EVENT_APPT_ID", OracleDbType.Int64).Value = dtoGetPartyDetailsInModel.TeamEventApptID == null ? null : aesEncrypt.ToDec(dtoGetPartyDetailsInModel.TeamEventApptID);
                            oracleDB.oraCmd.Parameters.Add("P_PAGE_NAME", OracleDbType.Varchar2).Value = dtoGetPartyDetailsInModel.PageName == null ? null : dtoGetPartyDetailsInModel.PageName.ToString();
                            oracleDB.oraCmd.Parameters.Add("P_STUDENT_ID", OracleDbType.Varchar2).Value = dtoGetPartyDetailsInModel.StudentID == null ? null : dtoGetPartyDetailsInModel.StudentID.ToString();
                            oracleDB.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                            oracleDB.oraAdp.Fill(oracleDB.dt);
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            if (message == "SUCCESS")
                            {
                                using PIIEncryption pIIEncryption = new(piiKeys.browserPublicKey, dtoGetPartyDetailsInModel.Token);
                                if (oracleDB.dt.Rows.Count > 0)
                                {
                                    dtoGetPartyDetailsOutModel.PtyID = oracleDB.dt.Rows[0]["pty_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(oracleDB.dt.Rows[0]["pty_id"].ToString());
                                    dtoGetPartyDetailsOutModel.StuID = oracleDB.dt.Rows[0]["stu_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(oracleDB.dt.Rows[0]["stu_id"].ToString());
                                    dtoGetPartyDetailsOutModel.PtyName = pIIEncryption.ToPIIEnc(oracleDB.dt.Rows[0]["pty_name"].ToString());
                                    dtoGetPartyDetailsOutModel.AttID = oracleDB.dt.Rows[0]["att_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(oracleDB.dt.Rows[0]["att_id"].ToString());
                                    dtoGetPartyDetailsOutModel.CovidResult = oracleDB.dt.Rows[0]["covid_result"].ToString();
                                    dtoGetPartyDetailsOutModel.PageName = oracleDB.dt.Rows[0]["page_name"].ToString();
                                    dtoGetPartyDetailsOutModel.PrvCovidResult = oracleDB.dt.Rows[0]["prv_covid_result"].ToString();
                                    dtoGetPartyDetailsOutModel.Covid19TstTxnID = oracleDB.dt.Rows[0]["covid_19_tst_txn_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(oracleDB.dt.Rows[0]["covid_19_tst_txn_id"].ToString());
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, DtoGetPartyDetailsOutModel>(message, dtoGetPartyDetailsOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetPartyDetailsInModel.Token);
                return null;
            }
        }

        #endregion

        #region GetTeamEventAppts
        public Tuple<string, IEnumerable<DtoGetTeamEventApptsOutModel>> GetTeamEventAppts(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string encryptKey = "";
                string message = "";
                ICollection<DtoGetTeamEventApptsOutModel> dtoGetTeamEventApptsOutModel = new Collection<DtoGetTeamEventApptsOutModel>();
                encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);

                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {

                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_TEAM_EVENT_APPTS, oracleDB.oraCon);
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
                                    dtoGetTeamEventApptsOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                    select new DtoGetTeamEventApptsOutModel()
                                                                    {
                                                                        TeamEvntApptID = dr["team_event_appt_id"].ToString() == null ? null : aesEncrypt.ToEnc(dr["team_event_appt_id"].ToString()),
                                                                        TeamEventDesc = dr["team_event_desc"] == null ? null : Convert.ToString(dr["team_event_desc"].ToString()),
                                                                    }).ToList();
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetTeamEventApptsOutModel>>(message, dtoGetTeamEventApptsOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion

        #region ManageCovidTestResult Start
        public string ManageCovidTestResult(DtoManageCovidTestResultInModel dtoManageCovidTestResultInModel)
        {
            try
            {
                string message = "";

                string encryptKey = "";
                encryptKey = AESEncrypt.getEncryptKey(dtoManageCovidTestResultInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoManageCovidTestResultInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.MNG_COVID_TEST_RESULT, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoManageCovidTestResultInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_PTY_ID", OracleDbType.Int64).Value = dtoManageCovidTestResultInModel.PtyID == null ? null : aesEncrypt.ToDec(dtoManageCovidTestResultInModel.PtyID);
                            oracleDB.oraCmd.Parameters.Add("P_TEAM_EVENT_APPT_ID", OracleDbType.Int64).Value = dtoManageCovidTestResultInModel.TeamEventApptID == null ? null : aesEncrypt.ToDec(dtoManageCovidTestResultInModel.TeamEventApptID);
                            oracleDB.oraCmd.Parameters.Add("P_TEMP_CLEAR_FLAG", OracleDbType.Varchar2).Value = dtoManageCovidTestResultInModel.TempClearFlag == null ? null : dtoManageCovidTestResultInModel.TempClearFlag.ToString();
                            oracleDB.oraCmd.Parameters.Add("P_MODE", OracleDbType.Varchar2).Value = dtoManageCovidTestResultInModel.Mode == null ? null : dtoManageCovidTestResultInModel.Mode.ToString();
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
                LogService.AddLog(ex, dtoManageCovidTestResultInModel.Token);
                return null;
            }

        }
        #endregion  End

        #region GetAttachmentTypes
        public Tuple<string, IEnumerable<DtoGetAttachmentTypesOutModel>> GetAttachmentTypes(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                IEnumerable<DtoGetAttachmentTypesOutModel> dtoGetAttachmentTypesOutModel = new Collection<DtoGetAttachmentTypesOutModel>();
                encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_ATTACHMENT_TYPES, oracleDB.oraCon);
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
                                    dtoGetAttachmentTypesOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                     select new DtoGetAttachmentTypesOutModel()
                                                                     {
                                                                         AttTypID = dr["att_typ_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["att_typ_id"].ToString()),
                                                                         AttTypCode = dr["att_typ_code"].ToString(),
                                                                         TypDesc = dr["description"].ToString(),
                                                                     }).ToList();
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetAttachmentTypesOutModel>>(message, dtoGetAttachmentTypesOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion

        #region GetCov19Groups
        public Tuple<string, IEnumerable<DtoGetCov19GroupsOutModel>> GetCov19Groups(DtoGetCov19GroupsInModel dtoGetCov19GroupsInModel)
        {
            try
            {
                string encryptKey = "";
                string message = "";
                ICollection<DtoGetCov19GroupsOutModel> dtoGetCov19GroupsOutModel = new Collection<DtoGetCov19GroupsOutModel>();
                encryptKey = AESEncrypt.getEncryptKey(dtoGetCov19GroupsInModel.Token);

                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetCov19GroupsInModel.Token))
                        {

                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_COVID19_GROUPS, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetCov19GroupsInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_TEAM_EVENT_APPT_ID", OracleDbType.Int64).Value = dtoGetCov19GroupsInModel.TeamEventApptID == null ? null : aesEncrypt.ToDec(dtoGetCov19GroupsInModel.TeamEventApptID);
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
                                    dtoGetCov19GroupsOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                 select new DtoGetCov19GroupsOutModel()
                                                                 {
                                                                     Covid19GrpTypID = dr["covid_19_grp_typ_id"].ToString() == null ? null : Convert.ToString(dr["covid_19_grp_typ_id"].ToString()),
                                                                     Covid19GrpCode = dr["covid_19_grp_code"] == null ? null : Convert.ToString(dr["covid_19_grp_code"].ToString()),
                                                                     Covid19Desc = dr["covid_19_desc"] == null ? null : Convert.ToString(dr["covid_19_desc"].ToString()),
                                                                 }).ToList();
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetCov19GroupsOutModel>>(message, dtoGetCov19GroupsOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetCov19GroupsInModel.Token);
                return null;
            }
        }
        #endregion

        #region GetMyUnreadInAppMsg 
        public Tuple<string, IEnumerable<DtoGetMyUnreadInAppMsgOutModel>> GetUnreadInAppMsg(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string encryptKey = "";
                string message = "";
                ICollection<DtoGetMyUnreadInAppMsgOutModel> dtoGetMyUnreadInAppMsgOutModel = new Collection<DtoGetMyUnreadInAppMsgOutModel>();
                encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);

                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_ADM_UNREAD_IN_APP_MSG, oracleDB.oraCon);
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
                                    dtoGetMyUnreadInAppMsgOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                      select new DtoGetMyUnreadInAppMsgOutModel()
                                                                      {
                                                                          InAppMsg = dr["in_app_msg"].ToString(),
                                                                          MsgFrom = dr["msg_from"].ToString(),
                                                                          MessageTime = dr["message_time"].ToString() == "" ? null : Convert.ToDateTime(dr["message_time"].ToString())
                                                                      }).ToList();
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetMyUnreadInAppMsgOutModel>>(message, dtoGetMyUnreadInAppMsgOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion  

        #region GetMyUnreadInAppMsgCount 
        public string GetUnreadInAppMsgCount(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string message = "";
                using (OracleDB oracleDB = new OracleDB())
                {
                    oracleDB.oraCmd = new OracleCommand(Procedures.GET_ADM_UNREAD_IN_APP_MSG_CNT, oracleDB.oraCon);
                    oracleDB.oraCmd.BindByName = true;
                    oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                    oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoBaseInModel.Token;
                    oracleDB.oraCmd.Parameters.Add("retVal", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.ReturnValue;
                    oracleDB.oraCmd.CommandTimeout = 0;
                    oracleDB.oraCmd.ExecuteNonQuery();
                    message = oracleDB.oraCmd.Parameters["retVal"].Value.ToString();
                }
                return message;
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion  

        #region GetUnreadMsgCnt 

        public string GetUnreadMsgCnt(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string message = "";
                using (OracleDB oracleDB = new OracleDB())
                {
                    oracleDB.oraCmd = new OracleCommand(Procedures.GET_ADM_UNREAD_MSG_CNT, oracleDB.oraCon);
                    oracleDB.oraCmd.BindByName = true;
                    oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                    oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoBaseInModel.Token;
                    oracleDB.oraCmd.Parameters.Add("retVal", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.ReturnValue;
                    oracleDB.oraCmd.CommandTimeout = 0;
                    oracleDB.oraCmd.ExecuteNonQuery();
                    message = oracleDB.oraCmd.Parameters["retVal"].Value.ToString();
                }
                return message;
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion  

        #region GetSurveyAlertNotificationCnt 

        public string GetSurveyAlertNotificationCnt(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string message = "";
                using (OracleDB oracleDB = new OracleDB())
                {
                    oracleDB.oraCmd = new OracleCommand(Procedures.GET_ADM_UNREAD_SURVEY_CNT, oracleDB.oraCon);
                    oracleDB.oraCmd.BindByName = true;
                    oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                    oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoBaseInModel.Token;
                    oracleDB.oraCmd.Parameters.Add("retVal", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.ReturnValue;
                    oracleDB.oraCmd.CommandTimeout = 0;
                    oracleDB.oraCmd.ExecuteNonQuery();
                    message = oracleDB.oraCmd.Parameters["retVal"].Value.ToString();
                }
                return message;
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion  

        #region GetAdmUnreadSurveyAlert 

        public Tuple<string, IEnumerable<DtoGetAdmUnreadSurveyAlertOutModel>> GetAdmUnreadSurveyAlert(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string encryptKey = "";
                string message = "";
                ICollection<DtoGetAdmUnreadSurveyAlertOutModel> dtoGetAdmUnreadSurveyAlertOutModel = new Collection<DtoGetAdmUnreadSurveyAlertOutModel>();
                encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);

                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {

                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_ADM_UNREAD_SURVEY_ALERT, oracleDB.oraCon);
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
                                    dtoGetAdmUnreadSurveyAlertOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                          select new DtoGetAdmUnreadSurveyAlertOutModel()
                                                                          {
                                                                              SurveyDesc = dr["survey_desc"].ToString(),
                                                                              MsgFrom = dr["msg_from"].ToString(),
                                                                              MessageTime = Convert.ToDateTime(dr["message_time"].ToString()),
                                                                          }).ToList();
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetAdmUnreadSurveyAlertOutModel>>(message, dtoGetAdmUnreadSurveyAlertOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        #endregion

        #region GetTeamEvents 

        public Tuple<string, IEnumerable<DtoGetTeamEventsOutModel>> GetTeamEvents(DtoGetTeamEventsInModel dtoGetTeamEventsInModel)
        {
            try
            {
                string encryptKey = "";
                string message = "";
                ICollection<DtoGetTeamEventsOutModel> dtoGetTeamEventsOutModel = new Collection<DtoGetTeamEventsOutModel>();
                encryptKey = AESEncrypt.getEncryptKey(dtoGetTeamEventsInModel.Token);

                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetTeamEventsInModel.Token))
                        {

                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_MY_EVENTS, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetTeamEventsInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_EVENT_DATE", OracleDbType.Date).Value = dtoGetTeamEventsInModel.EventDate == null ? null : Convert.ToDateTime(dtoGetTeamEventsInModel.EventDate);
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
                                    dtoGetTeamEventsOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                select new DtoGetTeamEventsOutModel()
                                                                {
                                                                    FromTime = Convert.ToDateTime(dr["from_time"].ToString()),
                                                                    ToTime = Convert.ToDateTime(dr["to_time"].ToString()),
                                                                    Venue = dr["venue"].ToString(),
                                                                    ToolTip = dr["tooltip"].ToString(),
                                                                    Subject = dr["subject"].ToString(),
                                                                    ColorCode = dr["color_code"].ToString(),
                                                                }).ToList();
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetTeamEventsOutModel>>(message, dtoGetTeamEventsOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetTeamEventsInModel.Token);
                return null;
            }
        }

        #endregion

        #region GetUserName Start

        public Tuple<string, DtoGetUserNameOutModel> GetUserName(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string encryptKey = "";
                string message = "";
                DtoGetUserNameOutModel dtoGetUserNameOutModel = new DtoGetUserNameOutModel();
                encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);
                var piiKeys = AESEncrypt.getPIIKeys(dtoBaseInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_USER_NAME, oracleDB.oraCon);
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
                                    dtoGetUserNameOutModel.PortUserID = oracleDB.dt.Rows[0]["port_user_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(oracleDB.dt.Rows[0]["port_user_id"].ToString());
                                    dtoGetUserNameOutModel.UserName = pIIEncryption.ToPIIEnc(oracleDB.dt.Rows[0]["username"].ToString());
                                    dtoGetUserNameOutModel.UserNameFlag = oracleDB.dt.Rows[0]["user_name_flag"].ToString();
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, DtoGetUserNameOutModel>(message, dtoGetUserNameOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        #endregion

        #region GetMyProfile Start

        public Tuple<string, DtoGetMyProfileOutModel> GetMyProfile(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                DtoGetMyProfileOutModel dtoGetMyProfileOutModel = new DtoGetMyProfileOutModel();
                encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);
                var piiKeys = AESEncrypt.getPIIKeys(dtoBaseInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_MY_PROFILE, oracleDB.oraCon);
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
                                    dtoGetMyProfileOutModel.GrpNum = oracleDB.dt.Rows[0]["grp_num"].ToString();
                                    dtoGetMyProfileOutModel.GrpName = oracleDB.dt.Rows[0]["name"].ToString();
                                    dtoGetMyProfileOutModel.GrpID = oracleDB.dt.Rows[0]["grp_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(oracleDB.dt.Rows[0]["grp_id"].ToString());
                                    dtoGetMyProfileOutModel.GrpInsID = oracleDB.dt.Rows[0]["grp_ins_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(oracleDB.dt.Rows[0]["grp_ins_id"].ToString());
                                    dtoGetMyProfileOutModel.PortUserID = oracleDB.dt.Rows[0]["port_user_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(oracleDB.dt.Rows[0]["port_user_id"].ToString());
                                    dtoGetMyProfileOutModel.PortAppName = oracleDB.dt.Rows[0]["port_app_name"].ToString();
                                    dtoGetMyProfileOutModel.MultiGrpFlag = oracleDB.dt.Rows[0]["flag"].ToString();
                                    dtoGetMyProfileOutModel.Email = oracleDB.dt.Rows[0]["email"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(oracleDB.dt.Rows[0]["email"].ToString());
                                    dtoGetMyProfileOutModel.Cell = oracleDB.dt.Rows[0]["cell"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(oracleDB.dt.Rows[0]["cell"].ToString());

                                }
                            }
                        }
                    }
                }
                return new Tuple<string, DtoGetMyProfileOutModel>(message, dtoGetMyProfileOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        #endregion 
        #region UpdChangeUserID Start

        public Tuple<string, string> UpdChangeUserID(DtoUpdChangeUserIDInModel dtoUpdChangeUserIDInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoUpdChangeUserIDInModel.Token);
                string message = "";
                string outMessage = "";
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesObj = new AESEncrypt(encryptKey, dtoUpdChangeUserIDInModel.Token))
                        {

                            oracleDB.oraCmd = new OracleCommand(Procedures.CHANGE_USERNAME_APP, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoUpdChangeUserIDInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_PASSWORD", OracleDbType.Varchar2).Value = dtoUpdChangeUserIDInModel.Password.ToString();
                            oracleDB.oraCmd.Parameters.Add("P_NEW_USERNAME", OracleDbType.Varchar2).Value = dtoUpdChangeUserIDInModel.NewUserName.ToString();
                            oracleDB.oraCmd.Parameters.Add("P_OUT_MSG", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraCmd.ExecuteNonQuery();
                            outMessage = oracleDB.oraCmd.Parameters["P_OUT_MSG"].Value.ToString();
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();

                        }
                    }
                }

                return new Tuple<string, string>(message, outMessage == "null" ? "" : outMessage);
            }

            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoUpdChangeUserIDInModel.Token);
                return null;
            }
        }

        #endregion

        #region CheckAvailableUserId

        public Tuple<string, string> CheckAvailableUserId(DtoCheckAvailableUserIDInModel dtoCheckAvailableUserIDInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoCheckAvailableUserIDInModel.Token);
                string message = "";
                string outMessage = "";
                if (encryptKey != "")
                {
                    using (OracleDB oracle = new OracleDB())
                    {
                        using (AESEncrypt aesObj = new AESEncrypt(encryptKey, dtoCheckAvailableUserIDInModel.Token))
                        {
                            oracle.oraCmd = new OracleCommand(Procedures.CHK_AVAILABLE_USERID, oracle.oraCon);
                            oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracle.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoCheckAvailableUserIDInModel.Token;
                            oracle.oraCmd.Parameters.Add("P_NEW_USERNAME", OracleDbType.Varchar2).Value = dtoCheckAvailableUserIDInModel.NewUserName.ToString().ToHTMLEncoded();
                            oracle.oraCmd.Parameters.Add("P_OUT_MSG", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracle.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracle.oraCmd.CommandTimeout = 0;
                            oracle.oraCmd.ExecuteNonQuery();
                            outMessage = oracle.oraCmd.Parameters["P_OUT_MSG"].Value.ToString();
                            message = oracle.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                        }
                    }
                }
                return new Tuple<string, string>(message, outMessage == "null" ? "" : outMessage);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoCheckAvailableUserIDInModel.Token);
                return null;
            }

        }

        #endregion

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

        #region ManageCovidTestResultImage Start
        public string ManageCovidTestResultImage(DtoManageCovidTestResultImageInModel dtoManageCovidTestResultImageInModel, string fileName)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                encryptKey = AESEncrypt.getEncryptKey(dtoManageCovidTestResultImageInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoManageCovidTestResultImageInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.MNG_COVID_TEST_RESULT_IMG, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoManageCovidTestResultImageInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_PTY_ID", OracleDbType.Int64).Value = dtoManageCovidTestResultImageInModel.PtyID == null ? null : aesEncrypt.ToDec(dtoManageCovidTestResultImageInModel.PtyID);
                            oracleDB.oraCmd.Parameters.Add("P_TEAM_EVENT_APPT_ID", OracleDbType.Int64).Value = dtoManageCovidTestResultImageInModel.TeamEventApptID == null ? null : aesEncrypt.ToDec(dtoManageCovidTestResultImageInModel.TeamEventApptID);
                            oracleDB.oraCmd.Parameters.Add("P_TEMP_CLEAR_FLAG", OracleDbType.Varchar2).Value = dtoManageCovidTestResultImageInModel.TempClearFlag == null ? null : dtoManageCovidTestResultImageInModel.TempClearFlag.ToString();
                            oracleDB.oraCmd.Parameters.Add("P_MODE", OracleDbType.Varchar2).Value = dtoManageCovidTestResultImageInModel.Mode == null ? null : dtoManageCovidTestResultImageInModel.Mode.ToString();
                            oracleDB.oraCmd.Parameters.Add("P_FILE_NAME", OracleDbType.Varchar2).Value = fileName;
                            oracleDB.oraCmd.Parameters.Add("P_DESCRIPTION", OracleDbType.Varchar2).Value = "Covid Test Results - " + String.Format("{0:HHmmssffff}", DateTime.Now);
                            oracleDB.oraCmd.Parameters.Add("P_TEST_TYPE", OracleDbType.Varchar2).Value = dtoManageCovidTestResultImageInModel.TestType == null ? null : dtoManageCovidTestResultImageInModel.TestType.ToString();
                            oracleDB.oraCmd.Parameters.Add("P_TEST_RESULT", OracleDbType.Varchar2).Value = dtoManageCovidTestResultImageInModel.TestResult == null ? null : dtoManageCovidTestResultImageInModel.TestResult.ToString();
                            oracleDB.oraCmd.Parameters.Add("P_ANOTHER_TEST", OracleDbType.Varchar2).Value = dtoManageCovidTestResultImageInModel.AnotherTest == null ? null : dtoManageCovidTestResultImageInModel.AnotherTest.ToString();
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
                LogService.AddLog(ex, dtoManageCovidTestResultImageInModel.Token);
                return null;
            }

        }
        #endregion  End

        #region Mng_Attachments
        public Tuple<string, string> MngAttachments(DtoMngAttachmentInModel dtoMngAttachmentInModel)
        {

            try
            {
                string message = "";
                string outMessage = "";
                string encryptKey = AESEncrypt.getEncryptKey(dtoMngAttachmentInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracle = new OracleDB())
                    {
                        using (AESEncrypt objAESEncrypt = new AESEncrypt(encryptKey, dtoMngAttachmentInModel.Token))
                        {
                            oracle.oraCmd = new OracleCommand(Procedures.MNG_PROFILE_ATTACHMENTS, oracle.oraCon);
                            oracle.oraCmd.BindByName = true;
                            oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracle.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoMngAttachmentInModel.Token;
                            OracleParameter AttID = new OracleParameter("P_ATT_ID", OracleDbType.Int64);
                            AttID.Direction = ParameterDirection.InputOutput;
                            oracle.oraCmd.Parameters.Add(AttID);
                            string Mode = dtoMngAttachmentInModel.Mode;
                            AttID.Value = dtoMngAttachmentInModel.AttID == "" ? null : objAESEncrypt.ToDec(dtoMngAttachmentInModel.AttID.ToString());
                            oracle.oraCmd.Parameters.Add("P_PTY_ID", OracleDbType.Int64).Value = dtoMngAttachmentInModel.PtyID == null ? null : objAESEncrypt.ToDec(dtoMngAttachmentInModel.PtyID.ToString());
                            oracle.oraCmd.Parameters.Add("P_MODE", OracleDbType.Varchar2).Value = dtoMngAttachmentInModel.Mode;
                            oracle.oraCmd.Parameters.Add("P_FILE_BYTE", OracleDbType.Blob).Value = dtoMngAttachmentInModel.FileByte == null ? null : dtoMngAttachmentInModel.FileByte;
                            oracle.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracle.oraCmd.Connection = oracle.oraCon;
                            oracle.oraCmd.CommandTimeout = 0;
                            oracle.oraCmd.ExecuteNonQuery();
                            outMessage = oracle.oraCmd.Parameters["P_ATT_ID"].Value.ToString() == "null" ? "null" : objAESEncrypt.ToEnc(oracle.oraCmd.Parameters["P_ATT_ID"].Value.ToString());
                            message = oracle.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                        }
                    }
                }
                return new Tuple<string, string>(message, outMessage == "null" ? "" : outMessage);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoMngAttachmentInModel.Token);
                return null;
            }

        }
        #endregion Mng_Attachments

    }
}
