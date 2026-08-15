namespace EBonistika.API.Dtos;

public record CountryDto(Guid Id, string Name);

public record CreateCountryDto(string Name);
public record UpdateCountryDto(string Name);
