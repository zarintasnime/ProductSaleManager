import { DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, input, output, signal } from '@angular/core';
import { RouterLink } from '@angular/router';

import { Product } from '../../../../core/models/product.model';
import { Icon } from '../../../../shared/components/icon/icon';
import { MoneyPipe } from '../../../../shared/pipes/money.pipe';
import { ProductSizePipe } from '../../../../shared/pipes/product-size.pipe';
import { UnitsPipe } from '../../../../shared/pipes/units.pipe';
import { SalesSparkline } from '../sales-sparkline/sales-sparkline';

/** One shelf item: image, hanging price tag, turnover and row actions. */
@Component({
  selector: 'app-product-card',
  imports: [RouterLink, DatePipe, Icon, SalesSparkline, MoneyPipe, ProductSizePipe, UnitsPipe],
  templateUrl: './product-card.html',
  styleUrl: './product-card.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ProductCard {
  readonly product = input.required<Product>();

  readonly deleteRequested = output<Product>();

  protected readonly imageBroken = signal(false);

  protected readonly imageUrl = computed(() => this.product().pictureUrl ?? '');

  protected readonly showImage = computed(() => this.imageUrl().length > 0 && !this.imageBroken());

  protected readonly saleCount = computed(() => this.product().sales.length);

  protected onImageError(): void {
    this.imageBroken.set(true);
  }
}
