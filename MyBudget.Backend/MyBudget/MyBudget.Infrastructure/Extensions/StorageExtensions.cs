using Microsoft.Extensions.DependencyInjection;
using MyBudget.Domain.Interfaces.Services;
using MyBudget.Infrastructure.Storage;

namespace MyBudget.Infrastructure.Extensions
{
    public static class StorageExtensions
    {
        public static IServiceCollection AddStorages(this IServiceCollection services)
        {
            services.AddScoped<IFileStorageService, LocalStorageService>();

            return services;
        }
    }
}