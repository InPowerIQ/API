/*------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Nishanthi D                         18-Feb-2025                       Initial
------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_KONGiQADMIN.AES_Services;
using DAL_KONGiQADMIN.OracleConnectionServices;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_KONGiQADMIN.Helpers
{
    public static class LogService
    {
        public static void AddLogForLogin(Exception ex, string portSessionID)
        {
            StackTrace trace = new StackTrace(ex, true);
            var st = trace.GetFrames()[trace.FrameCount - 1];
            string controllerName = st.GetMethod().DeclaringType.Name;
            string methodName = st.GetMethod().Name;
            string exception = ex.Message + " &-& " + ex.StackTrace;
            var apiName = st.GetMethod().DeclaringType.Assembly.GetName().Name;

            using (OracleDB oracleDB = new OracleDB())
            {
                oracleDB.oraCmd = new OracleCommand(Procedures.SET_LOG_APP_VALS, oracleDB.oraCon);
                oracleDB.oraCmd.BindByName = true;
                oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                oracleDB.oraCmd.Parameters.Add("P_API_NAME", OracleDbType.Varchar2).Value = apiName;
                oracleDB.oraCmd.Parameters.Add("P_CONTROLLER_NAME", OracleDbType.Varchar2).Value = controllerName;
                oracleDB.oraCmd.Parameters.Add("P_METHOD_NAME", OracleDbType.Varchar2).Value = methodName;
                oracleDB.oraCmd.Parameters.Add("P_ERROR_MSG", OracleDbType.Varchar2).Value = exception;
                oracleDB.oraCmd.Parameters.Add("P_PORT_SESSION_ID", OracleDbType.Int64).Value = Convert.ToInt64(portSessionID);
                oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                oracleDB.oraCmd.CommandTimeout = 0;
                oracleDB.oraCmd.ExecuteNonQuery();
                string pmsg = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
            }
        }

        public static void AddLogs(string methodName, string controllerName, string apiName, string exception, string token)
        {
            using (OracleDB oracleDB = new OracleDB())
            {
                oracleDB.oraCmd = new OracleCommand(Procedures.SET_LOG_APP_VALS, oracleDB.oraCon);
                oracleDB.oraCmd.BindByName = true;
                oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                oracleDB.oraCmd.Parameters.Add("P_API_NAME", OracleDbType.Varchar2).Value = apiName;
                oracleDB.oraCmd.Parameters.Add("P_CONTROLLER_NAME", OracleDbType.Varchar2).Value = controllerName;
                oracleDB.oraCmd.Parameters.Add("P_METHOD_NAME", OracleDbType.Varchar2).Value = methodName;
                oracleDB.oraCmd.Parameters.Add("P_ERROR_MSG", OracleDbType.Varchar2).Value = exception;
                oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = token;
                oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                oracleDB.oraCmd.CommandTimeout = 0;
                oracleDB.oraCmd.ExecuteNonQuery();
                string pmsg = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
            }
        }

        public static void AddLog(Exception ex, string token)
        {
            StackTrace trace = new StackTrace(ex, true);
            var st = trace.GetFrames()[trace.FrameCount - 1];
            string controllerName = st.GetMethod().DeclaringType.Name;
            string methodName = st.GetMethod().Name;
            string exception = ex.Message + " &-& " + ex.StackTrace;
            var apiName = st.GetMethod().DeclaringType.Assembly.GetName().Name;

            using (OracleDB oracleDB = new OracleDB())
            {
                oracleDB.oraCmd = new OracleCommand(Procedures.SET_LOG_APP_VALS, oracleDB.oraCon);
                oracleDB.oraCmd.BindByName = true;
                oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                oracleDB.oraCmd.Parameters.Add("P_API_NAME", OracleDbType.Varchar2).Value = apiName;
                oracleDB.oraCmd.Parameters.Add("P_CONTROLLER_NAME", OracleDbType.Varchar2).Value = controllerName;
                oracleDB.oraCmd.Parameters.Add("P_METHOD_NAME", OracleDbType.Varchar2).Value = methodName;
                oracleDB.oraCmd.Parameters.Add("P_ERROR_MSG", OracleDbType.Varchar2).Value = exception;
                oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = token;
                oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                oracleDB.oraCmd.CommandTimeout = 0;
                oracleDB.oraCmd.ExecuteNonQuery();
                string pmsg = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
            }
        }

        public static void AddLogsForDebug(string methodName, string controllerName, string apiName, string errorMessage)
        {
            using (OracleDB oracleDB = new OracleDB())
            {
                oracleDB.oraCmd = new OracleCommand(Procedures.SET_LOG_APP_VALS, oracleDB.oraCon);
                oracleDB.oraCmd.BindByName = true;
                oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                oracleDB.oraCmd.Parameters.Add("P_API_NAME", OracleDbType.Varchar2).Value = apiName;
                oracleDB.oraCmd.Parameters.Add("P_CONTROLLER_NAME", OracleDbType.Varchar2).Value = controllerName;
                oracleDB.oraCmd.Parameters.Add("P_METHOD_NAME", OracleDbType.Varchar2).Value = methodName;
                oracleDB.oraCmd.Parameters.Add("P_ERROR_MSG", OracleDbType.Varchar2).Value = errorMessage;
                oracleDB.oraCmd.Parameters.Add("P_PORT_SESSION_ID", OracleDbType.Int64).Value = 10354967;
                oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                oracleDB.oraCmd.CommandTimeout = 0;
                oracleDB.oraCmd.ExecuteNonQuery();
                string pmsg = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
            }
        }

        public static Tuple<string, string> AddActivityLog(string urlPath, string request, string portalSessionID, string token, long statusCode, string errorMessage)
        {
            string pmsg = "";
            string actLogID = "";
            string controller = urlPath.Split('/')[2];
            string method = urlPath.Split('/')[3];
            using (OracleDB oracleDB = new OracleDB())
            {
                oracleDB.oraCmd = new OracleCommand(Procedures.MNG_ACT_LOG_APP, oracleDB.oraCon);
                oracleDB.oraCmd.BindByName = true;
                oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = token;
                oracleDB.oraCmd.Parameters.Add("P_URL_PATH", OracleDbType.Varchar2).Value = urlPath;
                oracleDB.oraCmd.Parameters.Add("P_REQUEST", OracleDbType.Clob).Value = request;
                oracleDB.oraCmd.Parameters.Add("P_PORT_SESSION_ID", OracleDbType.Varchar2).Value = Convert.ToInt64(portalSessionID);
                oracleDB.oraCmd.Parameters.Add("P_STATUS_CODE", OracleDbType.Varchar2).Value = statusCode;
                if (statusCode == 400 || statusCode == 406 || statusCode == 500)
                {
                    if (!string.IsNullOrWhiteSpace(errorMessage))
                    {
                        oracleDB.oraCmd.Parameters.Add("P_ERROR_MESSAGE", OracleDbType.Clob).Value = errorMessage;
                    }
                }
                else if (statusCode == 401)
                {
                    oracleDB.oraCmd.Parameters.Add("P_ERROR_MESSAGE", OracleDbType.Clob).Value = "Unauthorized access to this method.";
                }
                oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                oracleDB.oraCmd.Parameters.Add("P_ACT_LOG_ADS_ID", OracleDbType.Int64, 10).Direction = ParameterDirection.Output;

                oracleDB.oraCmd.CommandTimeout = 0;
                oracleDB.oraCmd.ExecuteNonQuery();
                pmsg = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                actLogID = oracleDB.oraCmd.Parameters["P_ACT_LOG_ADS_ID"].Value.ToString();
                if (pmsg != "SUCCESS")
                {
                    LogService.AddLogs(method, controller, BusinessConstants.applicationName, "Problem in insert the request details in Activity_Logs table.", token);
                }
                return new Tuple<string, string>(pmsg, actLogID.ToString());
            }
        }

        public static string ManageTokenDetails(string token, string portSessionID, string mode)
        {
            using (OracleDB oracleDB = new OracleDB())
            {
                oracleDB.oraCmd = new OracleCommand(Procedures.MNG_TOKEN_DTL_APP, oracleDB.oraCon);
                oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = token;
                oracleDB.oraCmd.Parameters.Add("P_PORT_SESSION_ID", OracleDbType.Int64).Value = Convert.ToInt64(portSessionID);
                oracleDB.oraCmd.Parameters.Add("P_MODE", OracleDbType.Varchar2).Value = mode;
                oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                oracleDB.oraCmd.CommandTimeout = 0;
                oracleDB.oraCmd.ExecuteNonQuery();
                string message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                return message;
            }
        }

        public static void AddLogForModelValidation(Exception ex, string token, string controllerName, string methodName)
        {
            StackTrace trace = new StackTrace(ex, true);
            string exception = ex.Message + " &-& " + ex.StackTrace;

            using (OracleDB oracle = new OracleDB())
            {
                oracle.oraCmd = new OracleCommand(Procedures.SET_LOG_APP_VALS, oracle.oraCon);
                oracle.oraCmd.BindByName = true;
                oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                oracle.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = token;
                oracle.oraCmd.Parameters.Add("P_API_NAME", OracleDbType.Varchar2).Value = "API_SELF_REG";
                oracle.oraCmd.Parameters.Add("P_CONTROL_NAME", OracleDbType.Varchar2).Value = controllerName;
                oracle.oraCmd.Parameters.Add("P_METHOD_NAME", OracleDbType.Varchar2).Value = methodName;
                oracle.oraCmd.Parameters.Add("P_ERROR_MSG", OracleDbType.Varchar2).Value = exception;
                oracle.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                oracle.oraCmd.CommandTimeout = 0;
                oracle.oraCmd.ExecuteNonQuery();
                string result = oracle.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
            }
        }
        /// <summary>
        /// This method logs in Activity Log table if model validation fails for each parameter
        /// </summary>
        /// <param name="ex"></param>
        /// <param name="tokenJWT"></param>
        /// <param name="portSessionID"></param>
        /// <param name="context"></param>
        /// <param name="requestedParameter"></param>
        /// <param name="urlPath"></param>
        /// <returns></returns>

        public static string AddLogForModelValidation(Exception ex, string tokenJWT, string portSessionID, ValidationContext context, string requestedParameter, string urlPath)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(tokenJWT))
                {
                    string encryptKey = StaticValues.tokenList.FirstOrDefault(x => x.Key == tokenJWT).Value;
                    string decryptedPortSessionId = string.Empty;
                    using (AESEncrypt aesEncrypt = new(encryptKey, tokenJWT))
                    {
                        decryptedPortSessionId = aesEncrypt.ToDec(portSessionID);
                    }
                    int statusCode = 401;
                    var message = LogService.AddActivityLog(urlPath, requestedParameter, decryptedPortSessionId, tokenJWT, statusCode, ex.Message);
                    return message.Item2;
                }
                return string.Empty;
            }
            catch (Exception exc)
            {
                LogService.AddLog(exc, tokenJWT);
                return String.Empty;
            }
        }

        public static void AddLogForDec(Exception ex, string token, string encryptedValue)
        {
            StackTrace trace = new StackTrace(ex, true);
            var st = trace.GetFrames()[trace.FrameCount - 1];
            string controllerName = st.GetMethod().DeclaringType.Name;
            string methodName = st.GetMethod().Name;
            string exception = "EncryptedValue : " + encryptedValue + " , " + ex.Message + " &-& " + ex.StackTrace;
            var ApiName = st.GetMethod().DeclaringType.Assembly.GetName().Name;

            using (OracleDB oracleDB = new OracleDB())
            {
                oracleDB.oraCmd = new OracleCommand(Procedures.SET_LOG_APP_VALS, oracleDB.oraCon);
                oracleDB.oraCmd.BindByName = true;
                oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                oracleDB.oraCmd.Parameters.Add("P_API_NAME", OracleDbType.Varchar2).Value = ApiName;
                oracleDB.oraCmd.Parameters.Add("P_CONTROLLER_NAME", OracleDbType.Varchar2).Value = controllerName;
                oracleDB.oraCmd.Parameters.Add("P_METHOD_NAME", OracleDbType.Varchar2).Value = methodName;
                oracleDB.oraCmd.Parameters.Add("P_ERROR_MSG", OracleDbType.Varchar2).Value = exception;
                oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = token;
                oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                oracleDB.oraCmd.CommandTimeout = 0;
                oracleDB.oraCmd.ExecuteNonQuery();
                string pmsg = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
            }
        }
    }
}
