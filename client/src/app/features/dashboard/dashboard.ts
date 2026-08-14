import { DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, inject } from '@angular/core';
import { RouterLink } from '@angular/router';

import { ProductStore } from '../../core/state/product-store';
import { Icon } from '../../shared/components/icon/icon';
import { StatCard } from '../../shared/components/stat-card/stat-card';
import { MoneyPipe } from '../../shared/pipes/money.pipe';
import { UnitsPipe } from '../../shared/pipes/units.pipe';

/** Read-only overview: catalogue metrics, turnover leaders and the latest sales. */
@Component({
  selector: 'app-dashboard',
  imports: [RouterLink, DatePipe, StatCard, Icon, MoneyPipe, UnitsPipe],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Dashboard {
  private readonly store = inject(ProductStore);

  protected readonly stats = this.store.stats;
  protected readonly statsLoading = this.store.statsLoading;
  protected readonly loading = this.store.loading;
  protected readonly bestSellers = this.store.bestSellers;
  protected readonly recentSales = this.store.recentSales;
  protected readonly hasProducts = computed(() => this.store.products().length > 0);

  /** Units of the strongest seller, used to scale the leaderboard bars. */
  protected readonly peakUnits = computed(() =>
    Math.max(...this.bestSellers().map((product) => product.totalUnitsSold), 1),
  );

  constructor() {
    this.store.load();
    this.store.loadStats();
  }

  protected barWidth(units: number): number {
    return Math.max(4, Math.round((units / this.peakUnits()) * 100));
  }
}
