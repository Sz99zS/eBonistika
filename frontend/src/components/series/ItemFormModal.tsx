"use client";

import { useEffect, useState, useTransition } from "react";
import { useRouter } from "next/navigation";

import { createCountry, fetchCountries } from "@/lib/api/countries";
import { createEdition, fetchEditionsBySeries } from "@/lib/api/editions";
import { createItem, updateItem } from "@/lib/api/items";
import { createSeries, fetchSeriesByCountry, fetchSeriesById } from "@/lib/api/series";
import { mutationErrorMessage } from "@/lib/api-error";
import { ErrorNote, fieldClass, labelClass, Modal, ModalFooter } from "@/components/ui/Modal";
import type { Country, Edition, Item, ItemCondition, Series, SeriesKind } from "@/types";

const CONDITIONS: ItemCondition[] = ["UNC", "AU", "XF", "VF", "F", "VG", "G", "P"];
const KINDS: { value: SeriesKind; label: string }[] = [
  { value: "coin", label: "Монета" },
  { value: "banknote", label: "Банкнота" },
];

export function ItemFormModal({
  mode,
  collectionId,
  defaultSeriesId,
  item,
  onClose,
}: {
  mode: "create" | "edit";
  // нужен при создании — предмет всегда привязан к коллекции
  collectionId?: string;
  // опционально предзаполняет каскад Country → Series при создании (например, когда
  // модалка открыта со страницы конкретной серии)
  defaultSeriesId?: string;
  // нужен при редактировании
  item?: Item;
  onClose: () => void;
}) {
  const router = useRouter();
  const isCreate = mode === "create";

  // --- Каталог: Country -> Series -> Edition (только для создания; при
  // редактировании EditionId неизменяем, см. CRUD_CONTRACT.md, раздел 2) ---
  const [countries, setCountries] = useState<Country[]>([]);
  const [countriesLoading, setCountriesLoading] = useState(isCreate);
  const [countryId, setCountryId] = useState("");
  const [addingCountry, setAddingCountry] = useState(false);
  const [newCountryName, setNewCountryName] = useState("");
  const [countryPending, setCountryPending] = useState(false);

  // Пока пользователь явно не выбрал страну — используем первую из загруженного списка.
  const selectedCountryId = countryId || countries[0]?.id || "";

  const [seriesList, setSeriesList] = useState<Series[]>([]);
  const [seriesLoading, startSeriesLoading] = useTransition();
  const [seriesId, setSeriesId] = useState("");
  const [addingSeries, setAddingSeries] = useState(false);
  const [newSeriesName, setNewSeriesName] = useState("");
  const [newSeriesKind, setNewSeriesKind] = useState<SeriesKind>("coin");
  const [newSeriesYearFrom, setNewSeriesYearFrom] = useState("");
  const [newSeriesYearTo, setNewSeriesYearTo] = useState("");
  const [seriesPending, setSeriesPending] = useState(false);

  const [editions, setEditions] = useState<Edition[]>([]);
  const [editionsLoading, startEditionsLoading] = useTransition();
  const [editionId, setEditionId] = useState("");
  const [addingEdition, setAddingEdition] = useState(false);
  const [newEditionValue, setNewEditionValue] = useState("");
  const [newEditionCurrency, setNewEditionCurrency] = useState("");
  const [newEditionYear, setNewEditionYear] = useState("");
  const [editionPending, setEditionPending] = useState(false);

  const [catalogError, setCatalogError] = useState<string | null>(null);

  // --- Личные поля предмета ---
  const [condition, setCondition] = useState<ItemCondition>(item?.condition ?? "UNC");
  const [isOwned, setIsOwned] = useState(item?.isOwned ?? true);
  const [purchaseDate, setPurchaseDate] = useState(item?.purchaseDate ?? "");
  const [purchasePrice, setPurchasePrice] = useState(
    item?.purchasePrice != null ? String(item.purchasePrice) : "",
  );
  const [purchaseCurrency, setPurchaseCurrency] = useState(item?.purchaseCurrency ?? "");
  const [comment, setComment] = useState(item?.comment ?? "");

  const [pending, setPending] = useState(false);
  const [error, setError] = useState<string | null>(null);

  // Загрузка стран + предзаполнение каскада из defaultSeriesId (только создание).
  useEffect(() => {
    if (!isCreate) return;
    let cancelled = false;

    fetchCountries()
      .then((list) => {
        if (!cancelled) setCountries(list);
      })
      .catch(() => setCatalogError("Не удалось загрузить страны."))
      .finally(() => {
        if (!cancelled) setCountriesLoading(false);
      });

    if (defaultSeriesId) {
      fetchSeriesById(defaultSeriesId)
        .then((s) => {
          if (!cancelled && s) {
            setCountryId(s.countryId);
            setSeriesId(s.id);
          }
        })
        .catch(() => {});
    }
    return () => {
      cancelled = true;
    };
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [isCreate]);

  // Смена страны -> подгружаем серии каталога этой страны.
  useEffect(() => {
    if (!isCreate || !selectedCountryId) return;
    let cancelled = false;
    startSeriesLoading(async () => {
      try {
        const list = await fetchSeriesByCountry(selectedCountryId);
        if (cancelled) return;
        setSeriesList(list);
        setSeriesId((prev) => (list.some((s) => s.id === prev) ? prev : list[0]?.id ?? ""));
      } catch {
        if (!cancelled) setCatalogError("Не удалось загрузить серии.");
      }
    });
    return () => {
      cancelled = true;
    };
  }, [isCreate, selectedCountryId, startSeriesLoading]);

  // Смена серии -> подгружаем выпуски этой серии.
  useEffect(() => {
    if (!isCreate || !seriesId) return;
    let cancelled = false;
    startEditionsLoading(async () => {
      try {
        const list = await fetchEditionsBySeries(seriesId);
        if (cancelled) return;
        setEditions(list);
        setEditionId((prev) => (list.some((ed) => ed.id === prev) ? prev : list[0]?.id ?? ""));
      } catch {
        if (!cancelled) setCatalogError("Не удалось загрузить выпуски.");
      }
    });
    return () => {
      cancelled = true;
    };
  }, [isCreate, seriesId, startEditionsLoading]);

  async function handleAddCountry() {
    const trimmedName = newCountryName.trim();
    if (!trimmedName || countryPending) return;
    setCountryPending(true);
    setCatalogError(null);
    try {
      const created = await createCountry({ name: trimmedName });
      setCountries((prev) => [...prev, created]);
      setCountryId(created.id);
      setNewCountryName("");
      setAddingCountry(false);
    } catch (err) {
      setCatalogError(mutationErrorMessage(err));
    } finally {
      setCountryPending(false);
    }
  }

  async function handleAddSeries() {
    const trimmedName = newSeriesName.trim();
    const from = Number.parseInt(newSeriesYearFrom, 10);
    const to = Number.parseInt(newSeriesYearTo, 10);
    if (!trimmedName || !Number.isFinite(from) || !Number.isFinite(to) || from > to || seriesPending) return;
    setSeriesPending(true);
    setCatalogError(null);
    try {
      const created = await createSeries({
        countryId: selectedCountryId,
        name: trimmedName,
        kind: newSeriesKind,
        yearFrom: from,
        yearTo: to,
      });
      setSeriesList((prev) => [...prev, created]);
      setSeriesId(created.id);
      setNewSeriesName("");
      setNewSeriesYearFrom("");
      setNewSeriesYearTo("");
      setAddingSeries(false);
    } catch (err) {
      setCatalogError(mutationErrorMessage(err));
    } finally {
      setSeriesPending(false);
    }
  }

  async function handleAddEdition() {
    const trimmedValue = newEditionValue.trim();
    const trimmedCurrency = newEditionCurrency.trim();
    const year = Number.parseInt(newEditionYear, 10);
    if (!trimmedValue || !trimmedCurrency || !Number.isFinite(year) || editionPending) return;
    setEditionPending(true);
    setCatalogError(null);
    try {
      const created = await createEdition({
        seriesId,
        value: trimmedValue,
        currency: trimmedCurrency,
        yearPrinted: year,
      });
      setEditions((prev) => [...prev, created]);
      setEditionId(created.id);
      setNewEditionValue("");
      setNewEditionCurrency("");
      setNewEditionYear("");
      setAddingEdition(false);
    } catch (err) {
      setCatalogError(mutationErrorMessage(err));
    } finally {
      setEditionPending(false);
    }
  }

  // При пустой серии не даём отправить форму со «зависшим» editionId от предыдущей серии.
  const effectiveEditionId = seriesId ? editionId : "";
  const valid = !isCreate || effectiveEditionId.length > 0;

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault();
    if (!valid || pending) return;
    setPending(true);
    setError(null);

    const priceNum = purchasePrice.trim() ? Number.parseFloat(purchasePrice) : null;
    const personalPayload = {
      condition,
      isOwned,
      // Полночь UTC: дату без смещения бэк трактует в локальной зоне, и Postgres (timestamptz) отвечает 500.
      purchaseDate: purchaseDate ? `${purchaseDate.slice(0, 10)}T00:00:00Z` : null,
      purchasePrice: priceNum != null && Number.isFinite(priceNum) ? priceNum : null,
      purchaseCurrency: purchaseCurrency.trim() || null,
      comment: comment.trim() || null,
    };

    try {
      if (isCreate) {
        await createItem({ collectionId: collectionId!, editionId: effectiveEditionId, ...personalPayload });
      } else {
        await updateItem(item!.id, personalPayload);
      }
      router.refresh();
      onClose();
    } catch (err) {
      setError(mutationErrorMessage(err));
      setPending(false);
    }
  }

  return (
    <Modal
      title={isCreate ? "Новый предмет" : "Изменить предмет"}
      onClose={onClose}
      widthClass="max-w-2xl"
    >
      <form onSubmit={handleSubmit} className="space-y-4">
        {isCreate ? (
          <section className="space-y-3 rounded-lg border border-slate-200 bg-slate-50 p-4">
            <div className="text-xs font-semibold uppercase tracking-wider text-slate-500">Каталог</div>

            {/* Страна */}
            <div className={labelClass}>
              Страна
              {countriesLoading ? (
                <p className="text-xs text-slate-400">Загрузка...</p>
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
                  <select value={selectedCountryId} onChange={(e) => setCountryId(e.target.value)} className={fieldClass}>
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
            </div>

            {/* Серия */}
            {selectedCountryId && (
              <div className={labelClass}>
                Серия
                {seriesLoading ? (
                  <p className="text-xs text-slate-400">Загрузка...</p>
                ) : addingSeries ? (
                  <div className="space-y-2 rounded-md border border-slate-200 bg-white p-3">
                    <input
                      autoFocus
                      value={newSeriesName}
                      onChange={(e) => setNewSeriesName(e.target.value)}
                      placeholder="Название серии, например: Кравчук"
                      className={fieldClass}
                    />
                    <div className="grid grid-cols-3 gap-2">
                      <select
                        value={newSeriesKind}
                        onChange={(e) => setNewSeriesKind(e.target.value as SeriesKind)}
                        className={fieldClass}
                      >
                        {KINDS.map((k) => (
                          <option key={k.value} value={k.value}>
                            {k.label}
                          </option>
                        ))}
                      </select>
                      <input
                        inputMode="numeric"
                        value={newSeriesYearFrom}
                        onChange={(e) => setNewSeriesYearFrom(e.target.value)}
                        placeholder="Год от"
                        className={fieldClass}
                      />
                      <input
                        inputMode="numeric"
                        value={newSeriesYearTo}
                        onChange={(e) => setNewSeriesYearTo(e.target.value)}
                        placeholder="Год до"
                        className={fieldClass}
                      />
                    </div>
                    <div className="flex justify-end gap-2">
                      <button
                        type="button"
                        onClick={() => setAddingSeries(false)}
                        className="rounded-md border border-slate-200 bg-white px-3 py-1.5 text-sm text-slate-600 transition hover:bg-slate-50"
                      >
                        Отмена
                      </button>
                      <button
                        type="button"
                        onClick={handleAddSeries}
                        disabled={seriesPending}
                        className="rounded-md bg-indigo-600 px-3 py-1.5 text-sm font-medium text-white transition hover:bg-indigo-700 disabled:cursor-not-allowed disabled:opacity-50"
                      >
                        {seriesPending ? "..." : "Добавить"}
                      </button>
                    </div>
                  </div>
                ) : (
                  <div className="flex gap-2">
                    <select value={seriesId} onChange={(e) => setSeriesId(e.target.value)} className={fieldClass}>
                      {seriesList.length === 0 && <option value="">Нет серий</option>}
                      {seriesList.map((s) => (
                        <option key={s.id} value={s.id}>
                          {s.name} ({s.yearFrom}–{s.yearTo})
                        </option>
                      ))}
                    </select>
                    <button
                      type="button"
                      onClick={() => setAddingSeries(true)}
                      className="shrink-0 rounded-md border border-slate-200 bg-white px-3 py-2 text-sm text-slate-600 transition hover:border-indigo-300 hover:text-indigo-700"
                    >
                      + Серия
                    </button>
                  </div>
                )}
              </div>
            )}

            {/* Выпуск */}
            {seriesId && (
              <div className={labelClass}>
                Выпуск
                {editionsLoading ? (
                  <p className="text-xs text-slate-400">Загрузка...</p>
                ) : addingEdition ? (
                  <div className="space-y-2 rounded-md border border-slate-200 bg-white p-3">
                    <div className="grid grid-cols-3 gap-2">
                      <input
                        value={newEditionValue}
                        onChange={(e) => setNewEditionValue(e.target.value)}
                        placeholder="Номинал, напр. 10"
                        className={fieldClass}
                      />
                      <input
                        value={newEditionCurrency}
                        onChange={(e) => setNewEditionCurrency(e.target.value)}
                        placeholder="Валюта, напр. гривна"
                        className={fieldClass}
                      />
                      <input
                        inputMode="numeric"
                        value={newEditionYear}
                        onChange={(e) => setNewEditionYear(e.target.value)}
                        placeholder="Год печати"
                        className={fieldClass}
                      />
                    </div>
                    <div className="flex justify-end gap-2">
                      <button
                        type="button"
                        onClick={() => setAddingEdition(false)}
                        className="rounded-md border border-slate-200 bg-white px-3 py-1.5 text-sm text-slate-600 transition hover:bg-slate-50"
                      >
                        Отмена
                      </button>
                      <button
                        type="button"
                        onClick={handleAddEdition}
                        disabled={editionPending}
                        className="rounded-md bg-indigo-600 px-3 py-1.5 text-sm font-medium text-white transition hover:bg-indigo-700 disabled:cursor-not-allowed disabled:opacity-50"
                      >
                        {editionPending ? "..." : "Добавить"}
                      </button>
                    </div>
                  </div>
                ) : (
                  <div className="flex gap-2">
                    <select value={editionId} onChange={(e) => setEditionId(e.target.value)} className={fieldClass}>
                      {editions.length === 0 && <option value="">Нет выпусков</option>}
                      {editions.map((ed) => (
                        <option key={ed.id} value={ed.id}>
                          {ed.value} {ed.currency}, {ed.yearPrinted}
                        </option>
                      ))}
                    </select>
                    <button
                      type="button"
                      onClick={() => setAddingEdition(true)}
                      className="shrink-0 rounded-md border border-slate-200 bg-white px-3 py-2 text-sm text-slate-600 transition hover:border-indigo-300 hover:text-indigo-700"
                    >
                      + Выпуск
                    </button>
                  </div>
                )}
              </div>
            )}

            <ErrorNote message={catalogError} />
          </section>
        ) : (
          item && (
            <section className="rounded-lg border border-slate-200 bg-slate-50 p-4">
              <div className="text-xs font-semibold uppercase tracking-wider text-slate-500">Каталог</div>
              <div className="mt-1 text-sm text-slate-700">
                {item.edition.value} {item.edition.currency}, {item.edition.yearPrinted} ·{" "}
                {item.edition.seriesName} · {item.edition.countryName}
              </div>
              <p className="mt-1 text-xs text-slate-400">Каталожные данные нельзя изменить из карточки предмета.</p>
            </section>
          )
        )}

        {/* Статус владения */}
        <div className="flex items-center justify-between rounded-lg border border-slate-200 bg-slate-50 px-4 py-3">
          <div>
            <div className="text-sm font-medium text-slate-800">{isOwned ? "В коллекции" : "В поиске"}</div>
            <div className="text-xs text-slate-500">
              {isOwned ? "Предмет уже у вас" : "Предмет в списке желаемого"}
            </div>
          </div>
          <button
            type="button"
            role="switch"
            aria-checked={isOwned}
            onClick={() => setIsOwned((v) => !v)}
            className={`relative inline-flex h-6 w-11 items-center rounded-full transition ${
              isOwned ? "bg-emerald-500" : "bg-slate-300"
            }`}
          >
            <span
              className={`inline-block size-5 transform rounded-full bg-white shadow transition ${
                isOwned ? "translate-x-5" : "translate-x-0.5"
              }`}
            />
          </button>
        </div>

        {/* Личные поля */}
        <div className="grid grid-cols-2 gap-3 sm:grid-cols-3">
          <label className={labelClass}>
            Состояние
            <select value={condition} onChange={(e) => setCondition(e.target.value as ItemCondition)} className={fieldClass}>
              {CONDITIONS.map((c) => (
                <option key={c} value={c}>
                  {c}
                </option>
              ))}
            </select>
          </label>
          <label className={labelClass}>
            Цена покупки
            <input
              inputMode="decimal"
              value={purchasePrice}
              onChange={(e) => setPurchasePrice(e.target.value)}
              placeholder="3200"
              className={fieldClass}
            />
          </label>
          <label className={labelClass}>
            Валюта покупки
            <input
              value={purchaseCurrency}
              onChange={(e) => setPurchaseCurrency(e.target.value)}
              placeholder="RUB"
              className={fieldClass}
            />
          </label>
          <label className={labelClass}>
            Дата покупки
            <input
              type="date"
              value={purchaseDate ? purchaseDate.slice(0, 10) : ""}
              onChange={(e) => setPurchaseDate(e.target.value)}
              className={fieldClass}
            />
          </label>
        </div>

        <label className={labelClass}>
          Комментарий
          <textarea
            value={comment}
            onChange={(e) => setComment(e.target.value)}
            rows={3}
            placeholder="Заметки по предмету..."
            className={`${fieldClass} resize-y`}
          />
        </label>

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
