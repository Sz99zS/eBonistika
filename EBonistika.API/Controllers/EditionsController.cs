using EBonistika.API.Dtos;
using EBonistika.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace EBonistika.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EditionsController(EditionsService editionsService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<EditionDto>>> GetAll([FromQuery] Guid? seriesId, CancellationToken ct) =>
        Ok(await editionsService.GetAllAsync(seriesId, ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<EditionDto>> GetById(Guid id, CancellationToken ct)
    {
        var edition = await editionsService.GetByIdAsync(id, ct);
        return edition is null ? NotFound() : Ok(edition);
    }

    [HttpPost]
    public async Task<ActionResult<EditionDto>> Create([FromBody] CreateEditionDto dto, CancellationToken ct)
    {
        var result = await editionsService.CreateAsync(dto, ct);
        return result.Status switch
        {
            EditionMutationStatus.NotFound => NotFound(),
            EditionMutationStatus.ValidationFailed => Problem(detail: result.Error, statusCode: StatusCodes.Status400BadRequest),
            _ => CreatedAtAction(nameof(GetById), new { id = result.Edition!.Id }, result.Edition),
        };
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<EditionDto>> Update(Guid id, [FromBody] UpdateEditionDto dto, CancellationToken ct)
    {
        var result = await editionsService.UpdateAsync(id, dto, ct);
        return result.Status switch
        {
            EditionMutationStatus.NotFound => NotFound(),
            EditionMutationStatus.ValidationFailed => Problem(detail: result.Error, statusCode: StatusCodes.Status400BadRequest),
            _ => Ok(result.Edition),
        };
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var status = await editionsService.DeleteAsync(id, ct);
        return status switch
        {
            DeleteStatus.NotFound => NotFound(),
            DeleteStatus.InUse => Problem(detail: "На этот выпуск ссылаются предметы в коллекциях.", statusCode: StatusCodes.Status409Conflict),
            _ => NoContent(),
        };
    }
}
