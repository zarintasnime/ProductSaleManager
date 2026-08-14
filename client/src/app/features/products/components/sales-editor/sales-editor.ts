import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { FormArray, FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';

import { Icon } from '../../../../shared/components/icon/icon';

/** Shape of one editable sale row. */
export type SaleFormGroup = FormGroup<{
  saleId: FormControl<number | null>;
  date: FormControl<string>;
  quantity: FormControl<number>;
}>;

/**
 * Factory kept next to the type so the form page and this component can never
 * drift apart on what a sale row contains.
 */
export function createSaleGroup(saleId: number | null, date: string, quantity: number): SaleFormGroup {
  return new FormGroup({
    saleId: new FormControl<number | null>(saleId),
    date: new FormControl(date, {
      nonNullable: true,
      validators: [Validators.required],
    }),
    quantity: new FormControl(quantity, {
      nonNullable: true,
      validators: [Validators.required, Validators.min(1)],
    }),
  });
}

/** Repeating date/quantity rows bound to a `FormArray` owned by the parent form. */
@Component({
  selector: 'app-sales-editor',
  imports: [ReactiveFormsModule, Icon],
  templateUrl: './sales-editor.html',
  styleUrl: './sales-editor.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SalesEditor {
  readonly sales = input.required<FormArray<SaleFormGroup>>();
  readonly maxDate = input('');

  readonly addRow = output<void>();
  readonly removeRow = output<number>();
}
