using HackerNewsApi.Models;

namespace HackerNewsApi.Infrastructure
{
    public interface IHackerNewsApiClient
    {
        Task<IEnumerable<int>> GetBestStoryIdsAsync(CancellationToken ct = default);
        Task<HackerNewsItem?> GetItemAsync(int id, CancellationToken ct = default);
    }
}
