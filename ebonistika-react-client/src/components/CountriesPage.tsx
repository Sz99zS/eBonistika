import { useEffect, useState } from "react";
import type { Country } from "../types/country";
import { CountryForm } from "./CountryForm";

export function CountriesPage() {
  const [countries, setCountries] = useState<Country[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    let ignore = false; // защита от setState после размонтирования

    async function load() {
      try {
        const response = await fetch("/api/countries");
        if (!response.ok) {
          throw new Error(`HTTP ${response.status}`);
        }
        const data: Country[] = await response.json();
        if (!ignore) setCountries(data);
      } catch (e) {
        if (!ignore) setError(e instanceof Error ? e.message : "Unknown error");
      } finally {
        if (!ignore) setLoading(false);
      }
    }

    load();
    return () => {
      ignore = true;
    };
  }, []); // пустой массив: загрузить один раз при монтировании

  function handleCreated(country: Country) {
    // Новый массив вместо push: React сравнивает ссылки и увидит изменение.
    setCountries((prev) => [...prev, country]);
  }

  return (
    <main style={{ maxWidth: 480, margin: "2rem auto", fontFamily: "sans-serif" }}>
      <h1>Countries</h1>

      <CountryForm onCreated={handleCreated} />

      {loading && <p>Loading…</p>}
      {error && <p style={{ color: "crimson" }}>Error: {error}</p>}

      {!loading && !error && countries.length === 0 && <p>No countries yet.</p>}

      <ul>
        {countries.map((country) => (
          <li key={country.id}>{country.name}</li>
        ))}
      </ul>
    </main>
  );
}
