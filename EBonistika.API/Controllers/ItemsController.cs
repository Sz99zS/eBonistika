using EBonistika.API.Dtos;
using EBonistika.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace EBonistika.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ItemsController(ItemsService itemsService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ItemDto>>> GetAll([FromQuery] Guid? seriesId) =>
        Ok(await itemsService.GetAllAsync(seriesId));

    [HttpPost]
    public async Task<ActionResult<ItemDto>> Create([FromBody] CreateItemDto dto)
    {
        var result = await itemsService.CreateAsync(dto);
        return result.Status switch
        {
            ItemMutationStatus.NotFound => NotFound(),
            ItemMutationStatus.ValidationFailed => Problem(detail: result.Error, statusCode: StatusCodes.Status400BadRequest),
            _ => CreatedAtAction(nameof(GetAll), new { seriesId = result.Item!.SeriesId }, result.Item),
        };
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ItemDto>> Update(Guid id, [FromBody] UpdateItemDto dto)
    {
        var result = await itemsService.UpdateAsync(id, dto);
        return result.Status switch
        {
            ItemMutationStatus.NotFound => NotFound(),
            ItemMutationStatus.ValidationFailed => Problem(detail: result.Error, statusCode: StatusCodes.Status400BadRequest),
            _ => Ok(result.Item),
        };
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await itemsService.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}
