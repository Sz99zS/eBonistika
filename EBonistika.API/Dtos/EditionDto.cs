namespace EBonistika.API.Dtos;

// Edition отдаёт «развёрнутый» каталог — фронт показывает серию/страну без доп. запросов.
public record EditionDto(
    Guid Id,
    Guid SeriesId,
    string SeriesName,
    Guid CountryId,
    string CountryName,
    string Value,
    string Currency,
    int YearPrinted,
    string? ObverseUrl,
    string? ReverseUrl,
    int ItemCount
    );

public record CreateEditionDto(Guid SeriesId, string Value, string Currency, int YearPrinted, string? ObverseUrl, string? ReverseUrl);
public record UpdateEditionDto(string Value, string Currency, int YearPrinted, string? ObverseUrl, string? ReverseUrl); // SeriesId менять нельзя
