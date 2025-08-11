
using IARMA.Application.Common.Interfaces;
using IARMA.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;

namespace IARMA.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<IImageService, ImageService>();
        return services;
    }
}
