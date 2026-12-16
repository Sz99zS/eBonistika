export type SeriesKind = "coin" | "banknote";

export interface Series {
  id: string;
  countryId: string;
  countryName: string;
  name: string;
  kind: SeriesKind;
  yearFrom: number;
  yearTo: number;
  editionCount: number;
}
