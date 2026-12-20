using System.ComponentModel.DataAnnotations;

namespace EBonistika.API.Dtos;

public record CountryDto(Guid Id, string Name);

public record CreateCountryDto([Required] string Name);
public record UpdateCountryDto([Required] string Name);
