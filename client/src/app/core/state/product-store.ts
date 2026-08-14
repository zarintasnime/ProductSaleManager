import { Injectable, computed, inject, signal } from '@angular/core';
import { Observable, tap } from 'rxjs';

import { AppError } from '../models/api-error.model';
import { Product, ProductPayload } from '../models/product.model';
import { ProductStats } from '../models/product-stats.model';
import { ProductApiService } from '../services/product-api.service';
import { ToastService } from '../services/toast.service';

export type StockFilter = 'all' | 'onSale' | 'regular';
export type ProductSort = 'name' | 'priceHigh' | 'priceLow' | 'bestSelling';

export const SORT_LABELS: ReadonlyArray<{ value: ProductSort; label: string }> = [
  { value: 'name', label: 'Name' },
  { value: 'priceHigh', label: 'Price: high to low' },
  { value: 'priceLow', label: 'Price: low to high' },
  { value: 'bestSelling', label: 'Units sold' },
];

/**
 * The only piece of the app that knows how product data is fetched and cached.
 * Components read signals and call commands; they never touch HttpClient.
 *
 * The app runs zoneless, so every mutation goes through a signal — that is what
 * schedules change detection.
 */
@Injectable({ providedIn: 'root' })
export class ProductStore {
  private readonly api = inject(ProductApiService);
  private readonly toast = inject(ToastService);

  private readonly items = signal<Product[]>([]);
  private readonly serverStats = signal<ProductStats | null>(null);
  private readonly isLoading = signal(false);
  private readonly isStatsLoading = signal(false);
  private readonly loadError = signal<string | null>(null);
  private readonly hasLoaded = signal(false);

  private readonly searchTerm = signal('');
  private readonly stockFilter = signal<StockFilter>('all');
  private readonly sortBy = signal<ProductSort>('name');

  /* ----------------------------- Read model ----------------------------- */

  readonly products = this.items.asReadonly();
  readonly stats = this.serverStats.asReadonly();
  readonly loading = this.isLoading.asReadonly();
  readonly statsLoading = this.isStatsLoading.asReadonly();
  readonly error = this.loadError.asReadonly();
  readonly loaded = this.hasLoaded.asReadonly();

  readonly search = this.searchTerm.asReadonly();
  readonly filter = this.stockFilter.asReadonly();
  readonly sort = this.sortBy.asReadonly();

  /** Products after the current search, filter and sort are applied. */
  readonly visibleProducts = computed<Product[]>(() => {
    const term = this.searchTerm().trim().toLowerCase();
    const filter = this.stockFilter();

    const matched = this.items().filter((product) => {
      const matchesTerm = term.length === 0 || product.productName.toLowerCase().includes(term);
      const matchesFilter =
        filter === 'all' || (filter === 'onSale' ? product.onSale : !product.onSale);

      return matchesTerm && matchesFilter;
    });

    return this.applySort(matched, this.sortBy());
  });

  readonly totalUnitsSold = computed(() =>
    this.items().reduce((total, product) => total + product.totalUnitsSold, 0),
  );

  readonly onSaleCount = computed(() => this.items().filter((product) => product.onSale).length);

  /** Highest turnover first — powers the dashboard leaderboard. */
  readonly bestSellers = computed(() =>
    [...this.items()].sort((a, b) => b.totalUnitsSold - a.totalUnitsSold).slice(0, 5),
  );

  /** Newest sale lines across the whole catalogue. */
  readonly recentSales = computed(() =>
    this.items()
      .flatMap((product) => product.sales.map((sale) => ({ product, sale })))
      .sort((a, b) => b.sale.date.localeCompare(a.sale.date))
      .slice(0, 6),
  );

  readonly isEmpty = computed(() => this.hasLoaded() && this.items().length === 0);

  /* ------------------------------ Commands ------------------------------ */

  setSearch(term: string): void {
    this.searchTerm.set(term);
  }

  setFilter(filter: StockFilter): void {
    this.stockFilter.set(filter);
  }

  setSort(sort: ProductSort): void {
    this.sortBy.set(sort);
  }

  /** Loads the catalogue. Repeated calls are skipped unless `force` is true. */
  load(force = false): void {
    if (this.isLoading() || (this.hasLoaded() && !force)) {
      return;
    }

    this.isLoading.set(true);
    this.loadError.set(null);

    this.api.getAll().subscribe({
      next: (products) => {
        this.items.set(products);
        this.hasLoaded.set(true);
        this.isLoading.set(false);
      },
      error: (error: AppError) => {
        this.loadError.set(error.message);
        this.isLoading.set(false);
      },
    });
  }

  loadStats(): void {
    this.isStatsLoading.set(true);

    this.api.getStats().subscribe({
      next: (stats) => {
        this.serverStats.set(stats);
        this.isStatsLoading.set(false);
      },
      error: () => this.isStatsLoading.set(false),
    });
  }

  fetchOne(id: number): Observable<Product> {
    return this.api.getById(id);
  }

  create(payload: ProductPayload): Observable<Product> {
    return this.api.create(payload).pipe(tap((product) => this.upsert(product)));
  }

  update(id: number, payload: ProductPayload): Observable<Product> {
    return this.api.update(id, payload).pipe(tap((product) => this.upsert(product)));
  }

  uploadImage(id: number, file: File): Observable<unknown> {
    return this.api.uploadImage(id, file);
  }

  removeImage(id: number): Observable<Product> {
    return this.api.removeImage(id).pipe(tap((product) => this.upsert(product)));
  }

  /** Removes the product optimistically and restores it if the API rejects. */
  remove(product: Product): void {
    const snapshot = this.items();

    this.items.set(snapshot.filter((item) => item.productId !== product.productId));

    this.api.delete(product.productId).subscribe({
      next: () => {
        this.toast.success(`Deleted ${product.productName}`);
        this.loadStats();
      },
      error: (error: AppError) => {
        this.items.set(snapshot);
        this.toast.error(error.message);
      },
    });
  }

  /** Drops the cache so the next `load()` hits the API again. */
  invalidate(): void {
    this.hasLoaded.set(false);
  }

  private upsert(product: Product): void {
    this.items.update((products) => {
      const index = products.findIndex((item) => item.productId === product.productId);

      if (index === -1) {
        return [...products, product];
      }

      const next = [...products];
      next[index] = product;

      return next;
    });
  }

  private applySort(products: Product[], sort: ProductSort): Product[] {
    const sorted = [...products];

    switch (sort) {
      case 'priceHigh':
        return sorted.sort((a, b) => b.price - a.price);
      case 'priceLow':
        return sorted.sort((a, b) => a.price - b.price);
      case 'bestSelling':
        return sorted.sort((a, b) => b.totalUnitsSold - a.totalUnitsSold);
      default:
        return sorted.sort((a, b) => a.productName.localeCompare(b.productName));
    }
  }
}
