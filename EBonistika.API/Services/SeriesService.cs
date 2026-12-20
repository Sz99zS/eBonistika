using EBonistika.API.Data;
using EBonistika.API.Dtos;
using EBonistika.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace EBonistika.API.Services;

public class SeriesService(AppDbContext db)
{
    private static IQueryable<SeriesDto> Project(IQueryable<Series> query) =>
        query.Select(s => new SeriesDto(
            s.Id,
            s.CountryId,
            s.Country.Name,
            s.Name,
            s.Kind,
            s.YearFrom,
            s.YearTo,
            s.Editions.Count));

    public async Task<List<SeriesDto>> GetAllAsync(Guid? countryId, CancellationToken ct)
    {
        var query = db.Series.AsQueryable();

        if (countryId.HasValue)
            query = query.Where(s => s.CountryId == countryId.Value);

        return await Project(query).ToListAsync(ct);
    }

    public async Task<SeriesDto?> GetByIdAsync(Guid id, CancellationToken ct) =>
        await Project(db.Series.Where(s => s.Id == id)).FirstOrDefaultAsync(ct);

    public async Task<SeriesDto?> CreateAsync(CreateSeriesDto dto, CancellationToken ct)
    {
        if (!await db.Countries.AnyAsync(c => c.Id == dto.CountryId, ct))
            return null;

        var series = new Series
        {
            Id = Guid.NewGuid(),
            CountryId = dto.CountryId,
            Name = dto.Name,
            Kind = dto.Kind,
            YearFrom = dto.YearFrom,
            YearTo = dto.YearTo
        };
        db.Series.Add(series);
        await db.SaveChangesAsync(ct);
        return await GetByIdAsync(series.Id, ct);
    }

    public async Task<SeriesDto?> UpdateAsync(Guid id, UpdateSeriesDto dto, CancellationToken ct)
    {
        var series = await db.Series.FindAsync([id], ct);
        if (series is null) return null;
        series.Name = dto.Name;
        series.Kind = dto.Kind;
        series.YearFrom = dto.YearFrom;
        series.YearTo = dto.YearTo;
        await db.SaveChangesAsync(ct);
        return await GetByIdAsync(series.Id, ct);
    }

    public async Task<DeleteStatus> DeleteAsync(Guid id, CancellationToken ct)
    {
        var series = await db.Series.FindAsync([id], ct);
        if (series is null) return DeleteStatus.NotFound;

        if (await db.Editions.AnyAsync(e => e.SeriesId == id, ct))
            return DeleteStatus.InUse;

        db.Series.Remove(series);
        await db.SaveChangesAsync(ct);
        return DeleteStatus.Deleted;
    }
}
