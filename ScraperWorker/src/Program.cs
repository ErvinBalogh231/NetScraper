using Core.src.Interfaces;
using Core.src.Options;
using Infrastructure.src.Repositories;
using Infrastructure.src.Scrapers;
using ScraperWorker.src;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.Configure<ScraperOptions>(
    builder.Configuration.GetSection(ScraperOptions.SectionName));

builder.Services.AddHttpClient("Scraper", client =>
{
    client.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (compatible; NetScraper/1.0)");
    client.Timeout = TimeSpan.FromSeconds(30);
});

builder.Services.AddSingleton<IScrapedItemRepository, JsonFileScrapedItemRepository>();
builder.Services.AddTransient<IScraper, WebScraper>();
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
