using Microsoft.Extensions.Caching.Memory;

namespace AvinyeCrm.Support.Application.Shared.Interface;

public interface ICacheService
{
    T? Get<T>(string cacheKey);
    void Set<T>(string cacheKey, T value, TimeSpan duration);
    void Remove(string cacheKey);
}

public class MemoryCacheService(IMemoryCache memoryCache) : ICacheService
{
    public T? Get<T>(string cacheKey)
    {
        return memoryCache.TryGetValue(cacheKey, out T? value) ? value : default;
    }

    public void Set<T>(string cacheKey, T value, TimeSpan duration)
    {
        var cacheEntryOptions = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = duration
        };
        memoryCache.Set(cacheKey, value, cacheEntryOptions);
    }

    public void Remove(string cacheKey)
    {
        memoryCache.Remove(cacheKey);
    }
}
