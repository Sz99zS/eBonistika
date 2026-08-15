using EBonistika.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace EBonistika.API.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Collection> Collections => Set<Collection>();
    public DbSet<Country> Countries => Set<Country>();
    public DbSet<Series> Series => Set<Series>();
    public DbSet<Edition> Editions => Set<Edition>();
    public DbSet<Item> Items => Set<Item>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Collection>(e =>
        {
            e.HasKey(c => c.Id);
            e.HasMany(c => c.Items)
             .WithOne(i => i.Collection)
             .HasForeignKey(i => i.CollectionId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Country>(e =>
        {
            e.HasKey(c => c.Id);
            e.HasMany(c => c.Series)
             .WithOne(s => s.Country)
             .HasForeignKey(s => s.CountryId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Series>(e =>
        {
            e.HasKey(s => s.Id);
            e.HasMany(s => s.Editions)
             .WithOne(ed => ed.Series)
             .HasForeignKey(ed => ed.SeriesId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Edition>(e =>
        {
            e.HasKey(ed => ed.Id);
            e.HasMany(ed => ed.Items)
             .WithOne(i => i.Edition)
             .HasForeignKey(i => i.EditionId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Item>(e =>
        {
            e.HasKey(i => i.Id);
            e.Property(i => i.PurchasePrice).HasColumnType("numeric(18,2)");
        });

        // ── Seed data ──────────────────────────────────────────────────────────
        // Каталог (Country/Series/Edition) общий, не привязан к коллекциям.
        // Item — личный экземпляр в конкретной коллекции, ссылается на Edition.

        var col1 = Guid.Parse("11111111-0000-0000-0000-000000000001");
        var col2 = Guid.Parse("22222222-0000-0000-0000-000000000002");
        var col3 = Guid.Parse("33333333-0000-0000-0000-000000000003");

        modelBuilder.Entity<Collection>().HasData(
            new Collection { Id = col1, Name = "Монеты Российской Империи" },
            new Collection { Id = col2, Name = "Советские монеты 1921–1991" },
            new Collection { Id = col3, Name = "Современная Россия 1992–2025" }
        );

        var cRusEmpire = Guid.Parse("c1000001-0000-0000-0000-000000000000");
        var cUssr      = Guid.Parse("c2000001-0000-0000-0000-000000000000");
        var cRussia    = Guid.Parse("c3000001-0000-0000-0000-000000000000");

        modelBuilder.Entity<Country>().HasData(
            new Country { Id = cRusEmpire, Name = "Российская Империя" },
            new Country { Id = cUssr,      Name = "СССР" },
            new Country { Id = cRussia,    Name = "Россия" }
        );

        var sPavelI      = Guid.Parse("aaa10001-0000-0000-0000-000000000000");
        var sNikolayII   = Guid.Parse("aaa10002-0000-0000-0000-000000000000");
        var sSovietEarly = Guid.Parse("aaa20001-0000-0000-0000-000000000000");
        var sReform1961  = Guid.Parse("aaa20002-0000-0000-0000-000000000000");
        var sJubilee     = Guid.Parse("aaa20003-0000-0000-0000-000000000000");
        var sYeltsin     = Guid.Parse("aaa30001-0000-0000-0000-000000000000");
        var sPostReform  = Guid.Parse("aaa30002-0000-0000-0000-000000000000");

        modelBuilder.Entity<Series>().HasData(
            new Series { Id = sPavelI,      CountryId = cRusEmpire, Name = "Павел I",                 Kind = "coin", YearFrom = 1796, YearTo = 1801 },
            new Series { Id = sNikolayII,   CountryId = cRusEmpire, Name = "Николай II",               Kind = "coin", YearFrom = 1894, YearTo = 1917 },
            new Series { Id = sSovietEarly, CountryId = cUssr,      Name = "Ранние советские монеты", Kind = "coin", YearFrom = 1921, YearTo = 1957 },
            new Series { Id = sReform1961,  CountryId = cUssr,      Name = "После реформы 1961",       Kind = "coin", YearFrom = 1961, YearTo = 1991 },
            new Series { Id = sJubilee,     CountryId = cUssr,      Name = "Юбилейные рубли",          Kind = "coin", YearFrom = 1965, YearTo = 1991 },
            new Series { Id = sYeltsin,     CountryId = cRussia,    Name = "Ельцинская эпоха",         Kind = "coin", YearFrom = 1992, YearTo = 1998 },
            new Series { Id = sPostReform,  CountryId = cRussia,    Name = "После деноминации",        Kind = "coin", YearFrom = 1998, YearTo = 2014 }
        );

        // Edition — абстрактный вид ("10 гривен серии Кравчука"), Item — конкретный экземпляр.
        var ePavelI1  = Guid.Parse("e1000001-0000-0000-0000-000000000000");
        var ePavelI2  = Guid.Parse("e1000002-0000-0000-0000-000000000000");
        var ePavelI3  = Guid.Parse("e1000003-0000-0000-0000-000000000000");
        var eNikII1   = Guid.Parse("e1000004-0000-0000-0000-000000000000");
        var eNikII2   = Guid.Parse("e1000005-0000-0000-0000-000000000000");
        var eNikII3   = Guid.Parse("e1000006-0000-0000-0000-000000000000");
        var eSov1     = Guid.Parse("e2000001-0000-0000-0000-000000000000");
        var eSov2     = Guid.Parse("e2000002-0000-0000-0000-000000000000");
        var eSov3     = Guid.Parse("e2000003-0000-0000-0000-000000000000");
        var eSov4     = Guid.Parse("e2000004-0000-0000-0000-000000000000");
        var eRef1     = Guid.Parse("e2000005-0000-0000-0000-000000000000");
        var eRef2     = Guid.Parse("e2000006-0000-0000-0000-000000000000");
        var eRef3     = Guid.Parse("e2000007-0000-0000-0000-000000000000");
        var eJub1     = Guid.Parse("e2000008-0000-0000-0000-000000000000");
        var eJub2     = Guid.Parse("e2000009-0000-0000-0000-000000000000");
        var eJub3     = Guid.Parse("e2000010-0000-0000-0000-000000000000");
        var eYel1     = Guid.Parse("e3000001-0000-0000-0000-000000000000");
        var eYel2     = Guid.Parse("e3000002-0000-0000-0000-000000000000");
        var eYel3     = Guid.Parse("e3000003-0000-0000-0000-000000000000");
        var ePost1    = Guid.Parse("e3000004-0000-0000-0000-000000000000");
        var ePost2    = Guid.Parse("e3000005-0000-0000-0000-000000000000");
        var ePost3    = Guid.Parse("e3000006-0000-0000-0000-000000000000");

        modelBuilder.Entity<Edition>().HasData(
            new Edition { Id = ePavelI1, SeriesId = sPavelI,      Value = "1",   Currency = "Рубль",   YearPrinted = 1797 },
            new Edition { Id = ePavelI2, SeriesId = sPavelI,      Value = "5",   Currency = "Рубль",   YearPrinted = 1799 },
            new Edition { Id = ePavelI3, SeriesId = sPavelI,      Value = "10",  Currency = "Рубль",   YearPrinted = 1801 },
            new Edition { Id = eNikII1,  SeriesId = sNikolayII,   Value = "10",  Currency = "Копейка", YearPrinted = 1895 },
            new Edition { Id = eNikII2,  SeriesId = sNikolayII,   Value = "1",   Currency = "Рубль",   YearPrinted = 1901 },
            new Edition { Id = eNikII3,  SeriesId = sNikolayII,   Value = "50",  Currency = "Копейка", YearPrinted = 1913 },
            new Edition { Id = eSov1,    SeriesId = sSovietEarly, Value = "1",   Currency = "Копейка", YearPrinted = 1924 },
            new Edition { Id = eSov2,    SeriesId = sSovietEarly, Value = "3",   Currency = "Копейки", YearPrinted = 1931 },
            new Edition { Id = eSov3,    SeriesId = sSovietEarly, Value = "20",  Currency = "Копеек",  YearPrinted = 1943 },
            new Edition { Id = eSov4,    SeriesId = sSovietEarly, Value = "50",  Currency = "Копеек",  YearPrinted = 1925 },
            new Edition { Id = eRef1,    SeriesId = sReform1961,  Value = "1",   Currency = "Копейка", YearPrinted = 1961 },
            new Edition { Id = eRef2,    SeriesId = sReform1961,  Value = "10",  Currency = "Копеек",  YearPrinted = 1974 },
            new Edition { Id = eRef3,    SeriesId = sReform1961,  Value = "1",   Currency = "Рубль",   YearPrinted = 1988 },
            new Edition { Id = eJub1,    SeriesId = sJubilee,     Value = "1",   Currency = "Рубль",   YearPrinted = 1965 },
            new Edition { Id = eJub2,    SeriesId = sJubilee,     Value = "1",   Currency = "Рубль",   YearPrinted = 1970 },
            new Edition { Id = eJub3,    SeriesId = sJubilee,     Value = "1",   Currency = "Рубль",   YearPrinted = 1980 },
            new Edition { Id = eYel1,    SeriesId = sYeltsin,     Value = "1",   Currency = "Рубль",   YearPrinted = 1992 },
            new Edition { Id = eYel2,    SeriesId = sYeltsin,     Value = "50",  Currency = "Рублей",  YearPrinted = 1993 },
            new Edition { Id = eYel3,    SeriesId = sYeltsin,     Value = "500", Currency = "Рублей",  YearPrinted = 1995 },
            new Edition { Id = ePost1,   SeriesId = sPostReform,  Value = "1",   Currency = "Рубль",   YearPrinted = 1998 },
            new Edition { Id = ePost2,   SeriesId = sPostReform,  Value = "2",   Currency = "Рубля",   YearPrinted = 2001 },
            new Edition { Id = ePost3,   SeriesId = sPostReform,  Value = "10",  Currency = "Рублей",  YearPrinted = 2009 }
        );

        modelBuilder.Entity<Item>().HasData(
            new Item { Id = Guid.Parse("b1000001-0000-0000-0000-000000000000"), CollectionId = col1, EditionId = ePavelI1, IsOwned = true, Condition = "XF",  PurchasePrice =  8500m, PurchaseCurrency = "RUB", PurchaseDate = new DateTimeOffset(2025, 3, 10, 0, 0, 0, TimeSpan.Zero), Comment = "Куплена на аукционе, оригинальная патина, без следов чистки." },
            new Item { Id = Guid.Parse("b1000002-0000-0000-0000-000000000000"), CollectionId = col1, EditionId = ePavelI2, IsOwned = true, Condition = "VF",  PurchasePrice = 12000m, PurchaseCurrency = "RUB", PurchaseDate = new DateTimeOffset(2025, 5, 22, 0, 0, 0, TimeSpan.Zero) },
            new Item { Id = Guid.Parse("b1000003-0000-0000-0000-000000000000"), CollectionId = col1, EditionId = ePavelI3, IsOwned = true, Condition = "AU",  PurchasePrice = 45000m, PurchaseCurrency = "RUB", PurchaseDate = new DateTimeOffset(2025, 9,  1, 0, 0, 0, TimeSpan.Zero), Comment = "Редкий год чеканки." },
            new Item { Id = Guid.Parse("b1000004-0000-0000-0000-000000000000"), CollectionId = col1, EditionId = eNikII1,  IsOwned = true, Condition = "VF",  PurchasePrice =  2200m, PurchaseCurrency = "RUB", PurchaseDate = new DateTimeOffset(2024, 11, 5, 0, 0, 0, TimeSpan.Zero) },
            new Item { Id = Guid.Parse("b1000005-0000-0000-0000-000000000000"), CollectionId = col1, EditionId = eNikII2,  IsOwned = true, Condition = "XF",  PurchasePrice =  9800m, PurchaseCurrency = "RUB", PurchaseDate = new DateTimeOffset(2025, 1, 15, 0, 0, 0, TimeSpan.Zero), Comment = "Хранится в холдере PCGS." },
            new Item { Id = Guid.Parse("b1000006-0000-0000-0000-000000000000"), CollectionId = col1, EditionId = eNikII3,  IsOwned = true, Condition = "UNC", PurchasePrice = 15000m, PurchaseCurrency = "RUB", PurchaseDate = new DateTimeOffset(2025, 7, 30, 0, 0, 0, TimeSpan.Zero), Comment = "300-летие дома Романовых." },
            new Item { Id = Guid.Parse("b2000001-0000-0000-0000-000000000000"), CollectionId = col2, EditionId = eSov1,    IsOwned = true, Condition = "VF",  PurchasePrice =   350m, PurchaseCurrency = "RUB", PurchaseDate = new DateTimeOffset(2025, 2, 10, 0, 0, 0, TimeSpan.Zero), Comment = "Куплена на аукционе, оригинальная патина, без следов чистки. Хранится в холдере PCGS." },
            new Item { Id = Guid.Parse("b2000002-0000-0000-0000-000000000000"), CollectionId = col2, EditionId = eSov2,    IsOwned = true, Condition = "XF",  PurchasePrice =   700m, PurchaseCurrency = "RUB", PurchaseDate = new DateTimeOffset(2025, 4, 18, 0, 0, 0, TimeSpan.Zero) },
            new Item { Id = Guid.Parse("b2000003-0000-0000-0000-000000000000"), CollectionId = col2, EditionId = eSov3,    IsOwned = true, Condition = "AU",  PurchasePrice =  1200m, PurchaseCurrency = "RUB", PurchaseDate = new DateTimeOffset(2025, 6, 5,  0, 0, 0, TimeSpan.Zero), Comment = "Военная чеканка." },
            new Item { Id = Guid.Parse("b2000004-0000-0000-0000-000000000000"), CollectionId = col2, EditionId = eSov4,    IsOwned = true, Condition = "VG",  PurchasePrice =  2500m, PurchaseCurrency = "RUB", PurchaseDate = new DateTimeOffset(2025, 8, 20, 0, 0, 0, TimeSpan.Zero) },
            new Item { Id = Guid.Parse("b2000005-0000-0000-0000-000000000000"), CollectionId = col2, EditionId = eRef1,    IsOwned = true, Condition = "UNC", PurchasePrice =   120m, PurchaseCurrency = "RUB", PurchaseDate = new DateTimeOffset(2025, 1, 8,  0, 0, 0, TimeSpan.Zero) },
            new Item { Id = Guid.Parse("b2000006-0000-0000-0000-000000000000"), CollectionId = col2, EditionId = eRef2,    IsOwned = true, Condition = "XF",  PurchasePrice =   180m, PurchaseCurrency = "RUB", PurchaseDate = new DateTimeOffset(2025, 3, 25, 0, 0, 0, TimeSpan.Zero) },
            new Item { Id = Guid.Parse("b2000007-0000-0000-0000-000000000000"), CollectionId = col2, EditionId = eRef3,    IsOwned = true, Condition = "AU",  PurchasePrice =   340m, PurchaseCurrency = "RUB", PurchaseDate = new DateTimeOffset(2025, 5, 12, 0, 0, 0, TimeSpan.Zero), Comment = "Последние годы СССР." },
            new Item { Id = Guid.Parse("b2000008-0000-0000-0000-000000000000"), CollectionId = col2, EditionId = eJub1,    IsOwned = true, Condition = "XF",  PurchasePrice =  1800m, PurchaseCurrency = "RUB", PurchaseDate = new DateTimeOffset(2024, 12, 10, 0, 0, 0, TimeSpan.Zero), Comment = "20 лет Победы." },
            new Item { Id = Guid.Parse("b2000009-0000-0000-0000-000000000000"), CollectionId = col2, EditionId = eJub2,    IsOwned = true, Condition = "AU",  PurchasePrice =  2400m, PurchaseCurrency = "RUB", PurchaseDate = new DateTimeOffset(2025, 2, 28, 0, 0, 0, TimeSpan.Zero), Comment = "100 лет со дня рождения Ленина." },
            new Item { Id = Guid.Parse("b2000010-0000-0000-0000-000000000000"), CollectionId = col2, EditionId = eJub3,    IsOwned = true, Condition = "UNC", PurchasePrice =  3200m, PurchaseCurrency = "RUB", PurchaseDate = new DateTimeOffset(2025, 6, 15, 0, 0, 0, TimeSpan.Zero), Comment = "Олимпийские игры Москва-1980." },
            new Item { Id = Guid.Parse("b3000001-0000-0000-0000-000000000000"), CollectionId = col3, EditionId = eYel1,    IsOwned = true, Condition = "VF",  PurchasePrice =    95m, PurchaseCurrency = "RUB", PurchaseDate = new DateTimeOffset(2025, 1, 20, 0, 0, 0, TimeSpan.Zero) },
            new Item { Id = Guid.Parse("b3000002-0000-0000-0000-000000000000"), CollectionId = col3, EditionId = eYel2,    IsOwned = true, Condition = "XF",  PurchasePrice =   200m, PurchaseCurrency = "RUB", PurchaseDate = new DateTimeOffset(2025, 3, 10, 0, 0, 0, TimeSpan.Zero) },
            new Item { Id = Guid.Parse("b3000003-0000-0000-0000-000000000000"), CollectionId = col3, EditionId = eYel3,    IsOwned = true, Condition = "AU",  PurchasePrice =   650m, PurchaseCurrency = "RUB", PurchaseDate = new DateTimeOffset(2025, 7, 4,  0, 0, 0, TimeSpan.Zero), Comment = "Деноминация на подходе." },
            new Item { Id = Guid.Parse("b3000004-0000-0000-0000-000000000000"), CollectionId = col3, EditionId = ePost1,   IsOwned = true, Condition = "UNC", PurchasePrice =    60m, PurchaseCurrency = "RUB", PurchaseDate = new DateTimeOffset(2025, 2, 5,  0, 0, 0, TimeSpan.Zero), Comment = "Первый год после деноминации." },
            new Item { Id = Guid.Parse("b3000005-0000-0000-0000-000000000000"), CollectionId = col3, EditionId = ePost2,   IsOwned = true, Condition = "AU",  PurchasePrice =    80m, PurchaseCurrency = "RUB", PurchaseDate = new DateTimeOffset(2025, 4, 22, 0, 0, 0, TimeSpan.Zero) },
            new Item { Id = Guid.Parse("b3000006-0000-0000-0000-000000000000"), CollectionId = col3, EditionId = ePost3,   IsOwned = true, Condition = "XF",  PurchasePrice =   120m, PurchaseCurrency = "RUB", PurchaseDate = new DateTimeOffset(2025, 8, 14, 0, 0, 0, TimeSpan.Zero) }
        );
    }
}
