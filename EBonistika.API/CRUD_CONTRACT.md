# Catalog-контракт eBonistika v3

> Этот файл — единственный актуальный источник правды по модели данных и API.
> Старая версия этого файла описывала v1 (плоский `Item` без каталога) — она устарела
> и заменена целиком. `EBonistika.API/CATALOG_CONTRACT.md` (если найдёшь такой на ветке
> `bublik12340987/maz-39-reconstructing-fe`) — это более ранний, неполный черновик v2,
> тоже устарел, этот файл его заменяет.

## 0. Статус на момент написания

- Ветка: `Oldmanpitsa54/maz-35-backend-crud`.
- Бэк (Entities/DTO/Services/Controllers/DI) переписан под v3, **`dotnet build` проходит чисто**
  (0 warnings, 0 errors).
- **EF-миграция сгенерирована** — `Migrations/20260815142447_InitialCreateV3.cs`.
  Старые файлы миграций (`InitialCreate`, `AddCreatedAtAndIsOwned`,
  `AppDbContextModelSnapshot`) удалены — модель настолько разошлась с v1 (новые таблицы
  Country/Edition, Series/Item пересобраны), что решили сквошнуть в одну свежую
  `InitialCreateV3` вместо инкрементальной миграции. Данных в проде/staging нет, сид
  пересобирается заново — это осознанное решение, не забытый шаг.
  Проверил файл миграции глазами: таблицы/FK/каскады (Restrict на каталог, Cascade
  Items→Collections) и `InsertData` для сида — всё соответствует модели.
- Раньше генерация падала: `dotnet-ef` (net8.0 tool) не мог стартовать, т.к. в системе
  стоит `Microsoft.AspNetCore.App 10.0.10`, а нужен был `8.0.x`. Пофиксили добавлением
  `<RollForward>LatestMajor</RollForward>` в `EBonistika.API.csproj` — теперь net8.0-тулза
  стартует на 10.0.x рантайме, `dotnet build`/`dotnet ef` работают.
- **`dotnet ef database update` НЕ выполнялся** — в этом окружении нет доступного Docker
  (`docker` не найден в PATH, порт 5432 не отвечает), поднять Postgres и применить
  миграцию отсюда не вышло. Нужно на машине с поднятым `docker-compose up` (см.
  `docker-compose.yml` в корне) прогнать `dotnet ef database update`, затем проверить
  через Swagger.
- **Ничего не закоммичено** — все изменения лежат в рабочем дереве на этой ветке.
- **Фронт НЕ тронут** — весь CRUD UI (`frontend/src/`) всё ещё написан под v1-контракт
  и сейчас не соберётся/не заработает против нового API. Что именно сломано и что
  делать — раздел 5.

---

## 1. Модель (Entities/*.cs — уже в коде)

Иерархия: `Country → Series → Edition` — общий каталог, не привязан к коллекциям.
`Collection → Item` — личные данные пользователя, `Item` ссылается на `Edition`.

### `Country` — справочник стран
```csharp
Guid Id
string Name                    // "Украина"
→ ICollection<Series> Series
```

### `Series` — серия/дизайн-поколение ("Кравчук", "Николай II")
```csharp
Guid Id
Guid CountryId                 // FK → Country
string Name
string Kind                    // "coin" | "banknote" — для фильтрации/рендера
int YearFrom
int YearTo                     // диапазон серии, СПРАВОЧНЫЙ — не валидируется
                                // против Edition.YearPrinted (осознанно, см. раздел 6)
→ Country Country
→ ICollection<Edition> Editions
```

### `Edition` — абстрактный вид денежной единицы ("10 гривен серии Кравчука, 1992")
```csharp
Guid Id
Guid SeriesId                  // FK → Series
string Value                   // номинал строкой: "10", "1/2"
string Currency                // "гривна"
int YearPrinted                 // ТОЧНЫЙ год печати/чеканки этого выпуска
string? ObverseUrl              // фото — общее для всех физических экземпляров
string? ReverseUrl
→ Series Series
→ ICollection<Item> Items
```
Дубли `(SeriesId, Value, Currency, YearPrinted)` не допускаются — проверка в
`EditionsService` перед create/update (app-level, не DB constraint), см. раздел 6.

### `Item` — конкретный физический экземпляр в коллекции
```csharp
Guid Id
Guid CollectionId              // FK → Collection, шлётся явно в теле запроса
Guid EditionId                 // FK → Edition
string Condition                // XF/VF/UNC... состояние ИМЕННО этого экземпляра
bool IsOwned                    // true = владею, false = вишлист
DateTimeOffset? PurchaseDate
decimal? PurchasePrice
string? PurchaseCurrency
string? Comment                 // личная заметка (было Notes)
→ Collection Collection
→ Edition Edition
```
Без `Count` — один физический предмет = одна строка `Item`, дубликаты = отдельные строки.

### `Collection` — без изменений по сути
```csharp
Guid Id
string Name
DateTimeOffset CreatedAt
→ ICollection<Item> Items
```

### Каскады удаления (`AppDbContext.OnModelCreating`)
- `Collection → Item`: **Cascade** (свои данные, удаление коллекции чистит её предметы).
- `Country → Series`, `Series → Edition`, `Edition → Item`: **Restrict** — каталог общий,
  нельзя удалить справочник, на который кто-то ссылается. Сервисы (`CountriesService`,
  `SeriesService`, `EditionsService`) сами проверяют зависимые записи перед удалением
  и возвращают `DeleteStatus.InUse` → контроллер отдаёт `409 Conflict`.

---

## 2. DTO и эндпоинты (как реализовано в коде сейчас)

### Countries — `Controllers/CountriesController.cs`
```csharp
public record CountryDto(Guid Id, string Name);
public record CreateCountryDto(string Name);
public record UpdateCountryDto(string Name);
```
| Метод | Маршрут | Тело | Ответ |
|---|---|---|---|
| GET | `/api/countries` | — | `200 CountryDto[]` |
| GET | `/api/countries/{id}` | — | `200 CountryDto` / `404` |
| POST | `/api/countries` | `CreateCountryDto` | `201 CountryDto` |
| PUT | `/api/countries/{id}` | `UpdateCountryDto` | `200 CountryDto` / `404` |
| DELETE | `/api/countries/{id}` | — | `204` / `404` / `409` (есть серии) |

### Series — `Controllers/SeriesController.cs`
```csharp
public record SeriesDto(Guid Id, Guid CountryId, string CountryName, string Name, string Kind, int YearFrom, int YearTo, int EditionCount);
public record CreateSeriesDto(Guid CountryId, string Name, string Kind, int YearFrom, int YearTo);
public record UpdateSeriesDto(string Name, string Kind, int YearFrom, int YearTo); // CountryId неизменяем
```
| Метод | Маршрут | Тело | Ответ |
|---|---|---|---|
| GET | `/api/series?countryId=..` | — | `200 SeriesDto[]` (фильтр опционален) |
| GET | `/api/series/{id}` | — | `200 SeriesDto` / `404` |
| POST | `/api/series` | `CreateSeriesDto` | `201` / `404` (нет такой Country) |
| PUT | `/api/series/{id}` | `UpdateSeriesDto` | `200` / `404` |
| DELETE | `/api/series/{id}` | — | `204` / `404` / `409` (есть выпуски) |

### Editions — `Controllers/EditionsController.cs`
```csharp
public record EditionDto(Guid Id, Guid SeriesId, string SeriesName, Guid CountryId, string CountryName,
                          string Value, string Currency, int YearPrinted,
                          string? ObverseUrl, string? ReverseUrl, int ItemCount);
public record CreateEditionDto(Guid SeriesId, string Value, string Currency, int YearPrinted, string? ObverseUrl, string? ReverseUrl);
public record UpdateEditionDto(string Value, string Currency, int YearPrinted, string? ObverseUrl, string? ReverseUrl); // SeriesId неизменяем
```
| Метод | Маршрут | Тело | Ответ |
|---|---|---|---|
| GET | `/api/editions?seriesId=..` | — | `200 EditionDto[]` |
| GET | `/api/editions/{id}` | — | `200 EditionDto` / `404` |
| POST | `/api/editions` | `CreateEditionDto` | `201` / `404` (нет Series) / `400` (дубль) |
| PUT | `/api/editions/{id}` | `UpdateEditionDto` | `200` / `404` / `400` (дубль) |
| DELETE | `/api/editions/{id}` | — | `204` / `404` / `409` (есть предметы) |

### Items — `Controllers/ItemsController.cs`
```csharp
public record ItemDto(Guid Id, Guid CollectionId, EditionDto Edition, string Condition, bool IsOwned,
                       DateTimeOffset? PurchaseDate, decimal? PurchasePrice, string? PurchaseCurrency, string? Comment);
public record CreateItemDto(Guid CollectionId, Guid EditionId, string Condition, bool IsOwned,
                             DateTimeOffset? PurchaseDate, decimal? PurchasePrice, string? PurchaseCurrency, string? Comment);
public record UpdateItemDto(string Condition, bool IsOwned,
                             DateTimeOffset? PurchaseDate, decimal? PurchasePrice, string? PurchaseCurrency, string? Comment);
                             // CollectionId / EditionId неизменяемы
```
| Метод | Маршрут | Тело | Ответ |
|---|---|---|---|
| GET | `/api/items?collectionId=..&seriesId=..` | — | `200 ItemDto[]` (оба фильтра опциональны; `seriesId` — джойн через `Edition`, у `Item` нет прямого FK на `Series`) |
| GET | `/api/items/{id}` | — | `200 ItemDto` / `404` |
| POST | `/api/items` | `CreateItemDto` | `201` / `404` (нет Collection или Edition) |
| PUT | `/api/items/{id}` | `UpdateItemDto` | `200` / `404` |
| DELETE | `/api/items/{id}` | — | `204` / `404` |

### Collections — drill-down эндпоинт добавлен
```csharp
public record CollectionDto(Guid Id, string Name, DateTimeOffset CreatedAt); // без изменений
```
| Метод | Маршрут | Тело | Ответ |
|---|---|---|---|
| GET | `/api/collections` | — | `200 CollectionDto[]` |
| GET | `/api/collections/{id}` | — | `200 CollectionDto` / `404` |
| **GET** | **`/api/collections/{id}/series`** | — | `200 SeriesDto[]` — **НОВОЕ.** Серии, реально представленные предметами ЭТОЙ коллекции (не листинг всего каталога). Это и есть механика для UI "Коллекция → Серии → Предметы": сначала этот запрос строит список серий, при клике на серию — `GET /api/items?collectionId=..&seriesId=..`. |
| POST/PUT/DELETE | `/api/collections[/{id}]` | — | без изменений с v1 |

---

## 3. Что нужно доделать на бэке (следующему, кто продолжит)

1. Поднять БД (`docker-compose up` в корне репо) и прогнать `dotnet ef database update` —
   миграция `InitialCreateV3` уже сгенерирована, осталось применить.
2. Прогнать через Swagger: создать Country → Series → Edition → Item вручную, проверить
   что дубль-проверка на Edition действительно даёт `400`, а удаление занятого Country/Series/Edition — `409`.
3. Закоммитить (включая `RollForward` в `.csproj` — без него `dotnet ef` не соберёт
   миграцию на машине с рантаймом новее net8.0).

---

## 4. Что нужно сделать на фронте

Фронт (`frontend/src/`) целиком написан под v1-контракт (плоский `Item` с `nominal/currency/
country/year` прямо на нём, `Series.collectionId`). Всё, что ниже, сейчас не соответствует
новому API и требует переписывания, не косметики.

### 4.1 Типы (`frontend/src/types/`)
- **`item.ts`** — переписать. Было: `seriesId, kind, nominal, currency, country, year,
  yearFrom, yearTo, count, notes`. Стало: `collectionId, edition: Edition, condition,
  isOwned, purchaseDate, purchasePrice, purchaseCurrency, comment`.
- **`series.ts`** — переписать. Было: `collectionId, itemCount`. Стало: `countryId,
  countryName, kind, yearFrom, yearTo, editionCount`. `collectionId` пропадает — серия
  больше не принадлежит коллекции.
- **`country.ts`** — новый файл: `{ id, name }`.
- **`edition.ts`** — новый файл: `{ id, seriesId, seriesName, countryId, countryName,
  value, currency, yearPrinted, obverseUrl, reverseUrl, itemCount }`.

### 4.2 API-клиенты (`frontend/src/lib/api/`)
- **`items.ts`** — переписать `CreateItemInput`/`UpdateItemInput` под новый `CreateItemDto`/
  `UpdateItemDto` (раздел 2). `fetchItemsBySeries` → нужно `fetchItems(collectionId,
  seriesId?)`, дергающий `/items?collectionId=..&seriesId=..`.
- **`series.ts`** — `fetchSeriesByCollection` теперь должен дергать **новый** эндпоинт
  `GET /collections/{id}/series` (не `/series?collectionId=..` — так на бэке больше не
  фильтруется). Create/Update под новый `CreateSeriesDto`/`UpdateSeriesDto` (`countryId`
  вместо `collectionId`).
- **`countries.ts`** — новый файл, CRUD как у `collections.ts`.
- **`editions.ts`** — новый файл, CRUD-обёртка над `/api/editions`.

### 4.3 Компоненты
- **`ItemFormModal.tsx`** — самое большое изменение. Раньше форма создания предмета
  сама содержала поля nominal/currency/country/year — теперь это поля `Edition`, а не
  `Item`. Нужен новый флоу: юзер либо **выбирает существующий Edition** (поиск/список
  по стране→серии), либо **создаёт новый** (Country → Series → Edition, каскадные
  дропдауны/модалки), и только после этого заполняет личные поля самого `Item`
  (Condition/IsOwned/PurchaseDate/PurchasePrice/Comment). Это по факту новый флоу,
  а не правка существующего.
- **`ItemCard.tsx`** — вывод полей: `item.nominal` → `item.edition.value`,
  `item.currency` → `item.edition.currency`, `item.country`/`item.year` →
  `item.edition.countryName`/`item.edition.yearPrinted`, `item.notes` → `item.comment`.
- **`SeriesFormModal.tsx`** / **`SeriesList.tsx`** — под новый `SeriesDto` (countryId
  вместо collectionId, добавить выбор `Kind` и `Country` при создании).
- **`FiltersBlock.tsx`** — если фильтрует по старым каталожным полям Item — переехать
  на поля `edition.*`.

### 4.4 Роутинг — **не трогать**
`/collections/[id]/series/[seriesId]/items/[itemId]` — URL-паттерн переживает как есть,
он не завязан на форму данных. `series/[seriesId]/page.tsx` теперь получает список
предметов через `GET /items?collectionId=..&seriesId=..`, а не через старый
`GET /items?seriesId=..` без `collectionId`.

### 4.5 Новое, чего раньше не было
Нужен минимальный UI для выбора/создания **Country** и **Edition** — без него нельзя
создать `Item` (обязателен `EditionId`). Раньше этого шага не было вообще, все каталожные
поля вводились инлайн в форме предмета.

---

## 5. Ключевые решения, принятые в обсуждении (чтобы не переспрашивать заново)

- `Series`/`Country` — полноценные сущности с `Id`, не строки (нужно для надёжной
  фильтрации/группировки и для UI "Коллекция → Серии → Предметы").
- `Series` НЕ хранит `CollectionId` — это общий каталог, не контейнер коллекции.
  Список "серии внутри коллекции" считается через join `Item → Edition → Series`
  (`GET /collections/{id}/series`), а не прямым листингом таблицы `Series`.
- Фото аверса/реверса — на `Edition`, не на `Item` (дизайн общий для всех экземпляров).
- `Item.Count` убран — один физический экземпляр = одна строка.
- `YearFrom/YearTo` серии — справочные, НЕ валидируются против `Edition.YearPrinted`
  (в v1 такая валидация была, в v3 её намеренно убрали).
- Дубли `Edition` (`SeriesId, Value, Currency, YearPrinted`) проверяются в
  `EditionsService` перед create/update, а не DB unique constraint — при совпадении
  `400 ValidationFailed`.
- Удаление занятых каталожных сущностей (`Country`/`Series`/`Edition`) блокируется
  (`409`), пока есть зависимые записи — каталог общий, нельзя молча сломать чужие ссылки.
