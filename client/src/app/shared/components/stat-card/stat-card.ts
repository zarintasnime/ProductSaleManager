import { ChangeDetectionStrategy, Component, input } from '@angular/core';

import { Icon, IconName } from '../icon/icon';

/** A single dashboard metric: label, big value and an optional footnote. */
@Component({
  selector: 'app-stat-card',
  imports: [Icon],
  templateUrl: './stat-card.html',
  styleUrl: './stat-card.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class StatCard {
  readonly label = input.required<string>();
  readonly value = input.required<string>();
  readonly icon = input.required<IconName>();
  readonly footnote = input<string>('');
  readonly loading = input(false);
  /** Accent applied to the icon chip. */
  readonly tone = input<'accent' | 'positive' | 'sale' | 'neutral'>('accent');
}
