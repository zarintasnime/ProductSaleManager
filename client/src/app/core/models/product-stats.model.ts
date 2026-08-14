/** Aggregated catalogue metrics returned by `GET /api/products/stats`. */
export interface ProductStats {
  totalProducts: number;
  onSaleProducts: number;
  totalUnitsSold: number;
  inventoryValue: number;
  averagePrice: number;
  topSellingProduct: string | null;
}
