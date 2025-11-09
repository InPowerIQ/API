/*--------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                            What
----------------------------------------------------------------------------------------------------------------------------------------------------------
Nishanthi D                           18-Feb-2025                       Initial
--------------------------------------------------------------------------------------------------------------------------------------------------------*/

using System.Net;
using System.Net.Sockets;

namespace API_KONGiQADMIN.Services
{
    public class GetClientIP
    {
        private IHttpContextAccessor _httpContextAccessor { get; set; }

        public GetClientIP(IHttpContextAccessor httpContextAccessor)
        {
            this._httpContextAccessor = httpContextAccessor;
        }
        public string GetClientIpAddress()
        {
            try
            {
                string ipAddress;
                ipAddress = _httpContextAccessor.HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();

                if (ipAddress == "" || ipAddress == null)
                {
                    ipAddress = _httpContextAccessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    if (ipAddress == "" || ipAddress == null)
                    {
                        ipAddress = _httpContextAccessor.HttpContext.Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    }
                }

                if (ipAddress == "::1")
                {
                    ipAddress = Dns.GetHostEntry(Dns.GetHostName()).AddressList
                        .First(a => a.AddressFamily == AddressFamily.InterNetwork).ToString();
                }
                return ipAddress;
            }
            catch (Exception ex)
            {
                return _httpContextAccessor.HttpContext.Response.HttpContext.Connection.RemoteIpAddress.ToString();
            }
        }
    }
}
