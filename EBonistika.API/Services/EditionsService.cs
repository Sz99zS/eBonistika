using EBonistika.API.Data;
using EBonistika.API.Dtos;
using EBonistika.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace EBonistika.API.Services;

public enum EditionMutationStatus { Success, NotFound, ValidationFailed }

public record EditionMutationResult(EditionMutationStatus Status, EditionDto? Edition = null, string? Error = null)
{
    public static EditionMutationResult Ok(EditionDto edition) => new(EditionMutationStatus.Success, edition);
    public static EditionMutationResult NotFound() => new(EditionMutationStatus.NotFound);
    public static EditionMutationResult Invalid(string error) => new(EditionMutationStatus.ValidationFailed, Error: error);
}

public class EditionsService(AppDbContext db)
{
    private static IQueryable<EditionDto> Project(IQueryable<Edition> query) =>
        query.Select(e => new EditionDto(
            e.Id,
            e.SeriesId,
            e.Series.Name,
            e.Series.CountryId,
            e.Series.Country.Name,
            e.Value,
            e.Currency,
            e.YearPrinted,
            e.ObverseUrl,
            e.ReverseUrl,
            e.Items.Count));

    public async Task<List<EditionDto>> GetAllAsync(Guid? seriesId)
    {
        var query = db.Editions.AsQueryable();

        if (seriesId.HasValue)
            query = query.Where(e => e.SeriesId == seriesId.Value);

        return await Project(query).ToListAsync();
    }

    public async Task<EditionDto?> GetByIdAsync(Guid id) =>
        await Project(db.Editions.Where(e => e.Id == id)).FirstOrDefaultAsync();

    /// <summary>
    /// Проверка дублей делается в приложении (не DB-констрейнтом): ищем Edition
    /// с идентичным набором каталожных полей внутри той же серии.
    /// </summary>
    private Task<bool> HasDuplicateAsync(Guid seriesId, string value, string currency, int yearPrinted, Guid? excludeId) =>
        db.Editions.AnyAsync(e =>
            e.SeriesId == seriesId &&
            e.Value == value &&
            e.Currency == currency &&
            e.YearPrinted == yearPrinted &&
            (excludeId == null || e.Id != excludeId));

    public async Task<EditionMutationResult> CreateAsync(CreateEditionDto dto)
    {
        if (!await db.Series.AnyAsync(s => s.Id == dto.SeriesId))
            return EditionMutationResult.NotFound();

        if (await HasDuplicateAsync(dto.SeriesId, dto.Value, dto.Currency, dto.YearPrinted, excludeId: null))
            return EditionMutationResult.Invalid("Такой выпуск уже есть в каталоге этой серии.");

        var edition = new Edition
        {
            Id = Guid.NewGuid(),
            SeriesId = dto.SeriesId,
            Value = dto.Value,
            Currency = dto.Currency,
            YearPrinted = dto.YearPrinted,
            ObverseUrl = dto.ObverseUrl,
            ReverseUrl = dto.ReverseUrl
        };
        db.Editions.Add(edition);
        await db.SaveChangesAsync();
        return EditionMutationResult.Ok((await GetByIdAsync(edition.Id))!);
    }

    public async Task<EditionMutationResult> UpdateAsync(Guid id, UpdateEditionDto dto)
    {
        var edition = await db.Editions.FindAsync(id);
        if (edition is null) return EditionMutationResult.NotFound();

        if (await HasDuplicateAsync(edition.SeriesId, dto.Value, dto.Currency, dto.YearPrinted, excludeId: id))
            return EditionMutationResult.Invalid("Такой выпуск уже есть в каталоге этой серии.");

        edition.Value = dto.Value;
        edition.Currency = dto.Currency;
        edition.YearPrinted = dto.YearPrinted;
        edition.ObverseUrl = dto.ObverseUrl;
        edition.ReverseUrl = dto.ReverseUrl;
        await db.SaveChangesAsync();
        return EditionMutationResult.Ok((await GetByIdAsync(edition.Id))!);
    }

    public async Task<DeleteStatus> DeleteAsync(Guid id)
    {
        var edition = await db.Editions.FindAsync(id);
        if (edition is null) return DeleteStatus.NotFound;

        if (await db.Items.AnyAsync(i => i.EditionId == id))
            return DeleteStatus.InUse;

        db.Editions.Remove(edition);
        await db.SaveChangesAsync();
        return DeleteStatus.Deleted;
    }
}
