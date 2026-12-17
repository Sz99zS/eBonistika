using EBonistika.API.Data;
using EBonistika.API.Dtos;
using EBonistika.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace EBonistika.API.Services;

public class ItemsService(AppDbContext db)
{
    private static IQueryable<ItemDto> Project(IQueryable<Item> query) =>
        query.Select(i => new ItemDto(
            i.Id,
            i.CollectionId,
            new EditionDto(
                i.Edition.Id,
                i.Edition.SeriesId,
                i.Edition.Series.Name,
                i.Edition.Series.CountryId,
                i.Edition.Series.Country.Name,
                i.Edition.Value,
                i.Edition.Currency,
                i.Edition.YearPrinted,
                i.Edition.ObverseUrl,
                i.Edition.ReverseUrl,
                i.Edition.Items.Count),
            i.Condition,
            i.IsOwned,
            i.PurchaseDate,
            i.PurchasePrice,
            i.PurchaseCurrency,
            i.Comment));

    // seriesId — вычленяем предметы коллекции по серии через Edition, у Item нет прямого FK на Series.
    public async Task<List<ItemDto>> GetAllAsync(Guid? collectionId, Guid? seriesId, CancellationToken ct)
    {
        var query = db.Items.AsQueryable();

        if (collectionId.HasValue)
            query = query.Where(i => i.CollectionId == collectionId.Value);

        if (seriesId.HasValue)
            query = query.Where(i => i.Edition.SeriesId == seriesId.Value);

        return await Project(query).ToListAsync(ct);
    }

    /// <summary>Список серий, реально представленных предметами данной коллекции (для дрилл-дауна в UI).</summary>
    public async Task<List<SeriesDto>> GetSeriesInCollectionAsync(Guid collectionId, CancellationToken ct) =>
        await db.Series
            .Where(s => s.Editions.Any(e => e.Items.Any(i => i.CollectionId == collectionId)))
            .Select(s => new SeriesDto(
                s.Id,
                s.CountryId,
                s.Country.Name,
                s.Name,
                s.Kind,
                s.YearFrom,
                s.YearTo,
                s.Editions.Count))
            .ToListAsync(ct);

    public async Task<ItemDto?> GetByIdAsync(Guid id, CancellationToken ct) =>
        await Project(db.Items.Where(i => i.Id == id)).FirstOrDefaultAsync(ct);

    public async Task<ItemDto?> CreateAsync(CreateItemDto dto, CancellationToken ct)
    {
        if (!await db.Collections.AnyAsync(c => c.Id == dto.CollectionId, ct)) return null;
        if (!await db.Editions.AnyAsync(e => e.Id == dto.EditionId, ct)) return null;

        var item = new Item
        {
            Id = Guid.NewGuid(),
            CollectionId = dto.CollectionId,
            EditionId = dto.EditionId,
            Condition = dto.Condition,
            IsOwned = dto.IsOwned,
            PurchaseDate = dto.PurchaseDate,
            PurchasePrice = dto.PurchasePrice,
            PurchaseCurrency = dto.PurchaseCurrency,
            Comment = dto.Comment
        };
        db.Items.Add(item);
        await db.SaveChangesAsync(ct);
        return await GetByIdAsync(item.Id, ct);
    }

    public async Task<ItemDto?> UpdateAsync(Guid id, UpdateItemDto dto, CancellationToken ct)
    {
        var item = await db.Items.FindAsync([id], ct);
        if (item is null) return null;

        item.Condition = dto.Condition;
        item.IsOwned = dto.IsOwned;
        item.PurchaseDate = dto.PurchaseDate;
        item.PurchasePrice = dto.PurchasePrice;
        item.PurchaseCurrency = dto.PurchaseCurrency;
        item.Comment = dto.Comment;
        await db.SaveChangesAsync(ct);
        return await GetByIdAsync(item.Id, ct);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct)
    {
        var item = await db.Items.FindAsync([id], ct);
        if (item is null) return false;
        db.Items.Remove(item);
        await db.SaveChangesAsync(ct);
        return true;
    }
}
