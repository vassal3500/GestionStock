using Microsoft.Extensions.DependencyInjection;
using Service.IService;
using Service.Service;
using Service.Common.Mappings;

namespace Service.Common
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // AutoMapper
            services.AddAutoMapper(typeof(MappingProfile));

            // Services
            services.AddScoped<IArticleService, ArticleService>();
            services.AddScoped<ICategorieService, CategorieService>();
            services.AddScoped<IMouvementStockService, MouvementStockService>();
            services.AddScoped<IAuthService, AuthService>();

            return services;
        }
    }
}
