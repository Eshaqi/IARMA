
using IARMA.Application.Common.Interfaces;
using IARMA.Infrastructure.Authentication;
using IARMA.Infrastructure.Mapping;
using IARMA.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Net;
using System.Text;
using System.Text.Json;

namespace IARMA.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        //Bind JWT Settings
        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));

        //Register JWT Token Generator
        services.AddScoped<IJWTTokenGenerator, JwtTokenGenerator>();

        //// Add Authentication
        //services.AddAuthentication(options =>
        //{
        //    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        //    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        //})
        //    .AddJwtBearer(options =>
        //    {
        //        var jwtConfig = configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>();

        //        options.TokenValidationParameters = new TokenValidationParameters
        //        {
        //            ValidateIssuer = true,
        //            ValidateAudience = true,
        //            ValidateLifetime = true,
        //            ValidateIssuerSigningKey = true,
        //            ValidIssuer = jwtConfig?.Issuer,
        //            ValidAudience = jwtConfig?.Audience,
        //            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtConfig!.Secret)),
        //            ClockSkew = TimeSpan.Zero
        //        };
        //        options.MapInboundClaims = false;

        //        // ----- Add this Event block
        //        options.Events = new JwtBearerEvents
        //        {
        //            OnChallenge = async context =>
        //            {
        //                // This is invoked for 401 unauthorized response
        //                context.HandleResponse();
        //                context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
        //                context.Response.ContentType = "application/json";
        //                var errorDetails = new UnauthorizedAccessException("Authentication is required, a valid token is missing or invalid");
        //                await context.Response.WriteAsync(JsonSerializer.Serialize(errorDetails));
        //            },
        //            OnForbidden = async context =>
        //            {
        //                // This is invoked for 403 Forbidden response (when authenticated bit not authorized)
        //                context.Response.StatusCode = (int)HttpStatusCode.Forbidden;
        //                context.Response.ContentType = "application/json";
        //                var errorDetails = new UnauthorizedAccessException("Authentication is required, a valid access token is missing or invalid");
        //                await context.Response.WriteAsync(JsonSerializer.Serialize(errorDetails));
        //            }

        //        };
        //        // ---- End of event block
        //    });


        services.AddScoped<IIdentityService, IdentityService>();
        services.AddScoped<IAdminUserService, AdminUserService>();
        services.AddScoped<IHelperService, HelperService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IRolesService, RolesService>();
        services.AddScoped<IImageService, ImageService>();

        services.AddAutoMapper(cfg =>
        {
            cfg.AddProfile<UserProfile>();
            cfg.AddProfile<AdminUserProfile>();
        });

        return services;
    }
}
