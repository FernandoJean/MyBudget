using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Domain.Extensions
{
    public static class CacheServiceExtensions
    {
        public static void InvalidateEntity(this ICacheService cacheService, string allKey, string itemKeyTemplate, Guid id)
        {
            cacheService.Remove(string.Format(itemKeyTemplate, id));
            cacheService.Remove(allKey);
        }
    }
}
