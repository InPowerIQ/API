/*------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    Who                        When                             What 
------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Nishanthi D                   07-Feb-2025            		   Initial
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/

using API_NExTTPic.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Oracle.ManagedDataAccess.Client;
using System.Text;
using AspNetCoreRateLimit;
using DAL_NExTTPic.Helpers;



var builder = WebApplication.CreateBuilder(args);
ConfigurationManager configuration = builder.Configuration;

var env = configuration["Env"];
BusinessConstants.ErrorFolderName = configuration["Env"];
// Add services to the container.

builder.Services.AddMemoryCache();
builder.Services.Configure<IpRateLimitOptions>(configuration.GetSection("IpRateLimiting"));
builder.Services.Configure<IpRateLimitPolicies>(configuration.GetSection("IpRateLimitPolicies"));
builder.Services.AddInMemoryRateLimiting();
builder.Services.AddSingleton<IIpPolicyStore, MemoryCacheIpPolicyStore>();
builder.Services.AddSingleton<IRateLimitCounterStore, MemoryCacheRateLimitCounterStore>();
builder.Services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();


builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();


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
        Title = "API_NExTTPic",
        Version = "v1"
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

