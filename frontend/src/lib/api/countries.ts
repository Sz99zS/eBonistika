import { apiFetch, mutate, remove } from "@/lib/api-client";
import type { Country } from "@/types";

export interface CreateCountryInput {
  name: string;
}

export type UpdateCountryInput = CreateCountryInput;

export async function fetchCountries(): Promise<Country[]> {
  return await apiFetch<Country[]>("/countries", { cache: "no-store" });
}

export async function fetchCountryById(id: string): Promise<Country> {
  return await apiFetch<Country>(`/countries/${id}`, { cache: "no-store" });
}

export async function createCountry(input: CreateCountryInput): Promise<Country> {
  return await mutate<Country>("/countries", "POST", input);
}

export async function updateCountry(id: string, input: UpdateCountryInput): Promise<Country> {
  return await mutate<Country>(`/countries/${id}`, "PUT", input);
}

export async function deleteCountry(id: string): Promise<void> {
  await remove(`/countries/${id}`);
}
