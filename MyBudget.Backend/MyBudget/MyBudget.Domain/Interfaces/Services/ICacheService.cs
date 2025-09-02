namespace MyBudget.Domain.Interfaces.Services
{
    public interface ICacheService
    {
        T? Get<T>(string cacheKey);

        void Set<T>(string cacheKey, T value, TimeSpan? expirationTime = null);

        void Remove(string cacheKey);
    }
}
