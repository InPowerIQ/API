/*------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Nishanthi D                         07-Feb-2025                       Initial
------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_NExTTPic.Helpers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Dynamic;

namespace API_NExTTPic.Services
{
    public class ValidateModelAttribute : ActionFilterAttribute
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ValidateModelAttribute(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            context.HttpContext.Response.Headers["Cache-Control"] = "no-store";
            var uniqueReqID = context.HttpContext.Request.Headers["UniqueReqID"].FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(uniqueReqID))
            {
                var controller = context.RouteData.Values["controller"].ToString();
                var method = context.RouteData.Values["action"].ToString();
                var dictionary = context.ActionArguments;
                string request = "";
                foreach (var key in dictionary.Keys)
                {
                    var dictionaryKey = dictionary[key];
                    var dictionaryJsonObject = JsonConvert.SerializeObject(dictionaryKey);
                    context.HttpContext.Items[uniqueReqID] = dictionaryJsonObject;
                }
            }
        }
        public override void OnActionExecuted(ActionExecutedContext context)
        {
            var uniqueReqID = context.HttpContext.Request.Headers["UniqueReqID"].FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(uniqueReqID))
            {
                if (!context.ModelState.IsValid)
                {
                    context.Result = new BadRequestObjectResult(context.ModelState);
                }
                base.OnActionExecuted(context);
                var controller = context.RouteData.Values["controller"].ToString();
                var method = context.RouteData.Values["action"].ToString();
                long statusCode = Convert.ToInt64((context.Result as IStatusCodeActionResult)?.StatusCode);
                string urlPath = "/api/" + controller + "/" + method;
                var dictionary = context.HttpContext.Items[uniqueReqID];
                dynamic reqParam = new ExpandoObject();
                string requests = String.Empty;
                if (method != "GetToken" && method != "GetSystemAvailabilityMessage")
                {
                    reqParam = JsonConvert.DeserializeObject<dynamic>(dictionary.ToString());
                    requests = reqParam.ToString();
                }

                context.HttpContext.Items.Remove(uniqueReqID);
                var result = context.Result as ObjectResult;
                if (result != null)
                {
                    var errorMessage = result.Value.ToString();
                    GetClientIP getClientIP = new GetClientIP(_httpContextAccessor);
                    string? ipAddress = getClientIP.GetClientIpAddress();
                    string? userAgent = context?.HttpContext?.Request.Headers["User-Agent"].FirstOrDefault();
                    string? referer = context?.HttpContext?.Request.Headers["Referer"].FirstOrDefault();
                    string? appName = context?.HttpContext?.Request.Headers["SourceAppName"].FirstOrDefault();
                    string? versionNumber = context?.HttpContext?.Request.Headers["AppVersion"].FirstOrDefault();
                    string? deviceName = context?.HttpContext?.Request.Headers["DeviceName"].FirstOrDefault();
                    string? deviceModel = context?.HttpContext?.Request.Headers["DeviceModel"].FirstOrDefault();
                    string? deviceType = context?.HttpContext?.Request.Headers["DeviceType"].FirstOrDefault();
                    string? deviceOS = context?.HttpContext?.Request.Headers["DeviceOS"].FirstOrDefault();

                    string controllerName = urlPath.Split('/')[2] + "Controller";
                    string methodName = urlPath.Split('/')[3];
                    if (method == "SaveImages")
                    {
                        ErrorLogHandler.ApplicationLog(requests, controllerName, methodName, errorMessage
                     , ipAddress, userAgent, referer, appName, versionNumber, deviceName, deviceModel, deviceType, deviceOS);
                        if (statusCode == 406)
                        {
                            if (errorMessage.Split('|')[0] == "FAILEDSIGN")
                            {
                                context.Result = new ObjectResult("The uploaded file format sign is invalid.  Please try again.")
                                {
                                    StatusCode = 406
                                };
                            }
                            else
                            {
                                context.Result = new ObjectResult(errorMessage.Split('|')[1])
                                {
                                    StatusCode = 406
                                };
                            }
                        }
                    }
                    else
                    {
                        if (statusCode != 200)
                        {
                            ErrorLogHandler.ApplicationLog(requests, controllerName, methodName, errorMessage
                                                 , ipAddress, userAgent, referer, appName, versionNumber, deviceName, deviceModel, deviceType, deviceOS);
                        }
                    }

                    if (statusCode == 500)
                    {
                        context.Result = new ObjectResult("Internal Server Error")
                        {
                            StatusCode = 500
                        };
                    }
                }
            }
            else
            {

                context.Result = new UnauthorizedResult();
            }

        }
    }
}
