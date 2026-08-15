using EBonistika.API.Dtos;
using EBonistika.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace EBonistika.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CountriesController(CountriesService countriesService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<CountryDto>>> GetAll() =>
        Ok(await countriesService.GetAllAsync());

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CountryDto>> GetById(Guid id)
    {
        var country = await countriesService.GetByIdAsync(id);
        return country is null ? NotFound() : Ok(country);
    }

    [HttpPost]
    public async Task<ActionResult<CountryDto>> Create([FromBody] CreateCountryDto dto)
    {
        var country = await countriesService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = country.Id }, country);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<CountryDto>> Update(Guid id, [FromBody] UpdateCountryDto dto)
    {
        var country = await countriesService.UpdateAsync(id, dto);
        return country is null ? NotFound() : Ok(country);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var status = await countriesService.DeleteAsync(id);
        return status switch
        {
            DeleteStatus.NotFound => NotFound(),
            DeleteStatus.InUse => Problem(detail: "Страна используется в сериях каталога.", statusCode: StatusCodes.Status409Conflict),
            _ => NoContent(),
        };
    }
}
