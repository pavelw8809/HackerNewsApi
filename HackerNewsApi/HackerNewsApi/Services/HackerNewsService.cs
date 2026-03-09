using HackerNewsApi.Infrastructure;
using HackerNewsApi.Models;
using HackerNewsApi.Settings;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace HackerNewsApi.Services
{
    public class HackerNewsService : IHackerNewsService
    {
        private readonly IHackerNewsApiClient _cl;
        private readonly IMemoryCache _cache;
        private readonly CacheSettings _cacheSettings;
        private readonly ILogger _logger;

        public HackerNewsService(IHackerNewsApiClient cl, IMemoryCache cache, IOptions<CacheSettings> cacheSettings, ILogger<HackerNewsService> logger)
        {
            _cl = cl ?? throw new ArgumentNullException(nameof(cl));
            _cache = cache ?? throw new ArgumentNullException(nameof(cache));
            _cacheSettings = cacheSettings.Value;
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<IEnumerable<StoryDto>> GetBestStoriesAsync(int no, CancellationToken ct = default)
        {
            var idList = await _cache.GetOrCreateAsync("best-story-ids", async item =>
            {
                item.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(_cacheSettings.StoryIdsTtlMinutes);
                _logger.LogInformation("Cache info is missing: fetching best story item");

                return await _cl.GetBestStoryIdsAsync(ct);
            }) ?? [];

            var cachingTasks = idList.Select(id => GetCachedStoryAsync(id, ct));
            var stories = await Task.WhenAll(cachingTasks);

            return stories.Where(st => st is not null).OrderByDescending(st => st!.Score).Take(no).Select(MapToDto!);
        }

        public async Task<HackerNewsItem?> GetCachedStoryAsync(int id, CancellationToken ct)
            => await _cache.GetOrCreateAsync($"story-{id}", async item =>
            {
                item.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(_cacheSettings.StoryDetailsTtlMinutes);
                return await _cl.GetItemAsync(id, ct);
            });

        private static StoryDto MapToDto(HackerNewsItem item) => new(
            item.Title ?? string.Empty,
            item.Url ?? string.Empty,
            item.By ?? string.Empty,
            DateTimeOffset.FromUnixTimeSeconds(item.Time).ToString("o"),
            item.Score,
            item.Descendants ?? 0
        );
    }
}
