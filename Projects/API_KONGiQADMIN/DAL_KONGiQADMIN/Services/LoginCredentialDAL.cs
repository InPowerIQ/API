/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Nishanthi D                           18-Feb-2025                       Initial
          
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_KONGiQADMIN.AES_Services;
using DAL_KONGiQADMIN.Extension;
using DAL_KONGiQADMIN.Helpers;
using DAL_KONGiQADMIN.Models;
using DAL_KONGiQADMIN.OracleConnectionServices;
using DAL_KONGiQADMIN.PII_Services;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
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
    public class LoginCredentialDAL
    {
        #region SendForgotUserIDPassword
        public string SendForgotUserIDPassword(DtoSendForgotUserIDPasswordInModel dtoSendForgotUserIDPasswordInModel,
          string ipAddress, string sourceAppName, string aspSessionID, string browserIdentifier, string userAgent, string SelfRegBaseURL, string deviceType, string pwdpvtkey)
        {
            try
            {
                string message = "";

                using (OracleDB oracleDB = new OracleDB())
                {
                    using (PIIDecryption pII = new PIIDecryption(pwdpvtkey, dtoSendForgotUserIDPasswordInModel.InviteType))
                    {
                        string userID = pII.ToPIIDec(dtoSendForgotUserIDPasswordInModel.UserID).ToHTMLEncoded();
                        string contactType = pII.ToPIIDec(dtoSendForgotUserIDPasswordInModel.ContactType).ToHTMLEncoded();
                        DateTime? birthdate = dtoSendForgotUserIDPasswordInModel.BirthDate == null ? null : Convert.ToDateTime(pII.ToPIIDec(dtoSendForgotUserIDPasswordInModel.BirthDate).ToHTMLEncoded());
                        string contactInfo = pII.ToPIIDec(dtoSendForgotUserIDPasswordInModel.ContactInfo).ToHTMLEncoded();

                        oracleDB.oraCmd = new OracleCommand(Procedures.REQUEST_FORGOT_CREDENTIAL, oracleDB.oraCon);
                        oracleDB.oraCmd.BindByName = true;
                        oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                        oracleDB.oraCmd.Parameters.Add("P_INVITE_TYPE", OracleDbType.Varchar2).Value = dtoSendForgotUserIDPasswordInModel.InviteType.ToUpper().ToHTMLEncoded();
                        oracleDB.oraCmd.Parameters.Add("P_USER_ID", OracleDbType.Varchar2).Value = userID;
                        oracleDB.oraCmd.Parameters.Add("P_CONTACT_TYPE", OracleDbType.Varchar2).Value = contactType;
                        oracleDB.oraCmd.Parameters.Add("P_CONTACT_INFO", OracleDbType.Varchar2).Value = contactInfo;
                        oracleDB.oraCmd.Parameters.Add("P_BIRTH_DATE", OracleDbType.Date).Value = birthdate;
                        oracleDB.oraCmd.Parameters.Add("P_URL_EXP_DATE_TIME_ZONE", OracleDbType.Varchar2).Value = (dtoSendForgotUserIDPasswordInModel.UrlExpDateTimeZone == null ? null : dtoSendForgotUserIDPasswordInModel.UrlExpDateTimeZone);
                        oracleDB.oraCmd.Parameters.Add("P_IP_ADDRESS", OracleDbType.Varchar2).Value = ipAddress.ToString().ToHTMLEncoded();
                        oracleDB.oraCmd.Parameters.Add("P_SESSION_SOURCE", OracleDbType.Varchar2).Value = sourceAppName.ToHTMLEncoded();
                        oracleDB.oraCmd.Parameters.Add("P_ASP_SESSION_ID", OracleDbType.Varchar2).Value = aspSessionID.ToHTMLEncoded();
                        oracleDB.oraCmd.Parameters.Add("P_BROWSER_IDENTIFIER", OracleDbType.Varchar2).Value = browserIdentifier.ToHTMLEncoded();
                        oracleDB.oraCmd.Parameters.Add("P_USER_AGENT", OracleDbType.Varchar2).Value = userAgent.ToHTMLEncoded();
                        oracleDB.oraCmd.Parameters.Add("P_DEVICE_TYPE", OracleDbType.Varchar2).Value = deviceType.ToHTMLEncoded();
                        oracleDB.oraCmd.Parameters.Add("P_REQUESTING_URL", OracleDbType.Varchar2).Value = dtoSendForgotUserIDPasswordInModel.RequestingUrl.ToHTMLEncoded();
                        oracleDB.oraCmd.Parameters.Add("P_BASE_URL", OracleDbType.Varchar2).Value = SelfRegBaseURL;
                        oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                        oracleDB.oraCmd.CommandTimeout = 0;
                        oracleDB.oraCmd.ExecuteNonQuery();
                        message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                        if (message != "SUCCESS")
                        {
                            ErrorLogHandler.LogErrorForLoginCredential("LoginCredentialDAL", "SendForgotUserIDPassword", contactType, contactInfo, dtoSendForgotUserIDPasswordInModel.RequestingUrl, message);
                        }
                    }
                }

                return message;
            }
            catch (Exception ex)
            {
                ErrorLogHandler.LogErrorForLoginCredentialException(ex, dtoSendForgotUserIDPasswordInModel.ContactType, dtoSendForgotUserIDPasswordInModel.ContactInfo, dtoSendForgotUserIDPasswordInModel.RequestingUrl);
                return null;
            }

        }
        #endregion

        #region ForgotUserIDPassword for mobile app
        public Tuple<string, string, DtoGetMyForgotUserIDPasswordOutModel> ForgotUserIDPassword(DtoGetMyForgotUserIDPasswordInModel dtoGetMyForgotUserIDPasswordInModel,
            string ipAddress, string sourceAppName, string aspSessionID, string browserIdentifier, string userAgent, string deviceType, string pwdpvtkey, string pIIEncLoginCredKey)

        {
            try
            {
                DtoGetMyForgotUserIDPasswordOutModel dtoGetMyForgotUserIDPasswordOutModel = new DtoGetMyForgotUserIDPasswordOutModel();
                string message = "", out_result = "";
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using BeforeLogEncDec beforeLogEncDec = new(pIIEncLoginCredKey);
                        {
                            string Username = dtoGetMyForgotUserIDPasswordInModel.Username == null ? null : beforeLogEncDec.ToDecrypt(dtoGetMyForgotUserIDPasswordInModel.Username);
                            string ContactInfo = beforeLogEncDec.ToDecrypt(dtoGetMyForgotUserIDPasswordInModel.ContactInfo);
                            DateTime? BirthDate = dtoGetMyForgotUserIDPasswordInModel.BirthDate == null ? null : Convert.ToDateTime(beforeLogEncDec.ToDecrypt(dtoGetMyForgotUserIDPasswordInModel.BirthDate));

                            oracleDB.oraCmd = new OracleCommand(Procedures.FORGOT_USERID_PASSWORD, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_FORGOT_TYPE", OracleDbType.Varchar2).Value = dtoGetMyForgotUserIDPasswordInModel.ForgotType;
                            oracleDB.oraCmd.Parameters.Add("P_USER_NAME", OracleDbType.Varchar2).Value = Username;
                            oracleDB.oraCmd.Parameters.Add("P_CONTACT_INFO", OracleDbType.Varchar2).Value = ContactInfo;
                            oracleDB.oraCmd.Parameters.Add("P_BIRTH_DATE", OracleDbType.Date).Value = BirthDate;
                            oracleDB.oraCmd.Parameters.Add("P_RESEND_FLAG", OracleDbType.Varchar2).Value = dtoGetMyForgotUserIDPasswordInModel.ResendFlag == null ? null : (dtoGetMyForgotUserIDPasswordInModel.ResendFlag);
                            oracleDB.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_OUT_MSG", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                            oracleDB.oraAdp.Fill(oracleDB.dt);
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            out_result = oracleDB.oraCmd.Parameters["P_OUT_MSG"].Value.ToString();
                            if (message == "SUCCESS")
                            {
                                if (oracleDB.dt.Rows.Count > 0)
                                {
                                   
                                    using BeforeLogEncDec beforeLogEncDecs = new(pIIEncLoginCredKey);
                                    {
                                        dtoGetMyForgotUserIDPasswordOutModel.TfaAccCodeID = beforeLogEncDecs.ToEncrypt(oracleDB.dt.Rows[0]["tfa_acc_code_id"].ToString());
                                        dtoGetMyForgotUserIDPasswordOutModel.DisplayInfo = oracleDB.dt.Rows[0]["display_info"].ToString();
                                    }
                                   
                                }
                            }

                        }
                    }
                }
                return new Tuple<string, string, DtoGetMyForgotUserIDPasswordOutModel>(message, out_result, dtoGetMyForgotUserIDPasswordOutModel);
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        #endregion

        #region ValidateTFACode for mobile app
        public Tuple<string, DtoGetValTFACodeOutModel> GetValidateTFACode(DtoGetValTFACodeInModel dtoGetValTFACodeInModel, string pIIEncLoginCredKey)
        {
            try
            {
                DtoGetValTFACodeOutModel dtoGetValTFACodeOutModel = new DtoGetValTFACodeOutModel();
                string message = "";

                using (OracleDB oracleDB = new OracleDB())
                {
                    using BeforeLogEncDec beforeLogEncDec = new(pIIEncLoginCredKey);
                    {
                        {
                            string TfaAccCodeID = dtoGetValTFACodeInModel.TfaAccCodeID == null ? null : beforeLogEncDec.ToDecrypt(dtoGetValTFACodeInModel.TfaAccCodeID);
                            oracleDB.oraCmd = new OracleCommand(Procedures.MOBILE_VAL_TFA_CODE, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TFA_ACC_CODE_ID", OracleDbType.Int64).Value = TfaAccCodeID;
                            oracleDB.oraCmd.Parameters.Add("P_ACCESS_CODE", OracleDbType.Int64).Value = (dtoGetValTFACodeInModel.AccessCode == 0) ? null : (dtoGetValTFACodeInModel.AccessCode);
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
                                    using BeforeLogEncDec beforeLogEnc = new(pIIEncLoginCredKey);
                                    {
                                        dtoGetValTFACodeOutModel.PortUserID = oracleDB.dt.Rows[0]["port_user_id"] == DBNull.Value ? null : beforeLogEnc.ToEncrypt(oracleDB.dt.Rows[0]["port_user_id"].ToString());
                                        dtoGetValTFACodeOutModel.UserName = oracleDB.dt.Rows[0]["username"] == DBNull.Value ? null : beforeLogEnc.ToEncrypt(oracleDB.dt.Rows[0]["username"].ToString());
                                    }
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, DtoGetValTFACodeOutModel>(message, dtoGetValTFACodeOutModel);

            }
            catch (Exception ex)
            {
                return null;
            }
        }

        #endregion

        #region ChangeMyPwd for mobile app
        public string ChangeMyPwd(DtoGetChangePwdInModel dtoGetChangePwdInModel, string pIIEncLoginCredKey)
        {
            try
            {
                string message = "", pwdpvtkey = "";
                using (OracleDB oracleDB = new OracleDB())
                {
                    using BeforeLogEncDec beforeLogEncDec = new(pIIEncLoginCredKey);
                    {
                        string PortUserID = dtoGetChangePwdInModel.PortUserID == null ? null : beforeLogEncDec.ToDecrypt(dtoGetChangePwdInModel.PortUserID);
                        string Password = dtoGetChangePwdInModel.Password == null ? null : beforeLogEncDec.ToDecrypt(dtoGetChangePwdInModel.Password);
                        oracleDB.oraCmd = new OracleCommand(Procedures.MBL_CHANGE_PWD, oracleDB.oraCon);
                        oracleDB.oraCmd.BindByName = true;
                        oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                        oracleDB.oraCmd.Parameters.Add("P_PORT_USER_ID", OracleDbType.Varchar2).Value = PortUserID;
                        oracleDB.oraCmd.Parameters.Add("P_PASSWORD", OracleDbType.Varchar2).Value = Password;
                        oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                        oracleDB.oraCmd.CommandTimeout = 0;
                        oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                        oracleDB.oraAdp.Fill(oracleDB.dt);
                        message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                        if (message == null)
                        {
                            message = "UNAUTHORIZED";
                        }
                    }
                }
                return message;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        #endregion

    }
}

