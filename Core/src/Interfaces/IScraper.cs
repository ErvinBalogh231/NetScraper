using Core.src.Models;

namespace Core.src.Interfaces;

public interface IScraper
{
    Task<ScrapedItem> ScrapeAsync(string url, CancellationToken cancellationToken = default);
}
