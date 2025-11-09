/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Thangadurai A                         17-Feb-2025                        Initial         
------------------------------------------------------------------------------------------------------------------------------------------------------*/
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
    public class NotificationsDAL
    {
        #region  GetAppNotifications
        public Tuple<string, IEnumerable<DtoGetAppNotificationsOutModel>> GetAppNotifications(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                IEnumerable<DtoGetAppNotificationsOutModel> dtoGetAppNotificationsOutModel = new Collection<DtoGetAppNotificationsOutModel>();
                encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_APP_NOTIFICATION, oracleDB.oraCon);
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
                                    dtoGetAppNotificationsOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                       select new DtoGetAppNotificationsOutModel()
                                                                       {
                                                                           MsgTxnID = dr["msg_txn_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["msg_txn_id"].ToString()),
                                                                           SenderPortUserID = dr["sender_port_user_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["sender_port_user_id"].ToString()),
                                                                           MsgDesc = dr["msg_desc"].ToString(),
                                                                           PushMsg = dr["push_notification_msg"].ToString(),
                                                                           MsgFrom = dr["msg_from"].ToString(),
                                                                           Type = dr["type"].ToString(),
                                                                           MsgSentDate = dr["msg_sent_date"] == DBNull.Value ? null : String.Format("{0:MM-dd-yyyy hh:mm tt}", dr["msg_sent_date"]).ToString() + " (" + dr["wrk_time_zone_code"].ToString() + ")",
                                                                           MsgTxnRecpID = dr["msg_txn_recp_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["msg_txn_recp_id"].ToString()),
                                                                           RecpAckPushFlag = dr["recp_ack_push_flag"].ToString(),
                                                                           NotifyReadOrder = dr["notify_read_order"].ToString(),
                                                                           AllowAckFlag = dr["allow_ack_flag"].ToString(),
                                                                       }).ToList();

                                }
                            }
                            

                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetAppNotificationsOutModel>>(message, dtoGetAppNotificationsOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        #endregion

        #region UpdateAppNotifications

        public string UpdateAppNotifications(DtoUpdAppNotificationsInModel dtoUpdAppNotificationsInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                encryptKey = AESEncrypt.getEncryptKey(dtoUpdAppNotificationsInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoUpdAppNotificationsInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.UPD_APP_NOTIFICATION, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoUpdAppNotificationsInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_MSG_TXN_ID", OracleDbType.Int64).Value = dtoUpdAppNotificationsInModel.MsgTxnID == null ? null : aesEncrypt.ToDec(dtoUpdAppNotificationsInModel.MsgTxnID.ToString());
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
                LogService.AddLog(ex, dtoUpdAppNotificationsInModel.Token);
                return null;
            }

        }
        #endregion

        #region GetMyMsgTransactionsDetails
        public Tuple<string, DtoGetMsgtransactionsDetailsOutModel> GetMyMsgTransactionsDetails(DtoGetMsgtransactionsDetailsInModel dtoGetMsgtransactionsDetailsInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoGetMsgtransactionsDetailsInModel.Token);
                string message = "";

                DtoGetMsgDataOutModel getMsgDataOutModel = new DtoGetMsgDataOutModel();
                DtoGetParentCountOutModel getParentCountOutModel = new DtoGetParentCountOutModel();
                DtoGetMsgtransactionsDetailsOutModel dtoGetMsgtransactionsDetailsOutModel = new DtoGetMsgtransactionsDetailsOutModel();
                var piiKeys = AESEncrypt.getPIIKeys(dtoGetMsgtransactionsDetailsInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetMsgtransactionsDetailsInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_MSG_TXN_DTL, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetMsgtransactionsDetailsInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_MSG_TXN_ID", OracleDbType.Varchar2).Value = dtoGetMsgtransactionsDetailsInModel.MsgTxnID == null ? null : aesEncrypt.ToDec(dtoGetMsgtransactionsDetailsInModel.MsgTxnID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_NOTIFY_TYPE", OracleDbType.Varchar2).Value = dtoGetMsgtransactionsDetailsInModel.NotifyType;
                            oracleDB.oraCmd.Parameters.Add("P_MSG_DATA_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_PARENT_COUNT_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                            oracleDB.oraAdp.Fill(oracleDB.ds);
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            if (message == "SUCCESS")
                            {
                                if (oracleDB.ds.Tables.Count > 0)
                                {
                                    using PIIEncryption pIIEncryption = new(piiKeys.browserPublicKey, dtoGetMsgtransactionsDetailsInModel.Token);
                                    if (oracleDB.ds.Tables[0].Rows.Count > 0)
                                    {
                                        getMsgDataOutModel.SmsFlag = oracleDB.ds.Tables[0].Rows[0]["sms_flag"].ToString();
                                        getMsgDataOutModel.TextMsg = oracleDB.ds.Tables[0].Rows[0]["text_msg"].ToString();
                                        getMsgDataOutModel.EmailFlag = oracleDB.ds.Tables[0].Rows[0]["email_flag"].ToString();
                                        getMsgDataOutModel.EmailMsg = oracleDB.ds.Tables[0].Rows[0]["email_msg"].ToString();
                                        getMsgDataOutModel.Subject = oracleDB.ds.Tables[0].Rows[0]["subject"].ToString();
                                        getMsgDataOutModel.NotFlag = oracleDB.ds.Tables[0].Rows[0]["not_flag"].ToString();
                                        getMsgDataOutModel.NotMsg = oracleDB.ds.Tables[0].Rows[0]["not_msg"].ToString();
                                        getMsgDataOutModel.InAppFlag = oracleDB.ds.Tables[0].Rows[0]["in_app_flag"].ToString();
                                        getMsgDataOutModel.InAppMsg = oracleDB.ds.Tables[0].Rows[0]["in_app_msg"].ToString();
                                        getMsgDataOutModel.MsgFrom = oracleDB.ds.Tables[0].Rows[0]["msg_from"].ToString();
                                        getMsgDataOutModel.MsgDesc = oracleDB.ds.Tables[0].Rows[0]["msg_txn_desc"].ToString();
                                        getMsgDataOutModel.MsgSentDate = oracleDB.ds.Tables[0].Rows[0]["msg_sent_date"] == DBNull.Value ? null :string.Format("{0:MM-dd-yyyy hh:mm tt}", oracleDB.ds.Tables[0].Rows[0]["msg_sent_date"]).ToString() + " (" + oracleDB.ds.Tables[0].Rows[0]["wrk_time_zone_code"].ToString() + ")";
                                        getMsgDataOutModel.SmsAckFlag = oracleDB.ds.Tables[0].Rows[0]["sms_ack_flag"].ToString();
                                        getMsgDataOutModel.EmailAckFlag = oracleDB.ds.Tables[0].Rows[0]["email_ack_flag"].ToString();
                                        getMsgDataOutModel.AckPushNote = oracleDB.ds.Tables[0].Rows[0]["ack_push_note"].ToString();
                                        getMsgDataOutModel.InAppAck = oracleDB.ds.Tables[0].Rows[0]["in_app_ack"].ToString();
                                        getMsgDataOutModel.MsgTxnRecpID = oracleDB.ds.Tables[0].Rows[0]["msg_txn_recp_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(oracleDB.ds.Tables[0].Rows[0]["msg_txn_recp_id"].ToString());
                                        getMsgDataOutModel.AllowReplyFlag = oracleDB.ds.Tables[0].Rows[0]["allow_reply_flag"].ToString();
                                        getMsgDataOutModel.ParentMsgCount = oracleDB.ds.Tables[0].Rows[0]["parent_msg_count"].ToString();
                                        getMsgDataOutModel.SenderPortUserID = oracleDB.ds.Tables[0].Rows[0]["sender_port_user_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(oracleDB.ds.Tables[0].Rows[0]["sender_port_user_id"].ToString());
                                        getMsgDataOutModel.RecipientName = pIIEncryption.ToPIIEnc(oracleDB.ds.Tables[0].Rows[0]["recipient_name"].ToString());
                                        getMsgDataOutModel.WrkTimeZoneCode = oracleDB.ds.Tables[0].Rows[0]["wrk_time_zone_code"].ToString();
                                        getMsgDataOutModel.AllowAckFlag = oracleDB.ds.Tables[0].Rows[0]["allow_ack_flag"].ToString();
                                    }
                                    if (oracleDB.ds.Tables[1].Rows.Count > 0)
                                    {
                                        getParentCountOutModel.MsgTxnID = oracleDB.ds.Tables[1].Rows[0]["msg_txn_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(oracleDB.ds.Tables[1].Rows[0]["msg_txn_id"].ToString());
                                        getParentCountOutModel.RepliedMsgTime = oracleDB.ds.Tables[1].Rows[0]["replied_msg_time"] == DBNull.Value ? null : Convert.ToDateTime(oracleDB.ds.Tables[1].Rows[0]["replied_msg_time"].ToString());
                                        getParentCountOutModel.InAppFlag = oracleDB.ds.Tables[1].Rows[0]["in_app_flag"].ToString();
                                        getParentCountOutModel.InAppMsg = oracleDB.ds.Tables[1].Rows[0]["in_app_msg"].ToString();
                                        getParentCountOutModel.ReplyTimezone = oracleDB.ds.Tables[1].Rows[0]["reply_time_zone"].ToString();
                                    }


                                }


                            }
                        }
                    }

                }
                {
                    dtoGetMsgtransactionsDetailsOutModel.dtoGetMsgDataOutModel = getMsgDataOutModel;
                    dtoGetMsgtransactionsDetailsOutModel.dtoGetParentCountOutModel = getParentCountOutModel;
                };
                return new Tuple<string, DtoGetMsgtransactionsDetailsOutModel>(message, dtoGetMsgtransactionsDetailsOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetMsgtransactionsDetailsInModel.Token);
                return null;
            }
        }
        #endregion

        #region GetMyMsgTxns
        public Tuple<string, DtoGetMyMsgTxnsOutModel> GetMyMsgTxns(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                ICollection<DtoGetMsgTxnsOutModel> dtoGetMsgTxnsOutModel = new Collection<DtoGetMsgTxnsOutModel>();
                ICollection<DtoGetMyUnreadInAppMsgOutModel> dtoGetMyUnreadInAppMsgOutModel = new Collection<DtoGetMyUnreadInAppMsgOutModel>();
                encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_MY_MSG_TRANSACTION, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoBaseInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_MSG_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_UNREAD_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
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
                                        dtoGetMsgTxnsOutModel = (from DataRow dr in oracleDB.ds.Tables[0].Rows
                                                                 select new DtoGetMsgTxnsOutModel()
                                                                 {
                                                                     MsgTxnID = dr["msg_txn_ID"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["msg_txn_ID"].ToString()),
                                                                     SenderPortUserID = dr["sender_port_user_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["sender_port_user_id"].ToString()),
                                                                     MsgDesc = dr["msg_desc"].ToString(),
                                                                     MsgFrom = dr["msg_from"].ToString(),
                                                                     Type = dr["type"].ToString(),
                                                                     MsgTxnRecpID = dr["msg_txn_recp_ID"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["msg_txn_recp_ID"].ToString()),
                                                                     MsgSentDate = dr["sent_date"] == DBNull.Value ? null : String.Format("{0:MM-dd-yyyy hh:mm tt}", dr["sent_date"]).ToString() + " (" + dr["wrk_time_zone_code"].ToString() + ")",
                                                                     SmsAckFlag = dr["sms_ack_flag"].ToString(),
                                                                     EmailAckFlag = dr["email_ack_flag"].ToString(),
                                                                     RecpAckInApp = dr["recp_ack_in_app"].ToString(),
                                                                     NotifyReadOrder = dr["notify_read_order"].ToString(),
                                                                     WrkTimeZoneCode = dr["wrk_time_zone_code"].ToString(),
                                                                     AllowAckFlag = dr["allow_ack_flag"].ToString(),
                                                                 }).ToList();
                                    }
                                    if (oracleDB.ds.Tables[1].Rows.Count > 0)
                                    {
                                        dtoGetMyUnreadInAppMsgOutModel = (from DataRow dr in oracleDB.ds.Tables[1].Rows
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
                }
                DtoGetMyMsgTxnsOutModel dtoGetMyMsgTxnsOutModel = new DtoGetMyMsgTxnsOutModel()
                {
                    dtoGetMsgTxnsOutModel = dtoGetMsgTxnsOutModel.ToList(),
                    dtoGetMyUnreadInAppMsgOutModel = dtoGetMyUnreadInAppMsgOutModel.ToList(),
                };
                return new Tuple<string, DtoGetMyMsgTxnsOutModel>(message, dtoGetMyMsgTxnsOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion

        #region GetMessageTransaction
        public Tuple<string, IEnumerable<DtoGetMessageTransactionOutModel>> GetMessageTransaction(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                IEnumerable<DtoGetMessageTransactionOutModel> dtoGetMessageTransactionOutModel = new Collection<DtoGetMessageTransactionOutModel>();
                encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_MSG_TRANSACTION, oracleDB.oraCon);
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
                                    dtoGetMessageTransactionOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                             select new DtoGetMessageTransactionOutModel()
                                                             {
                                                                 MsgTxnID = dr["msg_txn_ID"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["msg_txn_ID"].ToString()),
                                                                 MsgDesc = dr["msg_desc"].ToString(),
                                                                 MsgFrom = dr["msg_from"].ToString(),
                                                                 Type = dr["type"].ToString(),
                                                                 MsgTxnRecpID = dr["msg_txn_recp_ID"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["msg_txn_recp_ID"].ToString()),
                                                                 MsgSentDate = dr["sent_date"] == DBNull.Value ? null : String.Format("{0:MM-dd-yyyy hh:mm tt}", dr["sent_date"]).ToString() + " (" + dr["wrk_time_zone_code"].ToString() + ")",
                                                                 SmsAckFlag = dr["sms_ack_flag"].ToString(),
                                                                 EmailAckFlag = dr["email_ack_flag"].ToString(),
                                                                 RecpAckPushApp = dr["recp_ack_push_flag"].ToString(),
                                                                 RecpAckInApp = dr["recp_ack_in_app"].ToString(),
                                                                 NotifyReadOrder = dr["notify_read_order"].ToString(),
                                                                 WrkTimeZoneCode = dr["wrk_time_zone_code"].ToString(),
                                                                 AllowAckFlag = dr["allow_ack_flag"].ToString(),
                                                             }).ToList();

                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetMessageTransactionOutModel>>(message, dtoGetMessageTransactionOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion

        #region AckNotifications
        public string AckNotifications(DtoAckNotificationsInModel dtoAckNotificationsInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                encryptKey = AESEncrypt.getEncryptKey(dtoAckNotificationsInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoAckNotificationsInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.UPD_ACK_NOTIFICATIONS, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoAckNotificationsInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_MSG_TXN_RECP_ID", OracleDbType.Int64).Value = dtoAckNotificationsInModel.MsgTxnRecpID == null ? null : aesEncrypt.ToDec(dtoAckNotificationsInModel.MsgTxnRecpID.ToString());                            
                            if (dtoAckNotificationsInModel.Mode == "ACK_SMS")
                            {
                                oracleDB.oraCmd.Parameters.Add("P_RECP_ACK_SMS", OracleDbType.Varchar2).Value = dtoAckNotificationsInModel.UserResponse.ToString();
                            }
                            else if (dtoAckNotificationsInModel.Mode == "ACK_EMAIL")
                            {
                                oracleDB.oraCmd.Parameters.Add("P_RECP_ACK_EMAIL", OracleDbType.Varchar2).Value = dtoAckNotificationsInModel.UserResponse.ToString();
                            }
                            else if (dtoAckNotificationsInModel.Mode == "ACK_PNOTE")
                            {
                                oracleDB.oraCmd.Parameters.Add("P_RECP_ACK_PUSH_NOTE", OracleDbType.Varchar2).Value = dtoAckNotificationsInModel.UserResponse.ToString();
                            }
                            else if (dtoAckNotificationsInModel.Mode == "ACK_INAPP")
                            {
                                oracleDB.oraCmd.Parameters.Add("P_RECP_ACK_IN_APP", OracleDbType.Varchar2).Value = dtoAckNotificationsInModel.UserResponse.ToString();
                            }
                            oracleDB.oraCmd.Parameters.Add("P_MODE", OracleDbType.Varchar2).Value = dtoAckNotificationsInModel.Mode.ToString();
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
                LogService.AddLog(ex, dtoAckNotificationsInModel.Token);
                return null;
            }

        }
        #endregion

        #region  GetActivities
        public Tuple<string, IEnumerable<DtoGetActivitiesOutModel>> GetActivities(DtoGetActivitiesInModel dtoGetActivitiesInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                IEnumerable<DtoGetActivitiesOutModel> dtoGetActivitiesOutModel = new Collection<DtoGetActivitiesOutModel>();
                encryptKey = AESEncrypt.getEncryptKey(dtoGetActivitiesInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetActivitiesInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_ACTIVITIES, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetActivitiesInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_MAX_DAY_FLAG", OracleDbType.Varchar2).Value = dtoGetActivitiesInModel.MaxDayFlag;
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
                                    dtoGetActivitiesOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                      select new DtoGetActivitiesOutModel()
                                                                      {
                                                                          ActivityID = dr["activity_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["activity_id"].ToString()),                                                                          
                                                                          TestStrength = dr["test_strength"].ToString(),
                                                                          DisplayDesc = dr["display_desc"].ToString(),
                                                                          ActivityDate = dr["activity_date"] == DBNull.Value ? null : Convert.ToDateTime(dr["activity_date"]),                                                                          
                                                                      }).ToList();

                                }
                            }


                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetActivitiesOutModel>>(message, dtoGetActivitiesOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetActivitiesInModel.Token);
                return null;
            }
        }

        #endregion

        #region MngSendReply Start
        public string MngSendReply(DtoMngSendReplyInModel dtoMngSendReplyInModel)
        {
            try
            {
                string message = "";

                string encryptKey = "";
                encryptKey = AESEncrypt.getEncryptKey(dtoMngSendReplyInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoMngSendReplyInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.SEND_REPLY_MESSAGE, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoMngSendReplyInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_PARENT_MSG_TXN_ID", OracleDbType.Int64).Value = dtoMngSendReplyInModel.ParentMsgTxnID == null ? null : aesEncrypt.ToDec(dtoMngSendReplyInModel.ParentMsgTxnID);
                            oracleDB.oraCmd.Parameters.Add("P_TO_PORT_USER_ID", OracleDbType.Int64).Value = dtoMngSendReplyInModel.ToPortUserID == null ? null : aesEncrypt.ToDec(dtoMngSendReplyInModel.ToPortUserID);
                            oracleDB.oraCmd.Parameters.Add("P_FROM", OracleDbType.Varchar2).Value = dtoMngSendReplyInModel.From;
                            oracleDB.oraCmd.Parameters.Add("P_MSG", OracleDbType.Varchar2).Value = dtoMngSendReplyInModel.Msg;
                            oracleDB.oraCmd.Parameters.Add("P_PARTICIPANT_SOURCE", OracleDbType.Varchar2).Value = dtoMngSendReplyInModel.ParticipantSource;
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
                LogService.AddLog(ex, dtoMngSendReplyInModel.Token);
                return null;
            }

        }
        #endregion MngSendReply End

    }
}
