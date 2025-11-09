/*------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Nishanthi D                         18-Feb-2025                       Initial

Usman S                             29-Apr-2025                       Implement Appsettings Encryption.
------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_KONGiQADMIN.AES_Services;
using DAL_KONGiQADMIN.Helpers;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace API_KONGiQADMIN.JWT
{
    public class JWTRepository : IJWTRepository
    {
        private IHttpContextAccessor _httpContextAccessor { get; set; }
        private readonly IConfiguration _configuration;
        public JWTRepository(IConfiguration configuration,
            IHttpContextAccessor httpContextAccessor)
        {
            this._configuration = configuration;
            this._httpContextAccessor = httpContextAccessor;
        }

        public string GenerateToken(string? portSessionID, string encryptKey)
        {
            try
            {
                string? deviceType = _httpContextAccessor?.HttpContext?.Request.Headers["DeviceType"].FirstOrDefault();
                string? sessionID = _httpContextAccessor?.HttpContext?.Request.Headers["DeviceToken"].FirstOrDefault();
                string? userAgent = _httpContextAccessor?.HttpContext?.Request.Headers["User-Agent"].FirstOrDefault();
                string? deviceToken = _httpContextAccessor?.HttpContext?.Request.Headers["DeviceToken"].FirstOrDefault();
                string encryptedBrowserDetails = "";
                string encryptedDeviceToken = "";
                string encryptedSessionID = "";
                using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, "Token"))
                {
                    encryptedBrowserDetails = aesEncrypt.ToEnc(userAgent.ToString());
                    encryptedDeviceToken = aesEncrypt.ToEnc(deviceToken.ToString());
                    encryptedSessionID = aesEncrypt.ToEnc(sessionID.ToString());
                }
                // Else we generate JSON Web Token
                var tokenHandler = new JwtSecurityTokenHandler();
                var tokenKey = Encoding.UTF8.GetBytes(Environment.GetEnvironmentVariable("JWT:key"));
                var audience = "";
                if (string.Equals(deviceType, "ANDROID"))
                {
                    audience = _configuration["JWT:AudienceForAndroid"];
                }
                else if (string.Equals(deviceType, "APPLE"))
                {
                    audience = _configuration["JWT:AudienceForApple"];
                }

                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new Claim[]
                    {
                      new Claim("Info1",portSessionID),
                      new Claim("Info2",encryptedBrowserDetails),
                      new Claim("Info3",encryptedDeviceToken),
                      new Claim("Info4",encryptedSessionID),
                    }),
                    Audience = audience,
                    Issuer = _configuration["JWT:Issuer"],
                    Expires = DateTime.UtcNow.AddMinutes(Convert.ToInt64(_configuration["TokenExpiryMinutes"])),
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(tokenKey), SecurityAlgorithms.HmacSha256Signature)
                };
                var token = tokenHandler.CreateToken(tokenDescriptor);
                return tokenHandler.WriteToken(token);
            }
            catch (Exception ex)
            {
                LogService.AddLogForLogin(ex, portSessionID);
                return null;
            }
        }

        public ClaimsPrincipal GetPrincipalFromExpiredToken(string token, string portSessionID)
        {
            try
            {
                string? deviceType = _httpContextAccessor?.HttpContext?.Request.Headers["DeviceType"].FirstOrDefault();
                var key = Encoding.UTF8.GetBytes(Environment.GetEnvironmentVariable("JWT:key"));

                var audience = "";
                if (string.Equals(deviceType, "ANDROID"))
                {
                    audience = _configuration["JWT:AudienceForAndroid"];
                }
                else if (string.Equals(deviceType, "APPLE"))
                {
                    audience = _configuration["JWT:AudienceForApple"];
                }

                var tokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = false,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = _configuration["JWT:Issuer"],
                    ValidAudience = audience,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ClockSkew = TimeSpan.Zero
                };

                var tokenHandler = new JwtSecurityTokenHandler();

                var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken securityToken);

                JwtSecurityToken jwtSecurityToken = securityToken as JwtSecurityToken;
                if (jwtSecurityToken == null || !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
                {
                    throw new SecurityTokenException("Invalid token");
                }
                return principal;
            }
            catch (Exception ex)
            {
                LogService.AddLogForLogin(ex, portSessionID);
                return null;
            }
        }

        //Verify the Token is Valid
        public bool VerifyValidToken(string token)
        {
            try
            {
                string? deviceType = _httpContextAccessor?.HttpContext?.Request.Headers["DeviceType"].FirstOrDefault();
                var key = Encoding.UTF8.GetBytes(Environment.GetEnvironmentVariable("JWT:key"));
                var audience = "";
                if (string.Equals(deviceType, "ANDROID"))
                {
                    audience = _configuration["JWT:AudienceForAndroid"];
                }
                else if (string.Equals(deviceType, "APPLE"))
                {
                    audience = _configuration["JWT:AudienceForApple"];
                }

                var tokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = false,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = _configuration["JWT:Issuer"],
                    ValidAudience = audience,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ClockSkew = TimeSpan.Zero
                };

                var tokenHandler = new JwtSecurityTokenHandler();

                var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken securityToken);

                JwtSecurityToken jwtSecurityToken = securityToken as JwtSecurityToken;
                if (jwtSecurityToken == null || !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
                {
                    throw new SecurityTokenException("Invalid token");
                }

                if (jwtSecurityToken.ValidTo > DateTime.UtcNow)
                {
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        //Verify the Token is expired and it expied within 15mins
        public bool VerifyExpiredToken(string token)
        {
            try
            {
                string? deviceType = _httpContextAccessor?.HttpContext?.Request.Headers["DeviceType"].FirstOrDefault();
                var key = Encoding.UTF8.GetBytes(Environment.GetEnvironmentVariable("JWT:key"));
                var audience = "";
                if (string.Equals(deviceType, "ANDROID"))
                {
                    audience = _configuration["JWT:AudienceForAndroid"];
                }
                else if (string.Equals(deviceType, "APPLE"))
                {
                    audience = _configuration["JWT:AudienceForApple"];
                }

                var tokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = false,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = _configuration["JWT:Issuer"],
                    ValidAudience = audience,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ClockSkew = TimeSpan.Zero
                };

                var tokenHandler = new JwtSecurityTokenHandler();

                var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken securityToken);

                JwtSecurityToken jwtSecurityToken = securityToken as JwtSecurityToken;
                if (jwtSecurityToken == null || !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
                {
                    throw new SecurityTokenException("Invalid token");
                }

                if (jwtSecurityToken.ValidTo < DateTime.UtcNow)
                {
                    if (jwtSecurityToken.ValidTo.AddMinutes(Convert.ToInt64(_configuration["TokenExpiryValidUpto"])) < DateTime.UtcNow)
                    {
                        return false;
                    }
                    else
                    {
                        return true;
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public string GenerateTFADeviceTrustToken(string? conInfoID, string token)
        {
            try
            {
                string? deviceType = _httpContextAccessor?.HttpContext?.Request.Headers["DeviceType"].FirstOrDefault();
                string encryptedConInfoID = "";
                string encryptKey = Environment.GetEnvironmentVariable("TFADeviceTrustTokenEncryptKey");
                using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, token))
                {
                    encryptedConInfoID = aesEncrypt.ToEnc(conInfoID);
                }

                var tokenHandler = new JwtSecurityTokenHandler();
                var tokenKey = Encoding.UTF8.GetBytes(Environment.GetEnvironmentVariable("JWT:key"));
                var audience = "";
                if (string.Equals(deviceType, "ANDROID"))
                {
                    audience = _configuration["JWT:AudienceForAndroid"];
                }
                else if (string.Equals(deviceType, "APPLE"))
                {
                    audience = _configuration["JWT:AudienceForApple"];
                }

                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new Claim[]
                    {
                      new Claim("Info1",encryptedConInfoID)
                    }),
                    Audience = audience,
                    Issuer = _configuration["JWT:Issuer"],
                    Expires = DateTime.UtcNow.AddMonths(Convert.ToInt32(_configuration["TFADeviceTrustTokenExpiryMonths"])),
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(tokenKey), SecurityAlgorithms.HmacSha256Signature)
                };
                var trustToken = tokenHandler.CreateToken(tokenDescriptor);
                return tokenHandler.WriteToken(trustToken);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public string GetTFATrustId(String CookieTokenValue, string token, ref string conInfoID)
        {
            try
            {
                string? deviceType = _httpContextAccessor?.HttpContext?.Request.Headers["DeviceType"].FirstOrDefault();
                var key = Encoding.UTF8.GetBytes(Environment.GetEnvironmentVariable("JWT:key"));
                var audience = "";
                if (string.Equals(deviceType, "ANDROID"))
                {
                    audience = _configuration["JWT:AudienceForAndroid"];
                }
                else if (string.Equals(deviceType, "APPLE"))
                {
                    audience = _configuration["JWT:AudienceForApple"];
                }

                var tokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = _configuration["JWT:Issuer"],
                    ValidAudience = audience,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ClockSkew = TimeSpan.Zero
                };

                var tokenHandler = new JwtSecurityTokenHandler();
                var principal = tokenHandler.ValidateToken(CookieTokenValue, tokenValidationParameters, out SecurityToken securityToken);

                JwtSecurityToken jwtSecurityToken = securityToken as JwtSecurityToken;
                if (jwtSecurityToken == null || !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
                {
                    throw new SecurityTokenException("Invalid token");
                }

                if (jwtSecurityToken.ValidTo < DateTime.UtcNow)
                {
                    return "COOKIE-EXPIRED";
                }
                else
                {
                    var cliamList = principal.Claims.ToList();

                    if (cliamList.Count == 0)
                        return "COOKIE-INVALID";
                    else
                    {
                        string info1 = cliamList.FirstOrDefault(x => x.Type == "Info1").Value;
                        string encryptKey = Environment.GetEnvironmentVariable("TFADeviceTrustTokenEncryptKey");
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, token))
                        {
                            conInfoID = aesEncrypt.ToDec(info1);
                        }
                        return "SUCCESS";
                    }
                }
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, token);
                return ex.Message;
            }
        }

    }
}
