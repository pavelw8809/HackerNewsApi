namespace HackerNewsApi.Settings
{
    public class CacheSettings
    {
        public int StoryIdsTtlMinutes { get; init; } = 5;
        public int StoryDetailsTtlMinutes { get; init; } = 10;
        public int MaxParallelRequests { get; init; } = 10;
        public int MaxWarmupStoryItems { get; init; } = 200;
    }
}
