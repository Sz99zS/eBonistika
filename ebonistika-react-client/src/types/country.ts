// Повторяет EBonistika.API/Dtos/CountryDto.cs:
//   public record CountryDto(Guid Id, string Name);
//   public record CreateCountryDto([Required] string Name);
// ASP.NET по умолчанию сериализует свойства в camelCase, а Guid приходит строкой.

export interface Country {
  id: string;
  name: string;
}

// Тело POST — это Country без id (id генерирует сервер).
export type CreateCountry = Omit<Country, "id">;
