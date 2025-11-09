/*------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Nishanthi D                         18-Feb-2025                       Initial

Usman S                             29-Apr-2025                       Implement Appsettings Encryption.
------------------------------------------------------------------------------------------------------------------------------------------------------*/

using System.Security.Claims;

namespace API_KONGiQADMIN.JWT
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
