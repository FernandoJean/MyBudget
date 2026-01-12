namespace MyBudget.Domain.Services
{
    using Microsoft.Extensions.Caching.Memory;
    using MyBudget.Domain.Interfaces.Services;

    public sealed class CacheService(IMemoryCache memoryCache) : ICacheService
    {
        private readonly IMemoryCache _memoryCache = memoryCache ?? throw new ArgumentNullException(nameof(memoryCache));
        private readonly TimeSpan _defaultExpirationTime = TimeSpan.FromMinutes(360);

        public void Set<T>(string cacheKey, T value, TimeSpan? expirationTime = null)
        {
            var cacheOptions = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expirationTime ?? _defaultExpirationTime
            };

            _memoryCache.Set(cacheKey, value, cacheOptions);
        }

        public T? Get<T>(string cacheKey)
        {
            if (_memoryCache.TryGetValue(cacheKey, out T? value))
            {
                return value;
            }

            return default;
        }

        public void Remove(string cacheKey)
        {
            _memoryCache.Remove(cacheKey);
        }
    }
}