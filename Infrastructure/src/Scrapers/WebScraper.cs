using AngleSharp;
using Core.src.Interfaces;
using Core.src.Models;

namespace Infrastructure.src.Scrapers;

public class WebScraper(IHttpClientFactory httpClientFactory) : IScraper
{
    public async Task<ScrapedItem> ScrapeAsync(string url, CancellationToken cancellationToken = default)
    {
        var client = httpClientFactory.CreateClient("Scraper");
        var html = await client.GetStringAsync(url, cancellationToken);

        var config = Configuration.Default;
        var context = BrowsingContext.New(config);
        var document = await context.OpenAsync(req => req.Content(html), cancellationToken);

        var title = document.Title ?? string.Empty;
        var content = document.Body?.TextContent?.Trim() ?? string.Empty;
        if (content.Length > 500)
            content = content[..500];

        return new ScrapedItem
        {
            Url = url,
            Title = title,
            Content = content
        };
    }
}
