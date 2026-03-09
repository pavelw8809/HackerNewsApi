namespace HackerNewsApi.Models
{
    public record StoryDto
    (
        string Title,
        string Uri,
        string PostedBy,
        string Time,
        int Score,
        int CommentCount
    );
}
