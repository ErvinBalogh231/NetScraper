using Core.src.Models;

namespace Core.src.Interfaces;

public interface IScrapedItemRepository
{
    Task AddAsync(ScrapedItem item);
    Task<IEnumerable<ScrapedItem>> GetAllAsync();
}
