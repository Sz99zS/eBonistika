import { useState } from "react";
import type { Country, CreateCountry } from "../types/country";

// Описание пропсов (входных параметров) компонента.
// Родитель (CountriesPage) обязан передать функцию onCreated.
interface CountryFormProps {
  onCreated: (country: Country) => void;
}

export function CountryForm({ onCreated }: CountryFormProps) {
  // form хранит текущие значения полей формы — это "контролируемый компонент":
  // value инпута всегда берётся из состояния React, а не хранится только в самом DOM.
  const [form, setForm] = useState<CreateCountry>({ name: "" });
  const [saving, setSaving] = useState(false); // true во время запроса — блокирует кнопку
  const [error, setError] = useState<string | null>(null);

  // Тип события — React.FormEvent<HTMLFormElement>: это синтетическое событие React
  // (обёртка над нативным DOM-событием), работает одинаково во всех браузерах.
  async function handleSubmit(e: React.FormEvent<HTMLFormElement>) {
    e.preventDefault(); // не перезагружать страницу (поведение браузера по умолчанию для <form>)
    setSaving(true);
    setError(null);

    try {
      const response = await fetch("/api/countries", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(form), // form уже имеет форму { name: string } — то, что ждёт API
      });
      if (!response.ok) {
        throw new Error(`HTTP ${response.status}`);
      }
      const created: Country = await response.json(); // сервер вернул тот же объект + id
      onCreated(created); // сообщаем родителю: "готово, вот новая страна"
      setForm({ name: "" }); // очищаем поле ввода
    } catch (e) {
      setError(e instanceof Error ? e.message : "Unknown error");
    } finally {
      setSaving(false);
    }
  }

  return (
    <form onSubmit={handleSubmit} style={{ marginBottom: "1rem" }}>
      <input
        value={form.name}
        // При каждом нажатии клавиши пересоздаём объект form через spread (...form),
        // меняя только name. Так делают, чтобы не мутировать состояние напрямую —
        // React должен получить НОВЫЙ объект, чтобы понять, что что-то изменилось.
        onChange={(e) => setForm({ ...form, name: e.target.value })}
        placeholder="Country name"
        required
      />
      {/* disabled, если идёт сохранение ИЛИ поле пустое (trim убирает пробелы по краям) */}
      <button type="submit" disabled={saving || form.name.trim() === ""}>
        {saving ? "Saving…" : "Add"}
      </button>
      {error && <p style={{ color: "crimson" }}>Error: {error}</p>}
    </form>
  );
}
