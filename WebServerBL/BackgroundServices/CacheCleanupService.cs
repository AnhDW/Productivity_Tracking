
using WebServerBL.Services.IServices;

namespace WebServerBL.BackgroundServices
{
    public class CacheCleanupService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public CacheCleanupService(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            try
            {
                while (!stoppingToken.IsCancellationRequested)
                {
                    using (var scope = _scopeFactory.CreateScope())
                    {
                        var cacheService = scope.ServiceProvider.GetRequiredService<ICacheService>();
                        await cacheService.CleanupExpiredCacheAsync();
                    }

                    await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
                }
            }
            catch (TaskCanceledException)
            {
                
            }
        }

    }
}
