using EBonistika.API.Dtos;
using EBonistika.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace EBonistika.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CollectionsController(CollectionsService collectionsService, ItemsService itemsService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<CollectionDto>>> GetAll(CancellationToken ct) =>
        Ok(await collectionsService.GetAllAsync(ct));

    // Серии, реально представленные предметами этой коллекции — для дрилл-дауна
    // "Коллекция → Серии → Предметы" на фронте (Series — общий каталог, не хранит CollectionId).
    [HttpGet("{id:guid}/series")]
    public async Task<ActionResult<List<SeriesDto>>> GetSeries(Guid id, CancellationToken ct)
    {
        if (await collectionsService.GetByIdAsync(id, ct) is null) return NotFound();
        return Ok(await itemsService.GetSeriesInCollectionAsync(id, ct));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CollectionDto>> GetById(Guid id, CancellationToken ct)
    {
        var collection = await collectionsService.GetByIdAsync(id, ct);
        return collection is null ? NotFound() : Ok(collection);
    }

    [HttpPost]
    public async Task<ActionResult<CollectionDto>> Create([FromBody] CreateCollectionDto dto, CancellationToken ct)
    {
        var collection = await collectionsService.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = collection.Id }, collection);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<CollectionDto>> Update(Guid id, [FromBody] UpdateCollectionDto dto, CancellationToken ct)
    {
        var collection = await collectionsService.UpdateAsync(id, dto, ct);
        return collection is null ? NotFound() : Ok(collection);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var deleted = await collectionsService.DeleteAsync(id, ct);
        return deleted ? NoContent() : NotFound();
    }
}
