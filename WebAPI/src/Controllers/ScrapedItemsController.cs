using Core.src.Interfaces;
using Core.src.Models;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.src.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ScrapedItemsController(IScrapedItemRepository repository) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ScrapedItem>>> GetAll()
    {
        var items = await repository.GetAllAsync();
        return Ok(items);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ScrapedItem>> GetById(Guid id)
    {
        var items = await repository.GetAllAsync();
        var item = items.FirstOrDefault(x => x.Id == id);
        return item is null ? NotFound() : Ok(item);
    }
}
