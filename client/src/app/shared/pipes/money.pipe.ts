import { Pipe, PipeTransform } from '@angular/core';

const FULL = new Intl.NumberFormat('en-US', {
  minimumFractionDigits: 0,
  maximumFractionDigits: 0,
});

const COMPACT = new Intl.NumberFormat('en-US', {
  notation: 'compact',
  maximumFractionDigits: 1,
});

/**
 * Formats amounts in Bangladeshi Taka.
 * Pass `true` to shorten large numbers for the dashboard cards.
 */
@Pipe({ name: 'money' })
export class MoneyPipe implements PipeTransform {
  transform(value: number | null | undefined, compact = false): string {
    if (value === null || value === undefined || Number.isNaN(value)) {
      return '—';
    }

    return `৳${compact ? COMPACT.format(value) : FULL.format(value)}`;
  }
}
