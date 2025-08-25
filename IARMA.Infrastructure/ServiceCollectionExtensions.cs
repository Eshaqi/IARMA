using IARMA.Application.Common.Interfaces;
using IARMA.Infrastructure.Authentication;
using IARMA.Infrastructure.Mapping;
using IARMA.Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace IARMA.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        //Bind JWT Settings
        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));

        //Register JWT Token Generator
        services.AddScoped<IJWTTokenGenerator, JwtTokenGenerator>();

        services.AddScoped<IIdentityService, IdentityService>();
        services.AddScoped<IAdminUserService, AdminUserService>();
        services.AddScoped<IHelperService, HelperService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IRolesService, RolesService>();
        services.AddScoped<IImageService, ImageService>();
        services.AddHttpContextAccessor();
        services.AddScoped<IHttpRequestContext, HttpRequestContext>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();

        services.AddAutoMapper(cfg =>
        {
            cfg.AddProfile<UserProfile>();
            cfg.AddProfile<AdminUserProfile>();
            cfg.AddProfile<RoleProfile>();
            cfg.AddProfile<UserRolesMappingProfile>();
        });

        return services;
    }
}
