import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';

export type IconName =
  | 'dashboard'
  | 'products'
  | 'plus'
  | 'search'
  | 'trash'
  | 'pencil'
  | 'image'
  | 'upload'
  | 'close'
  | 'check'
  | 'alert'
  | 'sun'
  | 'moon'
  | 'back'
  | 'tag'
  | 'trending'
  | 'calendar'
  | 'save'
  | 'layers'
  | 'wallet'
  | 'refresh';

/** Stroke paths for a single 24x24 grid, so every icon shares one optical weight. */
const ICON_PATHS: Record<IconName, readonly string[]> = {
  dashboard: ['M4 4h7v7H4z', 'M13 4h7v4h-7z', 'M13 10h7v10h-7z', 'M4 13h7v7H4z'],
  products: ['M21 8 12 3 3 8v8l9 5 9-5V8Z', 'm3 8 9 5 9-5', 'M12 13v8'],
  plus: ['M12 5v14', 'M5 12h14'],
  search: ['M11 4a7 7 0 1 0 0 14 7 7 0 0 0 0-14Z', 'm20 20-3.6-3.6'],
  trash: ['M4 7h16', 'M9 7V5h6v2', 'm6 7 1 13h10l1-13', 'M10 11v6', 'M14 11v6'],
  pencil: ['M4 20h4L19 9l-4-4L4 16v4Z', 'm14.5 5.5 4 4'],
  image: ['M4 5h16v14H4z', 'm5 17 5-5 3 3 3-3 3 3', 'M9.5 9.5a1 1 0 1 1-2 0 1 1 0 0 1 2 0Z'],
  upload: ['M12 16V4', 'm7 9 5-5 5 5', 'M4 17v2a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2v-2'],
  close: ['m6 6 12 12', 'M18 6 6 18'],
  check: ['m5 13 4 4L19 7'],
  alert: ['M12 4 2 20h20L12 4Z', 'M12 10v4', 'M12 17.4v.1'],
  sun: [
    'M12 8a4 4 0 1 0 0 8 4 4 0 0 0 0-8Z',
    'M12 2v2',
    'M12 20v2',
    'm4.9 4.9 1.4 1.4',
    'm17.7 17.7 1.4 1.4',
    'M2 12h2',
    'M20 12h2',
    'm4.9 19.1 1.4-1.4',
    'm17.7 6.3 1.4-1.4',
  ],
  moon: ['M20 14.5A8.5 8.5 0 0 1 9.5 4a8.5 8.5 0 1 0 10.5 10.5Z'],
  back: ['M19 12H5', 'm11 6-6 6 6 6'],
  tag: ['M3.6 12.4 11 5h8v8l-7.4 7.4-8-8Z', 'M15.4 8.6v.1'],
  trending: ['m4 16 5-5 3 3 7-7', 'M15 7h5v5'],
  calendar: ['M5 6h14v14H5z', 'M8 3v4', 'M16 3v4', 'M5 10h14'],
  save: ['M5 4h11l4 4v12H5z', 'M9 4v5h6V4', 'M9 20v-6h6v6'],
  layers: ['m12 3 9 5-9 5-9-5 9-5Z', 'm3 13 9 5 9-5'],
  wallet: ['M4 8h16v11H4z', 'M4 8V5h12v3', 'M16.8 13.4v.1'],
  refresh: ['M20 12a8 8 0 1 1-2.3-5.7', 'M20 4v6h-6'],
};

/** Single source of truth for every glyph in the app. */
@Component({
  selector: 'app-icon',
  templateUrl: './icon.html',
  styleUrl: './icon.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Icon {
  readonly name = input.required<IconName>();
  readonly size = input(18);

  protected readonly paths = computed(() => ICON_PATHS[this.name()]);
}
