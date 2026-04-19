using WebServerBL.Entities;

namespace WebServerBL.Services.IServices
{
    public interface ICacheService
    {
        Task<Cache> GetCacheAsync(string key);
        Task<Cache> GetCache(string key);
        Task<List<Cache>> GetCachesAsync(string message);
        Task<List<Cache>> GetCaches(string message);
        string GetStringByDate(DateTime date);
        void Add(Cache cache);
        void Delete(Cache cache);
        void DeleteRange(List<Cache> caches);
        Task<bool> CleanupExpiredCacheAsync();
    }
}
