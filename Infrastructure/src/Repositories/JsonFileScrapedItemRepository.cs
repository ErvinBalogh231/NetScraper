using System.Text.Json;
using Core.src.Interfaces;
using Core.src.Models;
using Core.src.Options;
using Microsoft.Extensions.Options;

namespace Infrastructure.src.Repositories;

public class JsonFileScrapedItemRepository(IOptions<ScraperOptions> options) : IScrapedItemRepository
{
    private readonly string _filePath = options.Value.DataFilePath;
    private static readonly SemaphoreSlim _lock = new(1, 1);
    private static readonly JsonSerializerOptions _jsonOptions = new() { WriteIndented = true };

    public async Task AddAsync(ScrapedItem item)
    {
        await _lock.WaitAsync();
        try
        {
            var items = await ReadAllInternalAsync();
            items.Add(item);
            await File.WriteAllTextAsync(_filePath, JsonSerializer.Serialize(items, _jsonOptions));
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<IEnumerable<ScrapedItem>> GetAllAsync()
    {
        await _lock.WaitAsync();
        try
        {
            return await ReadAllInternalAsync();
        }
        finally
        {
            _lock.Release();
        }
    }

    private async Task<List<ScrapedItem>> ReadAllInternalAsync()
    {
        if (!File.Exists(_filePath))
            return [];

        var json = await File.ReadAllTextAsync(_filePath);
        return JsonSerializer.Deserialize<List<ScrapedItem>>(json) ?? [];
    }
}
