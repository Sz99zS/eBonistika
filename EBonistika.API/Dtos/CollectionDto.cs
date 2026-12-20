using System.ComponentModel.DataAnnotations;

namespace EBonistika.API.Dtos;

public record CollectionDto(Guid Id, string Name, DateTimeOffset CreatedAt);
public record CreateCollectionDto([Required] string Name);
public record UpdateCollectionDto([Required] string Name);
