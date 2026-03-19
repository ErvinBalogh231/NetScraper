namespace Core.src.Models;

public class ScrapedItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Url { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTimeOffset ScrapedAt { get; set; } = DateTimeOffset.UtcNow;
}
