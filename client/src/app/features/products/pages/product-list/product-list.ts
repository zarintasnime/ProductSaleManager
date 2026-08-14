import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';

import { Product } from '../../../../core/models/product.model';
import { ProductSort, ProductStore, SORT_LABELS, StockFilter } from '../../../../core/state/product-store';
import { ConfirmDialog } from '../../../../shared/components/confirm-dialog/confirm-dialog';
import { EmptyState } from '../../../../shared/components/empty-state/empty-state';
import { Icon } from '../../../../shared/components/icon/icon';
import { MoneyPipe } from '../../../../shared/pipes/money.pipe';
import { UnitsPipe } from '../../../../shared/pipes/units.pipe';
import { ProductCard } from '../../components/product-card/product-card';

interface FilterOption {
  value: StockFilter;
  label: string;
}

/** Catalogue view: search, filter, sort and the shelf grid. */
@Component({
  selector: 'app-product-list',
  imports: [RouterLink, ProductCard, ConfirmDialog, EmptyState, Icon, MoneyPipe, UnitsPipe],
  templateUrl: './product-list.html',
  styleUrl: './product-list.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ProductList {
  private readonly store = inject(ProductStore);
  private readonly router = inject(Router);

  protected readonly products = this.store.visibleProducts;
  protected readonly loading = this.store.loading;
  protected readonly error = this.store.error;
  protected readonly search = this.store.search;
  protected readonly filter = this.store.filter;
  protected readonly sort = this.store.sort;
  protected readonly onSaleCount = this.store.onSaleCount;
  protected readonly totalUnitsSold = this.store.totalUnitsSold;

  protected readonly sortOptions = SORT_LABELS;
  protected readonly skeletons = [0, 1, 2, 3, 4, 5];

  protected readonly filters: readonly FilterOption[] = [
    { value: 'all', label: 'All' },
    { value: 'onSale', label: 'On sale' },
    { value: 'regular', label: 'Regular price' },
  ];

  protected readonly pendingDelete = signal<Product | null>(null);

  protected readonly totalCount = computed(() => this.store.products().length);

  protected readonly inventoryValue = computed(() =>
    this.store.products().reduce((total, product) => total + product.price, 0),
  );

  /** True when filters hid everything, as opposed to an empty catalogue. */
  protected readonly filteredToNothing = computed(
    () => this.totalCount() > 0 && this.products().length === 0,
  );

  constructor() {
    this.store.load();
  }

  protected onSearch(event: Event): void {
    this.store.setSearch((event.target as HTMLInputElement).value);
  }

  protected onSortChange(event: Event): void {
    this.store.setSort((event.target as HTMLSelectElement).value as ProductSort);
  }

  protected setFilter(filter: StockFilter): void {
    this.store.setFilter(filter);
  }

  protected clearFilters(): void {
    this.store.setSearch('');
    this.store.setFilter('all');
  }

  protected reload(): void {
    this.store.load(true);
  }

  protected confirmDelete(): void {
    const product = this.pendingDelete();

    if (product) {
      this.store.remove(product);
    }

    this.pendingDelete.set(null);
  }

  protected addProduct(): void {
    void this.router.navigate(['/products/new']);
  }
}
