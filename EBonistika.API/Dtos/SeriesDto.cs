using System.ComponentModel.DataAnnotations;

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

public record CreateSeriesDto(Guid CountryId, [Required] string Name, [Required, RegularExpression("^(coin|banknote)$", ErrorMessage = "Kind must be 'coin' or 'banknote'.")] string Kind, int YearFrom, int YearTo);
public record UpdateSeriesDto([Required] string Name, [Required, RegularExpression("^(coin|banknote)$", ErrorMessage = "Kind must be 'coin' or 'banknote'.")] string Kind, int YearFrom, int YearTo); // CountryId менять нельзя
