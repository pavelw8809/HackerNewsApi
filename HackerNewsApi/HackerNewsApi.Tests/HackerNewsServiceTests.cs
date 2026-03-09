using HackerNewsApi.Infrastructure;
using HackerNewsApi.Models;
using HackerNewsApi.Services;
using HackerNewsApi.Settings;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;

namespace HackerNewsApi.Tests
{
    public class HackerNewsServiceTests
    {
        private readonly Mock<IHackerNewsApiClient> _mockCl = new();
        private readonly IMemoryCache _cache = new MemoryCache(new MemoryCacheOptions());
        private readonly HackerNewsService _service;

        public HackerNewsServiceTests()
        {
            _service = new(_mockCl.Object, _cache, Options.Create(new CacheSettings()), NullLogger<HackerNewsService>.Instance);
        }

        private async Task SetupWarmCacheAsync()
        {
            _cache.Set("best-story-ids", new List<int> { 1, 2 },
                new MemoryCacheEntryOptions { AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5) });

            _cache.Set("story-1", new HackerNewsItem(1, "Cached1", null, "user", 1, 100, 10, "story"),
                new MemoryCacheEntryOptions { AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5) });
            _cache.Set("story-2", new HackerNewsItem(2, "Cached2", null, "user", 1, 200, 20, "story"),
                new MemoryCacheEntryOptions { AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5) });
        }

        [Fact]
        public async Task GetBestStoriesAsyc_FromCache_NoApiCalls()
        {
            // Arrange
            await SetupWarmCacheAsync();

            // Act
            await _service.GetBestStoriesAsync(2);

            // Assert
            _mockCl.Verify(x => x.GetBestStoryIdsAsync(It.IsAny<CancellationToken>()), Times.Never());
            _mockCl.Verify(x => x.GetItemAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never());

            Assert.True(_cache.TryGetValue("best-story-ids", out var items));
            var checkItemList = Assert.IsType<List<int>>(items);
            Assert.Equal(2, checkItemList.Count);

            Assert.True(_cache.TryGetValue("story-1", out var story1Obj));
            Assert.IsType<HackerNewsItem>(story1Obj);

            Assert.True(_cache.TryGetValue("story-2", out var story2Obj));
            Assert.IsType<HackerNewsItem>(story2Obj);
        }

        [Fact]
        public async Task GetBestStoriesAsync_FromCache_NoApiCalls()
        {
            // Arrange

            // remove cache if exists
            _cache.Remove("best-story-ids");

            _mockCl.Setup(x => x.GetBestStoryIdsAsync(It.IsAny<CancellationToken>())).ReturnsAsync([1]);
            _mockCl.Setup(x => x.GetItemAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(new HackerNewsItem(1, "Test", null, "user", 1, 150, 30, "story"));

            // Act
            await _service.GetBestStoriesAsync(1);

            // Assert
            // check if GetBestStoryIdsAsync and GetItemAsync methods run once.
            _mockCl.Verify(x => x.GetBestStoryIdsAsync(It.IsAny<CancellationToken>()), Times.Once);
            _mockCl.Verify(x => x.GetItemAsync(1, It.IsAny<CancellationToken>()), Times.Once);
            // check if items exist in cache
            Assert.True(_cache.TryGetValue("best-story-ids", out _));
            Assert.True(_cache.TryGetValue("story-1", out _));
        }

        [Fact]
        public async Task GetBestStoriesAsync_CacheHit_ReturnsSortedStories()
        {
            // Arrange
            await SetupWarmCacheAsync();

            // Act
            var result = await _service.GetBestStoriesAsync(2);

            // Assert
            // count cache items. Should be 2.
            Assert.Equal(2, result.Count());
            // get first item from cache
            Assert.Equal(200, result.First().Score);
            // get last item from cache
            Assert.Equal(100, result.Last().Score);
        }
    }
}