// Этот файл не содержит логики — только "форму" данных, чтобы TypeScript мог
// проверять на этапе компиляции, что мы не опечатались в названии поля и не перепутали типы.
//
// Повторяет EBonistika.API/Dtos/CountryDto.cs:
//   public record CountryDto(Guid Id, string Name);
//   public record CreateCountryDto([Required] string Name);
// ASP.NET по умолчанию сериализует свойства в camelCase, а Guid приходит строкой.

// interface описывает форму объекта: "у Country обязательно есть id и name, оба — строки".
export interface Country {
  id: string;
  name: string;
}

// Тело POST — это Country без id (id генерирует сервер при создании).
// Omit<Country, "id"> — встроенная утилита TypeScript: "возьми тип Country и убери поле id".
// Сейчас это равнозначно { name: string }, но если в Country позже добавится ещё поле,
// CreateCountry подхватит его автоматически (кроме id) — не придётся менять оба места.
export type CreateCountry = Omit<Country, "id">;
