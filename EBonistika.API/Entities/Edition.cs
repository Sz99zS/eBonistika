namespace EBonistika.API.Entities;

public class Edition
{
    public Guid Id { get; set; }
    public Guid SeriesId { get; set; }
    public string Value { get; set; } = string.Empty; // "10", "1/2"
    public string Currency { get; set; } = string.Empty;
    public int YearPrinted { get; set; }
    public string? ObverseUrl { get; set; }
    public string? ReverseUrl { get; set; }

    public Series Series { get; set; } = null!;
    public ICollection<Item> Items { get; set; } = [];
}
