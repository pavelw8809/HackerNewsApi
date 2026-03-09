using HackerNewsApi.Models;
using HackerNewsApi.Services;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace HackerNewsApi.Controllers
{
    public class StoriesController : ControllerBase
    {
        private readonly IHackerNewsService _hackerNewsService;

        public StoriesController(IHackerNewsService hackerNewsService)
        {
            _hackerNewsService = hackerNewsService ?? throw new ArgumentNullException(nameof(hackerNewsService));
        }

        [HttpGet("best")]
        [ProducesResponseType(typeof(IEnumerable<StoryDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetBest([FromQuery][Range(1, 500)] int n = 10, CancellationToken ct = default)
        {
            var stories = await _hackerNewsService.GetBestStoriesAsync(n, ct);
            return Ok(stories);
        }
    }
}
