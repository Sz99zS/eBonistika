using EBonistika.API.Dtos;
using EBonistika.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace EBonistika.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CountriesController(CountriesService countriesService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<CountryDto>>> GetAll(CancellationToken ct) =>
        Ok(await countriesService.GetAllAsync(ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CountryDto>> GetById(Guid id, CancellationToken ct)
    {
        var country = await countriesService.GetByIdAsync(id, ct);
        return country is null ? NotFound() : Ok(country);
    }

    [HttpPost]
    public async Task<ActionResult<CountryDto>> Create([FromBody] CreateCountryDto dto, CancellationToken ct)
    {
        var country = await countriesService.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = country.Id }, country);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<CountryDto>> Update(Guid id, [FromBody] UpdateCountryDto dto, CancellationToken ct)
    {
        var country = await countriesService.UpdateAsync(id, dto, ct);
        return country is null ? NotFound() : Ok(country);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var status = await countriesService.DeleteAsync(id, ct);
        return status switch
        {
            DeleteStatus.NotFound => NotFound(),
            DeleteStatus.InUse => Problem(detail: "Страна используется в сериях каталога.", statusCode: StatusCodes.Status409Conflict),
            _ => NoContent(),
        };
    }
}
