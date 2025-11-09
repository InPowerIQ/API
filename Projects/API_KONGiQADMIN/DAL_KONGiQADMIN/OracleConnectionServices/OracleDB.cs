/*-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Nishanthi D                           18-Feb-2025                       Initial
          
-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_KONGiQADMIN.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_KONGiQADMIN.OracleConnectionServices
{
    public class OracleDB : IDisposable
    {
        public static string OracleConnection = string.Empty;
        public OracleConnection oraCon;
        public OracleCommand oraCmd;
        public OracleDataAdapter oraAdp;
        /*public OracleDataReader oraDR = null;*/
        public OracleDataReader oraDR;
        private bool disposedValue;
        public DataTable dt;
        public DataSet ds;
        public OracleDB()
        {
            oraCon = new OracleConnection(OracleConnection);
            oraAdp = new OracleDataAdapter();
            dt = new DataTable();
            ds = new DataSet();
            Open_Con();
        }
        public void Open_Con()
        {
            if (oraCon.State != ConnectionState.Open)
            {
                oraCon.Open();
            }
        }
        public void Close_Con()
        {
            oraCon.Close();
        }
        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    dt.Dispose();
                    ds.Dispose();
                    if (oraDR != null) { oraDR.Dispose(); }
                    /*oraAdp.Dispose();*/
                    if (oraAdp != null) { oraAdp.Dispose(); }
                    /* oraCmd.Dispose();*/
                    if (oraCmd != null) { oraCmd.Dispose(); }
                    Close_Con();
                    oraCon.Dispose();

                }

                // TODO: free unmanaged resources (unmanaged objects) and override finalizer
                // TODO: set large fields to null
                disposedValue = true;
            }
        }

        // // TODO: override finalizer only if 'Dispose(bool disposing)' has code to free unmanaged resources
        // ~Oracle_DB()
        // {
        //     // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
        //     Dispose(disposing: false);
        // }
        public void Dispose()
        {
            // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }

    public static class Procedure
    {
        public static string GetProcedureName(string token, string controller, string action)
        {
            string retVal = "";
            using (OracleDB oracleDB = new OracleDB())
            {
                oracleDB.oraCmd = new OracleCommand("BO_APP_LOGIN_PKG.GET_PKG_PROC_NAME", oracleDB.oraCon);
                oracleDB.oraCmd.BindByName = true;
                oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = token;
                oracleDB.oraCmd.Parameters.Add("P_ACTION_NAME", OracleDbType.Varchar2).Value = action;
                oracleDB.oraCmd.Parameters.Add("P_APPLICATION_NAME", OracleDbType.Varchar2).Value = BusinessConstants.applicationName;
                oracleDB.oraCmd.Parameters.Add("P_CONTROLLER_NAME", OracleDbType.Varchar2).Value = controller.Remove(controller.Length - 3);
                oracleDB.oraCmd.Parameters.Add("retVal", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.ReturnValue;
                oracleDB.oraCmd.CommandTimeout = 0;
                oracleDB.oraCmd.ExecuteNonQuery();
                retVal = oracleDB.oraCmd.Parameters["retVal"].Value.ToString();
            }
            return retVal;
        }

        public static string GetProcedureNameForStatic(string token, string controller, string action)
        {
            string retVal = "";
            using (OracleDB oracleDB = new OracleDB())
            {
                oracleDB.oraCmd = new OracleCommand("BO_APP_LOGIN_PKG.GET_PKG_PROC_NAME", oracleDB.oraCon);
                oracleDB.oraCmd.BindByName = true;
                oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = token;
                oracleDB.oraCmd.Parameters.Add("P_ACTION_NAME", OracleDbType.Varchar2).Value = action;
                oracleDB.oraCmd.Parameters.Add("P_APPLICATION_NAME", OracleDbType.Varchar2).Value = BusinessConstants.applicationName;
                oracleDB.oraCmd.Parameters.Add("P_CONTROLLER_NAME", OracleDbType.Varchar2).Value = controller;
                oracleDB.oraCmd.Parameters.Add("retVal", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.ReturnValue;
                oracleDB.oraCmd.CommandTimeout = 0;
                oracleDB.oraCmd.ExecuteNonQuery();
                retVal = oracleDB.oraCmd.Parameters["retVal"].Value.ToString();
            }
            return retVal;
        }
    }
}
