import { Pipe, PipeTransform } from '@angular/core';

import { ProductSize } from '../../core/models/product.model';

const SIZE_LABELS: Record<ProductSize, string> = {
  [ProductSize.Small]: 'Compact',
  [ProductSize.Medium]: 'Standard',
  [ProductSize.Large]: 'Full-size',
};

/** Turns the numeric size contract into the words shown on a shelf label. */
@Pipe({ name: 'productSize' })
export class ProductSizePipe implements PipeTransform {
  transform(value: ProductSize | null | undefined): string {
    if (value === null || value === undefined) {
      return '—';
    }

    return SIZE_LABELS[value] ?? 'Unknown';
  }
}
