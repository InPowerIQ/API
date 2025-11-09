/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 

Thangadurai A                         17-Feb-2025                        Initial         
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_KONGiQ.AES_Services;
using DAL_KONGiQ.Extension;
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

                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_KONGIQ_WIDGET_LIST, oracleDB.oraCon);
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
                        Title = dtoGetMobileWidgetListOutModel.Title
                    });
                }
            }

            return dtoGetMobileWidgetListOutModels;
        }

        #endregion

        #region GetParentStudent
        public Tuple<string, IEnumerable<DtoGetParentStudentOutModel>> GetParentStudent(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                IEnumerable<DtoGetParentStudentOutModel> dtoGetParentStudentOutModel = new Collection<DtoGetParentStudentOutModel>();
                encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);
                var piiKeys = AESEncrypt.getPIIKeys(dtoBaseInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_PARENT_GUARDIAN, oracleDB.oraCon);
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
                                    dtoGetParentStudentOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                   select new DtoGetParentStudentOutModel()
                                                                   {
                                                                       PortUserID = dr["port_user_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["port_user_id"].ToString()),
                                                                       ParStuAccessID = dr["par_stu_access_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["par_stu_access_id"].ToString()),
                                                                       StudentName = pIIEncryption.ToPIIEnc(dr["student_name"].ToString()),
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
                return new Tuple<string, IEnumerable<DtoGetParentStudentOutModel>>(message, dtoGetParentStudentOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        #endregion

        #region MngAuthroizeStudentByParent

        public string MngAuthorizeStudentByParent(DtoMngAuthorizeStudentByParentInModel dtoMngAuthorizeStudentByParentInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                encryptKey = AESEncrypt.getEncryptKey(dtoMngAuthorizeStudentByParentInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoMngAuthorizeStudentByParentInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.MNG_AUTH_STU_BY_PARENT, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoMngAuthorizeStudentByParentInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_PAR_STU_ACCESS_ID", OracleDbType.Int64).Value = dtoMngAuthorizeStudentByParentInModel.ParStuAccessID == null ? null : aesEncrypt.ToDec(dtoMngAuthorizeStudentByParentInModel.ParStuAccessID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_MODE", OracleDbType.Varchar2).Value = dtoMngAuthorizeStudentByParentInModel.Mode;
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
                LogService.AddLog(ex, dtoMngAuthorizeStudentByParentInModel.Token);
                return null;
            }

        }
        #endregion

        #region GetMyProfile

        public Tuple<string, DtoGetMyProfileOutModel> GetMyProfile(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);
                string message = "";
                var piiKeys = AESEncrypt.getPIIKeys(dtoBaseInModel.Token);
                DtoGetMyProfileOutModel dtoGetMyProfileOutModel = new DtoGetMyProfileOutModel();
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            using (PIIEncryption pIIEncryption = new PIIEncryption(piiKeys.browserPublicKey, dtoBaseInModel.Token))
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
                                    if (oracleDB.dt.Rows.Count > 0)
                                    {
                                        dtoGetMyProfileOutModel.PtyID = oracleDB.dt.Rows[0]["pty_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(oracleDB.dt.Rows[0]["pty_id"].ToString());
                                        dtoGetMyProfileOutModel.AttID = oracleDB.dt.Rows[0]["att_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(oracleDB.dt.Rows[0]["att_id"].ToString());
                                        dtoGetMyProfileOutModel.GrpID = oracleDB.dt.Rows[0]["grp_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(oracleDB.dt.Rows[0]["grp_id"].ToString());
                                        dtoGetMyProfileOutModel.ParGuardID = oracleDB.dt.Rows[0]["par_guar_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(oracleDB.dt.Rows[0]["par_guar_id"].ToString());
                                        dtoGetMyProfileOutModel.StudentId = pIIEncryption.ToPIIEnc(oracleDB.dt.Rows[0]["student_id"].ToString());
                                        dtoGetMyProfileOutModel.StudentName = pIIEncryption.ToPIIEnc(oracleDB.dt.Rows[0]["student_name"].ToString());
                                        dtoGetMyProfileOutModel.LastName = pIIEncryption.ToPIIEnc(oracleDB.dt.Rows[0]["last_name"].ToString());
                                        dtoGetMyProfileOutModel.FirstName = pIIEncryption.ToPIIEnc(oracleDB.dt.Rows[0]["first_name"].ToString());
                                        dtoGetMyProfileOutModel.BirthDate = pIIEncryption.ToPIIEnc(oracleDB.dt.Rows[0]["birth_date"].ToString());
                                        dtoGetMyProfileOutModel.GroupName = oracleDB.dt.Rows[0]["group_name"].ToString();
                                        dtoGetMyProfileOutModel.Sport = oracleDB.dt.Rows[0]["Sport"].ToString();
                                        dtoGetMyProfileOutModel.SportPosition = oracleDB.dt.Rows[0]["sport_position"].ToString();
                                        dtoGetMyProfileOutModel.Email = oracleDB.dt.Rows[0]["email"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(oracleDB.dt.Rows[0]["email"].ToString());
                                        dtoGetMyProfileOutModel.Cell = oracleDB.dt.Rows[0]["cell"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(oracleDB.dt.Rows[0]["cell"].ToString());
                                    }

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

        #region GetSystemAlertMessage Start

        public Tuple<string, IEnumerable<DtoGetSystemAlertMessageOutModel>> GetSystemAlertMessage(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string encryptKey = "";
                string message = "";
                ICollection<DtoGetSystemAlertMessageOutModel> dtoGetSystemAlertMessageOutModel = new Collection<DtoGetSystemAlertMessageOutModel>();
                encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);

                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {

                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_MY_ALERT_MSG, oracleDB.oraCon);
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
                                    dtoGetSystemAlertMessageOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                        select new DtoGetSystemAlertMessageOutModel()
                                                                        {
                                                                            DisplayMessage = dr["display_message"].ToString(),
                                                                        }).ToList();
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetSystemAlertMessageOutModel>>(message, dtoGetSystemAlertMessageOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        #endregion GetSystemAlertMessage End

        #region GetMyUnreadInAppMsg Start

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
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_UNREAD_INAPP_MSG, oracleDB.oraCon);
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
        #endregion GetMyUnreadInAppMsg End

        #region GetMyUnreadInAppMsgCount Start

        public string GetUnreadInAppMsgCount(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string message = "";
                using (OracleDB oracleDB = new OracleDB())
                {
                    oracleDB.oraCmd = new OracleCommand(Procedures.GET_UNREAD_APP_CT, oracleDB.oraCon);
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
        #endregion GetMyUnreadInAppMsgCount End

        #region GetUnreadMsgCnt Start

        public string GetUnreadMsgCnt(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string message = "";
                using (OracleDB oracleDB = new OracleDB())
                {
                    oracleDB.oraCmd = new OracleCommand(Procedures.GET_UNREAD_MSG_CNT, oracleDB.oraCon);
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
        #endregion GetUnreadMsgCnt End

        #region GetFormsCount Start

        public Tuple<string, DtoGetFormsCountOutModel> GetFormsCount(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string encryptKey = "";
                string message = "";
                DtoGetFormsCountOutModel dtoGetFormsCountOutModel = new DtoGetFormsCountOutModel();
                encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);

                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_FORMS_CNT, oracleDB.oraCon);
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
                                    dtoGetFormsCountOutModel.CustomFormCnt = oracleDB.dt.Rows[0]["customForm_cnt"] == DBNull.Value ? null : Convert.ToInt64(oracleDB.dt.Rows[0]["customForm_cnt"].ToString());
                                    dtoGetFormsCountOutModel.WellnessFormCnt = oracleDB.dt.Rows[0]["wellnessForm_cnt"] == DBNull.Value ? null : Convert.ToInt64(oracleDB.dt.Rows[0]["wellnessForm_cnt"].ToString());

                                }
                            }
                        }
                    }
                }
                return new Tuple<string, DtoGetFormsCountOutModel>(message, dtoGetFormsCountOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        #endregion

        #region GetIncompleteForm Start

        public Tuple<string, IEnumerable<DtoGetIncompleteFormOutModel>> GetIncompleteForm(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string encryptKey = "";
                string message = "";
                ICollection<DtoGetIncompleteFormOutModel> dtoGetIncompleteFormOutModel = new Collection<DtoGetIncompleteFormOutModel>();
                encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);

                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_INCOMPLETE_FORM, oracleDB.oraCon);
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
                                    dtoGetIncompleteFormOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                    select new DtoGetIncompleteFormOutModel()
                                                                    {
                                                                        CampaignID = dr["campaign_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["campaign_id"].ToString()),
                                                                        CampaignDesc = dr["campaign"].ToString(),
                                                                        FormType = dr["form_type"].ToString(),
                                                                        CustFormID = dr["cust_form_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["cust_form_id"].ToString()),
                                                                        WelSurID = dr["wel_sur_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["wel_sur_id"].ToString()),

                                                                    }).ToList();
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetIncompleteFormOutModel>>(message, dtoGetIncompleteFormOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion GetMyUnreadInAppMsg End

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

        #region GetUserName Start

        public Tuple<string, DtoGetUserNameOutModel> GetMyUserName(DtoBaseInModel dtoBaseInModel)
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
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_MY_CNCT_USER_NAME, oracleDB.oraCon);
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
                                    using PIIEncryption pIIEncryption = new(piiKeys.browserPublicKey, dtoBaseInModel.Token);
                                    dtoGetUserNameOutModel.Portusername = pIIEncryption.ToPIIEnc(oracleDB.dt.Rows[0]["port_user_name"].ToString());
                                    //dtoGetUserNameOutModel.Password = pIIEncryption.ToPIIEnc(oracleDB.dt.Rows[0]["password"].ToString());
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

        #region GetCovid19Status Start

        public string GetCovid19Status(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string message = "";
                using (OracleDB oracleDB = new OracleDB())
                {
                    oracleDB.oraCmd = new OracleCommand(Procedures.GET_COVID_19_STATUS, oracleDB.oraCon);
                    oracleDB.oraCmd.BindByName = true;
                    oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                    oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoBaseInModel.Token;
                    oracleDB.oraCmd.Parameters.Add("retVal", OracleDbType.Varchar2, 4000).Direction = ParameterDirection.ReturnValue;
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
        #endregion GetCovid19Status End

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
                            oracleDB.oraCmd = new OracleCommand(Procedures.CHANGE_STU_PAR_PWD, oracleDB.oraCon);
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

        #region  GetParentDetails
        public Tuple<string, IEnumerable<DtoGetParentDetailsOutModel>> GetParentDetails(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                IEnumerable<DtoGetParentDetailsOutModel> dtoGetParentDetailsOutModel = new Collection<DtoGetParentDetailsOutModel>();
                var piiKeys = AESEncrypt.getPIIKeys(dtoBaseInModel.Token);
                encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            using (PIIEncryption pIIEncryption = new PIIEncryption(piiKeys.browserPublicKey, dtoBaseInModel.Token))
                            {
                                oracleDB.oraCmd = new OracleCommand(Procedures.GET_PARENT_DETAILS, oracleDB.oraCon);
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
                                        dtoGetParentDetailsOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                       select new DtoGetParentDetailsOutModel()
                                                                       {
                                                                           Name = pIIEncryption.ToPIIEnc(dr["name"].ToString()),
                                                                           Address1 = pIIEncryption.ToPIIEnc(dr["address1"].ToString()),
                                                                           Address2 = pIIEncryption.ToPIIEnc(dr["address2"].ToString()),
                                                                           Email = pIIEncryption.ToPIIEnc(dr["email"].ToString()),
                                                                           CellPhone = pIIEncryption.ToPIIEnc(dr["cell_phone"].ToString()),
                                                                           OptOutEmails = dr["optout_emails"].ToString(),
                                                                           OptOutMsgs = dr["optout_msgs"].ToString(),
                                                                           EmailVerifiedFlag = dr["emailverifiedflag"].ToString(),
                                                                           CellVerifiedFlag = dr["cellverifiedflag"].ToString(),
                                                                       }).ToList();

                                    }
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetParentDetailsOutModel>>(message, dtoGetParentDetailsOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion

        #region  GetState
        public Tuple<string, IEnumerable<DtoGetStateOutModel>> GetState(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                IEnumerable<DtoGetStateOutModel> dtoGetStateOutModel = new Collection<DtoGetStateOutModel>();
                encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_STATE, oracleDB.oraCon);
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
                                    dtoGetStateOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                           select new DtoGetStateOutModel()
                                                           {
                                                               StateID = dr["state_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["state_id"].ToString()),
                                                               StateName = dr["state_name"].ToString(),
                                                               StateCode = dr["state_code"].ToString(),
                                                           }).ToList();

                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetStateOutModel>>(message, dtoGetStateOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        #endregion

        #region MngParentGuardians
        public string MngParentGuardians(MngParentGuardiansInModel mngParentGuardiansInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                encryptKey = AESEncrypt.getEncryptKey(mngParentGuardiansInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, mngParentGuardiansInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.MNG_PARENT_GUARDIANS, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = mngParentGuardiansInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_ADDRESS_1", OracleDbType.Varchar2).Value = mngParentGuardiansInModel.Address1 == null ? null : mngParentGuardiansInModel.Address1.ToString();
                            oracleDB.oraCmd.Parameters.Add("P_ADDRESS_2", OracleDbType.Varchar2).Value = mngParentGuardiansInModel.Address2 == null ? null : mngParentGuardiansInModel.Address2.ToString();
                            oracleDB.oraCmd.Parameters.Add("P_CITY", OracleDbType.Varchar2).Value = mngParentGuardiansInModel.City == null ? null : mngParentGuardiansInModel.City.ToString();
                            oracleDB.oraCmd.Parameters.Add("P_STATE", OracleDbType.Varchar2).Value = mngParentGuardiansInModel.State == null ? null : mngParentGuardiansInModel.State.ToString();
                            oracleDB.oraCmd.Parameters.Add("P_ZIP", OracleDbType.Varchar2).Value = mngParentGuardiansInModel.Zip == null ? null : mngParentGuardiansInModel.Zip.ToString();
                            oracleDB.oraCmd.Parameters.Add("P_EMAIL", OracleDbType.Varchar2).Value = mngParentGuardiansInModel.Email == null ? null : mngParentGuardiansInModel.Email.ToString();
                            oracleDB.oraCmd.Parameters.Add("P_CELL_PHONE", OracleDbType.Varchar2).Value = mngParentGuardiansInModel.CellPhone == null ? null : mngParentGuardiansInModel.CellPhone.ToString();
                            oracleDB.oraCmd.Parameters.Add("P_OPT_OUT_OF_EMAILS", OracleDbType.Varchar2).Value = mngParentGuardiansInModel.OptOutOfEmails == null ? null : mngParentGuardiansInModel.OptOutOfEmails.ToString();
                            oracleDB.oraCmd.Parameters.Add("P_OPT_OUT_OF_TEXT_MESSAGES", OracleDbType.Varchar2).Value = mngParentGuardiansInModel.OptOutOfTextMessages == null ? null : mngParentGuardiansInModel.OptOutOfTextMessages.ToString();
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
                LogService.AddLog(ex, mngParentGuardiansInModel.Token);
                return null;
            }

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
    }
}
