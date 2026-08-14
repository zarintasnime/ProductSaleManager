import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';

import { Sale } from '../../../../core/models/product.model';

interface Bar {
  key: number;
  height: number;
  label: string;
}

/**
 * Sale quantities drawn as bars, oldest on the left.
 * It reads real sale lines — no decorative filler.
 */
@Component({
  selector: 'app-sales-sparkline',
  templateUrl: './sales-sparkline.html',
  styleUrl: './sales-sparkline.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SalesSparkline {
  readonly sales = input.required<Sale[]>();

  protected readonly bars = computed<Bar[]>(() => {
    const sales = [...this.sales()].sort((a, b) => a.date.localeCompare(b.date));

    if (sales.length === 0) {
      return [];
    }

    const peak = Math.max(...sales.map((sale) => sale.quantity), 1);

    return sales.map((sale) => ({
      key: sale.saleId,
      height: Math.max(12, Math.round((sale.quantity / peak) * 100)),
      label: `${sale.quantity} units on ${sale.date.slice(0, 10)}`,
    }));
  });
}
