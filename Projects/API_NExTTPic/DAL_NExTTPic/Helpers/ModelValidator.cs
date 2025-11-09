/*--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
   Who                                When                               What 
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Nishanthi D                           07-Feb-2025                       Initial
----------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Net.Sockets;

namespace DAL_NExTTPic.Helpers
{
   
    [AttributeUsage(AttributeTargets.Property)]
    public class AntiXssTextAttribute : ValidationAttribute
    {
        private readonly string? isEncDec;
        private readonly string? strLength;
        public AntiXssTextAttribute(string? IsEncDec = null, string? StrLength = null)
        {
            isEncDec = IsEncDec;
            strLength = StrLength;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            string Value = "";
            var encodedValue = "";
            try
            {
                if (value != null)
                {
                    Value = value.ToString();
                   
                    encodedValue = EncodeHelper.ToTextEncoded(Value);
                    if (encodedValue == "INVALID_INPUT")
                    {
                        throw new Exception("Entered input is invalid when text encoded. - " + validationContext.DisplayName + " - " + value);
                    }
                    validationContext.ObjectInstance.GetType().GetProperty(validationContext.MemberName)?.SetValue(validationContext.ObjectInstance, encodedValue);
                }
                return ValidationResult.Success;
            }
            catch (Exception ex)
            {
                ExceptionMessagesConcatenation cv = new ExceptionMessagesConcatenation();
                string customMessage = cv.ConcatenateExceptionMessages(ex) + validationContext.ObjectInstance + " - " + validationContext.DisplayName;
                Exception exception = new Exception(customMessage, ex);               
                string requestedParameter = "Caught in AntiXssText : " + validationContext.DisplayName + " = " + value + ", Decrypted Value:  " + Value + ", Encoded Value:  " + encodedValue;
                var httpContext = validationContext.GetService(typeof(IHttpContextAccessor)) as IHttpContextAccessor;              
                var headers = httpContext?.HttpContext?.Request?.Headers;
                var requestUrl = httpContext?.HttpContext?.Request?.Path.Value;
                var logs = headers?.ToString();
                string ipAddress;
                ipAddress = httpContext?.HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();

                if (ipAddress == "" || ipAddress == null)
                {
                    ipAddress = httpContext?.HttpContext.Connection.RemoteIpAddress.ToString();
                    if (ipAddress == "" || ipAddress == null)
                    {
                        ipAddress = httpContext?.HttpContext.Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    }
                }

                if (ipAddress == "::1")
                {
                    ipAddress = Dns.GetHostEntry(Dns.GetHostName()).AddressList
                        .First(a => a.AddressFamily == AddressFamily.InterNetwork).ToString();
                }
                ErrorLogHandler.LogErrorForModelValidation(ex, ipAddress, headers?["User-Agent"], headers?["Referer"], headers?["SourceAppName"], headers?["AppVersion"], headers?["DeviceName"], headers?["DeviceModel"], headers?["DeviceType"], headers?["DeviceOS"], requestedParameter,requestUrl);
                return new ValidationResult(JsonConvert.SerializeObject(""));        
            }
        }
    }


    [AttributeUsage(AttributeTargets.Property)]
    public class InpqStringLengthAttribute : ValidationAttribute
    {
        private readonly int _maxLength;

        public InpqStringLengthAttribute(int maxLength)
        {
            _maxLength = maxLength;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var length = 0;
            try
            {
                if (value != null)
                {
                    length = value.ToString().Length;
                    if (length > _maxLength)
                    {
                        throw new Exception("Length of the string exceeds the maximum limit. - " + validationContext.DisplayName + " - " + value);
                    }
                }
                return ValidationResult.Success;
            }
            catch (Exception ex)
            {
                ExceptionMessagesConcatenation cv = new ExceptionMessagesConcatenation();                
                string customMessage = cv.ConcatenateExceptionMessages(ex) + validationContext.ObjectInstance + " - " + validationContext.DisplayName;
                Exception exception = new Exception(customMessage, ex);                
                string requestedParameter = "Caught in InpqStringLength : " + validationContext.DisplayName + " = " + value + ", Length:" + length;
                var httpContext = validationContext.GetService(typeof(IHttpContextAccessor)) as IHttpContextAccessor;
                var headers = httpContext?.HttpContext?.Request?.Headers;
                var requestUrl = httpContext?.HttpContext?.Request?.Path.Value;
                var logs = headers?.ToString();
                string ipAddress;
                ipAddress = httpContext?.HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();

                if (ipAddress == "" || ipAddress == null)
                {
                    ipAddress = httpContext?.HttpContext.Connection.RemoteIpAddress.ToString();
                    if (ipAddress == "" || ipAddress == null)
                    {
                        ipAddress = httpContext?.HttpContext.Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    }
                }

                if (ipAddress == "::1")
                {
                    ipAddress = Dns.GetHostEntry(Dns.GetHostName()).AddressList
                        .First(a => a.AddressFamily == AddressFamily.InterNetwork).ToString();
                }
                ErrorLogHandler.LogErrorForModelValidation(ex, ipAddress, headers?["User-Agent"], headers?["Referer"], headers?["SourceAppName"], headers?["AppVersion"], headers?["DeviceName"], headers?["DeviceModel"], headers?["DeviceType"], headers?["DeviceOS"], requestedParameter, requestUrl);
                return new ValidationResult(JsonConvert.SerializeObject(""));
            }
        }
    }

    [AttributeUsage(AttributeTargets.Property)]
    public class InpqDateTimeAttribute : ValidationAttribute
    {
        private readonly string? isRequiredField;

        public InpqDateTimeAttribute(string? requiredField = null)
        {
            isRequiredField = requiredField;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            try
            {
                if (value == null && isRequiredField == "Y")
                {
                    throw new Exception("Date Field is Required - " + validationContext.DisplayName + " - " + value);
                }
                else
                {
                    DateTime date;
                    if (DateTime.TryParse(value.ToString(), out date))
                    {
                        return ValidationResult.Success;
                    }
                    else
                    {
                        throw new Exception("Date Field is not valid - " + validationContext.DisplayName + " - " + value);
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionMessagesConcatenation cv = new ExceptionMessagesConcatenation();
                string customMessage = cv.ConcatenateExceptionMessages(ex) + validationContext.ObjectInstance + " - " + validationContext.DisplayName;
                Exception exception = new Exception(customMessage, ex);                
                string requestedParameter = "Caught in InpqDateTime : " + validationContext.DisplayName + " = " + value;
                var httpContext = validationContext.GetService(typeof(IHttpContextAccessor)) as IHttpContextAccessor;
                var headers = httpContext?.HttpContext?.Request?.Headers;
                var requestUrl = httpContext?.HttpContext?.Request?.Path.Value;
                var logs = headers?.ToString();
                string ipAddress;
                ipAddress = httpContext?.HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();

                if (ipAddress == "" || ipAddress == null)
                {
                    ipAddress = httpContext?.HttpContext.Connection.RemoteIpAddress.ToString();
                    if (ipAddress == "" || ipAddress == null)
                    {
                        ipAddress = httpContext?.HttpContext.Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    }
                }

                if (ipAddress == "::1")
                {
                    ipAddress = Dns.GetHostEntry(Dns.GetHostName()).AddressList
                        .First(a => a.AddressFamily == AddressFamily.InterNetwork).ToString();
                }
                ErrorLogHandler.LogErrorForModelValidation(ex, ipAddress, headers?["User-Agent"], headers?["Referer"], headers?["SourceAppName"], headers?["AppVersion"], headers?["DeviceName"], headers?["DeviceModel"], headers?["DeviceType"], headers?["DeviceOS"], requestedParameter, requestUrl);
                return new ValidationResult(JsonConvert.SerializeObject(""));
            }
        }
    }

    [AttributeUsage(AttributeTargets.Property)]
    public class InpqRequiredAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            try
            {
                if (value == null)
                {
                    throw new Exception("Required Field - " + validationContext.DisplayName + " - " + value);
                }
                else
                {
                    return ValidationResult.Success;
                }
            }
            catch (Exception ex)
            {
                ExceptionMessagesConcatenation cv = new ExceptionMessagesConcatenation();
                string customMessage = cv.ConcatenateExceptionMessages(ex) + validationContext.ObjectInstance + " - " + validationContext.DisplayName;
                Exception exception = new Exception(customMessage, ex);               
                string requestedParameter = "Caught in InpqRequiredAttribute : " + validationContext.DisplayName + " = " + value;
                var httpContext = validationContext.GetService(typeof(IHttpContextAccessor)) as IHttpContextAccessor;
                var headers = httpContext?.HttpContext?.Request?.Headers;
                var requestUrl = httpContext?.HttpContext?.Request?.Path.Value;
                var logs = headers?.ToString();
                string ipAddress;
                ipAddress = httpContext?.HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();

                if (ipAddress == "" || ipAddress == null)
                {
                    ipAddress = httpContext?.HttpContext.Connection.RemoteIpAddress.ToString();
                    if (ipAddress == "" || ipAddress == null)
                    {
                        ipAddress = httpContext?.HttpContext.Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    }
                }

                if (ipAddress == "::1")
                {
                    ipAddress = Dns.GetHostEntry(Dns.GetHostName()).AddressList
                        .First(a => a.AddressFamily == AddressFamily.InterNetwork).ToString();
                }
                ErrorLogHandler.LogErrorForModelValidation(ex, ipAddress, headers?["User-Agent"], headers?["Referer"], headers?["SourceAppName"], headers?["AppVersion"], headers?["DeviceName"], headers?["DeviceModel"], headers?["DeviceType"], headers?["DeviceOS"], requestedParameter, requestUrl);
                return new ValidationResult(JsonConvert.SerializeObject(""));
            }
        }
    }       
    public class ExceptionMessagesConcatenation
    {
        public string ConcatenateExceptionMessages(Exception ex)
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
    }
    public class AntiXssESignAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var encodedValue = "";
            try
            {
                if (value != null)
                {
                    string Value = value.ToString();
                    encodedValue = EncodeHelper.ToESignEncoded(Value);
                    if (encodedValue == "INVALID_INPUT")
                    {
                        throw new Exception("Entered input is invalid when ESign encoded. - " + validationContext.DisplayName + " - " + value);
                    }
                    validationContext.ObjectInstance.GetType().GetProperty(validationContext.MemberName)?.SetValue(validationContext.ObjectInstance, encodedValue);
                }
                return ValidationResult.Success;
            }
            catch (Exception ex)
            {
                ExceptionMessagesConcatenation cv = new ExceptionMessagesConcatenation();
                string customMessage = cv.ConcatenateExceptionMessages(ex) + validationContext.ObjectInstance + " - " + validationContext.DisplayName;
                Exception exception = new Exception(customMessage, ex);                
                string requestedParameter = "Caught in AntiXssESign : " + validationContext.DisplayName + " = " + value + ", Encoded Value:  " + encodedValue;
                var httpContext = validationContext.GetService(typeof(IHttpContextAccessor)) as IHttpContextAccessor;
                var headers = httpContext?.HttpContext?.Request?.Headers;
                var requestUrl = httpContext?.HttpContext?.Request?.Path.Value;
                var logs = headers?.ToString();
                string ipAddress;
                ipAddress = httpContext?.HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();

                if (ipAddress == "" || ipAddress == null)
                {
                    ipAddress = httpContext?.HttpContext.Connection.RemoteIpAddress.ToString();
                    if (ipAddress == "" || ipAddress == null)
                    {
                        ipAddress = httpContext?.HttpContext.Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    }
                }

                if (ipAddress == "::1")
                {
                    ipAddress = Dns.GetHostEntry(Dns.GetHostName()).AddressList
                        .First(a => a.AddressFamily == AddressFamily.InterNetwork).ToString();
                }
                ErrorLogHandler.LogErrorForModelValidation(ex, ipAddress, headers?["User-Agent"], headers?["Referer"], headers?["SourceAppName"], headers?["AppVersion"], headers?["DeviceName"], headers?["DeviceModel"], headers?["DeviceType"], headers?["DeviceOS"], requestedParameter, requestUrl);
                return new ValidationResult(JsonConvert.SerializeObject(""));
            }
        }
    }  
}





