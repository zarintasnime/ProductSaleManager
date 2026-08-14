/** Mirrors `ProductSize` on the API. Stored and transferred as a number. */
export enum ProductSize {
  Small = 1,
  Medium = 2,
  Large = 3,
}

export const PRODUCT_SIZES: readonly ProductSize[] = [
  ProductSize.Small,
  ProductSize.Medium,
  ProductSize.Large,
];

/** A single sale line as returned by the API. */
export interface Sale {
  saleId: number;
  /** ISO date string, e.g. `2026-07-30T00:00:00`. */
  date: string;
  quantity: number;
}

/** A catalogue item together with its sale history. */
export interface Product {
  productId: number;
  productName: string;
  price: number;
  size: ProductSize;
  picture: string | null;
  /** Absolute URL built by the API — bind it straight to `<img src>`. */
  pictureUrl: string | null;
  onSale: boolean;
  totalUnitsSold: number;
  lastSaleDate: string | null;
  sales: Sale[];
}

/** Sale line as sent to the API. Omit `saleId` to insert a new line. */
export interface SalePayload {
  saleId?: number | null;
  date: string;
  quantity: number;
}

/** Create/update payload. Sale lines missing from the array are deleted. */
export interface ProductPayload {
  productName: string;
  price: number;
  size: ProductSize;
  onSale: boolean;
  sales: SalePayload[];
}
