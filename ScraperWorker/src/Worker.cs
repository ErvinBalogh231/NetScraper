using Core.src.Interfaces;
using Core.src.Options;
using Microsoft.Extensions.Options;

namespace ScraperWorker.src;

public class Worker(
    IScraper scraper,
    IScrapedItemRepository repository,
    IOptions<ScraperOptions> options,
    ILogger<Worker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            logger.LogInformation("Scraping elindult: {time}", DateTimeOffset.Now);

            foreach (var url in options.Value.TargetUrls)
            {
                try
                {
                    var item = await scraper.ScrapeAsync(url, stoppingToken);
                    await repository.AddAsync(item);
                    logger.LogInformation("Scraped: {url} | Cím: {title}", url, item.Title);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Hiba a scraping során: {url}", url);
                }
            }

            await Task.Delay(TimeSpan.FromMinutes(options.Value.IntervalMinutes), stoppingToken);
        }
    }
}
