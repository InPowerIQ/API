/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Nishanthi D	                            18-Feb-2025              		   Initial
          
------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_KONGiQADMIN.AES_Services;
using DAL_KONGiQADMIN.Extension;
using DAL_KONGiQADMIN.Helpers;
using DAL_KONGiQADMIN.Models;
using ICSharpCode.SharpZipLib.Zip;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ReportsWS;
using System.Text.RegularExpressions;
using DAL_KONGiQADMIN.OracleConnectionServices;
using System.Collections.ObjectModel;

namespace DAL_KONGiQADMIN.Services
{
    public class ReportsDAL
    {
        
        wsTelerikReportSoapClient wsTelerikReportSoapClient = new wsTelerikReportSoapClient(new wsTelerikReportSoapClient.EndpointConfiguration());
       
        public DtoRunBOReportOutModel RunBOReportTrmt(DtoBOTelerikReportTrmtInModel dtoRunBOReportInModel)
        {
            string ReportFileName;
            string[][] paramListArray;
            byte[] OutFile = null;
            string paramlist = "";
            byte[] downloadfile;
            string encryptKey = "";
            DtoRunBOReportOutModel dtoRunBOReportOutModel = new DtoRunBOReportOutModel();
            try
            {
                encryptKey = AESEncrypt.getEncryptKey(dtoRunBOReportInModel.Token);
                if (encryptKey != "")
                {
                    using (AESEncrypt objAESEncrypt = new AESEncrypt(encryptKey, dtoRunBOReportInModel.Token))
                    {
                        if (dtoRunBOReportInModel.reportName.ToString().Contains("|"))
                        {
                            ReportFileName = Regex.Replace(objAESEncrypt.ToEnc($"{dtoRunBOReportInModel.reportName.ToString().Split("|")[0]}{DateTime.Now.ToString("ddhhmmss")}"), "[^A-Za-z0-9]", "");
                        }
                        else
                            ReportFileName = Regex.Replace(objAESEncrypt.ToEnc($"{dtoRunBOReportInModel.reportName}{DateTime.Now.ToString("ddhhmmss")}"), "[^A-Za-z0-9]", "");
                    }
                    //paramListArray = dtoBOTelerikReportInModel.paramList.ToArray();
                    //decryption

                    paramlist = GetReportValue(dtoRunBOReportInModel.dtoRunReportValDtlsInModel, dtoRunBOReportInModel.Token);
                    paramlist = "+P_RUN_REPORT_ID=" + paramlist;
                    //paramlist = DecryptArray(paramListArray, encryptKey, dtoBOTelerikReportInModel.Token);
                    string errorMessage = "";
                    OutFile = wsTelerikReportSoapClient.RunBOTelerikReportByte(dtoRunBOReportInModel.reportName, paramlist, ReportFileName, dtoRunBOReportInModel.destFileFormat, ref errorMessage);
                    if (errorMessage.Split("|")[0] == "SUCCESS")
                    {
                        dtoRunBOReportOutModel.ErrMsg = "SUCCESS";
                        dtoRunBOReportOutModel.OutFile = OutFile;
                        dtoRunBOReportOutModel.FileName = ReportFileName + "." + dtoRunBOReportInModel.destFileFormat;
                    }
                }
                return dtoRunBOReportOutModel;
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoRunBOReportInModel.Token);
                return null;
            }
        }
        public DtoRunBOReportOutModel RunBOReport(DtoRunBOReportInModel dtoRunBOReportInModel)
        {
            string ReportFileName;
            string[][] paramListArray;
            byte[] OutFile = null;
            string paramlist = "";
            byte[] downloadfile;
            string encryptKey = "";
            DtoRunBOReportOutModel dtoRunBOReportOutModel = new DtoRunBOReportOutModel();
            try
            {
                encryptKey = AESEncrypt.getEncryptKey(dtoRunBOReportInModel.Token);
                if (encryptKey != "")
                {
                    if (dtoRunBOReportInModel.ReportName.ToString().Contains('|'))
                        ReportFileName = $"{dtoRunBOReportInModel.ReportName.ToString().Split('|')[0]}{DateTime.Now:ddhhmmss}";
                    else
                        ReportFileName = $"{dtoRunBOReportInModel.ReportName}{DateTime.Now:ddhhmmss}";
                    paramListArray = dtoRunBOReportInModel.ParamList.ToArray();
                    //decryption
                    paramlist = DecryptArray(paramListArray, encryptKey, dtoRunBOReportInModel.Token);
                    string errorMessage = "";
                    OutFile = wsTelerikReportSoapClient.RunBOTelerikReportByte(dtoRunBOReportInModel.ReportName, paramlist, ReportFileName, dtoRunBOReportInModel.DestFileFormat, ref errorMessage);
                    if (errorMessage.Split("|")[0] == "SUCCESS")
                    {
                        dtoRunBOReportOutModel.ErrMsg = "SUCCESS";
                        dtoRunBOReportOutModel.OutFile = OutFile;
                        dtoRunBOReportOutModel.FileName = ReportFileName + "." + dtoRunBOReportInModel.DestFileFormat;
                    }
                }
                return dtoRunBOReportOutModel;
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoRunBOReportInModel.Token);
                return null;
            }
        }
        public string DecryptArray(string[][] paramList, string encryptKey, string Token)
        {
            try
            {
                string[][] repArr = paramList;
                var repArrLength = repArr.GetLength(0);
                var newParamList = "";
                bool multiParam = false;
                bool tilt = false;
                string logoPath = "";
                int[] selectedIDs;
                var batIDResult = "";
                var batchID = "";
                int param;
                if (repArr != null)
                {
                    if (repArrLength > 0)
                    {
                        int i = 0;
                        while (i < repArrLength)
                        {
                            if (multiParam && tilt)
                            {
                                newParamList += "+" + repArr[i][0];
                                tilt = false;
                            }
                            else if (multiParam)
                            {
                                newParamList += "~+" + repArr[i][0];
                            }
                            else
                            {
                                newParamList += "+" + repArr[i][0];
                            }
                            if (repArr[i][1].ToString() == "Y")
                            {
                                object listId = "";
                                if (repArr[i][2] != null)
                                {
                                    if (repArr[i][2].ToString().Contains(","))
                                    {
                                        listId = repArr[i][2].ToString().Split(",");
                                        newParamList += "=";
                                        List<string> list = new List<string>();
                                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, Token))
                                        {
                                            for (param = 0; param <= (((string[])listId).Length - 1); param++)
                                            {
                                                if (!string.IsNullOrEmpty(((string[])listId)[param].ToString()))
                                                    list.Add(aesEncrypt.ToDec(((string[])listId)[param]));
                                            }
                                        }
                                        selectedIDs = list.Select(Int32.Parse).ToArray();
                                        batIDResult = GetBatID(selectedIDs, Token);
                                        if (batIDResult.Split('|')[0] == "SUCCESS")
                                        {
                                            batchID = batIDResult.Split('|')[1];
                                            newParamList += batchID;
                                        }
                                    }
                                    else
                                    {
                                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, Token))
                                        {
                                            newParamList += "=" + aesEncrypt.ToDec(repArr[i][2].ToString());
                                        }
                                    }
                                }
                                else
                                {
                                    newParamList += "=" + "";
                                }
                            }
                            else
                            {
                                if (repArr[i][2].ToString() != "NULL")
                                    newParamList += "=" + repArr[i][2].ToString();
                                else
                                {
                                    logoPath = wsTelerikReportSoapClient.GetServerPath().ToString();
                                    newParamList += "=" + logoPath;
                                }
                            }
                            if (repArr[i][3].ToString() == "Y")
                            {
                                multiParam = true;
                                tilt = true;
                                newParamList += "|";
                            }
                            i = i + 1;
                        }
                    }
                }
                return newParamList;
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, Token);
                return String.Empty;
            }
        }
        public string SanitizeFileName(string fileName)
        {
            string outputStr = "";
            char[] SplChr = new char[] { '.', '%', '^', '&', '*', '(', ')', '!', '~', '`', '/', ',', ':', '-', '+', ' ', ';', '?', '[', ']', '|', '>', '<', '#' };
            Int32 fileExtensionDotPosition = fileName.LastIndexOf(".");
            char[] fileNameCharArray = fileName.ToCharArray();
            for (int index = 0; index <= fileNameCharArray.Length - 1; index++)
            {
                if (SplChr.Contains(fileNameCharArray[index]) && index != fileExtensionDotPosition)
                    outputStr += "_";
                else
                    outputStr += fileNameCharArray[index];
            }
            return outputStr;
        }
        private string GetBatID(int[] selectedID, string Token)
        {
            try
            {
                using (OracleDB oracle = new OracleDB())
                {
                    oracle.oraCmd = new OracleCommand(Procedures.CREATE_TRMT_BATID, oracle.oraCon);
                    oracle.oraCmd.BindByName = true;
                    oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                    oracle.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = Token;
                    oracle.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    OracleParameter addArray = new OracleParameter
                    {
                        CollectionType = OracleCollectionType.PLSQLAssociativeArray,
                        Direction = ParameterDirection.Input,
                        ParameterName = "P_SELECTED_IDS",
                        Size = selectedID.Count(),
                        Value = selectedID.ToArray()
                    };
                    oracle.oraCmd.Parameters.Add(addArray);
                    oracle.oraCmd.CommandTimeout = 0;
                    oracle.oraCmd.ExecuteNonQuery();
                    return oracle.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, Token);
                return null;
            }
        }
        public string GetReportValue(List<DtoRunReportValDtlsInModel> dtoRunReportValInModel, string token)
        {
            try
            {
                string message = "";
                string encryptKey = AESEncrypt.getEncryptKey(token);
                if (encryptKey != "")
                {
                    using (OracleDB oracle = new OracleDB())
                    {
                        using (AESEncrypt aesObj = new AESEncrypt(encryptKey, token))
                        {
                            oracle.oraCmd = new OracleCommand(Procedures.CREATE_REPORT_VALUES, oracle.oraCon);
                            oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracle.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = token;
                            ICollection<DtoReportValDetailsInModels> dtoReportValsDetailsInModels = new Collection<DtoReportValDetailsInModels>();
                            dtoRunReportValInModel.ForEach(x =>
                            {
                                dtoReportValsDetailsInModels.Add(new DtoReportValDetailsInModels
                                {
                                    ParamName = x.ParameterName == null ? null : x.ParameterName.ToString(),
                                    ParamValue = x.ParameterValue == null ? null : x.ParameterValue.ToString(),
                                });
                            });
                            OracleParameter addArray = new OracleParameter
                            {
                                ParameterName = "P_REP_VAL_DTLS",
                                OracleDbType = OracleDbType.Object,
                                UdtTypeName = "ecs.run_rep_value_TAB_TYPE",
                                Value = dtoReportValsDetailsInModels.ToArray()
                            };
                            oracle.oraCmd.Parameters.Add(addArray);
                            oracle.oraCmd.Parameters.Add("P_REPORT_ID", OracleDbType.Int64).Direction = ParameterDirection.Output;
                            oracle.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracle.oraCmd.CommandTimeout = 45;
                            oracle.oraCmd.ExecuteNonQuery();
                            message = oracle.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            if (message == "SUCCESS")
                            {
                                return oracle.oraCmd.Parameters["P_REPORT_ID"].Value.ToString();

                            }
                        }
                    }
                }
                return message;
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, token);
                return null;
            }
        }
    }
}
