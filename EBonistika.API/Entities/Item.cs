namespace EBonistika.API.Entities;

public class Item
{
    public Guid Id { get; set; }
    public Guid CollectionId { get; set; }
    public Guid EditionId { get; set; }
    public string Condition { get; set; } = string.Empty;
    public bool IsOwned { get; set; }
    public DateTimeOffset? PurchaseDate { get; set; }
    public decimal? PurchasePrice { get; set; }
    public string? PurchaseCurrency { get; set; }
    public string? Comment { get; set; }

    public Collection Collection { get; set; } = null!;
    public Edition Edition { get; set; } = null!;
}
