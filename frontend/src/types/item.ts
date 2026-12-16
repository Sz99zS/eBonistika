import type { Edition } from "./edition";

export type ItemCondition =
  | "UNC"
  | "AU"
  | "XF"
  | "VF"
  | "F"
  | "VG"
  | "G"
  | "P";

export interface Item {
  id: string;
  collectionId: string;
  edition: Edition;
  condition: ItemCondition;
  isOwned: boolean;
  purchaseDate: string | null;
  purchasePrice: number | null;
  purchaseCurrency: string | null;
  comment: string | null;
}
