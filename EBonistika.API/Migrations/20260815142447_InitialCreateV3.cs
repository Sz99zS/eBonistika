using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EBonistika.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreateV3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Collections",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Collections", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Countries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Countries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Series",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CountryId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Kind = table.Column<string>(type: "text", nullable: false),
                    YearFrom = table.Column<int>(type: "integer", nullable: false),
                    YearTo = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Series", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Series_Countries_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Countries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Editions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SeriesId = table.Column<Guid>(type: "uuid", nullable: false),
                    Value = table.Column<string>(type: "text", nullable: false),
                    Currency = table.Column<string>(type: "text", nullable: false),
                    YearPrinted = table.Column<int>(type: "integer", nullable: false),
                    ObverseUrl = table.Column<string>(type: "text", nullable: true),
                    ReverseUrl = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Editions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Editions_Series_SeriesId",
                        column: x => x.SeriesId,
                        principalTable: "Series",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Items",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CollectionId = table.Column<Guid>(type: "uuid", nullable: false),
                    EditionId = table.Column<Guid>(type: "uuid", nullable: false),
                    Condition = table.Column<string>(type: "text", nullable: false),
                    IsOwned = table.Column<bool>(type: "boolean", nullable: false),
                    PurchaseDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    PurchasePrice = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    PurchaseCurrency = table.Column<string>(type: "text", nullable: true),
                    Comment = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Items", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Items_Collections_CollectionId",
                        column: x => x.CollectionId,
                        principalTable: "Collections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Items_Editions_EditionId",
                        column: x => x.EditionId,
                        principalTable: "Editions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Collections",
                columns: new[] { "Id", "CreatedAt", "Name" },
                values: new object[,]
                {
                    { new Guid("11111111-0000-0000-0000-000000000001"), new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Монеты Российской Империи" },
                    { new Guid("22222222-0000-0000-0000-000000000002"), new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Советские монеты 1921–1991" },
                    { new Guid("33333333-0000-0000-0000-000000000003"), new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Современная Россия 1992–2025" }
                });

            migrationBuilder.InsertData(
                table: "Countries",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("c1000001-0000-0000-0000-000000000000"), "Российская Империя" },
                    { new Guid("c2000001-0000-0000-0000-000000000000"), "СССР" },
                    { new Guid("c3000001-0000-0000-0000-000000000000"), "Россия" }
                });

            migrationBuilder.InsertData(
                table: "Series",
                columns: new[] { "Id", "CountryId", "Kind", "Name", "YearFrom", "YearTo" },
                values: new object[,]
                {
                    { new Guid("aaa10001-0000-0000-0000-000000000000"), new Guid("c1000001-0000-0000-0000-000000000000"), "coin", "Павел I", 1796, 1801 },
                    { new Guid("aaa10002-0000-0000-0000-000000000000"), new Guid("c1000001-0000-0000-0000-000000000000"), "coin", "Николай II", 1894, 1917 },
                    { new Guid("aaa20001-0000-0000-0000-000000000000"), new Guid("c2000001-0000-0000-0000-000000000000"), "coin", "Ранние советские монеты", 1921, 1957 },
                    { new Guid("aaa20002-0000-0000-0000-000000000000"), new Guid("c2000001-0000-0000-0000-000000000000"), "coin", "После реформы 1961", 1961, 1991 },
                    { new Guid("aaa20003-0000-0000-0000-000000000000"), new Guid("c2000001-0000-0000-0000-000000000000"), "coin", "Юбилейные рубли", 1965, 1991 },
                    { new Guid("aaa30001-0000-0000-0000-000000000000"), new Guid("c3000001-0000-0000-0000-000000000000"), "coin", "Ельцинская эпоха", 1992, 1998 },
                    { new Guid("aaa30002-0000-0000-0000-000000000000"), new Guid("c3000001-0000-0000-0000-000000000000"), "coin", "После деноминации", 1998, 2014 }
                });

            migrationBuilder.InsertData(
                table: "Editions",
                columns: new[] { "Id", "Currency", "ObverseUrl", "ReverseUrl", "SeriesId", "Value", "YearPrinted" },
                values: new object[,]
                {
                    { new Guid("e1000001-0000-0000-0000-000000000000"), "Рубль", null, null, new Guid("aaa10001-0000-0000-0000-000000000000"), "1", 1797 },
                    { new Guid("e1000002-0000-0000-0000-000000000000"), "Рубль", null, null, new Guid("aaa10001-0000-0000-0000-000000000000"), "5", 1799 },
                    { new Guid("e1000003-0000-0000-0000-000000000000"), "Рубль", null, null, new Guid("aaa10001-0000-0000-0000-000000000000"), "10", 1801 },
                    { new Guid("e1000004-0000-0000-0000-000000000000"), "Копейка", null, null, new Guid("aaa10002-0000-0000-0000-000000000000"), "10", 1895 },
                    { new Guid("e1000005-0000-0000-0000-000000000000"), "Рубль", null, null, new Guid("aaa10002-0000-0000-0000-000000000000"), "1", 1901 },
                    { new Guid("e1000006-0000-0000-0000-000000000000"), "Копейка", null, null, new Guid("aaa10002-0000-0000-0000-000000000000"), "50", 1913 },
                    { new Guid("e2000001-0000-0000-0000-000000000000"), "Копейка", null, null, new Guid("aaa20001-0000-0000-0000-000000000000"), "1", 1924 },
                    { new Guid("e2000002-0000-0000-0000-000000000000"), "Копейки", null, null, new Guid("aaa20001-0000-0000-0000-000000000000"), "3", 1931 },
                    { new Guid("e2000003-0000-0000-0000-000000000000"), "Копеек", null, null, new Guid("aaa20001-0000-0000-0000-000000000000"), "20", 1943 },
                    { new Guid("e2000004-0000-0000-0000-000000000000"), "Копеек", null, null, new Guid("aaa20001-0000-0000-0000-000000000000"), "50", 1925 },
                    { new Guid("e2000005-0000-0000-0000-000000000000"), "Копейка", null, null, new Guid("aaa20002-0000-0000-0000-000000000000"), "1", 1961 },
                    { new Guid("e2000006-0000-0000-0000-000000000000"), "Копеек", null, null, new Guid("aaa20002-0000-0000-0000-000000000000"), "10", 1974 },
                    { new Guid("e2000007-0000-0000-0000-000000000000"), "Рубль", null, null, new Guid("aaa20002-0000-0000-0000-000000000000"), "1", 1988 },
                    { new Guid("e2000008-0000-0000-0000-000000000000"), "Рубль", null, null, new Guid("aaa20003-0000-0000-0000-000000000000"), "1", 1965 },
                    { new Guid("e2000009-0000-0000-0000-000000000000"), "Рубль", null, null, new Guid("aaa20003-0000-0000-0000-000000000000"), "1", 1970 },
                    { new Guid("e2000010-0000-0000-0000-000000000000"), "Рубль", null, null, new Guid("aaa20003-0000-0000-0000-000000000000"), "1", 1980 },
                    { new Guid("e3000001-0000-0000-0000-000000000000"), "Рубль", null, null, new Guid("aaa30001-0000-0000-0000-000000000000"), "1", 1992 },
                    { new Guid("e3000002-0000-0000-0000-000000000000"), "Рублей", null, null, new Guid("aaa30001-0000-0000-0000-000000000000"), "50", 1993 },
                    { new Guid("e3000003-0000-0000-0000-000000000000"), "Рублей", null, null, new Guid("aaa30001-0000-0000-0000-000000000000"), "500", 1995 },
                    { new Guid("e3000004-0000-0000-0000-000000000000"), "Рубль", null, null, new Guid("aaa30002-0000-0000-0000-000000000000"), "1", 1998 },
                    { new Guid("e3000005-0000-0000-0000-000000000000"), "Рубля", null, null, new Guid("aaa30002-0000-0000-0000-000000000000"), "2", 2001 },
                    { new Guid("e3000006-0000-0000-0000-000000000000"), "Рублей", null, null, new Guid("aaa30002-0000-0000-0000-000000000000"), "10", 2009 }
                });

            migrationBuilder.InsertData(
                table: "Items",
                columns: new[] { "Id", "CollectionId", "Comment", "Condition", "EditionId", "IsOwned", "PurchaseCurrency", "PurchaseDate", "PurchasePrice" },
                values: new object[,]
                {
                    { new Guid("b1000001-0000-0000-0000-000000000000"), new Guid("11111111-0000-0000-0000-000000000001"), "Куплена на аукционе, оригинальная патина, без следов чистки.", "XF", new Guid("e1000001-0000-0000-0000-000000000000"), true, "RUB", new DateTimeOffset(new DateTime(2025, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 8500m },
                    { new Guid("b1000002-0000-0000-0000-000000000000"), new Guid("11111111-0000-0000-0000-000000000001"), null, "VF", new Guid("e1000002-0000-0000-0000-000000000000"), true, "RUB", new DateTimeOffset(new DateTime(2025, 5, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 12000m },
                    { new Guid("b1000003-0000-0000-0000-000000000000"), new Guid("11111111-0000-0000-0000-000000000001"), "Редкий год чеканки.", "AU", new Guid("e1000003-0000-0000-0000-000000000000"), true, "RUB", new DateTimeOffset(new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 45000m },
                    { new Guid("b1000004-0000-0000-0000-000000000000"), new Guid("11111111-0000-0000-0000-000000000001"), null, "VF", new Guid("e1000004-0000-0000-0000-000000000000"), true, "RUB", new DateTimeOffset(new DateTime(2024, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 2200m },
                    { new Guid("b1000005-0000-0000-0000-000000000000"), new Guid("11111111-0000-0000-0000-000000000001"), "Хранится в холдере PCGS.", "XF", new Guid("e1000005-0000-0000-0000-000000000000"), true, "RUB", new DateTimeOffset(new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 9800m },
                    { new Guid("b1000006-0000-0000-0000-000000000000"), new Guid("11111111-0000-0000-0000-000000000001"), "300-летие дома Романовых.", "UNC", new Guid("e1000006-0000-0000-0000-000000000000"), true, "RUB", new DateTimeOffset(new DateTime(2025, 7, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 15000m },
                    { new Guid("b2000001-0000-0000-0000-000000000000"), new Guid("22222222-0000-0000-0000-000000000002"), "Куплена на аукционе, оригинальная патина, без следов чистки. Хранится в холдере PCGS.", "VF", new Guid("e2000001-0000-0000-0000-000000000000"), true, "RUB", new DateTimeOffset(new DateTime(2025, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 350m },
                    { new Guid("b2000002-0000-0000-0000-000000000000"), new Guid("22222222-0000-0000-0000-000000000002"), null, "XF", new Guid("e2000002-0000-0000-0000-000000000000"), true, "RUB", new DateTimeOffset(new DateTime(2025, 4, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 700m },
                    { new Guid("b2000003-0000-0000-0000-000000000000"), new Guid("22222222-0000-0000-0000-000000000002"), "Военная чеканка.", "AU", new Guid("e2000003-0000-0000-0000-000000000000"), true, "RUB", new DateTimeOffset(new DateTime(2025, 6, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1200m },
                    { new Guid("b2000004-0000-0000-0000-000000000000"), new Guid("22222222-0000-0000-0000-000000000002"), null, "VG", new Guid("e2000004-0000-0000-0000-000000000000"), true, "RUB", new DateTimeOffset(new DateTime(2025, 8, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 2500m },
                    { new Guid("b2000005-0000-0000-0000-000000000000"), new Guid("22222222-0000-0000-0000-000000000002"), null, "UNC", new Guid("e2000005-0000-0000-0000-000000000000"), true, "RUB", new DateTimeOffset(new DateTime(2025, 1, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 120m },
                    { new Guid("b2000006-0000-0000-0000-000000000000"), new Guid("22222222-0000-0000-0000-000000000002"), null, "XF", new Guid("e2000006-0000-0000-0000-000000000000"), true, "RUB", new DateTimeOffset(new DateTime(2025, 3, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 180m },
                    { new Guid("b2000007-0000-0000-0000-000000000000"), new Guid("22222222-0000-0000-0000-000000000002"), "Последние годы СССР.", "AU", new Guid("e2000007-0000-0000-0000-000000000000"), true, "RUB", new DateTimeOffset(new DateTime(2025, 5, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 340m },
                    { new Guid("b2000008-0000-0000-0000-000000000000"), new Guid("22222222-0000-0000-0000-000000000002"), "20 лет Победы.", "XF", new Guid("e2000008-0000-0000-0000-000000000000"), true, "RUB", new DateTimeOffset(new DateTime(2024, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1800m },
                    { new Guid("b2000009-0000-0000-0000-000000000000"), new Guid("22222222-0000-0000-0000-000000000002"), "100 лет со дня рождения Ленина.", "AU", new Guid("e2000009-0000-0000-0000-000000000000"), true, "RUB", new DateTimeOffset(new DateTime(2025, 2, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 2400m },
                    { new Guid("b2000010-0000-0000-0000-000000000000"), new Guid("22222222-0000-0000-0000-000000000002"), "Олимпийские игры Москва-1980.", "UNC", new Guid("e2000010-0000-0000-0000-000000000000"), true, "RUB", new DateTimeOffset(new DateTime(2025, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 3200m },
                    { new Guid("b3000001-0000-0000-0000-000000000000"), new Guid("33333333-0000-0000-0000-000000000003"), null, "VF", new Guid("e3000001-0000-0000-0000-000000000000"), true, "RUB", new DateTimeOffset(new DateTime(2025, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 95m },
                    { new Guid("b3000002-0000-0000-0000-000000000000"), new Guid("33333333-0000-0000-0000-000000000003"), null, "XF", new Guid("e3000002-0000-0000-0000-000000000000"), true, "RUB", new DateTimeOffset(new DateTime(2025, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 200m },
                    { new Guid("b3000003-0000-0000-0000-000000000000"), new Guid("33333333-0000-0000-0000-000000000003"), "Деноминация на подходе.", "AU", new Guid("e3000003-0000-0000-0000-000000000000"), true, "RUB", new DateTimeOffset(new DateTime(2025, 7, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 650m },
                    { new Guid("b3000004-0000-0000-0000-000000000000"), new Guid("33333333-0000-0000-0000-000000000003"), "Первый год после деноминации.", "UNC", new Guid("e3000004-0000-0000-0000-000000000000"), true, "RUB", new DateTimeOffset(new DateTime(2025, 2, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 60m },
                    { new Guid("b3000005-0000-0000-0000-000000000000"), new Guid("33333333-0000-0000-0000-000000000003"), null, "AU", new Guid("e3000005-0000-0000-0000-000000000000"), true, "RUB", new DateTimeOffset(new DateTime(2025, 4, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 80m },
                    { new Guid("b3000006-0000-0000-0000-000000000000"), new Guid("33333333-0000-0000-0000-000000000003"), null, "XF", new Guid("e3000006-0000-0000-0000-000000000000"), true, "RUB", new DateTimeOffset(new DateTime(2025, 8, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 120m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Editions_SeriesId",
                table: "Editions",
                column: "SeriesId");

            migrationBuilder.CreateIndex(
                name: "IX_Items_CollectionId",
                table: "Items",
                column: "CollectionId");

            migrationBuilder.CreateIndex(
                name: "IX_Items_EditionId",
                table: "Items",
                column: "EditionId");

            migrationBuilder.CreateIndex(
                name: "IX_Series_CountryId",
                table: "Series",
                column: "CountryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Items");

            migrationBuilder.DropTable(
                name: "Collections");

            migrationBuilder.DropTable(
                name: "Editions");

            migrationBuilder.DropTable(
                name: "Series");

            migrationBuilder.DropTable(
                name: "Countries");
        }
    }
}
