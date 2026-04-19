using Microsoft.EntityFrameworkCore;
using WebServerBL.Data;
using WebServerBL.Entities;
using WebServerBL.Services.IServices;

namespace WebServerBL.Services
{
    public class CacheService : ICacheService
    {
        private readonly IDbContextFactory<AppDbContext> _dbContextFactory;
        private readonly AppDbContext _context;

        public CacheService(IDbContextFactory<AppDbContext> dbContextFactory, AppDbContext context)
        {
            _dbContextFactory = dbContextFactory;
            _context = context;
        }

        public void Add(Cache cache)
        {
            _context.Caches.Add(cache);
        }

        public void Delete(Cache cache)
        {
            _context.Caches.Remove(cache);
        }

        public async Task<bool> CleanupExpiredCacheAsync()
        {
            using var context = _dbContextFactory.CreateDbContext();
            var caches = await context.Caches.Where(x => x.ExpirationTime <= DateTime.Now).ToListAsync();
            context.Caches.RemoveRange(caches);
            return await context.SaveChangesAsync() > 0;
        }

        public void DeleteRange(List<Cache> caches)
        {
            _context.RemoveRange(caches);
        }

        public async Task<Cache> GetCache(string key)
        {
            return (await _context.Caches.FindAsync(key))!;
        }

        public async Task<Cache> GetCacheAsync(string key)
        {
            using var context = _dbContextFactory.CreateDbContext();
            return (await context.Caches.FindAsync(key))!;
        }

        public async Task<List<Cache>> GetCaches(string message)
        {
            return await _context.Caches.Where(x => x.Key.Contains(message)).ToListAsync();
        }

        public async Task<List<Cache>> GetCachesAsync(string message)
        {
            using var context = _dbContextFactory.CreateDbContext();
            return await _context.Caches.Where(x => x.Key.Contains(message)).ToListAsync();
        }

        public string GetStringByDate(DateTime date)
        {
            return $"{date.Day}_{date.Month}_{date.Year}";
        }
    }
}