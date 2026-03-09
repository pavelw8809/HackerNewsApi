using HackerNewsApi.Models;

namespace HackerNewsApi.Services
{
    public interface IHackerNewsService
    {
        Task<IEnumerable<StoryDto>> GetBestStoriesAsync(int no, CancellationToken ct = default);
    }
}
