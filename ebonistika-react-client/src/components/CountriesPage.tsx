import { useEffect, useState } from "react";
import type { Country } from "../types/country";
import { CountryForm } from "./CountryForm";

// Компонент — обычная функция, которая возвращает JSX (разметку).
// React вызывает её заново при каждом "рендере" (перерисовке экрана).
export function CountriesPage() {
  // useState — хук состояния. Возвращает пару [текущее значение, функция для его изменения].
  // Вызов setCountries(...) просит React перерисовать компонент с новым значением.
  const [countries, setCountries] = useState<Country[]>([]); // список стран с бэкенда
  const [loading, setLoading] = useState(true); // true, пока ждём первый ответ от API
  const [error, setError] = useState<string | null>(null); // текст ошибки, если запрос упал

  // useEffect — хук для "побочных эффектов": всего, что не является чистым рендером
  // (сетевые запросы, подписки, таймеры). Код внутри выполняется ПОСЛЕ того,
  // как React уже отрисовал компонент на экране.
  useEffect(() => {
    let ignore = false; // защита от setState после размонтирования

    // async-функция объявлена внутри эффекта, потому что сам колбэк useEffect
    // не может быть async — React ожидает от него либо ничего, либо функцию очистки.
    async function load() {
      try {
        // fetch("/api/countries") — браузер шлёт GET на localhost:5173/api/countries.
        // Vite dev-сервер (см. vite.config.ts) сам перенаправляет это на ASP.NET API (:5000).
        const response = await fetch("/api/countries");
        if (!response.ok) {
          // fetch не бросает исключение на 404/500 сам по себе — это нужно проверять вручную.
          throw new Error(`HTTP ${response.status}`);
        }
        const data: Country[] = await response.json();
        if (!ignore) setCountries(data);
      } catch (e) {
        // в TS тип пойманной ошибки — unknown, поэтому проверяем instanceof перед .message
        if (!ignore) setError(e instanceof Error ? e.message : "Unknown error");
      } finally {
        if (!ignore) setLoading(false);
      }
    }

    load();
    // Функция, которую возвращает useEffect, — это "очистка". React вызовет её,
    // если компонент размонтируется (или перед повторным запуском эффекта).
    // Здесь она просто помечает результат запроса как неактуальный, чтобы не дёргать
    // setState на уже "исчезнувшем" компоненте (React иначе выдаст предупреждение).
    return () => {
      ignore = true;
    };
  }, []); // пустой массив зависимостей: эффект выполнится один раз, при первом монтировании

  // Колбэк, который CountryForm вызовет после того, как бэкенд успешно создал страну.
  function handleCreated(country: Country) {
    // Новый массив вместо push: React сравнивает ссылки, а не содержимое.
    // prev.push(country) изменил бы существующий массив "по месту" — React не заметил бы
    // разницы (ссылка на массив та же) и не перерисовал бы список.
    setCountries((prev) => [...prev, country]);
  }

  // JSX выглядит как HTML, но на самом деле это JavaScript (компилируется в вызовы
  // React.createElement). Фигурные скобки {...} вставляют обычное JS-выражение.
  return (
    <main style={{ maxWidth: 480, margin: "2rem auto", fontFamily: "sans-serif" }}>
      <h1>Countries</h1>

      {/* onCreated — проп (входной параметр компонента): через него дочерний
          компонент сообщает родителю о событии "я создал страну" */}
      <CountryForm onCreated={handleCreated} />

      {/* "&&" — частый приём условного рендера: если loading === true, React отрисует
          <p>Loading…</p>, иначе просто ничего (false в JSX не рендерится) */}
      {loading && <p>Loading…</p>}
      {error && <p style={{ color: "crimson" }}>Error: {error}</p>}

      {!loading && !error && countries.length === 0 && <p>No countries yet.</p>}

      <ul>
        {/* .map превращает массив данных в массив JSX-элементов.
            key={country.id} обязателен для списков — по нему React понимает,
            какой именно элемент добавили/удалили/переставили местами, вместо того
            чтобы перерисовывать весь список целиком заново. */}
        {countries.map((country) => (
          <li key={country.id}>{country.name}</li>
        ))}
      </ul>
    </main>
  );
}
