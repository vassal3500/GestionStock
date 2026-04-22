using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using DAL.Injections;

namespace DAL
{
    public static class ServiceExtensions
    {
        public static IServiceCollection AddService(
            this IServiceCollection services, 
            IConfiguration configuration)
        {
            services.AddRepositories(configuration);
            return services;
        }
    }
}
