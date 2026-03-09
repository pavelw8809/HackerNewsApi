using HackerNewsApi.Models;

namespace HackerNewsApi.Infrastructure
{
    public class HackerNewsApiClient : IHackerNewsApiClient
    {
        private readonly HttpClient _cl;

        public HackerNewsApiClient(HttpClient cl)
        {
            _cl = cl;
        }

        public async Task<IEnumerable<int>> GetBestStoryIdsAsync(CancellationToken ct = default)
            => await _cl.GetFromJsonAsync<IEnumerable<int>>("beststories.json", ct) ?? [];

        public async Task<HackerNewsItem?> GetItemAsync(int id, CancellationToken ct = default)
            => await _cl.GetFromJsonAsync<HackerNewsItem>($"item/{id}.json", ct);
    }
}
