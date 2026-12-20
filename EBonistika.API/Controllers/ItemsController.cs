using EBonistika.API.Dtos;
using EBonistika.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace EBonistika.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ItemsController(ItemsService itemsService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ItemDto>>> GetAll([FromQuery] Guid? collectionId, [FromQuery] Guid? seriesId, CancellationToken ct) =>
        Ok(await itemsService.GetAllAsync(collectionId, seriesId, ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ItemDto>> GetById(Guid id, CancellationToken ct)
    {
        var item = await itemsService.GetByIdAsync(id, ct);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<ItemDto>> Create([FromBody] CreateItemDto dto, CancellationToken ct)
    {
        var item = await itemsService.CreateAsync(dto, ct);
        return item is null ? NotFound() : CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ItemDto>> Update(Guid id, [FromBody] UpdateItemDto dto, CancellationToken ct)
    {
        var item = await itemsService.UpdateAsync(id, dto, ct);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var deleted = await itemsService.DeleteAsync(id, ct);
        return deleted ? NoContent() : NotFound();
    }
}
