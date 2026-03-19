namespace Core.src.Options;

public class ScraperOptions
{
    public const string SectionName = "ScraperOptions";

    public string DataFilePath { get; set; } = "scraped_items.json";
    public string[] TargetUrls { get; set; } = [];
    public int IntervalMinutes { get; set; } = 5;
}
