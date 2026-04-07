using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Domain.Extensions
{
    public static class CacheServiceExtensions
    {
        public static void InvalidateEntity(this ICacheService cacheService, string allKey, string itemKey)
        {
            cacheService.Remove(itemKey);
            cacheService.Remove(allKey);
        }
    }
}