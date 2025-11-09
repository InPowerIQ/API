/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Nishanthi D                           18-Feb-2025                       Initial
          
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_KONGiQADMIN.AES_Services;
using DAL_KONGiQADMIN.Helpers;
using DAL_KONGiQADMIN.Models;
using DAL_KONGiQADMIN.OracleConnectionServices;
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
    public class TFADAL
    {
        public Tuple<string, IEnumerable<DtoTFADeliveryDetailsOutModel>> GetTFADeliveryDetails(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);
                string message = "";
                ICollection<DtoTFADeliveryDetailsOutModel> dtoTFADeliveryDetailsOutModel = new Collection<DtoTFADeliveryDetailsOutModel>();
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt objAESEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            //oracleDB.oraCmd = new OracleCommand(Procedure.GetProcedureName(dtoBaseInModel.Token, this.GetType().Name, MethodBase.GetCurrentMethod().Name), oracleDB.oraCon);
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_TFA_INFO_APP, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoBaseInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_OUT_TFA_INFO_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                            oracleDB.oraAdp.Fill(oracleDB.dt);
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            if (message == "SUCCESS")
                            {
                                if (oracleDB.dt.Rows.Count > 0)
                                {
                                    dtoTFADeliveryDetailsOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                     select new DtoTFADeliveryDetailsOutModel()
                                                                     {
                                                                         MaskedContact = dr["display_info"].ToString(),
                                                                         ContactType = dr["Contact_Type"].ToString(),
                                                                         ContactInfoID = dr["tfa_con_info_id"] == DBNull.Value ? null : objAESEncrypt.ToEnc(dr["tfa_con_info_id"].ToString())
                                                                     }).ToList();
                                }

                                return new Tuple<string, IEnumerable<DtoTFADeliveryDetailsOutModel>>(message, dtoTFADeliveryDetailsOutModel);
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoTFADeliveryDetailsOutModel>>(message, dtoTFADeliveryDetailsOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        public Tuple<string, DtoTFASendAccessCodeOutModel> SendTFAAccessCode(DtoTFASendAccessCodeInModel dtoTFASendAccessCodeInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoTFASendAccessCodeInModel.Token);
                string message = "";
                DtoTFASendAccessCodeOutModel dtoTFASendAccessCodeOutModel = new DtoTFASendAccessCodeOutModel();
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoTFASendAccessCodeInModel.Token))
                        {
                            //oracleDB.oraCmd = new OracleCommand(Procedure.GetProcedureName(dtoTFASendAccessCodeInModel.Token, this.GetType().Name, MethodBase.GetCurrentMethod().Name), oracleDB.oraCon);
                            oracleDB.oraCmd = new OracleCommand(Procedures.SEND_TFA_CODE_APP, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoTFASendAccessCodeInModel.Token;

                            if (dtoTFASendAccessCodeInModel.ResendFlag == "N")
                            {
                                oracleDB.oraCmd.Parameters.Add("P_TFA_CON_INFO_ID", OracleDbType.Varchar2).Value = aesEncrypt.ToDec(dtoTFASendAccessCodeInModel.ContactInfoID);
                            }
                            else
                            {
                                oracleDB.oraCmd.Parameters.Add("P_TFA_ACC_CODE_ID", OracleDbType.Varchar2).Value = aesEncrypt.ToDec(dtoTFASendAccessCodeInModel.ContactInfoID);
                            }

                            oracleDB.oraCmd.Parameters.Add("P_RESEND_FLAG", OracleDbType.Varchar2).Value = dtoTFASendAccessCodeInModel.ResendFlag;

                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                            oracleDB.oraAdp.Fill(oracleDB.dt);
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            if (message == "SUCCESS")
                            {
                                if (oracleDB.dt.Rows.Count > 0)
                                {
                                    ICollection<DtoTFASendAccessCodeOutModel> dtoTFASendAccessCodeOutModels = new Collection<DtoTFASendAccessCodeOutModel>();
                                    dtoTFASendAccessCodeOutModels = (from DataRow dr in oracleDB.dt.Rows
                                                                     select new DtoTFASendAccessCodeOutModel()
                                                                     {
                                                                         AccessCodeID = dr["Tfa_Acc_Code_Id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["Tfa_Acc_Code_Id"].ToString()),
                                                                         DisplayInformation = dr["Display_Info"].ToString(),
                                                                         ErrorMessage = message
                                                                     }).ToList();

                                    if (dtoTFASendAccessCodeOutModels != null)
                                    {
                                        dtoTFASendAccessCodeOutModel = dtoTFASendAccessCodeOutModels.FirstOrDefault();
                                    }
                                }

                                return new Tuple<string, DtoTFASendAccessCodeOutModel>(message, dtoTFASendAccessCodeOutModel);
                            }
                        }
                    }
                }
                return new Tuple<string, DtoTFASendAccessCodeOutModel>(message, dtoTFASendAccessCodeOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoTFASendAccessCodeInModel.Token);
                return null;
            }
        }

        public Tuple<string, DtoTFAVerifyAccessCodeOutModel> VerifyTFAAccessCode(DtoTFAVerifySendAccessCodeInModel dtoTFAVerifySendAccessCodeInModel, string deviceToken, string deviceType, string pwdpvtkey)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoTFAVerifySendAccessCodeInModel.Token);
                string message = "";
                string conInfoId = "";


                DtoTFAVerifyAccessCodeOutModel dtoTFAVerifyAccessCodeOutModel = new DtoTFAVerifyAccessCodeOutModel();
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoTFAVerifySendAccessCodeInModel.Token))
                        {
                            //oracleDB.oraCmd = new OracleCommand(Procedure.GetProcedureName(dtoTFAVerifySendAccessCodeInModel.Token, this.GetType().Name, MethodBase.GetCurrentMethod().Name), oracleDB.oraCon);
                            oracleDB.oraCmd = new OracleCommand(Procedures.VAL_TFA_CODE_APP, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2, 4000).Value = dtoTFAVerifySendAccessCodeInModel.Token.ToString();
                            oracleDB.oraCmd.Parameters.Add("P_DEVICE_TOKEN", OracleDbType.Varchar2).Value = deviceToken;
                            oracleDB.oraCmd.Parameters.Add("P_DEVICE_TYPE", OracleDbType.Varchar2).Value = deviceType;
                            oracleDB.oraCmd.Parameters.Add("P_DEVICE_MODEL", OracleDbType.Varchar2).Value = dtoTFAVerifySendAccessCodeInModel.DeviceModel.ToString();
                            oracleDB.oraCmd.Parameters.Add("P_APP_NAME", OracleDbType.Varchar2).Value = BusinessConstants.applicationName;
                            oracleDB.oraCmd.Parameters.Add("P_DEVICE_NAME", OracleDbType.Varchar2).Value = dtoTFAVerifySendAccessCodeInModel.DeviceName.ToString();
                            oracleDB.oraCmd.Parameters.Add("P_VERSION_NUMBER", OracleDbType.Varchar2).Value = dtoTFAVerifySendAccessCodeInModel.AppVersion.ToString();
                            oracleDB.oraCmd.Parameters.Add("P_DEVICE_OS", OracleDbType.Varchar2).Value = dtoTFAVerifySendAccessCodeInModel.DeviceOS.ToString();
                            oracleDB.oraCmd.Parameters.Add("P_TFA_ACC_CODE_ID", OracleDbType.Varchar2).Value = aesEncrypt.ToDec(dtoTFAVerifySendAccessCodeInModel.AccessCodeID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_ACCESS_CODE", OracleDbType.Varchar2).Value = dtoTFAVerifySendAccessCodeInModel.AccessCode.ToString();
                            oracleDB.oraCmd.Parameters.Add("P_TRUST_DEVICE_FLAG", OracleDbType.Varchar2).Value = dtoTFAVerifySendAccessCodeInModel.TrustDeviceFlag.ToString();
                            oracleDB.oraCmd.Parameters.Add("P_DEVICE_INFO", OracleDbType.Varchar2).Value = dtoTFAVerifySendAccessCodeInModel.BrowserDet.ToString();

                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 4000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_TFA_CON_INFO_ID", OracleDbType.Int64, 10).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraCmd.ExecuteNonQuery();

                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            conInfoId = oracleDB.oraCmd.Parameters["P_TFA_CON_INFO_ID"].Value.ToString();

                            dtoTFAVerifyAccessCodeOutModel.ErrorMessage = message == "null" ? "" : message.Trim();
                            dtoTFAVerifyAccessCodeOutModel.ContactInfoID = conInfoId == "null" ? "" : conInfoId.Trim();
                        }
                    }
                    return new Tuple<string, DtoTFAVerifyAccessCodeOutModel>(message, dtoTFAVerifyAccessCodeOutModel);
                }

                return new Tuple<string, DtoTFAVerifyAccessCodeOutModel>(message, dtoTFAVerifyAccessCodeOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoTFAVerifySendAccessCodeInModel.Token);
                return null;
            }
        }

        public Tuple<string, DtoTFAVerifyAccessCodeOutModel> VerifyTFATrustDevice(DtoTFATrustDeviceInModel dtoTFAVerifyTrustDeviceModel, string deviceToken)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoTFAVerifyTrustDeviceModel.Token);
                string message = "";

                DtoTFAVerifyAccessCodeOutModel dtoTFAVerifyAccessCodeOutModel = new DtoTFAVerifyAccessCodeOutModel();
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoTFAVerifyTrustDeviceModel.Token))
                        {
                            //oracleDB.oraCmd = new OracleCommand(Procedure.GetProcedureName(dtoTFAVerifyTrustDeviceModel.Token, this.GetType().Name, MethodBase.GetCurrentMethod().Name), oracleDB.oraCon);
                            oracleDB.oraCmd = new OracleCommand(Procedures.VAL_COOKIE_CORE_APP, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2, 4000).Value = dtoTFAVerifyTrustDeviceModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_DEVICE_TOKEN", OracleDbType.Varchar2).Value = deviceToken;
                            oracleDB.oraCmd.Parameters.Add("P_TFA_CON_INFO_ID", OracleDbType.Int64).Value = Convert.ToInt64(dtoTFAVerifyTrustDeviceModel.ContactInfoId);
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraCmd.ExecuteNonQuery();

                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();

                            dtoTFAVerifyAccessCodeOutModel.ErrorMessage = message == "null" ? "" : message.Trim();
                        }
                    }

                    return new Tuple<string, DtoTFAVerifyAccessCodeOutModel>(message, dtoTFAVerifyAccessCodeOutModel);
                }

                return new Tuple<string, DtoTFAVerifyAccessCodeOutModel>(message, dtoTFAVerifyAccessCodeOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoTFAVerifyTrustDeviceModel.Token);
                return null;
            }
        }
    }
}
