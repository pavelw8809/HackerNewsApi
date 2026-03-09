using HackerNewsApi.Services;
using HackerNewsApi.Settings;
using Microsoft.Extensions.Options;

namespace HackerNewsApi.BackgroundServices
{
    public class CacheWarmupService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly CacheSettings _cacheSettings;
        private readonly ILogger<CacheWarmupService> _logger;

        public CacheWarmupService(IServiceScopeFactory scopeFactory, IOptions<CacheSettings> cacheSettings, ILogger<CacheWarmupService> logger)
        {
            _scopeFactory = scopeFactory;
            _cacheSettings = cacheSettings.Value;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken ct)
        {
            await WarmUpAsync(ct);

            using var timer = new PeriodicTimer(TimeSpan.FromMinutes(_cacheSettings.StoryIdsTtlMinutes));
            while (await timer.WaitForNextTickAsync(ct)) await WarmUpAsync(ct);
        }

        private async Task WarmUpAsync(CancellationToken ct)
        {
            try
            {
                _logger.LogInformation($"Cache warmup process was started at {DateTimeOffset.UtcNow}");
                using var scope = _scopeFactory.CreateScope();
                var service = scope.ServiceProvider.GetRequiredService<IHackerNewsService>();
                await service.GetBestStoriesAsync(_cacheSettings.MaxWarmupStoryItems, ct);
                _logger.LogInformation($"Cache warmup process was completed at {DateTimeOffset.UtcNow}");
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, $"Cache warmup process failed. Will retry in {_cacheSettings.StoryIdsTtlMinutes}");
            }
        }
    }
}
