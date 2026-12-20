import { apiFetch, mutate, remove } from "@/lib/api-client";
import type { Edition } from "@/types";

export interface CreateEditionInput {
  seriesId: string;
  value: string;
  currency: string;
  yearPrinted: number;
  obverseUrl?: string | null;
  reverseUrl?: string | null;
}

// SeriesId менять нельзя — выпуск не «переезжает» между сериями.
export type UpdateEditionInput = Omit<CreateEditionInput, "seriesId">;

export async function fetchEditionsBySeries(seriesId: string): Promise<Edition[]> {
  return await apiFetch<Edition[]>(`/editions?seriesId=${seriesId}`, { cache: "no-store" });
}

export async function fetchEditionById(id: string): Promise<Edition | null> {
  return await apiFetch<Edition>(`/editions/${id}`, { cache: "no-store" });
}

export async function createEdition(input: CreateEditionInput): Promise<Edition> {
  return await mutate<Edition>("/editions", "POST", input);
}

export async function updateEdition(id: string, input: UpdateEditionInput): Promise<Edition> {
  return await mutate<Edition>(`/editions/${id}`, "PUT", input);
}

export async function deleteEdition(id: string): Promise<void> {
  await remove(`/editions/${id}`);
}
