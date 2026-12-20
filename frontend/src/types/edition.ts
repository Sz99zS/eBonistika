export interface Edition {
  id: string;
  seriesId: string;
  seriesName?: string;
  countryId?: string;
  countryName?: string;
  value: string;
  currency: string;
  yearPrinted: number;
  obverseUrl?: string | null;
  reverseUrl?: string | null;
  itemCount?: number;
}
