/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Rishi Priya V                         07-Apr-2025                         Initial         
, Usman S 
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_KONGiQADMIN.AES_Services;
using DAL_KONGiQADMIN.Helpers;
using DAL_KONGiQADMIN.Models;
using DAL_KONGiQADMIN.OracleConnectionServices;
using DAL_KONGiQADMIN.PII_Services;
using DAL_KONGiQADMIN.AES_Services;
using DAL_KONGiQADMIN.Helpers;
using DAL_KONGiQADMIN.Models;
using DAL_KONGiQADMIN.OracleConnectionServices;
using Oracle.ManagedDataAccess.Client;
using System.Collections.ObjectModel;
using System.Data;
using System.Reflection;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
namespace DAL_KONGiQADMIN.Services
{
    public class NotificationsDAL
    {

        #region GetMessageTransactions
        public Tuple<string, IEnumerable<DtoGetMessageTransactionsOutModel>> GetMessageTransactions(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                IEnumerable<DtoGetMessageTransactionsOutModel> dtoGetMessageTransactionsOutModel = new Collection<DtoGetMessageTransactionsOutModel>();
                encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_MESSAGE_TRANSACTIONS, oracleDB.oraCon);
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
                                    dtoGetMessageTransactionsOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                           select new DtoGetMessageTransactionsOutModel()
                                                                           {
                                                                               MsgTxnID = dr["msg_txn_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["msg_txn_id"].ToString()),
                                                                               SendPortUserID = dr["sender_port_user_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["sender_port_user_id"].ToString()),
                                                                               MsgDesc = dr["msg_desc"].ToString(),
                                                                               Subject = dr["subject"].ToString(),
                                                                               TextMsg = dr["text_msg"].ToString(),
                                                                               MsgFrom = dr["msg_from"].ToString(),
                                                                               Type = dr["type"].ToString(),
                                                                               MsgTxnRecpID = dr["msg_txn_recp_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["msg_txn_recp_id"].ToString()),
                                                                               MsgSentDate = dr["msg_sent_date"] == DBNull.Value ? null : Convert.ToDateTime(dr["msg_sent_date"]),
                                                                               SentDate = dr["sent_date"] == DBNull.Value ? null : Convert.ToDateTime(dr["sent_date"]),
                                                                               MessageTime = dr["message_time"] == DBNull.Value ? null : Convert.ToDateTime(dr["message_time"]),
                                                                               SmsAckFlag = dr["sms_ack_flag"].ToString(),
                                                                               EmailAckFlag = dr["email_ack_flag"].ToString(),
                                                                               RecpAckInApp = dr["recp_ack_in_app"].ToString(),
                                                                               NotifyReadOrder = dr["notify_read_order"].ToString(),
                                                                               WrkTimeZoneCode = dr["wrk_time_zone_code"].ToString(),
                                                                               MsgOrder = dr["msg_order"] == DBNull.Value ? null : Convert.ToDateTime(dr["msg_order"]),
                                                                           }).ToList();
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetMessageTransactionsOutModel>>(message, dtoGetMessageTransactionsOutModel);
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

        #region DeleteTransactions Start
        public string DeleteTransactions(DtoDeleteTransactionsInModel dtoDeleteTransactionsInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                encryptKey = AESEncrypt.getEncryptKey(dtoDeleteTransactionsInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoDeleteTransactionsInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.DELETE_TXN, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoDeleteTransactionsInModel.Token;
                            OracleParameter MsgTxnID = new OracleParameter("P_MSG_TXN_ID", OracleDbType.Char, 20);
                            MsgTxnID.Direction = ParameterDirection.InputOutput;
                            oracleDB.oraCmd.Parameters.Add(MsgTxnID);
                            MsgTxnID.Value = dtoDeleteTransactionsInModel.MsgTxnID == "" ? null : aesEncrypt.ToDec(dtoDeleteTransactionsInModel.MsgTxnID.ToString());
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
                LogService.AddLog(ex, dtoDeleteTransactionsInModel.Token);
                return null;
            }

        }
        #endregion  

        #region GetMsgTransactionsDetails
        public Tuple<string, DtoGetMsgtransactionsDetailsOutModel> GetMsgTransactionsDetails(DtoGetMsgtransactionsDetailsInModel dtoGetMsgtransactionsDetailsInModel)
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
                            oracleDB.oraCmd.Parameters.Add("P_NOTIFY_TYPE", OracleDbType.Varchar2).Value = dtoGetMsgtransactionsDetailsInModel.NotifyType == null ? null : dtoGetMsgtransactionsDetailsInModel.NotifyType.ToString();                            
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
                                        getMsgDataOutModel.Subject = oracleDB.ds.Tables[0].Rows[0]["email_subject"].ToString();
                                        getMsgDataOutModel.NotFlag = oracleDB.ds.Tables[0].Rows[0]["push_notification_flag"].ToString();
                                        getMsgDataOutModel.NotMsg = oracleDB.ds.Tables[0].Rows[0]["push_notification_msg"].ToString();
                                        getMsgDataOutModel.InAppFlag = oracleDB.ds.Tables[0].Rows[0]["in_app_flag"].ToString();
                                        getMsgDataOutModel.InAppMsg = oracleDB.ds.Tables[0].Rows[0]["in_app_msg"].ToString();
                                        getMsgDataOutModel.MsgFrom = oracleDB.ds.Tables[0].Rows[0]["msg_from"].ToString();
                                        getMsgDataOutModel.MsgDesc = oracleDB.ds.Tables[0].Rows[0]["msg_txn_desc"].ToString();
                                        getMsgDataOutModel.MsgSentDate = oracleDB.ds.Tables[0].Rows[0]["sent_date"] == DBNull.Value ? null : string.Format("{0:MM-dd-yyyy hh:mm tt}", oracleDB.ds.Tables[0].Rows[0]["sent_date"]).ToString() + " (" + oracleDB.ds.Tables[0].Rows[0]["wrk_time_zone_code"].ToString() + ")";
                                        getMsgDataOutModel.SmsAckFlag = oracleDB.ds.Tables[0].Rows[0]["recp_ack_sms"].ToString();
                                        getMsgDataOutModel.EmailAckFlag = oracleDB.ds.Tables[0].Rows[0]["recp_ack_email"].ToString();
                                        getMsgDataOutModel.AckPushNote = oracleDB.ds.Tables[0].Rows[0]["recp_ack_push_note"].ToString();
                                        getMsgDataOutModel.InAppAck = oracleDB.ds.Tables[0].Rows[0]["recp_ack_in_app"].ToString();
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
                                        getParentCountOutModel.RepliedMsgTime = oracleDB.ds.Tables[1].Rows[0]["sent_date"] == DBNull.Value ? null : Convert.ToDateTime(oracleDB.ds.Tables[1].Rows[0]["sent_date"].ToString());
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
                            oracleDB.oraCmd.Parameters.Add("P_PARTICIPANT_SOURCE", OracleDbType.Varchar2).Value = dtoAckNotificationsInModel.ParticipantSource == null ? null : dtoAckNotificationsInModel.ParticipantSource.ToString();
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

        #region GetSendMessages Start

        public Tuple<string, IEnumerable<DtoGetSendMessagesOutModel>> GetSendMessages(DtoGetSendMessagesInModel dtoGetSendMessagesInModel)
        {
            try
            {
                string encryptKey = "";
                string message = "";
                ICollection<DtoGetSendMessagesOutModel> dtoGetSendMessagesOutModel = new Collection<DtoGetSendMessagesOutModel>();
                encryptKey = AESEncrypt.getEncryptKey(dtoGetSendMessagesInModel.Token);

                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetSendMessagesInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_SEND_MESSAGES, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetSendMessagesInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("p_STATUS", OracleDbType.Varchar2).Value = dtoGetSendMessagesInModel.Status == "" ? null : dtoGetSendMessagesInModel.Status;
                            oracleDB.oraCmd.Parameters.Add("P_SHOW_ALL", OracleDbType.Varchar2).Value = dtoGetSendMessagesInModel.ShowAllFlag == "" ? null : dtoGetSendMessagesInModel.ShowAllFlag;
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
                                    dtoGetSendMessagesOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                  select new DtoGetSendMessagesOutModel()
                                                                  {
                                                                      MsgTxnID = dr["msg_txn_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["msg_txn_id"].ToString()),
                                                                      MsgDesc = dr["message_desc"].ToString(),
                                                                      MessageTimeOrder = Convert.ToDateTime(dr["message_time_order"].ToString()),
                                                                      MessageTime = dr["message_time"].ToString(),
                                                                      Sender = dr["sender"].ToString(),
                                                                      Status = dr["status"].ToString(),
                                                                      AllowEditFlag = dr["allow_edit_flag"].ToString(),
                                                                  }).ToList();

                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetSendMessagesOutModel>>(message, dtoGetSendMessagesOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetSendMessagesInModel.Token);
                return null;
            }
        }

        #endregion

        #region GetViewMessage Start
        public Tuple<string, DtoGetViewMessageOutModel> GetViewMessage(DtoGetViewMessageInModel dtoGetViewMessageInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoGetViewMessageInModel.Token);
                string message = "";
                DtoGetViewMessageOutModel dtoGetViewMessageOutModel = new DtoGetViewMessageOutModel();
                var piiKeys = AESEncrypt.getPIIKeys(dtoGetViewMessageInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetViewMessageInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_VIEW_MESSAGES, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetViewMessageInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_MSG_TXN_ID", OracleDbType.Varchar2).Value = dtoGetViewMessageInModel.MsgTxnID == null ? null : aesEncrypt.ToDec(dtoGetViewMessageInModel.MsgTxnID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                            oracleDB.oraAdp.Fill(oracleDB.dt);
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            if (message == "SUCCESS")
                            {
                                using PIIEncryption pIIEncryption = new(piiKeys.browserPublicKey, dtoGetViewMessageInModel.Token);
                                if (oracleDB.dt.Rows.Count > 0)
                                {
                                    dtoGetViewMessageOutModel.TextMsg = oracleDB.dt.Rows[0]["sms"].ToString();
                                    dtoGetViewMessageOutModel.EmailSubject = oracleDB.dt.Rows[0]["email_subject"].ToString();
                                    dtoGetViewMessageOutModel.EmailMsg = oracleDB.dt.Rows[0]["email"].ToString();
                                    dtoGetViewMessageOutModel.PushNotificationMsg = oracleDB.dt.Rows[0]["push_notification"].ToString();
                                    dtoGetViewMessageOutModel.SmsFlag = oracleDB.dt.Rows[0]["sms_flag"].ToString();
                                    dtoGetViewMessageOutModel.EmailFlag = oracleDB.dt.Rows[0]["email_flag"].ToString();
                                    dtoGetViewMessageOutModel.PushNotificationFlag = oracleDB.dt.Rows[0]["push_notification_flag"].ToString();
                                    dtoGetViewMessageOutModel.MessageFrom = oracleDB.dt.Rows[0]["msg_from"].ToString();
                                    dtoGetViewMessageOutModel.InAppFlag = oracleDB.dt.Rows[0]["in_app_flag"].ToString();
                                    dtoGetViewMessageOutModel.InAppMsg = oracleDB.dt.Rows[0]["in_app_msg"].ToString();
                                    dtoGetViewMessageOutModel.AllowReplyFlag = oracleDB.dt.Rows[0]["allow_reply_flag"].ToString();
                                    dtoGetViewMessageOutModel.AllowAckFlag = oracleDB.dt.Rows[0]["allow_ack_flag"].ToString();
                                    dtoGetViewMessageOutModel.WorkTimeZoneID = oracleDB.dt.Rows[0]["wrk_time_zone_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(oracleDB.dt.Rows[0]["wrk_time_zone_id"].ToString());
                                    dtoGetViewMessageOutModel.TimeZoneDesc = oracleDB.dt.Rows[0]["time_zone"].ToString();
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, DtoGetViewMessageOutModel>(message, dtoGetViewMessageOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetViewMessageInModel.Token);
                return null;
            }
        }
        #endregion

        #region GetRecipientList Start

        public Tuple<string, IEnumerable<DtoGetRecipientListOutModel>> GetRecipientList(DtoGetRecipientListInModel dtoGetRecipientListInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                IEnumerable<DtoGetRecipientListOutModel> dtoGetRecipientListOutModel = new Collection<DtoGetRecipientListOutModel>();
                encryptKey = AESEncrypt.getEncryptKey(dtoGetRecipientListInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetRecipientListInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_RECIPIENT_LIST, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetRecipientListInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_MSG_TXN_ID", OracleDbType.Varchar2).Value = dtoGetRecipientListInModel.MsgTxnID == null ? null : aesEncrypt.ToDec(dtoGetRecipientListInModel.MsgTxnID.ToString());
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
                                    dtoGetRecipientListOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                   select new DtoGetRecipientListOutModel()
                                                                   {
                                                                       MsgTxnID = dr["msg_txn_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["msg_txn_id"].ToString()),
                                                                       Recipients = dr["recipients"].ToString(),
                                                                       Sports = dr["sports"].ToString(),
                                                                       SmsStatus = dr["sms_status"].ToString(),
                                                                       InAppMsgStatus = dr["in_app_msg_status"].ToString(),
                                                                       EmailStatus = dr["email_status"].ToString(),
                                                                       PushNotifyStatus = dr["push_notification_status"].ToString(),
                                                                       EmailFlag = dr["email_flag"].ToString(),
                                                                       PushNotificationFlag = dr["push_notification_flag"].ToString(),
                                                                       InAppFlag = dr["in_app_flag"].ToString(),
                                                                       StuOrUser = dr["stu_or_user"].ToString(),
                                                                       SmsFailureMsg = dr["sms_failure_msg"].ToString(),
                                                                       EmailFailureMsg = dr["email_failure_msg"].ToString(),
                                                                       PushNotifyFailureMsg = dr["push_notify_failure_msg"].ToString(),
                                                                   }).ToList();

                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetRecipientListOutModel>>(message, dtoGetRecipientListOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetRecipientListInModel.Token);
                return null;
            }
        }

        #endregion

        #region GetAppNotification Start

        public Tuple<string, IEnumerable<DtoGetAppNotificationOutModel>> GetAppNotification(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                IEnumerable<DtoGetAppNotificationOutModel> dtoGetAppNotificationOutModel = new Collection<DtoGetAppNotificationOutModel>();
                encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_ADMIN_APP_NOTIFICATION, oracleDB.oraCon);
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
                                    dtoGetAppNotificationOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                     select new DtoGetAppNotificationOutModel()
                                                                     {
                                                                         MsgTxnID = dr["msg_txn_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["msg_txn_id"].ToString()),
                                                                         SendPortUserID = dr["sender_port_user_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["sender_port_user_id"].ToString()),
                                                                         MsgDesc = dr["msg_desc"].ToString(),
                                                                         PushMsg = dr["push_msg"] == DBNull.Value ? null : dr["push_msg"].ToString(),
                                                                         MsgFrom = dr["msg_from"] == DBNull.Value ? null : dr["msg_from"].ToString(),
                                                                         Type = dr["type"].ToString(),
                                                                         MsgTxnRecpID = aesEncrypt.ToEnc(dr["msg_txn_recp_id"].ToString()),
                                                                         MsgSentDate = dr["msg_sent_date"] == DBNull.Value ? null : Convert.ToDateTime(dr["msg_sent_date"]),
                                                                         SentDate = dr["msg_sent_date"] == DBNull.Value ? null : Convert.ToDateTime(dr["msg_sent_date"]),
                                                                         RecpAckPushInApp = dr["recp_ack_push_flag"].ToString(),
                                                                         NotifyReadOrder = Convert.ToInt64(dr["notify_read_order"].ToString()),
                                                                         WrkTimeZoneCode = dr["wrk_time_zone_code"].ToString(),
                                                                     }).ToList();
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetAppNotificationOutModel>>(message, dtoGetAppNotificationOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        #endregion GetAppNotification End


    }
}