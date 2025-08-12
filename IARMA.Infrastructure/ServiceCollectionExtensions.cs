
using IARMA.Application.Common.Interfaces;
using IARMA.Infrastructure.Authentication;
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

        services.AddScoped<IImageService, ImageService>();
        return services;
    }
}
