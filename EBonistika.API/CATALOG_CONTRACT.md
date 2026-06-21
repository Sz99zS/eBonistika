# Catalog-контракт eBonistika v2 (ТЗ для бэка, maz-39)

> **Это breaking-ремодель** относительно `CRUD_CONTRACT.md`. Вводим общий **каталог**
> (справочник, не привязанный к коллекции): `Country → Series → Nominal`.
> Личные данные пользователя переезжают на тонкий `Item`, который ссылается на `Nominal`.
>
> Статус: **черновик на согласование**. Фронт (FE-2 и далее) пишется под эту форму;
> правки в модель — здесь, до начала реализации бэка.

## 0. Сдвиг модели

| Было (v1, плоско)                              | Стало (v2, каталог)                          |
|------------------------------------------------|----------------------------------------------|
| `Series.CollectionId` — серия внутри коллекции | `Series.CountryId` — серия в справочнике страны, общая |
| `nominal/currency/country/year` строками на `Item` | отдельная сущность `Nominal`             |
| страны нет                                     | справочник `Country` (с `Id`)                |
| `Item` тащит все каталожные поля               | `Item = личное + nominalId`                  |

## 1. Новые/изменённые сущности

```csharp
public class Country {            // НОВОЕ — справочник
    public Guid Id { get; set; }
    public string Name { get; set; }      // уникально, Trim, не пусто
}

public class Series {             // CollectionId УБРАН, добавлен CountryId
    public Guid Id { get; set; }
    public Guid CountryId { get; set; }
    public string Name { get; set; }
    public string Kind { get; set; }      // "coin" | "banknote"  ← ⚠️ review-точка
    public int YearFrom { get; set; }
    public int YearTo { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}

public class Nominal {            // НОВОЕ
    public Guid Id { get; set; }
    public Guid SeriesId { get; set; }
    public string Value { get; set; }     // "10", "1/2" и т.п.
    public string Currency { get; set; }  // "Рубль"
    public int Year { get; set; }
}

public class Item {              // тонкий, только личное + ссылка на каталог
    public Guid Id { get; set; }
    public Guid CollectionId { get; set; }
    public Guid NominalId { get; set; }
    public bool IsOwned { get; set; }
    public string Condition { get; set; }
    public int Count { get; set; }
    public string Comment { get; set; }   // ← было Notes
    public decimal? PurchasePrice { get; set; }
    public string? PurchaseCurrency { get; set; }
    public DateTimeOffset? PurchaseDate { get; set; }
    public string? ObverseUrl { get; set; }   // фото — FE-6
    public string? ReverseUrl { get; set; }
}
```

## 2. Выходные DTO

```csharp
public record CountryDto(Guid Id, string Name);

public record SeriesDto(Guid Id, Guid CountryId, string CountryName,
                        string Name, string Kind, int YearFrom, int YearTo, int NominalCount);

// Nominal отдаёт «развёрнутый» каталог — фронт показывает страну/серию без доп. запросов
public record NominalDto(Guid Id, Guid SeriesId, string SeriesName,
                         Guid CountryId, string CountryName,
                         string Value, string Currency, int Year);

public record ItemDto(Guid Id, Guid CollectionId, NominalDto Nominal,
                      bool IsOwned, string Condition, int Count, string Comment,
                      decimal? PurchasePrice, string? PurchaseCurrency, DateTimeOffset? PurchaseDate,
                      string? ObverseUrl, string? ReverseUrl);
```

## 3. Эндпоинты

### Каталог (общий справочник)

| Метод | Маршрут                                    | Тело                                                                          | Ответ              |
|-------|--------------------------------------------|-------------------------------------------------------------------------------|--------------------|
| GET   | `/api/catalog/countries`                   | —                                                                             | `200 CountryDto[]` |
| GET   | `/api/catalog/series?countryId=..`         | —                                                                             | `200 SeriesDto[]` (фильтр опционален) |
| POST  | `/api/catalog/series`                      | `CreateSeriesDto { Guid CountryId, string Name, string Kind, int YearFrom, int YearTo }` | `201 SeriesDto`    |
| GET   | `/api/catalog/nominals?seriesId=..&countryId=..` | —                                                                       | `200 NominalDto[]` (оба фильтра опциональны) |
| POST  | `/api/catalog/nominals`                    | `CreateNominalDto { Guid SeriesId, string Value, string Currency, int Year }` | `201 NominalDto`   |

### Items (личное, в коллекции)

| Метод  | Маршрут                       | Тело                                                                                                                                                   | Ответ              |
|--------|-------------------------------|--------------------------------------------------------------------------------------------------------------------------------------------------------|--------------------|
| GET    | `/api/items?collectionId=..`  | —                                                                                                                                                      | `200 ItemDto[]`    |
| POST   | `/api/items`                  | `CreateItemDto { Guid CollectionId, Guid NominalId, bool IsOwned, string Condition, int Count, string Comment, decimal? PurchasePrice, string? PurchaseCurrency, DateTimeOffset? PurchaseDate }` | `201 ItemDto`      |
| PUT    | `/api/items/{id}`             | `UpdateItemDto` (без `CollectionId`/`NominalId`)                                                                                                        | `200 ItemDto` / `404` |
| DELETE | `/api/items/{id}`             | —                                                                                                                                                      | `204` / `404`      |

> Item теперь читается по `collectionId` (не по `seriesId`). POST: проверить, что `NominalId`
> существует → иначе `400`. `CollectionId` берётся из тела (item принадлежит коллекции напрямую).

## 4. Открытые точки на ревью (нужно решение)

1. **`Kind` (монета/банкнота)** — кладу на `Series`. Альтернатива: на `Nominal` или на `Country`.
   На серии логичнее всего (серия = монеты ИЛИ банкноты).
2. **Создание `Country` «на лету»** — в плане FE-2 модалок только две (Series, Nominal),
   страна — фикс. справочник. POST на страны **не закладываю**. Ок?
3. **Миграция данных** — у текущих `Item` каталожные поля строками; их надо разнести в
   `Country/Series/Nominal`. Предлагаю в dev просто **пересоздать сид** (не писать data-migration). Ок?
4. **Каскад удаления** — удаление `Country`/`Series`/`Nominal` из каталога: блокировать, если есть
   зависимые `Item`? (каталог общий — удалять справочник, который кто-то использует, опасно).
   Удаление каталога — вне FE-2, флажок на будущее.

---

## 5. Контрольный список для бэка

- [ ] Сущности: `Country` (новая), `Nominal` (новая); `Series` — убрать `CollectionId`, добавить `CountryId` + `Kind`.
- [ ] `Item` — переделать: убрать каталожные поля, добавить `NominalId`, `Comment` (вместо `Notes`).
- [ ] Миграция + пересоздание сида (см. п.4.3).
- [ ] DTO: `CountryDto`, `SeriesDto` (+CountryName/Kind/NominalCount), `NominalDto` (развёрнутый), `ItemDto` (с вложенным `NominalDto`).
- [ ] Input-DTO: `CreateSeriesDto`, `CreateNominalDto`, `Create/UpdateItemDto`.
- [ ] Контроллеры: `CatalogController` (countries/series/nominals), переписать `ItemsController` под `collectionId` + `nominalId`.
- [ ] Валидация: `Name`/`Value` Trim+непусто; существование `CountryId`/`SeriesId`/`NominalId`.
- [ ] Проверка через Swagger и прогон против фронта.
