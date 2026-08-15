namespace EBonistika.API.Entities;

public class Country
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<Series> Series { get; set; } = [];
}
