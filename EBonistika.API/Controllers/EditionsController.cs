using EBonistika.API.Dtos;
using EBonistika.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace EBonistika.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EditionsController(EditionsService editionsService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<EditionDto>>> GetAll([FromQuery] Guid? seriesId) =>
        Ok(await editionsService.GetAllAsync(seriesId));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<EditionDto>> GetById(Guid id)
    {
        var edition = await editionsService.GetByIdAsync(id);
        return edition is null ? NotFound() : Ok(edition);
    }

    [HttpPost]
    public async Task<ActionResult<EditionDto>> Create([FromBody] CreateEditionDto dto)
    {
        var result = await editionsService.CreateAsync(dto);
        return result.Status switch
        {
            EditionMutationStatus.NotFound => NotFound(),
            EditionMutationStatus.ValidationFailed => Problem(detail: result.Error, statusCode: StatusCodes.Status400BadRequest),
            _ => CreatedAtAction(nameof(GetById), new { id = result.Edition!.Id }, result.Edition),
        };
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<EditionDto>> Update(Guid id, [FromBody] UpdateEditionDto dto)
    {
        var result = await editionsService.UpdateAsync(id, dto);
        return result.Status switch
        {
            EditionMutationStatus.NotFound => NotFound(),
            EditionMutationStatus.ValidationFailed => Problem(detail: result.Error, statusCode: StatusCodes.Status400BadRequest),
            _ => Ok(result.Edition),
        };
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var status = await editionsService.DeleteAsync(id);
        return status switch
        {
            DeleteStatus.NotFound => NotFound(),
            DeleteStatus.InUse => Problem(detail: "На этот выпуск ссылаются предметы в коллекциях.", statusCode: StatusCodes.Status409Conflict),
            _ => NoContent(),
        };
    }
}
