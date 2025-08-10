
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace IARMA.Persistence
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
        {
            return services;
        }
    }
}
