namespace EBonistika.API.Entities;

public class Series
{
    public Guid Id { get; set; }
    public Guid CountryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Kind { get; set; } = string.Empty; // "coin" | "banknote"
    public int YearFrom { get; set; }
    public int YearTo { get; set; }

    public Country Country { get; set; } = null!;
    public ICollection<Edition> Editions { get; set; } = [];
}
