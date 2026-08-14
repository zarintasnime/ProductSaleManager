import { ChangeDetectionStrategy, Component, signal } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';

import { Icon, IconName } from './shared/components/icon/icon';
import { ThemeToggle } from './shared/components/theme-toggle/theme-toggle';
import { ToastHost } from './shared/components/toast-host/toast-host';

interface NavItem {
  path: string;
  label: string;
  icon: IconName;
  hint: string;
}

/** Application shell: side rail, routed content and the toast host. */
@Component({
  selector: 'app-root',
  imports: [RouterOutlet, RouterLink, RouterLinkActive, Icon, ThemeToggle, ToastHost],
  templateUrl: './app.html',
  styleUrl: './app.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class App {
  protected readonly navigation: readonly NavItem[] = [
    { path: '/dashboard', label: 'Overview', icon: 'dashboard', hint: 'Metrics and turnover' },
    { path: '/products', label: 'Products', icon: 'products', hint: 'Catalogue and sales' },
  ];

  protected readonly menuOpen = signal(false);

  protected toggleMenu(): void {
    this.menuOpen.update((open) => !open);
  }

  protected closeMenu(): void {
    this.menuOpen.set(false);
  }
}
