using EBonistika.API.Dtos;
using EBonistika.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace EBonistika.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SeriesController(SeriesService seriesService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<SeriesDto>>> GetAll([FromQuery] Guid? countryId, CancellationToken ct) =>
        Ok(await seriesService.GetAllAsync(countryId, ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<SeriesDto>> GetById(Guid id, CancellationToken ct)
    {
        var series = await seriesService.GetByIdAsync(id, ct);
        return series is null ? NotFound() : Ok(series);
    }

    [HttpPost]
    public async Task<ActionResult<SeriesDto>> Create([FromBody] CreateSeriesDto dto, CancellationToken ct)
    {
        var series = await seriesService.CreateAsync(dto, ct);
        return series is null ? NotFound() : CreatedAtAction(nameof(GetById), new { id = series.Id }, series);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<SeriesDto>> Update(Guid id, [FromBody] UpdateSeriesDto dto, CancellationToken ct)
    {
        var series = await seriesService.UpdateAsync(id, dto, ct);
        return series is null ? NotFound() : Ok(series);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var status = await seriesService.DeleteAsync(id, ct);
        return status switch
        {
            DeleteStatus.NotFound => NotFound(),
            DeleteStatus.InUse => Problem(detail: "У серии есть выпуски в каталоге.", statusCode: StatusCodes.Status409Conflict),
            _ => NoContent(),
        };
    }
}
