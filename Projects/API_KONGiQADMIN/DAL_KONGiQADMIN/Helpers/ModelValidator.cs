/*--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
   Who                                When                               What 
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Nishanthi D                           18-Feb-2025                       Initial
----------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_KONGiQADMIN.Extension;
using DAL_KONGiQADMIN.Models;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace DAL_KONGiQADMIN.Helpers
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
                    if (isEncDec == "PIIDec")
                    {
                        Value = EncodeHelper.ToPIIDec(Value, strLength, validationContext);
                        if (Value == "INVALID_STR_LENGTH")
                        {
                            throw new Exception("Length of the string exceeds the maximum limit. - ");
                        }
                    }
                    encodedValue = EncodeHelper.ToTextEncoded(Value);
                    if (encodedValue == "INVALID_INPUT")
                    {
                        throw new Exception("Entered input is invalid when text encoded. - ");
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
                var dtoBaseInModel = validationContext.ObjectInstance as DtoBaseInModel;
                var token = dtoBaseInModel.Token.ToString();
                var portSessionID = dtoBaseInModel.PortSessionID.ToString();
                string requestedParameter = "Caught in AntiXssText : " + validationContext.DisplayName + " = " + value + ", Decrypted Value:  " + Value + ", Encoded Value:  " + encodedValue;
                var httpContext = validationContext.GetService(typeof(IHttpContextAccessor)) as IHttpContextAccessor;
                var requestUrl = httpContext?.HttpContext?.Request?.Path.Value;
                string activityLogID = LogService.AddLogForModelValidation(exception, token, portSessionID, validationContext, requestedParameter, requestUrl);
                return new ValidationResult(JsonConvert.SerializeObject(activityLogID));
            }
        }
    }

    [AttributeUsage(AttributeTargets.Property)]
    public class INPQStringLengthAttribute : ValidationAttribute
    {
        private readonly int _maxLength;

        public INPQStringLengthAttribute(int maxLength)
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
                        throw new Exception("Length of the string exceeds the maximum limit. - ");
                    }
                }
                return ValidationResult.Success;
            }
            catch (Exception ex)
            {
                ExceptionMessagesConcatenation cv = new ExceptionMessagesConcatenation();
                string customMessage = cv.ConcatenateExceptionMessages(ex) + validationContext.ObjectInstance + " - " + validationContext.DisplayName;
                Exception exception = new Exception(customMessage, ex);
                var dtoBaseInModel = validationContext.ObjectInstance as DtoBaseInModel;
                var token = dtoBaseInModel.Token.ToString();
                var portSessionID = dtoBaseInModel.PortSessionID.ToString();
                string requestedParameter = "Caught in INPQStringLength : " + validationContext.DisplayName + " = " + value + ", Length:" + length;
                var httpContext = validationContext.GetService(typeof(IHttpContextAccessor)) as IHttpContextAccessor;
                var requestUrl = httpContext?.HttpContext?.Request?.Path.Value;
                string activityLogID = LogService.AddLogForModelValidation(exception, token, portSessionID, validationContext, requestedParameter, requestUrl);
                return new ValidationResult(JsonConvert.SerializeObject(activityLogID));
            }
        }
    }

    [AttributeUsage(AttributeTargets.Property)]
    public class INPQDateTimeAttribute : ValidationAttribute
    {
        private readonly string? isRequiredField;

        public INPQDateTimeAttribute(string? requiredField = null)
        {
            isRequiredField = requiredField;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            try
            {
                if (value == null && isRequiredField == "Y")
                {
                    throw new Exception("Date Field is Required - ");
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
                        throw new Exception("Date Field is not valid - ");
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionMessagesConcatenation cv = new ExceptionMessagesConcatenation();
                string customMessage = cv.ConcatenateExceptionMessages(ex) + validationContext.ObjectInstance + " - " + validationContext.DisplayName;
                Exception exception = new Exception(customMessage, ex);
                var dtoBaseInModel = validationContext.ObjectInstance as DtoBaseInModel;
                var token = dtoBaseInModel.Token.ToString();
                var portSessionID = dtoBaseInModel.PortSessionID.ToString();
                string requestedParameter = "Caught in INPQDateTime : " + validationContext.DisplayName + " = " + value;
                var httpContext = validationContext.GetService(typeof(IHttpContextAccessor)) as IHttpContextAccessor;
                var requestUrl = httpContext?.HttpContext?.Request?.Path.Value;
                string activityLogID = LogService.AddLogForModelValidation(exception, token, portSessionID, validationContext, requestedParameter, requestUrl);
                return new ValidationResult(JsonConvert.SerializeObject(activityLogID));
            }
        }
    }

    [AttributeUsage(AttributeTargets.Property)]
    public class INPQRequiredAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            try
            {
                if (value == null)
                {
                    throw new Exception("Required Field - ");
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
                var dtoBaseInModel = validationContext.ObjectInstance as DtoBaseInModel;
                var token = dtoBaseInModel.Token.ToString();
                var portSessionID = dtoBaseInModel.PortSessionID.ToString();
                string requestedParameter = "Caught in INPQRequiredAttribute : " + validationContext.DisplayName + " = " + value;
                var httpContext = validationContext.GetService(typeof(IHttpContextAccessor)) as IHttpContextAccessor;
                var requestUrl = httpContext?.HttpContext?.Request?.Path.Value;
                string activityLogID = LogService.AddLogForModelValidation(exception, token, portSessionID, validationContext, requestedParameter, requestUrl);
                return new ValidationResult(JsonConvert.SerializeObject(activityLogID));
            }
        }
    }


    [AttributeUsage(AttributeTargets.Property)]
    public class AntiXssHtmlAttribute : ValidationAttribute
    {
        private readonly string? isEncDec;
        private readonly string? strLength;
        public AntiXssHtmlAttribute(string? IsEncDec = null, string? StrLength = null)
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
                    if (isEncDec == "PIIDec")
                    {
                        Value = EncodeHelper.ToPIIDec(Value, strLength, validationContext);
                        if (Value == "INVALID_STR_LENGTH")
                        {
                            throw new Exception("Length of the string exceeds the maximum limit. - ");
                        }
                    }
                    encodedValue = EncodeHelper.ToHTMLEncoded(Value);
                    if (encodedValue == "INVALID_INPUT")
                    {
                        throw new Exception("Entered input is invalid when text encoded. - ");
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
                var dtoBaseInModel = validationContext.ObjectInstance as DtoBaseInModel;
                var token = dtoBaseInModel.Token.ToString();
                var portSessionID = dtoBaseInModel.PortSessionID.ToString();
                string requestedParameter = "Caught in AntiXssHtml : " + validationContext.DisplayName + " = " + value + ", Decrypted Value:  " + Value + ", Encoded Value:  " + encodedValue;
                var httpContext = validationContext.GetService(typeof(IHttpContextAccessor)) as IHttpContextAccessor;
                var requestUrl = httpContext?.HttpContext?.Request?.Path.Value;
                string activityLogID = LogService.AddLogForModelValidation(exception, token, portSessionID, validationContext, requestedParameter, requestUrl);
                return new ValidationResult(JsonConvert.SerializeObject(activityLogID));
            }
        }

    }
    [AttributeUsage(AttributeTargets.Property)]
    public class PasswordReqAttribute : ValidationAttribute
    {
        private readonly string isEncDec;
        private readonly string strLength;
        private readonly string? isLogin;
        public PasswordReqAttribute(string IsEncDec, string StrLength, string? IsLogin = null)
        {
            isEncDec = IsEncDec;
            strLength = StrLength;
            isLogin = IsLogin;
        }
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            string password = "";
            var encodedValue = "";
            try
            {
                if (value != null)
                {
                    password = value.ToString();
                    if (isEncDec == "PIIDec")
                    {
                        password = EncodeHelper.ToPwdDec(password, strLength, isLogin, validationContext);
                        if (password == "INVALID_STR_LENGTH")
                        {
                            throw new Exception("Length of the password exceeds the maximum limit. - ");
                        }
                    }
                    if (IsPasswordValid(password))
                    {
                        encodedValue = EncodeHelper.ToTextEncoded(password);
                        if (encodedValue == "INVALID_INPUT")
                        {
                            throw new Exception("Entered password is invalid when text encoded. - ");
                        }
                        validationContext.ObjectInstance.GetType().GetProperty(validationContext.MemberName)?.SetValue(validationContext.ObjectInstance, encodedValue);
                        return ValidationResult.Success;
                    }
                    else
                    {
                        throw new Exception("Entered password is invalid when regex checked. - ");
                    }
                }
                return ValidationResult.Success;
            }
            catch (Exception ex)
            {
                ExceptionMessagesConcatenation cv = new ExceptionMessagesConcatenation();
                string customMessage = cv.ConcatenateExceptionMessages(ex) + validationContext.ObjectInstance + " - " + validationContext.DisplayName;
                Exception exception = new Exception(customMessage, ex);
                var dtoBaseInModel = validationContext.ObjectInstance as DtoBaseInModel;
                var token = dtoBaseInModel.Token.ToString();
                var portSessionID = dtoBaseInModel.PortSessionID.ToString();
                string requestedParameter = "Caught in Password : " + validationContext.DisplayName + " = " + value + ", Decrypted Value:  " + password + ", Encoded Value:  " + encodedValue;
                var httpContext = validationContext.GetService(typeof(IHttpContextAccessor)) as IHttpContextAccessor;
                var requestUrl = httpContext?.HttpContext?.Request?.Path.Value;
                string activityLogID = LogService.AddLogForModelValidation(exception, token, portSessionID, validationContext, requestedParameter, requestUrl);
                return new ValidationResult(JsonConvert.SerializeObject(activityLogID));
            }
        }
        private bool IsPasswordValid(string password)
        {
            const string expressionVal = "^[a-zA-Z0-9._!@#$*()+\\S-]{8,16}$";
            Regex regex = new Regex(expressionVal);

            return regex.IsMatch(password) &&
                    Regex.IsMatch(password, @"\d") &&
                    Regex.IsMatch(password, @"[a-z]") &&
                    Regex.IsMatch(password, @"[A-Z]") &&
                    Regex.IsMatch(password, @"[._!@#$*()+-]");
        }
    }
    [AttributeUsage(AttributeTargets.Property)]
    public class EmailAttribute : ValidationAttribute
    {
        private readonly string? isEncDec;
        private readonly string? strLength;
        public EmailAttribute(string? IsEncDec = null, string? StrLength = null)
        {
            isEncDec = IsEncDec;
            strLength = StrLength;
        }
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            string Email = "";
            var encodedValue = "";
            try
            {
                if (value != null)
                {
                    Email = value.ToString();
                    if (isEncDec == "PIIDec")
                    {
                        Email = EncodeHelper.ToPIIDec(Email, strLength, validationContext);
                        if (Email == "INVALID_STR_LENGTH")
                        {
                            throw new Exception("Length of the Email exceeds the maximum limit. - ");
                        }
                    }
                    if (IsEmailValid(Email))
                    {
                        encodedValue = EncodeHelper.ToTextEncoded(Email);
                        if (encodedValue == "INVALID_INPUT")
                        {
                            throw new Exception("Entered Email is invalid when text encoded. - ");
                        }
                        validationContext.ObjectInstance.GetType().GetProperty(validationContext.MemberName)?.SetValue(validationContext.ObjectInstance, encodedValue);
                        return ValidationResult.Success;
                    }
                    else
                    {
                        throw new Exception("Entered Email is invalid when regex checked. - ");
                    }
                }
                return ValidationResult.Success;
            }
            catch (Exception ex)
            {
                ExceptionMessagesConcatenation cv = new ExceptionMessagesConcatenation();
                string customMessage = cv.ConcatenateExceptionMessages(ex) + validationContext.ObjectInstance + " - " + validationContext.DisplayName;
                Exception exception = new Exception(customMessage, ex);
                var dtoBaseInModel = validationContext.ObjectInstance as DtoBaseInModel;
                var token = dtoBaseInModel.Token.ToString();
                var portSessionID = dtoBaseInModel.PortSessionID.ToString();
                string requestedParameter = "Caught in Email : " + validationContext.DisplayName + " = " + value + ", Decrypted Value:  " + Email + ", Encoded Value:  " + encodedValue;
                var httpContext = validationContext.GetService(typeof(IHttpContextAccessor)) as IHttpContextAccessor;
                var requestUrl = httpContext?.HttpContext?.Request?.Path.Value;
                string activityLogID = LogService.AddLogForModelValidation(exception, token, portSessionID, validationContext, requestedParameter, requestUrl);
                return new ValidationResult(JsonConvert.SerializeObject(activityLogID));
            }
        }

        private bool IsEmailValid(string email)
        {
            return true;
            //if (Regex.IsMatch(email, @"^[A-Za-z0-9.!#$%&'*+/=?^_`{|}~""\""-]+@[A-Za-z0-9-_]+(?:\.[A-Za-z0-9-]+)+$"))
            //{
            //    return true;
            //}
            //return false;
        }
    }
    [AttributeUsage(AttributeTargets.Property)]
    public class ContactInfoAttribute : ValidationAttribute
    {
        private readonly string? isEncDec;
        private readonly string? strLength;
        public ContactInfoAttribute(string? IsEncDec = null, string? StrLength = null)
        {
            isEncDec = IsEncDec;
            strLength = StrLength;
        }
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            string ContactInfo = "";
            var encodedValue = "";
            try
            {
                if (value != null)
                {
                    ContactInfo = value.ToString();
                    if (isEncDec == "PIIDec")
                    {
                        ContactInfo = EncodeHelper.ToPIIDec(ContactInfo, strLength, validationContext);
                        if (ContactInfo == "INVALID_STR_LENGTH")
                        {
                            throw new Exception("Length of the Contact Info exceeds the maximum limit. - ");
                        }
                    }
                    if (IsContactInfoValid(ContactInfo))
                    {
                        encodedValue = EncodeHelper.ToTextEncoded(ContactInfo);
                        if (encodedValue == "INVALID_INPUT")
                        {
                            throw new Exception("Entered Contact Info is invalid when text encoded. - ");
                        }
                        validationContext.ObjectInstance.GetType().GetProperty(validationContext.MemberName)?.SetValue(validationContext.ObjectInstance, encodedValue);
                        return ValidationResult.Success;
                    }
                    else
                    {
                        throw new Exception("Entered Contact Info is invalid when regex checked. - ");
                    }
                }
                return ValidationResult.Success;
            }
            catch (Exception ex)
            {
                ExceptionMessagesConcatenation cv = new ExceptionMessagesConcatenation();
                string customMessage = cv.ConcatenateExceptionMessages(ex) + validationContext.ObjectInstance + " - " + validationContext.DisplayName;
                Exception exception = new Exception(customMessage, ex);
                var dtoBaseInModel = validationContext.ObjectInstance as DtoBaseInModel;
                var token = dtoBaseInModel.Token.ToString();
                var portSessionID = dtoBaseInModel.PortSessionID.ToString();
                string requestedParameter = "Caught in Contact Info : " + validationContext.DisplayName + " = " + value + ", Decrypted Value:  " + ContactInfo + ", Encoded Value:  " + encodedValue;
                var httpContext = validationContext.GetService(typeof(IHttpContextAccessor)) as IHttpContextAccessor;
                var requestUrl = httpContext?.HttpContext?.Request?.Path.Value;
                string activityLogID = LogService.AddLogForModelValidation(exception, token, portSessionID, validationContext, requestedParameter, requestUrl);
                return new ValidationResult(JsonConvert.SerializeObject(activityLogID));
            }
        }

        private bool IsContactInfoValid(string contactInfo)
        {
            return true;
            //if (Regex.IsMatch(contactInfo, @"^([a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,})|(\d{10})$"))
            //{
            //    return true;
            //}
            //return false;
        }
    }
    [AttributeUsage(AttributeTargets.Property)]
    public class SSNAttribute : ValidationAttribute
    {
        private readonly string? isEncDec;
        private readonly string? strLength;
        public SSNAttribute(string? IsEncDec = null, string? StrLength = null)
        {
            isEncDec = IsEncDec;
            strLength = StrLength;
        }
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            string SSN = "";
            var encodedValue = "";
            try
            {
                if (value != null)
                {
                    SSN = value.ToString();
                    if (isEncDec == "PIIDec")
                    {
                        SSN = EncodeHelper.ToPIIDec(SSN, strLength, validationContext);
                        if (SSN == "INVALID_STR_LENGTH")
                        {
                            throw new Exception("Length of the SSN exceeds the maximum limit. - ");

                        }
                    }

                    if (IsSSNValid(SSN))
                    {
                        encodedValue = EncodeHelper.ToTextEncoded(SSN);
                        if (encodedValue == "INVALID_INPUT")
                        {
                            throw new Exception("Entered SSN is invalid when text encoded. - ");
                        }
                        validationContext.ObjectInstance.GetType().GetProperty(validationContext.MemberName)?.SetValue(validationContext.ObjectInstance, encodedValue);
                        return ValidationResult.Success;
                    }
                    else
                    {
                        throw new Exception("Entered SSN is invalid when regex checked. - ");
                    }
                }
                return ValidationResult.Success;
            }
            catch (Exception ex)
            {
                ExceptionMessagesConcatenation cv = new ExceptionMessagesConcatenation();
                string customMessage = cv.ConcatenateExceptionMessages(ex) + validationContext.ObjectInstance + " - " + validationContext.DisplayName;
                Exception exception = new Exception(customMessage, ex);
                var dtoBaseInModel = validationContext.ObjectInstance as DtoBaseInModel;
                var token = dtoBaseInModel.Token.ToString();
                var portSessionID = dtoBaseInModel.PortSessionID.ToString();
                string requestedParameter = "Caught in SSN : " + validationContext.DisplayName + " = " + value + ", Decrypted Value:  " + SSN + ", Encoded Value:  " + encodedValue;
                var httpContext = validationContext.GetService(typeof(IHttpContextAccessor)) as IHttpContextAccessor;
                var requestUrl = httpContext?.HttpContext?.Request?.Path.Value;
                string activityLogID = LogService.AddLogForModelValidation(exception, token, portSessionID, validationContext, requestedParameter, requestUrl);
                return new ValidationResult(JsonConvert.SerializeObject(activityLogID));
            }
        }

        private bool IsSSNValid(string SSN)
        {
            return true;
            //if (Regex.IsMatch(SSN, @"^\d{3}-\d{2}-\d{4}$") || Regex.IsMatch(SSN, @"^\d{9,9}$"))
            //{
            //    return true;
            //}
            //return false;
        }
    }
    [AttributeUsage(AttributeTargets.Property)]
    public class ZIPAttribute : ValidationAttribute
    {
        private readonly string? isEncDec;
        private readonly string? strLength;
        public ZIPAttribute(string? IsEncDec = null, string? StrLength = null)
        {
            isEncDec = IsEncDec;
            strLength = StrLength;
        }
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            string zipCode = "";
            var encodedValue = "";
            try
            {
                if (value != null)
                {
                    zipCode = value.ToString();
                    if (isEncDec == "PIIDec")
                    {
                        zipCode = EncodeHelper.ToPIIDec(zipCode, strLength, validationContext);
                        if (zipCode == "INVALID_STR_LENGTH")
                        {
                            throw new Exception("Length of the Zip Code exceeds the maximum limit. - ");
                        }
                    }
                    if (IsZIPValid(zipCode))
                    {
                        encodedValue = EncodeHelper.ToTextEncoded(zipCode);
                        if (encodedValue == "INVALID_INPUT")
                        {
                            throw new Exception("Entered Zip Code is invalid when text encoded. - ");
                        }
                        validationContext.ObjectInstance.GetType().GetProperty(validationContext.MemberName)?.SetValue(validationContext.ObjectInstance, encodedValue);
                        return ValidationResult.Success;
                    }
                    else
                    {
                        throw new Exception("Entered Zip Code is invalid when regex checked. - ");
                    }
                }
                return ValidationResult.Success;
            }
            catch (Exception ex)
            {
                ExceptionMessagesConcatenation cv = new ExceptionMessagesConcatenation();
                string customMessage = cv.ConcatenateExceptionMessages(ex) + validationContext.ObjectInstance + " - " + validationContext.DisplayName;
                Exception exception = new Exception(customMessage, ex);
                var dtoBaseInModel = validationContext.ObjectInstance as DtoBaseInModel;
                var token = dtoBaseInModel.Token.ToString();
                var portSessionID = dtoBaseInModel.PortSessionID.ToString();
                string requestedParameter = "Caught in ZIP : " + validationContext.DisplayName + " = " + value + ", Decrypted Value:  " + zipCode + ", Encoded Value:  " + encodedValue;
                var httpContext = validationContext.GetService(typeof(IHttpContextAccessor)) as IHttpContextAccessor;
                var requestUrl = httpContext?.HttpContext?.Request?.Path.Value;
                string activityLogID = LogService.AddLogForModelValidation(exception, token, portSessionID, validationContext, requestedParameter, requestUrl);
                return new ValidationResult(JsonConvert.SerializeObject(activityLogID));
            }
        }
        private bool IsZIPValid(string zip)
        {
            return true;
            //if (Regex.IsMatch(zip, @"^\d{5}$") || Regex.IsMatch(zip, @"^\d{9}$"))
            //{
            //    return true;
            //}
            //return false;
        }
    }
    [AttributeUsage(AttributeTargets.Property)]
    public class FlagAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            try
            {
                if (value != null)
                {
                    string flag = value.ToString();
                    if (flag == "Y" || flag == "N")
                    {
                        return ValidationResult.Success;
                    }
                    else
                    {
                        throw new Exception("Entered flag value is invalid when regex checked. - ");
                    }
                }
                return ValidationResult.Success;
            }
            catch (Exception ex)
            {
                ExceptionMessagesConcatenation cv = new ExceptionMessagesConcatenation();
                string customMessage = cv.ConcatenateExceptionMessages(ex) + validationContext.ObjectInstance + " - " + validationContext.DisplayName;
                Exception exception = new Exception(customMessage, ex);
                var dtoBaseInModel = validationContext.ObjectInstance as DtoBaseInModel;
                var token = dtoBaseInModel.Token.ToString();
                var portSessionID = dtoBaseInModel.PortSessionID.ToString();
                string requestedParameter = "Caught in Flag : " + validationContext.DisplayName + " = " + value;
                var httpContext = validationContext.GetService(typeof(IHttpContextAccessor)) as IHttpContextAccessor;
                var requestUrl = httpContext?.HttpContext?.Request?.Path.Value;
                string activityLogID = LogService.AddLogForModelValidation(exception, token, portSessionID, validationContext, requestedParameter, requestUrl);
                return new ValidationResult(JsonConvert.SerializeObject(activityLogID));
            }
        }
    }
    public class GenderAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            try
            {
                if (value != null)
                {
                    string gender = value.ToString();
                    if (gender.Equals("M", StringComparison.OrdinalIgnoreCase) || gender.Equals("F", StringComparison.OrdinalIgnoreCase))
                    {
                        return ValidationResult.Success;
                    }
                    else
                    {
                        throw new Exception("Entered gender value is invalid when regex checked. - ");
                    }
                }
                return ValidationResult.Success;
            }
            catch (Exception ex)
            {
                ExceptionMessagesConcatenation cv = new ExceptionMessagesConcatenation();
                string customMessage = cv.ConcatenateExceptionMessages(ex) + validationContext.ObjectInstance + " - " + validationContext.DisplayName;
                Exception exception = new Exception(customMessage, ex);
                var dtoBaseInModel = validationContext.ObjectInstance as DtoBaseInModel;
                var token = dtoBaseInModel.Token.ToString();
                var portSessionID = dtoBaseInModel.PortSessionID.ToString();
                string requestedParameter = "Caught in Gender : " + validationContext.DisplayName + " = " + value;
                var httpContext = validationContext.GetService(typeof(IHttpContextAccessor)) as IHttpContextAccessor;
                var requestUrl = httpContext?.HttpContext?.Request?.Path.Value;
                string activityLogID = LogService.AddLogForModelValidation(exception, token, portSessionID, validationContext, requestedParameter, requestUrl);
                return new ValidationResult(JsonConvert.SerializeObject(activityLogID));
            }

        }
    }
    [AttributeUsage(AttributeTargets.Property)]
    public class INPQRangeAttribute : ValidationAttribute
    {
        private readonly int _minValue;
        private readonly int _maxValue;

        public INPQRangeAttribute(int minValue, int maxValue)
        {
            _minValue = minValue;
            _maxValue = maxValue;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            try
            {
                var currentValue = (int)value;

                if (currentValue < _minValue || currentValue > _maxValue)
                    throw new Exception("The number entered is not in the range - ");

                return ValidationResult.Success;
            }
            catch (Exception ex)
            {
                ExceptionMessagesConcatenation cv = new ExceptionMessagesConcatenation();
                string customMessage = cv.ConcatenateExceptionMessages(ex) + validationContext.ObjectInstance + " - " + validationContext.DisplayName;
                Exception exception = new Exception(customMessage, ex);
                var dtoBaseInModel = validationContext.ObjectInstance as DtoBaseInModel;
                var token = dtoBaseInModel.Token.ToString();
                var portSessionID = dtoBaseInModel.PortSessionID.ToString();
                string requestedParameter = "Caught in INPQRange : " + validationContext.DisplayName + " = " + value;
                var httpContext = validationContext.GetService(typeof(IHttpContextAccessor)) as IHttpContextAccessor;
                var requestUrl = httpContext?.HttpContext?.Request?.Path.Value;
                string activityLogID = LogService.AddLogForModelValidation(exception, token, portSessionID, validationContext, requestedParameter, requestUrl);
                return new ValidationResult(JsonConvert.SerializeObject(activityLogID));
            }
        }
    }
    [AttributeUsage(AttributeTargets.Property)]
    public class DateAttribute : ValidationAttribute
    {
        private readonly string? isEncDec;
        private readonly string? strLength;
        public DateAttribute(string? IsEncDec = null, string? StrLength = null)
        {
            isEncDec = IsEncDec;
            strLength = StrLength;
        }
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value != null)
            {
                string Dateval = value.ToString();
                if (isEncDec == "PIIDec")
                {
                    Dateval = EncodeHelper.ToPIIDec(Dateval, null, validationContext);
                    if (Dateval == "Decyrption Failed.")
                    {
                        return new ValidationResult(Dateval);
                    }
                }
                if (DateTime.TryParse(Dateval, out _))
                {
                    var encodedValue = EncodeHelper.ToTextEncoded(Dateval);
                    if (encodedValue == "Invalid Input.")
                    {
                        return new ValidationResult(encodedValue);
                    }
                    validationContext.ObjectInstance.GetType().GetProperty(validationContext.MemberName)?.SetValue(validationContext.ObjectInstance, encodedValue);
                    return ValidationResult.Success;
                }
                else
                {
                    return new ValidationResult("Invalid Date Value.");
                }
            }
            return ValidationResult.Success;
        }
    }
    [AttributeUsage(AttributeTargets.Property)]
    public class PhoneNumAttribute : ValidationAttribute
    {
        private readonly string? isEncDec;
        private readonly string? strLength;
        public PhoneNumAttribute(string? IsEncDec = null, string? StrLength = null)
        {
            isEncDec = IsEncDec;
            strLength = StrLength;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            string phoneNum = "";
            var encodedValue = "";
            try
            {
                if (value != null)
                {
                    phoneNum = value.ToString();
                    if (isEncDec == "PIIDec")
                    {
                        phoneNum = EncodeHelper.ToPIIDec(phoneNum, strLength, validationContext);
                        if (phoneNum == "INVALID_STR_LENGTH")
                        {
                            throw new Exception("Length of the Phone Number exceeds the maximum limit. - ");
                        }
                    }
                    if (IsPhoneNumValid(phoneNum))
                    {
                        encodedValue = EncodeHelper.ToTextEncoded(phoneNum);
                        if (encodedValue == "INVALID_INPUT")
                        {
                            throw new Exception("Entered Phone Number is invalid when text encoded. - ");
                        }
                        validationContext.ObjectInstance.GetType().GetProperty(validationContext.MemberName)?.SetValue(validationContext.ObjectInstance, encodedValue);
                        return ValidationResult.Success;
                    }
                    else
                    {
                        throw new Exception("Entered Phone Number is invalid when regex checked. - ");
                    }
                }
                return ValidationResult.Success;
            }
            catch (Exception ex)
            {
                ExceptionMessagesConcatenation cv = new ExceptionMessagesConcatenation();
                string customMessage = cv.ConcatenateExceptionMessages(ex) + validationContext.ObjectInstance + " - " + validationContext.DisplayName;
                Exception exception = new Exception(customMessage, ex);
                var dtoBaseInModel = validationContext.ObjectInstance as DtoBaseInModel;
                var token = dtoBaseInModel.Token.ToString();
                var portSessionID = dtoBaseInModel.PortSessionID.ToString();
                string requestedParameter = "Caught in Phone number : " + validationContext.DisplayName + " = " + value + ", Decrypted Value:  " + phoneNum + ", Encoded Value:  " + encodedValue;
                var httpContext = validationContext.GetService(typeof(IHttpContextAccessor)) as IHttpContextAccessor;
                var requestUrl = httpContext?.HttpContext?.Request?.Path.Value;
                string activityLogID = LogService.AddLogForModelValidation(exception, token, portSessionID, validationContext, requestedParameter, requestUrl);
                return new ValidationResult(JsonConvert.SerializeObject(activityLogID));
            }
        }
        private bool IsPhoneNumValid(string phoneNum)
        {
            if (Regex.IsMatch(phoneNum, @"^[0-9]{10}$"))
            {
                return true;
            }
            return false;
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
                        throw new Exception("Entered input is invalid when ESign encoded. - ");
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
                var dtoBaseInModel = validationContext.ObjectInstance as DtoBaseInModel;
                var token = dtoBaseInModel.Token.ToString();
                var portSessionID = dtoBaseInModel.PortSessionID.ToString();
                string requestedParameter = "Caught in AntiXssESign : " + validationContext.DisplayName + " = " + value + ", Encoded Value:  " + encodedValue;
                var httpContext = validationContext.GetService(typeof(IHttpContextAccessor)) as IHttpContextAccessor;
                var requestUrl = httpContext?.HttpContext?.Request?.Path.Value;
                string activityLogID = LogService.AddLogForModelValidation(exception, token, portSessionID, validationContext, requestedParameter, requestUrl);
                return new ValidationResult(JsonConvert.SerializeObject(activityLogID));
            }
        }
    }

    [AttributeUsage(AttributeTargets.Property)]
    public class SearchEmpStatusAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            try
            {
                if (value != null)
                {
                    string status = value.ToString();
                    if (status == "ACTIVE" || status == "ALL" || status == "COBRA")
                    {
                        return ValidationResult.Success;
                    }
                    else
                    {
                        throw new Exception("Entered status is invalid");
                    }
                }
                return ValidationResult.Success;
            }
            catch (Exception ex)
            {
                ExceptionMessagesConcatenation cv = new ExceptionMessagesConcatenation();
                string customMessage = cv.ConcatenateExceptionMessages(ex) + validationContext.ObjectInstance + " - " + validationContext.DisplayName;
                Exception exception = new Exception(customMessage, ex);
                var dtoBaseInModel = validationContext.ObjectInstance as DtoBaseInModel;
                var token = dtoBaseInModel.Token.ToString();
                var portSessionID = dtoBaseInModel.PortSessionID.ToString();
                string requestedParameter = "Caught in Status : " + validationContext.DisplayName + " = " + value;
                var httpContext = validationContext.GetService(typeof(IHttpContextAccessor)) as IHttpContextAccessor;
                var requestUrl = httpContext?.HttpContext?.Request?.Path.Value;
                string activityLogID = LogService.AddLogForModelValidation(exception, token, portSessionID, validationContext, requestedParameter, requestUrl);
                return new ValidationResult(JsonConvert.SerializeObject(activityLogID));
            }
        }
    }


    [AttributeUsage(AttributeTargets.Property)]
    public class IDORStrLengthAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var length = 0;
            try
            {
                if (value != null)
                {
                    length = value.ToString().Length;
                    if (length > 32)
                    {
                        throw new Exception("Length of the string exceeds the maximum limit. - ");
                    }
                }
                return ValidationResult.Success;
            }
            catch (Exception ex)
            {
                ExceptionMessagesConcatenation cv = new ExceptionMessagesConcatenation();
                string customMessage = cv.ConcatenateExceptionMessages(ex) + validationContext.ObjectInstance + " - " + validationContext.DisplayName;
                Exception exception = new Exception(customMessage, ex);
                var dtoBaseInModel = validationContext.ObjectInstance as DtoBaseInModel;
                var token = dtoBaseInModel.Token.ToString();
                var portSessionID = dtoBaseInModel.PortSessionID.ToString();
                string requestedParameter = "Caught in IDORStrLength : " + validationContext.DisplayName + " = " + value + ", Length:" + length;
                var httpContext = validationContext.GetService(typeof(IHttpContextAccessor)) as IHttpContextAccessor;
                var requestUrl = httpContext?.HttpContext?.Request?.Path.Value;
                string activityLogID = LogService.AddLogForModelValidation(exception, token, portSessionID, validationContext, requestedParameter, requestUrl);
                return new ValidationResult(JsonConvert.SerializeObject(activityLogID));
            }
        }
    }

    [AttributeUsage(AttributeTargets.Property)]
    public class SQLInjAttribute : ValidationAttribute
    {
        private readonly string? isEncDec;
        private readonly string? strLength;
        public SQLInjAttribute(string? IsEncDec = null, string? StrLength = null)
        {
            isEncDec = IsEncDec;
            strLength = StrLength;
        }
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            string Value = "";
            var encodedValue = "";
            DateTime date;
            try
            {
                if (value != null)
                {
                    Value = value.ToString();
                    var pattern = "^(?:[a-zA-Z0-9']+|[!@#$*()+_.-]+)$";
                    //var pattern = @".*([';]+|(--)+).*";

                    //if (!Regex.IsMatch(Value, @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$"))
                    //{
                    //    throw new Exception("Input contains non allowed special character. - ");
                    //}
                    if (isEncDec == "PIIDec")
                    {
                        Value = EncodeHelper.ToPIIDec(Value, strLength, validationContext);
                        if (Value == "INVALID_STR_LENGTH")
                        {
                            throw new Exception("Length of the string exceeds the maximum limit. - ");
                        }
                    }
                    encodedValue = EncodeHelper.ToTextEncoded(Value);
                    if (encodedValue == "INVALID_INPUT")
                    {
                        throw new Exception("Entered input is invalid when text encoded. - ");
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
                var dtoBaseInModel = validationContext.ObjectInstance as DtoBaseInModel;
                var token = "SQLInjAttribute";//dtoBaseInModel.Token.ToString();
                var portSessionID = "SQLInjAttribute";// dtoBaseInModel.PortSessionID.ToString();
                string requestedParameter = "Caught in SQLInj Attribute : " + validationContext.DisplayName + " = " + value + ", Decrypted Value:  " + Value + ", Encoded Value:  " + encodedValue;
                var httpContext = validationContext.GetService(typeof(IHttpContextAccessor)) as IHttpContextAccessor;
                var requestUrl = httpContext?.HttpContext?.Request?.Path.Value;
                string activityLogID = LogService.AddLogForModelValidation(exception, token, portSessionID, validationContext, requestedParameter, requestUrl);
                return new ValidationResult(JsonConvert.SerializeObject(activityLogID));
            }
        }
    }

    [AttributeUsage(AttributeTargets.Property)]
    public class AdminUserFiledNameAttribute : ValidationAttribute
    {
        private readonly string? isEncDec;
        private readonly string? strLength;
        public AdminUserFiledNameAttribute(string? IsEncDec = null, string? StrLength = null)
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
                    string pattern = "^(email|firstname|grpnum|name|mobile|roles|ssn|username|dob|usertype|rolename)$";
                    if (!Regex.IsMatch(Value, pattern))
                    {
                        throw new Exception("Input contains other fieldname. - ");
                    }
                    else
                    {
                        switch (Value)
                        {
                            case "email":
                                Value = "UPPER(v.email)";
                                break;
                            case "firstname":
                                Value = "v.first_name";
                                break;
                            case "grpnum":
                                Value = "v.grp_num";
                                break;
                            case "name":
                                Value = "v.name";
                                break;
                            case "mobile":
                                Value = "v.mobile";
                                break;
                            case "ssn":
                                Value = "v.fid_ssn";
                                break;
                            case "username":
                                Value = "v.username";
                                break;
                            case "roles":
                                Value = "v.role_name";
                                break;
                            case "usertype":
                                Value = "v.user_type";
                                break;
                            case "dob":
                                Value = "v.birth_date";
                                break;
                            case "rolename":
                                Value = "v.role_name";
                                break;
                            default:
                                throw new Exception("Unsupported filed name value: " + Value);
                        }

                    }
                    if (isEncDec == "PIIDec")
                    {
                        Value = EncodeHelper.ToPIIDec(Value, strLength, validationContext);
                        if (Value == "INVALID_STR_LENGTH")
                        {
                            throw new Exception("Length of the string exceeds the maximum limit. - ");
                        }
                    }
                    encodedValue = EncodeHelper.ToTextEncoded(Value);
                    if (encodedValue == "INVALID_INPUT")
                    {
                        throw new Exception("Entered input is invalid when text encoded. - ");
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
                var dtoBaseInModel = validationContext.ObjectInstance as DtoBaseInModel;
                var token = "AdminUserFiledNameAttribute";//dtoBaseInModel.Token.ToString();
                var portSessionID = "AdminUserFiledNameAttribute";// dtoBaseInModel.PortSessionID.ToString();
                string requestedParameter = "Caught in AdminUserFiledName Attribute : " + validationContext.DisplayName + " = " + value + ", Decrypted Value:  " + Value + ", Encoded Value:  " + encodedValue;
                var httpContext = validationContext.GetService(typeof(IHttpContextAccessor)) as IHttpContextAccessor;
                var requestUrl = httpContext?.HttpContext?.Request?.Path.Value;
                string activityLogID = LogService.AddLogForModelValidation(exception, token, portSessionID, validationContext, requestedParameter, requestUrl);
                return new ValidationResult(JsonConvert.SerializeObject(activityLogID));
            }
        }
    }

    [AttributeUsage(AttributeTargets.Property)]
    public class FilterOperatorAttribute : ValidationAttribute
    {
        private readonly string? isEncDec;
        private readonly string? strLength;
        public FilterOperatorAttribute(string? IsEncDec = null, string? StrLength = null)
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
                    string pattern = "^(eq|neq|isnull|isnotnull|lt|lte|gt|gte|startswith|doesnotstartwith|contains|doesnotcontain|isempty|isnotempty|endswith|isnullorempty)$";
                    if (!Regex.IsMatch(Value, pattern))
                    {
                        throw new Exception("Input contains other operator keywords. - ");
                    }
                    if (isEncDec == "PIIDec")
                    {
                        Value = EncodeHelper.ToPIIDec(Value, strLength, validationContext);
                        if (Value == "INVALID_STR_LENGTH")
                        {
                            throw new Exception("Length of the string exceeds the maximum limit. - ");
                        }
                    }
                    encodedValue = EncodeHelper.ToTextEncoded(Value);
                    if (encodedValue == "INVALID_INPUT")
                    {
                        throw new Exception("Entered input is invalid when text encoded. - ");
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
                var dtoBaseInModel = validationContext.ObjectInstance as DtoBaseInModel;
                var token = "FilterOperatorAttribute";//dtoBaseInModel.Token.ToString();
                var portSessionID = "FilterOperatorAttribute";// dtoBaseInModel.PortSessionID.ToString();
                string requestedParameter = "Caught in FilterOperator Attribute : " + validationContext.DisplayName + " = " + value + ", Decrypted Value:  " + Value + ", Encoded Value:  " + encodedValue;
                var httpContext = validationContext.GetService(typeof(IHttpContextAccessor)) as IHttpContextAccessor;
                var requestUrl = httpContext?.HttpContext?.Request?.Path.Value;
                string activityLogID = LogService.AddLogForModelValidation(exception, token, portSessionID, validationContext, requestedParameter, requestUrl);
                return new ValidationResult(JsonConvert.SerializeObject(activityLogID));
            }
        }
    }
}





