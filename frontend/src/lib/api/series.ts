import { apiFetch, mutate, remove } from "@/lib/api-client";
import type { Series, SeriesKind } from "@/types";

export interface CreateSeriesInput {
  countryId: string;
  name: string;
  kind: SeriesKind;
  yearFrom: number;
  yearTo: number;
}

// CountryId менять нельзя — серия не «переезжает» между странами.
export type UpdateSeriesInput = Omit<CreateSeriesInput, "countryId">;

// Серии, реально представленные предметами этой коллекции — для навигации
// «Коллекция → Серии → Предметы» (см. CRUD_CONTRACT.md, раздел 2).
export async function fetchSeriesByCollection(collectionId: string): Promise<Series[]> {
  return await apiFetch<Series[]>(`/collections/${collectionId}/series`, { cache: "no-store" });
}

// Весь каталог серий страны — для каскадного выбора при создании предмета.
export async function fetchSeriesByCountry(countryId: string): Promise<Series[]> {
  return await apiFetch<Series[]>(`/series?countryId=${countryId}`, { cache: "no-store" });
}

export async function fetchSeriesById(seriesId: string): Promise<Series | null> {
  return await apiFetch<Series>(`/series/${seriesId}`, { cache: "no-store" });
}

export async function createSeries(input: CreateSeriesInput): Promise<Series> {
  return await mutate<Series>("/series", "POST", input);
}

export async function updateSeries(id: string, input: UpdateSeriesInput): Promise<Series> {
  return await mutate<Series>(`/series/${id}`, "PUT", input);
}

export async function deleteSeries(id: string): Promise<void> {
  await remove(`/series/${id}`);
}
