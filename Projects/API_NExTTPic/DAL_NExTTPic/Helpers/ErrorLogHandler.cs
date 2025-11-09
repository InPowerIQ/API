/*--------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                            What
----------------------------------------------------------------------------------------------------------------------------------------------------------
Nishanthi D                           07-Feb-2025                       Initial
--------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_NExTTPic.Models;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;

namespace DAL_NExTTPic.Helpers
{
    public static class ErrorLogHandler
    {
        public static void LogErrorFromNexttpicApp(DtoInsMobileErrorBeforeLoginInModel dtoInsMobileErrorBeforeLoginInModel
            , string ipAddress, string userAgent, string referer
            , string versionNumber, string deviceName, string deviceModel, string deviceType, string deviceOS)
        {
            lock (StaticValues.AppLogFileLock)
            {
                string filepath = GetLogFilePath();
                filepath = filepath + "/" + DateTime.Now.ToString("MM-dd-yyyy-HH") + "_AppErrorLog.txt";   //Text File Name
                if (!File.Exists(filepath))
                {
                    File.Create(filepath).Dispose();
                }

                StreamWriter streamWriter = File.AppendText(filepath);
                string message = string.Format("DateTime: {0}", GetDateAndTime());
                message += Environment.NewLine;
                message += "-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------";
                message += Environment.NewLine;
                message += string.Format("AppName: {0}", dtoInsMobileErrorBeforeLoginInModel.AppName);
                message += Environment.NewLine;
                message += string.Format("ApiName: {0}", dtoInsMobileErrorBeforeLoginInModel.ApiName);
                message += Environment.NewLine;
                message += string.Format("ControllerName: {0}", dtoInsMobileErrorBeforeLoginInModel.ControllerName);
                message += Environment.NewLine;
                message += string.Format("MethodName: {0}", dtoInsMobileErrorBeforeLoginInModel.MethodName);
                message += Environment.NewLine;
                message += string.Format("ErrorMessage: {0}", dtoInsMobileErrorBeforeLoginInModel.ErrorMessage);
                message += Environment.NewLine;
                message += string.Format("IpAddress: {0}", ipAddress);
                message += Environment.NewLine;
                message += string.Format("UserAgent: {0}", userAgent);
                message += Environment.NewLine;
                message += string.Format("Referer: {0}", referer);
                message += Environment.NewLine;
                message += string.Format("VersionNumber: {0}", versionNumber);
                message += Environment.NewLine;
                message += string.Format("DeviceName: {0}", deviceName);
                message += Environment.NewLine;
                message += string.Format("DeviceModel: {0}", deviceModel);
                message += Environment.NewLine;
                message += string.Format("DeviceType: {0}", deviceType);
                message += Environment.NewLine;
                message += string.Format("DeviceOS: {0}", deviceOS);
                message += Environment.NewLine;
                message += "-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------";
                message += Environment.NewLine;
                streamWriter.WriteLine(message);
                streamWriter.Flush();
                streamWriter.Close();
            }
        }
        public static void LogErrorForException(Exception ex
            , string ipAddress, string userAgent, string referer, string appName
            , string versionNumber, string deviceName,  string deviceModel, string deviceType, string deviceOS)
        {
            lock (StaticValues.APILogFileLock)
            {
                string filepath = GetLogFilePath();
                filepath = filepath + "/" + DateTime.Now.ToString("MM-dd-yyyy-HH") + "_ErrorLog.txt";   //Text File Name
                if (!File.Exists(filepath))
                {
                    File.Create(filepath).Dispose();
                }

                StackTrace stackTrace = new(ex, true);
                var st = stackTrace.GetFrames()[stackTrace.FrameCount - 1];

                StreamWriter streamWriter = File.AppendText(filepath);
                string message = string.Format("DateTime: {0}", GetDateAndTime());
                message += Environment.NewLine;
                message += "-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------";
                message += Environment.NewLine;
                message += string.Format("ControllerName: {0}", st.GetMethod().DeclaringType.Name);
                message += Environment.NewLine;
                message += string.Format("MethodName: {0}", st.GetMethod().Name);
                message += Environment.NewLine;
                message += string.Format("ErrorlineNo: {0}", "Line: " + st.GetFileLineNumber());
                message += Environment.NewLine;
                message += string.Format("ErrorMessage: {0}", ex.GetType().Name.ToString());
                message += Environment.NewLine;
                message += string.Format("ExtType: {0}", ex.GetType().Name.ToString());
                message += Environment.NewLine;
                message += string.Format("Message: {0}", ex.Message);
                message += Environment.NewLine;
                message += string.Format("IpAddress: {0}", ipAddress);
                message += Environment.NewLine;
                message += string.Format("UserAgent: {0}", userAgent);
                message += Environment.NewLine;
                message += string.Format("Referer: {0}", referer);
                message += Environment.NewLine;
                message += string.Format("AppName: {0}", appName);
                message += Environment.NewLine;
                message += string.Format("VersionNumber: {0}", versionNumber);
                message += Environment.NewLine;
                message += string.Format("DeviceName: {0}", deviceName);
                message += Environment.NewLine;
                message += string.Format("DeviceModel: {0}", deviceModel);
                message += Environment.NewLine;
                message += string.Format("DeviceType: {0}", deviceType);
                message += Environment.NewLine;
                message += string.Format("DeviceOS: {0}", deviceOS);
                message += Environment.NewLine;

                if (ex.InnerException != null)
                {
                    message += Environment.NewLine;
                    message += string.Format("InnerExceptionMessage: {0}", ConcatenateExceptionMessages(ex.InnerException));
                }

                message += Environment.NewLine;
                message += string.Format("StackTrace: {0}", ex.StackTrace);
                message += Environment.NewLine;
                message += string.Format("Source: {0}", ex.Source);
                message += Environment.NewLine;
                message += string.Format("TargetSite: {0}", ex.TargetSite.ToString());
                message += Environment.NewLine;
                message += "-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------";
                message += Environment.NewLine;
                streamWriter.WriteLine(message);
                streamWriter.Flush();
                streamWriter.Close();
            }
        }
      
        public static void ApplicationLog(string requests, string controllerName, string methodName
            , string response, string ipAddress, string userAgent, string referer, string appName
            , string versionNumber,  string deviceName, string deviceModel, string deviceType, string deviceOS)
        {
            lock (StaticValues.APILogFileLock)
            {
                string filepath = GetLogFilePath();
                filepath = filepath + "/" + DateTime.Now.ToString("MM-dd-yyyy-HH") + "_ErrorLog.txt";   //Text File Name
                if (!File.Exists(filepath))
                {
                    File.Create(filepath).Dispose();
                }

                StreamWriter streamWriter = File.AppendText(filepath);
                string message = string.Format("DateTime: {0}", GetDateAndTime());
                message += Environment.NewLine;
                message += "-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------";
                message += Environment.NewLine;
                message += string.Format("Requests: {0}", requests);
                message += Environment.NewLine;
                message += string.Format("ControllerName: {0}", controllerName);
                message += Environment.NewLine;
                message += string.Format("MethodName: {0}", methodName);
                message += Environment.NewLine;
                message += string.Format("Message: {0}", response);
                message += Environment.NewLine;
                message += string.Format("IpAddress: {0}", ipAddress);
                message += Environment.NewLine;
                message += string.Format("UserAgent: {0}", userAgent);
                message += Environment.NewLine;
                message += string.Format("Referer: {0}", referer);
                message += Environment.NewLine;
                message += string.Format("AppName: {0}", appName);
                message += Environment.NewLine;
                message += string.Format("VersionNumber: {0}", versionNumber);
                message += Environment.NewLine;
                message += string.Format("DeviceName: {0}", deviceName);
                message += Environment.NewLine;
                message += string.Format("DeviceModel: {0}", deviceModel);
                message += Environment.NewLine;
                message += string.Format("DeviceType: {0}", deviceType);
                message += Environment.NewLine;
                message += string.Format("DeviceOS: {0}", deviceOS);
                message += Environment.NewLine;

                message += "-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------";
                message += Environment.NewLine;
                streamWriter.WriteLine(message);
                streamWriter.Flush();
                streamWriter.Close();
            }
        }
        public static void LogErrorForModelValidation(Exception ex
           , string ipAddress, string userAgent, string referer, string appName
           , string versionNumber, string deviceName, string deviceModel, string deviceType, string deviceOS, string requestedParameter, string requestUrl)
        {
            lock (StaticValues.APILogFileLock)
            {
                string filepath = GetLogFilePath();
                filepath = filepath + "/" + DateTime.Now.ToString("MM-dd-yyyy-HH") + "_ErrorLog.txt";   //Text File Name
                if (!File.Exists(filepath))
                {
                    File.Create(filepath).Dispose();
                }

                StackTrace stackTrace = new(ex, true);
                var st = stackTrace.GetFrames()[stackTrace.FrameCount - 1];

                StreamWriter streamWriter = File.AppendText(filepath);
                string message = string.Format("DateTime: {0}", GetDateAndTime());
                message += Environment.NewLine;
                message += "-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------";
                message += Environment.NewLine;
                message += string.Format("ControllerName: {0}", st.GetMethod().DeclaringType.Name);
                message += Environment.NewLine;
                message += string.Format("MethodName: {0}", st.GetMethod().Name);
                message += Environment.NewLine;
                message += string.Format("ErrorlineNo: {0}", "Line: " + st.GetFileLineNumber());
                message += Environment.NewLine;
                message += string.Format("ErrorMessage: {0}", ex.GetType().Name.ToString());
                message += Environment.NewLine;
                message += string.Format("ExtType: {0}", ex.GetType().Name.ToString());
                message += Environment.NewLine;
                message += string.Format("Message: {0}", ex.Message);
                message += Environment.NewLine;
                message += string.Format("IpAddress: {0}", ipAddress);
                message += Environment.NewLine;
                message += string.Format("UserAgent: {0}", userAgent);
                message += Environment.NewLine;
                message += string.Format("Referer: {0}", referer);
                message += Environment.NewLine;
                message += string.Format("AppName: {0}", appName);
                message += Environment.NewLine;
                message += string.Format("VersionNumber: {0}", versionNumber);
                message += Environment.NewLine;
                message += string.Format("DeviceName: {0}", deviceName);
                message += Environment.NewLine;
                message += string.Format("DeviceModel: {0}", deviceModel);
                message += Environment.NewLine;
                message += string.Format("DeviceType: {0}", deviceType);
                message += Environment.NewLine;
                message += string.Format("DeviceOS: {0}", deviceOS);
                message += Environment.NewLine;
                message += string.Format("RequestedParameter: {0}", requestedParameter);
                message += Environment.NewLine;
                message += string.Format("RequestUrl: {0}", requestUrl);
                message += Environment.NewLine;

                if (ex.InnerException != null)
                {
                    message += Environment.NewLine;
                    message += string.Format("InnerExceptionMessage: {0}", ConcatenateExceptionMessages(ex.InnerException));
                }

                message += Environment.NewLine;
                message += string.Format("StackTrace: {0}", ex.StackTrace);
                message += Environment.NewLine;
                message += string.Format("Source: {0}", ex.Source);
                message += Environment.NewLine;
                message += string.Format("TargetSite: {0}", ex.TargetSite.ToString());
                message += Environment.NewLine;
                message += "-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------";
                message += Environment.NewLine;
                streamWriter.WriteLine(message);
                streamWriter.Flush();
                streamWriter.Close();
            }
        }

        private static string ConcatenateExceptionMessages(Exception ex)
        {
            string fullMessage = ex.Message;
            Exception innerEx = ex.InnerException;

            while (innerEx != null)
            {
                fullMessage += " --> " + innerEx.Message;
                innerEx = innerEx.InnerException;
            }

            return fullMessage;
        }

        private static string GetDateAndTime()
        {
            string output = string.Empty;
            string timeZoneName = TimeZone.CurrentTimeZone.StandardName;
            string[] timeZoneWords = timeZoneName.Split(' ');
            foreach (string timeZoneWord in timeZoneWords)
            {
                if (timeZoneWord[0] != '(')
                    output += timeZoneWord[0];
                else
                    output += timeZoneWord;
            }
            return DateTime.Now + " " + output;
        }

        private static string GetLogFilePath()
        {
            string serverName = Environment.MachineName;
            string siteName = BusinessConstants.ErrorFolderName;
            string filepath = Path.Combine(@"E:\ErrorLogs\" + serverName + "/" + siteName + "_ErrorLogs/" + DateTime.Today.ToString("MM-dd-yyyy"));
            if (!Directory.Exists(filepath))
            {
                try
                {
                    Directory.CreateDirectory(filepath);
                }
                catch
                {
                    // If creating directory on E drive fails, try creating on D drive
                    filepath = Path.Combine(@"D:\ErrorLogs\" + serverName + "/" + siteName + "_ErrorLogs/" + DateTime.Today.ToString("MM-dd-yyyy"));

                    if (!Directory.Exists(filepath))
                    {
                        try
                        {
                            Directory.CreateDirectory(filepath);
                        }
                        catch
                        {
                            // If creating directory on D drive fails, create on C drive
                            filepath = Path.Combine(@"C:\ErrorLogs\" + serverName + "/" + siteName + "_ErrorLogs/" + DateTime.Today.ToString("MM-dd-yyyy"));

                            if (!Directory.Exists(filepath))
                            {
                                Directory.CreateDirectory(filepath);
                            }
                        }
                    }
                }
            }
            return filepath;
        }
    }
}
