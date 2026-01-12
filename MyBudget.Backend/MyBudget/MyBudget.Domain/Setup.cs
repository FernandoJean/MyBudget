using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using MyBudget.Domain.Interfaces.Services;
using MyBudget.Domain.Services;

namespace MyBudget.Domain
{
    public static class Setup
    {
        public static IServiceCollection AddDomainServices(this IServiceCollection services)
        {
            services.TryAddScoped<ICacheService, CacheService>();

            return services;
        }
    }
}