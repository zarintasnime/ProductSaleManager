import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';

import { Icon, IconName } from '../icon/icon';

/** Shown wherever a list has nothing to show — always with a way forward. */
@Component({
  selector: 'app-empty-state',
  imports: [Icon],
  templateUrl: './empty-state.html',
  styleUrl: './empty-state.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class EmptyState {
  readonly icon = input<IconName>('products');
  readonly title = input.required<string>();
  readonly message = input('');
  readonly actionLabel = input('');

  readonly action = output<void>();
}
