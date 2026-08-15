"use client";

import { useEffect, useState } from "react";
import { useRouter } from "next/navigation";

import { createCountry, fetchCountries } from "@/lib/api/countries";
import { createSeries, updateSeries } from "@/lib/api/series";
import { mutationErrorMessage } from "@/lib/api-error";
import { ErrorNote, fieldClass, labelClass, Modal, ModalFooter } from "@/components/ui/Modal";
import type { Country, Series, SeriesKind } from "@/types";

const KINDS: { value: SeriesKind; label: string }[] = [
  { value: "coin", label: "Монеты" },
  { value: "banknote", label: "Банкноты" },
];

export function SeriesFormModal({
  mode,
  series,
  onClose,
}: {
  mode: "create" | "edit";
  // нужен при редактировании
  series?: Series;
  onClose: () => void;
}) {
  const router = useRouter();
  const isCreate = mode === "create";

  const [countries, setCountries] = useState<Country[]>([]);
  const [countriesLoading, setCountriesLoading] = useState(isCreate);
  const [countryId, setCountryId] = useState("");
  const [addingCountry, setAddingCountry] = useState(false);
  const [newCountryName, setNewCountryName] = useState("");
  const [countryPending, setCountryPending] = useState(false);
  const [countryError, setCountryError] = useState<string | null>(null);

  const [name, setName] = useState(series?.name ?? "");
  const [kind, setKind] = useState<SeriesKind>(series?.kind ?? "coin");
  const [yearFrom, setYearFrom] = useState(series ? String(series.yearFrom) : "");
  const [yearTo, setYearTo] = useState(series ? String(series.yearTo) : "");
  const [pending, setPending] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (!isCreate) return;
    let cancelled = false;
    fetchCountries()
      .then((list) => {
        if (cancelled) return;
        setCountries(list);
        setCountryId((prev) => prev || list[0]?.id || "");
      })
      .catch(() => {})
      .finally(() => {
        if (!cancelled) setCountriesLoading(false);
      });
    return () => {
      cancelled = true;
    };
  }, [isCreate]);

  async function handleAddCountry() {
    const trimmedName = newCountryName.trim();
    if (!trimmedName || countryPending) return;
    setCountryPending(true);
    setCountryError(null);
    try {
      const created = await createCountry({ name: trimmedName });
      setCountries((prev) => [...prev, created]);
      setCountryId(created.id);
      setNewCountryName("");
      setAddingCountry(false);
    } catch (err) {
      setCountryError(mutationErrorMessage(err));
    } finally {
      setCountryPending(false);
    }
  }

  const trimmed = name.trim();
  const from = Number.parseInt(yearFrom, 10);
  const to = Number.parseInt(yearTo, 10);
  const yearsValid = Number.isFinite(from) && Number.isFinite(to) && from <= to;
  const valid = trimmed.length > 0 && yearsValid && (!isCreate || countryId.length > 0);

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault();
    if (!valid || pending) return;
    setPending(true);
    setError(null);
    try {
      if (isCreate) {
        await createSeries({ countryId, name: trimmed, kind, yearFrom: from, yearTo: to });
      } else {
        await updateSeries(series!.id, { name: trimmed, kind, yearFrom: from, yearTo: to });
      }
      router.refresh();
      onClose();
    } catch (err) {
      setError(mutationErrorMessage(err));
      setPending(false);
    }
  }

  return (
    <Modal title={isCreate ? "Новая серия" : "Изменить серию"} onClose={onClose}>
      <form onSubmit={handleSubmit} className="space-y-3">
        {isCreate && (
          <div className={labelClass}>
            Страна
            {countriesLoading ? (
              <p className="text-xs text-slate-400">Загрузка стран...</p>
            ) : addingCountry ? (
              <div className="flex gap-2">
                <input
                  autoFocus
                  value={newCountryName}
                  onChange={(e) => setNewCountryName(e.target.value)}
                  placeholder="Например: Украина"
                  className={fieldClass}
                />
                <button
                  type="button"
                  onClick={handleAddCountry}
                  disabled={countryPending || !newCountryName.trim()}
                  className="shrink-0 rounded-md bg-indigo-600 px-3 py-2 text-sm font-medium text-white transition hover:bg-indigo-700 disabled:cursor-not-allowed disabled:opacity-50"
                >
                  {countryPending ? "..." : "Добавить"}
                </button>
                <button
                  type="button"
                  onClick={() => setAddingCountry(false)}
                  className="shrink-0 rounded-md border border-slate-200 bg-white px-3 py-2 text-sm text-slate-600 transition hover:bg-slate-50"
                >
                  Отмена
                </button>
              </div>
            ) : (
              <div className="flex gap-2">
                <select
                  value={countryId}
                  onChange={(e) => setCountryId(e.target.value)}
                  className={fieldClass}
                >
                  {countries.length === 0 && <option value="">Нет стран</option>}
                  {countries.map((c) => (
                    <option key={c.id} value={c.id}>
                      {c.name}
                    </option>
                  ))}
                </select>
                <button
                  type="button"
                  onClick={() => setAddingCountry(true)}
                  className="shrink-0 rounded-md border border-slate-200 bg-white px-3 py-2 text-sm text-slate-600 transition hover:border-indigo-300 hover:text-indigo-700"
                >
                  + Страна
                </button>
              </div>
            )}
            <ErrorNote message={countryError} />
          </div>
        )}

        <label className={labelClass}>
          Название
          <input
            autoFocus={!isCreate}
            value={name}
            onChange={(e) => setName(e.target.value)}
            placeholder="Например: Николай II"
            className={fieldClass}
          />
        </label>

        <label className={labelClass}>
          Тип
          <select value={kind} onChange={(e) => setKind(e.target.value as SeriesKind)} className={fieldClass}>
            {KINDS.map((k) => (
              <option key={k.value} value={k.value}>
                {k.label}
              </option>
            ))}
          </select>
        </label>

        <div className="grid grid-cols-2 gap-3">
          <label className={labelClass}>
            Год от
            <input
              inputMode="numeric"
              value={yearFrom}
              onChange={(e) => setYearFrom(e.target.value)}
              placeholder="1894"
              className={fieldClass}
            />
          </label>
          <label className={labelClass}>
            Год до
            <input
              inputMode="numeric"
              value={yearTo}
              onChange={(e) => setYearTo(e.target.value)}
              placeholder="1917"
              className={fieldClass}
            />
          </label>
        </div>
        {yearFrom && yearTo && !yearsValid && (
          <p className="text-xs text-rose-600">«Год от» должен быть не больше «года до».</p>
        )}
        <ErrorNote message={error} />
        <ModalFooter
          onCancel={onClose}
          submitLabel={isCreate ? "Создать" : "Сохранить"}
          pending={pending}
          disabled={!valid}
        />
      </form>
    </Modal>
  );
}
