using System.ComponentModel.DataAnnotations;

namespace EBonistika.API.Dtos;

public record ItemDto(
    Guid Id,
    Guid CollectionId,
    EditionDto Edition,
    string Condition,
    bool IsOwned,
    DateTimeOffset? PurchaseDate,
    decimal? PurchasePrice,
    string? PurchaseCurrency,
    string? Comment
    );

// Item принадлежит коллекции напрямую — CollectionId шлётся в теле, не выводится из Edition
// (Edition — общий каталог, не привязан к коллекции).
public record CreateItemDto(
    Guid CollectionId,
    Guid EditionId,
    [Required] string Condition,
    bool IsOwned,
    DateTimeOffset? PurchaseDate,
    decimal? PurchasePrice,
    string? PurchaseCurrency,
    string? Comment);

public record UpdateItemDto( // CollectionId / EditionId менять нельзя
    [Required] string Condition,
    bool IsOwned,
    DateTimeOffset? PurchaseDate,
    decimal? PurchasePrice,
    string? PurchaseCurrency,
    string? Comment);
