namespace EBonistika.API.Dtos;

public record SeriesDto(
    Guid Id,
    Guid CountryId,
    string CountryName,
    string Name,
    string Kind,
    int YearFrom,
    int YearTo,
    int EditionCount
    );

public record CreateSeriesDto(Guid CountryId, string Name, string Kind, int YearFrom, int YearTo);
public record UpdateSeriesDto(string Name, string Kind, int YearFrom, int YearTo); // CountryId менять нельзя
