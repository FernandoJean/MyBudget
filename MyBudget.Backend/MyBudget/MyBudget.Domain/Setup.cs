using Microsoft.Extensions.DependencyInjection;
using MyBudget.Domain.Interfaces.Services;
using MyBudget.Domain.Services;

namespace MyBudget.Domain
{
    public static class Setup
    {
        public static IServiceCollection AddDomainServices(this IServiceCollection services)
        {
            services.AddScoped<ICacheService, CacheService>();

            return services;
        }
    }
}
