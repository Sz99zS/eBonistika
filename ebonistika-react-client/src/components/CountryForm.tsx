import { useState } from "react";
import type { Country, CreateCountry } from "../types/country";

interface CountryFormProps {
  onCreated: (country: Country) => void;
}

export function CountryForm({ onCreated }: CountryFormProps) {
  const [form, setForm] = useState<CreateCountry>({ name: "" });
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState<string | null>(null);

  async function handleSubmit(e: React.FormEvent<HTMLFormElement>) {
    e.preventDefault(); // не перезагружать страницу
    setSaving(true);
    setError(null);

    try {
      const response = await fetch("/api/countries", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(form),
      });
      if (!response.ok) {
        throw new Error(`HTTP ${response.status}`);
      }
      const created: Country = await response.json();
      onCreated(created);
      setForm({ name: "" });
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
        onChange={(e) => setForm({ ...form, name: e.target.value })}
        placeholder="Country name"
        required
      />
      <button type="submit" disabled={saving || form.name.trim() === ""}>
        {saving ? "Saving…" : "Add"}
      </button>
      {error && <p style={{ color: "crimson" }}>Error: {error}</p>}
    </form>
  );
}
