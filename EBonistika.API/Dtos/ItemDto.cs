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
    string Condition,
    bool IsOwned,
    DateTimeOffset? PurchaseDate,
    decimal? PurchasePrice,
    string? PurchaseCurrency,
    string? Comment);

public record UpdateItemDto( // CollectionId / EditionId менять нельзя
    string Condition,
    bool IsOwned,
    DateTimeOffset? PurchaseDate,
    decimal? PurchasePrice,
    string? PurchaseCurrency,
    string? Comment);
