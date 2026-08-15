using EBonistika.API.Data;
using EBonistika.API.Dtos;
using EBonistika.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace EBonistika.API.Services;

public enum DeleteStatus { Deleted, NotFound, InUse }

public class CountriesService(AppDbContext db)
{
    public async Task<List<CountryDto>> GetAllAsync() =>
        await db.Countries
            .Select(c => new CountryDto(c.Id, c.Name))
            .ToListAsync();

    public async Task<CountryDto?> GetByIdAsync(Guid id) =>
        await db.Countries
            .Where(c => c.Id == id)
            .Select(c => new CountryDto(c.Id, c.Name))
            .FirstOrDefaultAsync();

    public async Task<CountryDto> CreateAsync(CreateCountryDto dto)
    {
        var country = new Country { Id = Guid.NewGuid(), Name = dto.Name };
        db.Countries.Add(country);
        await db.SaveChangesAsync();
        return new CountryDto(country.Id, country.Name);
    }

    public async Task<CountryDto?> UpdateAsync(Guid id, UpdateCountryDto dto)
    {
        var country = await db.Countries.FindAsync(id);
        if (country is null) return null;
        country.Name = dto.Name;
        await db.SaveChangesAsync();
        return new CountryDto(country.Id, country.Name);
    }

    public async Task<DeleteStatus> DeleteAsync(Guid id)
    {
        var country = await db.Countries.FindAsync(id);
        if (country is null) return DeleteStatus.NotFound;

        if (await db.Series.AnyAsync(s => s.CountryId == id))
            return DeleteStatus.InUse;

        db.Countries.Remove(country);
        await db.SaveChangesAsync();
        return DeleteStatus.Deleted;
    }
}
