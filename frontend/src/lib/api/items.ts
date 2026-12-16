import { apiFetch, mutate, remove } from "@/lib/api-client";
import type { Item, ItemCondition } from "@/types";

export interface CreateItemInput {
  collectionId: string;
  editionId: string;
  condition: ItemCondition;
  isOwned: boolean;
  purchaseDate: string | null;
  purchasePrice: number | null;
  purchaseCurrency: string | null;
  comment: string | null;
}

// CollectionId/EditionId менять нельзя.
export type UpdateItemInput = Omit<CreateItemInput, "collectionId" | "editionId">;

export async function fetchItems(collectionId: string, seriesId?: string): Promise<Item[]> {
  const params = new URLSearchParams({ collectionId });
  if (seriesId) params.set("seriesId", seriesId);
  return await apiFetch<Item[]>(`/items?${params.toString()}`, { cache: "no-store" });
}

export async function createItem(input: CreateItemInput): Promise<Item> {
  return await mutate<Item>("/items", "POST", input);
}

export async function updateItem(id: string, input: UpdateItemInput): Promise<Item> {
  return await mutate<Item>(`/items/${id}`, "PUT", input);
}

export async function deleteItem(id: string): Promise<void> {
  await remove(`/items/${id}`);
}
