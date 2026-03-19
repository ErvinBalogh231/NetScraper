using Core.src.Interfaces;
using Core.src.Options;
using Infrastructure.src.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<ScraperOptions>(
    builder.Configuration.GetSection(ScraperOptions.SectionName));

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddSingleton<IScrapedItemRepository, JsonFileScrapedItemRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
