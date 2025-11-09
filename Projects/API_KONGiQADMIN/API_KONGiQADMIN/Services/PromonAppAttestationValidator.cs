//Created By Bharatisenthil Kumar.C on Feb - 27 - 2024

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace API_KONGiQADMIN.Services
{
    public class PromonAppAttestationValidator : ActionFilterAttribute
    {
        private readonly string url;
        public PromonAppAttestationValidator(String Url)
        {
            url = Url;
        }
        public string OurUrl
        {
            get
            {
                return url;
            }
        }
        
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            try
            {
                var controller = context.RouteData.Values["controller"].ToString();
                var method = context.RouteData.Values["action"].ToString();
                if (method != "GetToken")
                {
                    string token = context.HttpContext.Request.Headers["challengeToken"].FirstOrDefault();
                    string? apsEnvi = context.HttpContext.Request.Headers["APSEnvi"].FirstOrDefault();
                    if (!string.IsNullOrEmpty(apsEnvi)&& apsEnvi.ToLowerInvariant() == "release")
                    {
                        HttpClient client = new HttpClient();
                        client.BaseAddress = new Uri(OurUrl);

                        client.DefaultRequestHeaders.Add("responseToken", token);

                        var msg = client.GetStringAsync("verify-token").Result;
                        var res = bool.Parse(msg);
                        
                        if (!res)
                        {
                            context.Result = new ForbidResult();
                        }
                    }
                }
            }
            catch
            {
                context.Result = new NotFoundObjectResult("Unable to Validate Promon Token");
            }
            base.OnActionExecuting(context);
        }

    }
}
