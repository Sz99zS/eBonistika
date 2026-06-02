using EBonistika.API.Data;
using EBonistika.API.Dtos;
using EBonistika.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace EBonistika.API.Services;

public enum ItemMutationStatus { Success, NotFound, ValidationFailed }

/// <summary>Результат мутации предмета: 200/201, 404 или 400 с сообщением.</summary>
public record ItemMutationResult(ItemMutationStatus Status, ItemDto? Item = null, string? Error = null)
{
    public static ItemMutationResult Ok(ItemDto item) => new(ItemMutationStatus.Success, item);
    public static ItemMutationResult NotFound() => new(ItemMutationStatus.NotFound);
    public static ItemMutationResult Invalid(string error) => new(ItemMutationStatus.ValidationFailed, Error: error);
}

public class ItemsService(AppDbContext db)
{
    /// <summary>
    /// Серверная валидация полей предмета. Границы серии берутся из БД (а не из payload),
    /// поэтому проверка надёжнее клиентской. Возвращает текст ошибки или null, если всё ок.
    /// </summary>
    private static string? ValidateItem(CreateItemDto dto, Series series) =>
        ValidateItem(dto.Nominal, dto.Currency, dto.Country, dto.Count, dto.Year, series);

    private static string? ValidateItem(UpdateItemDto dto, Series series) =>
        ValidateItem(dto.Nominal, dto.Currency, dto.Country, dto.Count, dto.Year, series);

    private static string? ValidateItem(string nominal, string currency, string country, int count, int year, Series series)
    {
        if (string.IsNullOrWhiteSpace(nominal)) return "Номинал обязателен.";
        if (string.IsNullOrWhiteSpace(currency)) return "Валюта обязательна.";
        if (string.IsNullOrWhiteSpace(country)) return "Страна обязательна.";
        if (count < 1) return "Количество должно быть не меньше 1.";

        // Год опционален (0 = не указан). Если указан и у серии известен диапазон —
        // он не должен выходить за рамки серии.
        if (year != 0 && series.YearFrom > 0 && series.YearTo > 0 && (year < series.YearFrom || year > series.YearTo))
            return $"Год выпуска должен быть в пределах серии: {series.YearFrom}–{series.YearTo}.";

        return null;
    }

    public async Task<List<ItemDto>> GetAllAsync(Guid? seriesId)
    {
        var query = db.Items.AsQueryable();

        if (seriesId.HasValue)
            query = query.Where(i => i.SeriesId == seriesId.Value);

        return await query
            .Select(i => new ItemDto(
                i.Id,
                i.CollectionId,
                i.SeriesId,
                i.Kind,
                i.Nominal,
                i.Currency,
                i.Country,
                i.Year,
                i.Condition,
                i.Count,
                i.YearFrom,
                i.YearTo,
                i.PurchasePrice,
                i.PurchaseCurrency,
                i.PurchaseDate,
                i.Notes,
                i.IsOwned,
                i.ObverseUrl,
                i.ReverseUrl))
            .ToListAsync();
    }

    public async Task<ItemMutationResult> CreateAsync(CreateItemDto dto)
    {
        var series = await db.Series.FindAsync(dto.SeriesId);
        if (series is null) return ItemMutationResult.NotFound();

        var error = ValidateItem(dto, series);
        if (error is not null) return ItemMutationResult.Invalid(error);

        var item = new Item
        {
            Id = Guid.NewGuid(),
            CollectionId = series.CollectionId,
            SeriesId = dto.SeriesId,
            Kind = dto.Kind,
            Nominal = dto.Nominal,
            Currency = dto.Currency,
            Country = dto.Country,
            Year = dto.Year,
            Condition = dto.Condition,
            Count = dto.Count,
            // Границы серии — это данные серии, не предмета: берём из БД, payload не доверяем.
            YearFrom = series.YearFrom,
            YearTo = series.YearTo,
            PurchasePrice = dto.PurchasePrice,
            PurchaseCurrency = dto.PurchaseCurrency,
            PurchaseDate = dto.PurchaseDate,
            Notes = dto.Notes,
            IsOwned = dto.IsOwned,
            ObverseUrl = dto.ObverseUrl,
            ReverseUrl = dto.ReverseUrl
        };
        db.Items.Add(item);
        await db.SaveChangesAsync();
        return ItemMutationResult.Ok(ToDto(item));
    }

    public async Task<ItemMutationResult> UpdateAsync(Guid id, UpdateItemDto dto)
    {
        var item = await db.Items.FindAsync(id);
        if (item is null) return ItemMutationResult.NotFound();

        var series = await db.Series.FindAsync(item.SeriesId);
        if (series is null) return ItemMutationResult.NotFound();

        var error = ValidateItem(dto, series);
        if (error is not null) return ItemMutationResult.Invalid(error);

        item.Kind = dto.Kind;
        item.Nominal = dto.Nominal;
        item.Currency = dto.Currency;
        item.Country = dto.Country;
        item.Year = dto.Year;
        item.Condition = dto.Condition;
        item.Count = dto.Count;
        // Границы серии менять из карточки предмета нельзя — синхронизируем из БД.
        item.YearFrom = series.YearFrom;
        item.YearTo = series.YearTo;
        item.PurchasePrice = dto.PurchasePrice;
        item.PurchaseCurrency = dto.PurchaseCurrency;
        item.PurchaseDate = dto.PurchaseDate;
        item.Notes = dto.Notes;
        item.IsOwned = dto.IsOwned;
        item.ObverseUrl = dto.ObverseUrl;
        item.ReverseUrl = dto.ReverseUrl;
        await db.SaveChangesAsync();
        return ItemMutationResult.Ok(ToDto(item));
    }

    private static ItemDto ToDto(Item item) => new(
        item.Id, item.CollectionId, item.SeriesId, item.Kind, item.Nominal, item.Currency,
        item.Country, item.Year, item.Condition, item.Count, item.YearFrom, item.YearTo,
        item.PurchasePrice, item.PurchaseCurrency, item.PurchaseDate, item.Notes, item.IsOwned,
        item.ObverseUrl, item.ReverseUrl);

    public async Task<bool> DeleteAsync(Guid id)
    {
        var item = await db.Items.FindAsync(id);
        if (item is null) return false;
        db.Items.Remove(item);
        await db.SaveChangesAsync();
        return true;
    }
}
