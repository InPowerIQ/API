/*------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Nishanthi D                         07-Feb-2025                       Initial

Usman S                             15-Apr-2025                       Implement Appsettings Encryption.
------------------------------------------------------------------------------------------------------------------------------------------------------*/

using System.Security.Claims;

namespace API_KONGiQ.JWT
{
    public interface IJWTRepository
    {
        string GenerateToken(string? portSessionID, string encryptKey);
        ClaimsPrincipal GetPrincipalFromExpiredToken(string token, string portSessionID);
        bool VerifyValidToken(string token);
        bool VerifyExpiredToken(string token);
        string GenerateTFADeviceTrustToken(string? conInfoID, string token);
        string GetTFATrustId(String CookieTokenValue, string token, ref string conInfoID);
    }
}
