/*------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Nishanthi D                         07-Feb-2025                       Initial

Usman S                             15-Apr-2025                       Implement Appsettings Encryption.
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using API_KONGiQ.JWT;
using API_KONGiQ.Services;
using BAL_KONGiQ.Services;
using DAL_KONGiQ.OracleConnectionServices;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Oracle.ManagedDataAccess.Client;
using System.Text;
using AspNetCoreRateLimit;
using DAL_KONGiQ.Services;
using DAL_KONGiQ.Helpers;
using DAL_KONGiQ.AES_Services;

var builder = WebApplication.CreateBuilder(args);
ConfigurationManager configuration = builder.Configuration;
var env = configuration["Env"];
BusinessConstants.ErrorFolderName = configuration["Env"];
var keyy = Environment.GetEnvironmentVariable(env); // to create key
AESEncrypt iqAES = new AESEncrypt(keyy + "|" + Convert.ToBase64String(new byte[16]), "Program.cs");
String decValue = string.Empty;

decValue = iqAES.DecFromBase64(configuration["JWT:Key"]);
Environment.SetEnvironmentVariable("JWT:Key", decValue, EnvironmentVariableTarget.Process);

decValue = iqAES.DecFromBase64(configuration["TFADeviceTrustTokenEncryptKey"]);
Environment.SetEnvironmentVariable("TFADeviceTrustTokenEncryptKey", decValue, EnvironmentVariableTarget.Process);

decValue = iqAES.DecFromBase64(configuration["PWDPvtKey"]);
Environment.SetEnvironmentVariable("PWDPvtKey", decValue, EnvironmentVariableTarget.Process);

decValue = iqAES.DecFromBase64(configuration["PIIEncPvtKey"]);
Environment.SetEnvironmentVariable("PIIEncPvtKey", decValue, EnvironmentVariableTarget.Process);

decValue = iqAES.DecFromBase64(configuration["PIIEncLoginCredKey"]);
Environment.SetEnvironmentVariable("PIIEncLoginCredKey", decValue, EnvironmentVariableTarget.Process);

// Add services to the container.
OracleDB.OracleConnection = iqAES.DecFromBase64(builder.Configuration.GetConnectionString("ADSConn"));
OracleConfiguration.OracleDataSources.Add(iqAES.DecFromBase64(configuration["OracleDataSource:TNSName"]), iqAES.DecFromBase64(configuration["OracleDataSource:TNSDescriptor"]));
OracleConfiguration.BindByName = false; //Used for stored procedure 

builder.Services.AddMemoryCache();
builder.Services.Configure<IpRateLimitOptions>(configuration.GetSection("IpRateLimiting"));
builder.Services.Configure<IpRateLimitPolicies>(configuration.GetSection("IpRateLimitPolicies"));
builder.Services.AddInMemoryRateLimiting();
builder.Services.AddSingleton<IIpPolicyStore, MemoryCacheIpPolicyStore>();
builder.Services.AddSingleton<IRateLimitCounterStore, MemoryCacheRateLimitCounterStore>();
builder.Services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();
builder.Services.AddSingleton<IReportsBAL, ReportsBAL>();

builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
builder.Services.AddTransient<IJWTRepository, JWTRepository>();
builder.Services.AddSingleton<IPIIAPIKeyGenBAL, PIIAPIKeyGenBAL>();
builder.Services.AddSingleton<ITFABAL, TFABAL>();
builder.Services.AddSingleton<ILoginCredentialBAL, LoginCredentialBAL>();
builder.Services.AddSingleton<ICommonMobileAppBAL, CommonMobileAppBAL>();
builder.Services.AddSingleton<ICustomFormsBAL, CustomFormsBAL>();
builder.Services.AddSingleton<IAttachmentBAL, AttachmentBAL>();
builder.Services.AddSingleton<INotificationsBAL, NotificationsBAL>();
builder.Services.AddSingleton<ICommonAppBAL, CommonAppBAL>();
builder.Services.AddSingleton<IStrengthScheduleBAL, StrengthScheduleBAL>();
builder.Services.AddSingleton<ICalendarBAL, CalendarBAL>();
builder.Services.AddSingleton<IWellnessSurveyBAL, WellnessSurveyBAL>();
builder.Services.AddSingleton<IEmergencyContactsBAL, EmergencyContactsBAL>();
builder.Services.AddSingleton<IInsuranceCardsBAL, InsuranceCardsBAL>();
builder.Services.AddSingleton<IStudentParentInfoBAL, StudentParentInfoBAL>();
builder.Services.AddSingleton<IPerformanceBAL, PerformanceBAL>();


builder.Services.AddAuthentication(x =>
{
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(o =>
{
    var key = Encoding.UTF8.GetBytes(Environment.GetEnvironmentVariable("JWT:Key"));
    o.SaveToken = true;
    o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = configuration["JWT:Issuer"],
        AudienceValidator = AudienceCheck,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ClockSkew = TimeSpan.Zero
    };

    o.Events = new JwtBearerEvents
    {
        OnAuthenticationFailed = context => {
            if (context.Exception.GetType() == typeof(SecurityTokenExpiredException))
            {
                context.Response.Headers.Add("IS-TOKEN-EXPIRED", "true");
            }
            return Task.CompletedTask;
        }
    };
});

bool AudienceCheck(IEnumerable<string> audiences, SecurityToken securityToken, TokenValidationParameters validationParameters)
{
    var context = builder.Services.BuildServiceProvider().GetService<IHttpContextAccessor>();
    string? deviceType = context?.HttpContext?.Request.Headers["DeviceType"].FirstOrDefault();
    var audience = "";
    if (string.Equals(deviceType, "ANDROID"))
    {
        audience = configuration["JWT:AudienceForAndroid"];
    }
    else if (string.Equals(deviceType, "APPLE"))
    {
        audience = configuration["JWT:AudienceForApple"];
    }
    return audiences.Any(x => x.Equals(audience));
}


builder.Services.AddControllers(options =>
{
    options.Filters.Add(new PromonAppAttestationValidator(configuration["Url"]));
    options.Filters.Add<ValidateModelAttribute>(); // Use type-based registration for DI
});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "API_KONGiQ",
        Version = "v1"
    });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "JWT Authorization header using the Bearer scheme. \r\n\r\n Enter 'Bearer' [space] and then your token in the text input below.\r\n\r\nExample: \"Bearer 1safsfsdfdfd\"",
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement {
        {
            new OpenApiSecurityScheme {
                Reference = new OpenApiReference {
                    Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

builder.Services.AddCors();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.UseIpRateLimiting();
app.Run();

