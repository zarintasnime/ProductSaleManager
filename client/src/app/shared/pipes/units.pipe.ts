import { Pipe, PipeTransform } from '@angular/core';

const FORMATTER = new Intl.NumberFormat('en-US');

/** Formats a unit count with thousands separators, e.g. `1,204 units`. */
@Pipe({ name: 'units' })
export class UnitsPipe implements PipeTransform {
  transform(value: number | null | undefined, suffix = ''): string {
    if (value === null || value === undefined || Number.isNaN(value)) {
      return '—';
    }

    return suffix ? `${FORMATTER.format(value)} ${suffix}` : FORMATTER.format(value);
  }
}
